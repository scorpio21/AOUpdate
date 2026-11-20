using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class GitHubIssueStateTests
{
    [Theory]
    [InlineData("open")]
    [InlineData("closed")]
    public async Task SoloActualizaEstado(string estado)
    {
        using var http = new HttpClient(new ComprobarEstado(estado));
        await GitHubIssueManagement.CambiarEstadoAsync(http, "scorpio21/AOUpdate", 29,
            estado, CancellationToken.None, "token-prueba");
    }

    [Theory]
    [InlineData("")]
    [InlineData("resolved")]
    [InlineData("OPEN")]
    public async Task RechazaEstadosInvalidos(string estado)
    {
        using var http = new HttpClient(new ComprobarEstado("open"));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueManagement.CambiarEstadoAsync(
            http, "scorpio21/AOUpdate", 29, estado, CancellationToken.None, "token-prueba"));
    }

    [Fact]
    public async Task RequiereToken()
    {
        using var http = new HttpClient(new ComprobarEstado("closed"));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueManagement.CambiarEstadoAsync(
            http, "scorpio21/AOUpdate", 29, "closed", CancellationToken.None, ""));
    }

    [Fact]
    public async Task ErroresNoMuestranCredencial()
    {
        using var http = new HttpClient(new ComprobarEstado("closed", HttpStatusCode.Forbidden));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => GitHubIssueManagement.CambiarEstadoAsync(
            http, "scorpio21/AOUpdate", 29, "closed", CancellationToken.None, "token-prueba"));
        Assert.Contains("403", ex.Message);
        Assert.DoesNotContain("token-prueba", ex.Message);
    }

    private sealed class ComprobarEstado : HttpMessageHandler
    {
        private readonly string esperado;
        private readonly HttpStatusCode codigo;
        public ComprobarEstado(string esperado, HttpStatusCode codigo = HttpStatusCode.OK)
        { this.esperado = esperado; this.codigo = codigo; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Patch, request.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/AOUpdate/issues/29", request.RequestUri!.ToString());
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            using var json = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct));
            Assert.Single(json.RootElement.EnumerateObject());
            Assert.Equal(esperado, json.RootElement.GetProperty("state").GetString());
            return new HttpResponseMessage(codigo);
        }
    }
}
