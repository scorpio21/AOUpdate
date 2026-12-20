using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    internal static class IconosBotonesSecundarios
    {
        private sealed class Estado
        {
            internal Image Original;
            internal ImageList Lista;
            internal string Clave;
            internal int Indice;
            internal ContentAlignment Alineacion;
            internal TextImageRelation Relacion;
            internal Bitmap Personalizado;
        }

        private static readonly ConditionalWeakTable<Button, Estado> Estados = new();

        internal static void Aplicar(Form formulario, Dictionary<string, string> preferencias, string tipoDestino = null)
        {
            string tipo = tipoDestino ?? formulario.GetType().Name;
            foreach (var destino in DestinosIconos.BotonesSecundarios.Where(d => d.Tipo == tipo))
            {
                if (formulario.Controls.Find(destino.Control, true).FirstOrDefault() is not Button boton || boton.IsDisposed)
                    continue;
                DarFormaRedondeada(boton);
                Bitmap nueva = null;
                if (preferencias.TryGetValue(destino.Id, out var clave))
                    nueva = CargarImagen(clave);
                if (nueva == null && destino.IconoPredeterminado != null)
                    nueva = CargarImagen(destino.IconoPredeterminado);
                if (nueva == null && !Estados.TryGetValue(boton, out _)) continue;
                var estado = Estados.GetValue(boton, b =>
                {
                    var original = new Estado
                    {
                        Original = b.Image, Lista = b.ImageList, Clave = b.ImageKey,
                        Indice = b.ImageIndex, Alineacion = b.ImageAlign, Relacion = b.TextImageRelation
                    };
                    b.Disposed += (_, _) => { original.Personalizado?.Dispose(); Estados.Remove(b); };
                    b.Paint += DibujarDeshabilitado;
                    return original;
                });
                var anterior = estado.Personalizado;
                if (nueva == null)
                {
                    boton.Image = null;
                    boton.ImageList = estado.Lista;
                    if (estado.Lista != null && !string.IsNullOrEmpty(estado.Clave)) boton.ImageKey = estado.Clave;
                    else if (estado.Lista != null && estado.Indice >= 0) boton.ImageIndex = estado.Indice;
                    else boton.Image = estado.Original;
                    boton.ImageAlign = estado.Alineacion;
                    boton.TextImageRelation = estado.Relacion;
                }
                else
                {
                    boton.Image = nueva;
                    boton.ImageAlign = ContentAlignment.MiddleCenter;
                    boton.TextImageRelation = TextImageRelation.ImageBeforeText;
                }
                estado.Personalizado = nueva;
                anterior?.Dispose();
                boton.Invalidate();
            }
        }

        // Issue #56: la misma forma redondeada que los botones principales también en las ventanas
        // con tema propio. Las que ya la tienen (TemaConfiguracion) conservan sus colores de estado.
        private static void DarFormaRedondeada(Button boton)
        {
            if (boton.Region != null || SystemInformation.HighContrast) return;
            if (boton.FlatStyle != FlatStyle.Flat)
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
            }
            if (boton.FlatAppearance.BorderColor.IsEmpty) boton.FlatAppearance.BorderColor = Mezclar(boton, 0.30f);
            TemaConfiguracion.AplicarFormaBoton(boton, Mezclar(boton, 0.10f), Mezclar(boton, 0.18f));
        }

        private static Color Mezclar(Button boton, float proporcion) => Color.FromArgb(
            (int)(boton.BackColor.R + (boton.ForeColor.R - boton.BackColor.R) * proporcion),
            (int)(boton.BackColor.G + (boton.ForeColor.G - boton.BackColor.G) * proporcion),
            (int)(boton.BackColor.B + (boton.ForeColor.B - boton.BackColor.B) * proporcion));

        private static Bitmap CargarImagen(string clave)
        {
            using var icono = FrmGestorIconos.IconoRecurso(clave);
            if (icono == null) return null;
            using var pequeno = new Icon(icono, 16, 16);
            return pequeno.ToBitmap();
        }

        private static void DibujarDeshabilitado(object sender, PaintEventArgs e)
        {
            var boton = (Button)sender;
            if (boton.Enabled || SystemInformation.HighContrast || boton.BackColor.GetBrightness() >= 0.45f ||
                !Estados.TryGetValue(boton, out var estado) || estado.Personalizado == null) return;
            var area = Rectangle.Inflate(boton.ClientRectangle, -3, -3);
            if (area.Width <= 0 || area.Height <= 0) return;
            using var fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, area);
            var formato = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
            var tamano = TextRenderer.MeasureText(boton.Text, boton.Font);
            int ancho = Math.Min(area.Width, tamano.Width + 20);
            int x = area.X + (area.Width - ancho) / 2;
            ControlPaint.DrawImageDisabled(e.Graphics, estado.Personalizado, x, area.Y + (area.Height - 16) / 2, boton.BackColor);
            var texto = new Rectangle(x + 20, area.Y, Math.Max(0, ancho - 20), area.Height);
            if (texto.Width > 0)
                TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, texto, EstiloBotonOscuro.TextoDeshabilitado, formato);
        }
    }
}
