#nullable enable annotations
using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class GitHubIssueEditing
    {
        public static async Task<GitHubIssueLookup.Incidencia> CrearAsync(HttpClient http, string repo, string titulo, string cuerpo,
            string? token, CancellationToken ct)
        {
            Validar(titulo, cuerpo, token);
            var url = GitHubIssueLookup.CrearUrl(repo, 1);
            using var req = new HttpRequestMessage(HttpMethod.Post, new Uri(url.AbsoluteUri[..url.AbsoluteUri.LastIndexOf('/')]));
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.Trim());
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            req.Content = new StringContent(JsonSerializer.Serialize(new { title = titulo, body = cuerpo }), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            if (!res.IsSuccessStatusCode) throw new InvalidOperationException($"No se pudo crear la issue: HTTP {(int)res.StatusCode}. Comprueba los permisos y consulta antes de reintentar.");
            string json = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("number", out var n) || !n.TryGetInt32(out int numero) || numero < 1)
                throw new FormatException("GitHub aceptó la creación pero no devolvió un número válido. Consulta antes de reintentar.");
            return GitHubIssueLookup.Parsear(json, numero);
        }

        // La respuesta de creación es autoritativa aunque el listado tarde en reflejarla.
        public static IReadOnlyList<GitHubIssueLookup.Incidencia> IncorporarCreada(
            IReadOnlyList<GitHubIssueLookup.Incidencia> listado, GitHubIssueLookup.Incidencia creada)
            => listado.Any(x => x.Numero == creada.Numero) ? listado : new[] { creada }.Concat(listado).ToArray();

        private static void Validar(string titulo, string cuerpo, string? token)
        {
            if (string.IsNullOrWhiteSpace(titulo) || titulo.Length > 256 || titulo.IndexOfAny(new[] {'\r','\n'}) >= 0)
                throw new ArgumentException("Introduce un título válido de hasta 256 caracteres.");
            if (cuerpo.Length > 65536) throw new ArgumentException("La descripción supera 65.536 caracteres.");
            if (string.IsNullOrWhiteSpace(token) || token.Length > 2048 || token.IndexOfAny(new[] {'\r','\n'}) >= 0)
                throw new ArgumentException("Se necesita un token válido con permiso Issues: Read and write.");
        }

        public static async Task ActualizarAsync(HttpClient http, string repo, int numero, string titulo, string cuerpo,
            string? token, CancellationToken ct)
        {
            Validar(titulo, cuerpo, token);
            using var req = new HttpRequestMessage(HttpMethod.Patch, GitHubIssueLookup.CrearUrl(repo, numero));
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.Trim());
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            req.Content = new StringContent(JsonSerializer.Serialize(new { title = titulo, body = cuerpo }), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            if (!res.IsSuccessStatusCode) throw new InvalidOperationException((int)res.StatusCode switch {
                401 => "Token rechazado (401).", 403 => "Sin permiso de escritura en Issues (403).",
                404 => "Issue no encontrada o sin acceso (404).", 422 => "GitHub rechazó el contenido (422).",
                _ => $"GitHub devolvió HTTP {(int)res.StatusCode}." });
        }
    }
}
