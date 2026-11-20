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
    /// <summary>Comentarios de GitHub Issues. No registra credenciales ni contenido de respuestas HTTP.</summary>
    public static class GitHubIssueComments
    {
        public sealed record Comentario(long Id, string Autor, string Texto, DateTimeOffset? Fecha);

        public static Uri CrearUrl(string repositorio, int numero) =>
            new Uri(GitHubIssueLookup.CrearUrl(repositorio, numero).AbsoluteUri + "/comments?per_page=100");

        public static string ValidarTexto(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) throw new ArgumentException("Escribe un comentario antes de publicarlo.");
            if (texto.Length > 60000) throw new ArgumentException("El comentario supera el límite de 60.000 caracteres.");
            return texto.Trim();
        }

        public static IReadOnlyList<Comentario> Parsear(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) throw new FormatException("Respuesta de comentarios no válida.");
            var resultado = new List<Comentario>();
            foreach (var elemento in doc.RootElement.EnumerateArray())
            {
                if (elemento.ValueKind != JsonValueKind.Object ||
                    !elemento.TryGetProperty("id", out var id) || !id.TryGetInt64(out long numero) ||
                    !elemento.TryGetProperty("body", out var cuerpo) || cuerpo.ValueKind != JsonValueKind.String)
                    throw new FormatException("GitHub devolvió un comentario incompleto.");
                string autor = "";
                if (elemento.TryGetProperty("user", out var usuario) && usuario.ValueKind == JsonValueKind.Object &&
                    usuario.TryGetProperty("login", out var login) && login.ValueKind == JsonValueKind.String)
                    autor = login.GetString() ?? "";
                DateTimeOffset? fecha = null;
                if (elemento.TryGetProperty("created_at", out var creado) && creado.ValueKind == JsonValueKind.String &&
                    DateTimeOffset.TryParse(creado.GetString(), out var instante)) fecha = instante;
                resultado.Add(new Comentario(numero, autor, cuerpo.GetString() ?? "", fecha));
            }
            return resultado;
        }

        private static void Autorizar(HttpRequestMessage req, string? token)
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                if (token.Length > 2048 || token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                    throw new ArgumentException("Token de GitHub no válido.");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
            }
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
        }

        private static void Comprobar(HttpResponseMessage respuesta, bool escritura)
        {
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized) throw new InvalidOperationException("Token de GitHub no válido (401).");
            if (respuesta.StatusCode == HttpStatusCode.Forbidden) throw new InvalidOperationException(escritura
                ? "Acceso denegado (403). Revisa el permiso Issues: Read and write."
                : "Acceso denegado (403). Revisa el permiso Issues: Read.");
            if (respuesta.StatusCode == HttpStatusCode.NotFound) throw new InvalidOperationException("Issue no encontrada o sin acceso (404).");
            if (!respuesta.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub devolvió HTTP {(int)respuesta.StatusCode}.");
        }

        /// <summary>Identifica al usuario autenticado para no habilitar cambios sobre comentarios ajenos.</summary>
        public static async Task<string> UsuarioActualAsync(HttpClient http, CancellationToken ct, string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Introduce un token con acceso a GitHub para editar o eliminar comentarios.");
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
            Autorizar(req, token);
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res, false);
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            if (doc.RootElement.ValueKind != JsonValueKind.Object ||
                !doc.RootElement.TryGetProperty("login", out var login) ||
                login.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(login.GetString()))
                throw new FormatException("GitHub no devolvió el usuario autenticado.");
            return login.GetString()!;
        }

        public static bool EsPropio(Comentario comentario, string? usuario) =>
            !string.IsNullOrWhiteSpace(usuario) &&
            !string.IsNullOrWhiteSpace(comentario.Autor) &&
            string.Equals(comentario.Autor, usuario, StringComparison.OrdinalIgnoreCase);

        public static Uri CrearUrlComentario(string repo, long id)
        {
            // Validar el repositorio sin fiarse de una ruta o URL entregada por la API.
            GitHubIssueLookup.CrearUrl(repo, 1);
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            return new Uri($"https://api.github.com/repos/{repo}/issues/comments/{id}");
        }

        public static async Task EditarAsync(HttpClient http, string repo, long id, string texto,
            CancellationToken ct, string? token)
        {
            var validado = ValidarTexto(texto);
            if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Se necesita un token con permiso Issues: Read and write.");
            using var req = new HttpRequestMessage(HttpMethod.Patch, CrearUrlComentario(repo, id));
            Autorizar(req, token);
            req.Content = new StringContent(JsonSerializer.Serialize(new { body = validado }), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res, true);
        }

        public static async Task EliminarAsync(HttpClient http, string repo, long id,
            CancellationToken ct, string? token)
        {
            if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Se necesita un token con permiso Issues: Read and write.");
            using var req = new HttpRequestMessage(HttpMethod.Delete, CrearUrlComentario(repo, id));
            Autorizar(req, token);
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res, true);
        }

        public static async Task<IReadOnlyList<Comentario>> ListarAsync(HttpClient http, string repo, int numero,
            CancellationToken ct, string? token = null)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, CrearUrl(repo, numero));
            Autorizar(req, token);
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res, false);
            return Parsear(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        }

        public static async Task PublicarAsync(HttpClient http, string repo, int numero, string texto,
            CancellationToken ct, string? token)
        {
            var validado = ValidarTexto(texto);
            if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Se necesita un token con permiso Issues: Read and write para publicar.");
            using var req = new HttpRequestMessage(HttpMethod.Post, new Uri(GitHubIssueLookup.CrearUrl(repo, numero).AbsoluteUri + "/comments"));
            Autorizar(req, token);
            req.Content = new StringContent(JsonSerializer.Serialize(new { body = validado }), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res, true);
        }
    }
}
