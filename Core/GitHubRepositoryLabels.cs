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

    public async Task<string> DiagnosticarCredencialAsync(string repo, string token, CancellationToken ct = default)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        async Task<string> Consultar(string ruta, Func<JsonElement, string> leer)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/" + ruta);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
            req.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var res = await cliente.SendAsync(req, ct).ConfigureAwait(false);
            if (!res.IsSuccessStatusCode) return $"HTTP {(int)res.StatusCode}";
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            return leer(doc.RootElement);
        }
        string usuario = await Consultar("user", e =>
            e.TryGetProperty("login", out var login) && login.ValueKind == JsonValueKind.String &&
            Regex.IsMatch(login.GetString() ?? "", @"\A[A-Za-z0-9-]{1,39}\z") ? login.GetString()! : "desconocido").ConfigureAwait(false);
        string acceso = await Consultar("repos/" + repo, e =>
        {
            if (!e.TryGetProperty("permissions", out var permisos) || permisos.ValueKind != JsonValueKind.Object)
                return "lectura correcta; permisos no informados";
            string Nivel(string nombre) => permisos.TryGetProperty(nombre, out var v) ?
                v.ValueKind == JsonValueKind.True ? "sí" : v.ValueKind == JsonValueKind.False ? "no" : "?" : "?";
            return $"lectura correcta; push={Nivel("push")}, admin={Nivel("admin")}, triage={Nivel("triage")}";
        }).ConfigureAwait(false);
        return $"Cuenta API: {usuario}. Repositorio {repo}: {acceso}. Estos datos no acreditan el permiso Issues del PAT.";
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

    // La cabecera indica requisitos del endpoint, nunca permisos concedidos al PAT.
    private static string PermisosCreacion(HttpResponseMessage respuesta)
    {
        var reconocidos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (respuesta.Headers.TryGetValues("X-Accepted-GitHub-Permissions", out var valores))
        {
            foreach (string valor in valores)
            foreach (string permiso in valor.Split(';', ','))
            {
                if (permiso.Trim().Equals("issues=write", StringComparison.OrdinalIgnoreCase))
                    reconocidos.Add("Issues: escritura");
                if (permiso.Trim().Equals("pull_requests=write", StringComparison.OrdinalIgnoreCase))
                    reconocidos.Add("Pull requests: escritura");
            }
        }
        string cabecera = reconocidos.Count == 0 ? "Sin requisitos reconocidos en la cabecera de GitHub." :
            "Requisitos reconocidos en la cabecera de GitHub: " + string.Join(" / ", reconocidos.OrderBy(x => x, StringComparer.Ordinal)) + ".";
        return cabecera + " Para crear etiquetas se requiere Issues o Pull requests con escritura. " +
            "Comprueba el propietario, el acceso a este repositorio y los permisos del PAT habitual; la lectura pública no confirma escritura.";
    }

    public async Task<string> ProbarEscrituraAsync(string repo, string token)
    {
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        if (!repo.Equals("scorpio21/pruebas", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("La prueba de escritura solo está habilitada en scorpio21/pruebas.");
        token = GitHubMaintenanceCredentialStore.Validar(token);
        string nombre = "aoupdate-diagnostico-" + Guid.NewGuid().ToString("N")[..20];
        using var req = Solicitud(HttpMethod.Post, repo, token);
        req.Content = new StringContent(JsonSerializer.Serialize(new {
            name = nombre, color = "808080", description = "Diagnóstico temporal AOUpdate"
        }), Encoding.UTF8, "application/json");
        try
        {
            using var res = await cliente.SendAsync(req).ConfigureAwait(false);
            if (res.StatusCode != System.Net.HttpStatusCode.Created)
                return $"Creación no confirmada: HTTP {(int)res.StatusCode}. Si existe, revisa manualmente {nombre}.";
        }
        catch (Exception)
        {
            return $"Creación no confirmada por error de conexión. Revisa si existe {nombre}.";
        }
        try
        {
            using var borrar = Solicitud(HttpMethod.Delete, repo, token, "/" + Uri.EscapeDataString(nombre));
            using var res = await cliente.SendAsync(borrar).ConfigureAwait(false);
            if (res.StatusCode == System.Net.HttpStatusCode.NoContent)
                return "Escritura confirmada: HTTP 201. Etiqueta temporal eliminada: HTTP 204.";
            return $"Escritura confirmada: HTTP 201. Eliminación no confirmada: HTTP {(int)res.StatusCode}. Revisa {nombre}.";
        }
        catch (Exception)
        {
            return $"Escritura confirmada: HTTP 201. Eliminación no confirmada. Revisa {nombre}.";
        }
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
        if (res.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            string diagnostico = await GitHubMaintenancePolicy.DiagnosticarAsync(res, ct).ConfigureAwait(false);
            throw new InvalidOperationException(diagnostico + " POST labels en " +
                GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo) + ". " + PermisosCreacion(res));
        }
        await Comprobar(res, ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        return Leer(doc.RootElement);
    }

    private static string RutaEtiqueta(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50 || nombre.Any(char.IsControl) || nombre is "." or "..")
            throw new ArgumentException("Nombre original de etiqueta no válido.");
        return "/" + Uri.EscapeDataString(nombre);
    }

    public async Task<Etiqueta> EditarAsync(string repo, string token, string original, string nombre,
        string color, string? descripcion, CancellationToken ct = default)
    {
        var etiqueta = Validar(nombre, color, descripcion);
        using var req = Solicitud(HttpMethod.Patch, repo, token, RutaEtiqueta(original));
        req.Content = new StringContent(JsonSerializer.Serialize(new {
            new_name = etiqueta.Nombre, color = etiqueta.Color, description = etiqueta.Descripcion
        }), Encoding.UTF8, "application/json");
        using var res = await cliente.SendAsync(req, ct).ConfigureAwait(false);
        await Comprobar(res, ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        return Leer(doc.RootElement);
    }

    public async Task EliminarAsync(string repo, string token, string nombre, CancellationToken ct = default)
    {
        using var req = Solicitud(HttpMethod.Delete, repo, token, RutaEtiqueta(nombre));
        using var res = await cliente.SendAsync(req, ct).ConfigureAwait(false);
        await Comprobar(res, ct).ConfigureAwait(false);
        if (res.StatusCode != System.Net.HttpStatusCode.NoContent)
            throw new InvalidOperationException("GitHub no confirmó la eliminación con HTTP 204. Consulta antes de reintentar.");
    }

}
