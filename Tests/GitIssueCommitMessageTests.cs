using System;
using AOUpdate.Core;
using Xunit;

public class GitIssueCommitMessageTests
{
    [Fact] public void SinIncidenciaPreservaMensaje() => Assert.Equal("Arreglo", GitIssueCommitMessage.Crear(" Arreglo ", "", false));
    [Theory]
    [InlineData("29", "Refs #29")]
    [InlineData("#29", "Refs #29")]
    public void VincularSinCerrar(string numero, string referencia) => Assert.Equal("Arreglo\n\n" + referencia, GitIssueCommitMessage.Crear("Arreglo", numero, false));
    [Fact] public void SolicitarCierre() => Assert.Equal("Arreglo\n\nFixes #29", GitIssueCommitMessage.Crear("Arreglo", "#29", true));
    [Fact] public void NoRepetirReferencia() => Assert.Equal("Arreglo #29", GitIssueCommitMessage.Crear("Arreglo #29", "29", false));
    [Fact] public void NoRepetirCierre() => Assert.Equal("Fixes #29", GitIssueCommitMessage.Crear("Fixes #29", "29", true));
    [Fact] public void ReferenciaSimpleNoImpideCierre() => Assert.Equal("Refs #29\n\nFixes #29", GitIssueCommitMessage.Crear("Refs #29", "29", true));
    [Theory]
    [InlineData("0")]
    [InlineData("-2")]
    [InlineData("29 30")]
    [InlineData("abc")]
    [InlineData("#9999999999999")]
    public void RechazarNumeroIncorrecto(string numero) => Assert.Throws<ArgumentException>(() => GitIssueCommitMessage.Crear("Arreglo", numero, false));
    [Fact] public void CierreSinNumeroNoPermitido() => Assert.Throws<ArgumentException>(() => GitIssueCommitMessage.Crear("Arreglo", "", true));
    [Fact] public void MensajeVacioNoPermitido() => Assert.Throws<ArgumentException>(() => GitIssueCommitMessage.Crear(" ", "29", false));
    [Theory]
    [InlineData("Título\n\nDescripción")]
    [InlineData("Título\r\n\r\nDescripción")]
    [InlineData("Título\r\rDescripción")]
    [InlineData("Título\r\n\nDescripción")]
    public void SaltosDeLineaSeConservanEnEditorYGit(string mensaje)
    {
        Assert.Equal("Título\r\n\r\nDescripción", GitIssueCommitMessage.ParaEditorWindows(mensaje));
        Assert.Equal("Título\n\nDescripción", GitIssueCommitMessage.Crear(mensaje, "", false));
    }

    [Fact]
    public void DescripcionConReferenciasGitHubYJira()
    {
        var mensaje = GitIssueCommitMessage.Crear("Título\r\n\r\n- Cambio uno\r\n- Cambio dos", "43", true);
        Assert.Equal("Título\n\n- Cambio uno\n- Cambio dos\n\nFixes #43\n\nRefs PROY-123",
            JiraIssueCommitMessage.Crear(mensaje, "PROY-123"));
    }

    [Fact]
    public void DisenadorCommitNoTieneEnvioAutomatico()
    {
        string fuente = System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,
            "ButtonFixtures", "FrmMensajeCommit.Designer.txt"));
        Assert.Contains("txtMensaje.Multiline = true;", fuente);
        Assert.Contains("txtMensaje.AcceptsReturn = true;", fuente);
        Assert.Contains("btnSubir.DialogResult = DialogResult.None;", fuente);
        Assert.DoesNotContain("AcceptButton = btnSubir;", fuente);
        Assert.Contains("txtMensaje = new TextBoxMensajeCommit();", fuente);
    }
}
