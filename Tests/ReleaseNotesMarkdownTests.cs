using AOUpdate.Core;
using Xunit;
using System.Linq;

public class ReleaseNotesMarkdownTests
{
    [Fact] public void EmptyTextIsEmpty() => Assert.Empty(ReleaseNotesMarkdown.Parse(""));
    [Fact] public void HeadingLevelsAreDetected()
    {
        var lines = ReleaseNotesMarkdown.Parse("## v1.0.4\n### Mejoras");
        Assert.Equal(2, lines[0].HeadingLevel);
        Assert.Equal(3, lines[1].HeadingLevel);
    }
    [Fact] public void BulletsLoseMarkdownMarker()
    {
        var line = ReleaseNotesMarkdown.Parse("- Plugin seguro")[0];
        Assert.True(line.IsBullet);
        Assert.Equal("Plugin seguro", line.Parts[0].Text);
    }
    [Fact] public void InlineCodeIsRecognized()
    {
        var parts = ReleaseNotesMarkdown.Parse("Usa `copiar_texto` ahora")[0].Parts;
        Assert.Contains(parts, p => p.Code && p.Text == "copiar_texto");
    }
    [Fact] public void BoldIsRecognized()
    {
        var parts = ReleaseNotesMarkdown.Parse("Esto es **importante**")[0].Parts;
        Assert.Contains(parts, p => p.Bold && p.Text == "importante");
    }
    [Fact] public void WindowsNewlinesAreSupported() => Assert.Equal(2, ReleaseNotesMarkdown.Parse("uno\r\ndos").Count);
    [Fact] public void NumberedListIsPreserved()
    {
        var parts = ReleaseNotesMarkdown.Parse("1. Primera tarea")[0].Parts;
        Assert.Equal("1. Primera tarea", string.Concat(parts.Select(p => p.Text)));
    }
    [Fact] public void CodeFenceMarkupIsHidden()
    {
        var lines = ReleaseNotesMarkdown.Parse("```json\n{ }\n```");
        Assert.Single(lines);
        Assert.True(lines[0].Parts[0].Code);
    }
    [Fact] public void LinksRenderReadableText()
    {
        var line = ReleaseNotesMarkdown.Parse("[Git](https://git-scm.com/docs)")[0];
        Assert.Equal("Git (https://git-scm.com/docs)", line.Parts[0].Text);
    }
}
