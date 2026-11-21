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
    public class JiraIssueSearchTests
    {
        private static JiraIssueSearch.Filtros F(string proyecto = "AO", string estado = "", string asignado = "Todos",
            string etiqueta = "", string texto = "") => new(proyecto, estado, asignado, etiqueta, texto);

        [Fact]
        public void JqlFiltraProyectoYOrdena()
        {
            Assert.Equal("project = \"AO\" ORDER BY updated DESC", JiraIssueSearch.ConstruirJql(F()));
        }

        [Fact]
        public void JqlConstruyeTodosLosFiltros()
        {
            var jql = JiraIssueSearch.ConstruirJql(F("AO", "En curso", "Yo", "mejora", "corregir"));
            Assert.Contains("status = \"En curso\"", jql);
            Assert.Contains("assignee = currentUser()", jql);
            Assert.Contains("labels = \"mejora\"", jql);
            Assert.Contains("text ~ \"corregir\"", jql);
        }

        [Fact]
        public void JqlFiltraSinAsignar()
            => Assert.Contains("assignee IS EMPTY", JiraIssueSearch.ConstruirJql(F(asignado: "Sin asignar")));

        [Fact]
        public void JqlSinFiltrosPermiteListado()
            => Assert.Equal("ORDER BY updated DESC", JiraIssueSearch.ConstruirJql(F(proyecto: "")));

        [Theory]
        [InlineData("AO OR 1=1")]
        [InlineData("AO\nadmin")]
        [InlineData("PROY;DROP")]
        public void RechazaProyectoInseguro(string valor)
            => Assert.Throws<ArgumentException>(() => JiraIssueSearch.ConstruirJql(F(proyecto: valor)));

        [Theory]
        [InlineData("a b")]
        [InlineData("a\" OR labels IS NOT EMPTY")]
        public void RechazaEtiquetaInsegura(string etiqueta)
            => Assert.Throws<ArgumentException>(() => JiraIssueSearch.ConstruirJql(F(etiqueta: etiqueta)));

        [Fact]
        public void EscapaComillasEnTexto()
        {
            var jql = JiraIssueSearch.ConstruirJql(F(texto: "tarea \"urgente\""));
            Assert.Contains("text ~ \"tarea \\\"urgente\\\"\"", jql);
        }

        [Fact]
        public void RechazaAsignacionNoAdmitida()
            => Assert.Throws<ArgumentException>(() => JiraIssueSearch.ConstruirJql(F(asignado: "admin")));

        [Fact]
        public void UsaApiActualYLimite50()
        {
            Assert.EndsWith("/rest/api/3/search/jql", JiraIssueSearch.UrlBusqueda("https://empresa.atlassian.net").AbsoluteUri);
            using var d = JsonDocument.Parse(JiraIssueSearch.CuerpoBusqueda(F()));
            Assert.Equal(50, d.RootElement.GetProperty("maxResults").GetInt32());
            Assert.Contains("labels", d.RootElement.GetProperty("fields").ToString());
            Assert.False(d.RootElement.TryGetProperty("startAt", out _));
        }

        [Fact]
        public void PaginacionUsaNextPageToken()
        {
            using var d = JsonDocument.Parse(JiraIssueSearch.CuerpoBusqueda(F(), "pagina_ABC-1"));
            Assert.Equal("pagina_ABC-1", d.RootElement.GetProperty("nextPageToken").GetString());
        }

        [Fact]
        public void RechazaTokenPeligroso()
            => Assert.Throws<ArgumentException>(() => JiraIssueSearch.CuerpoBusqueda(F(), "abc\nPOST"));

        [Fact]
        public void ParseaFilaYTokenDePaginacion()
        {
            const string json = """{"issues":[{"key":"AO-1","fields":{"summary":"Tarea","status":{"name":"En curso"},"assignee":{"displayName":"Carmelo"},"priority":{"name":"Alta"},"labels":["mejora","bug"],"updated":"2026-11-21T09:00:00.000+0100"}}],"isLast":false,"nextPageToken":"abc"}""";
            var pagina = JiraIssueSearch.Parsear(json);
            var fila = Assert.Single(pagina.Incidencias);
            Assert.Equal("AO-1", fila.Clave);
            Assert.Equal("Carmelo", fila.Asignado);
            Assert.Equal("En curso", fila.Estado);
            Assert.Equal("Alta", fila.Prioridad);
            Assert.Equal("mejora, bug", fila.Etiquetas);
            Assert.Equal("abc", pagina.SiguienteToken);
            Assert.False(pagina.EsUltima);
        }

        [Fact]
        public void ParseaSinAsignadoNiPrioridad()
        {
            var pagina = JiraIssueSearch.Parsear("""{"issues":[{"key":"AO-2","fields":{"summary":"Otra","assignee":null}}],"isLast":true}""");
            Assert.Equal("", Assert.Single(pagina.Incidencias).Asignado);
            Assert.True(pagina.EsUltima);
        }

        [Fact]
        public void RechazaJsonSinLista()
            => Assert.Throws<FormatException>(() => JiraIssueSearch.Parsear("{}"));

        [Fact]
        public async Task UsaPostConAutenticacionYRecogeRespuesta()
        {
            using var http = new HttpClient(new Handler(async req =>
            {
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.Equal("Basic", req.Headers.Authorization?.Scheme);
                Assert.EndsWith("/search/jql", req.RequestUri!.AbsolutePath);
                using var body = JsonDocument.Parse(await req.Content!.ReadAsStringAsync());
                Assert.Equal("AO", body.RootElement.GetProperty("jql").GetString()!.Split('"')[1]);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"issues":[],"isLast":true}""") };
            }));
            Assert.True((await JiraIssueSearch.BuscarAsync(http, "https://empresa.atlassian.net", "usuario@empresa.com", "secret", F())).EsUltima);
        }

        [Fact]
        public async Task RechazaErroresSinMostrarToken()
        {
            using var http = new HttpClient(new Handler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden))));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueSearch.BuscarAsync(http, "https://empresa.atlassian.net", "usuario@empresa.com", "secret", F()));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain("secret", ex.Message);
        }

        [Fact]
        public async Task NoLlamaApiConCredencialesInvalidas()
        {
            using var http = new HttpClient(new Handler(_ => throw new Exception("No debe llegar aquí")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueSearch.BuscarAsync(http, "https://empresa.atlassian.net", "usuario@empresa.com", "", F()));
        }

        private sealed class Handler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> enviar;
            public Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> enviar) => this.enviar = enviar;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => enviar(request);
        }
    }
}
