#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
namespace AOUpdate.Core;

public sealed class GitHubRepositoryCatalog(HttpClient cliente)
{
    public sealed record Repo(string Nombre, bool Privado)
    {
        public int? Releases { get; set; }
        public int? Workflows { get; set; }
        public int? Ejecuciones { get; set; }
    }
    private async Task<(JsonDocument Doc, bool Mas)> Leer(string ruta, string token, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/" + ruta);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GitHubMaintenanceCredentialStore.Validar(token));
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.9");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var resp = await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode) throw new InvalidOperationException(GitHubMaintenancePolicy.Diagnosticar(resp.StatusCode));
        bool mas = resp.Headers.TryGetValues("Link", out var links) && links.Any(l => l.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase));
        return (await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false), cancellationToken: ct).ConfigureAwait(false), mas);
    }
    public async Task<IReadOnlyList<Repo>> ReposAsync(string token, CancellationToken ct = default)
    {
        var repos = new List<Repo>();
        for (int p = 1; ; p++)
        {
            var (doc, mas) = await Leer($"user/repos?per_page=100&page={p}&sort=full_name", token, ct).ConfigureAwait(false);
            using (doc)
                foreach (var e in doc.RootElement.EnumerateArray())
                    repos.Add(new(GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(e.GetProperty("full_name").GetString() ?? ""), e.GetProperty("private").GetBoolean()));
            if (!mas) break;
        }
        return repos.DistinctBy(r => r.Nombre, StringComparer.OrdinalIgnoreCase).OrderBy(r => r.Nombre, StringComparer.OrdinalIgnoreCase).ToArray();
    }
    public async Task<int> ReleasesAsync(string repo, string token, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        int total = 0;
        for (int p = 1; ; p++)
        {
            var (doc, mas) = await Leer($"repos/{repo}/releases?per_page=100&page={p}", token, ct).ConfigureAwait(false);
            using (doc) total += doc.RootElement.GetArrayLength();
            if (!mas) return total;
        }
    }
}
