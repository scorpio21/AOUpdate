using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitHubIssuesAccesoTests
{
    [Fact]
    public void ListadoCerradoYValidacionEstado()
    {
        Assert.Equal("https://api.github.com/repos/owner/repo/issues?state=closed&per_page=100&page=2", GitHubIssueLookup.CrearUrlListado("owner/repo", "closed", 2).AbsoluteUri);
        Assert.Throws<ArgumentException>(() => GitHubIssueLookup.CrearUrlListado("owner/repo", "all"));
    }

    [Fact]
    public async Task ListaCerradasSinPullRequests()
    {
        using var http = new HttpClient(new Simulado(false));
        var items = await GitHubIssueLookup.ListarAsync(http, "owner/repo", "closed", CancellationToken.None, "token-prueba");
        Assert.Equal(42, Assert.Single(items).Numero);
    }

    [Fact]
    public async Task CrearEnviaSoloTituloYCuerpo()
    {
        using var http = new HttpClient(new Simulado(true));
        var creada = await GitHubIssueEditing.CrearAsync(http, "owner/repo", "Nueva", "**Texto**", "token-prueba", CancellationToken.None);
        Assert.Equal(42, creada.Numero);
        Assert.Equal("Nueva", creada.Titulo);
        Assert.Equal("**Texto**", creada.Descripcion);
    }

    [Fact]
    public async Task CrearRechazaTituloVacioYCredencialVacia()
    {
        using var http = new HttpClient(new Simulado(true));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueEditing.CrearAsync(http, "owner/repo", " ", "", "token-prueba", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => GitHubIssueEditing.CrearAsync(http, "owner/repo", "Nueva", "", "", CancellationToken.None));
    }

    [Fact]
    public void AccesoDirectoDesdeHerramientas()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.Contains("gestionarIssuesToolStripMenuItem", disenador.Control("herramientasToolStripMenuItem").Elementos);
        Assert.Equal("gestionarIssuesToolStripMenuItem_Click", disenador.Control("gestionarIssuesToolStripMenuItem").Evento("Click"));
    }

    [Fact]
    public void EditorConAjusteDeLineaYBarraSinScroll()
    {
        var disenador = Disenador.Cargar("FrmIssueEditor");
        var fuente = disenador.Control("txtFuente");
        Assert.Equal("true", fuente.Propiedad("WordWrap"));
        Assert.Equal("ScrollBars.Vertical", fuente.Propiedad("ScrollBars"));
        var barra = disenador.Control("barra");
        Assert.Equal("false", barra.Propiedad("AutoScroll"));
        Assert.Equal("5", barra.Propiedad("ColumnCount"));
        Assert.Equal("2", barra.Propiedad("RowCount"));
    }

    [Fact]
    public void TituloEditorAncladoYAccesoGestionVisible()
    {
        var titulo = Disenador.Cargar("FrmIssueEditor").Control("txtTitulo");
        Assert.Equal("AnchorStyles.Left | AnchorStyles.Right", titulo.Propiedad("Anchor"));
        Assert.NotEqual("DockStyle.Fill", titulo.Propiedad("Dock"));
        // «Editar contenido» en la tabla de acciones, no escondido en el panel de estado.
        Assert.Equal("tabla", Disenador.Cargar("FrmIssueGestion").Control("btnEditarContenido").Padre);
    }

    [Fact]
    public void EditorReutilizaPegadoNormalizado()
    {
        var fuente = Disenador.Cargar("FrmIssueEditor").Control("txtFuente");
        Assert.Equal("TextBoxMensajeCommit", fuente.Creado);
        Assert.Equal("true", fuente.Propiedad("Multiline"));
    }

    [Fact]
    public void CreadaSeIncorporaAunqueListadoEsteDesactualizado()
    {
        var creada = new GitHubIssueLookup.Incidencia(42, "Nueva", "open", "https://github.com/owner/repo/issues/42");
        var otra = new GitHubIssueLookup.Incidencia(41, "Otra", "open", "https://github.com/owner/repo/issues/41");
        Assert.Equal(new[] { 42, 41 }, GitHubIssueEditing.IncorporarCreada(new[] { otra }, creada).Select(x => x.Numero));
    }

    [Fact]
    public void CreadaNoSeDuplicaSiListadoYaLaContiene()
    {
        var creada = new GitHubIssueLookup.Incidencia(42, "Nueva", "open", "https://github.com/owner/repo/issues/42");
        var actual = creada with { Titulo = "Actualizada" };
        Assert.Equal(actual, Assert.Single(GitHubIssueEditing.IncorporarCreada(new[] { actual }, creada)));
    }

    private sealed class Simulado(bool crear) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal("token-prueba", req.Headers.Authorization?.Parameter);
            if (crear)
            {
                Assert.Equal(HttpMethod.Post, req.Method);
                Assert.Equal("https://api.github.com/repos/owner/repo/issues", req.RequestUri!.AbsoluteUri);
                using var doc = JsonDocument.Parse(await req.Content!.ReadAsStringAsync(ct));
                Assert.Equal(2, doc.RootElement.EnumerateObject().Count());
                Assert.Equal("Nueva", doc.RootElement.GetProperty("title").GetString());
                Assert.Equal("**Texto**", doc.RootElement.GetProperty("body").GetString());
                return new HttpResponseMessage(HttpStatusCode.Created) { Content = new StringContent("{\"number\":42,\"title\":\"Nueva\",\"state\":\"open\",\"html_url\":\"https://github.com/owner/repo/issues/42\",\"body\":\"**Texto**\"}") };
            }
            Assert.Equal(HttpMethod.Get, req.Method);
            Assert.Contains("state=closed", req.RequestUri!.Query);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[{\"number\":42,\"title\":\"Cerrada\",\"state\":\"closed\",\"html_url\":\"https://github.com/owner/repo/issues/42\"},{\"number\":43,\"pull_request\":{}},{\"number\":44,\"title\":\"Abierta\",\"state\":\"open\",\"html_url\":\"https://github.com/owner/repo/issues/44\"}]") };
        }
    }
}
