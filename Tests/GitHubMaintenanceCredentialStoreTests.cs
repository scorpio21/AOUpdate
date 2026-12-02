using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class GitHubMaintenanceCredentialStoreTests
{
    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    [InlineData("a\nb")]
    [InlineData("tók")]
    public void RechazaFormato(string token) => Assert.Throws<ArgumentException>(() => GitHubMaintenanceCredentialStore.Validar(token));
    [Fact]
    public void Normaliza() => Assert.Equal("token", GitHubMaintenanceCredentialStore.Validar(" token "));
    [Fact]
    public void SinCredencialUsaHabitual()
    {
        var store = new GitHubMaintenanceCredentialStore(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "cred.dat"));
        Assert.Equal("habitual", store.Resolver("habitual"));
    }
    [Fact]
    public void GuardaCifraYQuitaEnWindows()
    {
        if (!OperatingSystem.IsWindows()) return;
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var ruta = Path.Combine(dir, "cred.dat");
        try
        {
            var store = new GitHubMaintenanceCredentialStore(ruta);
            store.Guardar("token-separado");
            Assert.Equal("token-separado", store.Resolver("habitual"));
            Assert.DoesNotContain("token-separado", System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(ruta)));
            File.WriteAllBytes(ruta, new byte[] { 1, 2, 3 });
            Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(() => store.Resolver("habitual"));
            store.Eliminar();
            Assert.Equal("habitual", store.Resolver("habitual"));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    [Fact]
    public void RutaOcupadaPorDirectorioNoUsaHabitual()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var store = new GitHubMaintenanceCredentialStore(dir);
            bool alternativa = false;
            var error = Record.Exception(() => store.ResolverConAlternativa(() => { alternativa = true; return "habitual"; }));
            Assert.NotNull(error);
            Assert.False(alternativa);
        }
        finally { Directory.Delete(dir); }
    }
    [Fact]
    public void AusenciaRealEvaluaAlternativaUnaVez()
    {
        var store = new GitHubMaintenanceCredentialStore(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "cred.dat"));
        int llamadas = 0;
        Assert.Equal("habitual", store.ResolverConAlternativa(() => { llamadas++; return "habitual"; }));
        Assert.Equal(1, llamadas);
    }
    [Fact]
    public void TokenSeparadoValidoOCorruptoNoEvaluaAlternativaEnWindows()
    {
        if (!OperatingSystem.IsWindows()) return;
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var ruta = Path.Combine(dir, "cred.dat");
        try
        {
            var store = new GitHubMaintenanceCredentialStore(ruta);
            store.Guardar("separado");
            int llamadas = 0;
            string Alternativa() { llamadas++; return "habitual"; }
            Assert.Equal("separado", store.ResolverConAlternativa(Alternativa));
            File.WriteAllBytes(ruta, new byte[] { 1, 2, 3 });
            Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(() => store.ResolverConAlternativa(Alternativa));
            Assert.Equal(0, llamadas);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    [Theory]
    [InlineData(HttpStatusCode.OK, "Credencial aceptada")]
    [InlineData(HttpStatusCode.Unauthorized, "HTTP 401")]
    [InlineData(HttpStatusCode.Forbidden, "HTTP 403")]
    public async Task CompruebaSinEscriturasNiExponerCuerpo(HttpStatusCode status, string esperado)
    {
        using var cliente = new HttpClient(new Handler(status));
        var resultado = await GitHubMaintenanceCredentialStore.ComprobarAsync(cliente, "secreto-prueba");
        Assert.Contains(esperado, resultado);
        Assert.DoesNotContain("secreto-prueba", resultado);
    }
    private sealed class Handler(HttpStatusCode status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://api.github.com/user", request.RequestUri!.AbsoluteUri);
            Assert.Equal("secreto-prueba", request.Headers.Authorization!.Parameter);
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent("secreto-prueba") });
        }
    }
}
