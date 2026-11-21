using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public sealed class JiraIssueCommentsPublishTests
    {
        private const string Sitio = "https://empresa.atlassian.net";

        [Fact]
        public void AdfContieneTextoYSaltosDeLinea()
        {
            using var doc = JsonDocument.Parse(JiraIssueComments.CrearCuerpoPublicacion(" Primera línea\r\nSegunda línea "));
            var body = doc.RootElement.GetProperty("body");
            Assert.Equal("doc", body.GetProperty("type").GetString());
            Assert.Equal(1, body.GetProperty("version").GetInt32());
            var content = body.GetProperty("content");
            Assert.Equal(2, content.GetArrayLength());
            Assert.Equal("Primera línea", content[0].GetProperty("content")[0].GetProperty("text").GetString());
            Assert.Equal("Segunda línea", content[1].GetProperty("content")[0].GetProperty("text").GetString());
        }

        [Fact]
        public void RechazaTextoVacio() => Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearCuerpoPublicacion(" \n "));

        [Fact]
        public void RechazaTextoDemasiadoLargo() => Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearCuerpoPublicacion(new string('x', 10001)));

        [Fact]
        public void RechazaCaracteresDeControl() => Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearCuerpoPublicacion("Hola\u0000mundo"));

        [Fact]
        public async Task PublicacionUsaPostYAdfSinExponerCredenciales()
        {
            bool enviada = false;
            using var http = new HttpClient(new Simulador(req =>
            {
                enviada = true;
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.Equal("/rest/api/3/issue/AO-1/comment", req.RequestUri!.AbsolutePath);
                Assert.DoesNotContain("secreto", req.RequestUri.AbsoluteUri);
                Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
                Assert.Equal("usuario@empresa.com:secreto", Encoding.UTF8.GetString(Convert.FromBase64String(req.Headers.Authorization.Parameter!)));
                Assert.Equal("application/json", req.Content!.Headers.ContentType!.MediaType);
                using var doc = JsonDocument.Parse(req.Content.ReadAsStringAsync().GetAwaiter().GetResult());
                Assert.Equal("Hola Jira", doc.RootElement.GetProperty("body").GetProperty("content")[0].GetProperty("content")[0].GetProperty("text").GetString());
                return new HttpResponseMessage(HttpStatusCode.Created);
            }));
            await JiraIssueComments.PublicarAsync(http, Sitio, "ao-1", "usuario@empresa.com", "secreto", "Hola Jira");
            Assert.True(enviada);
        }

        [Fact]
        public async Task NoEnviaPeticionSiNoHayToken()
        {
            using var http = new HttpClient(new Simulador(_ => throw new Exception("No debería enviarse")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueComments.PublicarAsync(http, Sitio, "AO-1", "usuario@empresa.com", "", "Texto"));
        }

        [Fact]
        public async Task NoEnviaPeticionSiNoHayComentario()
        {
            using var http = new HttpClient(new Simulador(_ => throw new Exception("No debería enviarse")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueComments.PublicarAsync(http, Sitio, "AO-1", "usuario@empresa.com", "secreto", ""));
        }

        [Fact]
        public async Task ErrorDePermisosNoMuestraToken()
        {
            using var http = new HttpClient(new Simulador(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueComments.PublicarAsync(http, Sitio, "AO-1", "usuario@empresa.com", "secreto", "Hola"));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain("secreto", ex.Message);
        }

        private sealed class Simulador : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> enviar;
            public Simulador(Func<HttpRequestMessage, HttpResponseMessage> enviar) => this.enviar = enviar;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(enviar(request));
        }
    }
}
