using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AOUpdate.Core
{
    /// <summary>Funciones comprobables para el visor de conflictos Git.</summary>
    public static class GitConflictService
    {
        public static IReadOnlyList<string> ParseUnmergedPaths(string output) =>
            (output ?? string.Empty).Split('\0', StringSplitOptions.RemoveEmptyEntries)
                .Where(p => !string.IsNullOrWhiteSpace(p)).Distinct(StringComparer.Ordinal).ToArray();

        public static string ResolvePath(string root, string relativePath)
        {
            if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(relativePath) ||
                Path.IsPathRooted(relativePath)) throw new ArgumentException("Ruta de conflicto inválida.");
            string fullRoot = Path.GetFullPath(root);
            string full = Path.GetFullPath(Path.Combine(fullRoot, relativePath));
            string prefix = Path.TrimEndingDirectorySeparator(fullRoot) + Path.DirectorySeparatorChar;
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ruta está fuera del repositorio.");
            return full;
        }

        public static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

        public static string MarkedMerge(string ours, string theirs) =>
            "<<<<<<< LOCAL (ours)\n" + ours + "\n=======\n" + theirs + "\n>>>>>>> REMOTO (theirs)\n";

        public static bool ContainsConflictMarkers(string text) =>
            (text ?? "").Split('\n').Any(line =>
                line.TrimEnd('\r').StartsWith("<<<<<<< ", StringComparison.Ordinal) ||
                line.TrimEnd('\r') == "=======" ||
                line.TrimEnd('\r').StartsWith(">>>>>>> ", StringComparison.Ordinal));

        public static bool LooksBinary(byte[] bytes) => bytes.Any(b => b == 0);
    }
}
