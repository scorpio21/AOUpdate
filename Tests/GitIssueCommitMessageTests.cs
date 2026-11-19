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
}
