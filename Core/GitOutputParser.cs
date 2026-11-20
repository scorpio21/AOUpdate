#nullable enable annotations
using System;
using System.Globalization;

namespace AOUpdate.Core
{
    /// <summary>Interpretación segura de salidas de comandos Git.</summary>
    internal static class GitOutputParser
    {
        // git rev-list --left-right --count origin/rama...rama
        // El primer número es 'behind'; el segundo, 'ahead'.
        internal static bool TryParseDivergence(string? output, out int behind, out int ahead)
        {
            behind = 0;
            ahead = 0;
            if (string.IsNullOrWhiteSpace(output)) return false;

            string[] parts = output.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 2
                && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out behind)
                && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out ahead);
        }

        // git status --porcelain (v1). Las líneas empiezan por XY o ??
        internal static bool HasLocalChanges(string? output) => !string.IsNullOrWhiteSpace(output);
    }
}
