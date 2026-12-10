using System;
using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitHubReleaseDownloadTests
    {
        private static GitHubReleaseAsset Asset(long id = 42) => new GitHubReleaseAsset
        { Id = id, Nombre = "AOUpdate_Setup.exe", Sha256 = "sha256:" + new string('a', 64) };

        [Fact]
        public void Solicitud_UsaApiYToken()
        {
            using var req = GitHubReleaseClient.CrearSolicitudInstalador(Asset(), "token-prueba");
            Assert.Equal("https://api.github.com/repos/scorpio21/AOUpdate/releases/assets/42", req.RequestUri!.AbsoluteUri);
            Assert.Equal("Bearer", req.Headers.Authorization!.Scheme);
            Assert.Equal("token-prueba", req.Headers.Authorization.Parameter);
            Assert.Equal("application/octet-stream", Assert.Single(req.Headers.Accept).MediaType);
        }
        [Fact]
        public void Solicitud_SinTokenNoAgregaAutorizacion()
        {
            using var req = GitHubReleaseClient.CrearSolicitudInstalador(Asset(), "");
            Assert.Null(req.Headers.Authorization);
        }
        [Fact]
        public void Solicitud_RechazaIdInvalido() => Assert.Throws<InvalidOperationException>(() => GitHubReleaseClient.CrearSolicitudInstalador(Asset(0), "token"));
        [Fact]
        public void Solicitud_RechazaDigestInvalido() => Assert.Throws<InvalidOperationException>(() => GitHubReleaseClient.CrearSolicitudInstalador(new GitHubReleaseAsset { Id = 42 }, "token"));
        [Theory]
        [InlineData(401)]
        [InlineData(403)]
        [InlineData(404)]
        public void Respuesta_DiagnosticaError(int status)
        {
            using var r = new HttpResponseMessage((HttpStatusCode)status);
            Assert.Contains($"HTTP {status}", Assert.Throws<InvalidOperationException>(() => GitHubReleaseClient.ValidarRespuestaInstalador(r)).Message);
        }
        [Fact]
        public void Respuesta_RechazaJson()
        {
            using var r = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json") };
            Assert.Throws<InvalidOperationException>(() => GitHubReleaseClient.ValidarRespuestaInstalador(r));
        }
        [Fact]
        public void Parsear_ConservaIdDelAsset()
        {
            var json = "{\"tag_name\":\"v1.0.10\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/releases/tag/v1.0.10\",\"assets\":[{\"id\":42,\"name\":\"AOUpdate_Setup.exe\",\"browser_download_url\":\"https://github.com/scorpio21/AOUpdate/releases/download/v1.0.10/AOUpdate_Setup.exe\"}]}";
            Assert.Equal(42L, Assert.Single(GitHubReleaseUpdate.Parsear(json).Archivos).Id);
        }
    }
}
