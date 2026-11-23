#nullable enable
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    // Issue #20, fase 1: consulta de PR/MR; nunca escribe ni guarda tokens.
    public static class ReviewRequestApi
    {
        public sealed record Solicitud(int Numero, string Titulo, string Autor, string Estado,
            string RamaOrigen, string RamaDestino, string Url, bool Borrador);

        public static string ValidarRuta(string ruta)
        {
            var limpia = (ruta ?? "").Trim().Trim('/');
            if (limpia.Length < 3 || limpia.Length > 300 || limpia.Contains("..") ||
                !Regex.IsMatch(limpia, @"^[a-zA-Z0-9_.-]+(?:/[a-zA-Z0-9_.-]+)+$"))
                throw new ArgumentException("Indica un proyecto válido: usuario/repositorio o grupo/proyecto.");
            return limpia;
        }

        public static Uri CrearUrl(bool gitLab, string servidor, string ruta, bool abiertas, int pagina = 1)
        {
            ruta = ValidarRuta(ruta);
            if (pagina < 1 || pagina > 5) throw new ArgumentOutOfRangeException(nameof(pagina));
            if (!gitLab)
            {
                if (ruta.Split('/').Length != 2)
                    throw new ArgumentException("GitHub requiere usuario/repositorio.");
                return new Uri($"https://api.github.com/repos/{ruta}/pulls?state={(abiertas ? "open" : "closed")}&per_page=30&page={pagina}");
            }
            var baseUri = GitLabApi.ApiBase(servidor);
            return new Uri(baseUri, $"projects/{Uri.EscapeDataString(ruta)}/merge_requests?state={(abiertas ? "opened" : "closed")}&per_page=30&page={pagina}");
        }

        public static List<Solicitud> Leer(string json, bool gitLab)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("La respuesta no contiene una lista de solicitudes.");
            var resultado = new List<Solicitud>();
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) throw new FormatException("Solicitud no válida.");
                static string Texto(JsonElement el, string clave) => el.TryGetProperty(clave, out var x) &&
                    x.ValueKind == JsonValueKind.String ? x.GetString() ?? "" : "";
                static string Anidado(JsonElement el, string objeto, string clave) =>
                    el.TryGetProperty(objeto, out var x) && x.ValueKind == JsonValueKind.Object ? Texto(x, clave) : "";
                var numClave = gitLab ? "iid" : "number";
                if (!item.TryGetProperty(numClave, out var n) || n.ValueKind != JsonValueKind.Number || !n.TryGetInt32(out var numero) || numero < 1)
                    throw new FormatException("Solicitud sin número válido.");
                var url = Texto(item, gitLab ? "web_url" : "html_url");
                if (!UrlSegura(url, gitLab)) throw new FormatException("Solicitud con URL no segura.");
                var titulo = Texto(item, "title");
                if (string.IsNullOrWhiteSpace(titulo)) throw new FormatException("Solicitud sin título.");
                var autor = Anidado(item, gitLab ? "author" : "user", gitLab ? "username" : "login");
                var estado = Texto(item, "state");
                var origen = gitLab ? Texto(item, "source_branch") : Anidado(item, "head", "ref");
                var destino = gitLab ? Texto(item, "target_branch") : Anidado(item, "base", "ref");
                bool borrador = item.TryGetProperty(gitLab ? "draft" : "draft", out var d) &&
                    d.ValueKind == JsonValueKind.True;
                resultado.Add(new Solicitud(numero, titulo, autor, estado, origen, destino, url, borrador));
            }
            return resultado;
        }

        public static bool UrlSegura(string url, bool gitLab) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == "https" &&
            string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Fragment) &&
            (gitLab || uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase));

        // GitHub y GitLab pueden responder 404 tanto para proyectos inexistentes como privados.
        // Nunca inferir que un repositorio es privado solo a partir del código HTTP.
        public static string MensajeErrorHttp(HttpStatusCode estado, bool gitLab, bool tieneToken)
        {
            string proveedor = gitLab ? "GitLab" : "GitHub";
            string permiso = gitLab ? "read_api" : "Pull requests: Read";
            return estado switch
            {
                HttpStatusCode.Unauthorized => $"Autenticación rechazada por {proveedor} (401). Comprueba que el token es válido y no ha caducado.",
                HttpStatusCode.Forbidden => $"Acceso denegado por {proveedor} (403). Comprueba los permisos del token (por ejemplo, {permiso}) y los límites de la API.",
                HttpStatusCode.NotFound when !tieneToken =>
                    $"No se encontró el proyecto o no tienes acceso (404). Si es privado, introduce un token de {proveedor} con permiso de lectura ({permiso}).",
                HttpStatusCode.NotFound =>
                    $"No se encontró el proyecto o el token no tiene acceso (404). Comprueba la ruta, el acceso al repositorio y el permiso {permiso}.",
                _ => $"Error HTTP {(int)estado} consultando solicitudes en {proveedor}."
            };
        }

        public static async Task<List<Solicitud>> ListarAsync(HttpClient http, bool gitLab, string servidor,
            string ruta, string token, bool abiertas, CancellationToken ct, Action<DateTimeOffset>? alDetectarVencimiento = null)
        {
            if (!string.IsNullOrEmpty(token) && (token.Length > 2048 || token.IndexOfAny(new[] { '\r', '\n' }) >= 0))
                throw new ArgumentException("Token no válido.");
            var lista = new List<Solicitud>();
            for (int pagina = 1; pagina <= 5; pagina++)
            {
                var url = CrearUrl(gitLab, servidor, ruta, abiertas, pagina);
                using var respuesta = await HttpRetryClient.EnviarGetAsync(http, () =>
                {
                    var req = new HttpRequestMessage(HttpMethod.Get, url);
                    req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
                    if (gitLab)
                    {
                        if (!string.IsNullOrWhiteSpace(token)) req.Headers.Add("PRIVATE-TOKEN", token.Trim());
                    }
                    else
                    {
                        req.Headers.Accept.ParseAdd("application/vnd.github+json");
                        if (!string.IsNullOrWhiteSpace(token))
                            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Trim());
                    }
                    return req;
                }, ct).ConfigureAwait(false);
                if (!respuesta.IsSuccessStatusCode)
                    throw new HttpRequestException(MensajeErrorHttp(respuesta.StatusCode, gitLab,
                        !string.IsNullOrWhiteSpace(token)), null, respuesta.StatusCode);
                var json = await respuesta.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                var lote = Leer(json, gitLab);
                lista.AddRange(lote);
                // Solo tras validar una respuesta correcta. La fecha no se persiste.
                if (!gitLab && alDetectarVencimiento != null)
                {
                    var fecha = TokenExpiryPolicy.LeerGitHub(respuesta, !string.IsNullOrWhiteSpace(token));
                    if (fecha.HasValue) alDetectarVencimiento(fecha.Value);
                }
                if (lote.Count < 30) break;
            }
            return lista;
        }
    }
}
