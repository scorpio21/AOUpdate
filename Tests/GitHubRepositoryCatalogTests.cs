using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class GitHubRepositoryCatalogTests
{
    [Fact]
    public async Task ListaPublicosYPrivadosPaginados()
    {
        using var c = new HttpClient(new Handler());
        var repos = await new GitHubRepositoryCatalog(c).ReposAsync("token");
        Assert.Equal(new[] { "owner/a", "owner/b" }, repos.Select(r => r.Nombre));
        Assert.True(repos[0].Privado);
        Assert.False(repos[1].Privado);
        Assert.Null(repos[0].Ejecuciones);
    }
    [Fact]
    public async Task ReleasesCuentaTodasLasPaginas()
    {
        using var c = new HttpClient(new Handler());
        Assert.Equal(3, await new GitHubRepositoryCatalog(c).ReleasesAsync("owner/a", "token"));
    }
    [Fact]
    public async Task FalloDePermisosNoSeConvierteEnCero()
    {
        using var c = new HttpClient(new Handler(HttpStatusCode.Forbidden));
        await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubRepositoryCatalog(c).ReleasesAsync("owner/a", "token"));
    }
    private sealed class Handler(HttpStatusCode estado = HttpStatusCode.OK) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Equal("api.github.com", req.RequestUri!.Host);
            Assert.Equal("token", req.Headers.Authorization!.Parameter);
            bool primera = req.RequestUri.Query.Contains("page=1&") || req.RequestUri.Query.EndsWith("page=1");
            string json = req.RequestUri.AbsolutePath == "/user/repos"
                ? primera ? "[{\"full_name\":\"owner/b\",\"private\":false}]" : "[{\"full_name\":\"owner/a\",\"private\":true}]"
                : primera ? "[{},{}]" : "[{}]";
            var resp = new HttpResponseMessage(estado) { Content = new StringContent(json) };
            if (primera) resp.Headers.TryAddWithoutValidation("Link", "<https://api.github.com/example>; rel=\"next\"");
            return Task.FromResult(resp);
        }
    }
}
