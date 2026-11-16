using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class GitOutputParserTests
{
    [Theory]
    [InlineData("0\t0", 0, 0)]
    [InlineData("4\t0", 4, 0)]
    [InlineData("0\t3", 0, 3)]
    [InlineData("2\t5\n", 2, 5)]
    [InlineData("12 34", 12, 34)]
    public void ParsesDivergence(string value, int expectedBehind, int expectedAhead)
    {
        bool ok = GitOutputParser.TryParseDivergence(value, out int behind, out int ahead);
        Assert.True(ok);
        Assert.Equal(expectedBehind, behind);
        Assert.Equal(expectedAhead, ahead);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("error")]
    [InlineData("3")]
    [InlineData("1 2 3")]
    [InlineData("-1 2")]
    [InlineData("1 x")]
    [InlineData("9999999999999999999999 0")]
    public void RejectsInvalidDivergence(string value)
    {
        Assert.False(GitOutputParser.TryParseDivergence(value, out _, out _));
    }

    [Fact]
    public void RejectsNullDivergence()
    {
        Assert.False(GitOutputParser.TryParseDivergence(null, out _, out _));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("\r\n", false)]
    [InlineData(" M archivo.cs\n", true)]
    [InlineData("?? nuevo.txt\n", true)]
    [InlineData("D  eliminado.txt\n", true)]
    public void IdentifiesLocalChanges(string? output, bool expected)
    {
        Assert.Equal(expected, GitOutputParser.HasLocalChanges(output));
    }
}
