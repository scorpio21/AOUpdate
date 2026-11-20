#nullable enable annotations
using System;
using System.Globalization;

namespace AOUpdate.Core
{
    /// <summary>Interpreta datos locales de Git usados por la barra de estado.</summary>
    public static class GitStatusParser
    {
        // git rev-list --left-right --count HEAD...@{upstream}: izquierda=ahead, derecha=behind.
        public static bool TryParseAheadBehind(string? output, out int ahead, out int behind)
        {
            ahead = behind = 0;
            var parts = (output ?? "").Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int a) ||
                !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int b) ||
                a < 0 || b < 0) return false;
            ahead = a;
            behind = b;
            return true;
        }

        public static int ContarArchivos(string? porcelain)
        {
            if (string.IsNullOrWhiteSpace(porcelain)) return 0;
            int total = 0;
            foreach (var line in porcelain.Split('\n'))
                if (line.TrimEnd('\r').Length >= 3) total++;
            return total;
        }

        public static string DescribirDivergencia(int ahead, int behind) =>
            ahead == 0 && behind == 0 ? "Al día" : $"↑{ahead} ↓{behind}";
    }
}
