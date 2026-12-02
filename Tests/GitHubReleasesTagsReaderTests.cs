using System.Net;
using AOUpdate.Core;
using Xunit;

public class GitHubReleasesTagsReaderTests
{
    [Fact]
    public async Task ReleasesDistingueEstadosYPagina()
    {
        using var h = new Handler("""[{"id":1,"tag_name":"v1","name":"Final","draft":false,"prerelease":false,"published_at":"2026-01-01T10:00:00Z","assets":[{}]},{"id":2,"tag_name":"v2","name":null,"draft":true,"prerelease":false,"published_at":null,"assets":[]},{"id":3,"tag_name":"v3-beta","name":"Beta","draft":false,"prerelease":true,"assets":[]}]""") { Next = true };
        using var c = new HttpClient(h);
        var p = await new GitHubReleasesTagsReader(c).ReleasesAsync("owner/repo","token",2);
        Assert.Equal(new[]{"Estable","Borrador","Prerelease"},p.Elementos.Select(r=>r.Estado));
        Assert.Equal(1,p.Elementos[0].Archivos);
        Assert.NotNull(p.Elementos[0].Publicada);
        Assert.Null(p.Elementos[1].Publicada);
        Assert.True(p.HaySiguiente);
        Assert.Equal(2,p.Numero);
        Assert.Equal("/repos/owner/repo/releases?per_page=100&page=2",h.Ruta);
    }
    [Fact]
    public async Task TagsConShaYNombreLiteral()
    {
        using var h = new Handler("""[{"name":"version/1","commit":{"sha":"abc123"}}]""");
        using var c = new HttpClient(h);
        var p = await new GitHubReleasesTagsReader(c).TagsAsync("owner/repo","token");
        Assert.Equal(new GitHubReleasesTagsReader.Tag("version/1","abc123"),Assert.Single(p.Elementos));
        Assert.False(p.HaySiguiente);
        Assert.Equal("/repos/owner/repo/tags?per_page=100&page=1",h.Ruta);
    }
    [Fact]
    public async Task InventarioVacioEsValido()
    {
        using var h = new Handler("[]"); using var c = new HttpClient(h);
        Assert.Empty((await new GitHubReleasesTagsReader(c).ReleasesAsync("owner/repo","token")).Elementos);
    }
    [Fact]
    public async Task ErrorHttpNoExponeCuerpo()
    {
        using var h = new Handler("secreto") { Status = HttpStatusCode.Forbidden }; using var c = new HttpClient(h);
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(()=>new GitHubReleasesTagsReader(c).TagsAsync("owner/repo","token"));
        Assert.Contains("403",ex.Message); Assert.DoesNotContain("secreto",ex.Message);
    }
    [Fact]
    public async Task JsonIncompletoNoSeInterpretaComoInventarioVacio()
    {
        using var h = new Handler("[{}]"); using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new GitHubReleasesTagsReader(c).ReleasesAsync("owner/repo","token"));
    }
    [Fact]
    public async Task CancelacionSinPeticion()
    {
        using var h = new Handler("[]"); using var c = new HttpClient(h);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>new GitHubReleasesTagsReader(c).TagsAsync("owner/repo","token",ct:new CancellationToken(true)));
        Assert.Null(h.Ruta);
    }
    [Fact]
    public async Task RepositorioInvalidoSinPeticion()
    {
        using var h = new Handler("[]"); using var c = new HttpClient(h);
        await Assert.ThrowsAsync<ArgumentException>(()=>new GitHubReleasesTagsReader(c).TagsAsync("owner/../x","token"));
        Assert.Null(h.Ruta);
    }
    [Fact]
    public async Task PaginaInvalidaSinPeticion()
    {
        using var h = new Handler("[]"); using var c = new HttpClient(h);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(()=>new GitHubReleasesTagsReader(c).TagsAsync("owner/repo","token",0));
        Assert.Null(h.Ruta);
    }
    private sealed class Handler(string json) : HttpMessageHandler
    {
        public string? Ruta { get; private set; }
        public bool Next { get; init; }
        public HttpStatusCode Status { get; init; } = HttpStatusCode.OK;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Get,req.Method);
            Assert.Equal("https",req.RequestUri!.Scheme);
            Assert.Equal("api.github.com",req.RequestUri.Host);
            Assert.Equal("token",req.Headers.Authorization?.Parameter);
            Ruta = req.RequestUri.PathAndQuery;
            var resp = new HttpResponseMessage(Status){Content = new StringContent(json)};
            if (Next) resp.Headers.TryAddWithoutValidation("Link", "<https://api.github.com/next>; rel=\"next\"");
            return Task.FromResult(resp);
        }
    }
}
