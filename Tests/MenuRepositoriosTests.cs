using Xunit;

namespace AOUpdate.Tests;

// Clic derecho en la lista de repositorios: "Ir a la carpeta" sin cambiar el repositorio activo.
public sealed class MenuRepositoriosTests
{
    private static string Fuente(string carpeta, string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, carpeta, nombre + ".txt"));

    [Fact]
    public void MenuDefinidoEnElDisenador()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.Equal("menuRepositorios", disenador.Control("listaRepositorios").Propiedad("ContextMenuStrip"));
        var opcion = disenador.Control("menuAbrirCarpetaRepositorio");
        Assert.Equal("Ir a la carpeta", opcion.Propiedad("Text"));
        Assert.False(string.IsNullOrWhiteSpace(opcion.Propiedad("ToolTipText")));
        Assert.Contains("menuAbrirCarpetaRepositorio", disenador.Control("menuRepositorios").Elementos);
        Assert.Equal("menuRepositorios_Opening", disenador.Control("menuRepositorios").Evento("Opening"));
    }

    [Fact]
    public void UsaLaFilaBajoElCursorSinSeleccionarlaYDesactivaSiNoExiste()
    {
        var fuente = Fuente("ColumnFixtures", "FrmAOgodot.Repositorios");
        Assert.Contains("listaRepositorios.IndexFromPoint(listaRepositorios.PointToClient(Cursor.Position))", fuente);
        Assert.Contains("menuAbrirCarpetaRepositorio.Enabled = existe;", fuente);
        Assert.Contains("new TemaMenuColorTable(config.ModoOscuro)", fuente);
        // En modo oscuro el texto debe seguir al tema, no quedarse en negro.
        Assert.Contains("menuAbrirCarpetaRepositorio.ForeColor = abrirCarpetaDelRepoToolStripMenuItem.ForeColor", fuente);
        // Abrir la carpeta no debe activar el repositorio (eso dispararía el aviso de repositorio inexistente).
        var cuerpo = fuente[fuente.IndexOf("private void menuRepositorios_Opening", StringComparison.Ordinal)..fuente.IndexOf("// Carpeta elegida a mano", StringComparison.Ordinal)];
        Assert.DoesNotContain("SelectedIndex", cuerpo);
        Assert.DoesNotContain("CambiarRepositorio", cuerpo);
    }
}
