using Xunit;

namespace AOUpdate.Tests;

public class RevisionDialogosTests
{
    private static string Fuente(string nombre) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", nombre + ".txt"));

    [Fact]
    public void ConfirmacionEsPreviaAlEnvioYCancelarEsPredeterminado()
    {
        var fuente = Fuente("FrmPublicarRevision");
        Assert.Contains("if (!ConfirmarPublicacion(mensaje)) return;", fuente);
        Assert.Contains("ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;", fuente);
        Assert.Contains("ReviewNavigation.Mostrar(this, ventana) == DialogResult.Yes", fuente);
        Assert.True(fuente.IndexOf("if (!ConfirmarPublicacion(mensaje)) return;", StringComparison.Ordinal) < fuente.IndexOf("await ReviewWriteApi.PublicarAsync", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("FrmDetalleRevision", "lblEstado")]
    [InlineData("FrmPublicarRevision", "lblInformacion")]
    public void EstadoEnFilaPropiaYTemasComunes(string formulario, string estado)
    {
        var fuente = Fuente(formulario);
        Assert.Contains("TemaConfiguracion.Aplicar(this, oscuro)", fuente);
        Assert.Contains("TemaControlesOscuro.Aplicar(this, oscuro)", fuente);
        Assert.Contains("filaBotones.Controls.Remove(" + estado + ")", fuente);
        Assert.Contains("TextFormatFlags.WordBreak", fuente);
    }
}
