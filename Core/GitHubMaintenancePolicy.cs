#nullable enable
using System;
using System.Net;
using System.Net.Http;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Permisos orientativos para tokens fine-grained; el servidor decide el acceso real.</summary>
    public static class GitHubMaintenancePolicy
    {
        public enum Operacion { ConsultarActions, BorrarEjecucion, BorrarLogs, ConsultarReleases, ConsultarTags, BorrarRelease, BorrarTag }
        public sealed record Requisito(string Permiso, string Nivel, bool Destructiva);

        public static Requisito Obtener(Operacion operacion) => operacion switch
        {
            Operacion.ConsultarActions => new("Actions", "Read", false),
            Operacion.BorrarEjecucion or Operacion.BorrarLogs => new("Actions", "Write", true),
            Operacion.ConsultarReleases or Operacion.ConsultarTags => new("Contents", "Read", false),
            Operacion.BorrarRelease or Operacion.BorrarTag => new("Contents", "Write", true),
            _ => throw new ArgumentOutOfRangeException(nameof(operacion))
        };

        // Solo categorías cerradas y valores numéricos; nunca mostrar el cuerpo ni cabeceras libres.
        public static async Task<string> DiagnosticarAsync(HttpResponseMessage respuesta, CancellationToken ct = default)
        {
            string baseMensaje = Diagnosticar(respuesta.StatusCode);
            if (respuesta.StatusCode != HttpStatusCode.Forbidden && (int)respuesta.StatusCode != 429) return baseMensaje;
            string motivo = "";
            try
            {
                using var flujo = await respuesta.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                byte[] datos = new byte[16385];
                int leidos = 0;
                while (leidos < datos.Length)
                {
                    int n = await flujo.ReadAsync(datos.AsMemory(leidos), ct).ConfigureAwait(false);
                    if (n == 0) break;
                    leidos += n;
                }
                if (leidos < datos.Length)
                {
                    using var doc = JsonDocument.Parse(datos.AsMemory(0, leidos));
                    if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                    {
                        string texto = m.GetString() ?? "";
                        bool Tiene(string valor) => texto.Contains(valor, StringComparison.OrdinalIgnoreCase);
                        motivo = Tiene("secondary rate limit") ? "GitHub indica un límite secundario." :
                            Tiene("rate limit exceeded") ? "GitHub indica un límite de solicitudes." :
                            Tiene("resource not accessible by personal access token") ? "GitHub indica que el recurso no es accesible mediante este PAT." :
                            Tiene("resource not accessible by integration") ? "GitHub indica que el recurso no es accesible mediante esta integración." :
                            Tiene("saml") || Tiene("single sign-on") ? "GitHub indica una posible restricción SSO/SAML." :
                            Tiene("actions is disabled") || Tiene("actions are disabled") ? "GitHub indica que Actions está deshabilitado." :
                            Tiene("not permitted") || Tiene("insufficient permission") ? "GitHub indica una restricción de permisos." : "";
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException) { }
            string restantes = NumeroCabecera(respuesta, "X-RateLimit-Remaining");
            string espera = NumeroCabecera(respuesta, "Retry-After");
            if (motivo.Length == 0 && restantes == "0") motivo = "El límite primario informado está agotado.";
            return baseMensaje + (motivo.Length == 0 ? " GitHub no proporcionó un motivo reconocido." : " " + motivo) +
                (restantes.Length == 0 ? "" : " Solicitudes restantes: " + restantes + ".") +
                (espera.Length == 0 ? "" : " Espera indicada: " + espera + " s.");
        }

        private static string NumeroCabecera(HttpResponseMessage respuesta, string nombre) =>
            respuesta.Headers.TryGetValues(nombre, out var valores) &&
            long.TryParse(valores.FirstOrDefault(), NumberStyles.None, CultureInfo.InvariantCulture, out long numero) && numero >= 0
                ? numero.ToString(CultureInfo.InvariantCulture) : "";

        // No inferir permisos efectivos, existencia del recurso ni caducidad del token.
        // No aceptar cuerpo, URL, cabeceras ni excepciones libres en este diagnóstico.
        public static string Diagnosticar(HttpStatusCode estado) => estado switch
        {
            HttpStatusCode.Unauthorized => "HTTP 401: GitHub rechazó la credencial. Comprueba si es válida.",
            HttpStatusCode.Forbidden => "HTTP 403: acceso denegado. Comprueba permisos, políticas y límites de la API.",
            HttpStatusCode.NotFound => "HTTP 404: recurso inexistente o no accesible con esta credencial.",
            HttpStatusCode.Conflict => "HTTP 409: conflicto. Actualiza el estado antes de repetir la operación.",
            HttpStatusCode.UnprocessableEntity => "HTTP 422: GitHub no pudo procesar la solicitud. Revisa los datos y el estado.",
            (HttpStatusCode)429 => "HTTP 429: límite de solicitudes. Consulta de nuevo más tarde.",
            _ => $"HTTP {(int)estado}: resultado no confirmado. Consulta el estado antes de repetir una escritura."
        };
    }
}
