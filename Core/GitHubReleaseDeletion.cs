#nullable enable
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;
using Release = AOUpdate.Core.GitHubReleasesTagsReader.Release;

namespace AOUpdate.Core;

/// <summary>Elimina exclusivamente una release, nunca su referencia Git.</summary>
public sealed class GitHubReleaseDeletion(HttpClient cliente, GitHubMaintenanceGuard auditoria)
{
    public sealed record Resultado(GitHubMaintenanceGuard.Resultado Auditoria, bool AusenciaConfirmada, string Detalle);

    public async Task<Release> ComprobarAsync(string repo, string token, Release seleccion, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        var inventario = await InventarioAsync(repo, token, ct).ConfigureAwait(false);
        var actual = inventario.SingleOrDefault(r => r.Id == seleccion.Id);
        if (actual == null || actual != seleccion || actual.Id <= 0 || string.IsNullOrWhiteSpace(actual.Tag))
            throw new InvalidOperationException("La release ha cambiado o ya no está disponible. Vuelve a consultar.");
        if (actual.Inmutable) throw new InvalidOperationException("La release es inmutable y está protegida.");
        var estables = inventario.Where(r => !r.Borrador && !r.Previa).ToArray();
        if (estables.Any(r => r.Publicada == null))
            throw new InvalidOperationException("No se pudo determinar la última release estable.");
        if (estables.Length > 0)
        {
            using var latest = await EnviarAsync(HttpMethod.Get, repo, token, "releases/latest", ct).ConfigureAwait(false);
            if (latest.StatusCode != HttpStatusCode.OK)
                throw new InvalidOperationException("No se pudo verificar la última release estable. " + GitHubMaintenancePolicy.Diagnosticar(latest.StatusCode));
            using var json = JsonDocument.Parse(await latest.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            long idLatest = json.RootElement.GetProperty("id").GetInt64();
            if (!estables.Any(r => r.Id == idLatest)) throw new InvalidOperationException("El inventario ha cambiado. Vuelve a consultar.");
            if (actual.Id == idLatest)
                throw new InvalidOperationException("Release protegida: GitHub la identifica como latest.");
            if (!actual.Borrador && !actual.Previa && actual.Publicada == estables.Max(r => r.Publicada))
                throw new InvalidOperationException("Release protegida: es la estable más reciente por fecha de publicación.");
        }
        return actual;
    }

    public async Task<Resultado> BorrarAsync(string repo, string token, Release seleccion,
        Func<GitHubMaintenanceGuard.VistaPrevia, bool> confirmar, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        await ComprobarAsync(repo, token, seleccion, ct);
        string id = seleccion.Id.ToString(CultureInfo.InvariantCulture);
        string bloqueo = "";
        var resultado = await auditoria.EjecutarAsync(repo, Op.BorrarRelease, id, confirmar, async (plan, cancelacion) =>
        {
            try { await ComprobarAsync(plan.Repositorio, token, seleccion, cancelacion).ConfigureAwait(false); }
            catch (InvalidOperationException ex) { bloqueo = ex.Message; throw; }
            cancelacion.ThrowIfCancellationRequested();
            // No cancelar deliberadamente una escritura ya enviada. El timeout del cliente sigue activo.
            using var respuesta = await EnviarAsync(HttpMethod.Delete, plan.Repositorio, token, "releases/" + plan.Objetivo, CancellationToken.None).ConfigureAwait(false);
            return respuesta.StatusCode;
        }, ct).ConfigureAwait(false);
        if (resultado.Http != 204)
            return new(resultado, false, bloqueo.Length > 0 ? bloqueo : resultado.Http is int http ? GitHubMaintenancePolicy.Diagnosticar((HttpStatusCode)http) : "Borrado no confirmado. Consulta antes de repetir.");
        try
        {
            // Una lista completa accesible es una comprobación independiente; un 404 aislado no basta.
            var restantes = await InventarioAsync(repo, token, CancellationToken.None).ConfigureAwait(false);
            bool ausente = restantes.All(r => r.Id != seleccion.Id);
            return new(resultado, ausente, ausente ? "Release ausente del inventario completo. No se ha enviado ninguna orden de borrado de tags." : "GitHub aceptó el borrado, pero la release sigue en el inventario.");
        }
        catch (Exception) { return new(resultado, false, "GitHub aceptó el borrado; no se pudo verificar la ausencia. Consulta de nuevo."); }
    }

    private async Task<List<Release>> InventarioAsync(string repo, string token, CancellationToken ct)
    {
        var lector = new GitHubReleasesTagsReader(cliente);
        var todos = new List<Release>();
        var ids = new HashSet<long>();
        for (int p = 1; p <= 100; p++)
        {
            var pagina = await lector.ReleasesAsync(repo, token, p, ct).ConfigureAwait(false);
            foreach (var r in pagina.Elementos)
            {
                if (r.Id <= 0 || !ids.Add(r.Id)) throw new InvalidOperationException("Inventario inconsistente. Vuelve a consultar.");
                todos.Add(r);
            }
            if (!pagina.HaySiguiente) return todos;
        }
        throw new InvalidOperationException("No se pudo verificar el inventario completo; borrado bloqueado.");
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpMethod metodo, string repo, string token, string ruta, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(metodo, $"https://api.github.com/repos/{repo}/{ruta}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        return await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
    }
}
