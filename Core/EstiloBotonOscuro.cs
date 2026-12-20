using System;
using System.Drawing;

namespace AOUpdate.Core
{
    // Colores de los botones de las ventanas con tema propio (Jira y similares); sin WinForms.
    // Un botón desactivado pierde su color de acento: texto gris claro sobre verde o azul
    // apenas se distinguía del fondo.
    internal static class EstiloBotonOscuro
    {
        internal static readonly Color Fondo = Color.FromArgb(12, 24, 43);
        internal static readonly Color Panel = Color.FromArgb(23, 40, 64);
        internal static readonly Color Campo = Color.FromArgb(32, 53, 80);
        internal static readonly Color Borde = Color.FromArgb(51, 120, 163);
        internal static readonly Color Azul = Color.FromArgb(22, 135, 218);
        internal static readonly Color Verde = Color.FromArgb(39, 170, 117);
        internal static readonly Color Rojo = Color.FromArgb(190, 72, 83);
        internal static readonly Color Texto = Color.FromArgb(236, 245, 253);
        internal static readonly Color Tenue = Color.FromArgb(171, 201, 222);
        internal static readonly Color TextoDeshabilitado = Color.FromArgb(180, 185, 195);

        // tipo: "primary", "success", "danger"; cualquier otro (incluido "") es un botón neutro.
        internal static Color FondoBoton(string tipo, bool habilitado)
        {
            if (!habilitado) return Campo;
            return tipo switch
            {
                "primary" => Azul,
                "success" => Verde,
                "danger" => Rojo,
                _ => Campo
            };
        }

        // Relación de contraste WCAG 2.x entre dos colores opacos (de 1 a 21).
        internal static double Contraste(Color a, Color b)
        {
            double la = Luminancia(a), lb = Luminancia(b);
            return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
        }

        private static double Luminancia(Color c) =>
            0.2126 * Lineal(c.R) + 0.7152 * Lineal(c.G) + 0.0722 * Lineal(c.B);

        private static double Lineal(byte canal)
        {
            double v = canal / 255.0;
            return v <= 0.03928 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }
    }
}
