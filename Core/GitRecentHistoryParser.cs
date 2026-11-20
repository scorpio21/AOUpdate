#nullable enable annotations
using System;
using System.Collections.Generic;

namespace AOUpdate.Core
{
    public sealed record GitRecentCommit(string Sha, string Fecha, string Mensaje);

    public static class GitRecentHistoryParser
    {
        // Formato solicitado a git log: %h%x09%ad%x09%s (fecha ISO corta).
        public static IReadOnlyList<GitRecentCommit> Parsear(string? salida)
        {
            var commits = new List<GitRecentCommit>();
            if (string.IsNullOrWhiteSpace(salida)) return commits;
            foreach (var linea in salida.Split('\n'))
            {
                string l = linea.TrimEnd('\r');
                if (string.IsNullOrWhiteSpace(l)) continue;
                var campos = l.Split('\t', 3);
                if (campos.Length != 3 || string.IsNullOrWhiteSpace(campos[0])) continue;
                commits.Add(new GitRecentCommit(campos[0].Trim(), campos[1].Trim(), campos[2]));
            }
            return commits;
        }
    }
}
