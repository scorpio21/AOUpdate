using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public sealed class HttpRetryClientTests
    {
        private sealed class Handler : HttpMessageHandler
        {
            private readonly Func<int, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> accion;
            public int Llamadas { get; private set; }
            public Handler(Func<int, HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> accion) => this.accion = accion;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
                accion(++Llamadas, request, ct);
        }

        private static HttpRequestMessage Get() => new(HttpMethod.Get, "https://example.org/api");

        [Theory]
        [InlineData(408)] [InlineData(429)] [InlineData(500)]
        [InlineData(502)] [InlineData(503)] [InlineData(504)]
        public void SoloEstadosTemporales(int codigo) => Assert.True(HttpRetryClient.EsEstadoTemporal((HttpStatusCode)codigo));

        [Theory]
        [InlineData(400)] [InlineData(401)] [InlineData(403)]
        [InlineData(404)] [InlineData(409)] [InlineData(422)]
        public void EstadosPermanentesNoSeReintentan(int codigo) => Assert.False(HttpRetryClient.EsEstadoTemporal((HttpStatusCode)codigo));

        [Fact] public void EsperasExponenciales() {
            Assert.Equal(250, HttpRetryClient.Espera(1).TotalMilliseconds);
            Assert.Equal(500, HttpRetryClient.Espera(2).TotalMilliseconds);
        }
        [Fact] public void RetryAfterAcotado() => Assert.Equal(10, HttpRetryClient.Espera(1, TimeSpan.FromMinutes(10)).TotalSeconds);
        [Fact] public void RetryAfterNegativo() => Assert.Equal(TimeSpan.Zero, HttpRetryClient.Espera(1, TimeSpan.FromSeconds(-1)));
        [Fact] public void IntentoInvalido() => Assert.Throws<ArgumentOutOfRangeException>(() => HttpRetryClient.Espera(0));

        [Fact] public async Task RecuperaErrorTemporal()
        {
            var handler = new Handler((n, _, _) => Task.FromResult(new HttpResponseMessage(n == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK)));
            using var client = new HttpClient(handler);
            using var resp = await HttpRetryClient.EnviarGetAsync(client, Get, CancellationToken.None);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            Assert.Equal(2, handler.Llamadas);
        }
        [Fact] public async Task MaximoTresIntentos()
        {
            var handler = new Handler((_, _, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)));
            using var client = new HttpClient(handler);
            using var resp = await HttpRetryClient.EnviarGetAsync(client, Get, CancellationToken.None);
            Assert.Equal(HttpStatusCode.BadGateway, resp.StatusCode);
            Assert.Equal(3, handler.Llamadas);
        }
        [Fact] public async Task NoReintenta401()
        {
            var handler = new Handler((_, _, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)));
            using var client = new HttpClient(handler);
            using var resp = await HttpRetryClient.EnviarGetAsync(client, Get, CancellationToken.None);
            Assert.Equal(1, handler.Llamadas);
        }
        [Fact] public async Task NoReintentaPost()
        {
            var handler = new Handler((_, _, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
            using var client = new HttpClient(handler);
            await Assert.ThrowsAsync<InvalidOperationException>(() => HttpRetryClient.EnviarGetAsync(client,
                () => new HttpRequestMessage(HttpMethod.Post, "https://example.org/api"), CancellationToken.None));
            Assert.Equal(0, handler.Llamadas);
        }
        [Fact] public async Task CancelacionEvitaSolicitudes()
        {
            var handler = new Handler((_, _, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
            using var client = new HttpClient(handler);
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => HttpRetryClient.EnviarGetAsync(client, Get, cts.Token));
            Assert.Equal(0, handler.Llamadas);
        }
        [Fact] public async Task CancelacionDuranteEspera()
        {
            using var cts = new CancellationTokenSource();
            var handler = new Handler((_, _, _) => { cts.Cancel(); return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)); });
            using var client = new HttpClient(handler);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => HttpRetryClient.EnviarGetAsync(client, Get, cts.Token));
            Assert.Equal(1, handler.Llamadas);
        }
        [Fact] public async Task ReintentaErrorDeConexion()
        {
            var handler = new Handler((n, _, _) => n == 1 ?
                Task.FromException<HttpResponseMessage>(new HttpRequestException("red")) :
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
            using var client = new HttpClient(handler);
            using var resp = await HttpRetryClient.EnviarGetAsync(client, Get, CancellationToken.None);
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            Assert.Equal(2, handler.Llamadas);
        }
        [Fact] public async Task NoReintentaExcepcionNoTransitoria()
        {
            var handler = new Handler((_, _, _) => Task.FromException<HttpResponseMessage>(new InvalidOperationException("config")));
            using var client = new HttpClient(handler);
            await Assert.ThrowsAsync<InvalidOperationException>(() => HttpRetryClient.EnviarGetAsync(client, Get, CancellationToken.None));
            Assert.Equal(1, handler.Llamadas);
        }
    }
}
