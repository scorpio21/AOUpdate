using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class GitHubActionsReaderTests
{
    [Fact]
    public async Task WorkflowsConPaginacion()
    {
        using var h = new Handler("""{"total_count":101,"workflows":[{"id":1,"name":"Build","state":"active","path":".github/workflows/build.yml"}]}""");
        h.Next = true;
        using var c = new HttpClient(h);
        var p = await new GitHubActionsReader(c).WorkflowsAsync("owner/repo","token",2);
        Assert.Equal("Build", Assert.Single(p.Elementos).Nombre);
        Assert.Equal(2,p.Numero);
        Assert.Equal(101,p.Total);
        Assert.True(p.HaySiguiente);
        Assert.Equal("/repos/owner/repo/actions/workflows?per_page=100&page=2",h.Ruta);
    }
    [Fact]
    public async Task EjecucionesConFiltrosYConclusionNula()
    {
        using var h = new Handler("""{"total_count":1,"workflow_runs":[{"id":7,"name":"Build","head_branch":"feature/x","status":"queued","conclusion":null,"created_at":"2026-11-29T10:00:00Z"}]}""");
        using var c = new HttpClient(h);
        var p = await new GitHubActionsReader(c).EjecucionesAsync("owner/repo","token",1,42,"queued","feature/x");
        var e = Assert.Single(p.Elementos);
        Assert.Equal(7L,e.Id);
        Assert.Equal("queued",e.Estado);
        Assert.Equal("",e.Resultado);
        Assert.NotNull(e.Creada);
        Assert.False(p.HaySiguiente);
        Assert.Equal("/repos/owner/repo/actions/workflows/42/runs?per_page=100&page=1&status=queued&branch=feature%2Fx",h.Ruta);
    }
    [Theory]
    [InlineData(true, "workflows", "workflows")]
    [InlineData(false, "runs", "workflow_runs")]
    public async Task ContadorUsaPaginaMinimaYTotalApi(bool workflows, string ruta, string campo)
    {
        using var h = new Handler("{\"total_count\":2242,\"" + campo + "\":[{}]}") { Next = true };
        using var c = new HttpClient(h);
        var api = new GitHubActionsReader(c);
        var total = workflows ? await api.TotalWorkflowsAsync("owner/repo", "token") : await api.TotalEjecucionesAsync("owner/repo", "token");
        Assert.Equal(2242, total);
        Assert.Equal($"/repos/owner/repo/actions/{ruta}?per_page=1&page=1", h.Ruta);
    }
    [Theory]
    [InlineData(true, "workflows")]
    [InlineData(false, "workflow_runs")]
    public async Task ContadorVacioVerificadoEsCero(bool workflows, string campo)
    {
        using var c = new HttpClient(new Handler("{\"total_count\":0,\"" + campo + "\":[]}"));
        var api = new GitHubActionsReader(c);
        int total = workflows ? await api.TotalWorkflowsAsync("owner/repo", "token") : await api.TotalEjecucionesAsync("owner/repo", "token");
        Assert.Equal(0, total);
    }

    [Theory]
    [InlineData(true, "workflows")]
    [InlineData(false, "workflow_runs")]
    public async Task Contador403NoDevuelveCeroAunqueCuerpoParezcaInventarioVacio(bool workflows, string campo)
    {
        using var c = new HttpClient(new Handler("{\"total_count\":0,\"" + campo + "\":[]}") { Status = HttpStatusCode.Forbidden });
        var api = new GitHubActionsReader(c);
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
        {
            _ = workflows ? await api.TotalWorkflowsAsync("owner/repo", "token") : await api.TotalEjecucionesAsync("owner/repo", "token");
        });
        Assert.StartsWith("HTTP 403", ex.Message);
    }

    [Fact]
    public async Task ErrorNoExponeCuerpo()
    {
        using var h = new Handler("token secreto") { Status = HttpStatusCode.Forbidden };
        using var c = new HttpClient(h);
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubActionsReader(c).WorkflowsAsync("owner/repo","token"));
        Assert.Contains("403",ex.Message);
        Assert.DoesNotContain("token secreto",ex.Message);
    }
    [Fact]
    public async Task CancelacionSinPeticion()
    {
        using var h = new Handler("{}");
        using var c = new HttpClient(h);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new GitHubActionsReader(c).WorkflowsAsync("owner/repo","token",ct:new CancellationToken(true)));
        Assert.Null(h.Ruta);
    }
    [Fact]
    public async Task FiltroInvalidoSinPeticion()
    {
        using var h = new Handler("{}");
        using var c = new HttpClient(h);
        await Assert.ThrowsAsync<ArgumentException>(async () => await new GitHubActionsReader(c).EjecucionesAsync("owner/repo","token",estado:"x"));
        Assert.Null(h.Ruta);
    }
    private sealed class Handler(string json) : HttpMessageHandler
    {
        public string? Ruta { get; private set; }
        public bool Next { get; set; }
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Get,req.Method);
            Assert.Equal("api.github.com",req.RequestUri!.Host);
            Assert.Equal("token",req.Headers.Authorization!.Parameter);
            Ruta = req.RequestUri.PathAndQuery;
            var resp = new HttpResponseMessage(Status) { Content = new StringContent(json) };
            if (Next) resp.Headers.TryAddWithoutValidation("Link","<https://api.github.com/example?page=3>; rel=\"next\"");
            return Task.FromResult(resp);
        }
    }
}
