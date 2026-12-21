using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Respuesta HTTP y si la credencial habitual fue rechazada (HTTP 401). El consumidor dispone la respuesta.</summary>
    public readonly record struct RespuestaConRespaldo(HttpResponseMessage Respuesta, bool CredencialRechazada);

    /// <summary>Release consultada y diagnóstico de la credencial empleada.</summary>
    public sealed class ConsultaRelease
    {
        public GitHubReleaseInfo Release { get; init; } = new GitHubReleaseInfo();
        public bool CredencialRechazada { get; init; }
    }

    public static class GitHubReleaseClient
    {
        public const string AvisoCredencialRechazada =
            "La credencial habitual de GitHub ha sido rechazada (HTTP 401): puede estar caducada o revocada. " +
            "La consulta se ha realizado sin credencial; renuévala en Configuración > Seguridad.";

        public static HttpRequestMessage CrearSolicitudInstalador(GitHubReleaseAsset asset, string token)
        {
            if (asset.Id <= 0 || GitHubReleaseUpdate.ExtraerSha256(asset.Sha256) == null)
                throw new InvalidOperationException("Instalador sin identificador o SHA-256 válido.");
            var req = new HttpRequestMessage(HttpMethod.Get,
                $"https://api.github.com/repos/{GitHubReleaseUpdate.Repositorio}/releases/assets/{asset.Id}");
            req.Headers.UserAgent.ParseAdd("AOUpdate-UpdateChecker/1.0");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));
            if (!string.IsNullOrWhiteSpace(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return req;
        }

        public static HttpRequestMessage CrearSolicitudUltima(string token)
        {
            var req = new HttpRequestMessage(HttpMethod.Get, GitHubReleaseUpdate.ApiLatest);
            req.Headers.UserAgent.ParseAdd("AOUpdate-UpdateChecker/1.0");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            if (!string.IsNullOrWhiteSpace(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return req;
        }

        public static void ValidarRespuestaInstalador(HttpResponseMessage respuesta)
        {
            switch (respuesta.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    throw new InvalidOperationException("HTTP 401: credencial de GitHub no válida o caducada.");
                case HttpStatusCode.Forbidden:
                    throw new InvalidOperationException("HTTP 403: comprueba permisos Contents: Read y acceso al repositorio, o límites de GitHub.");
                case HttpStatusCode.NotFound:
                    throw new InvalidOperationException("HTTP 404: instalador no encontrado. La Release puede haberse retirado; comprueba https://github.com/scorpio21/AOUpdate/releases.");
            }
            respuesta.EnsureSuccessStatusCode();
            var tipo = respuesta.Content.Headers.ContentType?.MediaType;
            if (tipo != null && (tipo.Contains("json", StringComparison.OrdinalIgnoreCase) || tipo.Contains("html", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("GitHub no devolvió el archivo binario del instalador.");
        }

        /// <summary>
        /// Consulta GET de solo lectura del actualizador. Si GitHub rechaza la credencial
        /// habitual con HTTP 401, repite UNA vez sin credencial (válido para el repositorio
        /// público). No se usa otra credencial ni se aplica a 403 (permisos o límites).
        /// </summary>
        public static async Task<RespuestaConRespaldo> EnviarConRespaldoAnonimoAsync(
            HttpClient http, Func<string, HttpRequestMessage> crearSolicitud, string token, CancellationToken cancelacion)
        {
            if (http == null) throw new ArgumentNullException(nameof(http));
            if (crearSolicitud == null) throw new ArgumentNullException(nameof(crearSolicitud));
            string credencial = token ?? "";
            var respuesta = await HttpRetryClient.EnviarGetAsync(http, () => crearSolicitud(credencial), cancelacion).ConfigureAwait(false);
            if (respuesta.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrWhiteSpace(credencial))
                return new RespuestaConRespaldo(respuesta, false);
            respuesta.Dispose();
            var anonima = await HttpRetryClient.EnviarGetAsync(http, () => crearSolicitud(""), cancelacion).ConfigureAwait(false);
            return new RespuestaConRespaldo(anonima, true);
        }

        public static async Task<GitHubReleaseInfo> ObtenerUltimaAsync(string token, CancellationToken cancelacion)
            => (await ObtenerUltimaConDiagnosticoAsync(token, cancelacion).ConfigureAwait(false)).Release;

        public static async Task<ConsultaRelease> ObtenerUltimaConDiagnosticoAsync(string token, CancellationToken cancelacion)
        {
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true });
            http.Timeout = TimeSpan.FromSeconds(15);
            return await ObtenerUltimaConDiagnosticoAsync(http, token, cancelacion).ConfigureAwait(false);
        }

        internal static async Task<ConsultaRelease> ObtenerUltimaConDiagnosticoAsync(HttpClient http, string token, CancellationToken cancelacion)
        {
            var envio = await EnviarConRespaldoAnonimoAsync(http, CrearSolicitudUltima, token, cancelacion).ConfigureAwait(false);
            using var respuesta = envio.Respuesta;
            if (envio.CredencialRechazada && (respuesta.StatusCode == HttpStatusCode.NotFound || respuesta.StatusCode == HttpStatusCode.Unauthorized))
                throw new InvalidOperationException("HTTP 401: la credencial habitual de GitHub ha sido rechazada (caducada o revocada) y la Release no es accesible sin ella. Renuévala en Configuración > Seguridad.");
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException("No hay Releases publicadas en scorpio21/AOUpdate.");
            respuesta.EnsureSuccessStatusCode();
            var json = await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false);
            return new ConsultaRelease { Release = GitHubReleaseUpdate.Parsear(json), CredencialRechazada = envio.CredencialRechazada };
        }
    }
}
