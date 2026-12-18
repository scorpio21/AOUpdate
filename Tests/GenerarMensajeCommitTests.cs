using Xunit;

namespace AOUpdate.Tests;

// Botón «Generar» de Subir cambios: definido en el diseñador y sin pisar un mensaje escrito.
public sealed class GenerarMensajeCommitTests
{
    private static string Fuente(string carpeta, string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, carpeta, nombre + ".txt"));

    [Fact]
    public void BotonEnElDisenadorJuntoAlMensaje()
    {
        var disenador = Fuente("ButtonFixtures", "FrmMensajeCommit.Designer");
        Assert.Contains("btnGenerarMensaje.Text = \"Generar\";", disenador);
        Assert.Contains("btnGenerarMensaje.Click += btnGenerarMensaje_Click;", disenador);
        Assert.Contains("panelMensaje.Controls.Add(btnGenerarMensaje);", disenador);
        Assert.Contains("tabla.Controls.Add(panelMensaje, 0, 0);", disenador);
    }

    [Fact]
    public void PideConfirmacionYUsaGitDiffDelRepositorio()
    {
        var fuente = Fuente("ColumnFixtures", "FrmMensajeCommit");
        Assert.Contains("¿Reemplazar el mensaje escrito por uno generado?", fuente);
        Assert.Contains("\"diff\", \"--numstat\", \"--no-renames\", \"HEAD\", \"--\"", fuente);
        Assert.Contains("GitCommitMessageGenerator.Generar(marcados, lineas)", fuente);
        Assert.Contains("ayuda.SetToolTip(btnGenerarMensaje,", fuente);
        Assert.Contains("remoto.Output.Trim() : \"\", repoPath,", Fuente("ColumnFixtures", "FrmAOgodot.Git"));
        Assert.Contains("config.OllamaActivo ? new OllamaAjustes(config.OllamaServidor, config.OllamaModelo, config.OllamaEstilo, config.OllamaIdioma) : null", Fuente("ColumnFixtures", "FrmAOgodot.Git"));
    }

    [Fact]
    public void ConOllamaPermiteCancelarYVuelveAlBorradorSinIa()
    {
        var fuente = Fuente("ColumnFixtures", "FrmMensajeCommit");
        Assert.Contains("if (generandoConIa)", fuente);
        Assert.Contains("btnGenerarMensaje.Text = \"Cancelar\";", fuente);
        Assert.Contains("OllamaCommitClient.GenerarAsync(ollama, peticion, cts.Token, enDirecto)", fuente);
        Assert.Contains("Se ha generado el borrador sin IA.", fuente);
        Assert.Contains("\"diff\", \"--no-color\", \"--no-ext-diff\", \"HEAD\", \"--\"", fuente);
    }

    // Issue #50: el mensaje se ve mientras Ollama lo escribe.
    [Fact]
    public void ConOllamaMuestraElTextoEnDirecto()
    {
        var fuente = Fuente("ColumnFixtures", "FrmMensajeCommit");
        Assert.Contains("txtMensaje.ReadOnly = true;", fuente);
        Assert.Contains("La primera vez puede tardar más mientras se carga el modelo.", fuente);
        Assert.Contains("txtMensaje.Text = OllamaCommitClient.ParaMostrar(texto);", fuente);
        // Un aviso de progreso que llegue tarde no debe pisar el mensaje final.
        Assert.Contains("if (!mostrandoEnDirecto || IsDisposed) return;", fuente);
        Assert.Contains("mostrandoEnDirecto = false;", fuente);
        Assert.Contains("txtMensaje.ReadOnly = false;", fuente);
    }

    [Fact]
    public void ConfiguracionTieneSeccionIaLocalEnElDisenador()
    {
        var disenador = Fuente("ButtonFixtures", "FrmConfiguracion.Designer");
        Assert.Contains("\"IA local\"", disenador);
        Assert.Contains("grpOllama.Controls.Add(chkOllamaActivo);", disenador);
        Assert.Contains("btnOllamaProbar.Click += BtnOllamaProbar_Click;", disenador);
        var codigo = Fuente("ColumnFixtures", "FrmConfiguracion");
        Assert.Contains("grpIntegraciones, grpOllama, grpExplorador", codigo);
        Assert.Contains("OllamaCommitClient.ValidarServidor(txtOllamaServidor.Text) == null", codigo);
        Assert.Contains("config.OllamaModelo = cmbOllamaModelo.Text.Trim();", codigo);
        // Issue #51: formato e idioma del mensaje con IA.
        Assert.Contains("grpOllama.Controls.Add(cmbOllamaEstilo);", disenador);
        Assert.Contains("grpOllama.Controls.Add(cmbOllamaIdioma);", disenador);
        Assert.Contains("cmbOllamaEstilo.Items.AddRange(new object[] { \"Título y viñetas\", \"Solo título\" });", disenador);
        Assert.Contains("config.OllamaEstilo = EstiloOllamaElegido;", codigo);
        Assert.Contains("config.OllamaIdioma = IdiomaOllamaElegido;", codigo);
    }
}
