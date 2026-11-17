using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    // Adaptador GitLab: independiente de WinForms y sin almacenar secretos.
    public static class GitLabApi
    {
        public sealed record Proyecto(string Nombre, string Ruta, string UrlWeb, string UrlGit, string Visibilidad);

        public static Uri ApiBase(string servidor)
        {
            if (!Uri.TryCreate((servidor ?? "").Trim(), UriKind.Absolute, out var uri) ||
                uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrWhiteSpace(uri.Host) ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment) || uri.AbsolutePath != "/")
                throw new ArgumentException("Introduce una URL HTTPS del servidor, sin rutas ni credenciales.");
            return new Uri(uri.GetLeftPart(UriPartial.Authority).TrimEnd('/') + "/api/v4/");
        }

        public static string CrearPayload(string nombre, bool privado)
        {
            if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 255 ||
                nombre.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Escribe un nombre de proyecto válido.");
            return JsonSerializer.Serialize(new { name = nombre.Trim(), visibility = privado ? "private" : "public" });
        }

        public static List<Proyecto> LeerProyectos(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("La respuesta de GitLab no contiene una lista de proyectos.");
            var proyectos = new List<Proyecto>();
            foreach (var item in doc.RootElement.EnumerateArray())
                proyectos.Add(LeerProyecto(item));
            return proyectos;
        }

        public static Proyecto LeerProyecto(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return LeerProyecto(doc.RootElement);
        }

        private static Proyecto LeerProyecto(JsonElement item)
        {
            if (item.ValueKind != JsonValueKind.Object) throw new FormatException("Proyecto GitLab no válido.");
            static string Valor(JsonElement el, string nombre) =>
                el.TryGetProperty(nombre, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : "";
            var proyecto = new Proyecto(Valor(item, "name"), Valor(item, "path_with_namespace"),
                Valor(item, "web_url"), Valor(item, "http_url_to_repo"), Valor(item, "visibility"));
            if (!Uri.TryCreate(proyecto.UrlWeb, UriKind.Absolute, out var u) || u.Scheme != "https" ||
                string.IsNullOrEmpty(proyecto.Ruta))
                throw new FormatException("GitLab devolvió información de proyecto incompleta.");
            return proyecto;
        }

        public static async Task<List<Proyecto>> ListarAsync(HttpClient http, string servidor, string token, CancellationToken ct)
        {
            var baseUri = ApiBase(servidor);
            var proyectos = new List<Proyecto>();
            // Limitar páginas para no bloquear la aplicación con cuentas enormes.
            for (int pagina = 1; pagina <= 5; pagina++)
            {
                var url = new Uri(baseUri, $"projects?membership=true&simple=true&per_page=100&page={pagina}");
                using var resp = await HttpRetryClient.EnviarGetAsync(http,
                    () => Peticion(HttpMethod.Get, url, token), ct).ConfigureAwait(false);
                var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                VerificarRespuesta(resp.StatusCode);
                var lote = LeerProyectos(body);
                proyectos.AddRange(lote);
                if (lote.Count < 100) break;
            }
            return proyectos;
        }

        public static async Task<Proyecto> CrearAsync(HttpClient http, string servidor, string token,
            string nombre, bool privado, CancellationToken ct)
        {
            var url = new Uri(ApiBase(servidor), "projects");
            using var req = Peticion(HttpMethod.Post, url, token);
            req.Content = new StringContent(CrearPayload(nombre, privado), Encoding.UTF8, "application/json");
            using var resp = await http.SendAsync(req, ct).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            VerificarRespuesta(resp.StatusCode);
            return LeerProyecto(body);
        }

        private static HttpRequestMessage Peticion(HttpMethod metodo, Uri url, string token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("Introduce un token GitLab válido.");
            var req = new HttpRequestMessage(metodo, url);
            req.Headers.Add("PRIVATE-TOKEN", token.Trim());
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.3");
            return req;
        }

        private static void VerificarRespuesta(HttpStatusCode estado)
        {
            if ((int)estado is >= 200 and < 300) return;
            // No volcar cuerpos HTTP: pueden contener contenido sensible.
            throw new HttpRequestException(estado switch
            {
                HttpStatusCode.Unauthorized => "Token GitLab incorrecto o caducado (401).",
                HttpStatusCode.Forbidden => "GitLab ha denegado el permiso (403).",
                HttpStatusCode.NotFound => "No se encontró el endpoint de GitLab (404).",
                HttpStatusCode.Conflict => "El proyecto ya existe o hay un conflicto (409).",
                HttpStatusCode.BadRequest => "GitLab rechazó los datos del proyecto (400).",
                _ => $"GitLab devolvió HTTP {(int)estado}."
            });
        }
    }
}
