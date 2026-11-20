#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    /// <summary>Credenciales opcionales de Jira, protegidas por DPAPI (usuario Windows).</summary>
    public sealed class JiraCredentialStore
    {
        public sealed record Datos(string Sitio, string Correo, string Token, string Clave);
        private readonly string ruta;

        public JiraCredentialStore(string? rutaArchivo = null)
        {
            ruta = rutaArchivo ?? Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "jira_credentials.dat");
        }

        public static Datos Validar(Datos datos)
        {
            if (datos is null) throw new ArgumentNullException(nameof(datos));
            var sitio = JiraIssueLookup.ValidarSitio(datos.Sitio).GetLeftPart(UriPartial.Authority);
            var correo = (datos.Correo ?? "").Trim();
            if (correo.Length == 0 || correo.Length > 254 || !correo.Contains('@') ||
                correo.Contains('\r') || correo.Contains('\n'))
                throw new ArgumentException("Indica un correo Atlassian válido.");
            var token = (datos.Token ?? "").Trim();
            if (token.Length == 0 || token.Length > 4096 || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("El token Jira no es válido.");
            var clave = string.IsNullOrWhiteSpace(datos.Clave) ? "" : JiraIssueLookup.ValidarClave(datos.Clave);
            return new Datos(sitio, correo, token, clave);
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
