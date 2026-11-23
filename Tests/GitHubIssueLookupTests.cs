using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class GitHubIssueLookupTests
{
    [Theory]
    [InlineData("https://github.com/scorpio21/AOUpdate.git", "scorpio21/AOUpdate")]
    [InlineData("git@github.com:scorpio21/AOUpdate.git", "scorpio21/AOUpdate")]
    [InlineData("ssh://git@github.com/scorpio21/AOUpdate", "scorpio21/AOUpdate")]
    public void ObtieneRepositorio(string remote, string esperado) =>
        Assert.Equal(esperado, GitHubIssueLookup.ObtenerRepositorio(remote));

    [Theory]
    [InlineData("https://evil.example/x/y")]
    [InlineData("https://token@github.com/x/y")]
    [InlineData("https://github.com/x/y/z")]
    [InlineData("")]
    public void RechazaRemoteInvalido(string remote) =>
        Assert.Throws<ArgumentException>(() => GitHubIssueLookup.ObtenerRepositorio(remote));

    [Theory]
    [InlineData("#29", 29)]
    [InlineData("29", 29)]
    public void NumeroValido(string dato, int esperado) => Assert.Equal(esperado, GitHubIssueLookup.ParsearNumero(dato));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("../otro")]
    public void RechazaRepositorioInvalidoEnConsultas(string? repositorio)
    {
        Assert.Throws<ArgumentException>(() => GitHubIssueLookup.CrearUrl(repositorio!, 29));
        Assert.Throws<ArgumentException>(() => GitHubIssueLookup.CrearUrlAbiertas(repositorio!));
    }

    [Fact]
    public void ParseaRespuesta()
    {
        const string json = "{\"number\":29,\"title\":\"Integrar issues\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}";
        var issue = GitHubIssueLookup.Parsear(json, 29);
        Assert.Equal("Integrar issues", issue.Titulo);
        Assert.Equal("open", issue.Estado);
    }

    [Fact]
    public void ParseaDescripcionAutorYEtiquetas()
    {
        const string json = "{\"number\":29,\"title\":\"Prueba\",\"state\":\"open\"," +
            "\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"," +
            "\"body\":\"Descripción de la tarea\",\"user\":{\"login\":\"scorpio21\"}," +
            "\"labels\":[{\"name\":\"enhancement\"},{\"name\":\"github\"}]}";
        var issue = GitHubIssueLookup.Parsear(json, 29);
        Assert.Equal("Descripción de la tarea", issue.Descripcion);
        Assert.Equal("scorpio21", issue.Autor);
        Assert.Equal("enhancement, github", issue.Etiquetas);
    }

    [Fact]
    public void AusenciaDeMetadatosNoRompeConsulta()
    {
        const string json = "{\"number\":29,\"title\":\"Prueba\",\"state\":\"open\"," +
            "\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\",\"body\":null}";
        var issue = GitHubIssueLookup.Parsear(json, 29);
        Assert.Equal("", issue.Descripcion);
        Assert.Equal("", issue.Autor);
        Assert.Equal("", issue.Etiquetas);
    }

    [Fact]
    public void RechazaPullRequest()
    {
        const string json = "{\"number\":29,\"title\":\"PR\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/pull/29\",\"pull_request\":{}}";
        Assert.Throws<FormatException>(() => GitHubIssueLookup.Parsear(json, 29));
    }

    [Fact]
    public async Task ConsultaHttpSimulada()
    {
        using var http = new HttpClient(new Simulado());
        var resultado = await GitHubIssueLookup.ConsultarAsync(http, "scorpio21/AOUpdate", 29, CancellationToken.None);
        Assert.Equal(29, resultado.Numero);
    }


    [Fact]
    public async Task ConsultaPrivadaEnviaTokenBearerSoloEnSolicitud()
    {
        using var http = new HttpClient(new SimuladoConToken());
        var issue = await GitHubIssueLookup.ConsultarAsync(http, "scorpio21/AOUpdate", 29,
            CancellationToken.None, "  token-de-prueba  ");
        Assert.Equal(29, issue.Numero);
    }

    [Theory]
    [InlineData("abc\ndef")]
    [InlineData("abc\rdef")]
    public async Task RechazaTokensConSaltosDeLinea(string secreto)
    {
        using var http = new HttpClient(new Simulado());
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueLookup.ConsultarAsync(
            http, "scorpio21/AOUpdate", 29, CancellationToken.None, secreto));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "404")]
    [InlineData(HttpStatusCode.Unauthorized, "401")]
    [InlineData(HttpStatusCode.Forbidden, "403")]
    public async Task MensajesDeErrorNoFiltranToken(HttpStatusCode codigo, string esperado)
    {
        using var http = new HttpClient(new SimuladoError(codigo));
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            GitHubIssueLookup.ConsultarAsync(http, "scorpio21/AOUpdate", 29,
                CancellationToken.None, "secreto-unico"));
        Assert.Contains(esperado, ex.Message);
        Assert.DoesNotContain("secreto-unico", ex.Message);
        if (codigo is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            Assert.Equal(codigo, ex.Data["HttpStatusCode"]);
            var esperadoProblema = codigo == HttpStatusCode.Unauthorized
                ? TokenAuthDiagnostic.Problema.CredencialRechazada
                : TokenAuthDiagnostic.Problema.AccesoDenegado;
            Assert.Equal(esperadoProblema, TokenAuthDiagnostic.Clasificar((Exception)ex, true));
        }
    }

    private sealed class SimuladoVencimiento : HttpMessageHandler
    {
        private readonly HttpStatusCode estado;
        private readonly string cuerpo;
        public SimuladoVencimiento(HttpStatusCode estado, string cuerpo)
        {
            this.estado = estado;
            this.cuerpo = cuerpo;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            var respuesta = new HttpResponseMessage(estado) { Content = new StringContent(cuerpo) };
            respuesta.Headers.TryAddWithoutValidation("GitHub-Authentication-Token-Expiration", "2026-12-01T00:00:00Z");
            return Task.FromResult(respuesta);
        }
    }

    [Fact]
    public async Task ConsultarConTokenComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.OK,
            "{\"number\":29,\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}"));
        DateTimeOffset? fecha = null;
        await GitHubIssueLookup.ConsultarAsync(http, "scorpio21/AOUpdate", 29,
            CancellationToken.None, "token", valor => fecha = valor);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), fecha);
    }

    [Fact]
    public async Task ConsultarSinTokenNoComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.OK,
            "{\"number\":29,\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}"));
        DateTimeOffset? fecha = null;
        await GitHubIssueLookup.ConsultarAsync(http, "scorpio21/AOUpdate", 29,
            CancellationToken.None, null, valor => fecha = valor);
        Assert.Null(fecha);
    }

    [Fact]
    public async Task ConsultarRechazadaNoComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.Unauthorized, "{}"));
        DateTimeOffset? fecha = null;
        await Assert.ThrowsAsync<InvalidOperationException>(() => GitHubIssueLookup.ConsultarAsync(
            http, "scorpio21/AOUpdate", 29, CancellationToken.None, "token", valor => fecha = valor));
        Assert.Null(fecha);
    }

    [Fact]
    public async Task ListarConTokenComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.OK, "[]"));
        DateTimeOffset? fecha = null;
        var resultado = await GitHubIssueLookup.ListarAbiertasAsync(http, "scorpio21/AOUpdate",
            CancellationToken.None, "token", valor => fecha = valor);
        Assert.Empty(resultado);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), fecha);
    }

    [Fact]
    public async Task ListarSinTokenNoComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.OK, "[]"));
        DateTimeOffset? fecha = null;
        await GitHubIssueLookup.ListarAbiertasAsync(http, "scorpio21/AOUpdate",
            CancellationToken.None, null, valor => fecha = valor);
        Assert.Null(fecha);
    }

    [Fact]
    public async Task ListarRechazadaNoComunicaVencimiento()
    {
        using var http = new HttpClient(new SimuladoVencimiento(HttpStatusCode.Forbidden, "[]"));
        DateTimeOffset? fecha = null;
        await Assert.ThrowsAsync<InvalidOperationException>(() => GitHubIssueLookup.ListarAbiertasAsync(
            http, "scorpio21/AOUpdate", CancellationToken.None, "token", valor => fecha = valor));
        Assert.Null(fecha);
    }

    private sealed class SimuladoConToken : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
            Assert.Equal("token-de-prueba", req.Headers.Authorization?.Parameter);
            Assert.Equal("api.github.com", req.RequestUri?.Host);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"number\":29,\"title\":\"Privada\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}")
            });
        }
    }

    private sealed class SimuladoError : HttpMessageHandler
    {
        private readonly HttpStatusCode codigo;
        public SimuladoError(HttpStatusCode codigo) => this.codigo = codigo;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(codigo));
    }

    private sealed class Simulado : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal("https://api.github.com/repos/scorpio21/AOUpdate/issues/29", request.RequestUri!.ToString());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"number\":29,\"title\":\"Issue\",\"state\":\"open\",\"html_url\":\"https://github.com/scorpio21/AOUpdate/issues/29\"}")
            });
        }
    }
}
