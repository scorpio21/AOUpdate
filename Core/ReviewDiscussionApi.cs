using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    // Issue #20, fase 2. Consultas GET exclusivamente: nunca se envían comentarios ni aprobaciones.
    public static class ReviewDiscussionApi
    {
        public sealed record Entrada(string Tipo, string Autor, string Estado, string Texto, DateTimeOffset? Fecha);

        public static IReadOnlyList<Uri> CrearUrls(bool gitLab, string servidor, string proyecto, int numero)
        {
            proyecto = ReviewRequestApi.ValidarRuta(proyecto);
            if (numero <= 0) throw new ArgumentOutOfRangeException(nameof(numero));
            if (!gitLab)
            {
                if (proyecto.Split('/').Length != 2) throw new ArgumentException("GitHub requiere usuario/repositorio.");
                var baseUrl = $"https://api.github.com/repos/{proyecto}/";
                return new[]
                {
                    new Uri(baseUrl + $"issues/{numero}/comments?per_page=100"),
                    new Uri(baseUrl + $"pulls/{numero}/reviews?per_page=100")
                };
            }
            var baseUri = GitLabApi.ApiBase(servidor);
            var ruta = $"projects/{Uri.EscapeDataString(proyecto)}/merge_requests/{numero}/";
            return new[] { new Uri(baseUri, ruta + "notes?per_page=100&sort=asc") };
        }

        public static IReadOnlyList<Entrada> Leer(string json, bool gitLab, bool revisiones = false)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("La API no devolvió una lista de comentarios.");
            var resultado = new List<Entrada>();
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) throw new FormatException("Entrada no válida.");
                if (gitLab && item.TryGetProperty("system", out var system) && system.ValueKind == JsonValueKind.True)
                    continue;
                var autor = Anidado(item, gitLab ? "author" : "user", gitLab ? "username" : "login");
                var cuerpo = Texto(item, "body");
                var estado = revisiones ? Texto(item, "state").ToUpperInvariant() : "";
                if (revisiones && estado != "APPROVED" && estado != "CHANGES_REQUESTED" &&
                    estado != "COMMENTED" && estado != "DISMISSED" && estado != "PENDING")
                    estado = "REVISIÓN";
                var fechaTexto = Texto(item, revisiones ? "submitted_at" : "created_at");
                DateTimeOffset? fecha = DateTimeOffset.TryParse(fechaTexto, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var dt) ? dt : null;
                if (cuerpo.Length > 100000) cuerpo = cuerpo[..100000] + "…";
                resultado.Add(new Entrada(revisiones ? "Revisión" : "Comentario", autor, estado, cuerpo, fecha));
            }
            return resultado;
        }

        public static async Task<IReadOnlyList<Entrada>> ConsultarAsync(HttpClient http, bool gitLab,
            string servidor, string proyecto, int numero, string token, CancellationToken ct)
        {
            if (http == null) throw new ArgumentNullException(nameof(http));
            if (token != null && (token.Length > 2048 || token.IndexOfAny(new[] { '\r', '\n' }) >= 0))
                throw new ArgumentException("Token no válido.");
            var entradas = new List<Entrada>();
            var urls = CrearUrls(gitLab, servidor, proyecto, numero);
            for (int i = 0; i < urls.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                Uri url = urls[i];
                using var response = await HttpRetryClient.EnviarGetAsync(http, () =>
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
                    if (gitLab)
                    {
                        if (!string.IsNullOrWhiteSpace(token)) request.Headers.Add("PRIVATE-TOKEN", token.Trim());
                    }
                    else
                    {
                        request.Headers.Accept.ParseAdd("application/vnd.github+json");
                        if (!string.IsNullOrWhiteSpace(token))
                            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Trim());
                    }
                    return request;
                }, ct).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new HttpRequestException(ReviewRequestApi.MensajeErrorHttp(response.StatusCode, gitLab,
                        !string.IsNullOrWhiteSpace(token)), null, response.StatusCode);
                var contenido = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                entradas.AddRange(Leer(contenido, gitLab, !gitLab && i == 1));
            }
            return entradas.OrderBy(x => x.Fecha ?? DateTimeOffset.MinValue).ToList();
        }

        private static string Texto(JsonElement element, string key) =>
            element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? "" : "";
        private static string Anidado(JsonElement item, string obj, string key) =>
            item.TryGetProperty(obj, out var value) && value.ValueKind == JsonValueKind.Object
                ? Texto(value, key) : "";
    }
}
