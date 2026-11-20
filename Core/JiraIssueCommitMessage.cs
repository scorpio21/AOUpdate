#nullable enable annotations
using System;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    /// <summary>
    /// Vincula el mensaje de commit con una clave de Jira sin llamar a la API ni modificar incidencias.
    /// </summary>
    public static class JiraIssueCommitMessage
    {
        private static readonly Regex Clave = new Regex(@"^[A-Z][A-Z0-9]{1,9}-[1-9][0-9]{0,8}$",
            RegexOptions.CultureInvariant);

        public static string Crear(string mensaje, string? incidenciaJira)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                throw new ArgumentException("Escribe un mensaje de commit.", nameof(mensaje));
            string resultado = mensaje.Trim();
            if (string.IsNullOrWhiteSpace(incidenciaJira)) return resultado;

            string clave = incidenciaJira.Trim().ToUpperInvariant();
            if (!Clave.IsMatch(clave))
                throw new ArgumentException("La clave Jira debe tener el formato PROY-123.", nameof(incidenciaJira));

            // No añadir dos veces una clave ya presente en el mensaje, incluso en texto normal.
            var coincidencia = new Regex(@"(?<![A-Za-z0-9-])" + Regex.Escape(clave) + @"(?![A-Za-z0-9-])",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return coincidencia.IsMatch(resultado) ? resultado : resultado + "\n\nRefs " + clave;
        }
    }
}
