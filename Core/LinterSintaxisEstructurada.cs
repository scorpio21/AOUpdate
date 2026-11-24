#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Xml;

namespace AOUpdate.Core
{
    /// <summary>
    /// Validación local de sintaxis JSON y XML. No ejecuta código ni carga recursos XML externos.
    /// No sustituye a linters de estilo ni valida esquemas JSON/XML.
    /// </summary>
    public static class LinterSintaxisEstructurada
    {
        public static IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Analizar(string archivo, string texto)
        {
            if (archivo is null) throw new ArgumentNullException(nameof(archivo));
            if (texto is null) throw new ArgumentNullException(nameof(texto));

            var extension = Path.GetExtension(archivo);
            if (extension.Equals(".json", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using var documento = JsonDocument.Parse(texto, new JsonDocumentOptions
                    {
                        AllowTrailingCommas = false,
                        CommentHandling = JsonCommentHandling.Disallow,
                        MaxDepth = 64
                    });
                }
                catch (JsonException error)
                {
                    var linea = error.LineNumber.GetValueOrDefault() + 1;
                    // El texto de JsonException puede contener fragmentos del documento;
                    // mostrar solo una descripción controlada sin reproducir contenido sensible.
                    return new[] { new AnalizadorCodigoBasico.Hallazgo(
                        archivo, LimitarLinea(linea), "JSON_INVALIDO",
                        $"Sintaxis JSON inválida (columna {error.BytePositionInLine.GetValueOrDefault() + 1}).") };
                }
            }
            else if (extension.Equals(".xml", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var opciones = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Prohibit,
                        XmlResolver = null,
                        MaxCharactersInDocument = 1024 * 1024,
                        IgnoreWhitespace = false
                    };
                    using var lectorTexto = new StringReader(texto);
                    using var lectorXml = XmlReader.Create(lectorTexto, opciones);
                    while (lectorXml.Read()) { }
                }
                catch (XmlException error)
                {
                    return new[] { new AnalizadorCodigoBasico.Hallazgo(
                        archivo, LimitarLinea(error.LineNumber), "XML_INVALIDO",
                        "XML mal formado o con una declaración DTD no permitida.") };
                }
            }
            return Array.Empty<AnalizadorCodigoBasico.Hallazgo>();
        }

        private static int LimitarLinea(long linea) => (int)Math.Clamp(linea, 1L, int.MaxValue);
    }
}
