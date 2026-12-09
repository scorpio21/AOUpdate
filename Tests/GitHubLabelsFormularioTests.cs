using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitHubLabelsFormularioTests
{
    [Fact]
    public void MenuEtiquetasEstaEnHerramientasConEvento()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmAOgodot.Designer.txt"));
        string herramientas = Assert.Single(fuente.Split('\n'), l => l.TrimStart().StartsWith("herramientasToolStripMenuItem.DropDownItems.AddRange(", StringComparison.Ordinal));
        Assert.Contains("gestionarLabelsToolStripMenuItem", herramientas);
        Assert.Contains("gestionarLabelsToolStripMenuItem.Click += gestionarLabelsToolStripMenuItem_Click;", fuente);
        Assert.Contains("Herramientas > GitHub — Etiquetas", File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Manual.txt")));
    }

    [Fact]
    public void FormularioTieneRecursosYBotonesPersonalizables()
    {
        var proyecto = XElement.Load(Path.Combine(AppContext.BaseDirectory, "AOUpdate.ProjectFixture.xml"));
        var recurso = Assert.Single(proyecto.Descendants("EmbeddedResource"), r => (string?)r.Attribute("Update") == @"Forms\FrmGitHubLabels.resx");
        Assert.Equal("FrmGitHubLabels.cs", (string?)recurso.Element("DependentUpon"));
        Assert.Equal("root", XElement.Load(Path.Combine(AppContext.BaseDirectory, "IconFixtures", "Forms", "FrmGitHubLabels.xml")).Name.LocalName);
        Assert.Contains(DestinosIconos.Ventanas, v => v.Tipo == "FrmGitHubLabels");
        Assert.Equal(11, DestinosIconos.BotonesSecundarios.Count(b => b.Tipo == "FrmGitHubLabels"));
    }
    [Fact]
    public void ModificacionExigeInventarioVigenteYRecarga()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmGitHubLabels.txt"));
        Assert.Contains("if (!actuales.Contains(original))", fuente);
        Assert.Contains("await servicio.EliminarAsync(repo, token, original.Nombre, ct)", fuente);
        Assert.Contains("await servicio.EditarAsync(repo, token, original.Nombre", fuente);
        Assert.Contains("Escritura aceptada, pero no se pudo recargar", fuente);
        Assert.Contains("ventana.AcceptButton = cancelar", fuente);
    }
    [Fact]
    public void ListadoUsaRejillaTematicaYAyudaDeCeldas()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmGitHubLabels.txt"));
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(lista, oscuro)", fuente);
        Assert.Contains("ayuda.SetToolTipCeldasRecortadas(lista)", fuente);
        Assert.Contains("lista.SmallImageList.ImageSize.Width", fuente);
        string ayuda = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "AyudaEmergente.txt"));
        Assert.Contains("ancho += lista.SmallImageList.ImageSize.Width", ayuda);
    }

    [Fact]
    public void ColumnasSeAjustanTrasCargarCrearYRedimensionar()
    {
        string fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmGitHubLabels.txt"));
        Assert.Contains("finally { lista.EndUpdate(); }\n        AjustarColumnas();", fuente.ReplaceLineEndings("\n"));
        Assert.Contains("lista.Sort();\n        AjustarColumnas();", fuente.ReplaceLineEndings("\n"));
        Assert.Contains("lista.SizeChanged += (_, _) => AjustarDescripcion();", fuente);
        Assert.Contains("Math.Max(AnchoContenido(colDescripcion), restante)", fuente);
        Assert.Contains("Mostrar(datos);", fuente);
    }
}
