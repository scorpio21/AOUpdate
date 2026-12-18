using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate;

/// <summary>Ayuda visual reutilizable. Windows controla la posición junto al puntero.</summary>
internal sealed class AyudaEmergente : IDisposable
{
    private readonly ToolTip ayuda = new()
    {
        OwnerDraw = true, InitialDelay = 500, ReshowDelay = 500, AutoPopDelay = 9000,
        UseAnimation = false, UseFading = false
    };
    private readonly Dictionary<Control, (string Titulo, string Texto)> entradas = new();
    internal bool ModoOscuro { get; set; }
    private readonly Dictionary<Control, Func<Image>> imagenesMenu = new();
    private readonly Dictionary<ToolStripMenuItem, (string Titulo, string Texto)> opcionesMenu = new();
    private readonly List<Action> liberarMenus = new();
    private readonly Dictionary<Control, Action> liberarAnclados = new();
    private readonly Dictionary<Control, Action> cancelarEsperas = new();
    private readonly Dictionary<Control, Action> liberarCiclo = new();
    private readonly Bitmap iconoAlternativo = SystemIcons.Information.ToBitmap();
    private bool liberado;
    private const TextFormatFlags Formato = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

    internal AyudaEmergente(bool oscuro)
    {
        ModoOscuro = oscuro;
        ayuda.Popup += Preparar;
        ayuda.Draw += Dibujar;
    }

    // Hide no basta para las ayudas Show() con temporizador propio. Se cancela
    // también la espera pendiente al ocultar, desactivar o cerrar la ventana.
    private void OcultarControl(Control control)
    {
        if (cancelarEsperas.TryGetValue(control, out var cancelar)) cancelar();
        if (!control.IsDisposed && control.IsHandleCreated) ayuda.Hide(control);
    }

    private bool PuedeMostrar(Control control)
    {
        if (liberado || control.IsDisposed || !control.IsHandleCreated || !control.Visible || !control.Enabled) return false;
        var formulario = control.FindForm();
        return formulario == null || (formulario.Visible && !formulario.IsDisposed &&
            (Form.ActiveForm == formulario || formulario.ContainsFocus));
    }

    private void RegistrarCiclo(Control control)
    {
        if (liberarCiclo.ContainsKey(control)) return;
        Form formulario = null;
        void Ocultar(object sender, EventArgs e) => OcultarControl(control);
        void Cerrar(object sender, FormClosingEventArgs e) => OcultarControl(control);
        void Pulsar(object sender, MouseEventArgs e) => OcultarControl(control);
        void Estado(object sender, EventArgs e)
        {
            if (!control.Visible || !control.Enabled) OcultarControl(control);
        }
        void EstadoFormulario(object sender, EventArgs e)
        {
            if (formulario != null && !formulario.Visible) OcultarControl(control);
        }
        void DesvincularFormulario()
        {
            if (formulario == null) return;
            formulario.Deactivate -= Ocultar;
            formulario.FormClosing -= Cerrar;
            formulario.VisibleChanged -= EstadoFormulario;
            formulario = null;
        }
        void VincularFormulario(object sender, EventArgs e)
        {
            DesvincularFormulario();
            formulario = control.FindForm();
            if (formulario == null) return;
            formulario.Deactivate += Ocultar;
            formulario.FormClosing += Cerrar;
            formulario.VisibleChanged += EstadoFormulario;
        }
        control.ParentChanged += VincularFormulario;
        control.VisibleChanged += Estado;
        control.EnabledChanged += Estado;
        control.HandleDestroyed += Ocultar;
        control.Disposed += Ocultar;
        control.MouseDown += Pulsar;
        VincularFormulario(null, EventArgs.Empty);
        liberarCiclo[control] = () =>
        {
            DesvincularFormulario();
            control.ParentChanged -= VincularFormulario;
            control.VisibleChanged -= Estado;
            control.EnabledChanged -= Estado;
            control.HandleDestroyed -= Ocultar;
            control.Disposed -= Ocultar;
            control.MouseDown -= Pulsar;
        };
    }

    internal void SetToolTip(Control control, string texto, string titulo = null)
    {
        if (liberado || control.IsDisposed || IconosPersonalizadosVentana.EnDisenador(control)) return;
        RegistrarCiclo(control);
        entradas[control] = (titulo, texto);
        ayuda.SetToolTip(control, texto);
    }

