using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class GitHubMaintenanceRepositoryCheckTests
{
    [Theory]
    [InlineData("https://github.com/a/b")]
    [InlineData("a/..")]
    [InlineData("a/b?token=x")]
    [InlineData("a/b/c")]
    [InlineData("a/%2e")]
    public void RechazaRutasInvalidas(string ruta) => Assert.Throws<ArgumentException>(() => GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(ruta));

    [Fact]
    public void Normaliza() => Assert.Equal("owner/repo-1", GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(" owner/repo-1 "));

    [Fact]
    public async Task ConsultaTresAreasSinEscritura()
    {
        using var handler = new Handler(HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.NotFound);
        using var cliente = new HttpClient(handler);
        var resultados = await GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, "secreto", "owner/repo");
        Assert.Collection(resultados,
            r => { Assert.Equal("Actions", r.Area); Assert.True(r.LecturaCorrecta); Assert.Contains("Actions Write", r.PermisoEscritura); },
            r => { Assert.Equal("Releases", r.Area); Assert.False(r.LecturaCorrecta); Assert.Contains("403", r.Diagnostico); },
            r => { Assert.Equal("Tags", r.Area); Assert.False(r.LecturaCorrecta); Assert.Contains("404", r.Diagnostico); });
        Assert.All(resultados, r => { Assert.DoesNotContain("secreto", r.Diagnostico); Assert.Contains("No verificado", r.PermisoEscritura); });
        Assert.Equal(new[] { "/repos/owner/repo/actions/runs", "/repos/owner/repo/releases", "/repos/owner/repo/tags" }, handler.Rutas);
    }

    [Fact]
    public async Task LecturaCorrectaNoAcreditaPermisoDeEscritura()
    {
        using var handler = new Handler(HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK);
        using var cliente = new HttpClient(handler);
        var resultados = await GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, "secreto", "owner/repo");
        Assert.Collection(resultados,
            r => Assert.Contains("Actions Read", r.PermisoLectura),
            r => Assert.Contains("Contents Read", r.PermisoLectura),
            r => Assert.Contains("Contents Read", r.PermisoLectura));
        Assert.All(resultados, r =>
        {
            Assert.True(r.LecturaCorrecta);
            Assert.Contains("lectura pública", r.PermisoLectura);
            Assert.Contains("No verificado", r.PermisoEscritura);
            Assert.DoesNotContain("secreto", r.PermisoLectura);
        });
    }

    [Fact]
    public async Task CancelacionNoEnviaPeticiones()
    {
        using var handler = new Handler();
        using var cliente = new HttpClient(handler);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, "secreto", "owner/repo", new CancellationToken(true)));
        Assert.Empty(handler.Rutas);
    }

    private sealed class Handler(params HttpStatusCode[] estados) : HttpMessageHandler
    {
        public List<string> Rutas { get; } = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("api.github.com", request.RequestUri!.Host);
            Assert.Equal("https", request.RequestUri.Scheme);
            Assert.Equal("?per_page=1", request.RequestUri.Query);
            Assert.Equal("secreto", request.Headers.Authorization!.Parameter);
            var estado = estados[Rutas.Count];
            Rutas.Add(request.RequestUri.AbsolutePath);
            return Task.FromResult(new HttpResponseMessage(estado) { Content = new StringContent("secreto") });
        }
    }
}
