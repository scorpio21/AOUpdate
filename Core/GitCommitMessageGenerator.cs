#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace AOUpdate.Core
{
    /// <summary>
    /// Borrador de mensaje de commit sin IA: tipo y título a partir de los archivos marcados
    /// y líneas cambiadas de <c>git diff --numstat</c>. Es una propuesta para revisar, no un resumen del código.
    /// </summary>
    public static class GitCommitMessageGenerator
    {
        public readonly record struct Lineas(int Anadidas, int Eliminadas);

        private const int MaxPorGrupo = 20;

        /// <summary>Interpreta <c>git diff --numstat --no-renames</c>; los binarios ("-") quedan sin recuento.</summary>
        public static IReadOnlyDictionary<string, Lineas> ParsearNumstat(string salida)
        {
            var resultado = new Dictionary<string, Lineas>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(salida)) return resultado;
            foreach (var linea in salida.Split('\n'))
            {
                var partes = linea.TrimEnd('\r').Split('\t');
                if (partes.Length < 3 || partes[2].Length == 0) continue;
                if (int.TryParse(partes[0], NumberStyles.None, CultureInfo.InvariantCulture, out int mas) &&
                    int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out int menos))
                    resultado[partes[2]] = new Lineas(mas, menos);
            }
            return resultado;
        }

        public static string Generar(IReadOnlyList<GitCommitFileSelection.Item> archivos,
            IReadOnlyDictionary<string, Lineas>? lineas = null)
        {
            if (archivos == null || archivos.Count == 0) return string.Empty;
            lineas ??= new Dictionary<string, Lineas>();
            var sb = new StringBuilder();
            sb.Append(Tipo(archivos)).Append(": ").Append(Titulo(archivos, lineas));
            sb.Append("\r\n");
            foreach (var grupo in new[] { "Nuevos", "Modificados", "Renombrados", "Eliminados" })
            {
                var deGrupo = archivos.Where(a => Grupo(a.Estado) == grupo).ToList();
                if (deGrupo.Count == 0) continue;
                sb.Append("\r\n").Append(grupo).Append(":\r\n");
                foreach (var a in deGrupo.Take(MaxPorGrupo))
                {
                    sb.Append("- ").Append(a.RutaAnterior == null ? a.Ruta : a.RutaAnterior + " → " + a.Ruta);
                    if (lineas.TryGetValue(a.Ruta, out var l)) sb.Append($" (+{l.Anadidas} -{l.Eliminadas})");
                    sb.Append("\r\n");
                }
                if (deGrupo.Count > MaxPorGrupo) sb.Append($"- … y {deGrupo.Count - MaxPorGrupo} más\r\n");
            }
            return sb.ToString().TrimEnd();
        }

        internal static string Grupo(string estado)
        {
            if (estado == "??" || estado.Contains('A')) return "Nuevos";
            if (estado.Contains('D')) return "Eliminados";
            if (estado.Contains('R') || estado.Contains('C')) return "Renombrados";
            return "Modificados";
        }

        internal enum Clase { Codigo, Prueba, Documentacion, Construccion }

        internal static Clase Clasificar(string ruta)
        {
            string r = ruta.Replace('\\', '/');
            string nombre = Path.GetFileName(r);
            string ext = Path.GetExtension(r).ToLowerInvariant();
            if (r.StartsWith("Tests/", StringComparison.OrdinalIgnoreCase) || r.Contains("/Tests/", StringComparison.OrdinalIgnoreCase) ||
                nombre.EndsWith("Tests.cs", StringComparison.OrdinalIgnoreCase)) return Clase.Prueba;
            if (r.StartsWith("docs/", StringComparison.OrdinalIgnoreCase) || r.StartsWith("Manual/", StringComparison.OrdinalIgnoreCase) ||
                ext is ".md" or ".txt" or ".htm" or ".html" or ".chm" or ".hhc" or ".hhk" or ".hhp") return Clase.Documentacion;
            if (r.StartsWith(".github/", StringComparison.OrdinalIgnoreCase) ||
                ext is ".csproj" or ".sln" or ".slnx" or ".props" or ".targets" or ".iss" or ".yml" or ".yaml" ||
                nombre.Equals(".gitignore", StringComparison.OrdinalIgnoreCase)) return Clase.Construccion;
            return Clase.Codigo;
        }

        internal static string Tipo(IReadOnlyList<GitCommitFileSelection.Item> archivos)
        {
            var clases = archivos.Select(a => Clasificar(a.Ruta)).Distinct().ToList();
            if (clases.Count == 1)
            {
                switch (clases[0])
                {
                    case Clase.Documentacion: return "docs";
                    case Clase.Prueba: return "test";
                    case Clase.Construccion: return "chore";
                }
            }
            if (!clases.Contains(Clase.Codigo)) return "chore";
            bool codigoNuevo = archivos.Any(a => Clasificar(a.Ruta) == Clase.Codigo && Grupo(a.Estado) == "Nuevos");
            return codigoNuevo ? "feat" : "fix";
        }

        internal static string NombreBase(string ruta)
        {
            string nombre = Path.GetFileNameWithoutExtension(ruta.Replace('\\', '/'));
            return nombre.EndsWith(".Designer", StringComparison.OrdinalIgnoreCase) ? nombre[..^".Designer".Length] : nombre;
        }

        /// <summary>
        /// Archivos nuevos sin seguimiento: git diff no los cuenta, así que se leen sus líneas del disco
        /// (solo texto y hasta 1 MB) para que pesen en el título como el resto.
        /// </summary>
        public static Dictionary<string, Lineas> ContarLineasNuevas(string carpeta, IEnumerable<GitCommitFileSelection.Item> archivos)
        {
            var resultado = new Dictionary<string, Lineas>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(carpeta) || !Directory.Exists(carpeta)) return resultado;
            foreach (var a in archivos.Where(x => x.Estado == "??"))
            {
                try
                {
                    var ruta = Path.Combine(carpeta, a.Ruta.Replace('/', Path.DirectorySeparatorChar));
                    var info = new FileInfo(ruta);
                    if (!info.Exists || info.Length > 1024 * 1024) continue;
                    var bytes = File.ReadAllBytes(ruta);
                    if (Array.IndexOf(bytes, (byte)0) >= 0) continue; // binario
                    int total = 0;
                    foreach (var b in bytes) if (b == (byte)'\n') total++;
                    if (bytes.Length > 0 && bytes[^1] != (byte)'\n') total++;
                    resultado[a.Ruta] = new Lineas(total, 0);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
            }
            return resultado;
        }

        internal static string Titulo(IReadOnlyList<GitCommitFileSelection.Item> archivos, IReadOnlyDictionary<string, Lineas> lineas)
        {
            // Los archivos de código mandan en el título; si no hay, los demás.
            var candidatos = archivos.Where(a => Clasificar(a.Ruta) == Clase.Codigo).ToList();
            if (candidatos.Count == 0) candidatos = archivos.ToList();
            // Un formulario y su .Designer cuentan como uno solo, sumando sus líneas.
            var nombres = candidatos
                .GroupBy(a => NombreBase(a.Ruta), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Key.Length > 0)
                .Select(g => (Nombre: g.Key, Peso: g.Sum(a => lineas.TryGetValue(a.Ruta, out var l) ? l.Anadidas + l.Eliminadas : 0)))
                .OrderByDescending(x => x.Peso)
                .ThenBy(x => x.Nombre, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.Nombre)
                .ToList();
            if (nombres.Count == 0) return "actualizar archivos";
            if (nombres.Count == 1) return "actualizar " + nombres[0];
            if (nombres.Count == 2) return $"actualizar {nombres[0]} y {nombres[1]}";
            return $"actualizar {nombres[0]}, {nombres[1]} y {nombres.Count - 2} más";
        }
    }
}
