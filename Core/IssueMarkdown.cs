using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    /// <summary>Vista previa local: solo texto y estilos, sin HTML, navegación ni recursos externos.</summary>
    public static class IssueMarkdown
    {
        public sealed record Fragmento(string Texto, bool Negrita = false, bool Cursiva = false, bool Codigo = false, int Encabezado = 0);
        private static readonly Regex Inline = new(@"!\[([^\]\r\n]*)\]\(([^)\r\n]*)\)|\[([^\]\r\n]*)\]\(([^)\r\n]*)\)|`([^`\r\n]+)`|\*\*([^*\r\n]+)\*\*|\*([^*\r\n]+)\*", RegexOptions.CultureInvariant);
        private static readonly Regex Heading = new(@"^(#{1,6})\s+", RegexOptions.CultureInvariant);
        public static IReadOnlyList<Fragmento> Renderizar(string fuente)
        {
            var resultado = new List<Fragmento>();
            bool bloque = false;
            var lineas = fuente.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lineas.Length; i++)
            {
                string linea = lineas[i];
                if (linea.TrimStart().StartsWith("```", StringComparison.Ordinal)) { bloque = !bloque; continue; }
                if (bloque) resultado.Add(new(linea, Codigo: true));
                else
                {
                    var h = Heading.Match(linea);
                    int nivel = h.Success ? h.Groups[1].Length : 0;
                    if (h.Success) linea = linea.Substring(h.Length);
                    if (linea.StartsWith("- [ ] ")) linea = "☐ " + linea.Substring(6);
                    else if (linea.StartsWith("- [x] ", StringComparison.OrdinalIgnoreCase)) linea = "☑ " + linea.Substring(6);
                    else if (linea.StartsWith("- ") || linea.StartsWith("* ")) linea = "• " + linea.Substring(2);
                    int cursor = 0;
                    foreach (Match m in Inline.Matches(linea))
                    {
                        if (m.Index > cursor) resultado.Add(new(linea.Substring(cursor, m.Index - cursor), Encabezado: nivel));
                        if (m.Groups[1].Success) resultado.Add(new("[Imagen: " + m.Groups[1].Value + "] (" + m.Groups[2].Value + ")", Encabezado: nivel));
                        else if (m.Groups[3].Success) resultado.Add(new(m.Groups[3].Value + " (" + m.Groups[4].Value + ")", Encabezado: nivel));
                        else if (m.Groups[5].Success) resultado.Add(new(m.Groups[5].Value, Codigo: true, Encabezado: nivel));
                        else if (m.Groups[6].Success) resultado.Add(new(m.Groups[6].Value, Negrita: true, Encabezado: nivel));
                        else resultado.Add(new(m.Groups[7].Value, Cursiva: true, Encabezado: nivel));
                        cursor = m.Index + m.Length;
                    }
                    if (cursor < linea.Length) resultado.Add(new(linea.Substring(cursor), Encabezado: nivel));
                }
                if (i < lineas.Length - 1) resultado.Add(new("\n"));
            }
            return resultado;
        }
        public static string NormalizarSaltos(string texto) => texto.Replace("\r\n", "\n").Replace('\r', '\n');
        public static string SaltosWindows(string texto) => NormalizarSaltos(texto).Replace("\n", "\r\n");
        public static string Envolver(string seleccion, string prefijo, string sufijo, string ejemplo) => prefijo + (seleccion.Length == 0 ? ejemplo : seleccion) + sufijo;
    }
}
