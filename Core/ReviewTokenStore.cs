#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    /// <summary>Tokens opcionales para el visor PR/MR, cifrados con DPAPI CurrentUser.</summary>
    public sealed class ReviewTokenStore
    {
        private readonly string ruta;
        public ReviewTokenStore(string? rutaArchivo = null)
        {
            ruta = rutaArchivo ?? Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "review_tokens.json");
        }

        public static string Clave(bool gitLab, string? servidor)
        {
            if (!gitLab) return "github.com";
            if (!Uri.TryCreate(servidor?.Trim().TrimEnd('/'), UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.UserInfo) ||
                !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) ||
                uri.AbsolutePath != "/")
                throw new ArgumentException("El servidor GitLab debe ser una URL HTTPS válida sin ruta adicional.");
            return "gitlab:" + uri.GetLeftPart(UriPartial.Authority).ToLowerInvariant();
        }

        private Dictionary<string, string> LeerArchivo()
        {
            if (!File.Exists(ruta)) return new Dictionary<string, string>(StringComparer.Ordinal);
            var json = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ??
                new Dictionary<string, string>(StringComparer.Ordinal);
        }

        private void GuardarArchivo(Dictionary<string, string> datos)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
            var temporal = ruta + ".tmp";
            try
            {
                File.WriteAllText(temporal, JsonSerializer.Serialize(datos), Encoding.UTF8);
                File.Move(temporal, ruta, true);
            }
            finally
            {
                if (File.Exists(temporal)) File.Delete(temporal);
            }
        }

        public string Cargar(bool gitLab, string? servidor)
        {
            string clave = Clave(gitLab, servidor);
            // Los datos corruptos se ignoran, sin sobrescribir los tokens existentes.
            var datos = LeerArchivo();
            if (!datos.TryGetValue(clave, out string? cifrado) || string.IsNullOrEmpty(cifrado) || !cifrado.StartsWith("dpapi:", StringComparison.Ordinal))
                return string.Empty;
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("El almacén de tokens requiere Windows DPAPI.");
            try
            {
                var bytes = ProtectedData.Unprotect(Convert.FromBase64String(cifrado.Substring(6)),
                    null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(bytes);
            }
            catch (CryptographicException) { return string.Empty; }
            catch (FormatException) { return string.Empty; }
        }

        public bool Existe(bool gitLab, string? servidor)
        {
            return LeerArchivo().ContainsKey(Clave(gitLab, servidor));
        }

        public void Guardar(bool gitLab, string servidor, string token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length > 2048 ||
                token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("El token no es válido.");
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("El almacén de tokens requiere Windows DPAPI.");
            string clave = Clave(gitLab, servidor);
            byte[] bytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(token.Trim()),
                null, DataProtectionScope.CurrentUser);
            var datos = LeerArchivo();
            datos[clave] = "dpapi:" + Convert.ToBase64String(bytes);
            GuardarArchivo(datos);
        }

        public void Eliminar(bool gitLab, string? servidor)
        {
            var datos = LeerArchivo();
            if (datos.Remove(Clave(gitLab, servidor))) GuardarArchivo(datos);
        }
    }
}
