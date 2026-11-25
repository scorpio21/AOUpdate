#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AOUpdate.Core
{
    /// <summary>Comprobación sintáctica C# mediante Roslyn, sin compilar ni ejecutar proyectos.</summary>
    public static class LinterCSharpRoslyn
    {
        public sealed record Resultado(int ArchivosComprobados,
            IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Hallazgos, string Aviso);
        public const int MaximoArchivos = 100;
        private const int MaximoBytes = 1024 * 1024;
        private static readonly HashSet<string> CarpetasExcluidas = new(StringComparer.OrdinalIgnoreCase)
        { ".git", ".vs", "bin", "obj", "node_modules", "vendor", "publish", "packages" };

        /// <summary>Solo informa errores de análisis sintáctico; no resuelve referencias ni semántica.</summary>
        public static IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> AnalizarTexto(string archivo, string texto)
        {
            ArgumentNullException.ThrowIfNull(archivo);
            ArgumentNullException.ThrowIfNull(texto);
            if (!string.Equals(Path.GetExtension(archivo), ".cs", StringComparison.OrdinalIgnoreCase))
                return Array.Empty<AnalizadorCodigoBasico.Hallazgo>();

            var opciones = new CSharpParseOptions(LanguageVersion.Preview);
            var arbol = CSharpSyntaxTree.ParseText(texto, opciones, path: archivo);
            return arbol.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d =>
                {
                    var posicion = d.Location.GetLineSpan().StartLinePosition;
                    return new AnalizadorCodigoBasico.Hallazgo(archivo, posicion.Line + 1,
                        "CS_SINTAXIS", $"{d.Id}: {d.GetMessage(System.Globalization.CultureInfo.GetCultureInfo("es-ES"))}");
                })
                .ToArray();
        }

        /// <summary>Complejidad ciclomática sintáctica por cuerpo ejecutable, sin incluir cuerpos anidados.</summary>
        public static IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> AnalizarComplejidad(string archivo, string texto, int umbral = 10)
        {
            ArgumentNullException.ThrowIfNull(archivo);
            ArgumentNullException.ThrowIfNull(texto);
            if (umbral < 2) throw new ArgumentOutOfRangeException(nameof(umbral));
            if (!string.Equals(Path.GetExtension(archivo), ".cs", StringComparison.OrdinalIgnoreCase))
                return Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
            var raiz = CSharpSyntaxTree.ParseText(texto, new CSharpParseOptions(LanguageVersion.Preview)).GetRoot();
            var resultado = new List<AnalizadorCodigoBasico.Hallazgo>();
            foreach (var nodo in raiz.DescendantNodes())
            {
                (SyntaxNode? cuerpo, string nombre) = nodo switch
                {
                    MethodDeclarationSyntax m => ((SyntaxNode?)m.Body ?? m.ExpressionBody, m.Identifier.ValueText),
                    ConstructorDeclarationSyntax c => ((SyntaxNode?)c.Body ?? c.ExpressionBody, c.Identifier.ValueText),
                    LocalFunctionStatementSyntax f => ((SyntaxNode?)f.Body ?? f.ExpressionBody, f.Identifier.ValueText),
                    AccessorDeclarationSyntax a => ((SyntaxNode?)a.Body ?? a.ExpressionBody, a.Keyword.ValueText),
                    OperatorDeclarationSyntax o => ((SyntaxNode?)o.Body ?? o.ExpressionBody, "operator " + o.OperatorToken.Text),
                    ConversionOperatorDeclarationSyntax c => ((SyntaxNode?)c.Body ?? c.ExpressionBody, "operator " + c.Type),
                    PropertyDeclarationSyntax p => (p.ExpressionBody, p.Identifier.ValueText),
                    IndexerDeclarationSyntax i => (i.ExpressionBody, "this[]"),
                    DestructorDeclarationSyntax d => ((SyntaxNode?)d.Body ?? d.ExpressionBody, "~" + d.Identifier.ValueText),
                    AnonymousFunctionExpressionSyntax a => (a.Body, "función anónima"),
                    _ => (null, string.Empty)
                };
                if (cuerpo is null || cuerpo.ContainsDiagnostics) continue;
                var complejidad = 1 + cuerpo.DescendantNodesAndSelf(n =>
                    n is not LocalFunctionStatementSyntax && n is not AnonymousFunctionExpressionSyntax)
                    .Count(n => n.Kind() is SyntaxKind.IfStatement or SyntaxKind.ForStatement or
                        SyntaxKind.ForEachStatement or SyntaxKind.ForEachVariableStatement or SyntaxKind.WhileStatement or
                        SyntaxKind.DoStatement or SyntaxKind.CatchClause or SyntaxKind.CaseSwitchLabel or
                        SyntaxKind.CasePatternSwitchLabel or SyntaxKind.WhenClause or SyntaxKind.ConditionalExpression or
                        SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression or SyntaxKind.CoalesceExpression or
                        SyntaxKind.CoalesceAssignmentExpression or SyntaxKind.ConditionalAccessExpression or
                        SyntaxKind.AndPattern or SyntaxKind.OrPattern ||
                        n is SwitchExpressionArmSyntax brazo && brazo.Pattern is not DiscardPatternSyntax &&
                        brazo.Pattern is not VarPatternSyntax);
                if (complejidad >= umbral)
                    resultado.Add(new(archivo, nodo.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                        "COMPLEJIDAD_ALTA", $"{nombre}: complejidad ciclomática {complejidad} (Roslyn; umbral {umbral})."));
            }
            return resultado;
        }

        /// <summary>Índice por análisis: compara cuerpos completos mediante tokens, sin trivia ni resolución semántica.</summary>
        internal sealed class IndiceDuplicados
        {
            private readonly Dictionary<string, (string Archivo, int Linea)> vistos = new(StringComparer.Ordinal);
            private const int MinimoTokens = 30;
            private const int MinimoSentencias = 4;

            public IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Analizar(string archivo, string texto)
            {
                if (!string.Equals(Path.GetExtension(archivo), ".cs", StringComparison.OrdinalIgnoreCase))
                    return Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
                var raiz = CSharpSyntaxTree.ParseText(texto, new CSharpParseOptions(LanguageVersion.Preview)).GetRoot();
                var resultado = new List<AnalizadorCodigoBasico.Hallazgo>();
                foreach (var nodo in raiz.DescendantNodes())
                {
                    BlockSyntax? cuerpo = nodo switch
                    {
                        MethodDeclarationSyntax m => m.Body,
                        ConstructorDeclarationSyntax c => c.Body,
                        LocalFunctionStatementSyntax f => f.Body,
                        AccessorDeclarationSyntax a => a.Body,
                        OperatorDeclarationSyntax o => o.Body,
                        ConversionOperatorDeclarationSyntax c => c.Body,
                        DestructorDeclarationSyntax d => d.Body,
                        _ => null
                    };
                    if (cuerpo is null || cuerpo.ContainsDiagnostics || cuerpo.ContainsDirectives ||
                        cuerpo.Statements.Count < MinimoSentencias) continue;
                    var tokens = cuerpo.DescendantTokens().ToArray();
                    if (tokens.Length < MinimoTokens) continue;
                    // Longitud explícita y clase de token: preserva literales e identificadores sin ambigüedad.
                    var clave = new System.Text.StringBuilder();
                    foreach (var token in tokens)
                    {
                        clave.Append(token.RawKind).Append(':').Append(token.Text.Length).Append(':').Append(token.Text);
                    }
                    var huella = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(clave.ToString())));
                    var linea = nodo.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                    if (vistos.TryGetValue(huella, out var origen))
                    {
                        resultado.Add(new(archivo, linea, "CS_DUPLICADO",
                            $"Cuerpo duplicado de {origen.Archivo}:{origen.Linea} ({tokens.Length} tokens; Roslyn)."));
                    }
                    else vistos.Add(huella, (archivo, linea));
                }
                return resultado;
            }
        }

        public static Task<Resultado> AnalizarAsync(string directorio, CancellationToken cancelacion = default, int maxArchivos = MaximoArchivos, IProgress<int>? progreso = null, bool excluirDesigner = false) =>
            Task.Run(() => AnalizarDirectorio(directorio, cancelacion, maxArchivos, progreso, excluirDesigner), cancelacion);

        public static Resultado AnalizarDirectorio(string directorio, CancellationToken cancelacion = default, int maxArchivos = MaximoArchivos, IProgress<int>? progreso = null, bool excluirDesigner = false)
        {
            if (maxArchivos < 0) throw new ArgumentOutOfRangeException(nameof(maxArchivos));
            cancelacion.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(directorio)) throw new ArgumentException("Indica una carpeta.", nameof(directorio));
            var raiz = Path.GetFullPath(directorio);
            if (!Directory.Exists(raiz)) throw new DirectoryNotFoundException(raiz);
            var encontrados = new List<AnalizadorCodigoBasico.Hallazgo>();
            var pendientes = new Stack<string>();
            pendientes.Push(raiz);
            var comprobados = 0;
            var limiteAlcanzado = false;
            while (pendientes.Count > 0)
            {
                cancelacion.ThrowIfCancellationRequested();
                var actual = pendientes.Pop();
                string[] carpetas;
                string[] archivos;
                try { carpetas = Directory.GetDirectories(actual); archivos = Directory.GetFiles(actual); }
                catch (IOException) { continue; }
                catch (UnauthorizedAccessException) { continue; }
                Array.Sort(carpetas, StringComparer.OrdinalIgnoreCase);
                Array.Sort(archivos, StringComparer.OrdinalIgnoreCase);
                foreach (var carpeta in carpetas.Reverse())
                {
                    if (CarpetasExcluidas.Contains(Path.GetFileName(carpeta))) continue;
                    try
                    {
                        if ((File.GetAttributes(carpeta) & FileAttributes.ReparsePoint) == 0) pendientes.Push(carpeta);
                    }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
                foreach (var archivo in archivos)
                {
                    cancelacion.ThrowIfCancellationRequested();
                    if (!string.Equals(Path.GetExtension(archivo), ".cs", StringComparison.OrdinalIgnoreCase) || (excluirDesigner && archivo.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase))) continue;
                    try
                    {
                        var info = new FileInfo(archivo);
                        if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > MaximoBytes) continue;
                        if (maxArchivos != 0 && comprobados >= maxArchivos) { limiteAlcanzado = true; break; }
                        var texto = File.ReadAllText(archivo);
                        if (texto.IndexOf('\0') >= 0) continue;
                        comprobados++;
                        progreso?.Report(comprobados);
                        encontrados.AddRange(AnalizarTexto(Path.GetRelativePath(raiz, archivo), texto));
                    }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
                if (limiteAlcanzado) break;
            }
            cancelacion.ThrowIfCancellationRequested();
            return new(comprobados, encontrados,
                limiteAlcanzado ? $"Límite de {maxArchivos} archivos C# alcanzado." : string.Empty);
        }
    }
}
