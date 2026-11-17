using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitGraphParserTests
{
    [Theory]
    [InlineData("* a1b2c3d\t2026-11-16\tCarmelo\tNuevo commit", "a1b2c3d")]
    [InlineData("| *   A1B2C3D4\t2026-11-16\tAutor\tMerge", "A1B2C3D4")]
    [InlineData("|/ * abc123def456\t2026-11-16\tAutor\tOtro", "abc123def456")]
    [InlineData("* abc1234\t2026-11-16\tAutor\tMensaje", "abc1234")]
    [InlineData("|\\", null)]
    [InlineData("| * commit sin sha", null)]
    [InlineData("texto suelto", null)]
    [InlineData("", null)]
    public void ObtenerSha_LeeSoloFilasCommit(string linea, string? esperado)
        => Assert.Equal(esperado, GitGraphParser.ObtenerSha(linea));

    [Fact]
    public void ContarCommits_NoCuentaLineasDeConexion()
    {
        var salida = "* a1b2c3d\tFecha\tAutor\tUno\n|\\\n| * b1c2d3e\tFecha\tAutor\tDos\n|/\n";
        Assert.Equal(2, GitGraphParser.ContarCommits(salida));
    }

    [Fact]
    public void SepararLineas_ConservaLasLineasDeMergeYEliminaVacios()
    {
        var lineas = GitGraphParser.SepararLineas("* a1b2c3d\tA\r\n|\\\r\n\r\n");
        Assert.Equal(2, lineas.Count);
        Assert.Equal("|\\", lineas[1]);
    }
}
