#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    public sealed record GitStashItem(string Reference, string Description);

    public static class GitStashParser
    {
        private static readonly Regex ValidReference = new(@"^stash@\{[0-9]+\}$", RegexOptions.Compiled);

        public static bool IsValidReference(string? value) => value is not null && ValidReference.IsMatch(value);

        public static IReadOnlyList<GitStashItem> Parse(string? output)
        {
            var result = new List<GitStashItem>();
            if (string.IsNullOrWhiteSpace(output)) return result;
            foreach (var line in output.Split('\n'))
            {
                var trimmed = line.TrimEnd('\r');
                int separator = trimmed.IndexOf('\t');
                if (separator <= 0) continue;
                var reference = trimmed.Substring(0, separator);
                if (IsValidReference(reference))
                    result.Add(new GitStashItem(reference, trimmed.Substring(separator + 1)));
            }
            return result;
        }
    }
}
