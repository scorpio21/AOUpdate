using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    // Actualizador: una credencial habitual caducada (HTTP 401) no debe impedir
    // consultar ni descargar la Release pública; nunca se recurre a otra credencial.
    public class GitHubCredencialCaducadaTests
    {
        private const string Release =
            "{\"tag_name\":\"v1.0.18\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/releases/tag/v1.0.18\",\"body\":\"Notas\",\"assets\":[]}";

        private sealed class Manejador : HttpMessageHandler
        {
            private readonly Func<string?, HttpStatusCode> decidir;
            public List<string?> Credenciales { get; } = new();

            public Manejador(Func<string?, HttpStatusCode> decidir) => this.decidir = decidir;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                // Se copia el valor: HttpRetryClient dispone la solicitud tras el envío.
                string? credencial = request.Headers.Authorization?.Parameter;
                Credenciales.Add(credencial);
                var codigo = decidir(credencial);
                return Task.FromResult(new HttpResponseMessage(codigo)
                {
                    Content = new StringContent(codigo == HttpStatusCode.OK ? Release : "{}", Encoding.UTF8, "application/json")
                });
            }
        }

        private static GitHubReleaseAsset Asset() => new GitHubReleaseAsset
        { Id = 42, Nombre = "AOUpdate_Setup.exe", Sha256 = "sha256:" + new string('a', 64) };

        [Fact]
        public async Task Consulta_401ConToken_RepiteUnaVezSinCredencial()
        {
            var manejador = new Manejador(c => c == null ? HttpStatusCode.OK : HttpStatusCode.Unauthorized);
            using var http = new HttpClient(manejador);
            var consulta = await GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(http, "token-caducado", CancellationToken.None);
            Assert.True(consulta.CredencialRechazada);
            Assert.Equal("1.0.18", consulta.Release.Version);
            Assert.Equal(new string?[] { "token-caducado", null }, manejador.Credenciales);
        }

        [Fact]
        public async Task Consulta_TokenValido_NoRepiteNiAvisa()
        {
            var manejador = new Manejador(_ => HttpStatusCode.OK);
            using var http = new HttpClient(manejador);
            var consulta = await GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(http, "token-valido", CancellationToken.None);
            Assert.False(consulta.CredencialRechazada);
            Assert.Equal("token-valido", Assert.Single(manejador.Credenciales));
        }

        [Fact]
        public async Task Consulta_SinToken_No401NoRepite()
        {
            var manejador = new Manejador(_ => HttpStatusCode.Unauthorized);
            using var http = new HttpClient(manejador);
            await Assert.ThrowsAsync<HttpRequestException>(() =>
                GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(http, "", CancellationToken.None));
            Assert.Null(Assert.Single(manejador.Credenciales));
        }

        [Fact]
        public async Task Consulta_401YRepositorioNoAccesible_InformaDeLaCredencial()
        {
            var manejador = new Manejador(c => c == null ? HttpStatusCode.NotFound : HttpStatusCode.Unauthorized);
            using var http = new HttpClient(manejador);
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(http, "token-caducado", CancellationToken.None));
            Assert.Contains("HTTP 401", error.Message);
            Assert.Equal(2, manejador.Credenciales.Count);
        }

        [Fact]
        public async Task Respaldo_403NoSeRepiteSinCredencial()
        {
            var manejador = new Manejador(_ => HttpStatusCode.Forbidden);
            using var http = new HttpClient(manejador);
            var envio = await GitHubReleaseClient.EnviarConRespaldoAnonimoAsync(http,
                GitHubReleaseClient.CrearSolicitudUltima, "token-sin-permiso", CancellationToken.None);
            using var respuesta = envio.Respuesta;
            Assert.False(envio.CredencialRechazada);
            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
            Assert.Equal("token-sin-permiso", Assert.Single(manejador.Credenciales));
        }

        [Fact]
        public async Task Descarga_401ConToken_RepiteSinCredencialYConservaBinario()
        {
            var manejador = new Manejador(c => c == null ? HttpStatusCode.OK : HttpStatusCode.Unauthorized);
            using var http = new HttpClient(manejador);
            var asset = Asset();
            var envio = await GitHubReleaseClient.EnviarConRespaldoAnonimoAsync(http,
                credencial => GitHubReleaseClient.CrearSolicitudInstalador(asset, credencial), "token-caducado", CancellationToken.None);
            using var respuesta = envio.Respuesta;
            Assert.True(envio.CredencialRechazada);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal(new string?[] { "token-caducado", null }, manejador.Credenciales);
        }

        [Fact]
        public void SolicitudUltima_SinTokenNoAgregaAutorizacion()
        {
            using var conToken = GitHubReleaseClient.CrearSolicitudUltima("token");
            using var sinToken = GitHubReleaseClient.CrearSolicitudUltima("");
            Assert.Equal(GitHubReleaseUpdate.ApiLatest, conToken.RequestUri!.AbsoluteUri);
            Assert.Equal("token", conToken.Headers.Authorization!.Parameter);
            Assert.Null(sinToken.Headers.Authorization);
        }
    }
}
