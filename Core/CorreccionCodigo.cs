#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace AOUpdate.Core
{
    public static class CorreccionCodigo
    {
        public static string Gravedad(string regla) => regla switch
        {
            "CS_SINTAXIS" or "PHP_SINTAXIS" or "JS_SINTAXIS" or "JSON_INVALIDO" or "XML_INVALIDO" => "Error",
            "COMPLEJIDAD_ALTA" or "CS_DUPLICADO" or "BLOQUE_DUPLICADO" => "Advertencia",
            _ => "Información"
        };

        public static string Recomendacion(string regla) => regla switch
        {
            "CS_SINTAXIS" or "PHP_SINTAXIS" or "JS_SINTAXIS" => "Revisa la sintaxis en la línea indicada y vuelve a ejecutar el linter.",
            "JSON_INVALIDO" or "XML_INVALIDO" => "Revisa delimitadores, comillas y estructura del documento.",
            "COMPLEJIDAD_ALTA" => "Divide el método en operaciones pequeñas y añade pruebas antes de refactorizar.",
            "CS_DUPLICADO" or "BLOQUE_DUPLICADO" => "Compara ambos fragmentos y considera extraer una función común si tienen la misma finalidad.",
            "LINEA_LARGA" => "Divide la expresión o instrucción sin alterar su comportamiento.",
            "ESPACIOS_FINALES" => "Revisa los espacios al final de la línea. Pueden ser significativos dentro de cadenas o texto literal.",
            _ => "Revisa el hallazgo y verifica el comportamiento antes de modificar el código."
        };

        public static bool Admite(AnalizadorCodigoBasico.Hallazgo h) => h.Regla == "ESPACIOS_FINALES" &&
            (Path.GetExtension(h.Archivo).Equals(".cs", StringComparison.OrdinalIgnoreCase) ||
             Path.GetExtension(h.Archivo).Equals(".json", StringComparison.OrdinalIgnoreCase));

        public sealed class VistaPrevia
        {
            internal readonly byte[] Original, Modificado;
            internal readonly string Raiz, Relativa;
            public string Antes { get; }
            public string Despues { get; }
            internal VistaPrevia(string raiz, string relativa, byte[] original, byte[] modificado, string antes, string despues)
            { Raiz = raiz; Relativa = relativa; Original = original; Modificado = modificado; Antes = antes; Despues = despues; }
        }

        private static string RutaSegura(string raiz, string relativa)
        {
            var ruta = RutaHallazgoCodigo.Resolver(raiz, relativa);
            // Comprueba también la raíz y sus antecesores.
            for (DirectoryInfo? dir = new DirectoryInfo(Path.GetDirectoryName(ruta)!); dir is not null; dir = dir.Parent)
                if ((dir.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException("No se modifican archivos a través de enlaces.");
            var info = new FileInfo(ruta);
            if (!info.Exists || info.Length > 1024 * 1024 || (info.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidOperationException("Archivo ausente, enlazado o superior a 1 MB.");
            return ruta;
        }

        public static VistaPrevia Preparar(string raiz, AnalizadorCodigoBasico.Hallazgo h)
        {
            if (!Admite(h)) throw new InvalidOperationException("Esta regla o extensión no admite corrección automática.");
            raiz = Path.GetFullPath(raiz);
            var ruta = RutaSegura(raiz, h.Archivo);
            return PrepararBytes(raiz, h, ruta, File.ReadAllBytes(ruta));
        }

        private static VistaPrevia PrepararBytes(string raiz, AnalizadorCodigoBasico.Hallazgo h, string ruta, byte[] original)
        {
            var utf8 = new UTF8Encoding(false, true);
            int bom = original.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }) ? 3 : 0;
            var texto = utf8.GetString(original, bom, original.Length - bom);
            if (texto.IndexOfAny(new[] { '\0', '\u0085', '\u2028', '\u2029' }) >= 0) throw new InvalidOperationException("No se admite texto binario, UTF-16 ni separadores Unicode de línea.");
            var lineas = SourceText.From(texto).Lines;
            if (h.Linea < 1 || h.Linea > lineas.Count) throw new InvalidOperationException("La línea ya no existe. Repite el análisis.");
            var linea = lineas[h.Linea - 1];
            var antes = linea.ToString();
            var despues = antes.TrimEnd(' ', '\t');
            if (antes == despues) throw new InvalidOperationException("No quedan espacios o tabuladores corregibles en la línea.");
            int inicio = linea.Start + despues.Length;
            var nuevo = texto.Remove(inicio, antes.Length - despues.Length);
            if (Path.GetExtension(ruta).Equals(".cs", StringComparison.OrdinalIgnoreCase))
            {
                var arbol = CSharpSyntaxTree.ParseText(texto);
                var raizCs = arbol.GetRoot();
                // Solo trivia de espacio exterior: no descendemos en directivas ni comentarios estructurados.
                var trivia = raizCs.FindTrivia(inicio, findInsideTrivia: false);
                var arbolNuevo = CSharpSyntaxTree.ParseText(nuevo);
                if (arbol.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error) ||
                    !trivia.IsKind(SyntaxKind.WhitespaceTrivia) || trivia.Span.Start > inicio || trivia.Span.End < linea.End ||
                    trivia.Token.Parent?.AncestorsAndSelf().Any(n => n is Microsoft.CodeAnalysis.CSharp.Syntax.DirectiveTriviaSyntax) == true ||
                    arbolNuevo.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error) ||
                    !SyntaxFactory.AreEquivalent(raizCs, arbolNuevo.GetRoot(), topLevel: false))
                    throw new InvalidOperationException("No se puede garantizar que los espacios sean ajenos a cadenas, comentarios o directivas.");
            }
            else
            {
                using var json = System.Text.Json.JsonDocument.Parse(texto);
                using var jsonNuevo = System.Text.Json.JsonDocument.Parse(nuevo);
            }
            var modificado = original.Take(bom).Concat(utf8.GetBytes(nuevo)).ToArray();
            return new VistaPrevia(raiz, h.Archivo, original, modificado, antes, despues);
        }

        public static VistaPrevia PrepararMultiple(string raiz, IEnumerable<AnalizadorCodigoBasico.Hallazgo> seleccion)
        {
            var items = seleccion.ToArray();
            if (items.Length == 0 || items.Length > 100 || items.Any(h => !Admite(h)))
                throw new InvalidOperationException("Selecciona entre 1 y 100 hallazgos corregibles del mismo archivo.");
            raiz = Path.GetFullPath(raiz);
            var ruta = RutaSegura(raiz, items[0].Archivo);
            if (items.Any(h => !string.Equals(RutaSegura(raiz, h.Archivo), ruta, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("La corrección múltiple requiere un único archivo.");
            var original = File.ReadAllBytes(ruta);
            var actual = original;
            var antes = new List<string>();
            var despues = new List<string>();
            foreach (var h in items.GroupBy(h => h.Linea).Select(g => g.First()).OrderBy(h => h.Linea))
            {
                var previa = PrepararBytes(raiz, h, ruta, actual);
                actual = previa.Modificado;
                antes.Add($"Línea {h.Linea}: {previa.Antes}");
                despues.Add($"Línea {h.Linea}: {previa.Despues}");
            }
            return new VistaPrevia(raiz, items[0].Archivo, original, actual,
                string.Join(Environment.NewLine, antes), string.Join(Environment.NewLine, despues));
        }

        public static string Restaurar(VistaPrevia previa, string copia)
        {
            var ruta = RutaSegura(previa.Raiz, previa.Relativa);
            var prefijo = ruta + ".aoupdate-";
            var rutaCopia = Path.GetFullPath(copia);
            if (!rutaCopia.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase) ||
                rutaCopia.Length != prefijo.Length + 36 ||
                !rutaCopia.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) ||
                !Guid.TryParseExact(rutaCopia.Substring(prefijo.Length, rutaCopia.Length - prefijo.Length - 4), "N", out _))
                throw new InvalidOperationException("La copia no corresponde al archivo corregido.");
            var segura = RutaSegura(previa.Raiz, Path.GetRelativePath(previa.Raiz, rutaCopia));
            var bytes = File.ReadAllBytes(segura);
            if (!bytes.SequenceEqual(previa.Original))
                throw new InvalidOperationException("La copia de seguridad cambió.");
            return Aplicar(new VistaPrevia(previa.Raiz, previa.Relativa, previa.Modificado, bytes, previa.Despues, previa.Antes));
        }

        public static string Aplicar(VistaPrevia previa)
        {
            var ruta = RutaSegura(previa.Raiz, previa.Relativa);
            if (!File.ReadAllBytes(ruta).SequenceEqual(previa.Original))
                throw new InvalidOperationException("El archivo cambió después de la vista previa. Repite el análisis.");
            var sufijo = Guid.NewGuid().ToString("N");
            var temporal = ruta + ".aoupdate-" + sufijo + ".tmp";
            var copia = ruta + ".aoupdate-" + sufijo + ".bak";
            try
            {
                using (var flujo = new FileStream(temporal, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    flujo.Write(previa.Modificado);
                RutaSegura(previa.Raiz, previa.Relativa);
                if (!File.ReadAllBytes(ruta).SequenceEqual(previa.Original))
                    throw new InvalidOperationException("El archivo cambió después de la vista previa. Repite el análisis.");
                // Sustitución con copia del original en la misma operación del sistema de archivos.
                File.Replace(temporal, ruta, copia);
                return copia;
            }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
        }
    }
}
