using Xunit;

namespace AOUpdate.Tests;

// Issue #47: el menú contextual de la Actividad («Desacoplar Consola Git») debe seguir el tema,
// igual que el menú de la lista de repositorios.
public sealed class MenuConsolaTemaTests
{
    private static string Fuente(string carpeta, string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, carpeta, nombre + ".txt"));

    [Fact]
    public void AplicaElTemaAlAbrirse()
    {
        var fuente = Fuente("ColumnFixtures", "FrmAOgodot.ConsolaFlotante");
        var inicio = fuente.IndexOf("private void menuActividad_Opening", StringComparison.Ordinal);
        var fin = fuente.IndexOf("private void menuDesacoplarConsola_Click", StringComparison.Ordinal);
        Assert.True(inicio >= 0 && fin > inicio);
        var cuerpo = fuente[inicio..fin];
        Assert.Contains("menuActividad.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(config.ModoOscuro));", cuerpo);
        Assert.Contains("menuActividad.ForeColor = menuDesacoplarConsola.ForeColor = abrirCarpetaDelRepoToolStripMenuItem.ForeColor;", cuerpo);
    }

    [Fact]
    public void SigueDefinidoEnElDisenador()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.Equal("menuActividad", disenador.Control("tabsActividad").Propiedad("ContextMenuStrip"));
        Assert.Equal("menuActividad_Opening", disenador.Control("menuActividad").Evento("Opening"));
        Assert.Contains("menuDesacoplarConsola", disenador.Control("menuActividad").Elementos);
    }
}
