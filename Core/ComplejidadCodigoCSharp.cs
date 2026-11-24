#nullable enable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    /// <summary>
    /// Heurística local de complejidad para métodos C# con cuerpo entre llaves.
    /// No sustituye al análisis sintáctico de Roslyn ni mide métodos de expresión (=>).
    /// </summary>
    public static class ComplejidadCodigoCSharp
    {
        private static readonly Regex ComentariosYCadenas = new(
            @"//[^\r\n]*|/\*[\s\S]*?\*/|@""(?:[^""]|"""")*""|""(?:\\.|[^""\\])*""|'(?:\\.|[^'\\])*'",
            RegexOptions.Compiled);

        private static readonly Regex InicioMetodo = new(
            @"(?m)^[ \t]*(?:(?:public|private|protected|internal|static|async|virtual|override|sealed|new|partial|extern)\s+)*(?:[\w<>\[\],.?]+\s+)+(?<nombre>[A-Za-z_]\w*)\s*\([^;{}\r\n]*\)\s*\{",
            RegexOptions.Compiled);

        private static readonly Regex Decisiones = new(
            @"\b(?:if|for|foreach|while|case|catch)\b|&&|\|\|",
            RegexOptions.Compiled);

        /// <summary>Emite un hallazgo si un método reconocido supera el umbral estimado.</summary>
        public static IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Analizar(
            string archivo, string texto, int umbral = 10)
        {
            if (archivo is null) throw new ArgumentNullException(nameof(archivo));
            if (texto is null) throw new ArgumentNullException(nameof(texto));
            if (umbral < 2) throw new ArgumentOutOfRangeException(nameof(umbral));
            if (!string.Equals(System.IO.Path.GetExtension(archivo), ".cs", StringComparison.OrdinalIgnoreCase))
                return Array.Empty<AnalizadorCodigoBasico.Hallazgo>();

            // Mantener posiciones y saltos de línea al ocultar comentarios y literales.
            var limpio = ComentariosYCadenas.Replace(texto, m =>
            {
                var caracteres = m.Value.ToCharArray();
                for (var i = 0; i < caracteres.Length; i++)
                    if (caracteres[i] != '\n' && caracteres[i] != '\r') caracteres[i] = ' ';
                return new string(caracteres);
            });
            var hallazgos = new List<AnalizadorCodigoBasico.Hallazgo>();
            foreach (Match candidato in InicioMetodo.Matches(limpio))
            {
                var apertura = candidato.Index + candidato.Length - 1;
                var profundidad = 0;
                var cierre = -1;
                for (var i = apertura; i < limpio.Length; i++)
                {
                    if (limpio[i] == '{') profundidad++;
                    else if (limpio[i] == '}' && --profundidad == 0)
                    {
                        cierre = i;
                        break;
                    }
                }
                if (cierre < 0) continue;
                var decisiones = Decisiones.Matches(limpio.Substring(apertura + 1, cierre - apertura - 1)).Count;
                var estimacion = 1 + decisiones;
                if (estimacion < umbral) continue;
                var linea = 1;
                for (var i = 0; i < candidato.Index; i++) if (limpio[i] == '\n') linea++;
                hallazgos.Add(new AnalizadorCodigoBasico.Hallazgo(archivo, linea,
                    "COMPLEJIDAD_ALTA",
                    $"Método {candidato.Groups["nombre"].Value}: complejidad estimada {estimacion} (umbral {umbral})."));
            }
            return hallazgos;
        }
    }
}
