using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class GitHubIssueManagementTests
{
    [Fact]
    public void AnalizaNombresYQuitaRepetidos()
    {
        Assert.Equal(new[] { "bug", "security" }, GitHubIssueManagement.ParsearNombres(" bug,security,BUG "));
    }

    [Fact]
    public void PermiteQuitarTodos()
    {
        Assert.Empty(GitHubIssueManagement.ParsearNombres(" "));
    }

    [Theory]
    [InlineData("bug,,test")]
    [InlineData("bug,")]
    [InlineData("\n")]
    public void RechazaEntradasInvalidasSalvoCadenaVacia(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) Assert.Empty(GitHubIssueManagement.ParsearNombres(texto));
        else Assert.Throws<ArgumentException>(() => GitHubIssueManagement.ParsearNombres(texto));
    }

    [Fact]
    public void ParseaAsignadosDeGitHub()
    {
        var issue = GitHubIssueLookup.Parsear(
            "{\"number\":29,\"title\":\"Prueba\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\",\"assignees\":[{\"login\":\"scorpio21\"}]}", 29);
        Assert.Equal("scorpio21", issue.Asignados);
    }

    [Fact]
    public async Task ActualizaSoloEtiquetasConPatch()
    {
        using var http = new HttpClient(new Simulado("labels"));
        await GitHubIssueManagement.ActualizarEtiquetasAsync(http, "scorpio21/AOUpdate", 29,
            "bug,security", CancellationToken.None, "secreto");
    }

    [Fact]
    public async Task ActualizaSoloAsignadosConPatch()
    {
        using var http = new HttpClient(new Simulado("assignees"));
        await GitHubIssueManagement.ActualizarAsignadosAsync(http, "scorpio21/AOUpdate", 29,
            "scorpio21", CancellationToken.None, "secreto");
    }

    [Fact]
    public async Task RechazaSinToken()
    {
        using var http = new HttpClient(new Simulado("labels"));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueManagement.ActualizarEtiquetasAsync(
            http, "scorpio21/AOUpdate", 29, "bug", CancellationToken.None, ""));
    }

    [Fact]
    public async Task ErrorNoRevelaToken()
    {
        using var http = new HttpClient(new Simulado("labels", HttpStatusCode.UnprocessableEntity));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => GitHubIssueManagement.ActualizarEtiquetasAsync(
            http, "scorpio21/AOUpdate", 29, "inexistente", CancellationToken.None, "secreto"));
        Assert.Contains("422", ex.Message);
        Assert.DoesNotContain("secreto", ex.Message);
    }

    private sealed class Simulado : HttpMessageHandler
    {
        private readonly string campo;
        private readonly HttpStatusCode estado;
        public Simulado(string campo, HttpStatusCode estado = HttpStatusCode.OK)
        { this.campo = campo; this.estado = estado; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Patch, request.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/AOUpdate/issues/29", request.RequestUri!.ToString());
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            Assert.Equal("secreto", request.Headers.Authorization!.Parameter);
            using var doc = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct));
            Assert.Single(doc.RootElement.EnumerateObject());
            Assert.True(doc.RootElement.TryGetProperty(campo, out var lista));
            Assert.Equal(JsonValueKind.Array, lista.ValueKind);
            return new HttpResponseMessage(estado);
        }
    }
}
