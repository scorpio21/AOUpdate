#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core;

/// <summary>Catálogo de etiquetas del repositorio. La credencial se elige explícitamente por el llamador.</summary>
public sealed class GitHubRepositoryLabels(HttpClient cliente)
{
    public sealed record Etiqueta(string Nombre, string Color, string Descripcion);

    public static Etiqueta Validar(string nombre, string color, string? descripcion)
    {
        nombre = nombre.Trim();
        color = color.Trim().TrimStart('#');
        descripcion ??= "";
        if (nombre.Length == 0 || nombre.Length > 50 || nombre.Any(char.IsControl))
            throw new ArgumentException("El nombre debe contener entre 1 y 50 caracteres sin controles.");
        if (!Regex.IsMatch(color, @"\A[0-9a-fA-F]{6}\z", RegexOptions.CultureInvariant))
            throw new ArgumentException("Introduce un color hexadecimal de seis dígitos.");
        if (descripcion.Length > 100 || descripcion.Any(char.IsControl))
            throw new ArgumentException("La descripción admite hasta 100 caracteres sin controles.");
        return new(nombre, color.ToLowerInvariant(), descripcion);
    }

    private static HttpRequestMessage Solicitud(HttpMethod metodo, string repo, string token, string consulta = "")
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        var req = new HttpRequestMessage(metodo, $"https://api.github.com/repos/{repo}/labels{consulta}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        return req;
    }

    private static Etiqueta Leer(JsonElement item) => new(
        item.GetProperty("name").GetString() ?? throw new JsonException("Etiqueta sin nombre."),
        item.GetProperty("color").GetString() ?? throw new JsonException("Etiqueta sin color."),
        item.TryGetProperty("description", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() ?? "" : "");

    private static async Task Comprobar(HttpResponseMessage respuesta, CancellationToken ct)
    {
        if (!respuesta.IsSuccessStatusCode)
            throw new InvalidOperationException(await GitHubMaintenancePolicy.DiagnosticarAsync(respuesta, ct).ConfigureAwait(false));
    }

    public async Task<IReadOnlyList<Etiqueta>> ConsultarAsync(string repo, string token, CancellationToken ct = default)
    {
        var etiquetas = new List<Etiqueta>();
        for (int pagina = 1; ; pagina++)
        {
            ct.ThrowIfCancellationRequested();
            using var req = Solicitud(HttpMethod.Get, repo, token, $"?per_page=100&page={pagina}");
            using var res = await cliente.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            await Comprobar(res, ct).ConfigureAwait(false);
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            foreach (var item in doc.RootElement.EnumerateArray()) etiquetas.Add(Leer(item));
            if (!res.Headers.TryGetValues("Link", out var enlaces) ||
                !enlaces.Any(e => e.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase))) break;
        }
        return etiquetas.DistinctBy(e => e.Nombre, StringComparer.OrdinalIgnoreCase)
            .OrderBy(e => e.Nombre, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public async Task<Etiqueta> CrearAsync(string repo, string token, string nombre, string color,
        string? descripcion, CancellationToken ct = default)
    {
        var etiqueta = Validar(nombre, color, descripcion);
        using var req = Solicitud(HttpMethod.Post, repo, token);
        req.Content = new StringContent(JsonSerializer.Serialize(new {
            name = etiqueta.Nombre, color = etiqueta.Color, description = etiqueta.Descripcion
        }), Encoding.UTF8, "application/json");
        using var res = await cliente.SendAsync(req, ct).ConfigureAwait(false);
        await Comprobar(res, ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        return Leer(doc.RootElement);
    }
}
