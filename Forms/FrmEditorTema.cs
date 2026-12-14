using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmEditorTema : Form
    {
        private readonly bool oscuro;
        private readonly ThemeProfileStore perfiles = ThemeProfileStore.UsuarioActual();
        public string ColorSeleccionado { get; private set; }
        public string ColorFondo { get; private set; }
        public string ColorPanel { get; private set; }
        public string ColorTexto { get; private set; }
        public string RutaImagen { get; private set; }

        public FrmEditorTema(string acento, string fondo, string panel, string texto, string imagen, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            oscuro = modoOscuro;
            ColorSeleccionado = ValorSeguro(acento);
            ColorFondo = ValorSeguro(fondo);
            ColorPanel = ValorSeguro(panel);
            ColorTexto = ValorSeguro(texto);
            RutaImagen = imagen ?? "";
            AplicarTemaVentana();
            TemaControlesOscuro.Aplicar(this, oscuro);
            ActualizarMuestra();
            RecargarPerfiles();
        }

        private static string ValorSeguro(string valor) => ThemeAccentPolicy.TryParse(valor, out _)
            ? ThemeAccentPolicy.Normalizar(valor) : "";

        private void AplicarTemaVentana()
        {
            BackColor = oscuro ? Color.FromArgb(30, 30, 30) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.White : Color.FromArgb(29, 55, 86);
            lblTitulo.ForeColor = ForeColor;
            foreach (var l in new[] { lblAcento, lblFondo, lblPanel, lblTexto, lblImagen }) l.ForeColor = ForeColor;
            lblDescripcion.ForeColor = ForeColor;
            lblPerfiles.ForeColor = ForeColor;
            lblAviso.ForeColor = ForeColor;
            foreach (Button btn in new[] { btnGuardar, btnCancelar, btnImagen, btnPredeterminado, btnQuitarImagen })
            {
                btn.UseVisualStyleBackColor = false;
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = oscuro ? Color.FromArgb(58, 58, 58) : Color.White;
                btn.ForeColor = ForeColor;
                btn.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(90, 90, 90) : Color.FromArgb(208, 216, 226);
            }
            txtImagen.BackColor = oscuro ? Color.FromArgb(52, 52, 52) : Color.White;
            txtImagen.ForeColor = ForeColor;
            txtNombrePerfil.BackColor = cboPerfiles.BackColor = txtImagen.BackColor;
            txtNombrePerfil.ForeColor = cboPerfiles.ForeColor = ForeColor;
            foreach (Button btn in new[] { btnGuardarPerfil, btnCargarPerfil, btnEliminarPerfil })
            {
                btn.UseVisualStyleBackColor = false;
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = oscuro ? Color.FromArgb(58, 58, 58) : Color.White;
                btn.ForeColor = ForeColor;
            }
        }

        private static Color ColorDesdeRgb(int rgb) => Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);

        private void ActualizarMuestra()
        {
            int fondo = ThemePalettePolicy.ColorRgb(ColorFondo) ?? (oscuro ? 0x1E1E1E : 0xF6F8FB);
            int panel = ThemePalettePolicy.ColorRgb(ColorPanel) ?? (oscuro ? 0x282828 : 0xFFFFFF);
            int texto = ThemePalettePolicy.TextoLegibleOAutomatico(panel, ThemePalettePolicy.ColorRgb(ColorTexto));
            panelMuestra.BackColor = ColorDesdeRgb(panel);
            lblMuestra.ForeColor = ColorDesdeRgb(texto);
            lblMuestra.Text = $"Vista previa del panel · Fondo {ColorFondo.DefaultIfEmpty(oscuro ? "#1E1E1E" : "#F6F8FB")}";
            txtImagen.Text = RutaImagen;
            MostrarBoton(btnAcento, "Acento", ColorSeleccionado, oscuro ? 0x334AEA : 0xE1EFFF);
            MostrarBoton(btnFondo, "Fondo", ColorFondo, fondo);
            MostrarBoton(btnPanel, "Panel", ColorPanel, panel);
            MostrarBoton(btnTexto, "Texto", ColorTexto, texto);
            if (File.Exists(RutaImagen))
                lblAviso.Text = "Imagen seleccionada: se verá detrás de las zonas libres; los paneles opacos protegen la lectura.";
            else
                lblAviso.Text = "Sin imagen: el fondo será un color sólido. Los paneles mantienen contraste legible.";
        }

        private void MostrarBoton(Button boton, string etiqueta, string valor, int predeterminado)
        {
            int rgb = ThemePalettePolicy.ColorRgb(valor) ?? predeterminado;
            boton.BackColor = ColorDesdeRgb(rgb);
            boton.ForeColor = ColorDesdeRgb(ThemeAccentPolicy.TextoContraste(rgb));
            boton.Text = etiqueta + ": " + (valor.Length == 0 ? "Predeterminado" : valor);
        }

        private void Elegir(ref string valor)
        {
            int rgb = ThemePalettePolicy.ColorRgb(valor) ?? 0x3388DD;
            dialogoColor.Color = ColorDesdeRgb(rgb);
            dialogoColor.FullOpen = true;
            if (dialogoColor.ShowDialog(this) != DialogResult.OK) return;
            valor = $"#{dialogoColor.Color.R:X2}{dialogoColor.Color.G:X2}{dialogoColor.Color.B:X2}";
            ActualizarMuestra();
        }

        private void btnAcento_Click(object sender, EventArgs e) { string s = ColorSeleccionado; Elegir(ref s); ColorSeleccionado = s; ActualizarMuestra(); }
        private void btnFondo_Click(object sender, EventArgs e) { string s = ColorFondo; Elegir(ref s); ColorFondo = s; ActualizarMuestra(); }
        private void btnPanel_Click(object sender, EventArgs e) { string s = ColorPanel; Elegir(ref s); ColorPanel = s; ActualizarMuestra(); }
        private void btnTexto_Click(object sender, EventArgs e) { string s = ColorTexto; Elegir(ref s); ColorTexto = s; ActualizarMuestra(); }
        private void btnImagen_Click(object sender, EventArgs e)
        {
            if (dialogoImagen.ShowDialog(this) != DialogResult.OK) return;
            string ruta = dialogoImagen.FileName;
            try
            {
                if (!ThemePalettePolicy.ImagenAdmitida(ruta) || new FileInfo(ruta).Length > 8 * 1024 * 1024)
                    throw new ArgumentException("Selecciona un JPG o PNG de máximo 8 MB.");
                using (var imagen = Image.FromFile(ruta))
                    if ((long)imagen.Width * imagen.Height > 16000000) throw new ArgumentException("Imagen demasiado grande (máximo 16 MP).");
                RutaImagen = ruta;
                ActualizarMuestra();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is OutOfMemoryException || ex is UnauthorizedAccessException)
            {
                FrmDialogoTematico.Mostrar(this, ex.Message, "Imagen no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void RecargarPerfiles(string seleccionar = null)
        {
            try
            {
                cboPerfiles.Items.Clear();
                foreach (var perfil in perfiles.Listar()) cboPerfiles.Items.Add(perfil.Nombre);
                if (!string.IsNullOrEmpty(seleccionar)) cboPerfiles.SelectedItem = seleccionar;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                FrmDialogoTematico.Mostrar(this, ex.Message, "Temas guardados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void cboPerfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPerfiles.SelectedItem is string nombre) txtNombrePerfil.Text = nombre;
        }
        private void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombrePerfil.Text.Trim();
                if (cboPerfiles.Items.Contains(nombre) && FrmDialogoTematico.Mostrar(this,
                    "¿Sobrescribir el tema existente?", "Guardar tema", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;
                perfiles.Guardar(new ThemeProfile { Nombre = nombre, Acento = ColorSeleccionado,
                    Fondo = ColorFondo, Panel = ColorPanel, Texto = ColorTexto, Imagen = RutaImagen });
                RecargarPerfiles(nombre);
                lblAviso.Text = "Tema guardado: " + nombre + ". Pulsa Guardar para aplicarlo a AOUpdate.";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is InvalidOperationException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Guardar tema", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnCargarPerfil_Click(object sender, EventArgs e)
        {
            if (cboPerfiles.SelectedItem is not string nombre) return;
            try
            {
                var perfil = perfiles.Obtener(nombre);
                ColorSeleccionado = perfil.Acento;
                ColorFondo = perfil.Fondo;
                ColorPanel = perfil.Panel;
                ColorTexto = perfil.Texto;
                RutaImagen = perfil.Imagen;
                ActualizarMuestra();
                lblAviso.Text = "Tema cargado: " + nombre + ". Pulsa Guardar para aplicarlo.";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is InvalidDataException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Cargar tema", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnEliminarPerfil_Click(object sender, EventArgs e)
        {
            if (cboPerfiles.SelectedItem is not string nombre) return;
            if (FrmDialogoTematico.Mostrar(this, "¿Eliminar el tema '" + nombre + "'?", "Eliminar tema",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { perfiles.Eliminar(nombre); RecargarPerfiles(); txtNombrePerfil.Clear(); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Eliminar tema", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnQuitarImagen_Click(object sender, EventArgs e) { RutaImagen = ""; ActualizarMuestra(); }
        private void btnPredeterminado_Click(object sender, EventArgs e)
        {
            ColorSeleccionado = ColorFondo = ColorPanel = ColorTexto = RutaImagen = "";
            ActualizarMuestra();
        }
    }

    internal static class ThemeEditorStringExtensions
    {
        public static string DefaultIfEmpty(this string text, string fallback) => string.IsNullOrEmpty(text) ? fallback : text;
    }
}
