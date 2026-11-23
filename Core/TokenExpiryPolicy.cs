#nullable enable
using System;
using System.Globalization;
using System.Net.Http;

namespace AOUpdate.Core
{
    /// <summary>Extrae fechas de vencimiento comunicadas por GitHub sin inspeccionar ni guardar el token.</summary>
    public static class TokenExpiryPolicy
    {
        private const string CabeceraGitHub = "GitHub-Authentication-Token-Expiration";

        public static DateTimeOffset? LeerGitHub(HttpResponseMessage respuesta, bool tieneToken)
        {
            if (respuesta is null) throw new ArgumentNullException(nameof(respuesta));
            if (!tieneToken || !respuesta.IsSuccessStatusCode ||
                !respuesta.Headers.TryGetValues(CabeceraGitHub, out var valores)) return null;
            foreach (var valor in valores)
                if (DateTimeOffset.TryParse(valor, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var fecha))
                    return fecha;
            return null;
        }

        public static string? Aviso(DateTimeOffset? vencimiento, DateTimeOffset ahoraUtc, int diasAviso = 14)
        {
            if (!vencimiento.HasValue) return null;
            if (diasAviso < 0 || diasAviso > 365) throw new ArgumentOutOfRangeException(nameof(diasAviso));
            var diasRestantes = (vencimiento.Value.ToUniversalTime().Date - ahoraUtc.ToUniversalTime().Date).TotalDays;
            if (diasRestantes > diasAviso) return null;
            string fecha = vencimiento.Value.ToUniversalTime().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (diasRestantes < 0) return $"GitHub indica que el token venció el {fecha}. Comprueba tu credencial.";
            if (diasRestantes == 0) return $"GitHub indica que el token vence hoy ({fecha}). Actualízalo desde GitHub.";
            return $"GitHub indica que el token vence el {fecha} (faltan {(int)diasRestantes} días). Prepara uno nuevo.";
        }
    }
}
