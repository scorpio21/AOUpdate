#nullable enable
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core;

public sealed class BitbucketRepos(HttpClient http, BitbucketCredentialStore.Datos datos)
{
    private readonly BitbucketCredentialStore.Datos cuenta = BitbucketCredentialStore.Validar(datos);
    public sealed record Grupo(string Id, string Nombre) { public override string ToString() => Nombre + " (" + Id + ")"; }
    public sealed record Repo(string Nombre, string Ruta, string Visibilidad, string Git, string Web);
    private static string Texto(JsonElement e, string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
    private static string Segmento(string s) => !string.IsNullOrWhiteSpace(s) && s != "." && s != ".." && !s.Contains('/') && !s.Contains('\\') ? Uri.EscapeDataString(s) : throw new ArgumentException("Identificador no válido.");
    private async Task<JsonElement> Solicitar(Uri uri, HttpMethod metodo, object? cuerpo, CancellationToken ct)
    {
        var raiz = BitbucketApi.ApiBase(cuenta);
        if (!raiz.IsBaseOf(uri) || uri.UserInfo.Length != 0 || uri.Fragment.Length != 0) throw new InvalidOperationException("URL de API no permitida.");
        using var req = new HttpRequestMessage(metodo, uri);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        req.Headers.Authorization = cuenta.Cloud ? new("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(cuenta.Correo + ":" + cuenta.Token))) : new("Bearer", cuenta.Token);
        if (cuerpo != null) req.Content = new StringContent(JsonSerializer.Serialize(cuerpo), Encoding.UTF8, "application/json");
        // Para escrituras PR basta el estado HTTP; no dependemos del cuerpo de éxito.
        bool escrituraPr = metodo == HttpMethod.Post && (uri.AbsolutePath.Contains("/pullrequests", StringComparison.Ordinal) || uri.AbsolutePath.Contains("/pull-requests", StringComparison.Ordinal));
        using var res = await http.SendAsync(req, escrituraPr ? HttpCompletionOption.ResponseHeadersRead : HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
        if (!res.IsSuccessStatusCode)
        {
            var detalle = DetalleError(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            throw new InvalidOperationException($"Bitbucket HTTP {(int)res.StatusCode} ({metodo} {uri.AbsolutePath}). {detalle}");
        }
        // Un 2xx confirma la aceptación HTTP, no necesariamente el estado final.
        // La consulta posterior obtiene el estado real de la PR.
        if (escrituraPr) return default;
        var contenido = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        using var json = JsonDocument.Parse(contenido);
        return json.RootElement.Clone();
    }
    private string DetalleError(string contenido)
    {
        try
        {
            using var doc = JsonDocument.Parse(contenido);
            var raiz = doc.RootElement;
            string mensaje = "";
            if (raiz.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
                mensaje = Texto(error, "message");
            else if (raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Array && errores.GetArrayLength() > 0)
                mensaje = Texto(errores[0], "message");
            if (mensaje.Length > 0)
            {
                mensaje = mensaje.Replace(cuenta.Token, "[oculto]", StringComparison.Ordinal);
                mensaje = mensaje.Replace(Convert.ToBase64String(Encoding.UTF8.GetBytes(cuenta.Correo + ":" + cuenta.Token)), "[oculto]", StringComparison.Ordinal);
                if (cuenta.Correo.Length > 0) mensaje = mensaje.Replace(cuenta.Correo, "[oculto]", StringComparison.OrdinalIgnoreCase);
                mensaje = System.Text.RegularExpressions.Regex.Replace(mensaje, @"[\p{Cc}\p{Cf}]+", " ");
                return mensaje.Length > 350 ? mensaje.Substring(0, 350) + "…" : mensaje;
            }
        }
        catch (JsonException) { }
        catch (InvalidOperationException) { }
        return "Comprueba permisos y configuración.";
    }
    public async Task<List<Grupo>> ProyectosAsync(string workspace, CancellationToken ct)
    {
        if (!cuenta.Cloud) throw new InvalidOperationException("Los proyectos Server se consultan como grupos.");
        var resultado = new List<Grupo>();
        foreach (var e in await Paginas("workspaces/" + Segmento(workspace) + "/projects", ct).ConfigureAwait(false))
        {
            var id = Texto(e, "key"); var nombre = Texto(e, "name");
            if (id.Length > 0) resultado.Add(new(id, nombre.Length > 0 ? nombre : id));
        }
        return resultado;
    }
    private async Task<List<JsonElement>> Paginas(string ruta, CancellationToken ct, string filtro = "", int longitudCloud = 100)
    {
        var baseApi = BitbucketApi.ApiBase(cuenta);
        var inicial = new Uri(baseApi, ruta + (cuenta.Cloud ? "?pagelen=" + longitudCloud.ToString(System.Globalization.CultureInfo.InvariantCulture) : "?limit=100") + filtro);
        Uri? siguiente = inicial;
        var vistos = new HashSet<string>();
        var lista = new List<JsonElement>();
        while (siguiente != null)
        {
            ct.ThrowIfCancellationRequested();
            if (vistos.Count >= 200 || !vistos.Add(siguiente.AbsoluteUri)) throw new InvalidOperationException("Paginación excesiva o repetida.");
            var pag = await Solicitar(siguiente, HttpMethod.Get, null, ct).ConfigureAwait(false);
            foreach (var item in pag.GetProperty("values").EnumerateArray()) lista.Add(item.Clone());
            siguiente = null;
            if (cuenta.Cloud)
            {
                var next = Texto(pag, "next");
                if (next.Length > 0) siguiente = new Uri(baseApi, next);
            }
            else if (pag.TryGetProperty("isLastPage", out var fin) && fin.ValueKind == JsonValueKind.False)
            {
                int start = pag.GetProperty("nextPageStart").GetInt32();
                siguiente = new Uri(baseApi, ruta + "?limit=100" + filtro + "&start=" + start.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        return lista;
    }
    public async Task<List<Grupo>> GruposAsync(CancellationToken ct)
    {
        var resultado = new List<Grupo>();
        foreach (var e in await Paginas(cuenta.Cloud ? "user/workspaces" : "projects", ct).ConfigureAwait(false))
        {
            var grupo = e;
            if (cuenta.Cloud && (!e.TryGetProperty("workspace", out grupo) || grupo.ValueKind != JsonValueKind.Object)) continue;
            var id = Texto(grupo, cuenta.Cloud ? "slug" : "key");
            var nombre = Texto(grupo, "name");
            if (id.Length > 0) resultado.Add(new(id, nombre.Length > 0 ? nombre : id));
        }
        return resultado;
    }
    private string RutaRepos(string grupo) => cuenta.Cloud ? "repositories/" + Segmento(grupo) : "projects/" + Segmento(grupo) + "/repos";
    private Repo Leer(JsonElement e, string grupo)
    {
        string git = "", web = "";
        if (e.TryGetProperty("links", out var links))
        {
            if (links.TryGetProperty("clone", out var clones) && clones.ValueKind == JsonValueKind.Array)
                foreach (var c in clones.EnumerateArray()) if (Texto(c, "name") is "https" or "http") { git = UrlSegura(Texto(c, "href")); if (git.Length > 0) break; }
            if (cuenta.Cloud && links.TryGetProperty("html", out var html)) web = UrlSegura(Texto(html,"href"));
            if (!cuenta.Cloud && links.TryGetProperty("self", out var self) && self.ValueKind == JsonValueKind.Array && self.GetArrayLength()>0) web = UrlSegura(Texto(self[0],"href"));
        }
        string clave = cuenta.Cloud ? "is_private" : "public";
        string vis = e.TryGetProperty(clave, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? (v.GetBoolean() == cuenta.Cloud ? "Privado" : "Público") : "Desconocida";
        return new(Texto(e,"name"), grupo + "/" + Texto(e,"slug"), vis, git, web);
    }
    internal static string UrlSegura(string s)
    {
        if (!Uri.TryCreate(s, UriKind.Absolute, out var u) || u.Scheme != Uri.UriSchemeHttps || u.Query.Length != 0 || u.Fragment.Length != 0) return "";
        return new UriBuilder(u) { UserName = "", Password = "" }.Uri.AbsoluteUri;
    }
    public async Task<List<Repo>> ListarAsync(string grupo, CancellationToken ct)
    {
        var resultado = new List<Repo>();
        foreach (var e in await Paginas(RutaRepos(grupo), ct).ConfigureAwait(false)) resultado.Add(Leer(e, grupo));
        return resultado;
    }
    public sealed record PullRequest(int Id, string Titulo, string Estado, string Origen, string Destino, string Autor, string Descripcion) { public int? Version { get; init; } }
    private static JsonElement Objeto(JsonElement e, string k) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Object ? v : default;
    private static string Campo(JsonElement e, string k) => e.ValueKind == JsonValueKind.Object ? Texto(e, k) : "";
    public async Task<List<string>> RamasCloudAsync(string grupo, string repo, CancellationToken ct)
    {
        if (!cuenta.Cloud) throw new NotSupportedException("Consulta de ramas disponible en Cloud.");
        return await RamasAsync(grupo, repo, ct).ConfigureAwait(false);
    }
    public async Task<List<string>> RamasAsync(string grupo, string repo, CancellationToken ct)
    {
        var resultado = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var e in await Paginas(RutaRepos(grupo) + "/" + Segmento(repo) + (cuenta.Cloud ? "/refs/branches" : "/branches"), ct, longitudCloud: 50).ConfigureAwait(false))
        {
            string nombre = Campo(e, cuenta.Cloud ? "name" : "displayId");
            if (!string.IsNullOrWhiteSpace(nombre)) resultado.Add(nombre);
        }
        return new List<string>(resultado);
    }
    public static string RamaSeleccionada(IReadOnlyList<string> ramas, string anterior, bool destino)
    {
        foreach (var rama in ramas)
            if (string.Equals(rama, anterior, StringComparison.Ordinal)) return rama;
        if (destino)
            foreach (var rama in ramas)
                if (string.Equals(rama, "main", StringComparison.Ordinal)) return rama;
        return "";
    }
    public static string ErrorPullRequest(string mensaje)
    {
        if (mensaje.Contains("resolve all merge conflicts", StringComparison.OrdinalIgnoreCase))
            return "No se puede fusionar: resuelve primero los conflictos entre las ramas.";
        if (mensaje.StartsWith("Bitbucket HTTP 401 ", StringComparison.Ordinal)) return "Bitbucket HTTP 401: comprueba las credenciales.";
        if (mensaje.StartsWith("Bitbucket HTTP 403 ", StringComparison.Ordinal)) return "Bitbucket HTTP 403: comprueba los permisos del token y del repositorio.";
        if (mensaje.StartsWith("Bitbucket HTTP 404 ", StringComparison.Ordinal)) return "Bitbucket HTTP 404: recurso no encontrado o sin acceso.";
        if (mensaje.StartsWith("Bitbucket HTTP 409 ", StringComparison.Ordinal)) return "Bitbucket HTTP 409: conflicto o versión desactualizada. Consulta el estado. Detalle: " + mensaje;
        if (mensaje.StartsWith("Bitbucket HTTP 429 ", StringComparison.Ordinal)) return "Bitbucket HTTP 429: límite de solicitudes alcanzado.";
        return mensaje.StartsWith("Bitbucket HTTP ", StringComparison.Ordinal) ? "Error de Bitbucket. Consulta el estado antes de repetir. Detalle: " + mensaje : "Respuesta no válida. Consulta el estado antes de repetir.";
    }
    public async Task<List<PullRequest>> PullRequestsAsync(string grupo, string repo, string estado, CancellationToken ct)
    {
        if (estado is not ("OPEN" or "MERGED" or "DECLINED")) throw new ArgumentException("Estado no válido.");
        var ruta = RutaRepos(grupo) + "/" + Segmento(repo) + (cuenta.Cloud ? "/pullrequests" : "/pull-requests");
        var resultado = new List<PullRequest>();
        foreach (var e in await Paginas(ruta, ct, "&state=" + estado, longitudCloud: 50).ConfigureAwait(false))
        {
            if (e.ValueKind != JsonValueKind.Object || !e.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.Number || !id.TryGetInt32(out int numero) || numero <= 0) continue;
            var autor = Objeto(e, "author");
            string origen = cuenta.Cloud ? Campo(Objeto(Objeto(e,"source"),"branch"),"name") : Campo(Objeto(e,"fromRef"),"displayId");
            string destino = cuenta.Cloud ? Campo(Objeto(Objeto(e,"destination"),"branch"),"name") : Campo(Objeto(e,"toRef"),"displayId");
            resultado.Add(new(numero, Texto(e,"title"), Texto(e,"state"), origen, destino,
                cuenta.Cloud ? Campo(autor,"display_name") : Campo(Objeto(autor,"user"),"displayName"), Texto(e,"description")) { Version = !cuenta.Cloud && e.TryGetProperty("version", out var version) && version.ValueKind == JsonValueKind.Number && version.TryGetInt32(out int v) && v >= 0 ? v : null });
        }
        return resultado;
    }
    public bool PermiteEscrituraPullRequests => true;
    public bool PuedeCambiarPullRequest(PullRequest? pr) => pr is { Estado: "OPEN" } && (cuenta.Cloud || pr.Version is >= 0);
    private string RutaPullRequests(string grupo, string repo)
    {
        return RutaRepos(grupo) + "/" + Segmento(repo) + (cuenta.Cloud ? "/pullrequests" : "/pull-requests");
    }
    public async Task CrearPullRequestAsync(string grupo, string repo, string titulo, string origen, string destino, CancellationToken ct)
    {
        titulo = titulo.Trim(); origen = origen.Trim(); destino = destino.Trim();
        if (titulo.Length == 0 || origen.Length == 0 || destino.Length == 0 || origen == destino)
            throw new ArgumentException("Indica título y dos ramas diferentes.");
        var ruta = RutaPullRequests(grupo, repo);
        object cuerpo = cuenta.Cloud ? new {
            title = titulo, source = new { branch = new { name = origen } },
            destination = new { branch = new { name = destino } }, close_source_branch = false
        } : new { title = titulo, fromRef = new { id = "refs/heads/" + origen, repository = new { slug = repo, project = new { key = grupo } } }, toRef = new { id = "refs/heads/" + destino, repository = new { slug = repo, project = new { key = grupo } } } };
        await Solicitar(new Uri(BitbucketApi.ApiBase(cuenta), ruta), HttpMethod.Post, cuerpo, ct).ConfigureAwait(false);
    }
    public async Task CambiarPullRequestAsync(string grupo, string repo, int id, bool fusionar, CancellationToken ct, int? version = null)
    {
        if (id <= 0) throw new ArgumentException("ID no válido.");
        var ruta = RutaPullRequests(grupo, repo) + "/" + id.ToString(System.Globalization.CultureInfo.InvariantCulture) + (fusionar ? "/merge" : "/decline");
        if (!cuenta.Cloud && version is not >= 0) throw new ArgumentException("Consulta la versión de la Pull Request antes de operar.");
        if (!cuenta.Cloud) ruta += "?version=" + version!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        object? cuerpo = cuenta.Cloud ? (fusionar ? new { close_source_branch = false } : null) : new { version = version!.Value };
        await Solicitar(new Uri(BitbucketApi.ApiBase(cuenta), ruta), HttpMethod.Post, cuerpo, ct).ConfigureAwait(false);
    }
    public async Task<Repo> CrearAsync(string grupo, string nombre, bool privado, CancellationToken ct, string? proyecto = null)
    {
        nombre = nombre.Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(nombre, @"\A[a-zA-Z0-9][a-zA-Z0-9._-]{0,99}\z")) throw new ArgumentException("Nombre: 1–100 letras ASCII, números, puntos, guiones o guiones bajos.");
        var ruta = RutaRepos(grupo);
        object cuerpo = cuenta.Cloud
            ? new { name = nombre, scm = "git", is_private = privado, project = new { key = string.IsNullOrWhiteSpace(proyecto) ? throw new ArgumentException("Indica la clave del proyecto.") : proyecto.Trim() } }
            : new { name = nombre, scmId = "git", @public = !privado };
        if (cuenta.Cloud) ruta += "/" + Segmento(nombre.ToLowerInvariant());
        return Leer(await Solicitar(new Uri(BitbucketApi.ApiBase(cuenta), ruta), HttpMethod.Post, cuerpo, ct).ConfigureAwait(false), grupo);
    }
}
