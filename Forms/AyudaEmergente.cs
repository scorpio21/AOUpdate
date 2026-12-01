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
    private Action liberarMenu;
    private readonly Bitmap iconoAlternativo = SystemIcons.Information.ToBitmap();
    private bool liberado;
    private const TextFormatFlags Formato = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

    internal AyudaEmergente(bool oscuro)
    {
        ModoOscuro = oscuro;
        ayuda.Popup += Preparar;
        ayuda.Draw += Dibujar;
    }

    internal void SetToolTip(Control control, string texto, string titulo = null)
    {
        if (liberado || control.IsDisposed || IconosPersonalizadosVentana.EnDisenador(control)) return;
        entradas[control] = (titulo, texto);
        ayuda.SetToolTip(control, texto);
    }

    // Los elementos de ToolStrip no son Control. Se muestra la misma ayuda
    // sobre su barra propietaria, sin registrar un tooltip para toda la barra.
    internal void SetToolTip(ToolStripMenuItem item, string texto, string titulo)
    {
        if (liberado || item.Owner is not ToolStrip barra || IconosPersonalizadosVentana.EnDisenador(barra)) return;
        liberarMenu?.Invoke();
        entradas[barra] = (titulo, texto);
        imagenesMenu[barra] = () => item.Image;
        var espera = new System.Windows.Forms.Timer { Interval = 500 };
        bool visible = false;
        void Ocultar(object sender, EventArgs e)
        {
            espera.Stop();
            if (visible && !barra.IsDisposed) ayuda.Hide(barra);
            visible = false;
        }
        void Entrar(object sender, EventArgs e)
        {
            Ocultar(sender, e);
            espera.Start();
        }
        void Mostrar(object sender, EventArgs e)
        {
            espera.Stop();
            if (liberado || barra.IsDisposed || !barra.Visible || !item.Enabled || !item.Available) return;
            var punto = barra.PointToClient(Cursor.Position);
            if (!item.Bounds.Contains(punto)) return;
            ayuda.Show(texto, barra, punto.X + Escala(barra, 12), punto.Y + Escala(barra, 20), 9000);
            visible = true;
        }
        item.MouseEnter += Entrar;
        item.MouseLeave += Ocultar;
        void Pulsar(object sender, MouseEventArgs e) => Ocultar(sender, e);
        item.MouseDown += Pulsar;
        item.Click += Ocultar;
        espera.Tick += Mostrar;
        liberarMenu = () =>
        {
            Ocultar(null, EventArgs.Empty);
            item.MouseEnter -= Entrar;
            item.MouseLeave -= Ocultar;
            item.MouseDown -= Pulsar;
            item.Click -= Ocultar;
            espera.Tick -= Mostrar;
            espera.Dispose();
            entradas.Remove(barra);
            imagenesMenu.Remove(barra);
        };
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
        if (control == null || control.IsDisposed) { e.Cancel = true; return; }
        var (titulo, texto) = Obtener(control, ayuda.GetToolTip(control));
        using var fuenteTitulo = new Font(control.Font, FontStyle.Bold);
        using var contexto = control.CreateGraphics();
        int ancho = Escala(control, 300), margen = Escala(control, 12), icono = Escala(control, 24);
        int espacio = Escala(control, 10), separacion = Escala(control, 5);
        int disponible = ancho - 2 * margen - icono - espacio;
        var limite = new Size(disponible, int.MaxValue);
        int altoTitulo = TextRenderer.MeasureText(contexto, titulo, fuenteTitulo, limite, Formato).Height;
        int altoTexto = TextRenderer.MeasureText(contexto, texto, control.Font, limite, Formato).Height;
        e.ToolTipSize = new Size(ancho, 2 * margen + Math.Max(icono, altoTitulo + separacion + altoTexto));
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
        liberarMenu?.Invoke();
        liberarMenu = null;
        ayuda.Dispose();
        iconoAlternativo.Dispose();
        entradas.Clear();
    }
}
