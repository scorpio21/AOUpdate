using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class GitHubIssueCommentsTests
{
    [Fact]
    public void ParseaComentarios()
    {
        var datos = GitHubIssueComments.Parsear("[{\"id\":8,\"body\":\"Hola\",\"user\":{\"login\":\"scorpio21\"},\"created_at\":\"2026-11-20T11:00:00Z\"}]");
        var c = Assert.Single(datos);
        Assert.Equal(8, c.Id);
        Assert.Equal("Hola", c.Texto);
        Assert.Equal("scorpio21", c.Autor);
        Assert.NotNull(c.Fecha);
    }

    [Fact]
    public void FaltanMetadatosOpcionales()
    {
        var c = Assert.Single(GitHubIssueComments.Parsear("[{\"id\":1,\"body\":\"Texto\",\"user\":null}]"));
        Assert.Equal("", c.Autor);
        Assert.Null(c.Fecha);
    }

    [Fact]
    public void RechazaComentariosInvalidos() =>
        Assert.Throws<FormatException>(() => GitHubIssueComments.Parsear("[{\"id\":1}]"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void RechazaComentarioVacio(string texto) =>
        Assert.Throws<ArgumentException>(() => GitHubIssueComments.ValidarTexto(texto));

    [Fact]
    public void RechazaComentarioExcesivo() =>
        Assert.Throws<ArgumentException>(() => GitHubIssueComments.ValidarTexto(new string('x', 60001)));

    [Fact]
    public async Task ListaConTokenSinExponerlo()
    {
        using var http = new HttpClient(new Simulado(HttpMethod.Get));
        var comentarios = await GitHubIssueComments.ListarAsync(http, "scorpio21/AOUpdate", 29,
            CancellationToken.None, " secreto ");
        Assert.Single(comentarios);
    }

    [Fact]
    public async Task PublicaJsonConfirmadoPorCaller()
    {
        using var http = new HttpClient(new Simulado(HttpMethod.Post));
        await GitHubIssueComments.PublicarAsync(http, "scorpio21/AOUpdate", 29,
            "  Comentario de prueba  ", CancellationToken.None, "secreto");
    }

    [Fact]
    public async Task PublicacionSinTokenSeRechaza()
    {
        using var http = new HttpClient(new Simulado(HttpMethod.Post));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueComments.PublicarAsync(
            http, "scorpio21/AOUpdate", 29, "Hola", CancellationToken.None, ""));
    }

    [Fact]
    public async Task ErrorDePermisosNoExponeToken()
    {
        using var http = new HttpClient(new Prohibido());
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            GitHubIssueComments.PublicarAsync(http, "scorpio21/AOUpdate", 29,
                "Hola", CancellationToken.None, "secreto-irrepetible"));
        Assert.Contains("403", ex.Message);
        Assert.DoesNotContain("secreto-irrepetible", ex.Message);
    }

    private sealed class Prohibido : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden));
    }

    private sealed class Simulado : HttpMessageHandler
    {
        private readonly HttpMethod metodo;
        public Simulado(HttpMethod metodo) => this.metodo = metodo;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(metodo, req.Method);
            Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
            Assert.Equal("secreto", req.Headers.Authorization?.Parameter);
            Assert.Equal("api.github.com", req.RequestUri?.Host);
            Assert.Equal("/repos/scorpio21/AOUpdate/issues/29/comments", req.RequestUri?.AbsolutePath);
            if (metodo == HttpMethod.Get)
            {
                Assert.Equal("?per_page=100", req.RequestUri?.Query);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("[{\"id\":1,\"body\":\"Hola\"}]")
                };
            }
            var contenido = await req.Content!.ReadAsStringAsync(ct);
            Assert.Contains("\"body\":\"Comentario de prueba\"", contenido);
            return new HttpResponseMessage(HttpStatusCode.Created);
        }
    }
}

public class GitHubIssueCommentsEditTests
{
    [Fact]
    public void SoloPermiteSeleccionarComentariosDelUsuario()
    {
        var comentario = new GitHubIssueComments.Comentario(12, "scorpio21", "Hola", null);
        Assert.True(GitHubIssueComments.EsPropio(comentario, "SCORPIO21"));
        Assert.False(GitHubIssueComments.EsPropio(comentario, "otra-persona"));
        Assert.False(GitHubIssueComments.EsPropio(comentario, null));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IdentificadorInvalido(long id) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => GitHubIssueComments.CrearUrlComentario("scorpio21/AOUpdate", id));

    [Fact]
    public async Task EditaConPatchYJson()
    {
        using var http = new HttpClient(new MutacionSimulada(HttpMethod.Patch, "secreto"));
        await GitHubIssueComments.EditarAsync(http, "scorpio21/AOUpdate", 42, "  Nuevo texto  ", CancellationToken.None, "secreto");
    }

    [Fact]
    public async Task EliminaConDelete()
    {
        using var http = new HttpClient(new MutacionSimulada(HttpMethod.Delete, "secreto"));
        await GitHubIssueComments.EliminarAsync(http, "scorpio21/AOUpdate", 42, CancellationToken.None, "secreto");
    }

    [Fact]
    public async Task IdentificaUsuarioAutenticado()
    {
        using var http = new HttpClient(new MutacionSimulada(HttpMethod.Get, "secreto"));
        Assert.Equal("scorpio21", await GitHubIssueComments.UsuarioActualAsync(http, CancellationToken.None, "secreto"));
    }

    [Fact]
    public async Task RechazaEditarSinToken()
    {
        using var http = new HttpClient(new MutacionSimulada(HttpMethod.Patch, "secreto"));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueComments.EditarAsync(http, "scorpio21/AOUpdate", 42, "Hola", CancellationToken.None, ""));
    }

    [Fact]
    public async Task RechazaEliminarSinToken()
    {
        using var http = new HttpClient(new MutacionSimulada(HttpMethod.Delete, "secreto"));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueComments.EliminarAsync(http, "scorpio21/AOUpdate", 42, CancellationToken.None, null));
    }

    private sealed class MutacionSimulada : HttpMessageHandler
    {
        private readonly HttpMethod metodo;
        private readonly string token;
        public MutacionSimulada(HttpMethod metodo, string token) { this.metodo = metodo; this.token = token; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(metodo, req.Method);
            Assert.Equal(token, req.Headers.Authorization?.Parameter);
            Assert.Equal("api.github.com", req.RequestUri?.Host);
            if (metodo == HttpMethod.Get)
            {
                Assert.Equal("/user", req.RequestUri?.AbsolutePath);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"login\":\"scorpio21\"}") };
            }
            Assert.Equal("/repos/scorpio21/AOUpdate/issues/comments/42", req.RequestUri?.AbsolutePath);
            if (metodo == HttpMethod.Patch)
            {
                var json = await req.Content!.ReadAsStringAsync(ct);
                Assert.Contains("\"body\":\"Nuevo texto\"", json);
            }
            else Assert.Null(req.Content);
            return new HttpResponseMessage(metodo == HttpMethod.Delete ? HttpStatusCode.NoContent : HttpStatusCode.OK);
        }
    }
}