    // Los estados largos se posicionan explícitamente junto al puntero, en su monitor.
    internal void SetToolTipAnclado(Control control, string texto, string titulo)
    {
        if (liberado || control.IsDisposed || IconosPersonalizadosVentana.EnDisenador(control)) return;
        RegistrarCiclo(control);
        entradas[control] = (titulo, texto);
        if (liberarAnclados.ContainsKey(control)) { OcultarControl(control); return; }
        var espera = new System.Windows.Forms.Timer { Interval = 500 };
        void Ocultar(object sender, EventArgs e) => OcultarControl(control);
        void Entrar(object sender, EventArgs e) { if (PuedeMostrar(control)) espera.Start(); }
        void Mostrar(object sender, EventArgs e)
        {
            espera.Stop();
            if (!PuedeMostrar(control)) return;
            var cursor = Cursor.Position;
            if (!control.ClientRectangle.Contains(control.PointToClient(cursor))) return;
            var area = Screen.FromPoint(cursor).WorkingArea;
            var tam = Medir(control, entradas[control].Texto);
            int x = Math.Clamp(cursor.X + Escala(control, 12), area.Left, Math.Max(area.Left, area.Right - tam.Width));
            int y = cursor.Y + Escala(control, 20);
            if (y + tam.Height > area.Bottom) y = cursor.Y - tam.Height - Escala(control, 8);
            y = Math.Clamp(y, area.Top, Math.Max(area.Top, area.Bottom - tam.Height));
            var local = control.PointToClient(new Point(x, y));
            ayuda.Show(entradas[control].Texto, control, local.X, local.Y, 9000);
        }
        cancelarEsperas[control] = espera.Stop;
        control.MouseEnter += Entrar;
        control.MouseLeave += Ocultar;
        espera.Tick += Mostrar;
        liberarAnclados[control] = () =>
        {
            Ocultar(null, EventArgs.Empty);
            control.MouseEnter -= Entrar;
            control.MouseLeave -= Ocultar;
            espera.Tick -= Mostrar;
            cancelarEsperas.Remove(control);
            espera.Dispose();
        };
    }

