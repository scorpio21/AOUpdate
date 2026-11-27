using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AOUpdate
{
    // Complementa los colores existentes sin crear ni reemplazar controles del diseñador.
    internal static class TemaControlesOscuro
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);
        private static readonly Color Texto = Color.WhiteSmoke;
        private static readonly Color Seleccion = Color.FromArgb(42, 76, 112);
        private static readonly Color Cabecera = Color.FromArgb(59, 68, 82);
        private static readonly Color Inactivo = Color.FromArgb(180, 185, 195);
        private const TextFormatFlags Formato = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        internal static void Aplicar(Control raiz, bool oscuro)
        {
            AplicarDibujo(raiz, oscuro);
            AplicarNativos(raiz, oscuro);
        }

        private static void AplicarDibujo(Control raiz, bool oscuro)
        {
            if (!oscuro || SystemInformation.HighContrast) return;
            foreach (Control control in raiz.Controls)
            {
                switch (control)
                {
                    case ListView lista when lista.View == View.Details && !lista.OwnerDraw:
                        lista.OwnerDraw = true;
                        lista.DrawColumnHeader += DibujarCabecera;
                        lista.DrawItem += (_, e) => { if (lista.View != View.Details) e.DrawDefault = true; };
                        lista.DrawSubItem += DibujarCelda;

                        break;
                    case ComboBox combo when combo.DrawMode == DrawMode.Normal && combo.DropDownStyle == ComboBoxStyle.DropDownList:
                        combo.FlatStyle = FlatStyle.Flat;
                        combo.DrawMode = DrawMode.OwnerDrawFixed;
                        combo.DrawItem += DibujarCombo;

                        break;

                    case Button boton when boton.Image == null && boton.ImageList == null:
                        boton.FlatStyle = FlatStyle.Flat;
                        boton.UseVisualStyleBackColor = false;
                        boton.FlatAppearance.BorderColor = Color.FromArgb(85, 91, 102);
                        boton.Paint -= DibujarDeshabilitado;
                        boton.Paint += DibujarDeshabilitado;
                        boton.EnabledChanged += (_, _) => boton.Invalidate();
                        boton.TextChanged += (_, _) => boton.Invalidate();
                        break;
                }
                AplicarDibujo(control, oscuro);
            }
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int atributo, ref int valor, int tamano);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr ObtenerRectangulo(IntPtr hwnd, int msg, IntPtr indice, ref Rect rect);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetComboBoxInfo(IntPtr hwnd, ref ComboInfo info);
        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left, Top, Right, Bottom;
            public Rectangle Area => Rectangle.FromLTRB(Left, Top, Right, Bottom);
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct ComboInfo
        {
            public int Size;
            public Rect Item, Button;
            public int ButtonState;
            public IntPtr Combo, Edit, List;
        }
        private static readonly ConditionalWeakTable<Control, EstadoNativo> Estados = new();

        // Respeta los controles existentes y restaura el tema del sistema al volver a claro.
        internal static void AplicarNativos(Control raiz, bool oscuro)
        {
            // Krypton dibuja sus propios desplegables; no instalar otro pintor sobre el ComboBox interno.
            if (raiz is Krypton.Toolkit.KryptonComboBox) return;
            oscuro = oscuro && !SystemInformation.HighContrast;
            if (raiz is Form or ListView or TabControl or ComboBox or TextBoxBase or ListBox or TreeView or ScrollBar or Panel)
                Estados.GetValue(raiz, c => new EstadoNativo(c)).Cambiar(oscuro);
            foreach (Control hijo in raiz.Controls) AplicarNativos(hijo, oscuro);
        }

        private sealed class EstadoNativo
        {
            private readonly Control control;
            private readonly SuperficieNativa superficie;
            private bool oscuro;
            internal EstadoNativo(Control control)
            {
                this.control = control;
                superficie = new SuperficieNativa(control);
                control.HandleCreated += (_, _) => Actualizar();
                control.HandleDestroyed += (_, _) => superficie.Desconectar();
                control.Disposed += (_, _) => superficie.Desconectar();
            }
            internal void Cambiar(bool valor)
            {
                oscuro = valor;
                if (control.IsHandleCreated) Actualizar();
            }
            private void Actualizar()
            {
                if (!control.IsHandleCreated || control.IsDisposed) return;
                superficie.Desconectar();
                if (control is Form)
                {
                    int valor = oscuro ? 1 : 0;
                    if (DwmSetWindowAttribute(control.Handle, 20, ref valor, sizeof(int)) != 0)
                        DwmSetWindowAttribute(control.Handle, 19, ref valor, sizeof(int));
                    return;
                }
                SetWindowTheme(control.Handle, oscuro ? "DarkMode_Explorer" : null, null);
                IntPtr destino = control.Handle;
                if (control is ListView lista && lista.View == View.Details)
                {
                    destino = SendMessage(control.Handle, 0x101F, IntPtr.Zero, IntPtr.Zero);
                    if (destino != IntPtr.Zero) SetWindowTheme(destino, oscuro ? "DarkMode_Explorer" : null, null);
                    if (!lista.OwnerDraw) destino = IntPtr.Zero;
                }
                else if (control is not TabControl && control is not ComboBox) destino = IntPtr.Zero;
                if (oscuro && destino != IntPtr.Zero) superficie.AssignHandle(destino);
                control.Invalidate(true);
            }
        }

        // Pinta únicamente los huecos que el dibujo OwnerDraw de WinForms no cubre.
        // No intercepta clics, selección, navegación ni mensajes de teclado.
        private sealed class SuperficieNativa : NativeWindow
        {
            private readonly Control control;
            internal SuperficieNativa(Control control) { this.control = control; }
            internal void Desconectar() { if (Handle != IntPtr.Zero) ReleaseHandle(); }
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != 0x000F || Handle == IntPtr.Zero || control.IsDisposed || SystemInformation.HighContrast) return;
                if (!GetClientRect(Handle, out Rect cliente)) return;
                using var g = Graphics.FromHwnd(Handle);
                if (control is ListView lista)
                {
                    using var hueco = new Region(cliente.Area);
                    for (int i = 0; i < lista.Columns.Count; i++)
                    {
                        Rect r = default;
                        if (ObtenerRectangulo(Handle, 0x1207, (IntPtr)i, ref r) != IntPtr.Zero) hueco.Exclude(r.Area);
                    }
                    using var fondo = new SolidBrush(Cabecera);
                    g.FillRegion(fondo, hueco);
                }
                else if (control is TabControl tabs && tabs.Alignment == TabAlignment.Top && tabs.DrawMode == TabDrawMode.OwnerDrawFixed)
                {
                    // TabControl.BackColor puede devolver SystemColors.Control incluso
                    // después de asignar un color. La página sí conserva la paleta real.
                    Color colorFondo = tabs.SelectedTab?.BackColor ?? tabs.Parent?.BackColor ?? Color.FromArgb(40, 40, 40);
                    using var hueco = new Region(cliente.Area);
                    // La barra de repositorios no contiene contenido visible en sus páginas.
                    if (tabs.Name != "tabsRepositorios") hueco.Exclude(tabs.DisplayRectangle);
                    for (int i = 0; i < tabs.TabCount; i++) hueco.Exclude(tabs.GetTabRect(i));
                    using var fondo = new SolidBrush(colorFondo);
                    g.FillRegion(fondo, hueco);
                    // El borde nativo de cada pestaña puede seguir siendo claro.
                    using var borde = new Pen(Color.FromArgb(85, 91, 102));
                    for (int i = 0; i < tabs.TabCount; i++)
                    {
                        Rectangle r = Rectangle.Intersect(cliente.Area, tabs.GetTabRect(i));
                        if (r.Width > 1 && r.Height > 1)
                            g.DrawRectangle(borde, r.X, r.Y, r.Width - 1, r.Height - 1);
                    }
                }
                else if (control is ComboBox combo && (combo.DropDownStyle == ComboBoxStyle.DropDownList || combo.Name == "cmbRamaPorDefecto"))
                {
                    var info = new ComboInfo { Size = Marshal.SizeOf<ComboInfo>() };
                    if (!GetComboBoxInfo(Handle, ref info)) return;
                    var r = Rectangle.Intersect(cliente.Area, info.Button.Area);
                    if (r.Width < 4 || r.Height < 4) return;
                    using var fondo = new SolidBrush(combo.BackColor);
                    g.FillRectangle(fondo, r);
                    using var lapiz = new Pen(combo.Enabled ? combo.ForeColor : Inactivo, 1.5f);
                    int x = r.Left + r.Width / 2, y = r.Top + r.Height / 2;
                    g.DrawLines(lapiz, new[] { new Point(x - 4, y - 2), new Point(x, y + 2), new Point(x + 4, y - 2) });
                }
            }
        }

        private static void DibujarCabecera(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            var lista = (ListView)sender;
            using var fondo = new SolidBrush(Cabecera);
            e.Graphics.FillRectangle(fondo, e.Bounds);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, lista.Font, Rectangle.Inflate(e.Bounds, -5, 0), Texto, Formato);
            using var borde = new Pen(Color.FromArgb(85, 91, 102));
            e.Graphics.DrawLine(borde, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom);
        }

        private static void DibujarCelda(object sender, DrawListViewSubItemEventArgs e)
        {
            var lista = (ListView)sender;
            if (e.Item == null || e.SubItem == null) return;
            Color fondo = e.Item.Selected ? Seleccion : lista.BackColor;
            using var brocha = new SolidBrush(fondo);
            e.Graphics.FillRectangle(brocha, e.Bounds);
            var rect = Rectangle.Inflate(e.Bounds, -4, 0);
            if (e.ColumnIndex == 0 && lista.SmallImageList is ImageList imagenes)
            {
                int i = string.IsNullOrEmpty(e.Item.ImageKey) ? e.Item.ImageIndex : imagenes.Images.IndexOfKey(e.Item.ImageKey);
                if (i >= 0 && i < imagenes.Images.Count)
                    imagenes.Draw(e.Graphics, rect.Left, rect.Top + (rect.Height - imagenes.ImageSize.Height) / 2, i);
                int espacio = imagenes.ImageSize.Width + 4;
                rect.X += espacio;
                rect.Width -= espacio;
            }
            var alineacion = e.Header.TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : e.Header.TextAlign == HorizontalAlignment.Center ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left;
            if (rect.Width > 0) TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.SubItem.Font ?? lista.Font, rect, lista.Enabled ? Texto : Inactivo, Formato | alineacion);
            if (e.Item.Focused && lista.Focused && e.ColumnIndex == lista.Columns.Count - 1)
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Texto, fondo);
        }

        private static void DibujarCombo(object sender, DrawItemEventArgs e)
        {
            var combo = (ComboBox)sender;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            Color fondo = seleccionado ? Seleccion : combo.BackColor;
            using var brocha = new SolidBrush(fondo);
            e.Graphics.FillRectangle(brocha, e.Bounds);
            string texto = e.Index >= 0 && e.Index < combo.Items.Count ? combo.GetItemText(combo.Items[e.Index]) : combo.Text;
            TextRenderer.DrawText(e.Graphics, texto, combo.Font, Rectangle.Inflate(e.Bounds, -3, 0), combo.Enabled ? Texto : Inactivo, Formato);
            e.DrawFocusRectangle();
        }

        private static void DibujarDeshabilitado(object sender, PaintEventArgs e)
        {
            var boton = (Button)sender;
            if (boton.Enabled || boton.Image != null || boton.ImageList != null) return;
            var rect = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            if (rect.Width <= 0 || rect.Height <= 0) return;
            using var fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, rect);
            TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, rect, Inactivo, Formato | TextFormatFlags.HorizontalCenter);
        }
    }
}
