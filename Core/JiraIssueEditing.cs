#nullable enable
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
    /// <summary>Lee y actualiza exclusivamente resumen y descripción en Jira Cloud v3.</summary>
    public static class JiraIssueEditing
    {
        public sealed record Datos(string Clave, string Resumen, string Descripcion, bool DescripcionEditable);

        public static Uri UrlEdicion(string sitio, string clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave));

        public static Uri UrlConsulta(string sitio, string clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "?fields=summary,description");

        public static Datos Parsear(string json, string clave)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var validada = JiraIssueLookup.ValidarClave(clave);
            if (!root.TryGetProperty("key", out var key) || !string.Equals(key.GetString(), validada, StringComparison.OrdinalIgnoreCase) ||
                !root.TryGetProperty("fields", out var fields) || fields.ValueKind != JsonValueKind.Object ||
                !fields.TryGetProperty("summary", out var summary) || summary.ValueKind != JsonValueKind.String)
                throw new FormatException("La respuesta de Jira no contiene los datos de la incidencia solicitada.");
            var texto = "";
            var editable = true;
            if (fields.TryGetProperty("description", out var description) && description.ValueKind != JsonValueKind.Null)
            {
                if (description.ValueKind != JsonValueKind.Object ||
                    !description.TryGetProperty("type", out var tipo) || tipo.GetString() != "doc" ||
                    !description.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
                    throw new FormatException("Jira devolvió una descripción con formato inesperado.");
                var parrafos = new List<string>();
                foreach (var parrafo in content.EnumerateArray())
                {
                    if (parrafo.ValueKind != JsonValueKind.Object || !parrafo.TryGetProperty("type", out var t) || t.GetString() != "paragraph")
                    { editable = false; continue; }
                    var sb = new StringBuilder();
                    if (parrafo.TryGetProperty("content", out var partes) && partes.ValueKind == JsonValueKind.Array)
                        foreach (var parte in partes.EnumerateArray())
                        {
                            if (!parte.TryGetProperty("type", out var pt)) { editable = false; continue; }
                            if (pt.GetString() == "hardBreak") sb.Append('\n');
                            else if (pt.GetString() == "text" && parte.TryGetProperty("text", out var valor) && valor.ValueKind == JsonValueKind.String)
                            {
                                if (parte.TryGetProperty("marks", out var marks) && marks.ValueKind == JsonValueKind.Array && marks.GetArrayLength() > 0) editable = false;
                                sb.Append(valor.GetString());
                            }
                            else editable = false;
                        }
                    parrafos.Add(sb.ToString());
                }
                texto = string.Join("\n", parrafos);
            }
            return new Datos(validada, summary.GetString() ?? "", texto, editable);
        }

        public static string CuerpoActualizar(string? resumenNuevo, string? descripcionNueva, bool actualizarResumen, bool actualizarDescripcion)
        {
            if (!actualizarResumen && !actualizarDescripcion) throw new ArgumentException("No hay cambios para guardar.");
            var campos = new Dictionary<string, object>();
            if (actualizarResumen)
            {
                var resumen = (resumenNuevo ?? "").Trim();
                if (resumen.Length == 0 || resumen.Length > 255 || resumen.Any(char.IsControl))
                    throw new ArgumentException("El resumen debe tener entre 1 y 255 caracteres en una sola línea.");
                campos["summary"] = resumen;
            }
            if (actualizarDescripcion)
            {
                var descripcion = (descripcionNueva ?? "").Replace("\r\n", "\n").Replace('\r', '\n');
                if (descripcion.Length > 30000) throw new ArgumentException("La descripción supera los 30 000 caracteres.");
                campos["description"] = new
                {
                    type = "doc", version = 1,
                    content = descripcion.Split('\n').Select(linea => new
                    {
                        type = "paragraph",
                        content = linea.Length == 0 ? Array.Empty<object>() : new object[] { new { type = "text", text = linea } }
                    }).ToArray()
                };
            }
            return JsonSerializer.Serialize(new { fields = campos });
        }

        private static void Autenticar(HttpRequestMessage solicitud, string correo, string token)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Any(char.IsControl) ||
                string.IsNullOrWhiteSpace(token) || token.Any(char.IsControl))
                throw new ArgumentException("Credenciales Jira no válidas.");
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
            solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private static void Comprobar(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode) return;
            throw new HttpRequestException(respuesta.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira rechazó la edición. Comprueba los campos y permisos (400).",
                HttpStatusCode.Unauthorized => "Credenciales Jira inválidas (401).",
                HttpStatusCode.Forbidden => "No tienes permiso para editar esta incidencia (403).",
                HttpStatusCode.NotFound => "La incidencia no existe o no está disponible (404).",
                (HttpStatusCode)429 => "Jira ha limitado las peticiones (429).",
                _ => "Jira devolvió HTTP " + (int)respuesta.StatusCode + "."
            });
        }

        public static async Task<Datos> ConsultarAsync(HttpClient http, string sitio, string correo, string token,
            string clave, CancellationToken ct = default)
        {
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, UrlConsulta(sitio, clave));
            Autenticar(solicitud, correo, token);
            using var respuesta = await http.SendAsync(solicitud, ct).ConfigureAwait(false);
            Comprobar(respuesta);
            return Parsear(await respuesta.Content.ReadAsStringAsync(ct).ConfigureAwait(false), clave);
        }

        public static async Task ActualizarAsync(HttpClient http, string sitio, string correo, string token, string clave,
            string? resumen, string? descripcion, bool cambiarResumen, bool cambiarDescripcion, CancellationToken ct = default)
        {
            var cuerpo = CuerpoActualizar(resumen, descripcion, cambiarResumen, cambiarDescripcion);
            using var solicitud = new HttpRequestMessage(HttpMethod.Put, UrlEdicion(sitio, clave));
            Autenticar(solicitud, correo, token);
            solicitud.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            using var respuesta = await http.SendAsync(solicitud, ct).ConfigureAwait(false);
            Comprobar(respuesta);
        }
    }
}
