using System.Xml.Linq;
using Xunit;

namespace AOUpdate.Tests;

public class RecursosDisenadorTests
{
    private static XElement Proyecto() => XElement.Load(Path.Combine(AppContext.BaseDirectory, "AOUpdate.ProjectFixture.xml"));

    [Fact]
    public void ExcluyeRecursosAccidentalesDeClasesParcialesSinExcluirRecursoPrincipal()
    {
        var proyecto = Proyecto();
        Assert.Contains(proyecto.Descendants("EmbeddedResource"), r =>
            (string?)r.Attribute("Remove") == @"Forms\FrmAOgodot\**\*.resx");
        var principal = Assert.Single(proyecto.Descendants("EmbeddedResource"), r =>
            (string?)r.Attribute("Update") == @"Forms\FrmAOgodot.resx");
        Assert.Equal("FrmAOgodot.cs", (string?)principal.Element("DependentUpon"));
        Assert.Contains(proyecto.Descendants("Compile"), c =>
            (string?)c.Attribute("Update") == @"Forms\FrmAOgodot\*.cs" &&
            (string?)c.Element("SubType") == "Code");
        Assert.DoesNotContain(proyecto.Descendants("EmbeddedResource"), r =>
            (string?)r.Attribute("Remove") == @"Forms\**\*.resx");
    }

    [Fact]
    public void FormulariosConRecursosFaltantesTienenAsociacionYFixture()
    {
        var proyecto = Proyecto();
        foreach (var nombre in new[] { "FrmGitHubActions", "FrmGitHubActionsPreview", "FrmPrimerCommitProyecto", "FrmPublicarProyecto" })
        {
            var recurso = Assert.Single(proyecto.Descendants("EmbeddedResource"), r =>
                (string?)r.Attribute("Update") == $@"Forms\{nombre}.resx");
            Assert.Equal(nombre + ".cs", (string?)recurso.Element("DependentUpon"));
            Assert.Equal("Designer", (string?)recurso.Element("SubType"));
            var fixture = XElement.Load(Path.Combine(AppContext.BaseDirectory, "IconFixtures", "Forms", nombre + ".xml"));
            Assert.Equal("root", fixture.Name.LocalName);
            Assert.Empty(fixture.Elements("data"));
        }
    }
}
