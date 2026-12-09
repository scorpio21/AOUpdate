#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    public sealed record GitHubCredentialMetadata(string Nombre, DateTimeOffset? GuardadoUtc);

    // Metadatos opcionales: nunca intervienen en la selección ni autorización del token.
    public sealed class GitHubCredentialMetadataStore
    {
        private readonly string ruta;
        private sealed record Entrada(string Huella, string Nombre, DateTimeOffset? GuardadoUtc);
        public GitHubCredentialMetadataStore(string rutaArchivo) => ruta = rutaArchivo;
        public static GitHubCredentialMetadataStore Habitual() => new(RutasConfiguracion.Archivo("github_habitual_metadata.dat"));
        public static GitHubCredentialMetadataStore Mantenimiento() => new(RutasConfiguracion.Archivo("github_maintenance_metadata.dat"));
        public static string ValidarNombre(string? nombre, string token)
        {
            string n = (nombre ?? "").Trim();
            if (n.Length > 80 || n.Any(c => !char.IsLetterOrDigit(c) && c != ' ' && c != '_' && c != '-' && c != '.') ||
                n.Contains("github_pat_", StringComparison.OrdinalIgnoreCase) ||
                new[] { "ghp_", "gho_", "ghu_", "ghs_", "ghr_" }.Any(p => n.Contains(p, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(token) && n.Contains(token, StringComparison.Ordinal)))
                throw new ArgumentException("Introduce un nombre identificativo de hasta 80 caracteres, nunca el token.");
            return n;
        }
        private static string Huella(string token)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(token);
            try { return Convert.ToHexString(SHA256.HashData(bytes)); }
            finally { CryptographicOperations.ZeroMemory(bytes); }
        }
        public static string HuellaDiagnostica(string token) => Huella(GitHubMaintenanceCredentialStore.Validar(token))[..16];
        public GitHubCredentialMetadata? Cargar(string? token)
        {
            if (string.IsNullOrWhiteSpace(token) || !OperatingSystem.IsWindows()) return null;
            try
            {
                byte[] claro = ProtectedData.Unprotect(File.ReadAllBytes(ruta), null, DataProtectionScope.CurrentUser);
                try
                {
                    var entrada = JsonSerializer.Deserialize<Entrada>(claro);
                    if (entrada == null || entrada.Huella != Huella(token)) return null;
                    return new(ValidarNombre(entrada.Nombre, token), entrada.GuardadoUtc);
                }
                finally { CryptographicOperations.ZeroMemory(claro); }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException or JsonException or ArgumentException)
            { return null; }
        }
        public void Guardar(string token, string? nombre, DateTimeOffset? guardadoUtc)
        {
            token = GitHubMaintenanceCredentialStore.Validar(token);
            string n = ValidarNombre(nombre, token);
            if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
            byte[] claro = JsonSerializer.SerializeToUtf8Bytes(new Entrada(Huella(token), n, guardadoUtc));
            string temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
                File.WriteAllBytes(temporal, ProtectedData.Protect(claro, null, DataProtectionScope.CurrentUser));
                File.Move(temporal, ruta, true);
            }
            finally { CryptographicOperations.ZeroMemory(claro); if (File.Exists(temporal)) File.Delete(temporal); }
        }
        public void Eliminar() => File.Delete(ruta);
        public static string Identidad(string origen, string token, GitHubCredentialMetadata? datos) =>
            origen + " · " + (string.IsNullOrWhiteSpace(datos?.Nombre) ? "Sin nombre asignado" : (datos?.Nombre ?? "")) +
            " · " + GitHubMaintenanceCredentialStore.TipoToken(token) +
            " · Guardado: " + (datos?.GuardadoUtc?.ToLocalTime().ToString("g") ?? "fecha desconocida");
    }
}
