using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AOUpdate
{
    // Conserva la semántica, eventos y accesibilidad del CheckBox original.
    public class InterruptorConfiguracion : CheckBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }
            float escala = DeviceDpi / 96f;
            int w = (int)Math.Round(40 * escala), h = (int)Math.Round(20 * escala);
            int y = (Height - h) / 2;
            e.Graphics.Clear(BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool oscuro = BackColor.GetBrightness() < 0.5f;
            Color pista = Checked ? Color.FromArgb(15, 108, 189) : oscuro ? Color.FromArgb(85, 91, 102) : Color.FromArgb(135, 145, 155);
            using var ruta = new GraphicsPath();
            ruta.AddArc(0, y, h, h, 90, 180);
            ruta.AddArc(w - h, y, h, h, 270, 180);
            ruta.CloseFigure();
            using var relleno = new SolidBrush(pista);
            e.Graphics.FillPath(relleno, ruta);
            int margen = Math.Max(2, (int)Math.Round(3 * escala));
            int diametro = h - margen * 2;
            using var pulgar = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(pulgar, Checked ? w - margen - diametro : margen, y + margen, diametro, diametro);
            int inicio = w + (int)Math.Round(10 * escala);
            var area = new Rectangle(inicio, 0, Math.Max(0, Width - inicio), Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, area, Enabled ? ForeColor : SystemColors.GrayText, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, ClientRectangle, ForeColor, BackColor);
        }

        protected override void OnCheckedChanged(EventArgs e) { base.OnCheckedChanged(e); Invalidate(); }
    }
}
