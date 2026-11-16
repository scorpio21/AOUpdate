using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitStashParserTests
{
    [Fact] public void SinSalida_DevuelveListaVacia() => Assert.Empty(GitStashParser.Parse(""));
    [Fact] public void LineaValida_ExtraeReferenciaYDescripcion()
    {
        var stash = Assert.Single(GitStashParser.Parse("stash@{0}\tOn main: cambios locales\n"));
        Assert.Equal("stash@{0}", stash.Reference);
        Assert.Equal("On main: cambios locales", stash.Description);
    }
    [Fact] public void VariasLineas_ConservaOrden()
    {
        var items = GitStashParser.Parse("stash@{0}\tuno\r\nstash@{1}\tdos\n");
        Assert.Equal(2, items.Count);
        Assert.Equal("stash@{1}", items[1].Reference);
    }
    [Theory]
    [InlineData("stash@{0}", true)]
    [InlineData("stash@{12}", true)]
    [InlineData("stash@{-1}", false)]
    [InlineData("HEAD", false)]
    [InlineData("stash@{0}; rm -rf .", false)]
    public void ValidarReferencia_RestringeIndice(string value, bool esperado)
        => Assert.Equal(esperado, GitStashParser.IsValidReference(value));
    [Fact] public void LineaMalformada_SeOmite()
        => Assert.Empty(GitStashParser.Parse("no-es-un-stash\tmal\nstash@{0} sin tabulador"));
}
