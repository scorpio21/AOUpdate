#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// <summary>Creación de incidencias Jira Cloud. Nunca envía cambios sin confirmación de la interfaz.</summary>
    public static class JiraIssueCreation
    {
        public sealed record Tipo(string Id, string Nombre);
        private static readonly Regex Proyecto = new(@"^[A-Za-z][A-Za-z0-9_]{1,19}$", RegexOptions.CultureInvariant);
        private static readonly Regex TipoId = new(@"^[0-9]{1,20}$", RegexOptions.CultureInvariant);

        public static string ValidarProyecto(string? proyecto)
        {
            var valor = (proyecto ?? "").Trim().ToUpperInvariant();
            if (!Proyecto.IsMatch(valor)) throw new ArgumentException("Indica una clave de proyecto Jira válida.");
            return valor;
        }

        public static Uri UrlTipos(string sitio, string proyecto) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/createmeta/" + ValidarProyecto(proyecto) + "/issuetypes?maxResults=100");

        public static Uri UrlCrear(string sitio) => new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue");

        public static IReadOnlyList<Tipo> ParsearTipos(string json)
        {
            using var documento = JsonDocument.Parse(json);
            if (!documento.RootElement.TryGetProperty("issueTypes", out var tipos) || tipos.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió los tipos de incidencia.");
            var resultado = new List<Tipo>();
            foreach (var item in tipos.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) continue;
                if (item.TryGetProperty("subtask", out var sub) && sub.ValueKind == JsonValueKind.True) continue;
                if (item.TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String &&
                    item.TryGetProperty("name", out var nombre) && nombre.ValueKind == JsonValueKind.String &&
                    TipoId.IsMatch(id.GetString() ?? "") && !string.IsNullOrWhiteSpace(nombre.GetString()))
                    resultado.Add(new Tipo(id.GetString()!, nombre.GetString()!));
            }
            return resultado;
        }

        public static string CuerpoCrear(string proyecto, string tipoId, string? resumen, string? descripcion)
        {
            var clave = ValidarProyecto(proyecto);
            if (!TipoId.IsMatch(tipoId ?? "")) throw new ArgumentException("Selecciona un tipo de incidencia válido.");
            var titulo = (resumen ?? "").Trim();
            if (titulo.Length == 0 || titulo.Length > 255 || titulo.Any(char.IsControl))
                throw new ArgumentException("El resumen debe tener entre 1 y 255 caracteres y ocupar una sola línea.");
            var detalles = (descripcion ?? "").Trim();
            if (detalles.Length > 30000) throw new ArgumentException("La descripción supera los 30 000 caracteres.");
            // Jira API v3 requiere ADF, no una cadena, para la descripción.
            var lineas = detalles.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var contenido = lineas.Select(linea => new
            {
                type = "paragraph",
                content = linea.Length == 0 ? Array.Empty<object>() : new object[] { new { type = "text", text = linea } }
            }).ToArray();
            var campos = new Dictionary<string, object>
            {
                ["project"] = new { key = clave },
                ["issuetype"] = new { id = tipoId },
                ["summary"] = titulo
            };
            if (detalles.Length != 0) campos["description"] = new { type = "doc", version = 1, content = contenido };
            return JsonSerializer.Serialize(new { fields = campos });
        }

        public static string ParsearClave(string json)
        {
            using var documento = JsonDocument.Parse(json);
            if (documento.RootElement.ValueKind != JsonValueKind.Object ||
                !documento.RootElement.TryGetProperty("key", out var clave) || clave.ValueKind != JsonValueKind.String)
                throw new FormatException("Jira creó la incidencia, pero no devolvió su clave.");
            return JiraIssueLookup.ValidarClave(clave.GetString());
        }

        private static void Autenticar(HttpRequestMessage peticion, string correo, string token)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Any(char.IsControl) ||
                string.IsNullOrWhiteSpace(token) || token.Any(char.IsControl))
                throw new ArgumentException("Credenciales Jira incorrectas.");
            peticion.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(
                Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
            peticion.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private static void Comprobar(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode) return;
            throw new HttpRequestException(respuesta.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira rechazó los campos. Comprueba el proyecto, tipo y campos obligatorios (400).",
                HttpStatusCode.Unauthorized => "Las credenciales Jira no son válidas (401).",
                HttpStatusCode.Forbidden => "No tienes permisos para crear incidencias (403).",
                HttpStatusCode.NotFound => "No se encontró el proyecto o el recurso Jira (404).",
                (HttpStatusCode)429 => "Jira ha limitado las peticiones (429).",
                _ => "Jira devolvió HTTP " + (int)respuesta.StatusCode + "."
            });
        }

        public static async Task<IReadOnlyList<Tipo>> TiposAsync(HttpClient cliente, string sitio, string correo,
            string token, string proyecto, CancellationToken cancelacion = default)
        {
            using var peticion = new HttpRequestMessage(HttpMethod.Get, UrlTipos(sitio, proyecto));
            Autenticar(peticion, correo, token);
            using var respuesta = await cliente.SendAsync(peticion, cancelacion).ConfigureAwait(false);
            Comprobar(respuesta);
            return ParsearTipos(await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false));
        }

        public static async Task<string> CrearAsync(HttpClient cliente, string sitio, string correo, string token,
            string proyecto, string tipoId, string resumen, string descripcion, CancellationToken cancelacion = default)
        {
            var cuerpo = CuerpoCrear(proyecto, tipoId, resumen, descripcion);
            using var peticion = new HttpRequestMessage(HttpMethod.Post, UrlCrear(sitio));
            Autenticar(peticion, correo, token);
            peticion.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            using var respuesta = await cliente.SendAsync(peticion, cancelacion).ConfigureAwait(false);
            Comprobar(respuesta);
            return ParsearClave(await respuesta.Content.ReadAsStringAsync(cancelacion).ConfigureAwait(false));
        }
    }
}
