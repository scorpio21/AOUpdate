using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitVisualGraphTests
{
    private const string A = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string B = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";
    private const string C = "cccccccccccccccccccccccccccccccccccccccc";

    [Fact]
    public void Parsear_LeePadresYReferencias()
    {
        var graph = GitVisualGraph.Parsear($"{A}\u001F{B} {C}\u001F2026-11-16\u001FAutor\u001FMerge\u001F(HEAD -> main)\n{B}\u001F\u001F2026-11-15\u001FAutor\u001FBase\u001F");
        Assert.Equal(2, graph.Count);
        Assert.Equal(2, graph[0].Parents.Count);
        Assert.Equal("Merge", graph[0].Asunto);
        Assert.Equal("(HEAD -> main)", graph[0].Referencias);
    }
    [Fact]
    public void Parsear_IgnoraLineasInvalidas()
    {
        Assert.Empty(GitVisualGraph.Parsear("sin cabeceras\n"));
        Assert.False(GitVisualGraph.EsSha("1234"));
        Assert.True(GitVisualGraph.EsSha(A));
    }
    [Fact]
    public void AsignarCarriles_ConservaRelacionesEnMerge()
    {
        var lista = GitVisualGraph.Parsear($"{A}\u001F{B} {C}\u001F2026-11-16\u001FA\u001FMerge\u001F\n{B}\u001F\u001F2026-11-15\u001FA\u001FB\u001F\n{C}\u001F\u001F2026-11-14\u001FA\u001FC\u001F");
        Assert.Equal(3, lista.Count);
        Assert.True(lista[0].Lane >= 0);
        Assert.NotEqual(lista[1].Lane, lista[2].Lane);
    }
}