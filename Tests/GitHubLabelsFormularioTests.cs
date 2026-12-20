using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitHubLabelsFormularioTests
{
    [Fact]
    public void MenuEtiquetasEstaEnHerramientasConEvento()
    {
        var disenador = Disenador.Cargar("FrmAOgodot");
        Assert.Contains("gestionarLabelsToolStripMenuItem", disenador.Control("herramientasToolStripMenuItem").Elementos);
        Assert.Equal("gestionarLabelsToolStripMenuItem_Click", disenador.Control("gestionarLabelsToolStripMenuItem").Evento("Click"));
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
        Assert.Contains("GitHubLabelsModificacion.Validar(actuales, original, nueva)", fuente);
        Assert.Contains("await servicio.EliminarAsync(repo, token, original.Nombre, ct)", fuente);
        Assert.Contains("await servicio.EditarAsync(repo, token, original.Nombre", fuente);
        Assert.Contains("Escritura aceptada, pero no se pudo recargar", fuente);
        Assert.Contains("ventana.AcceptButton = cancelar", fuente);
    }
    private static readonly GitHubRepositoryLabels.Etiqueta Bug = new("bug", "d73a4a", "Algo falla");
    private static readonly GitHubRepositoryLabels.Etiqueta Docs = new("docs", "0075ca", "");

    [Fact]
    public void ModificarEtiquetaVigenteEsValido()
    {
        var actuales = new[] { Bug, Docs };
        Assert.Null(GitHubLabelsModificacion.Validar(actuales, Bug, Bug with { Color = "ffffff" }));
        Assert.Null(GitHubLabelsModificacion.Validar(actuales, Bug, null));
    }

    [Fact]
    public void EtiquetaCambiadaOBorradaTrasLaConsultaSeRechaza()
    {
        Assert.Contains("cambió", GitHubLabelsModificacion.Validar(new[] { Docs }, Bug, null));
        Assert.Contains("cambió", GitHubLabelsModificacion.Validar(new[] { Bug with { Descripcion = "otra" } }, Bug, null));
    }

    [Theory]
    [InlineData("DOCS")]
    [InlineData("docs")]
    public void RenombrarSobreOtraEtiquetaSeRechazaSinDistinguirMayusculas(string nombre)
        => Assert.Contains("Ya existe", GitHubLabelsModificacion.Validar(new[] { Bug, Docs }, Bug, Bug with { Nombre = nombre }));

    [Fact]
    public void MantenerElNombreActualNoCuentaComoDuplicado()
        => Assert.Null(GitHubLabelsModificacion.Validar(new[] { Bug, Docs }, Bug, Bug with { Nombre = "BUG" }));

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
        Assert.Contains("PoliticaColumnas.Relleno(AnchoContenido(colDescripcion)", fuente);
        Assert.Contains("Mostrar(datos);", fuente);
    }
}
