#nullable enable annotations
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Consulta Jira Cloud v3 de solo lectura. Credenciales por solicitud, nunca persistidas.</summary>
    public static class JiraIssueLookup
    {
        public sealed record Incidencia(string Clave, string Titulo, string Estado, string Url);
        private static readonly Regex ClaveValida = new(@"^[A-Z][A-Z0-9]{1,9}-[1-9][0-9]{0,8}$", RegexOptions.CultureInvariant);

        public static string ValidarClave(string? clave)
        {
            var normalizada = (clave ?? "").Trim().ToUpperInvariant();
            if (!ClaveValida.IsMatch(normalizada))
                throw new ArgumentException("La clave de Jira debe tener el formato PROY-123.");
            return normalizada;
        }

        public static Uri ValidarSitio(string? sitio)
        {
            if (!Uri.TryCreate((sitio ?? "").Trim(), UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps ||
                uri.Host.Equals("atlassian.net", StringComparison.OrdinalIgnoreCase) ||
                !uri.Host.EndsWith(".atlassian.net", StringComparison.OrdinalIgnoreCase) ||
                uri.Host.Split('.').Length != 3 ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment) || uri.AbsolutePath != "/" || !uri.IsDefaultPort)
                throw new ArgumentException("Indica la URL HTTPS de Jira Cloud, por ejemplo https://empresa.atlassian.net.");
            return new Uri(uri.GetLeftPart(UriPartial.Authority) + "/");
        }

        public static Uri CrearUrlNavegador(string? sitio, string? clave)
        {
            var baseUri = ValidarSitio(sitio);
            return new Uri(baseUri, "browse/" + ValidarClave(clave));
        }

        public static Uri CrearUrlApi(string? sitio, string? clave)
        {
            var baseUri = ValidarSitio(sitio);
            return new Uri(baseUri, "rest/api/3/issue/" + ValidarClave(clave) + "?fields=summary,status");
        }

        public static Incidencia Parsear(string json, string clave, Uri sitio)
        {
            using var documento = JsonDocument.Parse(json);
            var raiz = documento.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object ||
                !raiz.TryGetProperty("key", out var k) || k.ValueKind != JsonValueKind.String ||
                !string.Equals(k.GetString(), clave, StringComparison.OrdinalIgnoreCase) ||
                !raiz.TryGetProperty("fields", out var fields) || fields.ValueKind != JsonValueKind.Object ||
                !fields.TryGetProperty("summary", out var s) || s.ValueKind != JsonValueKind.String ||
                !fields.TryGetProperty("status", out var status) || status.ValueKind != JsonValueKind.Object ||
                !status.TryGetProperty("name", out var n) || n.ValueKind != JsonValueKind.String)
                throw new FormatException("Jira devolvió datos incompletos para la incidencia.");
            return new Incidencia(clave, s.GetString() ?? "", n.GetString() ?? "",
                CrearUrlNavegador(sitio.AbsoluteUri, clave).AbsoluteUri);
        }

        public static async Task<Incidencia> ConsultarAsync(HttpClient http, string? sitio, string? clave,
            string? correo, string? token, CancellationToken cancellationToken = default)
        {
            var url = CrearUrlApi(sitio, clave);
            if (string.IsNullOrWhiteSpace(correo) || !correo.Trim().Contains('@') ||
                correo.Contains('\r') || correo.Contains('\n'))
                throw new ArgumentException("Indica el correo de tu cuenta Atlassian.");
            if (string.IsNullOrWhiteSpace(token) || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("Introduce un token de API de Atlassian.");
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
            solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var autenticacion = Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim()));
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", autenticacion);
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
                throw new HttpRequestException(respuesta.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "Jira: credenciales inválidas (401).",
                    HttpStatusCode.Forbidden => "Jira: no tienes permiso para consultar esta incidencia (403).",
                    HttpStatusCode.NotFound => "Jira: incidencia no encontrada o sin acceso (404).",
                    (HttpStatusCode)429 => "Jira: límite de peticiones alcanzado (429).",
                    _ => $"Jira devolvió HTTP {(int)respuesta.StatusCode}."
                }, null, respuesta.StatusCode);
            var json = await respuesta.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return Parsear(json, ValidarClave(clave), ValidarSitio(sitio));
        }
    }
}
