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
    public class JiraIssueLookupTests
    {
        [Fact]
        public void ClaveValidaSeNormaliza()
            => Assert.Equal("PROY-123", JiraIssueLookup.ValidarClave(" proy-123 "));

        [Theory]
        [InlineData("PROY")]
        [InlineData("PROY-0")]
        [InlineData("123-1")]
        [InlineData("AA-123/otra")]
        public void RechazaClaveIncorrecta(string clave)
            => Assert.Throws<ArgumentException>(() => JiraIssueLookup.ValidarClave(clave));

        [Theory]
        [InlineData("http://empresa.atlassian.net")]
        [InlineData("https://atlassian.net")]
        [InlineData("https://empresa.atlassian.net.evil.com")]
        [InlineData("https://empresa.atlassian.net/path")]
        [InlineData("https://usuario@empresa.atlassian.net")]
        [InlineData("https://empresa.atlassian.net?x=1")]
        public void RechazaDominiosYRutasInseguras(string sitio)
            => Assert.Throws<ArgumentException>(() => JiraIssueLookup.ValidarSitio(sitio));

        [Fact]
        public void ConstruyeUrlDeConsultaLimitada()
            => Assert.Equal("https://empresa.atlassian.net/rest/api/3/issue/PROY-123?fields=summary,status",
                JiraIssueLookup.CrearUrlApi("https://empresa.atlassian.net", "proy-123").AbsoluteUri);

        [Fact]
        public void ConstruyeEnlaceSeguroParaAbrirJira()
            => Assert.Equal("https://empresa.atlassian.net/browse/PROY-123",
                JiraIssueLookup.CrearUrlNavegador("https://empresa.atlassian.net", " proy-123 ").AbsoluteUri);

        [Theory]
        [InlineData("https://empresa.atlassian.net.evil.com", "PROY-123")]
        [InlineData("http://empresa.atlassian.net", "PROY-123")]
        [InlineData("https://empresa.atlassian.net", "PROY-1/../../admin")]
        [InlineData("https://empresa.atlassian.net", "PROY-0")]
        public void NoConstruyeEnlaceParaSitioOClaveInsegura(string sitio, string clave)
            => Assert.Throws<ArgumentException>(() => JiraIssueLookup.CrearUrlNavegador(sitio, clave));

        [Fact]
        public void ParsearIssueReal()
        {
            var json = """{"key":"PROY-123","fields":{"summary":"Arreglar sincronización","status":{"name":"En curso"}}}""";
            var issue = JiraIssueLookup.Parsear(json, "PROY-123", new Uri("https://empresa.atlassian.net/"));
            Assert.Equal("Arreglar sincronización", issue.Titulo);
            Assert.Equal("En curso", issue.Estado);
            Assert.Equal("https://empresa.atlassian.net/browse/PROY-123", issue.Url);
        }

        [Fact]
        public void ParsearRechazaRespuestaIncompleta()
            => Assert.Throws<FormatException>(() => JiraIssueLookup.Parsear("{}", "PROY-123", new Uri("https://empresa.atlassian.net/")));

        [Fact]
        public async Task ConsultaUsaGetYAutenticacionBasic()
        {
            var handler = new Simulador(req =>
            {
                Assert.Equal(HttpMethod.Get, req.Method);
                Assert.Equal("empresa.atlassian.net", req.RequestUri!.Host);
                Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
                Assert.Equal("usuario@empresa.com:clave-secreta",
                    Encoding.UTF8.GetString(Convert.FromBase64String(req.Headers.Authorization.Parameter!)));
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"key":"PROY-123","fields":{"summary":"Título","status":{"name":"Pendiente"}}}""")
                };
            });
            using var http = new HttpClient(handler);
            var issue = await JiraIssueLookup.ConsultarAsync(http, "https://empresa.atlassian.net", "PROY-123", "usuario@empresa.com", "clave-secreta");
            Assert.Equal("Pendiente", issue.Estado);
        }

        [Fact]
        public async Task NoLlamaRedSinToken()
        {
            var handler = new Simulador(_ => throw new Exception("No debería consultar"));
            using var http = new HttpClient(handler);
            await Assert.ThrowsAsync<ArgumentException>(() => JiraIssueLookup.ConsultarAsync(http, "https://empresa.atlassian.net", "PROY-123", "usuario@empresa.com", ""));
        }

        [Fact]
        public async Task NoFiltraCredencialesEnErroresHttp()
        {
            using var http = new HttpClient(new Simulador(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
            var ex = await Assert.ThrowsAsync<HttpRequestException>(() => JiraIssueLookup.ConsultarAsync(http, "https://empresa.atlassian.net", "PROY-123", "usuario@empresa.com", "clave-secreta"));
            Assert.Contains("403", ex.Message);
            Assert.DoesNotContain("clave-secreta", ex.Message);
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
