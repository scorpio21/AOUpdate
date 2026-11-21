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
    /// <summary>Búsqueda Jira Cloud con JQL parametrizado de forma restrictiva y paginación por token.</summary>
    public static class JiraIssueSearch
    {
        public sealed record Filtros(string Proyecto, string Estado, string Asignacion, string Etiqueta, string Texto);
        public sealed record Resultado(string Clave, string Resumen, string Estado, string Asignado,
            string Prioridad, string Etiquetas, string Actualizado);
        public sealed record Pagina(IReadOnlyList<Resultado> Incidencias, string? SiguienteToken, bool EsUltima);

        private static readonly Regex ProyectoRegex = new(@"^[A-Za-z][A-Za-z0-9_]{1,19}$", RegexOptions.CultureInvariant);
        private static readonly Regex EtiquetaRegex = new(@"^[A-Za-z0-9_][A-Za-z0-9_.-]{0,79}$", RegexOptions.CultureInvariant);
        private static readonly Regex TokenRegex = new(@"^[A-Za-z0-9_\-+=/.]{1,4096}$", RegexOptions.CultureInvariant);

        private static string Literal(string? s, string nombre, int max)
        {
            var v = (s ?? "").Trim();
            if (v.Length > max || v.Contains('\r') || v.Contains('\n') || v.Any(c => char.IsControl(c)))
                throw new ArgumentException($"{nombre}: valor no válido.");
            return "\"" + v.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        }

        public static string ConstruirJql(Filtros filtros)
        {
            var clausulas = new List<string>();
            var proyecto = (filtros.Proyecto ?? "").Trim();
            if (proyecto.Length != 0)
            {
                if (!ProyectoRegex.IsMatch(proyecto)) throw new ArgumentException("Proyecto Jira no válido.");
                clausulas.Add("project = " + Literal(proyecto.ToUpperInvariant(), "Proyecto", 20));
            }
            var estado = (filtros.Estado ?? "").Trim();
            if (estado.Length != 0) clausulas.Add("status = " + Literal(estado, "Estado", 100));
            if (filtros.Asignacion == "Yo") clausulas.Add("assignee = currentUser()");
            else if (filtros.Asignacion == "Sin asignar") clausulas.Add("assignee IS EMPTY");
            else if (!string.IsNullOrWhiteSpace(filtros.Asignacion) && filtros.Asignacion != "Todos")
                throw new ArgumentException("Filtro de asignación no válido.");
            var etiqueta = (filtros.Etiqueta ?? "").Trim();
            if (etiqueta.Length != 0)
            {
                if (!EtiquetaRegex.IsMatch(etiqueta)) throw new ArgumentException("Etiqueta Jira no válida.");
                clausulas.Add("labels = " + Literal(etiqueta, "Etiqueta", 80));
            }
            var texto = (filtros.Texto ?? "").Trim();
            if (texto.Length != 0) clausulas.Add("text ~ " + Literal(texto, "Texto", 100));
            return (clausulas.Count == 0 ? "" : string.Join(" AND ", clausulas) + " ") + "ORDER BY updated DESC";
        }

        public static Uri UrlBusqueda(string? sitio) => new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/search/jql");

        public static string CuerpoBusqueda(Filtros filtros, string? token = null)
        {
            if (!string.IsNullOrEmpty(token) && !TokenRegex.IsMatch(token))
                throw new ArgumentException("Token de paginación Jira no válido.");
            var datos = new Dictionary<string, object>
            {
                ["jql"] = ConstruirJql(filtros),
                ["fields"] = new[] { "summary", "status", "assignee", "priority", "labels", "updated" },
                ["maxResults"] = 50
            };
            if (!string.IsNullOrEmpty(token)) datos["nextPageToken"] = token;
            return JsonSerializer.Serialize(datos);
        }

        private static string Cadena(JsonElement objeto, string campo)
            => objeto.ValueKind == JsonValueKind.Object && objeto.TryGetProperty(campo, out var v) && v.ValueKind == JsonValueKind.String
                ? v.GetString() ?? "" : "";

        private static string Nombre(JsonElement campos, string campo)
        {
            if (campos.ValueKind != JsonValueKind.Object || !campos.TryGetProperty(campo, out var v) || v.ValueKind != JsonValueKind.Object)
                return "";
            return Cadena(v, campo == "assignee" ? "displayName" : "name");
        }

        public static Pagina Parsear(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var raiz = doc.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object || !raiz.TryGetProperty("issues", out var issues) || issues.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió una lista de incidencias válida.");
            var lista = new List<Resultado>();
            foreach (var issue in issues.EnumerateArray())
            {
                var clave = Cadena(issue, "key");
                if (clave.Length == 0 || !issue.TryGetProperty("fields", out var f) || f.ValueKind != JsonValueKind.Object)
                    continue;
                var etiquetas = new List<string>();
                if (f.TryGetProperty("labels", out var arr) && arr.ValueKind == JsonValueKind.Array)
                    foreach (var etiqueta in arr.EnumerateArray())
                        if (etiqueta.ValueKind == JsonValueKind.String) etiquetas.Add(etiqueta.GetString() ?? "");
                lista.Add(new Resultado(clave, Cadena(f, "summary"), Nombre(f, "status"),
                    Nombre(f, "assignee"), Nombre(f, "priority"), string.Join(", ", etiquetas), Cadena(f, "updated")));
            }
            var siguiente = Cadena(raiz, "nextPageToken");
            var ultima = raiz.TryGetProperty("isLast", out var isLast) && isLast.ValueKind == JsonValueKind.True;
            return new Pagina(lista, string.IsNullOrEmpty(siguiente) ? null : siguiente, ultima || string.IsNullOrEmpty(siguiente));
        }

        public static async Task<Pagina> BuscarAsync(HttpClient http, string sitio, string correo, string token,
            Filtros filtros, string? siguiente = null, CancellationToken ct = default)
        {
            var url = UrlBusqueda(sitio);
            var cuerpo = CuerpoBusqueda(filtros, siguiente);
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Contains('\r') || correo.Contains('\n') ||
                string.IsNullOrWhiteSpace(token) || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("Introduce las credenciales Jira válidas.");
            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
            req.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode) throw new HttpRequestException(resp.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira rechazó los filtros JQL (400).",
                HttpStatusCode.Unauthorized => "Credenciales de Jira incorrectas (401).",
                HttpStatusCode.Forbidden => "No tienes permiso para buscar incidencias (403).",
                (HttpStatusCode)429 => "Jira ha limitado las peticiones (429).",
                _ => "Jira devolvió HTTP " + (int)resp.StatusCode + "."
            });
            return Parsear(await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        }
    }
}
