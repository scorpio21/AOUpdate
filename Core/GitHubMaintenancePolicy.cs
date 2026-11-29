#nullable enable
using System;
using System.Net;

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
