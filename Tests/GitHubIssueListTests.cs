using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class GitHubIssueListTests
{
    [Fact]
    public void UrlListaLimitaPaginacion()
    {
        Assert.Equal("https://api.github.com/repos/scorpio21/AOUpdate/issues?state=open&per_page=100",
            GitHubIssueLookup.CrearUrlAbiertas("scorpio21/AOUpdate").ToString());
        Assert.Throws<ArgumentException>(() => GitHubIssueLookup.CrearUrlAbiertas("repo/../otra"));
    }

    [Fact]
    public void DescartaPullRequestsYCerradas()
    {
        const string json = "[" +
            "{\"number\":29,\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}," +
            "{\"number\":30,\"title\":\"PR\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/pull/30\",\"pull_request\":{}}," +
            "{\"number\":31,\"title\":\"Cerrada\",\"state\":\"closed\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/31\"}]";
        var items = GitHubIssueLookup.ParsearAbiertas(json);
        Assert.Single(items);
        Assert.Equal(29, items[0].Numero);
    }

    [Fact]
    public void RechazaJsonQueNoEsLista() =>
        Assert.Throws<FormatException>(() => GitHubIssueLookup.ParsearAbiertas("{}"));

    [Fact]
    public async Task ListaConAutenticacionEnSolicitud()
    {
        using var http = new HttpClient(new Handler());
        var items = await GitHubIssueLookup.ListarAbiertasAsync(http, "scorpio21/AOUpdate", CancellationToken.None, "token-prueba");
        Assert.Single(items);
        Assert.Equal(29, items[0].Numero);
    }

    [Fact]
    public async Task NoFiltraTokenEnErrores()
    {
        using var http = new HttpClient(new ErrorHandler());
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            GitHubIssueLookup.ListarAbiertasAsync(http, "scorpio21/AOUpdate", CancellationToken.None, "token-secreto"));
        Assert.Contains("403", error.Message);
        Assert.DoesNotContain("token-secreto", error.Message);
    }

    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            Assert.Equal("token-prueba", request.Headers.Authorization?.Parameter);
            Assert.Contains("state=open", request.RequestUri?.Query);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[{\"number\":29,\"title\":\"Prueba\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}]")
            });
        }
    }
    private sealed class ErrorHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden));
    }
}
