using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>
    /// GroupBox cuyo marco se puede colorear. El nativo lo dibuja con el tema del sistema (gris claro),
    /// ignora FlatStyle y ForeColor y se ve blanco sobre un fondo oscuro. Sin ColorBorde se comporta
    /// como un GroupBox normal; editable desde el diseñador.
    /// </summary>
    public class GroupBoxTema : GroupBox
    {
        private Color? colorBorde;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? ColorBorde
        {
            get => colorBorde;
            set
            {
                if (colorBorde == value) return;
                colorBorde = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (colorBorde is not Color borde || SystemInformation.HighContrast)
            {
                base.OnPaint(e);
                return;
            }
            const TextFormatFlags formato = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.Top;
            var texto = Text ?? "";
            var medida = texto.Length == 0 ? Size.Empty : TextRenderer.MeasureText(e.Graphics, texto, Font, new Size(int.MaxValue, int.MaxValue), formato);
            int y = Math.Max(0, medida.Height / 2);
            int derecha = Width - 1, abajo = Height - 1;
            int inicioTexto = 8, finTexto = medida.Width > 0 ? inicioTexto + medida.Width + 2 : 0;
            using var lapiz = new Pen(borde);
            e.Graphics.DrawLine(lapiz, 0, y, 0, abajo);
            e.Graphics.DrawLine(lapiz, 0, abajo, derecha, abajo);
            e.Graphics.DrawLine(lapiz, derecha, y, derecha, abajo);
            if (medida.Width > 0)
            {
                e.Graphics.DrawLine(lapiz, 0, y, inicioTexto - 2, y);
                if (finTexto < derecha) e.Graphics.DrawLine(lapiz, finTexto, y, derecha, y);
                TextRenderer.DrawText(e.Graphics, texto, Font, new Point(inicioTexto, 0), Enabled ? ForeColor : SystemColors.GrayText, formato);
            }
            else e.Graphics.DrawLine(lapiz, 0, y, derecha, y);
        }
    }
}
