using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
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
            comfiguraciònAvanzadaToolStripMenuItem.ImageKey = "size";

            modoClaroToolStripMenuItem.ImageKey = "success";
            modoOscuroToolStripMenuItem.ImageKey = "success";
            iconosModernosToolStripMenuItem.ImageKey = "info";

            acercaDeToolStripMenuItem.ImageKey = "info";
            abrirGitHubDelProyectoToolStripMenuItem.ImageKey = "info";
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

            var imgList = config.IconosModernos ? imageList1 : iconosModernos;
            
            lvCambios.SmallImageList = imgList;
            menuStrip1.ImageList = imgList;

            archivoToolStripMenuItem.DropDown.ImageList = imgList;
            gitToolStripMenuItem.DropDown.ImageList = imgList;
            herramientasToolStripMenuItem.DropDown.ImageList = imgList;
            aparienciaToolStripMenuItem.DropDown.ImageList = imgList;
            ayudaToolStripMenuItem.DropDown.ImageList = imgList;
        }

        private void SetModoClaro()
        {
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
        }

        private void SetModoOscuro()
        {
            var bgOscuro = Color.FromArgb(30, 30, 30);
            var bgSecundario = Color.FromArgb(40, 40, 40);
            var textoClaro = Color.White;
            btnCancelarOperacion.BackColor = Color.FromArgb(85, 43, 43);
            btnCancelarOperacion.ForeColor = Color.White;
            var acento = Color.FromArgb(60, 60, 60);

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
                    btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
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
                            foreach (ToolStripItem subItem in dropdown.DropDownItems)
                            {
                                subItem.BackColor = bgSecundario;
                                subItem.ForeColor = textoClaro;
                            }
                        }
                    }
                }
            }
        }

        private void ActivarIconosModernos()
        {
            lvCambios.SmallImageList = imageList1;
            menuStrip1.ImageList = imageList1;
            AddLine("info", "Iconos modernos activados (desde diseñador).");
        }
    }
}
