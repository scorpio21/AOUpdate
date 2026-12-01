#nullable enable annotations
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    /// <summary>Issue #29: vincula commits con GitHub Issues mediante palabras clave de GitHub.</summary>
    public static class GitIssueCommitMessage
    {
        private static readonly Regex Numero = new(@"^#?([1-9][0-9]{0,8})$", RegexOptions.CultureInvariant);
        private static readonly Regex Referencia = new(@"(?<![\w/])#(?<numero>[1-9][0-9]*)(?!\d)", RegexOptions.CultureInvariant);

        // Git usa LF; el TextBox nativo de Windows necesita CRLF para mostrar líneas.
        public static string NormalizarSaltos(string mensaje) => mensaje.Replace("\r\n", "\n").Replace('\r', '\n');

        public static string ParaEditorWindows(string mensaje) => NormalizarSaltos(mensaje).Replace("\n", "\r\n");

        public static string Crear(string mensaje, string? incidencia, bool solicitarCierre)
        {
            if (string.IsNullOrWhiteSpace(mensaje)) throw new ArgumentException("Escribe un mensaje de commit.", nameof(mensaje));
            string resultado = NormalizarSaltos(mensaje).Trim();
            if (string.IsNullOrWhiteSpace(incidencia))
            {
                if (solicitarCierre) throw new ArgumentException("Indica el número de incidencia para solicitar su cierre.", nameof(incidencia));
                return resultado;
            }
            var match = Numero.Match(incidencia.Trim());
            if (!match.Success || !int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int numero))
                throw new ArgumentException("La incidencia debe ser un número válido, por ejemplo #29.", nameof(incidencia));

            // Para cerrar, se añade una instrucción explícita aunque ya exista una referencia simple.
            if (solicitarCierre)
            {
                var cierre = new Regex(@"\b(?:close[sd]?|fix(?:e[sd])?|resolve[sd]?)\s+#" + numero + @"(?!\d)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                return cierre.IsMatch(resultado) ? resultado : resultado + "\n\nFixes #" + numero;
            }
            foreach (Match referencia in Referencia.Matches(resultado))
                if (referencia.Groups["numero"].Value == numero.ToString(CultureInfo.InvariantCulture)) return resultado;
            return resultado + "\n\nRefs #" + numero;
        }
    }
}
