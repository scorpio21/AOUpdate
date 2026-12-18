using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class ManualUsuarioTests
{
    [Fact]
    public void GitHubActionsEstaSoloEnHerramientasYManualActualizado()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.DoesNotContain("gestionarActionsToolStripMenuItem", disenador.Control("gitToolStripMenuItem").Elementos);
        Assert.Contains("gestionarActionsToolStripMenuItem", disenador.Control("herramientasToolStripMenuItem").Elementos);
        Assert.Equal("gestionarActionsToolStripMenuItem_Click", disenador.Control("gestionarActionsToolStripMenuItem").Evento("Click"));
        Assert.Contains("Herramientas > GitHub — Actions", File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manual.txt")));
    }

    [Fact]
    public void ConfiguracionYTemaYAyudaEnBarraDerechaSinDuplicado()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        const string configuracion = "comfiguraciònAvanzadaToolStripMenuItem";
        var barra = disenador.Control("menuStrip1").Elementos;
        Assert.DoesNotContain(configuracion, disenador.Control("herramientasToolStripMenuItem").Elementos);
        // En ToolStrip, los elementos alineados a la derecha se colocan en orden inverso: deben ir seguidos.
        string[] derecha = { "ayudaToolStripMenuItem", "toolStripSeparator2", "cambiarTemaRapidoToolStripMenuItem", configuracion };
        int inicio = barra.IndexOf(derecha[0]);
        Assert.True(inicio >= 0, "La barra de menús no contiene Ayuda.");
        Assert.Equal(derecha, barra.Skip(inicio).Take(derecha.Length));
        foreach (string item in derecha)
            Assert.Equal("ToolStripItemAlignment.Right", disenador.Control(item).Propiedad("Alignment"));
        var opcion = disenador.Control(configuracion);
        Assert.Equal("configuracionAvanzadaToolStripMenuItem_Click", opcion.Evento("Click"));
        Assert.Equal("Keys.Control | Keys.Oemcomma", opcion.Propiedad("ShortcutKeys"));
        Assert.Contains("engranaje Configurar AOUpdate", File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manual.txt")));
    }

    [Fact]
    public void ManualContieneLasSeccionesDeUsoYSobreSeguridad()
    {
        string texto = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manual.txt"));
        Assert.Equal(10, texto.Split('\n').Count(l => l.StartsWith("# ", StringComparison.Ordinal)));
        foreach (string tema in new[] { "GitHub Actions", "Borrar logs", "Bitbucket", "Jira", "GitLab", "Analizador de código", "DPAPI", "Gestor de iconos" })
            Assert.Contains(tema, texto);
    }

    [Fact]
    public void MenuAyudaContieneManualEditableConEvento()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.Equal("manualToolStripMenuItem", disenador.Control("ayudaToolStripMenuItem").Elementos.FirstOrDefault());
        var manual = disenador.Control("manualToolStripMenuItem");
        Assert.Equal("Manual", manual.Propiedad("Text"));
        Assert.Equal("manualToolStripMenuItem_Click", manual.Evento("Click"));
    }

    [Fact]
    public void ManualTieneIconoDeVentanaYBotonCerrarPersonalizables()
    {
        var ventana = Assert.Single(DestinosIconos.Ventanas, v => v.Tipo == "FrmManual");
        Assert.Equal("IconoAcercaDeVentana", ventana.Recurso);
        var boton = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmManual" && b.Control == "btnCerrar");
        Assert.Equal("IconoBtnCerrar", boton.IconoPredeterminado);
        string carpeta = Path.Combine(AppContext.BaseDirectory, "IconFixtures");
        static byte[] Leer(string ruta, string clave) => Convert.FromBase64String(XDocument.Load(ruta).Root!.Elements("data").Single(d => (string?)d.Attribute("name") == clave).Element("value")!.Value);
        Assert.Equal(Leer(Path.Combine(carpeta, "Resources.xml"), "IconoAcercaDeVentana"), Leer(Path.Combine(carpeta, "Forms", "FrmManual.xml"), "$this.Icon"));
    }
}
