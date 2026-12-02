#nullable enable
using System.Net;
using System.Net.Http.Headers;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;
using Tag = AOUpdate.Core.GitHubReleasesTagsReader.Tag;

namespace AOUpdate.Core;

/// <summary>Elimina únicamente tags sin ninguna release asociada.</summary>
public sealed class GitHubTagDeletion(HttpClient cliente, GitHubMaintenanceGuard auditoria)
{
    public sealed record Resultado(GitHubMaintenanceGuard.Resultado Auditoria, bool AusenciaConfirmada, string Detalle);

    private static string Ruta(Tag tag)
    {
        if (string.IsNullOrWhiteSpace(tag.Nombre) || tag.Nombre.Length > 1024 || tag.Nombre.StartsWith('-') ||
            tag.Nombre.Contains("..") || tag.Nombre.Contains("@{") || tag.Nombre.Any(c => char.IsControl(c) || char.IsWhiteSpace(c) || "~^:?*[\\".Contains(c)) ||
            tag.Nombre.Split('/').Any(s => s.Length == 0 || s.StartsWith('.') || s.EndsWith('.') || s.EndsWith(".lock", StringComparison.Ordinal)) ||
            tag.Nombre == "@" || tag.Sha.Length != 40 || !tag.Sha.All(Uri.IsHexDigit))
            throw new InvalidOperationException("Tag o SHA inválido; borrado bloqueado.");
        return "git/refs/tags/" + string.Join("/", tag.Nombre.Split('/').Select(Uri.EscapeDataString));
    }

    private async Task<List<Tag>> TagsAsync(string repo, string token, CancellationToken ct)
    {
        var lector = new GitHubReleasesTagsReader(cliente);
        var tags = new List<Tag>(); var nombres = new HashSet<string>(StringComparer.Ordinal);
        for (int p = 1; p <= 100; p++)
        {
            var pagina = await lector.TagsAsync(repo, token, p, ct).ConfigureAwait(false);
            foreach (var t in pagina.Elementos)
            {
                _ = Ruta(t);
                if (!nombres.Add(t.Nombre)) throw new InvalidOperationException("Inventario de tags inconsistente.");
                tags.Add(t);
            }
            if (!pagina.HaySiguiente) return tags;
        }
        throw new InvalidOperationException("Inventario de tags incompleto; borrado bloqueado.");
    }

    public async Task ComprobarAsync(string repo, string token, Tag seleccion, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        _ = Ruta(seleccion);
        var tags = await TagsAsync(repo, token, ct).ConfigureAwait(false);
        if (!tags.Contains(seleccion)) throw new InvalidOperationException("El tag ha cambiado o ya no existe. Vuelve a consultar.");
        var lector = new GitHubReleasesTagsReader(cliente);
        var ids = new HashSet<long>();
        for (int p = 1; p <= 100; p++)
        {
            var pagina = await lector.ReleasesAsync(repo, token, p, ct).ConfigureAwait(false);
            foreach (var r in pagina.Elementos)
            {
                if (r.Id <= 0 || !ids.Add(r.Id) || string.IsNullOrWhiteSpace(r.Tag)) throw new InvalidOperationException("Inventario de releases inconsistente.");
                if (string.Equals(r.Tag, seleccion.Nombre, StringComparison.Ordinal)) throw new InvalidOperationException("Tag protegido: tiene una release asociada. No se eliminará.");
            }
            if (!pagina.HaySiguiente) return;
        }
        throw new InvalidOperationException("Inventario de releases incompleto; borrado bloqueado.");
    }

    public async Task<Resultado> BorrarAsync(string repo, string token, Tag seleccion, Func<GitHubMaintenanceGuard.VistaPrevia, bool> confirmar, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        await ComprobarAsync(repo, token, seleccion, ct);
        string bloqueo = "";
        var resultado = await auditoria.EjecutarAsync(repo, Op.BorrarTag, seleccion.Nombre, confirmar, async (plan, cancelacion) =>
        {
            try { await ComprobarAsync(plan.Repositorio, token, seleccion, cancelacion).ConfigureAwait(false); }
            catch (InvalidOperationException ex) { bloqueo = ex.Message; throw; }
            cancelacion.ThrowIfCancellationRequested();
            using var req = new HttpRequestMessage(HttpMethod.Delete, $"https://api.github.com/repos/{plan.Repositorio}/{Ruta(seleccion)}");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var resp = await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, CancellationToken.None).ConfigureAwait(false);
            return resp.StatusCode;
        }, ct).ConfigureAwait(false);
        if (resultado.Http != 204) return new(resultado, false, bloqueo.Length > 0 ? bloqueo : resultado.Http is int http ? GitHubMaintenancePolicy.Diagnosticar((HttpStatusCode)http) : "Borrado no confirmado. Consulta antes de repetir.");
        try
        {
            bool ausente = (await TagsAsync(repo, token, CancellationToken.None).ConfigureAwait(false)).All(t => t.Nombre != seleccion.Nombre);
            return new(resultado, ausente, ausente ? "Tag ausente del inventario completo. No se ha enviado ninguna orden de borrado de releases." : "GitHub aceptó el borrado, pero el tag sigue en el inventario.");
        }
        catch (Exception) { return new(resultado, false, "GitHub aceptó el borrado; no se pudo verificar la ausencia. Consulta de nuevo."); }
    }
}
