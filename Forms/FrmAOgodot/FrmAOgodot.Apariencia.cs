using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private AyudaEmergente ayudaConfiguracion;

        private void InicializarIconos()
        {
            iconosModernos = new ImageList();
            iconosModernos.ImageSize = new Size(16, 16);
            iconosModernos.TransparentColor = Color.Transparent;

            iconosModernos.Images.Add("info", CrearIcono(Color.DodgerBlue));
            iconosModernos.Images.Add("success", CrearIcono(Color.Lime));
            iconosModernos.Images.Add("warning", CrearIcono(Color.Orange));
            iconosModernos.Images.Add("error", CrearIcono(Color.Red));
            iconosModernos.Images.Add("folder", CrearIcono(Color.CornflowerBlue));
            iconosModernos.Images.Add("file", CrearIcono(Color.Gray));
            iconosModernos.Images.Add("time", CrearIcono(Color.MediumPurple));
            iconosModernos.Images.Add("size", CrearIcono(Color.SlateGray));
            iconosModernos.Images.Add("salir", CrearIcono(Color.Crimson));
            iconosModernos.Images.Add("line", CrearIcono(Color.DeepSkyBlue));

            lvCambios.SmallImageList = iconosModernos;

            AsignarIconosMenu();
            PrepararAccesoConfiguracion();
        }

        private void AsignarIconosMenu()
        {
            abrirCarpetaDelRepoToolStripMenuItem.ImageKey = "folder";
            elegirRutaDelRepoToolStripMenuItem.ImageKey = "folder";
            salirToolStripMenuItem.ImageKey = "salir";

            comprobarCambiosToolStripMenuItem.ImageKey = "time";
            subirCambiosToolStripMenuItem.ImageKey = "success";
            actualizarAOToolStripMenuItem.ImageKey = "success";
            descartarCambiosLocalesToolStripMenuItem.ImageKey = "error";
            cambiarRamaToolStripMenuItem.ImageKey = "line";
            verCommitsNuevosToolStripMenuItem.ImageKey = "info";
            if (verCommitsRecientesToolStripMenuItem != null)
                verCommitsRecientesToolStripMenuItem.ImageKey = "info";
            crearRepoEnGitHubToolStripMenuItem.ImageKey = "file";

            verLogsToolStripMenuItem.ImageKey = "file";
            limpiarLogsToolStripMenuItem.ImageKey = "error";


            // La marca Checked identifica exclusivamente el tema activo.
            iconosModernosToolStripMenuItem.ImageKey = "info";

            manualToolStripMenuItem.ImageKey = "info";
            acercaDeToolStripMenuItem.ImageKey = "info";
            abrirGitHubDelProyectoToolStripMenuItem.ImageKey = "info";
        }

        private void PrepararAccesoConfiguracion()
        {
            // El nombre del elemento se conserva para no perder sus iconos personalizados.
            var acceso = comfiguraciònAvanzadaToolStripMenuItem;
            var imagen = FrmGestorIconos.ImagenRecurso("IconoConfiguracionVentana");
            if (imagen != null)
            {
                acceso.Image = imagen;
                acceso.DisplayStyle = ToolStripItemDisplayStyle.Image;
                acceso.Text = "Configurar AOUpdate";
            }
            ayudaConfiguracion = new AyudaEmergente(config.ModoOscuro);
            ayudaConfiguracion.SetToolTip(acceso, "Abre la configuración de repositorios, apariencia, seguridad e integraciones.", "Configurar AOUpdate");
            Disposed += (_, _) => { ayudaConfiguracion.Dispose(); imagen?.Dispose(); };
        }

        private Bitmap CrearIcono(Color color)
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, 2, 2, 12, 12);
                }
            }
            return bmp;
        }

        private void AplicarConfiguracion()
        {
            if (config.ModoOscuro)
                SetModoOscuro();
            else
                SetModoClaro();

            AplicarTemaToast();
            AplicarAcentoPersonalizado();
            AplicarEstiloBotonesPrincipales();
            // Evita resaltados blancos con texto blanco en la barra de menús.
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(config.ModoOscuro));

            var imgList = config.IconosModernos ? imageList1 : iconosModernos;

            lvCambios.SmallImageList = imgList;
            menuStrip1.ImageList = imgList;

            archivoToolStripMenuItem.DropDown.ImageList = imgList;
            gitToolStripMenuItem.DropDown.ImageList = imgList;
            herramientasToolStripMenuItem.DropDown.ImageList = imgList;
            aparienciaToolStripMenuItem.DropDown.ImageList = imgList;
            ayudaToolStripMenuItem.DropDown.ImageList = imgList;
            AplicarIconosPersonalizados();
        }

        private void ActualizarIndicadorTema(bool oscuro)
        {


            if (ayudaConfiguracion != null) ayudaConfiguracion.ModoOscuro = oscuro;
            if (ayudaBotonesPrincipales != null) ayudaBotonesPrincipales.ModoOscuro = oscuro;
            cambiarTemaRapidoToolStripMenuItem.Text = oscuro ? "☀ Modo claro" : "☾ Modo oscuro";
            cambiarTemaRapidoToolStripMenuItem.ToolTipText = "Cambiar tema con un clic";
        }

        private void SetModoClaro()
        {
            ActualizarIndicadorTema(false);
            this.BackColor = Color.FromArgb(246, 248, 251);
            this.ForeColor = Color.FromArgb(29, 55, 86);
            lblAppName.ForeColor = Color.FromArgb(29, 55, 86);
            lblRepoActual.ForeColor = Color.FromArgb(29, 55, 86);
            lblActividad.ForeColor = Color.FromArgb(29, 55, 86);
            lblAppSubtitle.ForeColor = Color.FromArgb(97, 111, 128);
            lblRepoCaption.ForeColor = Color.FromArgb(97, 111, 128);
            lblActividadHelp.ForeColor = Color.FromArgb(97, 111, 128);
            lineaCabecera.BackColor = Color.FromArgb(223, 229, 236);
            lineaActividad.BackColor = Color.FromArgb(223, 229, 236);
            menuStrip1.BackColor = Color.FromArgb(246, 248, 251);
            menuStrip1.ForeColor = Color.FromArgb(29, 55, 86);
            // Al cambiar desde modo oscuro, restablecer tambien los submenus.
            // Los controles siguen definidos exclusivamente en FrmAOgodot.Designer.cs.
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                item.ForeColor = menuStrip1.ForeColor;
                item.BackColor = menuStrip1.BackColor;
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.DropDown.BackColor = Color.White;
                    menuItem.DropDown.ForeColor = Color.FromArgb(29, 55, 86);
                    foreach (ToolStripItem subItem in menuItem.DropDownItems)
                    {
                        subItem.BackColor = Color.White;
                        subItem.ForeColor = Color.FromArgb(29, 55, 86);
                    }
                }
            }
            AplicarTemaRepositorios(false);
            AplicarTemaActividad(false);
            lvCambios.BackColor = Color.White;
            lvCambios.ForeColor = Color.Black;

            statusStrip1.BackColor = SystemColors.Control;
            statusStrip1.ForeColor = SystemColors.ControlText;
            foreach (ToolStripItem item in statusStrip1.Items)
            {
                item.ForeColor = SystemColors.ControlText;
            }

            foreach (Control c in barraAcciones.Controls)
                if (c is Button btn) { btn.BackColor = Color.White; btn.ForeColor = Color.FromArgb(29, 55, 86); btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderColor = Color.FromArgb(208, 216, 226); }
            btnActualizar.BackColor = Color.FromArgb(225, 239, 255);
            btnDescartar.ForeColor = Color.FromArgb(150, 47, 47);
            btnCancelarOperacion.BackColor = Color.FromArgb(255, 238, 238);
            btnCancelarOperacion.ForeColor = Color.FromArgb(155, 43, 43);
            AplicarAcentoPersonalizado();
            AplicarEstiloBotonesPrincipales();
            TemaControlesOscuro.AplicarNativos(this, false);
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(false));
            menuStrip1.Invalidate(true);
        }

        private void SetModoOscuro()
        {
            ActualizarIndicadorTema(true);
            var bgOscuro = Color.FromArgb(30, 30, 30);
            var bgSecundario = Color.FromArgb(40, 40, 40);
            var textoClaro = Color.White;
            btnCancelarOperacion.BackColor = Color.FromArgb(85, 43, 43);
            btnCancelarOperacion.ForeColor = Color.White;
            var acento = Color.FromArgb(40, 40, 43);

            this.BackColor = bgOscuro;
            this.ForeColor = textoClaro;
            lblAppName.ForeColor = textoClaro;
            lblRepoActual.ForeColor = textoClaro;
            lblActividad.ForeColor = textoClaro;
            lblAppSubtitle.ForeColor = Color.FromArgb(171, 182, 197);
            lblRepoCaption.ForeColor = Color.FromArgb(171, 182, 197);
            lblActividadHelp.ForeColor = Color.FromArgb(171, 182, 197);
            lineaCabecera.BackColor = Color.FromArgb(65, 70, 80);
            lineaActividad.BackColor = Color.FromArgb(65, 70, 80);

            statusStrip1.BackColor = bgOscuro;
            statusStrip1.ForeColor = textoClaro;
            foreach (ToolStripItem statusItem in statusStrip1.Items)
                statusItem.ForeColor = textoClaro;

            AplicarTemaRepositorios(true);
            AplicarTemaActividad(true);
            lvCambios.BackColor = bgSecundario;
            lvCambios.ForeColor = textoClaro;
            lvCambios.OwnerDraw = false;

            lvCambios.HideSelection = false;
            lvCambios.FullRowSelect = true;
            lvCambios.GridLines = false;

            foreach (Control c in barraAcciones.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = acento;
                    btn.ForeColor = textoClaro;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(85, 91, 102);
                }
            }

            foreach (Control c in this.Controls)
            {
                if (c is MenuStrip menu)
                {
                    menu.BackColor = bgOscuro;
                    menu.ForeColor = textoClaro;
                    menu.RenderMode = ToolStripRenderMode.Professional;
                    foreach (ToolStripItem item in menu.Items)
                    {
                        item.BackColor = bgOscuro;
                        item.ForeColor = textoClaro;
                        if (item is ToolStripMenuItem dropdown)
                        {
                            dropdown.DropDown.BackColor = bgSecundario;
                            dropdown.DropDown.ForeColor = textoClaro;
                            foreach (ToolStripItem subItem in dropdown.DropDownItems)
                            {
                                subItem.BackColor = bgSecundario;
                                subItem.ForeColor = textoClaro;
                            }
                        }
                    }
                }
            }
            AplicarAcentoPersonalizado();
            AplicarEstiloBotonesPrincipales();
            TemaControlesOscuro.AplicarNativos(this, true);
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(true));
            menuStrip1.Invalidate(true);
        }

        // Aplica todos los colores a controles existentes, nunca crea controles nuevos.
        private void AplicarAcentoPersonalizado()
        {
            if (config == null) return;
            // Los Label situados directamente sobre el formulario deben dejar ver
            // el fondo pintado por OnPaintBackground (color o foto de cabecera).
            // WinForms simula la transparencia pintando el fondo del control padre.
            foreach (Label etiqueta in new[] { lblAppName, lblAppSubtitle,
                lblRepoActual, lblRepoCaption, lblActividad, lblActividadHelp })
            {
                etiqueta.BackColor = Color.Transparent;
            }
            lblRepositorios.BackColor = Color.Transparent;
            // Al restablecer la paleta, preservar los colores originales que acaba
            // de aplicar SetModoOscuro/SetModoClaro. No sustituirlos por defaults
            // aproximados (sobre todo el menú y los botones).
            bool hayPersonalizacion =
                AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorFondoPersonalizado).HasValue ||
                AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorPanelPersonalizado).HasValue ||
                AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorTextoPersonalizado).HasValue ||
                AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorAcentoPersonalizado).HasValue;
            if (!hayPersonalizacion)
            {
                AplicarImagenFondoTema();
                if (imagenTemaCargada != null)
                    foreach (var cabecera in new[] { lblAppName, lblAppSubtitle, lblRepoActual,
                        lblRepoCaption }) cabecera.ForeColor = Color.White;
                tabsRepositorios.Invalidate();
                tabsActividad.Invalidate();
                return;
            }
            int? fondo = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorFondoPersonalizado);
            int? panel = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorPanelPersonalizado);
            int? texto = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorTextoPersonalizado);
            int? acento = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config.ColorAcentoPersonalizado);
            Color Convertir(int rgb) => Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
            Color colorPanel = Convertir(panel ?? (config.ModoOscuro ? 0x282828 : 0xFFFFFF));
            Color colorTexto = Convertir(AOUpdate.Core.ThemePalettePolicy.TextoLegibleOAutomatico(
                panel ?? (config.ModoOscuro ? 0x282828 : 0xFFFFFF), texto));
            Color colorFondo = Convertir(fondo ?? (config.ModoOscuro ? 0x1E1E1E : 0xF6F8FB));
            BackColor = colorFondo;
            menuStrip1.BackColor = colorFondo;
            menuStrip1.ForeColor = Convertir(AOUpdate.Core.ThemePalettePolicy.TextoLegibleOAutomatico(
                fondo ?? (config.ModoOscuro ? 0x1E1E1E : 0xF6F8FB), texto));
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                item.BackColor = menuStrip1.BackColor;
                item.ForeColor = menuStrip1.ForeColor;
                if (item is ToolStripMenuItem menu)
                {
                    menu.DropDown.BackColor = colorPanel;
                    menu.DropDown.ForeColor = colorTexto;
                    foreach (ToolStripItem sub in menu.DropDownItems)
                    {
                        sub.BackColor = colorPanel;
                        sub.ForeColor = colorTexto;
                    }
                }
            }
            foreach (var label in new[] { lblAppName, lblActividad, lblRepoActual, lblAppSubtitle,
                lblRepoCaption, lblActividadHelp })
                label.ForeColor = Convertir(AOUpdate.Core.ThemePalettePolicy.TextoLegibleOAutomatico(
                    fondo ?? (config.ModoOscuro ? 0x1E1E1E : 0xF6F8FB), texto));
            panelRepositorios.BackColor = colorPanel;
            panelRepositorios.ForeColor = colorTexto;
            lblRepositorios.ForeColor = colorTexto;
            listaRepositorios.BackColor = colorPanel;
            listaRepositorios.ForeColor = colorTexto;
            tabsRepositorios.BackColor = colorPanel;
            tabsRepositorios.ForeColor = colorTexto;
            tabsActividad.BackColor = colorPanel;
            tabsActividad.ForeColor = colorTexto;
            lvCambios.BackColor = colorPanel;
            lvCambios.ForeColor = colorTexto;
            lvHistorial.BackColor = colorPanel;
            lvHistorial.ForeColor = colorTexto;
            txtConsola.BackColor = colorPanel;
            txtConsola.ForeColor = colorTexto;
            foreach (TabPage page in tabsActividad.TabPages) { page.BackColor = colorPanel; page.ForeColor = colorTexto; }
            foreach (TabPage page in tabsRepositorios.TabPages) { page.BackColor = colorPanel; page.ForeColor = colorTexto; }
            statusStrip1.BackColor = colorFondo;
            statusStrip1.ForeColor = menuStrip1.ForeColor;
            foreach (ToolStripItem item in statusStrip1.Items) item.ForeColor = statusStrip1.ForeColor;
            foreach (Control control in barraAcciones.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = colorPanel;
                    button.ForeColor = colorTexto;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = fondo.HasValue ? colorFondo : (config.ModoOscuro ? Color.DimGray : Color.LightGray);
                }
            }
            foreach (Button button in new[] { btnAgregarRepositorio, btnQuitarRepositorio })
            {
                button.BackColor = colorPanel;
                button.ForeColor = colorTexto;
                button.FlatAppearance.BorderColor = colorFondo;
            }
            if (acento.HasValue)
            {
                Color colorAcento = Convertir(acento.Value);
                btnActualizar.BackColor = colorAcento;
                btnActualizar.ForeColor = Convertir(AOUpdate.Core.ThemeAccentPolicy.TextoContraste(acento.Value));
                btnActualizar.FlatAppearance.BorderColor = colorAcento;
                lineaCabecera.BackColor = colorAcento;
                lineaActividad.BackColor = colorAcento;
            }
            else
            {
                btnActualizar.BackColor = config.ModoOscuro ? Color.FromArgb(60, 60, 60) : Color.FromArgb(225, 239, 255);
                btnActualizar.ForeColor = config.ModoOscuro ? Color.White : Color.FromArgb(29, 55, 86);
            }
            tabsRepositorios.Invalidate();
            tabsActividad.Invalidate();
            AplicarImagenFondoTema();
            menuStrip1.Invalidate(true);
            if (imagenTemaCargada != null)
            {
                foreach (var cabecera in new[] { lblAppName, lblAppSubtitle, lblRepoActual,
                    lblRepoCaption }) cabecera.ForeColor = Color.White;
            }
        }

        // La fotografía queda limitada a una cabecera sobria: nunca ocupa el área de trabajo.
        // Sin controles superpuestos ni fondos dibujados a mano en el diseñador.
        private Bitmap imagenTemaCargada;
        private string rutaImagenTemaCargada = "";

        private void AplicarImagenFondoTema()
        {
            string ruta = config?.ImagenFondoTema ?? "";
            if (string.Equals(ruta, rutaImagenTemaCargada, System.StringComparison.OrdinalIgnoreCase))
                return;

            Bitmap anterior = imagenTemaCargada;
            imagenTemaCargada = null;
            rutaImagenTemaCargada = "";
            anterior?.Dispose();

            if (!string.IsNullOrWhiteSpace(ruta) && AOUpdate.Core.ThemePalettePolicy.ImagenAdmitida(ruta))
            {
                try
                {
                    var archivo = new System.IO.FileInfo(ruta);
                    if (archivo.Exists && archivo.Length <= 8 * 1024 * 1024)
                    {
                        using var original = Image.FromFile(ruta);
                        if ((long)original.Width * original.Height <= 16000000)
                        {
                            imagenTemaCargada = new Bitmap(original);
                            rutaImagenTemaCargada = ruta;
                        }
                    }
                }
                catch (System.Exception ex) when (ex is System.IO.IOException ||
                    ex is System.ArgumentException || ex is System.UnauthorizedAccessException ||
                    ex is System.OutOfMemoryException)
                {
                    // Una imagen no disponible no debe bloquear la aplicación.
                }
            }
            BackgroundImage = null;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            if (imagenTemaCargada == null || menuStrip1 == null || barraAcciones == null)
                return;

            int inicio = menuStrip1.Bottom;
            int alto = System.Math.Max(0, barraAcciones.Bottom - inicio + 8);
            var destino = new Rectangle(0, inicio, ClientSize.Width, alto);
            if (destino.Width <= 0 || destino.Height <= 0)
                return;

            var estado = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(destino);
                // Cover: sin deformar la fotografía al cambiar el tamaño de ventana.
                float escala = System.Math.Max((float)destino.Width / imagenTemaCargada.Width,
                    (float)destino.Height / imagenTemaCargada.Height);
                int ancho = (int)System.Math.Ceiling(imagenTemaCargada.Width * escala);
                int altura = (int)System.Math.Ceiling(imagenTemaCargada.Height * escala);
                var areaImagen = new Rectangle((destino.Width - ancho) / 2,
                    inicio + (destino.Height - altura) / 2, ancho, altura);
                e.Graphics.DrawImage(imagenTemaCargada, areaImagen);
                // Veladura uniforme para que los textos blancos sean legibles.
                using var veladura = new SolidBrush(Color.FromArgb(185, 12, 17, 25));
                e.Graphics.FillRectangle(veladura, destino);
            }
            finally { e.Graphics.Restore(estado); }
        }

        private void ActivarIconosModernos()
        {
            lvCambios.SmallImageList = imageList1;
            menuStrip1.ImageList = imageList1;
            AddLine("info", "Iconos modernos activados (desde diseñador).");
        }
    }
    // Solo personaliza el render del menú; ningún control se crea en tiempo de ejecución.
    internal sealed class TemaMenuColorTable : ProfessionalColorTable
    {
        private readonly bool oscuro;
        public TemaMenuColorTable(bool modoOscuro) { oscuro = modoOscuro; UseSystemColors = false; }
        private Color Resaltado => oscuro ? Color.FromArgb(67, 85, 109) : Color.FromArgb(225, 239, 255);
        public override Color MenuItemSelected => Resaltado;
        public override Color MenuItemSelectedGradientBegin => Resaltado;
        public override Color MenuItemSelectedGradientEnd => Resaltado;
        public override Color MenuItemPressedGradientBegin => Resaltado;
        public override Color MenuItemPressedGradientMiddle => Resaltado;
        public override Color MenuItemPressedGradientEnd => Resaltado;
        public override Color MenuItemBorder => oscuro ? Color.FromArgb(99, 113, 132) : Color.FromArgb(208, 216, 226);
        public override Color MenuBorder => oscuro ? Color.FromArgb(85, 85, 85) : Color.FromArgb(208, 216, 226);
        private Color FondoMenu => oscuro ? Color.FromArgb(40, 40, 40) : Color.White;
        private Color FondoBarra => oscuro ? Color.FromArgb(30, 30, 30) : Color.FromArgb(246, 248, 251);
        public override Color ToolStripDropDownBackground => FondoMenu;
        public override Color ImageMarginGradientBegin => FondoMenu;
        public override Color ImageMarginGradientMiddle => FondoMenu;
        public override Color ImageMarginGradientEnd => FondoMenu;
        public override Color MenuStripGradientBegin => FondoBarra;
        public override Color MenuStripGradientEnd => FondoBarra;
        public override Color ToolStripGradientBegin => FondoBarra;
        public override Color ToolStripGradientMiddle => FondoBarra;
        public override Color ToolStripGradientEnd => FondoBarra;
        public override Color SeparatorDark => oscuro ? Color.FromArgb(75, 75, 75) : Color.FromArgb(208, 216, 226);
        public override Color SeparatorLight => FondoMenu;
    }
}
