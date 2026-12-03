#nullable enable
using System.Net.Http.Headers;
using System.Text.Json;

namespace AOUpdate.Core;

/// <summary>Inventario de solo lectura, independiente de la comprobación de actualizaciones de AOUpdate.</summary>
public sealed class GitHubReleasesTagsReader(HttpClient cliente)
{
    public sealed record Release(long Id, string Tag, string Nombre, bool Borrador, bool Previa, DateTimeOffset? Publicada, int Archivos, bool Inmutable = false)
    {
        public string Estado => Borrador ? "Borrador" : Previa ? "Prerelease" : "Estable";
    }
    public sealed record Tag(string Nombre, string Sha);
    public sealed record Pagina<T>(IReadOnlyList<T> Elementos, int Numero, bool HaySiguiente);

    public Task<Pagina<Release>> ReleasesAsync(string repo, string token, int pagina = 1, CancellationToken ct = default) =>
        LeerAsync(repo, token, "releases", pagina, e => new Release(e.GetProperty("id").GetInt64(),
            Texto(e,"tag_name"), Texto(e,"name"), e.GetProperty("draft").GetBoolean(), e.GetProperty("prerelease").GetBoolean(),
            e.TryGetProperty("published_at", out var fecha) && fecha.ValueKind == JsonValueKind.String ? fecha.GetDateTimeOffset() : null,
            e.GetProperty("assets").GetArrayLength(), e.TryGetProperty("immutable", out var inmutable) && inmutable.GetBoolean()), ct);

    public Task<Pagina<Tag>> TagsAsync(string repo, string token, int pagina = 1, CancellationToken ct = default) =>
        LeerAsync(repo, token, "tags", pagina, e => new Tag(Texto(e,"name"), Texto(e.GetProperty("commit"),"sha")), ct);

    private async Task<Pagina<T>> LeerAsync<T>(string repo, string token, string ruta, int pagina, Func<JsonElement,T> convertir, CancellationToken ct)
    {
        if (pagina < 1) throw new ArgumentOutOfRangeException(nameof(pagina));
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        ct.ThrowIfCancellationRequested();
        using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/{ruta}?per_page=100&page={pagina.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        try
        {
            using var resp = await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode) throw new InvalidOperationException(await GitHubMaintenancePolicy.DiagnosticarAsync(resp, ct).ConfigureAwait(false));
            using var stream = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
            var items = new List<T>();
            foreach (var e in doc.RootElement.EnumerateArray()) { ct.ThrowIfCancellationRequested(); items.Add(convertir(e)); }
            bool mas = resp.Headers.TryGetValues("Link", out var links) && links.Any(l => l.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase));
            return new Pagina<T>(items.AsReadOnly(), pagina, mas);
        }
        catch (HttpRequestException) { throw new InvalidOperationException("No se pudo conectar con GitHub."); }
        catch (JsonException) { throw new InvalidOperationException("Respuesta de GitHub no válida."); }
        catch (KeyNotFoundException) { throw new InvalidOperationException("Respuesta de GitHub incompleta."); }
        catch (FormatException) { throw new InvalidOperationException("Respuesta de GitHub no válida."); }
        catch (InvalidOperationException ex) when (!ex.Message.StartsWith("HTTP ", StringComparison.Ordinal)) { throw new InvalidOperationException("Respuesta de GitHub no válida."); }
    }
    private static string Texto(JsonElement e, string campo) => e.TryGetProperty(campo, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
