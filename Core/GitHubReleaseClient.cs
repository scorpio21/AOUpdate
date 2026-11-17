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
