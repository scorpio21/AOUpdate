#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    public static class GitTagParser
    {
        private static readonly Regex Valido = new(@"^(?![-.])(?!.*\.\.)(?!.*@\{)(?!.*\.lock(?:/|$))(?!.*[./]$)[A-Za-z0-9_][A-Za-z0-9_./-]*$", RegexOptions.Compiled);
        public static bool NombreValido(string? nombre) => !string.IsNullOrWhiteSpace(nombre) && nombre.Length <= 200 && Valido.IsMatch(nombre) && !nombre.Contains("//") && !nombre.Contains("/.") && !nombre.Contains(".-") && !nombre.EndsWith(".lock", StringComparison.OrdinalIgnoreCase);
        public static HashSet<string> LeerReferenciasRemotas(string? salida)
        {
            var tags = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(salida)) return tags;
            foreach (var linea in salida.Split('\n'))
            {
                int i = linea.IndexOf("refs/tags/", StringComparison.Ordinal);
                if (i < 0) continue;
                string nombre = linea.Substring(i + "refs/tags/".Length).Trim();
                if (NombreValido(nombre)) tags.Add(nombre);
            }
            return tags;
        }
        // for-each-ref devuelve el objeto directo y, para tags anotados, su destino.
        public static IReadOnlyList<(string Nombre, string ShaCommit, bool ResolverAnidado)> LeerTagsConCommit(string? salida)
        {
            var tags = new List<(string Nombre, string ShaCommit, bool ResolverAnidado)>();
            var vistos = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(salida)) return tags;
            foreach (var linea in salida.Split('\n'))
            {
                var campos = linea.TrimEnd('\r').Split('\t');
                if (campos.Length != 5 || !NombreValido(campos[0]) || !vistos.Add(campos[0])) continue;
                string sha = campos[1] == "commit" ? campos[2] :
                    campos[1] == "tag" && campos[3] == "commit" ? campos[4] : "";
                tags.Add((campos[0], ShaValido(sha) ? sha : "", campos[1] == "tag" && campos[3] == "tag"));
            }
            return tags;
        }
        public static bool ShaValido(string? sha) => sha != null &&
            Regex.IsMatch(sha, @"\A(?:[0-9a-fA-F]{40}|[0-9a-fA-F]{64})\z");

        public static IReadOnlyList<string> LeerTags(string? salida)
        {
            var tags = new List<string>();
            if (string.IsNullOrWhiteSpace(salida)) return tags;
            foreach (var linea in salida.Split('\n'))
            {
                var nombre = linea.TrimEnd('\r').Trim();
                if (NombreValido(nombre) && !tags.Contains(nombre)) tags.Add(nombre);
            }
            return tags;
        }
    }
}
