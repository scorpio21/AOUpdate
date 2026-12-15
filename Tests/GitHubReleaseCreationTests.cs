using System.Net;
using AOUpdate.Core;
using Xunit;

public class GitHubReleaseCreationTests
{
    private static GitHubReleaseCreation.Solicitud Solicitud(bool borrador = true) => new("v1", "main", "Prueba", "**Texto**", borrador, false);
    [Fact]
    public void RechazaTagVacio() => Assert.Throws<ArgumentException>(() => GitHubReleaseCreation.Validar(Solicitud() with { Tag = "" }, Array.Empty<string>()));
    [Fact]
    public void RechazaAdjuntoInexistente() => Assert.Throws<ArgumentException>(() => GitHubReleaseCreation.Validar(Solicitud(), new[] { Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()) }));
    [Fact]
    public async Task BorradorNoPublica()
    {
        using var h = new Handler("[]", "{\"id\":42}"); using var http = new HttpClient(h);
        var r = await new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(), Array.Empty<string>(), (_, _) => { });
        Assert.True(r.Borrador); Assert.Equal(42L, r.Id); Assert.Equal(new[] { "GET", "POST" }, h.Metodos);
        Assert.Contains("\"draft\":true", h.Cuerpos[1]);
    }
    [Fact]
    public async Task EstablePublicaSoloTrasCrearBorrador()
    {
        using var h = new Handler("[]", "{\"id\":42}", "{\"draft\":false}"); using var http = new HttpClient(h);
        var r = await new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(false), Array.Empty<string>(), (_, _) => { });
        Assert.False(r.Borrador); Assert.Equal(new[] { "GET", "POST", "PATCH" }, h.Metodos);
        Assert.Contains("\"make_latest\":\"false\"", h.Cuerpos[2]);
    }
    [Fact]
    public async Task FalloAdjuntoNoPublica()
    {
        string f = Path.GetTempFileName();
        try
        {
            File.WriteAllText(f, "x");
            using var h = new Handler("[]", "{\"id\":42}", "{\"state\":\"starter\"}"); using var http = new HttpClient(h);
            await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(false), new[] { f }, (_, _) => { }));
            Assert.Equal(new[] { "GET", "POST", "POST" }, h.Metodos);
        }
        finally { File.Delete(f); }
    }
    [Fact]
    public async Task DuplicadoNoEscribe()
    {
        using var h = new Handler("[{\"id\":1,\"tag_name\":\"v1\",\"draft\":true,\"prerelease\":false,\"assets\":[]}]"); using var http = new HttpClient(h);
        var ex = await Assert.ThrowsAsync<GitHubReleaseCreation.SinEscrituraException>(() => new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(), Array.Empty<string>(), (_, _) => { }));
        Assert.Contains("ID 1", ex.Message);
        Assert.Equal("GET", Assert.Single(h.Metodos));
    }
    [Fact]
    public async Task AdjuntoConfirmadoAntesDePublicar()
    {
        string f = Path.GetTempFileName();
        try
        {
            File.WriteAllText(f, "x");
            using var h = new Handler("[]", "{\"id\":42}", "{\"state\":\"uploaded\",\"size\":1}", "{\"draft\":false}");
            using var http = new HttpClient(h);
            await new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(false), new[] { f }, (_, _) => { });
            Assert.Equal(new[] { "GET", "POST", "POST", "PATCH" }, h.Metodos);
            Assert.Equal("uploads.github.com", h.Uris[2].Host);
            Assert.Equal("api.github.com", h.Uris[3].Host);
            Assert.Equal("x", h.Cuerpos[2]);
        }
        finally { File.Delete(f); }
    }
    [Fact]
    public async Task CancelacionPreviaNoEnviaPeticiones()
    {
        using var h = new Handler(); using var http = new HttpClient(h);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new GitHubReleaseCreation(http).CrearAsync("owner/repo", "token", Solicitud(), Array.Empty<string>(), (_, _) => { }, new CancellationToken(true)));
        Assert.Empty(h.Metodos);
    }
    private sealed class Handler(params string[] respuestas) : HttpMessageHandler
    {
        public List<string> Metodos { get; } = new();
        public List<Uri> Uris { get; } = new();
        public List<string> Cuerpos { get; } = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            int i = Metodos.Count; Metodos.Add(req.Method.Method); Uris.Add(req.RequestUri!); Cuerpos.Add(req.Content == null ? "" : await req.Content.ReadAsStringAsync(ct));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(respuestas[i]) };
        }
    }
}
