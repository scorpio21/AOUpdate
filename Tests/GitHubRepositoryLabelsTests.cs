using System.Net;
using System.Net.Http;
using System.Text.Json;
using AOUpdate.Core;
using Xunit;

public class GitHubRepositoryLabelsTests
{
    [Fact]
    public void NormalizaColorYNombre()
    {
        Assert.Equal(new GitHubRepositoryLabels.Etiqueta("bug", "aabbcc", ""),
            GitHubRepositoryLabels.Validar(" bug ", "#AABBCC", null));
    }

    [Theory]
    [InlineData("", "abcdef", "")]
    [InlineData("bug", "12345", "")]
    [InlineData("bug", "zzzzzz", "")]
    [InlineData("bug\nfix", "abcdef", "")]
    public void RechazaDatosInvalidos(string nombre, string color, string descripcion) =>
        Assert.Throws<ArgumentException>(() => GitHubRepositoryLabels.Validar(nombre, color, descripcion));

    [Fact]
    public async Task ConsultaPaginadaSinSeguirUrlExterna()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Simulado((req, ct) => {
            llamadas++;
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Equal($"https://api.github.com/repos/scorpio21/pruebas/labels?per_page=100&page={llamadas}", req.RequestUri!.ToString());
            var res = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(llamadas == 1 ?
                "[{\"name\":\"z\",\"color\":\"abcdef\",\"description\":null}]" : "[{\"name\":\"a\",\"color\":\"abcdef\"}]") };
            if (llamadas == 1) res.Headers.TryAddWithoutValidation("Link", "<https://example.invalid/>; rel=\"next\"");
            return Task.FromResult(res);
        }));
        var lista = await new GitHubRepositoryLabels(http).ConsultarAsync("scorpio21/pruebas", "secreto");
        Assert.Equal(new[] { "a", "z" }, lista.Select(x => x.Nombre));
        Assert.Equal(2, llamadas);
    }

    [Fact]
    public async Task CreaConPostYDatosNormalizados()
    {
        using var http = new HttpClient(new Simulado(async (req, ct) => {
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/pruebas/labels", req.RequestUri!.ToString());
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            using var doc = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            Assert.Equal("bug", doc.RootElement.GetProperty("name").GetString());
            Assert.Equal("abcdef", doc.RootElement.GetProperty("color").GetString());
            Assert.Equal("Prueba", doc.RootElement.GetProperty("description").GetString());
            return new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent(doc.RootElement.GetRawText()) };
        }));
        Assert.Equal("bug", (await new GitHubRepositoryLabels(http).CrearAsync("scorpio21/pruebas", "secreto", "bug", "#ABCDEF", "Prueba")).Nombre);
    }

    [Fact]
    public async Task Error403NoExponeCuerpo()
    {
        using var http = new HttpClient(new Simulado((req, ct) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden) {
            Content = new StringContent("{\"message\":\"secreto\"}") })));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubRepositoryLabels(http).ConsultarAsync("scorpio21/pruebas", "secreto"));
        Assert.Contains("403", ex.Message);
        Assert.DoesNotContain("secreto", ex.Message);
    }

    private sealed class Simulado(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => responder(request, cancellationToken);
    }
}
