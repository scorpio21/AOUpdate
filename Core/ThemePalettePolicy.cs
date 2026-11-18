using System;

namespace AOUpdate.Core
{
    public static class ThemePalettePolicy
    {
        public static string ValidarColorOpcional(string value)
        {
            return ThemeAccentPolicy.Normalizar(value);
        }

        public static int? ColorRgb(string value)
        {
            return ThemeAccentPolicy.TryParse(value, out int rgb) ? rgb : null;
        }

        public static bool TextoLegible(int fondoRgb, int textoRgb)
        {
            // Contraste WCAG mínimo 4.5:1 para texto de tamaño normal.
            return RelacionContraste(fondoRgb, textoRgb) >= 4.5;
        }

        public static int TextoLegibleOAutomatico(int fondoRgb, int? textoRgb)
        {
            return textoRgb.HasValue && TextoLegible(fondoRgb, textoRgb.Value)
                ? textoRgb.Value : ThemeAccentPolicy.TextoContraste(fondoRgb);
        }

        public static double RelacionContraste(int a, int b)
        {
            double la = Luminancia(a), lb = Luminancia(b);
            return (Math.Max(la, lb) + .05) / (Math.Min(la, lb) + .05);
        }

        private static double Luminancia(int rgb)
        {
            return .2126 * Canal((rgb >> 16) & 255) + .7152 * Canal((rgb >> 8) & 255) + .0722 * Canal(rgb & 255);
        }

        private static double Canal(int v)
        {
            double x = v / 255.0;
            return x <= .04045 ? x / 12.92 : Math.Pow((x + .055) / 1.055, 2.4);
        }

        public static bool ImagenAdmitida(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return false;
            string ext = System.IO.Path.GetExtension(ruta);
            return ext.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                   ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                   ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
        }
    }
}
