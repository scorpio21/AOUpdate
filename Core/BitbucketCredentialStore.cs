#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    /// <summary>Credenciales opcionales de Bitbucket, protegidas por DPAPI (usuario Windows).</summary>
    public sealed class BitbucketCredentialStore
    {
        public sealed record Datos(bool Cloud, string Sitio, string Correo, string Token);
        private readonly string ruta;

        public BitbucketCredentialStore(string? rutaArchivo = null)
        {
            ruta = rutaArchivo ?? Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "bitbucket_credentials.dat");
        }

        public static Datos Validar(Datos datos)
        {
            if (datos is null) throw new ArgumentNullException(nameof(datos));
            var sitio = datos.Cloud ? "https://api.bitbucket.org" : (datos.Sitio ?? "").Trim();
            if (!Uri.TryCreate(sitio, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
                throw new ArgumentException("Indica una URL HTTPS de Bitbucket Server sin credenciales ni parámetros.");
            var correo = datos.Cloud ? (datos.Correo ?? "").Trim() : "";
            if (datos.Cloud && (correo.Length == 0 || correo.Length > 254 || !correo.Contains('@') || correo.Contains(':') || correo.Any(char.IsControl)))
                throw new ArgumentException("Indica el correo de la cuenta Atlassian.");
            var token = (datos.Token ?? "").Trim();
            if (token.Length == 0 || token.Length > 4096 || token.Any(char.IsControl))
                throw new ArgumentException("El token Bitbucket no es válido.");
            return new Datos(datos.Cloud, uri.AbsoluteUri.TrimEnd('/'), correo, token);
        }

        public void Guardar(Datos datos)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("Guardar credenciales requiere Windows DPAPI.");
            var validos = Validar(datos);
            byte[] texto = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(validos));
            byte[] protegido = ProtectedData.Protect(texto, null, DataProtectionScope.CurrentUser);
            var carpeta = Path.GetDirectoryName(ruta)!;
            Directory.CreateDirectory(carpeta);
            var temporal = ruta + ".tmp";
            try
            {
                File.WriteAllBytes(temporal, protegido);
                File.Move(temporal, ruta, true);
            }
            finally
            {
                if (File.Exists(temporal)) File.Delete(temporal);
                CryptographicOperations.ZeroMemory(texto);
            }
        }

        public Datos? Cargar()
        {
            if (!File.Exists(ruta)) return null;
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("Leer credenciales requiere Windows DPAPI.");
            try
            {
                byte[] texto = ProtectedData.Unprotect(File.ReadAllBytes(ruta), null, DataProtectionScope.CurrentUser);
                try
                {
                    var datos = JsonSerializer.Deserialize<Datos>(texto);
                    return datos is null ? null : Validar(datos);
                }
                finally { CryptographicOperations.ZeroMemory(texto); }
            }
            catch (CryptographicException) { return null; }
            catch (JsonException) { return null; }
            catch (ArgumentException) { return null; }
        }

        public void Eliminar()
        {
            if (File.Exists(ruta)) File.Delete(ruta);
        }
    }
}
