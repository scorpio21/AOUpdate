#nullable enable
using System;

namespace AOUpdate.Core
{
    /// <summary>Evita repetir avisos para un mismo vencimiento durante una ventana.</summary>
    public sealed class TokenExpiryReminder
    {
        private DateTimeOffset? ultimoAviso;

        public string? ObtenerAviso(DateTimeOffset? vencimiento, DateTimeOffset ahoraUtc)
        {
            var mensaje = TokenExpiryPolicy.Aviso(vencimiento, ahoraUtc);
            if (mensaje is null || !vencimiento.HasValue) return null;
            var fecha = vencimiento.Value.ToUniversalTime();
            if (ultimoAviso == fecha) return null;
            ultimoAviso = fecha;
            return mensaje;
        }

        /// <summary>Permite avisar de nuevo al sustituir manualmente la credencial.</summary>
        public void Reiniciar() => ultimoAviso = null;
    }
}
