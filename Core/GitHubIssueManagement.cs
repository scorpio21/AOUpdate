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
    /// <summary>Issue #29: reemplazo explícito de etiquetas o asignados, nunca de ambos a la vez.</summary>
    public static class GitHubIssueManagement
    {
        public static string[] ParsearNombres(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return Array.Empty<string>();
            var nombres = valor.Split(',', StringSplitOptions.TrimEntries);
            if (nombres.Length > 30) throw new ArgumentException("Máximo 30 nombres.");
            foreach (var nombre in nombres)
            {
                if (nombre.Length == 0 || nombre.Length > 100 || nombre.Contains('\r') || nombre.Contains('\n') ||
                    nombre.Any(char.IsControl))
                    throw new ArgumentException("Separa los nombres válidos mediante comas, sin entradas vacías.");
            }
            return nombres.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        }

        /// <summary>Consulta paginada de usuarios asignables; no modifica la incidencia.</summary>
        public static async Task<IReadOnlyList<string>> ConsultarAsignablesAsync(HttpClient http, string repo,
            CancellationToken ct, string token)
        {
            repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
            token = GitHubMaintenanceCredentialStore.Validar(token);
            var usuarios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int pagina = 1; ; pagina++)
            {
                ct.ThrowIfCancellationRequested();
                using var req = new HttpRequestMessage(HttpMethod.Get,
                    $"https://api.github.com/repos/{repo}/assignees?per_page=100&page={pagina}");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
                req.Headers.Accept.ParseAdd("application/vnd.github+json");
                using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
                if (!res.IsSuccessStatusCode)
                    throw new InvalidOperationException($"No se pudieron consultar los asignables (HTTP {(int)res.StatusCode}).");
                using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    var login = item.GetProperty("login").GetString();
                    if (!string.IsNullOrWhiteSpace(login)) usuarios.Add(login);
                }
                if (!res.Headers.TryGetValues("Link", out var links) ||
                    !links.Any(l => l.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase))) break;
            }
            return usuarios.OrderBy(u => u, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        public static Task ActualizarEtiquetasAsync(HttpClient http, string repo, int numero, string? etiquetas,
            CancellationToken ct, string? token) => ActualizarAsync(http, repo, numero, "labels", etiquetas, ct, token);

        public static Task ActualizarAsignadosAsync(HttpClient http, string repo, int numero, string? asignados,
            CancellationToken ct, string? token) => ActualizarAsync(http, repo, numero, "assignees", asignados, ct, token);

        /// <summary>Cambia solo el estado de una incidencia. No modifica etiquetas ni asignados.</summary>
        public static async Task CambiarEstadoAsync(HttpClient http, string repo, int numero, string estado,
            CancellationToken ct, string? token)
        {
            if (http == null) throw new ArgumentNullException(nameof(http));
            if (estado != "open" && estado != "closed")
                throw new ArgumentException("Estado inválido: utiliza open o closed.", nameof(estado));
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Se necesita un token con permiso Issues: Read and write.");
            if (token.Length > 2048 || token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("Token de GitHub no válido.");
            using var req = new HttpRequestMessage(HttpMethod.Patch, GitHubIssueLookup.CrearUrl(repo, numero));
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            req.Content = new StringContent(JsonSerializer.Serialize(new { state = estado }), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            if (res.StatusCode == HttpStatusCode.Unauthorized) throw new InvalidOperationException("Token rechazado por GitHub (401).");
            if (res.StatusCode == HttpStatusCode.Forbidden) throw new InvalidOperationException("Sin permiso de escritura en Issues (403).");
            if (res.StatusCode == HttpStatusCode.NotFound) throw new InvalidOperationException("Issue no encontrada o sin acceso (404).");
            if (res.StatusCode == HttpStatusCode.UnprocessableEntity) throw new InvalidOperationException("GitHub rechazó el cambio de estado (422).");
            if (!res.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub devolvió HTTP {(int)res.StatusCode}.");
        }

        private static async Task ActualizarAsync(HttpClient http, string repo, int numero, string campo,
            string? nombres, CancellationToken ct, string? token)
        {
            if (string.IsNullOrWhiteSpace(token)) throw new ArgumentException("Se necesita un token con permiso Issues: Read and write.");
            if (token.Length > 2048 || token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("Token de GitHub no válido.");
            var lista = ParsearNombres(nombres);
            var uri = GitHubIssueLookup.CrearUrl(repo, numero);
            using var req = new HttpRequestMessage(HttpMethod.Patch, uri);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            // Cada petición actualiza un solo atributo: nunca sobrescribe el otro.
            var cuerpo = new Dictionary<string, string[]> { [campo] = lista };
            req.Content = new StringContent(JsonSerializer.Serialize(cuerpo), Encoding.UTF8, "application/json");
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            if (res.StatusCode == HttpStatusCode.Unauthorized) throw new InvalidOperationException("Token rechazado por GitHub (401).");
            if (res.StatusCode == HttpStatusCode.Forbidden) throw new InvalidOperationException("Sin permiso de escritura en Issues (403).");
            if (res.StatusCode == HttpStatusCode.NotFound) throw new InvalidOperationException("Issue no encontrada o sin acceso (404).");
            if (res.StatusCode == HttpStatusCode.UnprocessableEntity) throw new InvalidOperationException(
                "GitHub rechazó algún nombre o asignación (422). Comprueba que existen y tienes permisos.");
            if (!res.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub devolvió HTTP {(int)res.StatusCode}.");
        }
    }
}
