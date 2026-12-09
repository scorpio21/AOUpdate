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
    [Fact]
    public void LeerTagsConCommit_ResuelveLigeroYAnotado()
    {
        string commit = new string('a', 40), objeto = new string('b', 40);
        var tags = GitTagParser.LeerTagsConCommit($"ligero\tcommit\t{commit}\t\t\r\nanotado\ttag\t{objeto}\tcommit\t{commit}\n");
        Assert.Equal(2, tags.Count);
        Assert.All(tags, tag => Assert.Equal(commit, tag.ShaCommit));
        Assert.All(tags, tag => Assert.False(tag.ResolverAnidado));
    }

    [Fact]
    public void LeerTagsConCommit_DistingueAnidadoYNoCommit()
    {
        string objeto = new string('b', 40);
        var tags = GitTagParser.LeerTagsConCommit($"anidado\ttag\t{objeto}\ttag\t{objeto}\nblob\tblob\t{objeto}\t\t\n");
        Assert.True(tags[0].ResolverAnidado);
        Assert.Empty(tags[0].ShaCommit);
        Assert.False(tags[1].ResolverAnidado);
        Assert.Empty(tags[1].ShaCommit);
    }

    [Fact]
    public void LeerTagsConCommit_AdmiteSha256YDescartaShaInvalido()
    {
        string sha = new string('c', 64);
        var tags = GitTagParser.LeerTagsConCommit($"valido\tcommit\t{sha}\t\t\nvalido\tcommit\t{sha}\t\t\ninvalido\tcommit\tabc\t\t\nmalformado\n");
        Assert.Equal(2, tags.Count);
        Assert.Equal(sha, tags[0].ShaCommit);
        Assert.Empty(tags[1].ShaCommit);
    }
}
