using System;
using System.Drawing;
using System.IO;

namespace AOUpdate.Core
{
    /// <summary>Iconos de visibilidad incluidos en el ejecutable, independientes del directorio de trabajo.</summary>
    internal static class TokenVisibilityIcons
    {
        internal static readonly Image Oculto = CrearImagen(Properties.Resources.MonoTokenOculto);
        internal static readonly Image Visible = CrearImagen(Properties.Resources.MonoTokenVisible);

        private static Image CrearImagen(byte[] bytes)
        {
            using var stream = new MemoryStream(bytes, writable: false);
            using var imagen = Image.FromStream(stream);
            // El recurso original es 48x48: ajustarlo para los botones WinForms
            // evita que el dibujo se recorte al usar DPI y temas distintos.
            return new Bitmap(imagen, new Size(26, 26));
        }
    }
}
