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
        var fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmAOgodot.Designer.txt"));
        var linea = fuente.Split('\n').Single(x => x.Contains("herramientasToolStripMenuItem.DropDownItems.AddRange"));
        Assert.Contains("gestionarIssuesToolStripMenuItem", linea);
        Assert.Contains("gestionarIssuesToolStripMenuItem.Click += gestionarIssuesToolStripMenuItem_Click;", fuente);
    }

    [Fact]
    public void EditorConAjusteDeLineaYBarraSinScroll()
    {
        var fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmIssueEditor.Designer.txt"));
        Assert.Contains("txtFuente.WordWrap = true;", fuente);
        Assert.Contains("txtFuente.ScrollBars = ScrollBars.Vertical;", fuente);
        Assert.Contains("barra.AutoScroll = false;", fuente);
        Assert.Contains("barra.ColumnCount = 5;", fuente);
        Assert.Contains("barra.RowCount = 2;", fuente);
    }

    [Fact]
    public void TituloEditorAncladoYAccesoGestionVisible()
    {
        string carpeta = Path.Combine(AppContext.BaseDirectory, "ButtonFixtures");
        var editor = File.ReadAllText(Path.Combine(carpeta, "FrmIssueEditor.Designer.txt"));
        Assert.Contains("txtTitulo.Anchor = AnchorStyles.Left | AnchorStyles.Right;", editor);
        Assert.DoesNotContain("txtTitulo.Dock = DockStyle.Fill;", editor);
        var gestion = File.ReadAllText(Path.Combine(carpeta, "FrmIssueGestion.Designer.txt"));
        Assert.Contains("tabla.Controls.Add(btnEditarContenido, 0, 0);", gestion);
        Assert.DoesNotContain("panelEstado.Controls.Add(btnEditarContenido);", gestion);
    }

    [Fact]
    public void EditorReutilizaPegadoNormalizado()
    {
        var fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmIssueEditor.Designer.txt"));
        Assert.Contains("txtFuente = new TextBoxMensajeCommit();", fuente);
        Assert.Contains("txtFuente.Multiline = true;", fuente);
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
