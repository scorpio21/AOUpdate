using Xunit;

namespace AOUpdate.Tests;

public class DialogosTematicosTests
{
    private static string Fuente(string nombre) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ColumnFixtures", nombre + ".txt"));

    [Theory]
    [InlineData("FrmMensajeCommit", "Confirmar commit y push")]
    [InlineData("FrmMensajeCommit", "Revisar credencial")]
    [InlineData("FrmMensajeCommit", "Caducidad próxima del token GitHub")]
    [InlineData("FrmIssueGestion", "Confirmar cambio de estado")]
    public void ConfirmacionesUsanDialogoTematico(string formulario, string titulo)
    {
        Assert.Contains("FrmConfirmacionJira.Confirmar(this, \"" + titulo + "\"", Fuente(formulario));
    }

    [Fact]
    public void ConfirmacionTienePropietarioYCancelarPredeterminado()
    {
        var fuente = Fuente("FrmConfirmacionJira");
        Assert.Contains("dialogo.StartPosition = FormStartPosition.CenterParent;", fuente);
        Assert.Contains("dialogo.ShowDialog(propietario) == DialogResult.Yes", fuente);
        Assert.Contains("AcceptButton = btnCancelar;", fuente);
        Assert.Contains("ActiveControl = btnCancelar;", fuente);
    }

    [Fact]
    public void EditorReutilizaConfirmacionComun()
    {
        Assert.Contains("FrmConfirmacionJira.Confirmar(this, titulo, pregunta, accion, oscuro)", Fuente("FrmIssueEditor"));
    }
    [Fact]
    public void FormulariosNoUtilizanMessageBoxNativo()
    {
        foreach (var archivo in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "ColumnFixtures"), "Frm*.txt"))
            Assert.DoesNotContain("MessageBox.Show(", File.ReadAllText(archivo));
    }

    [Fact]
    public void DialogoComunConservaResultadosYSeleccionSegura()
    {
        var fuente = Fuente("FrmDialogoTematico");
        Assert.Contains("DialogResult.OK : DialogResult.Yes", fuente);
        Assert.Contains("botones == MessageBoxButtons.YesNo ? btnNo : btnCancelar", fuente);
        Assert.Contains("AcceptButton = seguro;", fuente);
        Assert.Contains("CancelButton = seguro;", fuente);
        Assert.Contains("ShowDialog(propietario)", fuente);
    }

    [Fact]
    public void DialogoComunTieneControlesEditablesYTextoDesplazable()
    {
        var fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmDialogoTematico.Designer.txt"));
        Assert.Contains("txtMensaje.Multiline = true;", fuente);
        Assert.Contains("txtMensaje.ReadOnly = true;", fuente);
        Assert.Contains("txtMensaje.ScrollBars = ScrollBars.Vertical;", fuente);
        Assert.Contains("btnNo.DialogResult = DialogResult.No;", fuente);
        Assert.Contains("btnCancelar.DialogResult = DialogResult.Cancel;", fuente);
        Assert.Contains("StartPosition = FormStartPosition.CenterParent;", fuente);
    }
    [Fact]
    public void CierreDelDialogoNoConfirmaPreguntas()
    {
        var fuente = Fuente("FrmDialogoTematico");
        Assert.Contains("DialogResult is DialogResult.None or DialogResult.Cancel", fuente);
        Assert.Contains("botones == MessageBoxButtons.YesNo ? DialogResult.No : DialogResult.Cancel", fuente);
    }

    [Fact]
    public void DialogoComunDeclaraEscalaYBotonesPlanosEnDisenador()
    {
        var fuente = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmDialogoTematico.Designer.txt"));
        Assert.Contains("AutoScaleDimensions = new SizeF(7F, 15F);", fuente);
        foreach (var boton in new[] { "btnConfirmar", "btnNo", "btnCancelar" })
            Assert.Contains(boton + ".FlatStyle = FlatStyle.Flat;", fuente);
    }
}
