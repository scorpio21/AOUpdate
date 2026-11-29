using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class ReviewHttpError
    {
        // No se muestra la respuesta completa: podría contener datos privados.
        public static string Formatear(HttpStatusCode estado, bool gitLab, string contenido, string token = "")
        {
            var proveedor = gitLab ? "GitLab" : "GitHub";
            var detalle = ObtenerDetalle(contenido, token);
            if (detalle.Length == 0)
                return $"Error HTTP {(int)estado} en {proveedor}. Comprueba permisos y estado de la solicitud.";
            return $"Error HTTP {(int)estado} en {proveedor}: {detalle}";
        }

        public static async Task<string> DesdeRespuestaAsync(HttpResponseMessage respuesta, bool gitLab,
            string token, CancellationToken ct)
        {
            // Leer solo un cuerpo de tamaño limitado para evitar respuestas enormes.
            string contenido = "";
            try
            {
                var bytes = await respuesta.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
                if (bytes.Length <= 16384) contenido = Encoding.UTF8.GetString(bytes);
            }
            catch (Exception ex) when (ex is not OperationCanceledException) { /* Mantener el código HTTP. */ }
            return Formatear(respuesta.StatusCode, gitLab, contenido, token);
        }

        private static string ObtenerDetalle(string contenido, string token)
        {
            if (string.IsNullOrWhiteSpace(contenido) || contenido.Length > 16384) return "";
            try
            {
                using var doc = JsonDocument.Parse(contenido);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return "";
                var raiz = doc.RootElement;
                var texto = Leer(raiz, "message");
                if (texto.Length == 0) texto = Leer(raiz, "error_description");
                if (texto.Length == 0 && raiz.TryGetProperty("errors", out var errores) && errores.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in errores.EnumerateArray())
                    {
                        if (item.ValueKind == JsonValueKind.Object) texto = Leer(item, "message");
                        if (texto.Length > 0) break;
                    }
                }
                // Ocultar antes de recortar: un token que cruza el límite no debe quedar parcialmente visible.
                if (!string.IsNullOrWhiteSpace(token))
                    texto = texto.Replace(token.Trim(), "[token oculto]", StringComparison.Ordinal);
                // Sin saltos de línea ni caracteres de control.
                var seguro = new StringBuilder();
                foreach (var c in texto)
                {
                    if (seguro.Length == 350) break;
                    if (char.IsControl(c)) seguro.Append(' ');
                    else seguro.Append(c);
                }
                return seguro.ToString().Trim();
            }
            catch (JsonException) { return ""; }
        }
        private static string Leer(JsonElement objeto, string propiedad) =>
            objeto.TryGetProperty(propiedad, out var valor) && valor.ValueKind == JsonValueKind.String
                ? valor.GetString() ?? "" : "";
    }
}
