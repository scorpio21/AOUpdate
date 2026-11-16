using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitStatusParserTests
{
    [Theory]
    [InlineData("0\t0", 0, 0)]
    [InlineData("3\t0\n", 3, 0)]
    [InlineData("0 4", 0, 4)]
    [InlineData("2\t5", 2, 5)]
    public void DivergenciaValida(string salida, int ahead, int behind)
    {
        Assert.True(GitStatusParser.TryParseAheadBehind(salida, out var a, out var b));
        Assert.Equal(ahead, a);
        Assert.Equal(behind, b);
    }

    [Theory]
    [InlineData("")]
    [InlineData("-1 0")]
    [InlineData("a b")]
    [InlineData("1 2 3")]
    [InlineData("0")]
    public void DivergenciaInvalida(string salida)
    {
        Assert.False(GitStatusParser.TryParseAheadBehind(salida, out _, out _));
    }

    [Fact]
    public void CuentaArchivosIncluyendoNoVersionados()
    {
        Assert.Equal(3, GitStatusParser.ContarArchivos(" M README.md\n?? prueba.txt\nA  nuevo.cs\n"));
    }

    [Fact]
    public void SinCambiosDevuelveCero() => Assert.Equal(0, GitStatusParser.ContarArchivos(""));

    [Fact]
    public void DescribeRamaSinDivergencia() => Assert.Equal("Al día", GitStatusParser.DescribirDivergencia(0, 0));

    [Fact]
    public void DescribeRamaDivergente() => Assert.Equal("↑2 ↓4", GitStatusParser.DescribirDivergencia(2, 4));
}
