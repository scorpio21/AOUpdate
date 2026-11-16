using System;

namespace AOUpdate.Core
{
    public static class GitToastPolicy
    {
        // Evita generar un toast por cada línea de progreso o consulta de estado.
        public static bool DebeMostrar(string nivel, string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return false;
            if (nivel == "error") return true;
            if (nivel != "success") return false;
            string t = texto.Trim();
            return t.StartsWith("Cambios subidos correctamente", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Repositorio actualizado", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Ya estabas actualizado", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Repositorio publicado correctamente", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Cambiado a la rama", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Rama creada y seleccionada", StringComparison.OrdinalIgnoreCase)
                || t.StartsWith("Cambios locales descartados correctamente", StringComparison.OrdinalIgnoreCase);
        }

        public static string Resumir(string texto)
        {
            string unaLinea = texto.Trim().Replace('\r', ' ').Replace('\n', ' ');
            return unaLinea.Length > 145 ? unaLinea.Substring(0, 142) + "..." : unaLinea;
        }
    }
}
