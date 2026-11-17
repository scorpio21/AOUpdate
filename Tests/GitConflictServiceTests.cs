using System;
using System.IO;
using System.Text;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitConflictServiceTests
{
    [Fact] public void ParseConflicts_AdmiteEspaciosYUnicode()
    {
        var p = GitConflictService.ParseUnmergedPaths("src/un archivo.cs\0área/datos.txt\0");
        Assert.Equal(2, p.Count); Assert.Equal("área/datos.txt", p[1]);
    }
    [Fact] public void ParseConflicts_EliminaRepetidos() =>
        Assert.Single(GitConflictService.ParseUnmergedPaths("a\0a\0"));
    [Fact] public void ResolvePath_ProtegeContraEscape()
    {
        Assert.Throws<InvalidOperationException>(() => GitConflictService.ResolvePath(Path.GetTempPath(), "../externo.txt"));
    }
    [Fact] public void ResolvePath_NoPermiteAbsolutos() =>
        Assert.Throws<ArgumentException>(() => GitConflictService.ResolvePath(Path.GetTempPath(), Path.GetFullPath("file.txt")));
    [Fact] public void ResolvePath_ArchivoDentro()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "aoupdate-test"));
        Assert.Equal(Path.Combine(root, "archivo.txt"), GitConflictService.ResolvePath(root, "archivo.txt"));
    }
    [Fact] public void Hash_CambiaSiCambiaArchivo() =>
        Assert.NotEqual(GitConflictService.Hash(Encoding.UTF8.GetBytes("uno")), GitConflictService.Hash(Encoding.UTF8.GetBytes("dos")));
    [Fact] public void Marcadores_RequierenResolver()
    {
        Assert.True(GitConflictService.ContainsConflictMarkers(GitConflictService.MarkedMerge("A", "B")));
        Assert.False(GitConflictService.ContainsConflictMarkers("Versión resuelta"));
    }
    [Fact] public void DetectaBinarios() =>
        Assert.True(GitConflictService.LooksBinary(new byte[] { 1, 0, 2 }));
    [Fact] public void NoConfundeTextoConBinario() =>
        Assert.False(GitConflictService.LooksBinary(Encoding.UTF8.GetBytes("código")));
}
