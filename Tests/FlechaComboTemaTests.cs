using Xunit;

namespace AOUpdate.Tests;

// Issue #49: en tema oscuro los desplegables editables (DropDown) deben llevar la misma flecha
// que los no editables, no la nativa de Windows. Antes solo se exceptuaba cmbRamaPorDefecto por nombre.
public sealed class FlechaComboTemaTests
{
    private static string Fuente() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "TemaControlesOscuro.txt"));

    [Fact]
    public void PintaLaFlechaEnDesplegablesEditablesYNoEditables()
    {
        var fuente = Fuente();
        Assert.Contains("control is ComboBox combo && combo.DropDownStyle != ComboBoxStyle.Simple", fuente);
        Assert.DoesNotContain("combo.Name == \"cmbRamaPorDefecto\"", fuente);
    }

    [Fact]
    public void EditorDeReleasesUsaDesplegablesEditablesParaTagYDestino()
    {
        var disenador = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmGitHubReleaseEditor.Designer.txt"));
        Assert.Contains("txtTag = new ComboBox();", disenador);
        Assert.Contains("txtDestino = new ComboBox();", disenador);
    }
}
