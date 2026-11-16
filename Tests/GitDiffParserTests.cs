using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitDiffParserTests
{
    [Fact]
    public void ParsesModifiedAndUntracked()
    {
        var files = GitDiffService.ParseStatus(" M src/uno.cs\0?? nueva carpeta/otro.txt\0");
        Assert.Equal(2, files.Count);
        Assert.Equal("src/uno.cs", files[0].Path);
        Assert.Equal(" M", files[0].Status);
        Assert.True(files[1].IsUntracked);
    }

    [Fact]
    public void HandlesRenamedFileWithoutDuplicatingOldName()
    {
        var files = GitDiffService.ParseStatus("R  nuevo.txt\0viejo.txt\0 M actual.txt\0");
        Assert.Equal(2, files.Count);
        Assert.Equal("nuevo.txt", files[0].Path);
        Assert.Equal("actual.txt", files[1].Path);
    }

    [Fact]
    public void HandlesEmptyStatus()
    {
        Assert.Empty(GitDiffService.ParseStatus(""));
    }
}
