using System.Net;
using System.Net.Http;
using System.Text;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class BitbucketApiTests
{
    private static readonly BitbucketCredentialStore.Datos Cloud = new(true, "", "a@b.com", "token-prueba");
    private static readonly BitbucketCredentialStore.Datos Server = new(false, "https://git.example.com/bitbucket", "", "token-prueba");
    private sealed class Handler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(responder(request, cancellationToken));
    }
    private static HttpResponseMessage Respuesta(HttpStatusCode estado, string texto) => new(estado)
    { Content = new StringContent(texto, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task CloudUsaCuentaYBasic()
    {
        using var http = new HttpClient(new Handler((req, _) =>
        {
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Equal("https://api.bitbucket.org/2.0/user", req.RequestUri!.AbsoluteUri);
            Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
            Assert.Equal("a@b.com:token-prueba", Encoding.UTF8.GetString(Convert.FromBase64String(req.Headers.Authorization.Parameter!)));
            return Respuesta(HttpStatusCode.OK, "{\"uuid\":\"abc\"}");
        }));
        Assert.True((await BitbucketApi.ComprobarAsync(http, Cloud, default)).Correcto);
    }
    [Fact]
    public async Task ServerConservaContextoYUsaBearer()
    {
        using var http = new HttpClient(new Handler((req, _) =>
        {
            Assert.Equal("https://git.example.com/bitbucket/rest/api/1.0/projects?limit=1", req.RequestUri!.AbsoluteUri);
            Assert.Equal("Bearer", req.Headers.Authorization!.Scheme);
            Assert.Equal("token-prueba", req.Headers.Authorization.Parameter);
            return Respuesta(HttpStatusCode.OK, "{\"values\":[]}");
        }));
        var resultado = await BitbucketApi.ComprobarAsync(http, Server, default);
        Assert.True(resultado.Correcto);
        Assert.Contains("anónimo", resultado.Mensaje);
    }
    [Theory]
    [InlineData(401)] [InlineData(403)] [InlineData(404)] [InlineData(429)] [InlineData(302)] [InlineData(500)]
    public async Task ErrorHttpNoExponeCredenciales(int estado)
    {
        using var http = new HttpClient(new Handler((_, _) => Respuesta((HttpStatusCode)estado, "token-prueba")));
        var resultado = await BitbucketApi.ComprobarAsync(http, Cloud, default);
        Assert.False(resultado.Correcto);
        Assert.DoesNotContain("token-prueba", resultado.Mensaje);
    }
    [Theory]
    [InlineData("<html>login</html>")] [InlineData("{}")]
    public async Task RechazaRespuestaNoValida(string cuerpo)
    {
        using var http = new HttpClient(new Handler((_, _) => Respuesta(HttpStatusCode.OK, cuerpo)));
        Assert.False((await BitbucketApi.ComprobarAsync(http, Cloud, default)).Correcto);
    }
    [Fact]
    public async Task RespetaCancelacion()
    {
        using var cts = new CancellationTokenSource();
        using var http = new HttpClient(new Handler((_, ct) => { cts.Cancel(); ct.ThrowIfCancellationRequested(); return Respuesta(HttpStatusCode.OK, "{}"); }));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => BitbucketApi.ComprobarAsync(http, Cloud, cts.Token));
    }
}
