#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    // Solo lectura. Paginación explícita para evitar consultas ilimitadas.
    public sealed class GitHubActionsReader(HttpClient cliente)
    {
        public sealed record Workflow(long Id, string Nombre, string Estado, string Ruta);
        public sealed record Ejecucion(long Id, string Nombre, string Rama, string Estado, string Resultado,
            DateTimeOffset? Creada, DateTimeOffset? Actualizada);
        public sealed record Pagina<T>(IReadOnlyList<T> Elementos, int Numero, int Total, bool HaySiguiente);

        public Task<Pagina<Workflow>> WorkflowsAsync(string repo, string token, int pagina = 1, CancellationToken ct = default) =>
            LeerAsync(repo, token, "actions/workflows", "workflows", pagina, "", e => new Workflow(
                e.GetProperty("id").GetInt64(), Texto(e,"name"), Texto(e,"state"), Texto(e,"path")), ct);

        public Task<Pagina<Ejecucion>> EjecucionesAsync(string repo, string token, int pagina = 1,
            long? workflow = null, string? estado = null, string? rama = null, CancellationToken ct = default)
        {
            if (workflow is <= 0) throw new ArgumentOutOfRangeException(nameof(workflow));
            if (!string.IsNullOrEmpty(estado) && estado is not ("completed" or "in_progress" or "queued" or "requested" or "waiting" or "pending" or "success" or "failure" or "cancelled" or "skipped" or "timed_out" or "action_required" or "neutral" or "stale"))
                throw new ArgumentException("Filtro de estado no válido.");
            string filtro = string.IsNullOrEmpty(estado) ? "" : "&status=" + Uri.EscapeDataString(estado);
            if (!string.IsNullOrWhiteSpace(rama)) filtro += "&branch=" + Uri.EscapeDataString(rama);
            string ruta = workflow.HasValue ? "actions/workflows/" + workflow.Value.ToString(CultureInfo.InvariantCulture) + "/runs" : "actions/runs";
            return LeerAsync(repo, token, ruta, "workflow_runs", pagina, filtro, e => new Ejecucion(
                e.GetProperty("id").GetInt64(), Texto(e,"name"), Texto(e,"head_branch"), Texto(e,"status"), Texto(e,"conclusion"), Fecha(e,"created_at"), Fecha(e,"updated_at")), ct);
        }

        // Solo contadores: total_count no requiere descargar cien ejecuciones por repositorio.
        public async Task<int> TotalWorkflowsAsync(string repo, string token, CancellationToken ct = default) =>
            (await LeerAsync(repo, token, "actions/workflows", "workflows", 1, "", _ => 0, ct, 1).ConfigureAwait(false)).Total;

        public async Task<int> TotalEjecucionesAsync(string repo, string token, CancellationToken ct = default) =>
            (await LeerAsync(repo, token, "actions/runs", "workflow_runs", 1, "", _ => 0, ct, 1).ConfigureAwait(false)).Total;

        private async Task<Pagina<T>> LeerAsync<T>(string repo, string token, string ruta, string campo, int pagina,
            string filtro, Func<JsonElement,T> convertir, CancellationToken ct, int porPagina = 100)
        {
            if (pagina <= 0) throw new ArgumentOutOfRangeException(nameof(pagina));
            repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
            token = GitHubMaintenanceCredentialStore.Validar(token);
            ct.ThrowIfCancellationRequested();
            using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/{ruta}?per_page={porPagina}&page={pagina.ToString(CultureInfo.InvariantCulture)}{filtro}");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            try
            {
                using var resp = await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) throw new InvalidOperationException(await GitHubMaintenancePolicy.DiagnosticarAsync(resp, ct).ConfigureAwait(false));
                using var stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
                var raiz = doc.RootElement;
                int total = raiz.GetProperty("total_count").GetInt32();
                var items = new List<T>();
                foreach (var e in raiz.GetProperty(campo).EnumerateArray()) { ct.ThrowIfCancellationRequested(); items.Add(convertir(e)); }
                bool siguiente = false;
                if (resp.Headers.TryGetValues("Link", out var links))
                    foreach (var link in links) if (link.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase)) siguiente = true;
                return new Pagina<T>(items.AsReadOnly(), pagina, total, siguiente);
            }
            catch (HttpRequestException) { throw new InvalidOperationException("No se pudo conectar con GitHub."); }
            catch (JsonException) { throw new InvalidOperationException("Respuesta de GitHub no válida."); }
            catch (KeyNotFoundException) { throw new InvalidOperationException("Respuesta de GitHub incompleta."); }
            catch (FormatException) { throw new InvalidOperationException("Respuesta de GitHub no válida."); }
        }
        private static string Texto(JsonElement e,string campo) => e.TryGetProperty(campo,out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        private static DateTimeOffset? Fecha(JsonElement e,string campo) => DateTimeOffset.TryParse(Texto(e,campo), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal,out var fecha) ? fecha : null;
    }
}
