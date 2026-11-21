using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public class JiraIssueManagementTests
    {
        private const string Sitio = "https://empresa.atlassian.net";
        private const string Correo = "usuario@empresa.com";
        private const string Token = "prueba-secreta";

        [Fact]
        public void ConstruyeUrlsValidas()
        {
            Assert.Equal(Sitio + "/rest/api/3/issue/AO-1/transitions", JiraIssueManagement.UrlTransiciones(Sitio, "ao-1").AbsoluteUri);
            Assert.Equal(Sitio + "/rest/api/3/issue/AO-1/assignee", JiraIssueManagement.UrlAsignado(Sitio, "AO-1").AbsoluteUri);
            var url = JiraIssueManagement.UrlBuscarUsuarios(Sitio, "AO-1", "Ana García");
            Assert.Contains("issueKey=AO-1", url.Query);
            Assert.Contains("Ana", Uri.UnescapeDataString(url.Query));
        }

        [Theory]
        [InlineData("1;DELETE")]
        [InlineData("../1")]
        [InlineData("")]
        public void RechazaIdentificadorDeTransicionPeligroso(string id) =>
            Assert.Throws<ArgumentException>(() => JiraIssueManagement.CuerpoTransicion(id));

        [Fact]
        public void TransicionUsaIdYNoEstadoArbitrario()
        {
            using var doc = JsonDocument.Parse(JiraIssueManagement.CuerpoTransicion("31"));
            Assert.Equal("31", doc.RootElement.GetProperty("transition").GetProperty("id").GetString());
        }

        [Fact]
        public void AsignacionUsaAccountIdYAdmiteQuitar()
        {
            using var d = JsonDocument.Parse(JiraIssueManagement.CuerpoAsignado("cuenta-abc"));
            Assert.Equal("cuenta-abc", d.RootElement.GetProperty("accountId").GetString());
            using var n = JsonDocument.Parse(JiraIssueManagement.CuerpoAsignado(null));
            Assert.Equal(JsonValueKind.Null, n.RootElement.GetProperty("accountId").ValueKind);
        }

        [Fact]
        public void ParsearTransiciones()
        {
            var lista = JiraIssueManagement.ParsearTransiciones("""{"transitions":[{"id":"11","name":"Iniciar trabajo","to":{"name":"En curso"}}]}""");
            var t = Assert.Single(lista);
            Assert.Equal("En curso", t.EstadoDestino);
        }

        [Fact]
        public void ParsearUsuarios()
        {
            var lista = JiraIssueManagement.ParsearUsuarios("""[{"accountId":"abc-12","displayName":"Ana"}]""");
            Assert.Equal("abc-12", Assert.Single(lista).CuentaId);
        }

        [Fact]
        public void ParsearIncidenciaSinAsignar()
        {
            var datos = JiraIssueManagement.ParsearDatosIssue("""{"fields":{"status":{"name":"Por hacer"},"assignee":null}}""");
            Assert.Equal("Por hacer", datos.Estado);
            Assert.Equal("", datos.CuentaId);
        }

        [Fact]
        public async Task TransicionUsaPostYAutenticacion()
        {
            using var http = new HttpClient(new Handler(async r =>
            {
                Assert.Equal(HttpMethod.Post, r.Method);
                Assert.Equal("Basic", r.Headers.Authorization?.Scheme);
                Assert.Contains("/transitions", r.RequestUri!.AbsolutePath);
                using var d = JsonDocument.Parse(await r.Content!.ReadAsStringAsync());
                Assert.Equal("31", d.RootElement.GetProperty("transition").GetProperty("id").GetString());
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }));
            await JiraIssueManagement.CambiarEstadoAsync(http, Sitio, "AO-1", Correo, Token, "31");
        }

        [Fact]
        public async Task AsignacionUsaPutYAccountId()
        {
            using var http = new HttpClient(new Handler(async r =>
            {
                Assert.Equal(HttpMethod.Put, r.Method);
                Assert.Contains("/assignee", r.RequestUri!.AbsolutePath);
                using var d = JsonDocument.Parse(await r.Content!.ReadAsStringAsync());
                Assert.Equal("abc", d.RootElement.GetProperty("accountId").GetString());
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }));
            await JiraIssueManagement.AsignarAsync(http, Sitio, "AO-1", Correo, Token, "abc");
        }

        [Fact]
        public async Task ErrorNoFiltraToken()
        {
            using var http = new HttpClient(new Handler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden))));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueManagement.CambiarEstadoAsync(http, Sitio, "AO-1", Correo, Token, "31"));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain(Token, ex.Message);
        }

        [Fact]
        public async Task NoEnviaPeticionSiBusquedaInvalida()
        {
            using var http = new HttpClient(new Handler(_ => throw new Exception("No debe contactar la API")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueManagement.BuscarAsignablesAsync(http, Sitio, "AO-1", Correo, Token, "x"));
        }

        private sealed class Handler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> responder;
            public Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder) => this.responder = responder;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => responder(request);
        }
    }
}
