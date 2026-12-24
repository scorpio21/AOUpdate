#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;

namespace AOUpdate.Core
{
    /// <summary>Interpreta git status --porcelain=v1 -z sin romper rutas con espacios ni renombrados.</summary>
    public static class GitCommitFileSelection
    {
        public sealed record Item(string Estado, string Ruta, string? RutaAnterior = null)
        {
            public string Etiqueta => RutaAnterior == null ? $"{Estado} {Ruta}" : $"{Estado} {RutaAnterior} → {Ruta}";
            public string[] RutasGit => RutaAnterior == null ? new[] { Ruta } : new[] { Ruta, RutaAnterior };
            // Los archivos sin seguimiento (??) se marcan a mano: así no se publican por descuido.
            public bool MarcadoPorDefecto => Estado != "??";
        }

        public static IReadOnlyList<Item> Parsear(string salida)
        {
            var resultado = new List<Item>();
            if (string.IsNullOrEmpty(salida)) return resultado;
            var partes = salida.Split('\0');
            for (int i = 0; i < partes.Length; i++)
            {
                var actual = partes[i];
                if (actual.Length == 0) continue;
                if (actual.Length < 4 || actual[2] != ' ')
                    throw new FormatException("Formato de git status no reconocido.");
                string estado = actual.Substring(0, 2);
                string ruta = actual.Substring(3);
                if (string.IsNullOrEmpty(ruta)) throw new FormatException("Ruta Git vacía.");
                string? anterior = null;
                // Con -z, los renombrados/copias contienen una segunda ruta (origen).
                if (estado.Contains('R') || estado.Contains('C'))
                {
                    if (++i >= partes.Length || partes[i].Length == 0)
                        throw new FormatException("Falta origen de archivo renombrado.");
                    anterior = partes[i];
                }
                resultado.Add(new Item(estado, ruta, anterior));
            }
            return resultado;
        }

        public static string[] RutasSeleccionadas(IEnumerable<Item> items) =>
            items.SelectMany(x => x.RutasGit).Distinct(StringComparer.Ordinal).ToArray();
    }
}
