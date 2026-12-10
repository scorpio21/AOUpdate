using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class GitHubReleaseClient
    {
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

        public static void ValidarRespuestaInstalador(HttpResponseMessage respuesta)
        {
            switch (respuesta.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    throw new InvalidOperationException("HTTP 401: credencial de GitHub no válida o caducada.");
                case HttpStatusCode.Forbidden:
                    throw new InvalidOperationException("HTTP 403: comprueba permisos Contents: Read y acceso al repositorio, o límites de GitHub.");
                case HttpStatusCode.NotFound:
                    throw new InvalidOperationException("HTTP 404: instalador no encontrado o token sin acceso al repositorio privado.");
            }
            respuesta.EnsureSuccessStatusCode();
            var tipo = respuesta.Content.Headers.ContentType?.MediaType;
            if (tipo != null && (tipo.Contains("json", StringComparison.OrdinalIgnoreCase) || tipo.Contains("html", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("GitHub no devolvió el archivo binario del instalador.");
        }

        public static async Task<GitHubReleaseInfo> ObtenerUltimaAsync(string token, CancellationToken cancelacion)
        {
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true });
            http.Timeout = TimeSpan.FromSeconds(15);
            using var respuesta = await HttpRetryClient.EnviarGetAsync(http, () =>
            {
                var req = new HttpRequestMessage(HttpMethod.Get, GitHubReleaseUpdate.ApiLatest);
                req.Headers.UserAgent.ParseAdd("AOUpdate-UpdateChecker/1.0");
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                if (!string.IsNullOrWhiteSpace(token))
                    req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                return req;
            }, cancelacion).ConfigureAwait(false);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException("No hay Releases publicadas o el repositorio es privado y no tienes acceso con el token guardado.");
            respuesta.EnsureSuccessStatusCode();
            var json = await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false);
            return GitHubReleaseUpdate.Parsear(json);
        }
    }
}
