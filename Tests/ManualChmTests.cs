using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class ManualChmTests
{
    [Fact]
    public void FormulariosAbrenCapitulosContextuales()
    {
        Assert.Equal("index.htm", ManualChmTemas.ParaFormulario("FrmAOgodot"));
        Assert.Equal("cap02.htm", ManualChmTemas.ParaFormulario("FrmMensajeCommit"));
        Assert.Equal("cap08.htm", ManualChmTemas.ParaFormulario("FrmAuditoria"));
        Assert.Equal("cap03.htm", ManualChmTemas.ParaFormulario("FrmTags"));
        Assert.Equal("cap04.htm", ManualChmTemas.ParaFormulario("FrmGitHubLabels"));
        Assert.Equal("cap05.htm", ManualChmTemas.ParaFormulario("FrmIssueGestion"));
        Assert.Equal("cap06.htm", ManualChmTemas.ParaFormulario("FrmGitHubActions"));
        Assert.Equal("cap07.htm", ManualChmTemas.ParaFormulario("FrmAnalizadorCodigo"));
        Assert.Equal("cap08.htm", ManualChmTemas.ParaFormulario("FrmGestorIconos"));
        Assert.Equal("cap09.htm", ManualChmTemas.ParaFormulario("FrmConfiguracion"));
        Assert.Equal("cap10.htm", ManualChmTemas.ParaFormulario("FrmErrorGit"));
    }

    [Fact]
    public void FormularioDesconocidoNoIntroduceRutasExternas()
    {
        Assert.Equal("index.htm", ManualChmTemas.ParaFormulario("../../archivo.htm"));
        Assert.Equal("index.htm", ManualChmTemas.ParaFormulario("https://example.org"));
    }

    [Fact]
    public void RecursosDistribuidosTienenCabecerasValidas()
    {
        string carpeta = Path.Combine(AppContext.BaseDirectory, "ManualFixture");
        Assert.Equal("ITSF", System.Text.Encoding.ASCII.GetString(File.ReadAllBytes(Path.Combine(carpeta, "AOUpdate.chm")), 0, 4));
        Assert.Equal(new byte[] { 0, 0, 1, 0 }, File.ReadAllBytes(Path.Combine(carpeta, "AOUpdate.ico"))[..4]);
        Assert.Equal("BM", System.Text.Encoding.ASCII.GetString(File.ReadAllBytes(Path.Combine(carpeta, "AOUpdateMenu.bmp")), 0, 2));
    }
    [Fact]
    public void DialogoComunTieneAyudaContextual()
    {
        Assert.Equal("cap10.htm", ManualChmTemas.ParaFormulario("FrmDialogoTematico"));
    }
}
