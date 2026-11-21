using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public sealed class JiraIssueCommentsEditDeleteTests
    {
        private const string Site = "https://empresa.atlassian.net";
        private const string Email = "alguien@empresa.com";
        private const string Token = "token-muy-privado";

        [Fact]
        public void ParseoRecuperaIdDeComentarioYCuenta()
        {
            var r = JiraIssueComments.Parsear("""{"comments":[{"id":"12345","author":{"displayName":"Ana","accountId":"abc:1"},"body":"Hola"}]}""");
            var c = Assert.Single(r.Comentarios);
            Assert.Equal("12345", c.Id);
            Assert.Equal("abc:1", c.AutorId);
            Assert.True(JiraIssueComments.EsComentarioPropio(c, "abc:1"));
            Assert.False(JiraIssueComments.EsComentarioPropio(c, "abc:2"));
            Assert.False(JiraIssueComments.EsComentarioPropio(c, ""));
        }

        [Theory]
        [InlineData("../2")]
        [InlineData("abc")]
        [InlineData("12?other=1")]
        [InlineData("")]
        public void RechazaIdDeComentarioInseguro(string id) =>
            Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearUrlComentario(Site, "AO-1", id));

        [Fact]
        public void UrlDeComentarioNoIncluyeCredenciales()
            => Assert.Equal(Site + "/rest/api/3/issue/AO-1/comment/123",
                JiraIssueComments.CrearUrlComentario(Site, "AO-1", "123").AbsoluteUri);

        [Fact]
        public async Task ConsultaIdentidadPorMyself()
        {
            using var http = new HttpClient(new Fake(req =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Equal("/rest/api/3/myself", req.RequestUri!.AbsolutePath);
                Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"accountId":"abc:1"}""") };
            }));
            Assert.Equal("abc:1", await JiraIssueComments.ConsultarMiCuentaAsync(http, Site, Email, Token));
        }

        [Fact]
        public async Task EditarSoloComentarioPropioYEnviaAdfMediantePut()
        {
            var peticiones = 0;
            using var http = new HttpClient(new Fake(req =>
            {
                peticiones++;
                Assert.Equal("/rest/api/3/issue/AO-1/comment/42", req.RequestUri!.AbsolutePath);
                if (peticiones == 1)
                {
                    Assert.Equal(HttpMethod.Get, req.Method);
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"author":{"accountId":"abc:1"}}""") };
                }
                Assert.Equal(HttpMethod.Put, req.Method);
                using var doc = JsonDocument.Parse(req.Content!.ReadAsStringAsync().GetAwaiter().GetResult());
                Assert.Equal("Nuevo contenido", doc.RootElement.GetProperty("body").GetProperty("content")[0].GetProperty("content")[0].GetProperty("text").GetString());
                return new HttpResponseMessage(HttpStatusCode.OK);
            }));
            await JiraIssueComments.EditarAsync(http, Site, "AO-1", "42", Email, Token, "abc:1", "Nuevo contenido");
            Assert.Equal(2, peticiones);
        }

        [Fact]
        public async Task EliminarSoloComentarioPropioYEnviaDelete()
        {
            var peticiones = 0;
            using var http = new HttpClient(new Fake(req =>
            {
                peticiones++;
                if (peticiones == 1)
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"author":{"accountId":"abc:1"}}""") };
                Assert.Equal(HttpMethod.Delete, req.Method);
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }));
            await JiraIssueComments.EliminarAsync(http, Site, "AO-1", "42", Email, Token, "abc:1");
            Assert.Equal(2, peticiones);
        }

        [Fact]
        public async Task NoPermiteModificarComentarioAjenoNiHacePut()
        {
            var peticiones = 0;
            using var http = new HttpClient(new Fake(_ =>
            {
                peticiones++;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"author":{"accountId":"otra-cuenta"}}""") };
            }));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => JiraIssueComments.EditarAsync(
                http, Site, "AO-1", "42", Email, Token, "abc:1", "No permitido"));
            Assert.Equal(1, peticiones);
        }

        [Fact]
        public async Task NoPermiteEliminarComentarioAjenoNiHaceDelete()
        {
            var peticiones = 0;
            using var http = new HttpClient(new Fake(_ =>
            {
                peticiones++;
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"author":{"accountId":"otra-cuenta"}}""") };
            }));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => JiraIssueComments.EliminarAsync(
                http, Site, "AO-1", "42", Email, Token, "abc:1"));
            Assert.Equal(1, peticiones);
        }

        [Fact]
        public async Task ErrorNoMuestraToken()
        {
            using var http = new HttpClient(new Fake(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var error = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueComments.EliminarAsync(
                http, Site, "AO-1", "42", Email, Token, "abc:1"));
            Assert.Contains("403", error.Message);
            Assert.DoesNotContain(Token, error.Message);
        }

        [Fact]
        public async Task RechazaCambiosSinCredencialesAntesDeEnviar()
        {
            using var http = new HttpClient(new Fake(_ => throw new Exception("Nunca debe llegar a la red")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueComments.EditarAsync(
                http, Site, "AO-1", "42", Email, "", "abc:1", "Contenido"));
        }

        private sealed class Fake : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> handler;
            public Fake(Func<HttpRequestMessage, HttpResponseMessage> handler) => this.handler = handler;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(handler(request));
        }
    }
}
