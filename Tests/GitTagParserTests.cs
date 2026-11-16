using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitTagParserTests
{
    [Theory]
    [InlineData("v1.0.4", true)]
    [InlineData("release/1.0", true)]
    [InlineData("", false)]
    [InlineData("-m", false)]
    [InlineData("../foo", false)]
    [InlineData("a..b", false)]
    [InlineData("a b", false)]
    [InlineData("tag.lock", false)]
    public void NombreValido(string nombre, bool esperado) => Assert.Equal(esperado, GitTagParser.NombreValido(nombre));
    [Fact] public void LeerTags_IgnoraVaciosYDuplicados()
    {
        var tags = GitTagParser.LeerTags("v1.0.3\nv1.0.4\nv1.0.3\n");
        Assert.Equal(2, tags.Count);
    }
    [Fact] public void LeerRemotos_LeeSoloReferenciasTags()
    {
        var tags = GitTagParser.LeerReferenciasRemotas("abc123\trefs/tags/v1.0.3\nabc456\trefs/heads/main\n");
        Assert.Contains("v1.0.3", tags);
        Assert.Single(tags);
    }
}
