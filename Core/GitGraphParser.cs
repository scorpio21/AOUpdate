#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    /// <summary>Extrae commits de la salida de git log --graph --pretty=format:%h TAB ...</summary>
    public static class GitGraphParser
    {
        private static readonly Regex CommitPattern = new Regex(
            @"^[\s*|/\\_.-]*([0-9a-fA-F]{7,40})\t", RegexOptions.Compiled);

        public static string? ObtenerSha(string? linea)
        {
            if (string.IsNullOrWhiteSpace(linea)) return null;
            var match = CommitPattern.Match(linea);
            return match.Success ? match.Groups[1].Value : null;
        }

        public static int ContarCommits(string? salida)
        {
            if (string.IsNullOrEmpty(salida)) return 0;
            int total = 0;
            foreach (var linea in salida.Split('\n'))
                if (ObtenerSha(linea.TrimEnd('\r')) != null) total++;
            return total;
        }

        public static IReadOnlyList<string> SepararLineas(string? salida)
        {
            var lineas = new List<string>();
            if (string.IsNullOrEmpty(salida)) return lineas;
            foreach (var linea in salida.Split('\n'))
            {
                var limpia = linea.TrimEnd('\r');
                if (limpia.Length > 0) lineas.Add(limpia);
            }
            return lineas;
        }
    }
}
