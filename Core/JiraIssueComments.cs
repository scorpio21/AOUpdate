#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Consulta de comentarios Jira Cloud v3 (solo lectura).</summary>
    public static class JiraIssueComments
    {
        public sealed record Comentario(string Autor, string Fecha, string Texto);
        public sealed record Resultado(IReadOnlyList<Comentario> Comentarios, int Total);

        public static Uri CrearUrlApi(string? sitio, string? clave)
            => new(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/comment?startAt=0&maxResults=50");

        public static Resultado Parsear(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var raiz = doc.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object ||
                !raiz.TryGetProperty("comments", out var items) || items.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió una lista válida de comentarios.");
            int total = items.GetArrayLength();
            if (raiz.TryGetProperty("total", out var valorTotal) && valorTotal.ValueKind == JsonValueKind.Number &&
                valorTotal.TryGetInt32(out int n) && n >= 0) total = n;
            var lista = new List<Comentario>();
            foreach (var item in items.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) continue;
                var autor = "Usuario desconocido";
                if (item.TryGetProperty("author", out var a) && a.ValueKind == JsonValueKind.Object &&
                    a.TryGetProperty("displayName", out var d) && d.ValueKind == JsonValueKind.String)
                    autor = d.GetString() ?? autor;
                var fecha = LeerCadena(item, "created");
                var cuerpo = "";
                if (item.TryGetProperty("body", out var b))
                {
                    if (b.ValueKind == JsonValueKind.String) cuerpo = b.GetString() ?? "";
                    else if (b.ValueKind == JsonValueKind.Object)
                    {
                        var texto = new StringBuilder();
                        ExtraerTextoAdf(b, texto, 0);
                        cuerpo = texto.ToString().Trim();
                    }
                }
                lista.Add(new Comentario(autor, fecha, cuerpo));
            }
            return new Resultado(lista, total);
        }

        private static string LeerCadena(JsonElement objeto, string nombre) =>
            objeto.TryGetProperty(nombre, out var valor) && valor.ValueKind == JsonValueKind.String
                ? valor.GetString() ?? "" : "";

        // Jira Cloud representa el contenido como Atlassian Document Format (ADF).
        private static void ExtraerTextoAdf(JsonElement elemento, StringBuilder texto, int profundidad)
        {
            if (profundidad > 24 || texto.Length >= 16000 || elemento.ValueKind != JsonValueKind.Object) return;
            var tipo = LeerCadena(elemento, "type");
            if (tipo == "text")
            {
                var cadena = LeerCadena(elemento, "text");
                texto.Append(cadena.AsSpan(0, Math.Min(cadena.Length, 16000 - texto.Length)));
                return;
            }
            if (tipo == "hardBreak") { texto.AppendLine(); return; }
            if (elemento.TryGetProperty("content", out var contenido) && contenido.ValueKind == JsonValueKind.Array)
            {
                foreach (var hijo in contenido.EnumerateArray())
                {
                    if (texto.Length >= 16000) break;
                    ExtraerTextoAdf(hijo, texto, profundidad + 1);
                }
            }
            if ((tipo is "paragraph" or "heading" or "listItem") && texto.Length < 16000)
                texto.AppendLine();
        }

        public static async Task<Resultado> ConsultarAsync(HttpClient http, string? sitio, string? clave,
            string? correo, string? token, CancellationToken cancelacion = default)
        {
            var url = CrearUrlApi(sitio, clave);
            if (string.IsNullOrWhiteSpace(correo) || !correo.Trim().Contains('@') ||
                correo.Contains('\r') || correo.Contains('\n'))
                throw new ArgumentException("Indica el correo de tu cuenta Atlassian.");
            if (string.IsNullOrWhiteSpace(token) || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("Introduce un token de API de Atlassian.");
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
            solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
                throw new HttpRequestException(respuesta.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "Jira: credenciales inválidas (401).",
                    HttpStatusCode.Forbidden => "Jira: sin permiso para leer comentarios (403).",
                    HttpStatusCode.NotFound => "Jira: incidencia no encontrada o sin acceso (404).",
                    (HttpStatusCode)429 => "Jira: límite de peticiones (429).",
                    _ => $"Jira devolvió HTTP {(int)respuesta.StatusCode}."
                });
            var json = await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false);
            return Parsear(json);
        }
    }
}
