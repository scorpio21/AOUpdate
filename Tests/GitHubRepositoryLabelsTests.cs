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

    [Theory]
    [InlineData("issues=write; pull_requests=write", true)]
    [InlineData("secreto=write", false)]
    [InlineData(null, false)]
    public async Task Creacion403DiagnosticaRequisitosSinExponerCabeceras(string? cabecera, bool reconocida)
    {
        int llamadas = 0;
        using var http = new HttpClient(new Simulado((req, ct) => {
            llamadas++;
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            var res = new HttpResponseMessage(HttpStatusCode.Forbidden) {
                Content = new StringContent("{\"message\":\"Resource not accessible by personal access token\"}") };
            if (cabecera != null) res.Headers.TryAddWithoutValidation("X-Accepted-GitHub-Permissions", cabecera);
            return Task.FromResult(res);
        }));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubRepositoryLabels(http)
            .CrearAsync("scorpio21/pruebas", "secreto", "bug", "abcdef", null));
        Assert.Contains("POST labels en scorpio21/pruebas", ex.Message);
        Assert.Contains("PAT", ex.Message);
        Assert.Contains(reconocida ? "Requisitos reconocidos" : "Sin requisitos reconocidos", ex.Message);
        Assert.DoesNotContain("secreto", ex.Message);
        Assert.Equal(1, llamadas);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DiagnosticoUsaMismoTokenYSoloGet(bool acceso)
    {
        int llamadas = 0;
        using var http = new HttpClient(new Simulado((req, ct) => {
            llamadas++;
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            Assert.Equal(llamadas == 1 ? "https://api.github.com/user" : "https://api.github.com/repos/scorpio21/pruebas", req.RequestUri!.ToString());
            return Task.FromResult(new HttpResponseMessage(llamadas == 1 || acceso ? HttpStatusCode.OK : HttpStatusCode.Forbidden) {
                Content = new StringContent(llamadas == 1 ? "{\"login\":\"scorpio21\"}" : "{\"permissions\":{\"push\":true,\"admin\":false}}") });
        }));
        string resultado = await new GitHubRepositoryLabels(http).DiagnosticarCredencialAsync("scorpio21/pruebas", "secreto");
        Assert.Contains("Cuenta API: scorpio21", resultado);
        Assert.Contains(acceso ? "push=sí, admin=no, triage=?" : "HTTP 403", resultado);
        Assert.Contains("no acreditan", resultado);
        Assert.DoesNotContain("secreto", resultado);
        Assert.Equal(2, llamadas);
    }

    [Fact]
    public void HuellaDiagnosticaEsEstableYNoEsElToken()
    {
        string huella = GitHubCredentialMetadataStore.HuellaDiagnostica("secreto");
        Assert.Matches("^[0-9A-F]{16}$", huella);
        Assert.Equal(huella, GitHubCredentialMetadataStore.HuellaDiagnostica("secreto"));
        Assert.NotEqual(huella, GitHubCredentialMetadataStore.HuellaDiagnostica("otro"));
    }

    [Theory]
    [InlineData(201, 204, 2, "Etiqueta temporal eliminada")]
    [InlineData(403, 204, 1, "HTTP 403")]
    [InlineData(201, 403, 2, "Eliminación no confirmada")]
    public async Task PruebaEscrituraCreaYBorraSoloSuEtiqueta(int post, int delete, int esperadas, string mensaje)
    {
        int llamadas = 0;
        string nombre = "";
        using var cliente = new HttpClient(new Simulado(async (req, ct) =>
        {
            llamadas++;
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            if (llamadas == 1)
            {
                Assert.Equal(HttpMethod.Post, req.Method);
                using var doc = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
                nombre = doc.RootElement.GetProperty("name").GetString()!;
                Assert.StartsWith("aoupdate-diagnostico-", nombre);
                return new HttpResponseMessage((HttpStatusCode)post);
            }
            Assert.Equal(HttpMethod.Delete, req.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/pruebas/labels/" + nombre, req.RequestUri!.AbsoluteUri);
            return new HttpResponseMessage((HttpStatusCode)delete);
        }));
        string resultado = await new GitHubRepositoryLabels(cliente).ProbarEscrituraAsync("scorpio21/pruebas", "secreto");
        Assert.Equal(esperadas, llamadas);
        Assert.Contains(mensaje, resultado);
        Assert.DoesNotContain("secreto", resultado);
    }

    [Fact]
    public async Task PruebaEscrituraRechazaOtrosRepositorios()
    {
        using var cliente = new HttpClient(new Simulado((_, _) => throw new Exception("No debe enviar solicitudes")));
        await Assert.ThrowsAsync<ArgumentException>(() => new GitHubRepositoryLabels(cliente).ProbarEscrituraAsync("scorpio21/AOUpdate", "secreto"));
    }

    [Fact]
    public async Task EditaConPatchNombreOriginalCodificado()
    {
        using var http = new HttpClient(new Simulado(async (req, ct) => {
            Assert.Equal(HttpMethod.Patch, req.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/pruebas/labels/bug%20%231", req.RequestUri!.AbsoluteUri);
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            using var doc = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
            Assert.Equal("nuevo", doc.RootElement.GetProperty("new_name").GetString());
            Assert.Equal("aabbcc", doc.RootElement.GetProperty("color").GetString());
            Assert.Equal("", doc.RootElement.GetProperty("description").GetString());
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"name\":\"nuevo\",\"color\":\"aabbcc\",\"description\":\"\"}") };
        }));
        var resultado = await new GitHubRepositoryLabels(http).EditarAsync("scorpio21/pruebas", "secreto", "bug #1", "nuevo", "#AABBCC", null);
        Assert.Equal("nuevo", resultado.Nombre);
    }

    [Fact]
    public async Task EliminaConDeleteY204()
    {
        using var http = new HttpClient(new Simulado((req, ct) => {
            Assert.Equal(HttpMethod.Delete, req.Method);
            Assert.Equal("https://api.github.com/repos/scorpio21/pruebas/labels/bug%20%231", req.RequestUri!.AbsoluteUri);
            Assert.Equal("secreto", req.Headers.Authorization!.Parameter);
            Assert.Null(req.Content);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
        }));
        await new GitHubRepositoryLabels(http).EliminarAsync("scorpio21/pruebas", "secreto", "bug #1");
    }

    [Fact]
    public async Task Eliminar403NoReintentaNiExponeToken()
    {
        int llamadas = 0;
        using var http = new HttpClient(new Simulado((req, ct) => {
            llamadas++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden) { Content = new StringContent("{\"message\":\"secreto\"}") });
        }));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => new GitHubRepositoryLabels(http).EliminarAsync("scorpio21/pruebas", "secreto", "bug"));
        Assert.Contains("403", ex.Message);
        Assert.DoesNotContain("secreto", ex.Message);
        Assert.Equal(1, llamadas);
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    public async Task RechazaSegmentosDeRuta(string nombre)
    {
        using var http = new HttpClient(new Simulado((_, _) => throw new Exception("No debe enviar solicitudes")));
        await Assert.ThrowsAsync<ArgumentException>(() => new GitHubRepositoryLabels(http).EliminarAsync("scorpio21/pruebas", "secreto", nombre));
    }

    private sealed class Simulado(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => responder(request, cancellationToken);
    }
}
