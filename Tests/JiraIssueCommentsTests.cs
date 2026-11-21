using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace AOUpdate.Tests
{
    public sealed class JiraIssueCommentsTests
    {
        [Fact]
        public void GeneraUrlLimitadaParaComentarios()
            => Assert.Equal("https://empresa.atlassian.net/rest/api/3/issue/AO-1/comment?startAt=0&maxResults=50",
                JiraIssueComments.CrearUrlApi("https://empresa.atlassian.net", "ao-1").AbsoluteUri);

        [Fact]
        public void RechazaSitioInseguro()
            => Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearUrlApi("https://empresa.atlassian.net.evil.com", "AO-1"));

        [Fact]
        public void RechazaClaveInsegura()
            => Assert.Throws<ArgumentException>(() => JiraIssueComments.CrearUrlApi("https://empresa.atlassian.net", "AO-1/../../admin"));

        [Fact]
        public void ParsearAdfConParrafosYSalto()
        {
            var json = """{"total":2,"comments":[{"author":{"displayName":"Ana"},"created":"2026-11-21T09:00:00.000+0000","body":{"type":"doc","content":[{"type":"paragraph","content":[{"type":"text","text":"Hola"},{"type":"hardBreak"},{"type":"text","text":"mundo"}]},{"type":"paragraph","content":[{"type":"text","text":"Adiós"}]}]}},{"author":{"displayName":"Luis"},"body":"Texto antiguo"}]}""";
            var resultado = JiraIssueComments.Parsear(json);
            Assert.Equal(2, resultado.Total);
            Assert.Equal(2, resultado.Comentarios.Count);
            Assert.Equal("Ana", resultado.Comentarios[0].Autor);
            Assert.Contains("Hola\nmundo", resultado.Comentarios[0].Texto.Replace("\r", ""));
            Assert.Contains("Adiós", resultado.Comentarios[0].Texto);
            Assert.Equal("Texto antiguo", resultado.Comentarios[1].Texto);
        }

        [Fact]
        public void ParsearListaVacia()
        {
            var resultado = JiraIssueComments.Parsear("""{"total":0,"comments":[]}""");
            Assert.Empty(resultado.Comentarios);
            Assert.Equal(0, resultado.Total);
        }

        [Fact]
        public void RechazaRespuestaIncompleta()
            => Assert.Throws<FormatException>(() => JiraIssueComments.Parsear("{}"));

        [Fact]
        public async Task ConsultaUsaGetYBasicSinEnviarTokenEnUrl()
        {
            using var http = new HttpClient(new Simulador(req =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Contains("/issue/AO-1/comment", req.RequestUri!.AbsolutePath);
                Assert.DoesNotContain("token-secreto", req.RequestUri.AbsoluteUri);
                Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
                Assert.Equal("correo@empresa.com:token-secreto", Encoding.UTF8.GetString(Convert.FromBase64String(req.Headers.Authorization.Parameter!)));
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"total":0,"comments":[]}""") };
            }));
            var datos = await JiraIssueComments.ConsultarAsync(http, "https://empresa.atlassian.net", "AO-1", "correo@empresa.com", "token-secreto");
            Assert.Empty(datos.Comentarios);
        }

        [Fact]
        public async Task NoHaceSolicitudSinToken()
        {
            using var http = new HttpClient(new Simulador(_ => throw new Exception("No debe ejecutarse")));
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueComments.ConsultarAsync(http, "https://empresa.atlassian.net", "AO-1", "correo@empresa.com", ""));
        }

        [Fact]
        public async Task NoExponeTokenEnErrorHttp()
        {
            using var http = new HttpClient(new Simulador(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueComments.ConsultarAsync(http, "https://empresa.atlassian.net", "AO-1", "correo@empresa.com", "token-secreto"));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain("token-secreto", ex.Message);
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
