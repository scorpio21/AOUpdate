#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Consulta y publicación de comentarios Jira Cloud v3.</summary>
    public static class JiraIssueComments
    {
        public sealed record Comentario(string Autor, string Fecha, string Texto)
        {
            public string Id { get; init; } = "";
            public string AutorId { get; init; } = "";
        }
        public sealed record Resultado(IReadOnlyList<Comentario> Comentarios, int Total);

        public static Uri CrearUrlApi(string? sitio, string? clave)
            => new(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/comment?startAt=0&maxResults=50");

        /// <summary>Prepara un comentario de texto plano usando Atlassian Document Format (ADF).</summary>
        public static string CrearCuerpoPublicacion(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("Escribe un comentario antes de publicarlo.");
            var normalizado = texto.Replace("\r\n", "\n").Replace('\r', '\n').Trim();
            if (normalizado.Length > 10000)
                throw new ArgumentException("El comentario no puede superar los 10.000 caracteres.");
            if (normalizado.Any(c => char.IsControl(c) && c != '\n' && c != '\t'))
                throw new ArgumentException("El comentario contiene caracteres de control no permitidos.");
            var parrafos = normalizado.Split('\n')
                .Select(linea => new
                {
                    type = "paragraph",
                    content = linea.Length == 0
                        ? Array.Empty<object>()
                        : new object[] { new { type = "text", text = linea } }
                }).ToArray();
            return JsonSerializer.Serialize(new { body = new { type = "doc", version = 1, content = parrafos } });
        }

        public static async Task PublicarAsync(HttpClient http, string? sitio, string? clave,
            string? correo, string? token, string? texto, CancellationToken cancelacion = default)
        {
            // Validar contenido y destino antes de iniciar la petición HTTP.
            var cuerpo = CrearCuerpoPublicacion(texto);
            var url = CrearUrlApi(sitio, clave);
            ValidarCredenciales(correo, token);
            using var solicitud = new HttpRequestMessage(HttpMethod.Post, url);
            AgregarAutenticacion(solicitud, correo!, token!);
            solicitud.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
                throw new HttpRequestException(respuesta.StatusCode switch
                {
                    HttpStatusCode.BadRequest => "Jira: formato de comentario no válido (400).",
                    HttpStatusCode.Unauthorized => "Jira: credenciales inválidas (401).",
                    HttpStatusCode.Forbidden => "Jira: sin permiso para publicar comentarios (403).",
                    HttpStatusCode.NotFound => "Jira: incidencia no encontrada o sin acceso (404).",
                    (HttpStatusCode)429 => "Jira: límite de peticiones (429).",
                    _ => $"Jira devolvió HTTP {(int)respuesta.StatusCode}."
                });
        }


        /// <summary>Consulta la identidad de Atlassian. Nunca compara nombres visibles o direcciones de correo.</summary>
        public static async Task<string> ConsultarMiCuentaAsync(HttpClient http, string? sitio,
            string? correo, string? token, CancellationToken cancelacion = default)
        {
            var url = new Uri(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/myself");
            ValidarCredenciales(correo, token);
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
            AgregarAutenticacion(solicitud, correo!, token!);
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            ExigirRespuesta(respuesta, "identificar el usuario");
            using var doc = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false));
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                throw new FormatException("Jira no devolvió un usuario válido.");
            var id = LeerCadena(doc.RootElement, "accountId");
            if (string.IsNullOrWhiteSpace(id)) throw new FormatException("Jira no devolvió un accountId válido.");
            return id;
        }

        /// <summary>El identificador de comentario debe ser numérico y nunca se concatena sin validar.</summary>
        public static Uri CrearUrlComentario(string? sitio, string? clave, string? id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length > 32 || !id.All(c => c is >= '0' and <= '9'))
                throw new ArgumentException("Identificador de comentario Jira no válido.");
            return new Uri(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/comment/" + id);
        }

        public static bool EsComentarioPropio(Comentario comentario, string? cuentaId) =>
            !string.IsNullOrWhiteSpace(cuentaId) && !string.IsNullOrWhiteSpace(comentario.Id) &&
            !string.IsNullOrWhiteSpace(comentario.AutorId) &&
            string.Equals(comentario.AutorId, cuentaId, StringComparison.Ordinal);

        /// <summary>Comprueba autoría en Jira antes de editar o eliminar, además del control de la interfaz.</summary>
        private static async Task VerificarAutorAsync(HttpClient http, Uri url, string correo, string token,
            string cuentaId, CancellationToken cancelacion)
        {
            if (string.IsNullOrWhiteSpace(cuentaId)) throw new ArgumentException("No se pudo identificar la cuenta Jira.");
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
            AgregarAutenticacion(solicitud, correo, token);
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            ExigirRespuesta(respuesta, "comprobar la autoría del comentario");
            using var doc = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false));
            if (doc.RootElement.ValueKind != JsonValueKind.Object ||
                !doc.RootElement.TryGetProperty("author", out var autor) || autor.ValueKind != JsonValueKind.Object ||
                !string.Equals(LeerCadena(autor, "accountId"), cuentaId, StringComparison.Ordinal))
                throw new UnauthorizedAccessException("Solo puedes modificar comentarios de tu cuenta de Jira.");
        }

        public static async Task EditarAsync(HttpClient http, string? sitio, string? clave, string? id,
            string? correo, string? token, string? cuentaId, string? texto, CancellationToken cancelacion = default)
        {
            var cuerpo = CrearCuerpoPublicacion(texto);
            var url = CrearUrlComentario(sitio, clave, id);
            ValidarCredenciales(correo, token);
            await VerificarAutorAsync(http, url, correo!, token!, cuentaId ?? "", cancelacion).ConfigureAwait(false);
            using var solicitud = new HttpRequestMessage(HttpMethod.Put, url);
            AgregarAutenticacion(solicitud, correo!, token!);
            solicitud.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            ExigirRespuesta(respuesta, "editar el comentario");
        }

        public static async Task EliminarAsync(HttpClient http, string? sitio, string? clave, string? id,
            string? correo, string? token, string? cuentaId, CancellationToken cancelacion = default)
        {
            var url = CrearUrlComentario(sitio, clave, id);
            ValidarCredenciales(correo, token);
            await VerificarAutorAsync(http, url, correo!, token!, cuentaId ?? "", cancelacion).ConfigureAwait(false);
            using var solicitud = new HttpRequestMessage(HttpMethod.Delete, url);
            AgregarAutenticacion(solicitud, correo!, token!);
            using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
            ExigirRespuesta(respuesta, "eliminar el comentario");
        }

        private static void ExigirRespuesta(HttpResponseMessage respuesta, string accion)
        {
            if (respuesta.IsSuccessStatusCode) return;
            throw new HttpRequestException(respuesta.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira: datos no válidos (400).",
                HttpStatusCode.Unauthorized => "Jira: credenciales inválidas (401).",
                HttpStatusCode.Forbidden => "Jira: no tienes permiso para " + accion + " (403).",
                HttpStatusCode.NotFound => "Jira: incidencia o comentario no encontrado (404).",
                HttpStatusCode.Conflict => "Jira: conflicto al actualizar el comentario (409).",
                (HttpStatusCode)429 => "Jira: límite de peticiones (429).",
                _ => $"Jira devolvió HTTP {(int)respuesta.StatusCode}."
            });
        }

        private static void ValidarCredenciales(string? correo, string? token)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Trim().Contains('@') ||
                correo.Contains('\r') || correo.Contains('\n'))
                throw new ArgumentException("Indica el correo de tu cuenta Atlassian.");
            if (string.IsNullOrWhiteSpace(token) || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("Introduce un token de API de Atlassian.");
        }

        private static void AgregarAutenticacion(HttpRequestMessage solicitud, string correo, string token)
        {
            solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
        }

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
                var id = LeerCadena(item, "id");
                var autorId = item.TryGetProperty("author", out var cuenta) && cuenta.ValueKind == JsonValueKind.Object
                    ? LeerCadena(cuenta, "accountId") : "";
                lista.Add(new Comentario(autor, fecha, cuerpo) { Id = id, AutorId = autorId });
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
            ValidarCredenciales(correo, token);
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, url);
            AgregarAutenticacion(solicitud, correo!, token!);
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
