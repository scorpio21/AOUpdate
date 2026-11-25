using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>ComboBox estándar con flecha adaptada al tema oscuro; editable desde el diseñador.</summary>
    public class ComboBoxTemaAnalizador : ComboBox
    {
        private bool temaOscuro;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [DefaultValue(false)]
        public bool TemaOscuro
        {
            get => temaOscuro;
            set
            {
                if (temaOscuro == value) return;
                temaOscuro = value;
                if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime) Invalidate();
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            const int WM_PAINT = 0x000F;
            if (m.Msg != WM_PAINT || !temaOscuro || !IsHandleCreated || IsDisposed ||
                DropDownStyle != ComboBoxStyle.DropDownList || DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            int ancho = SystemInformation.VerticalScrollBarWidth;
            var rect = new Rectangle(ClientSize.Width - ancho - 1, 1, ancho, ClientSize.Height - 2);
            if (rect.Width <= 0 || rect.Height <= 0 || rect.X < 0) return;
            using var g = CreateGraphics();
            using var fondo = new SolidBrush(BackColor);
            g.FillRectangle(fondo, rect);
            int x = rect.Left + rect.Width / 2;
            int y = rect.Top + rect.Height / 2;
            int mitad = Math.Max(3, DeviceDpi * 4 / 96);
            using var flecha = new SolidBrush(Enabled ? ForeColor : Color.FromArgb(174, 181, 193));
            g.FillPolygon(flecha, new[] { new Point(x - mitad, y - 2), new Point(x + mitad, y - 2), new Point(x, y + mitad) });
        }
    }
}
