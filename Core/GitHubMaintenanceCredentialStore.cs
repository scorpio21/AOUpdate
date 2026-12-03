#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public sealed class GitHubMaintenanceCredentialStore
    {
        private readonly string ruta;
        public GitHubMaintenanceCredentialStore(string? rutaArchivo = null) =>
            ruta = rutaArchivo ?? RutasConfiguracion.Archivo("github_maintenance.dat");
        public bool Existe => File.Exists(ruta);
        public static string Validar(string? token)
        {
            string valor = (token ?? "").Trim();
            if (valor.Length == 0 || valor.Length > 4096 || valor.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c > 126))
                throw new ArgumentException("Introduce un token válido sin espacios internos.");
            return valor;
        }
        public void Guardar(string token)
        {
            var valor = Validar(token);
            if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
            byte[] claro = Encoding.UTF8.GetBytes(valor);
            string temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                byte[] cifrado = ProtectedData.Protect(claro, null, DataProtectionScope.CurrentUser);
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
                File.WriteAllBytes(temporal, cifrado);
                File.Move(temporal, ruta, true);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(claro);
                if (File.Exists(temporal)) File.Delete(temporal);
            }
        }
        public string? Cargar()
        {
            // File.Exists devuelve false también ante ciertos errores de acceso.
            // Solo la ausencia real permite recurrir a la credencial habitual.
            byte[] cifrado;
            try { cifrado = File.ReadAllBytes(ruta); }
            catch (FileNotFoundException) { return null; }
            catch (DirectoryNotFoundException) { return null; }
            if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException();
            byte[] claro = ProtectedData.Unprotect(cifrado, null, DataProtectionScope.CurrentUser);
            try { return Validar(Encoding.UTF8.GetString(claro)); }
            finally { CryptographicOperations.ZeroMemory(claro); }
        }
        // Si la credencial separada existe pero falla la lectura, no recurrir silenciosamente al token habitual.
        public static string TipoToken(string token) => token.StartsWith("github_pat_", StringComparison.Ordinal) ? "Fine-grained" :
            token.StartsWith("ghp_", StringComparison.Ordinal) ? "Classic" : "Tipo no identificado";
        public string? Resolver(string? habitual) => ResolverConAlternativa(() => habitual);
        public string? ResolverConAlternativa(Func<string?> habitual)
        {
            ArgumentNullException.ThrowIfNull(habitual);
            return Cargar() ?? habitual();
        }
        public void Eliminar() => File.Delete(ruta);
        public static async Task<string> ComprobarAsync(HttpClient cliente, string token, CancellationToken cancelacion = default)
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Validar(token));
            solicitud.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
            solicitud.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var respuesta = await cliente.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            return respuesta.IsSuccessStatusCode ? "Credencial aceptada. Los permisos por repositorio aún no están verificados." : await GitHubMaintenancePolicy.DiagnosticarAsync(respuesta, cancelacion).ConfigureAwait(false);
        }
    }
}
