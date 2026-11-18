using System;
using System.Globalization;

namespace AOUpdate.Core
{
    /// <summary>Valida el acento guardado sin aceptar nombres, alfa ni cadenas arbitrarias.</summary>
    public static class ThemeAccentPolicy
    {
        public const string Predeterminado = "";
        public static bool TryParse(string value, out int rgb)
        {
            rgb = 0;
            if (value == null || value.Length != 7 || value[0] != '#') return false;
            return int.TryParse(value.Substring(1), NumberStyles.AllowHexSpecifier,
                CultureInfo.InvariantCulture, out rgb) && rgb >= 0 && rgb <= 0xFFFFFF;
        }

        public static string Normalizar(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Predeterminado;
            if (!TryParse(value, out var rgb)) throw new ArgumentException("Utiliza un color hexadecimal #RRGGBB.", nameof(value));
            return "#" + rgb.ToString("X6", CultureInfo.InvariantCulture);
        }

        /// <summary>Texto negro o blanco en función del contraste WCAG con el color de fondo.</summary>
        public static int TextoContraste(int rgb)
        {
            double r = Canal((rgb >> 16) & 255), g = Canal((rgb >> 8) & 255), b = Canal(rgb & 255);
            double luminancia = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            // Elige el contraste mayor: negro (L+0.05)/0.05; blanco 1.05/(L+0.05).
            return luminancia > 0.1791287847 ? 0x000000 : 0xFFFFFF;
        }
        private static double Canal(int c)
        {
            double x = c / 255.0;
            return x <= 0.04045 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4);
        }
    }
}
