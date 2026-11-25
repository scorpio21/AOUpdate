#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace AOUpdate.Core
{
    /// <summary>Análisis local y conservador: no ejecuta el código ni usa servicios externos.</summary>
    public static class AnalizadorCodigoBasico
    {
        private static readonly HashSet<string> Extensiones = new(StringComparer.OrdinalIgnoreCase)
        { ".cs", ".vb", ".php", ".js", ".ts", ".css", ".json", ".xml", ".yml", ".yaml" };
        private static readonly HashSet<string> CarpetasExcluidas = new(StringComparer.OrdinalIgnoreCase)
        { ".git", ".vs", "bin", "obj", "node_modules", "vendor", "publish", "packages" };

        public sealed record Hallazgo(string Archivo, int Linea, string Regla, string Descripcion);
        public sealed record Resumen(int ArchivosAnalizados, IReadOnlyList<Hallazgo> Hallazgos);

        /// <summary>Recorre hasta maxArchivos fuentes de texto de un repositorio; no sigue enlaces simbólicos.</summary>
        public static Resumen AnalizarDirectorio(string directorio, int maxArchivos = 2000, int maxBytesPorArchivo = 1024 * 1024, bool estiloJson = false, CancellationToken cancelacion = default, IProgress<int>? progreso = null, int umbralComplejidad = 10, bool excluirDesigner = false)
        {
            if (string.IsNullOrWhiteSpace(directorio)) throw new ArgumentException("Indica una carpeta.", nameof(directorio));
            if (umbralComplejidad < 2) throw new ArgumentOutOfRangeException(nameof(umbralComplejidad));
            if (maxArchivos < 0 || maxBytesPorArchivo <= 0) throw new ArgumentOutOfRangeException(nameof(maxArchivos));
            var raiz = Path.GetFullPath(directorio);
            if (!Directory.Exists(raiz)) throw new DirectoryNotFoundException(raiz);
            var hallazgos = new List<Hallazgo>();
            var duplicadosCSharp = new LinterCSharpRoslyn.IndiceDuplicados();
            var pendientes = new Stack<string>();
            pendientes.Push(raiz);
            var analizados = 0;
            while (pendientes.Count > 0 && (maxArchivos == 0 || analizados < maxArchivos))
            {
                cancelacion.ThrowIfCancellationRequested();
                var actual = pendientes.Pop();
                string[] carpetas;
                string[] archivos;
                try
                {
                    carpetas = Directory.GetDirectories(actual);
                    archivos = Directory.GetFiles(actual);
                }
                catch (UnauthorizedAccessException) { continue; }
                catch (IOException) { continue; }
                Array.Sort(carpetas, StringComparer.OrdinalIgnoreCase);
                Array.Sort(archivos, StringComparer.OrdinalIgnoreCase);
                foreach (var carpeta in carpetas.Reverse())
                {
                    if (CarpetasExcluidas.Contains(Path.GetFileName(carpeta))) continue;
                    if ((File.GetAttributes(carpeta) & FileAttributes.ReparsePoint) != 0) continue;
                    pendientes.Push(carpeta);
                }
                foreach (var archivo in archivos)
                {
                    cancelacion.ThrowIfCancellationRequested();
                    if (maxArchivos != 0 && analizados >= maxArchivos) break;
                    if (!Extensiones.Contains(Path.GetExtension(archivo)) || (excluirDesigner && archivo.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase))) continue;
                    try
                    {
                        var info = new FileInfo(archivo);
                        if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > maxBytesPorArchivo) continue;
                        var texto = File.ReadAllText(archivo);
                        if (texto.IndexOf('\0') >= 0) continue;
                        analizados++;
                        hallazgos.AddRange(AnalizarTextoInterno(Path.GetRelativePath(raiz, archivo), texto, 120, estiloJson, duplicadosCSharp, umbralComplejidad));
                        progreso?.Report(analizados);
                    }
                    catch (IOException) { /* Archivo bloqueado o desaparecido */ }
                    catch (UnauthorizedAccessException) { /* Archivo sin permiso */ }
                }
            }
            cancelacion.ThrowIfCancellationRequested();
            return new Resumen(analizados, hallazgos);
        }

        public static string ResumirHallazgos(IEnumerable<Hallazgo> hallazgos) =>
            string.Join(Environment.NewLine, hallazgos.GroupBy(h => h.Regla).OrderBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()}"));

        public static string ExportarCsv(IEnumerable<Hallazgo> hallazgos)
        {
            static string Campo(string valor)
            {
                // Evita interpretar datos de archivos como fórmulas al abrir en Excel.
                if (valor.Length > 0 && ("=+-@\t\r\n".Contains(valor[0]) ||
                    (valor.TrimStart().Length > 0 && "=+-@".Contains(valor.TrimStart()[0])))) valor = "'" + valor;
                return "\"" + valor.Replace("\"", "\"\"") + "\"";
            }
            return "Archivo;Linea;Regla;Gravedad;Descripcion\r\n" + string.Concat(hallazgos.Select(h =>
                $"{Campo(h.Archivo)};{h.Linea};{Campo(h.Regla)};{Campo(CorreccionCodigo.Gravedad(h.Regla))};{Campo(h.Descripcion)}\r\n"));
        }

        /// <summary>Analiza formato y bloques consecutivos idénticos de al menos 6 líneas no vacías.</summary>
        public static IReadOnlyList<Hallazgo> AnalizarTexto(string archivo, string texto, int longitudMaxima = 120, bool estiloJson = false, int umbralComplejidad = 10)
        =>
            AnalizarTextoInterno(archivo, texto, longitudMaxima, estiloJson, new LinterCSharpRoslyn.IndiceDuplicados(), umbralComplejidad);

        private static IReadOnlyList<Hallazgo> AnalizarTextoInterno(string archivo, string texto, int longitudMaxima, bool estiloJson,
            LinterCSharpRoslyn.IndiceDuplicados duplicadosCSharp, int umbralComplejidad)
        {
            if (archivo is null) throw new ArgumentNullException(nameof(archivo));
            if (texto is null) throw new ArgumentNullException(nameof(texto));
            if (umbralComplejidad < 2) throw new ArgumentOutOfRangeException(nameof(umbralComplejidad));
            if (longitudMaxima <= 0) throw new ArgumentOutOfRangeException(nameof(longitudMaxima));
            if (!estiloJson && string.Equals(Path.GetExtension(archivo), ".json", StringComparison.OrdinalIgnoreCase))
                return LinterSintaxisEstructurada.Analizar(archivo, texto);
            var lineas = texto.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var resultado = new List<Hallazgo>();
            for (int i = 0; i < lineas.Length; i++)
            {
                var linea = lineas[i];
                if (linea.Length > 0 && char.IsWhiteSpace(linea[^1]))
                    resultado.Add(new(archivo, i + 1, "ESPACIOS_FINALES", "Espacios en blanco al final de la línea."));
                if (linea.Length > longitudMaxima)
                    resultado.Add(new(archivo, i + 1, "LINEA_LARGA", $"La línea supera {longitudMaxima} caracteres."));
            }
            // Duplicados exactos, sin confundir bloques de líneas en blanco.
            const int bloque = 6;
            var vistos = new Dictionary<string, int>(StringComparer.Ordinal);
            var ultimoDuplicado = -bloque;
            for (int i = 0; i <= lineas.Length - bloque; i++)
            {
                var tramo = lineas.Skip(i).Take(bloque).ToArray();
                if (tramo.Any(x => string.IsNullOrWhiteSpace(x))) continue;
                var clave = string.Join("\n", tramo);
                if (vistos.TryGetValue(clave, out var origen))
                {
                    if (i - origen >= bloque && i - ultimoDuplicado >= bloque)
                    {
                        resultado.Add(new(archivo, i + 1, "BLOQUE_DUPLICADO", $"Se repiten 6 líneas de la línea {origen + 1}."));
                        ultimoDuplicado = i;
                    }
                }
                else vistos.Add(clave, i);
            }
            resultado.AddRange(LinterCSharpRoslyn.AnalizarComplejidad(archivo, texto, umbralComplejidad));
            resultado.AddRange(duplicadosCSharp.Analizar(archivo, texto));
            resultado.AddRange(LinterSintaxisEstructurada.Analizar(archivo, texto));
            return resultado;
        }
    }
}
