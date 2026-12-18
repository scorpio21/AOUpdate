using AOUpdate.Core;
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
        var disenador = Disenador.Cargar("FrmMensajeCommit");
        var boton = disenador.Control("btnGenerarMensaje");
        Assert.Equal("Generar", boton.Propiedad("Text"));
        Assert.Equal("btnGenerarMensaje_Click", boton.Evento("Click"));
        Assert.Equal("panelMensaje", boton.Padre);
        Assert.Equal("tabla", disenador.Control("panelMensaje").Padre);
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
        var disenador = Disenador.Cargar("FrmConfiguracion");
        Assert.Contains("IA local", disenador.Control("lstSecciones").Elementos);
        // Issue #51: formato e idioma junto al resto de opciones de la tarjeta IA local.
        foreach (var control in new[] { "chkOllamaActivo", "txtOllamaServidor", "cmbOllamaModelo", "cmbOllamaEstilo", "cmbOllamaIdioma", "btnOllamaProbar" })
            Assert.True(EstaDentroDe(disenador, control, "grpOllama"), control + " no está en la tarjeta IA local.");
        Assert.Equal("BtnOllamaProbar_Click", disenador.Control("btnOllamaProbar").Evento("Click"));
        Assert.Equal("BtnOllamaCargar_Click", disenador.Control("btnOllamaCargar").Evento("Click"));
        Assert.Equal("ComboBoxStyle.DropDownList", disenador.Control("cmbOllamaEstilo").Propiedad("DropDownStyle"));
        Assert.Equal("ComboBoxStyle.DropDownList", disenador.Control("cmbOllamaIdioma").Propiedad("DropDownStyle"));

        // Cableado del código: la sección se puede mostrar, valida el servidor y guarda las opciones.
        var codigo = Fuente("ColumnFixtures", "FrmConfiguracion");
        Assert.Contains("grpIntegraciones, grpOllama, grpExplorador", codigo);
        Assert.Contains("OllamaCommitClient.ValidarServidor(txtOllamaServidor.Text) == null", codigo);
        Assert.Contains("config.OllamaModelo = cmbOllamaModelo.Text.Trim();", codigo);
        Assert.Contains("OllamaCommitClient.Opcion(OllamaCommitClient.Estilos, cmbOllamaEstilo.SelectedIndex)", codigo);
        Assert.Contains("OllamaCommitClient.Opcion(OllamaCommitClient.Idiomas, cmbOllamaIdioma.SelectedIndex)", codigo);
    }

    // Cada opción del desplegable corresponde, en el mismo orden, a un valor que se guarda.
    [Theory]
    [InlineData("cmbOllamaEstilo", "Título y viñetas", "Solo título")]
    [InlineData("cmbOllamaIdioma", "Español", "English")]
    public void OpcionesDelDesplegableCoincidenConLosValoresGuardados(string combo, string primera, string segunda)
    {
        var elementos = Disenador.Cargar("FrmConfiguracion").Control(combo).Elementos;
        Assert.Equal(new[] { primera, segunda }, elementos);
        var valores = combo == "cmbOllamaEstilo" ? OllamaCommitClient.Estilos : OllamaCommitClient.Idiomas;
        Assert.Equal(elementos.Count, valores.Length);
    }

    private static bool EstaDentroDe(Disenador disenador, string control, string contenedor)
    {
        for (string? actual = disenador.Control(control).Padre; actual != null; actual = disenador.Control(actual).Padre)
            if (actual == contenedor) return true;
        return false;
    }
}