    // Una sola ayuda temática para la celda recortada bajo el puntero.
    // No usa la etiqueta nativa del ListView ni modifica su contenido.
    internal void SetToolTipCeldasRecortadas(ListView lista)
    {
        if (liberado || lista.IsDisposed || IconosPersonalizadosVentana.EnDisenador(lista) || liberarAnclados.ContainsKey(lista)) return;
        RegistrarCiclo(lista);
        lista.ShowItemToolTips = false;
        var espera = new System.Windows.Forms.Timer { Interval = 500 };
        ListViewItem.ListViewSubItem celdaAnterior = null;
        void Ocultar(object sender, EventArgs e)
        {
            OcultarControl(lista);
        }
        ListViewItem.ListViewSubItem Celda(Point punto, out int columna)
        {
            columna = -1;
            if (!lista.ClientRectangle.Contains(punto)) return null;
            var hit = lista.HitTest(punto);
            if (hit.Item == null || hit.SubItem == null) return null;
            columna = hit.Item.SubItems.IndexOf(hit.SubItem);
            if (columna < 0 || columna >= lista.Columns.Count) return null;
            int ancho = TextRenderer.MeasureText(hit.SubItem.Text, hit.SubItem.Font ?? lista.Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
            if (columna == 0 && lista.SmallImageList != null)
                ancho += lista.SmallImageList.ImageSize.Width + Escala(lista, 4);
            if (columna == 0 && lista.CheckBoxes) ancho += Escala(lista, 20);
            return ancho + Escala(lista, 8) > lista.Columns[columna].Width ? hit.SubItem : null;
        }
        void Mover(object sender, MouseEventArgs e)
        {
            var celda = Celda(e.Location, out _);
            if (ReferenceEquals(celda, celdaAnterior)) return;
            Ocultar(sender, e);
            celdaAnterior = celda;
            if (celda != null && PuedeMostrar(lista)) espera.Start();
        }
        void Mostrar(object sender, EventArgs e)
        {
            espera.Stop();
            if (!PuedeMostrar(lista)) return;
            var cursor = Cursor.Position;
            var celda = Celda(lista.PointToClient(cursor), out int columna);
            if (celda == null || !ReferenceEquals(celda, celdaAnterior)) return;
            entradas[lista] = (lista.Columns[columna].Text, celda.Text);
            var area = Screen.FromPoint(cursor).WorkingArea;
            var tam = Medir(lista, celda.Text);
            int x = Math.Clamp(cursor.X + Escala(lista, 12), area.Left, Math.Max(area.Left, area.Right - tam.Width));
            int y = cursor.Y + Escala(lista, 20);
            if (y + tam.Height > area.Bottom) y = cursor.Y - tam.Height - Escala(lista, 8);
            y = Math.Clamp(y, area.Top, Math.Max(area.Top, area.Bottom - tam.Height));
            var local = lista.PointToClient(new Point(x, y));
            ayuda.Show(celda.Text, lista, local.X, local.Y, 9000);
        }
        void Pulsar(object sender, MouseEventArgs e) => Ocultar(sender, e);
        void CambiarAncho(object sender, ColumnWidthChangedEventArgs e) => Ocultar(sender, e);
        cancelarEsperas[lista] = () => { espera.Stop(); celdaAnterior = null; };
        lista.MouseMove += Mover;
        lista.MouseLeave += Ocultar;
        lista.MouseDown += Pulsar;
        lista.MouseWheel += Pulsar;
        lista.VisibleChanged += Ocultar;
        lista.ColumnWidthChanged += CambiarAncho;
        espera.Tick += Mostrar;
        liberarAnclados[lista] = () =>
        {
            Ocultar(null, EventArgs.Empty);
            lista.MouseMove -= Mover;
            lista.MouseLeave -= Ocultar;
            lista.MouseDown -= Pulsar;
            lista.MouseWheel -= Pulsar;
            lista.VisibleChanged -= Ocultar;
            lista.ColumnWidthChanged -= CambiarAncho;
            espera.Tick -= Mostrar;
            cancelarEsperas.Remove(lista);
            espera.Dispose();
            entradas.Remove(lista);
        };
    }

    // Los elementos de ToolStrip no son Control. La ayuda se muestra sobre su barra propietaria
    // (la barra de menús o el desplegable) con el texto y el icono de la opción bajo el puntero.
    // Admite varias opciones por barra (Issue #58): volver a llamar solo cambia el texto.
    internal void SetToolTip(ToolStripMenuItem item, string texto, string titulo)
    {
        if (liberado || item.Owner is ToolStrip propietaria && IconosPersonalizadosVentana.EnDisenador(propietaria)) return;
        bool nueva = !opcionesMenu.ContainsKey(item);
        opcionesMenu[item] = (titulo, texto);
        // Sin la etiqueta nativa de Windows, que tiene otro aspecto.
        item.AutoToolTip = false;
        item.ToolTipText = null;
        if (!nueva) return;
        var espera = new System.Windows.Forms.Timer { Interval = 500 };
        void Preparar(ToolStrip barra)
        {
            RegistrarCiclo(barra);
            entradas[barra] = opcionesMenu[item];
            imagenesMenu[barra] = () => item.Image;
            cancelarEsperas[barra] = espera.Stop;
        }
        void Ocultar(object sender, EventArgs e)
        {
            espera.Stop();
            if (item.Owner is ToolStrip barra) OcultarControl(barra);
        }
        void Entrar(object sender, EventArgs e)
        {
            Ocultar(sender, e);
            if (item.Owner is not ToolStrip barra) return;
            Preparar(barra);
            if (PuedeMostrar(barra)) espera.Start();
        }
        void Mostrar(object sender, EventArgs e)
        {
            espera.Stop();
            if (item.Owner is not ToolStrip barra || !PuedeMostrar(barra) || !item.Enabled || !item.Available) return;
            var punto = barra.PointToClient(Cursor.Position);
            if (!item.Bounds.Contains(punto)) return;
            Preparar(barra);
            ayuda.Show(opcionesMenu[item].Texto, barra, punto.X + Escala(barra, 12), punto.Y + Escala(barra, 20), 9000);
        }
        void Pulsar(object sender, MouseEventArgs e) => Ocultar(sender, e);
        item.MouseEnter += Entrar;
        item.MouseLeave += Ocultar;
        item.MouseDown += Pulsar;
        item.Click += Ocultar;
        espera.Tick += Mostrar;
        liberarMenus.Add(() =>
        {
            Ocultar(null, EventArgs.Empty);
            item.MouseEnter -= Entrar;
            item.MouseLeave -= Ocultar;
            item.MouseDown -= Pulsar;
            item.Click -= Ocultar;
            espera.Tick -= Mostrar;
            espera.Dispose();
        });
    }

    private static int Escala(Control control, int valor) => Math.Max(1, (int)Math.Round(valor * control.DeviceDpi / 96.0));

    private (string Titulo, string Texto) Obtener(Control control, string texto)
    {
        if (!entradas.TryGetValue(control, out var entrada)) entrada = (null, texto);
        var titulo = entrada.Titulo ?? (control is Button ? control.Text.Replace("&", "") : "Información");
        return (string.IsNullOrWhiteSpace(titulo) ? "Información" : titulo, entrada.Texto ?? "");
    }

    private void Preparar(object sender, PopupEventArgs e)
    {
        var control = e.AssociatedControl;
        if (control == null || !PuedeMostrar(control)) { e.Cancel = true; return; }
        e.ToolTipSize = Medir(control, ayuda.GetToolTip(control));
    }

    private Size Medir(Control control, string contenido)
    {
        var (titulo, texto) = Obtener(control, contenido);
        using var fuenteTitulo = new Font(control.Font, FontStyle.Bold);
        using var contexto = control.CreateGraphics();
        int ancho = Escala(control, 300), margen = Escala(control, 12), icono = Escala(control, 24);
        int espacio = Escala(control, 10), separacion = Escala(control, 5);
        int disponible = ancho - 2 * margen - icono - espacio;
        var limite = new Size(disponible, int.MaxValue);
        int altoTitulo = TextRenderer.MeasureText(contexto, titulo, fuenteTitulo, limite, Formato).Height;
        int altoTexto = TextRenderer.MeasureText(contexto, texto, control.Font, limite, Formato).Height;
        return new Size(ancho, 2 * margen + Math.Max(icono, altoTitulo + separacion + altoTexto));
    }

    private void Dibujar(object sender, DrawToolTipEventArgs e)
    {
        var control = e.AssociatedControl;
        if (control == null || control.IsDisposed) return;
        var (titulo, texto) = Obtener(control, e.ToolTipText);
        bool contraste = SystemInformation.HighContrast;
        Color fondo = contraste ? SystemColors.Info : ModoOscuro ? Color.FromArgb(25, 30, 37) : Color.White;
        Color borde = contraste ? SystemColors.InfoText : ModoOscuro ? Color.FromArgb(93, 161, 206) : Color.FromArgb(44, 104, 151);
        Color colorTitulo = contraste ? SystemColors.InfoText : ModoOscuro ? Color.FromArgb(133, 211, 255) : Color.FromArgb(0, 81, 132);
        Color colorTexto = contraste ? SystemColors.InfoText : ModoOscuro ? Color.WhiteSmoke : Color.FromArgb(43, 48, 55);
        using var brocha = new SolidBrush(fondo);
        using var lapiz = new Pen(borde);
        e.Graphics.FillRectangle(brocha, e.Bounds);
        e.Graphics.DrawRectangle(lapiz, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
        int margen = Escala(control, 12), icono = Escala(control, 24), espacio = Escala(control, 10), separacion = Escala(control, 5);
        // Se lee la imagen actual del botón, incluida la elegida en el gestor de iconos.
        var imagen = (control as Button)?.Image ?? (imagenesMenu.TryGetValue(control, out var imagenMenu) ? imagenMenu() : null) ?? iconoAlternativo;
        e.Graphics.DrawImage(imagen, new Rectangle(e.Bounds.X + margen, e.Bounds.Y + margen, icono, icono));
        int x = e.Bounds.X + margen + icono + espacio, y = e.Bounds.Y + margen;
        int ancho = Math.Max(1, e.Bounds.Right - margen - x);
        using var fuenteTitulo = new Font(control.Font, FontStyle.Bold);
        int altoTitulo = TextRenderer.MeasureText(e.Graphics, titulo, fuenteTitulo, new Size(ancho, int.MaxValue), Formato).Height;
        TextRenderer.DrawText(e.Graphics, titulo, fuenteTitulo, new Rectangle(x, y, ancho, altoTitulo), colorTitulo, Formato);
        y += altoTitulo + separacion;
        TextRenderer.DrawText(e.Graphics, texto, control.Font, new Rectangle(x, y, ancho, Math.Max(1, e.Bounds.Bottom - margen - y)), colorTexto, Formato);
    }

    public void Dispose()
    {
        if (liberado) return;
        liberado = true;
        foreach (var control in liberarCiclo.Keys) OcultarControl(control);
        foreach (var liberar in liberarCiclo.Values) liberar();
        liberarCiclo.Clear();
        foreach (var liberar in liberarMenus) liberar();
        liberarMenus.Clear();
        opcionesMenu.Clear();
        imagenesMenu.Clear();
        foreach (var liberar in liberarAnclados.Values) liberar();
        liberarAnclados.Clear();
        cancelarEsperas.Clear();
        ayuda.Dispose();
        iconoAlternativo.Dispose();
        entradas.Clear();
    }
}
