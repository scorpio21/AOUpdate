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
        private static readonly Color Rejilla = Color.FromArgb(65, 75, 88);
        private static readonly ConditionalWeakTable<ListView, RejillaTematica> Rejillas = new();
        private static readonly Color Inactivo = Color.FromArgb(180, 185, 195);
        private const TextFormatFlags Formato = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        internal static void Aplicar(Control raiz, bool oscuro)
        {
            AplicarDibujo(raiz, oscuro);
            AplicarBordesTexto(raiz, oscuro);
            AplicarNativos(raiz, oscuro);
        }

        // Cuadros de varias líneas y RichTextBox: borde fino en oscuro y el original al volver a claro.
        // Los de una línea no cambian de borde (ver AplicarBordeTexto).
        private static void AplicarBordesTexto(Control raiz, bool oscuro)
        {
            foreach (Control control in raiz.Controls)
            {
                if (control is TextBoxBase { Multiline: true } caja) AplicarBordeTexto(caja, oscuro);
                AplicarBordesTexto(control, oscuro);
            }
        }

        private sealed class BordeOriginal { internal BorderStyle Valor; }
        private static readonly ConditionalWeakTable<TextBoxBase, BordeOriginal> BordesTexto = new();

        // Un cuadro de texto con borde 3D se ve con un marco blanco en oscuro.
        // - Una línea: conserva su borde y su manejador; el tema nativo DarkMode_CFD oscurece el marco.
        // - Varias líneas: borde fino; RichTextBox: sin borde (su marco 3D no se puede oscurecer). Con tema nativo (barras oscuras); en claro vuelve el borde
        //   original, y no cambia nada si nunca se aplicó el oscuro. Se puede llamar en ambos sentidos.
        internal static void AplicarBordeTexto(TextBoxBase caja, bool oscuro)
        {
            oscuro = oscuro && !SystemInformation.HighContrast;
            if (caja is TextBox { Multiline: false })
            {
                AplicarNativos(caja, oscuro);
                return;
            }
            if (oscuro)
            {
                if (!BordesTexto.TryGetValue(caja, out _)) BordesTexto.Add(caja, new BordeOriginal { Valor = caja.BorderStyle });
                // RichEdit dibuja su propio marco 3D aunque el borde sea fino: solo BorderStyle.None lo quita.
                if (caja.BorderStyle == BorderStyle.Fixed3D) CambiarBorde(caja, caja is RichTextBox ? BorderStyle.None : BorderStyle.FixedSingle);
                AplicarNativos(caja, true);
            }
            else if (BordesTexto.TryGetValue(caja, out var original))
            {
                CambiarBorde(caja, original.Valor);
                AplicarNativos(caja, false);
                BordesTexto.Remove(caja);
            }
        }

        // Cambiar el borde recrea el manejador: se conservan selección, foco y posición de desplazamiento
        // (vertical con EM_LINESCROLL; horizontal con WM_HSCROLL, que EM_LINESCROLL mide en caracteres).
        private static void CambiarBorde(TextBoxBase caja, BorderStyle borde)
        {
            if (caja.BorderStyle == borde) return;
            if (!caja.IsHandleCreated) { caja.BorderStyle = borde; return; }
            int inicio = caja.SelectionStart, largo = caja.SelectionLength;
            bool foco = caja.Focused;
            int linea = (int)SendMessage(caja.Handle, 0x00CE, IntPtr.Zero, IntPtr.Zero);   // EM_GETFIRSTVISIBLELINE
            int horizontal = GetScrollPos(caja.Handle, 0);                                  // SB_HORZ, en píxeles
            caja.BorderStyle = borde;
            caja.Select(inicio, largo);
            if (linea > 0) SendMessage(caja.Handle, 0x00B6, IntPtr.Zero, (IntPtr)linea);   // EM_LINESCROLL
            if (horizontal > 0) SendMessage(caja.Handle, 0x0114, (IntPtr)(4 | (horizontal << 16)), IntPtr.Zero);   // WM_HSCROLL, SB_THUMBPOSITION
            if (foco) caja.Focus();
        }

        // Solo la barra de título del formulario: no toca ningún control interior. Para las ventanas que
        // pintan sus propios colores y no necesitan el tema nativo de listas, desplegables y cuadros.
        internal static void AplicarBarraTitulo(Form formulario, bool oscuro)
        {
            oscuro = oscuro && !SystemInformation.HighContrast;
            // El manejador puede recrearse: se vuelve a fijar cada vez que se crea.
            formulario.HandleCreated += (_, _) => FijarBarraTitulo(formulario.Handle, oscuro);
            if (formulario.IsHandleCreated) FijarBarraTitulo(formulario.Handle, oscuro);
        }

        private static void FijarBarraTitulo(IntPtr manejador, bool oscuro)
        {
            int valor = oscuro ? 1 : 0;
            if (DwmSetWindowAttribute(manejador, 20, ref valor, sizeof(int)) != 0)
                DwmSetWindowAttribute(manejador, 19, ref valor, sizeof(int));
        }

        // Solo los listados que solicitan esta rejilla usan el pintor adicional.
        internal static void AplicarRejilla(ListView lista, bool oscuro)
        {
            bool personalizada = oscuro && !SystemInformation.HighContrast && lista.OwnerDraw;
            if (Rejillas.TryGetValue(lista, out var anterior))
            {
                anterior.Dispose();
                Rejillas.Remove(lista);
            }
            lista.GridLines = !personalizada;
            if (personalizada) Rejillas.Add(lista, new RejillaTematica(lista));
            lista.Invalidate();
        }

        private static void ConfigurarComboOscuro(ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.DrawMode = DrawMode.OwnerDrawFixed;
            combo.DrawItem += DibujarCombo;
        }

        // Para las ventanas con estilo propio (Jira) que no pasan por Aplicar: un desplegable con el dibujo
        // oscuro (elementos y flecha) en lugar del blanco nativo. Seguro de repetir: no añade el pintor dos veces.
        internal static void AplicarComboOscuro(ComboBox combo)
        {
            if (SystemInformation.HighContrast) return;
            if (combo.DrawMode == DrawMode.Normal && combo.DropDownStyle == ComboBoxStyle.DropDownList) ConfigurarComboOscuro(combo);
            AplicarNativos(combo, true);
        }

        private static void ConfigurarListaOscura(ListView lista)
        {
            lista.OwnerDraw = true;
            lista.DrawColumnHeader += DibujarCabecera;
            lista.DrawItem += (_, e) => { if (lista.View != View.Details) e.DrawDefault = true; };
            lista.DrawSubItem += DibujarCelda;
        }

        // Para las ventanas con estilo propio (Jira) que no pasan por Aplicar: solo la cabecera y las celdas de
        // una lista de detalles, más la rejilla propia (la nativa se ve blanca) y el tema nativo oscuro (barras de desplazamiento).
        internal static void AplicarListaOscura(ListView lista)
        {
            if (SystemInformation.HighContrast || lista.View != View.Details) return;
            if (!lista.OwnerDraw) ConfigurarListaOscura(lista);
            AplicarRejilla(lista, true);
            AplicarNativos(lista, true);
        }

        private static void AplicarDibujo(Control raiz, bool oscuro)
        {
            if (!oscuro || SystemInformation.HighContrast) return;
            foreach (Control control in raiz.Controls)
            {
                switch (control)
                {
                    case ListView lista when lista.View == View.Details && !lista.OwnerDraw:
                        ConfigurarListaOscura(lista);
                        break;
                    case ComboBox combo when combo.DrawMode == DrawMode.Normal && combo.DropDownStyle == ComboBoxStyle.DropDownList:
                        ConfigurarComboOscuro(combo);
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
        private static extern int GetScrollPos(IntPtr hwnd, int barra);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr ObtenerRectangulo(IntPtr hwnd, int msg, IntPtr indice, ref Rect rect);
        [DllImport("user32.dll")]
        private static extern int MapWindowPoints(IntPtr origen, IntPtr destino, ref Rect rect, uint puntos);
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
                control.HandleCreated += (_, _) =>
                {
                    // Issue #59: enganchar un ComboBox con autocompletado mientras crea su handle hace que
                    // IAutoComplete2.Init falle (E_INVALIDARG) en el siguiente Items.AddRange.
                    // Se aplica el tema ya, pero la superficie se engancha cuando el handle está asentado.
                    bool combo = control is ComboBox;
                    Actualizar(!combo);
                    if (combo) control.BeginInvoke(new Action(() => Actualizar()));
                };
                control.HandleDestroyed += (_, _) => superficie.Desconectar();
                control.Disposed += (_, _) => superficie.Desconectar();
            }
            internal void Cambiar(bool valor)
            {
                oscuro = valor;
                if (control.IsHandleCreated) Actualizar();
            }
            private void Actualizar(bool enganchar = true)
            {
                if (!control.IsHandleCreated || control.IsDisposed) return;
                superficie.Desconectar();
                if (control is Form)
                {
                    FijarBarraTitulo(control.Handle, oscuro);
                    return;
                }
                // Un cuadro de una línea usa DarkMode_CFD (marco gris oscuro); el resto, DarkMode_Explorer.
                string temaOscuro = control is TextBox { Multiline: false } ? "DarkMode_CFD" : "DarkMode_Explorer";
                SetWindowTheme(control.Handle, oscuro ? temaOscuro : null, null);
                IntPtr destino = control.Handle;
                if (control is ListView lista && lista.View == View.Details)
                {
                    destino = SendMessage(control.Handle, 0x101F, IntPtr.Zero, IntPtr.Zero);
                    if (destino != IntPtr.Zero) SetWindowTheme(destino, oscuro ? "DarkMode_Explorer" : null, null);
                    if (!lista.OwnerDraw) destino = IntPtr.Zero;
                }
                else if (control is not TabControl && control is not ComboBox) destino = IntPtr.Zero;
                if (enganchar && oscuro && destino != IntPtr.Zero) superficie.AssignHandle(destino);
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
                // Editables (DropDown) y no editables (DropDownList) llevan la misma flecha; Simple no tiene botón.
                else if (control is ComboBox combo && combo.DropDownStyle != ComboBoxStyle.Simple)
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

        // Win32 dibuja la zona sin registros; OwnerDraw solo recibe celdas reales.
        // Repintar exclusivamente la zona vacía evita la rejilla nativa blanca.
        private sealed class RejillaTematica : NativeWindow, IDisposable
        {
            private readonly ListView lista;
            internal RejillaTematica(ListView lista)
            {
                this.lista = lista;
                lista.HandleCreated += Conectar;
                lista.HandleDestroyed += Desconectar;
                lista.Disposed += AlDisponer;
                if (lista.IsHandleCreated) Conectar(lista, EventArgs.Empty);
            }
            private void Conectar(object sender, EventArgs e)
            {
                if (Handle == IntPtr.Zero && lista.IsHandleCreated) AssignHandle(lista.Handle);
            }
            private void Desconectar(object sender, EventArgs e)
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
            }
            private void AlDisponer(object sender, EventArgs e) => Dispose();
            public void Dispose()
            {
                lista.HandleCreated -= Conectar;
                lista.HandleDestroyed -= Desconectar;
                lista.Disposed -= AlDisponer;
                Desconectar(lista, EventArgs.Empty);
            }
            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != 0x000F || Handle == IntPtr.Zero || lista.IsDisposed ||
                    SystemInformation.HighContrast || lista.View != View.Details || lista.Columns.Count == 0) return;
                if (!GetClientRect(Handle, out Rect cliente)) return;
                IntPtr cabecera = SendMessage(Handle, 0x101F, IntPtr.Zero, IntPtr.Zero);
                if (cabecera == IntPtr.Zero || !GetClientRect(cabecera, out Rect encabezado)) return;
                MapWindowPoints(cabecera, Handle, ref encabezado, 2);
                int inicio = Math.Max(cliente.Top, encabezado.Bottom);
                int altoFila = 0;
                if (lista.Items.Count > 0)
                {
                    Rectangle ultima = lista.GetItemRect(lista.Items.Count - 1);
                    if (ultima.Height <= 0) return;
                    altoFila = ultima.Height;
                    inicio = Math.Max(inicio, ultima.Bottom);
                }
                if (inicio >= cliente.Bottom) return;
                using var g = Graphics.FromHwnd(Handle);
                var vacio = Rectangle.FromLTRB(cliente.Left, inicio, cliente.Right, cliente.Bottom);
                using var fondo = new SolidBrush(lista.BackColor);
                g.FillRectangle(fondo, vacio);
                using var separador = new Pen(Rejilla);
                for (int i = 0; i < lista.Columns.Count; i++)
                {
                    Rect columna = default;
                    if (ObtenerRectangulo(cabecera, 0x1207, (IntPtr)i, ref columna) == IntPtr.Zero) continue;
                    MapWindowPoints(cabecera, Handle, ref columna, 2);
                    int x = columna.Right - 1;
                    if (x >= cliente.Left && x < cliente.Right)
                        g.DrawLine(separador, x, inicio, x, cliente.Bottom - 1);
                }
                if (altoFila > 0)
                    for (int y = inicio + altoFila - 1; y < cliente.Bottom; y += altoFila)
                        g.DrawLine(separador, cliente.Left, y, cliente.Right - 1, y);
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
            // FillRectangle cubre la rejilla nativa en las filas OwnerDraw.
            // Solo se repone para listados que solicitan rejilla.
            if ((lista.GridLines || Rejillas.TryGetValue(lista, out _)) && e.Bounds.Width > 0 && e.Bounds.Height > 0)
            {
                using var separador = new Pen(Rejilla);
                e.Graphics.DrawLine(separador, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
                e.Graphics.DrawLine(separador, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
            }
            if (e.Item.Focused && lista.Focused && e.ColumnIndex == lista.Columns.Count - 1)
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Texto, fondo);
        }

        private static void DibujarCombo(object sender, DrawItemEventArgs e)
        {
            var combo = (ComboBox)sender;
            // Un desplegable desactivado no se resalta como seleccionado.
            bool seleccionado = combo.Enabled && (e.State & DrawItemState.Selected) != 0;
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
