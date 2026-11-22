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
    /// <summary>Gestión de transiciones y responsables de Jira Cloud. Cambios solo por acción explícita.</summary>
    public static class JiraIssueManagement
    {
        public sealed record Transicion(string Id, string Nombre, string EstadoDestino);
        public sealed record Usuario(string CuentaId, string Nombre);
        public sealed record DatosIssue(string Estado, string Asignado, string CuentaId);
        public sealed record Prioridad(string Id, string Nombre)
        {
            public override string ToString() => Nombre;
        }

        public static Uri UrlPrioridades(string? sitio) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/priority");

        public static Uri UrlPrioridadActual(string? sitio, string? clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "?fields=priority");

        public static IReadOnlyList<Prioridad> ParsearPrioridades(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió una lista válida de prioridades.");
            var lista = new List<Prioridad>();
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object) continue;
                var id = Leer(item, "id");
                var nombre = Leer(item, "name");
                if (IdPrioridadValido(id) && !string.IsNullOrWhiteSpace(nombre))
                    lista.Add(new Prioridad(id, nombre));
            }
            return lista;
        }

        public static Prioridad? ParsearPrioridadActual(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("fields", out var fields) || fields.ValueKind != JsonValueKind.Object ||
                !fields.TryGetProperty("priority", out var priority))
                throw new FormatException("Jira no devolvió el campo prioridad.");
            if (priority.ValueKind == JsonValueKind.Null) return null;
            if (priority.ValueKind != JsonValueKind.Object)
                throw new FormatException("Jira devolvió una prioridad incorrecta.");
            var id = Leer(priority, "id");
            var nombre = Leer(priority, "name");
            if (!IdPrioridadValido(id) || string.IsNullOrWhiteSpace(nombre))
                throw new FormatException("Jira devolvió una prioridad incompleta.");
            return new Prioridad(id, nombre);
        }

        private static bool IdPrioridadValido(string? id) =>
            !string.IsNullOrEmpty(id) && id.Length <= 20 && id.All(c => c >= '0' && c <= '9');

        public static string CuerpoPrioridad(string? id)
        {
            if (!IdPrioridadValido(id))
                throw new ArgumentException("Selecciona una prioridad válida.");
            return JsonSerializer.Serialize(new { fields = new { priority = new { id } } });
        }


        public static Uri UrlTransiciones(string? sitio, string? clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/transitions");

        public static Uri UrlAsignado(string? sitio, string? clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/assignee");

        public static Uri UrlEtiquetas(string? sitio, string? clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave));

        public static IReadOnlyList<string> NormalizarEtiquetas(string? texto)
        {
            var resultado = new List<string>();
            var vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var parte in (texto ?? "").Split(','))
            {
                var nombre = parte.Trim();
                if (nombre.Length == 0) continue;
                if (nombre.Length > 80 || resultado.Count >= 30 ||
                    nombre.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c == ','))
                    throw new ArgumentException("Cada etiqueta debe tener entre 1 y 80 caracteres, sin espacios. Máximo 30 etiquetas.");
                if (vistas.Add(nombre)) resultado.Add(nombre);
            }
            return resultado;
        }

        public static string CuerpoEtiquetas(string? texto) =>
            JsonSerializer.Serialize(new { fields = new { labels = NormalizarEtiquetas(texto) } });

        public static IReadOnlyList<string> ParsearEtiquetas(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("fields", out var fields) ||
                !fields.TryGetProperty("labels", out var labels) || labels.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió etiquetas válidas.");
            var resultado = new List<string>();
            foreach (var x in labels.EnumerateArray())
            {
                if (x.ValueKind != JsonValueKind.String)
                    throw new FormatException("Jira devolvió una etiqueta no válida.");
                resultado.Add(x.GetString() ?? "");
            }
            return resultado;
        }

        public static Uri UrlBuscarUsuarios(string? sitio, string? clave, string? consulta)
        {
            var valor = (consulta ?? "").Trim();
            if (valor.Length < 2 || valor.Length > 100 || valor.Contains('\r') || valor.Contains('\n'))
                throw new ArgumentException("Escribe al menos 2 caracteres para buscar un usuario.");
            return new Uri(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/user/assignable/search?issueKey=" + JiraIssueLookup.ValidarClave(clave) +
                "&maxResults=50&query=" + Uri.EscapeDataString(valor));
        }

        public static string CuerpoTransicion(string? id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 20)
                throw new ArgumentException("Selecciona una transición válida.");
            foreach (var c in id) if (c < '0' || c > '9')
                throw new ArgumentException("Identificador de transición no válido.");
            return JsonSerializer.Serialize(new { transition = new { id } });
        }

        public static string CuerpoAsignado(string? cuentaId)
        {
            if (cuentaId != null && (cuentaId.Length == 0 || cuentaId.Length > 256 ||
                cuentaId.Contains('\r') || cuentaId.Contains('\n')))
                throw new ArgumentException("Identificador de cuenta Atlassian no válido.");
            return JsonSerializer.Serialize(new { accountId = cuentaId });
        }

        public static IReadOnlyList<Transicion> ParsearTransiciones(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("transitions", out var a) || a.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió transiciones válidas.");
            var lista = new List<Transicion>();
            foreach (var x in a.EnumerateArray())
            {
                if (x.ValueKind != JsonValueKind.Object) continue;
                var id = Leer(x, "id"); var nombre = Leer(x, "name");
                if (id.Length == 0 || nombre.Length == 0) continue;
                string destino = "";
                if (x.TryGetProperty("to", out var to) && to.ValueKind == JsonValueKind.Object) destino = Leer(to, "name");
                lista.Add(new Transicion(id, nombre, destino));
            }
            return lista;
        }

        public static IReadOnlyList<Usuario> ParsearUsuarios(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió usuarios válidos.");
            var lista = new List<Usuario>();
            foreach (var x in doc.RootElement.EnumerateArray())
            {
                if (x.ValueKind != JsonValueKind.Object) continue;
                var id = Leer(x, "accountId"); var nombre = Leer(x, "displayName");
                if (!string.IsNullOrWhiteSpace(id)) lista.Add(new Usuario(id, nombre));
            }
            return lista;
        }

        public static DatosIssue ParsearDatosIssue(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("fields", out var f) || f.ValueKind != JsonValueKind.Object)
                throw new FormatException("Jira no devolvió los datos de la incidencia.");
            string estado = "", nombre = "", cuenta = "";
            if (f.TryGetProperty("status", out var st) && st.ValueKind == JsonValueKind.Object) estado = Leer(st, "name");
            if (f.TryGetProperty("assignee", out var asig) && asig.ValueKind == JsonValueKind.Object)
            { nombre = Leer(asig, "displayName"); cuenta = Leer(asig, "accountId"); }
            return new DatosIssue(estado, nombre, cuenta);
        }

        private static string Leer(JsonElement x, string k) =>
            x.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

        private static void Autenticar(HttpRequestMessage req, string? correo, string? token)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Contains('\r') || correo.Contains('\n') ||
                string.IsNullOrWhiteSpace(token) || token.Contains('\r') || token.Contains('\n'))
                throw new ArgumentException("Introduce credenciales Jira válidas.");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
        }

        private static async Task<string> EnviarAsync(HttpClient http, HttpMethod metodo, Uri url,
            string? correo, string? token, string? json, CancellationToken ct)
        {
            using var req = new HttpRequestMessage(metodo, url);
            Autenticar(req, correo, token);
            if (json != null) req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode) throw new HttpRequestException(resp.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira: solicitud no válida o transición no permitida (400).",
                HttpStatusCode.Unauthorized => "Jira: credenciales incorrectas (401).",
                HttpStatusCode.Forbidden => "Jira: permisos insuficientes (403).",
                HttpStatusCode.NotFound => "Jira: incidencia o recurso no encontrado (404).",
                HttpStatusCode.Conflict => "Jira: conflicto; actualiza la incidencia (409).",
                (HttpStatusCode)429 => "Jira: límite de solicitudes (429).",
                _ => "Jira: error HTTP " + (int)resp.StatusCode + "."
            });
            return await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        }

        public static async Task<DatosIssue> ConsultarDatosAsync(HttpClient http, string sitio, string clave,
            string correo, string token, CancellationToken ct = default)
        {
            var url = new Uri(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "?fields=status,assignee");
            return ParsearDatosIssue(await EnviarAsync(http, HttpMethod.Get, url, correo, token, null, ct).ConfigureAwait(false));
        }

        public static async Task<IReadOnlyList<Transicion>> ConsultarTransicionesAsync(HttpClient http, string sitio,
            string clave, string correo, string token, CancellationToken ct = default) =>
            ParsearTransiciones(await EnviarAsync(http, HttpMethod.Get, UrlTransiciones(sitio, clave), correo, token, null, ct).ConfigureAwait(false));

        public static async Task<IReadOnlyList<Usuario>> BuscarAsignablesAsync(HttpClient http, string sitio,
            string clave, string correo, string token, string consulta, CancellationToken ct = default) =>
            ParsearUsuarios(await EnviarAsync(http, HttpMethod.Get, UrlBuscarUsuarios(sitio, clave, consulta), correo, token, null, ct).ConfigureAwait(false));

        public static async Task CambiarEstadoAsync(HttpClient http, string sitio, string clave, string correo,
            string token, string transicion, CancellationToken ct = default)
        {
            await EnviarAsync(http, HttpMethod.Post, UrlTransiciones(sitio, clave), correo, token,
                CuerpoTransicion(transicion), ct).ConfigureAwait(false);
        }

        public static async Task<IReadOnlyList<string>> ConsultarEtiquetasAsync(HttpClient http, string sitio,
            string clave, string correo, string token, CancellationToken ct = default)
        {
            var url = new Uri(JiraIssueLookup.ValidarSitio(sitio),
                "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "?fields=labels");
            return ParsearEtiquetas(await EnviarAsync(http, HttpMethod.Get, url, correo, token, null, ct).ConfigureAwait(false));
        }

        public static async Task GuardarEtiquetasAsync(HttpClient http, string sitio, string clave, string correo,
            string token, string? etiquetas, CancellationToken ct = default)
        {
            await EnviarAsync(http, HttpMethod.Put, UrlEtiquetas(sitio, clave), correo, token,
                CuerpoEtiquetas(etiquetas), ct).ConfigureAwait(false);
        }

        public static async Task<IReadOnlyList<Prioridad>> ConsultarPrioridadesAsync(HttpClient http, string sitio,
            string correo, string token, CancellationToken ct = default) =>
            ParsearPrioridades(await EnviarAsync(http, HttpMethod.Get, UrlPrioridades(sitio),
                correo, token, null, ct).ConfigureAwait(false));

        public static async Task<Prioridad?> ConsultarPrioridadActualAsync(HttpClient http, string sitio,
            string clave, string correo, string token, CancellationToken ct = default) =>
            ParsearPrioridadActual(await EnviarAsync(http, HttpMethod.Get, UrlPrioridadActual(sitio, clave),
                correo, token, null, ct).ConfigureAwait(false));

        public static async Task GuardarPrioridadAsync(HttpClient http, string sitio, string clave,
            string correo, string token, string id, CancellationToken ct = default)
        {
            await EnviarAsync(http, HttpMethod.Put, UrlEtiquetas(sitio, clave), correo, token,
                CuerpoPrioridad(id), ct).ConfigureAwait(false);
        }

        public static async Task AsignarAsync(HttpClient http, string sitio, string clave, string correo,
            string token, string? cuentaId, CancellationToken ct = default)
        {
            await EnviarAsync(http, HttpMethod.Put, UrlAsignado(sitio, clave), correo, token,
                CuerpoAsignado(cuentaId), ct).ConfigureAwait(false);
        }
    }
}
