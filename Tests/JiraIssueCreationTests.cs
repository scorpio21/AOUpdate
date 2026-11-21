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
    public class JiraIssueCreationTests
    {
        [Fact]
        public void EndpointsJiraV3()
        {
            Assert.EndsWith("/rest/api/3/issue", JiraIssueCreation.UrlCrear("https://empresa.atlassian.net").AbsoluteUri);
            Assert.Contains("/createmeta/AO/issuetypes", JiraIssueCreation.UrlTipos("https://empresa.atlassian.net", "ao").AbsoluteUri);
        }

        [Theory]
        [InlineData("")]
        [InlineData("AO OR TRUE")]
        [InlineData("AO/../PROY")]
        public void ProyectoInvalido(string proyecto) => Assert.Throws<ArgumentException>(() => JiraIssueCreation.ValidarProyecto(proyecto));

        [Fact]
        public void ExcluyeSubtareas()
        {
            var lista = JiraIssueCreation.ParsearTipos("""{"issueTypes":[{"id":"10001","name":"Tarea","subtask":false},{"id":"10002","name":"Subtarea","subtask":true}]}""");
            Assert.Equal("10001", Assert.Single(lista).Id);
        }

        [Fact]
        public void JsonAdfConDosParrafos()
        {
            using var doc = JsonDocument.Parse(JiraIssueCreation.CuerpoCrear("ao", "10001", "Arreglar \"bug\"", "Primera\nSegunda"));
            var fields = doc.RootElement.GetProperty("fields");
            Assert.Equal("AO", fields.GetProperty("project").GetProperty("key").GetString());
            Assert.Equal("Arreglar \"bug\"", fields.GetProperty("summary").GetString());
            var adf = fields.GetProperty("description");
            Assert.Equal("doc", adf.GetProperty("type").GetString());
            Assert.Equal("Segunda", adf.GetProperty("content")[1].GetProperty("content")[0].GetProperty("text").GetString());
        }

        [Fact]
        public void SinDescripcionOmiteCampo()
        {
            using var doc = JsonDocument.Parse(JiraIssueCreation.CuerpoCrear("AO", "10001", "Prueba", ""));
            Assert.False(doc.RootElement.GetProperty("fields").TryGetProperty("description", out _));
        }

        [Fact]
        public void RechazaTituloVacioYTipoPeligroso()
        {
            Assert.Throws<ArgumentException>(() => JiraIssueCreation.CuerpoCrear("AO", "10001", "  ", ""));
            Assert.Throws<ArgumentException>(() => JiraIssueCreation.CuerpoCrear("AO", "1\n2", "Prueba", ""));
        }

        [Fact]
        public void ClaveCreada()
        {
            Assert.Equal("AO-24", JiraIssueCreation.ParsearClave("""{"id":"123","key":"AO-24"}"""));
            Assert.Throws<FormatException>(() => JiraIssueCreation.ParsearClave("{}"));
        }

        [Fact]
        public async Task LeeTiposAutenticado()
        {
            using var client = new HttpClient(new Handler(req =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"issueTypes":[{"id":"10001","name":"Tarea"}]}""") };
            }));
            Assert.Single(await JiraIssueCreation.TiposAsync(client, "https://empresa.atlassian.net", "u@empresa.com", "secreto", "AO"));
        }

        [Fact]
        public async Task PostCreaIncidencia()
        {
            using var client = new HttpClient(new Handler(req =>
            {
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.EndsWith("/rest/api/3/issue", req.RequestUri!.AbsolutePath);
                using var doc = JsonDocument.Parse(req.Content!.ReadAsStringAsync().GetAwaiter().GetResult());
                Assert.Equal("Nueva tarea", doc.RootElement.GetProperty("fields").GetProperty("summary").GetString());
                return new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("""{"id":"123","key":"AO-3"}""") };
            }));
            Assert.Equal("AO-3", await JiraIssueCreation.CrearAsync(client, "https://empresa.atlassian.net", "u@empresa.com", "secreto", "AO", "10001", "Nueva tarea", "Texto"));
        }

        [Fact]
        public async Task ErrorDePermisosSinExponerToken()
        {
            using var client = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueCreation.CrearAsync(client,
                "https://empresa.atlassian.net", "u@empresa.com", "muy-secreto", "AO", "10001", "Nueva", ""));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain("muy-secreto", ex.Message);
        }

        private sealed class Handler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> responder;
            public Handler(Func<HttpRequestMessage, HttpResponseMessage> responder) => this.responder = responder;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(responder(request));
        }
    }
}
