using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class ManualUsuarioTests
{
    [Fact]
    public void GitHubActionsEstaSoloEnHerramientasYManualActualizado()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmAOgodot.Designer.txt"));
        string git = Assert.Single(fuente.Split('\n'), l => l.TrimStart().StartsWith("gitToolStripMenuItem.DropDownItems.AddRange(", StringComparison.Ordinal));
        string herramientas = Assert.Single(fuente.Split('\n'), l => l.TrimStart().StartsWith("herramientasToolStripMenuItem.DropDownItems.AddRange(", StringComparison.Ordinal));
        Assert.DoesNotContain("gestionarActionsToolStripMenuItem", git);
        Assert.Contains("gestionarActionsToolStripMenuItem", herramientas);
        Assert.Contains("gestionarActionsToolStripMenuItem.Click += gestionarActionsToolStripMenuItem_Click;", fuente);
        Assert.Contains("Herramientas > GitHub — Actions", File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manual.txt")));
    }

    [Fact]
    public void ConfiguracionYTemaYAyudaEnBarraDerechaSinDuplicado()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmAOgodot.Designer.txt"));
        const string configuracion = "comfiguraciònAvanzadaToolStripMenuItem";
        string barra = Assert.Single(fuente.Split('\n'), l => l.TrimStart().StartsWith("menuStrip1.Items.AddRange(", StringComparison.Ordinal));
        string herramientas = Assert.Single(fuente.Split('\n'), l => l.TrimStart().StartsWith("herramientasToolStripMenuItem.DropDownItems.AddRange(", StringComparison.Ordinal));
        Assert.DoesNotContain(configuracion, herramientas);
        // En ToolStrip, los elementos alineados a la derecha se colocan en orden inverso.
        Assert.Contains("ayudaToolStripMenuItem, toolStripSeparator2, cambiarTemaRapidoToolStripMenuItem, " + configuracion, barra);
        foreach (string item in new[] { configuracion, "cambiarTemaRapidoToolStripMenuItem", "ayudaToolStripMenuItem", "toolStripSeparator2" })
            Assert.Contains(item + ".Alignment = ToolStripItemAlignment.Right;", fuente);
        Assert.Contains(configuracion + ".Click += configuracionAvanzadaToolStripMenuItem_Click;", fuente);
        Assert.Contains(configuracion + ".ShortcutKeys = Keys.Control | Keys.Oemcomma;", fuente);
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
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmAOgodot.Designer.txt"));
        Assert.Contains("ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manualToolStripMenuItem,", fuente);
        Assert.Contains("manualToolStripMenuItem.Text = \"Manual\";", fuente);
        Assert.Contains("manualToolStripMenuItem.Click += manualToolStripMenuItem_Click;", fuente);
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
