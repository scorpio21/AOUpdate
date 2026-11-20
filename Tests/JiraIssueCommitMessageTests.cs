using System;
using AOUpdate.Core;
using Xunit;

public class JiraIssueCommitMessageTests
{
    [Fact] public void SinClaveNoModificaMensaje() =>
        Assert.Equal("Arreglo", JiraIssueCommitMessage.Crear(" Arreglo ", ""));

    [Fact] public void AñadeReferencia() =>
        Assert.Equal("Arreglo\n\nRefs PROY-123", JiraIssueCommitMessage.Crear("Arreglo", "PROY-123"));

    [Fact] public void NormalizaMinusculas() =>
        Assert.Equal("Arreglo\n\nRefs PROY-123", JiraIssueCommitMessage.Crear("Arreglo", " proy-123 "));

    [Fact] public void NoDuplicaClaveExistente() =>
        Assert.Equal("Arreglo PROY-123", JiraIssueCommitMessage.Crear("Arreglo PROY-123", "PROY-123"));

    [Fact] public void NoDuplicaClaveEnMinusculas() =>
        Assert.Equal("Arreglo proy-123", JiraIssueCommitMessage.Crear("Arreglo proy-123", "PROY-123"));

    [Fact] public void ClaveParcialNoCuentaComoCoincidencia() =>
        Assert.Equal("Arreglo PROY-1234\n\nRefs PROY-123", JiraIssueCommitMessage.Crear("Arreglo PROY-1234", "PROY-123"));

    [Theory]
    [InlineData("29")]
    [InlineData("PROY-")]
    [InlineData("-123")]
    [InlineData("PROY-0")]
    [InlineData("PROY-123 otra")]
    [InlineData("P-123")]
    public void RechazaClavesInvalidas(string clave) =>
        Assert.Throws<ArgumentException>(() => JiraIssueCommitMessage.Crear("Arreglo", clave));

    [Fact] public void RechazaMensajeVacio() =>
        Assert.Throws<ArgumentException>(() => JiraIssueCommitMessage.Crear(" ", "PROY-123"));

    [Fact] public void CompatibleConGitHub() =>
        Assert.Equal("Arreglo\n\nRefs #29\n\nRefs PROY-123",
            JiraIssueCommitMessage.Crear(GitIssueCommitMessage.Crear("Arreglo", "29", false), "PROY-123"));

    [Fact] public void PreservaCierreDeGitHub() =>
        Assert.Equal("Arreglo\n\nFixes #29\n\nRefs PROY-123",
            JiraIssueCommitMessage.Crear(GitIssueCommitMessage.Crear("Arreglo", "29", true), "PROY-123"));
}
