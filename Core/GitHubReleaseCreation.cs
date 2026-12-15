#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core;

public sealed class GitHubReleaseCreation(HttpClient http)
{
    public sealed record Solicitud(string Tag, string Destino, string Nombre, string Cuerpo, bool Borrador, bool Previa);
    public sealed record Resultado(long Id, bool Borrador);
    /// <summary>Rechazo previo a cualquier escritura en GitHub: no puede quedar nada parcial.</summary>
    public sealed class SinEscrituraException(string mensaje) : InvalidOperationException(mensaje);
    public static void Validar(Solicitud s, IReadOnlyList<string> archivos)
    {
        if (string.IsNullOrWhiteSpace(s.Tag) || s.Tag.Length > 255 || s.Tag.Any(c => char.IsWhiteSpace(c) || char.IsControl(c)) || string.IsNullOrWhiteSpace(s.Destino) || s.Destino.Any(char.IsControl) || string.IsNullOrWhiteSpace(s.Nombre) || s.Nombre.Length > 256 || s.Cuerpo.Length > 65536)
            throw new ArgumentException("Introduce tag, rama o SHA, título y descripción válidos.");
        var nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string ruta in archivos)
        {
            var f = new FileInfo(ruta);
            if (!f.Exists || f.Length == 0 || f.Length >= 2L * 1024 * 1024 * 1024 || !nombres.Add(f.Name))
                throw new ArgumentException("Los adjuntos deben existir, tener nombres distintos, no estar vacíos y pesar menos de 2 GiB.");
        }
    }
    private async Task<JsonDocument> Enviar(HttpMethod metodo, string url, string token, HttpContent? contenido, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(metodo, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        req.Content = contenido;
        using var res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        if (!res.IsSuccessStatusCode) throw new InvalidOperationException($"GitHub devolvió HTTP {(int)res.StatusCode}. Comprueba permisos Contents y el inventario antes de repetir.");
        using var flujo = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        return await JsonDocument.ParseAsync(flujo, cancellationToken: ct).ConfigureAwait(false);
    }
    private static StringContent Json(object datos) => new(JsonSerializer.Serialize(datos), Encoding.UTF8, "application/json");
    public async Task<Resultado> CrearAsync(string repo, string token, Solicitud s, IReadOnlyList<string> archivos, Action<long,string> progreso, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        Validar(s, archivos);
        string raiz = $"https://api.github.com/repos/{repo}";
        // Inventario paginado: incluye borradores visibles para la credencial habitual.
        var lector = new GitHubReleasesTagsReader(http);
        for (int p = 1; ; p++)
        {
            var lista = await lector.ReleasesAsync(repo, token, p, ct).ConfigureAwait(false);
            var existente = lista.Elementos.FirstOrDefault(r => string.Equals(r.Tag, s.Tag, StringComparison.Ordinal));
            if (existente != null) throw new SinEscrituraException($"Ya existe una release para el tag {s.Tag} (ID {existente.Id}).");
            if (!lista.HaySiguiente) break;
            if (p >= 100) throw new SinEscrituraException("Inventario demasiado extenso; no se puede descartar un duplicado.");
        }
        // Primero borrador: no exponer una publicación incompleta ni marcarla latest.
        using var creada = await Enviar(HttpMethod.Post, raiz + "/releases", token, Json(new { tag_name = s.Tag, target_commitish = s.Destino, name = s.Nombre, body = s.Cuerpo, draft = true, prerelease = s.Previa, make_latest = "false" }), ct).ConfigureAwait(false);
        long id = creada.RootElement.GetProperty("id").GetInt64();
        if (id <= 0) throw new InvalidOperationException("GitHub no devolvió un identificador válido. Consulta antes de repetir.");
        progreso(id, "Borrador creado");
        foreach (string ruta in archivos)
        {
            using var stream = File.OpenRead(ruta);
            long longitudEsperada = stream.Length;
            using var contenido = new StreamContent(stream);
            contenido.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            using var adjunto = await Enviar(HttpMethod.Post, $"https://uploads.github.com/repos/{repo}/releases/{id}/assets?name={Uri.EscapeDataString(Path.GetFileName(ruta))}", token, contenido, ct).ConfigureAwait(false);
            if (adjunto.RootElement.GetProperty("state").GetString() != "uploaded" ||
                !adjunto.RootElement.TryGetProperty("size", out var tamano) || tamano.GetInt64() != longitudEsperada) throw new InvalidOperationException("Adjunto no confirmado por GitHub.");
            progreso(id, "Adjunto confirmado: " + Path.GetFileName(ruta));
        }
        if (!s.Borrador)
        {
            using var publicada = await Enviar(HttpMethod.Patch, raiz + $"/releases/{id}", token, Json(new { draft = false, prerelease = s.Previa, make_latest = "false" }), ct).ConfigureAwait(false);
            if (publicada.RootElement.GetProperty("draft").GetBoolean()) throw new InvalidOperationException("GitHub no confirmó la publicación.");
            progreso(id, "Publicación confirmada");
        }
        return new Resultado(id, s.Borrador);
    }
}
