using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    public sealed class ReleaseNotePart
    {
        public string Text { get; }
        public bool Bold { get; }
        public bool Code { get; }
        public ReleaseNotePart(string text, bool bold = false, bool code = false)
        {
            Text = text; Bold = bold; Code = code;
        }
    }

    public sealed class ReleaseNoteLine
    {
        public int HeadingLevel { get; }
        public bool IsBullet { get; }
        public IReadOnlyList<ReleaseNotePart> Parts { get; }
        public ReleaseNoteLine(int headingLevel, bool isBullet, IReadOnlyList<ReleaseNotePart> parts)
        {
            HeadingLevel = headingLevel; IsBullet = isBullet; Parts = parts;
        }
    }

    /// <summary>Subconjunto seguro de Markdown para notas de GitHub Releases, sin HTML ni ejecución.</summary>
    public static class ReleaseNotesMarkdown
    {
        private static readonly Regex Heading = new Regex(@"^\s{0,3}(#{1,6})\s+(.+?)\s*#*\s*$", RegexOptions.Compiled);
        private static readonly Regex Bullet = new Regex(@"^\s*[-*+]\s+(.+)$", RegexOptions.Compiled);
        private static readonly Regex Numbered = new Regex(@"^\s*(\d+)[.)]\s+(.+)$", RegexOptions.Compiled);
        private static readonly Regex Inline = new Regex(@"(`[^`\r\n]+`|\*\*[^*\r\n]+\*\*|\[[^\]\r\n]+\]\(https?://[^)\s]+\))", RegexOptions.Compiled);
        private static readonly Regex Link = new Regex(@"^\[([^\]]+)\]\((https?://[^)\s]+)\)$", RegexOptions.Compiled);

        public static IReadOnlyList<ReleaseNoteLine> Parse(string markdown)
        {
            var result = new List<ReleaseNoteLine>();
            if (string.IsNullOrEmpty(markdown)) return result;
            bool fencedCode = false;
            foreach (var raw in markdown.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
                {
                    fencedCode = !fencedCode;
                    continue;
                }
                if (fencedCode)
                {
                    result.Add(new ReleaseNoteLine(0, false, new[] { new ReleaseNotePart(line, code: true) }));
                    continue;
                }
                var heading = Heading.Match(line);
                if (heading.Success)
                {
                    result.Add(new ReleaseNoteLine(heading.Groups[1].Length, false, ParseInline(heading.Groups[2].Value)));
                    continue;
                }
                var bullet = Bullet.Match(line);
                if (bullet.Success)
                {
                    result.Add(new ReleaseNoteLine(0, true, ParseInline(bullet.Groups[1].Value)));
                    continue;
                }
                var numbered = Numbered.Match(line);
                if (numbered.Success)
                {
                    var parts = new List<ReleaseNotePart> { new ReleaseNotePart(numbered.Groups[1].Value + ". ") };
                    parts.AddRange(ParseInline(numbered.Groups[2].Value));
                    result.Add(new ReleaseNoteLine(0, false, parts));
                    continue;
                }
                result.Add(new ReleaseNoteLine(0, false, ParseInline(line)));
            }
            return result;
        }

        private static List<ReleaseNotePart> ParseInline(string input)
        {
            var parts = new List<ReleaseNotePart>();
            int cursor = 0;
            foreach (Match match in Inline.Matches(input))
            {
                if (match.Index > cursor) parts.Add(new ReleaseNotePart(input.Substring(cursor, match.Index - cursor)));
                string token = match.Value;
                if (token.StartsWith("`", StringComparison.Ordinal))
                    parts.Add(new ReleaseNotePart(token.Substring(1, token.Length - 2), code: true));
                else if (token.StartsWith("**", StringComparison.Ordinal))
                    parts.Add(new ReleaseNotePart(token.Substring(2, token.Length - 4), bold: true));
                else
                {
                    var link = Link.Match(token);
                    parts.Add(new ReleaseNotePart(link.Success ? link.Groups[1].Value + " (" + link.Groups[2].Value + ")" : token));
                }
                cursor = match.Index + match.Length;
            }
            if (cursor < input.Length) parts.Add(new ReleaseNotePart(input.Substring(cursor)));
            return parts;
        }
    }
}
