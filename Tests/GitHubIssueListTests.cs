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
        Assert.Contains("page=2", GitHubIssueLookup.CrearUrlAbiertas("scorpio21/AOUpdate", 2).Query);
        Assert.Throws<ArgumentOutOfRangeException>(() => GitHubIssueLookup.CrearUrlAbiertas("scorpio21/AOUpdate", 6));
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
        Assert.Equal(HttpStatusCode.Forbidden, error.Data["HttpStatusCode"]);
        Assert.Equal(TokenAuthDiagnostic.Problema.AccesoDenegado,
            TokenAuthDiagnostic.Clasificar((Exception)error, true));
    }


    [Fact]
    public async Task ContinuaPaginacionAunqueHayaPullRequests()
    {
        using var http = new HttpClient(new PagedHandler());
        var issues = await GitHubIssueLookup.ListarAbiertasAsync(http, "scorpio21/AOUpdate", CancellationToken.None, "token-prueba");
        Assert.Equal(100, issues.Count);
        Assert.Equal(101, issues[^1].Numero);
    }

    [Fact]
    public void FiltroBuscaNumeroTituloEtiquetasYAsignados()
    {
        var incidencias = new[]
        {
            new GitHubIssueLookup.Incidencia(29, "Integrar GitHub", "open", "https://github.com/a/b/issues/29",
                Etiquetas: "integration", Asignados: "scorpio21"),
            new GitHubIssueLookup.Incidencia(30, "Revisar seguridad", "open", "https://github.com/a/b/issues/30",
                Etiquetas: "security", Asignados: "otro")
        };
        Assert.Equal(2, GitHubIssueLookup.FiltrarAbiertas(incidencias, " ").Count);
        Assert.Equal(29, Assert.Single(GitHubIssueLookup.FiltrarAbiertas(incidencias, "#29")).Numero);
        Assert.Equal(29, Assert.Single(GitHubIssueLookup.FiltrarAbiertas(incidencias, "GITHUB")).Numero);
        Assert.Equal(29, Assert.Single(GitHubIssueLookup.FiltrarAbiertas(incidencias, "integration")).Numero);
        Assert.Equal(29, Assert.Single(GitHubIssueLookup.FiltrarAbiertas(incidencias, "SCORPIO21")).Numero);
        Assert.Empty(GitHubIssueLookup.FiltrarAbiertas(incidencias, "sin resultados"));
    }

    [Fact]
    public void FiltroRechazaColeccionNula() =>
        Assert.Throws<ArgumentNullException>(() => GitHubIssueLookup.FiltrarAbiertas(null!, "29"));

    private sealed class PagedHandler : HttpMessageHandler
    {
        private int llamadas;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            llamadas++;
            Assert.Equal("token-prueba", request.Headers.Authorization?.Parameter);
            if (llamadas == 1)
            {
                Assert.DoesNotContain("page=2", request.RequestUri!.Query);
                var items = new System.Collections.Generic.List<string>();
                for (int i = 1; i <= 99; i++)
                    items.Add($"{{\"number\":{i},\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/{i}\"}}");
                items.Add("{\"number\":100,\"title\":\"PR\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/pull/100\",\"pull_request\":{}}");
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[" + string.Join(",", items) + "]") });
            }
            Assert.Equal(2, llamadas);
            Assert.Contains("page=2", request.RequestUri!.Query);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[{\"number\":101,\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/101\"}]")
            });
        }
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
