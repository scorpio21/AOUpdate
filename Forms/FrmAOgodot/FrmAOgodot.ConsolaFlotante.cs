using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private FrmConsolaFlotante ventanaConsola;

        private void menuActividad_Opening(object sender, CancelEventArgs e)
        {
            // El menú contextual sólo tiene sentido si la pestaña Consola Git sigue acoplada.
            menuDesacoplarConsola.Enabled =
                ventanaConsola == null && tabsActividad.TabPages.Contains(tabConsola);
            // Sin esto el menú usa los colores del sistema y en tema oscuro sale claro con texto negro (Issue #47).
            menuActividad.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(config.ModoOscuro));
            // El renderizador solo pinta fondos: el texto toma el color que el tema dio al menú Archivo.
            menuActividad.ForeColor = menuDesacoplarConsola.ForeColor = abrirCarpetaDelRepoToolStripMenuItem.ForeColor;
        }

        private void menuDesacoplarConsola_Click(object sender, EventArgs e) => AbrirConsolaFlotante();

        private void AbrirConsolaFlotante()
        {
            if (ventanaConsola != null)
            {
                ventanaConsola.Activate();
                return;
            }
            if (config == null || !tabsActividad.TabPages.Contains(tabConsola)) return;

            var flotante = new FrmConsolaFlotante(config.ModoOscuro);
            var areaActual = Screen.FromControl(this).WorkingArea;
            var solicitada = new Rectangle(config.ConsolaFlotanteX, config.ConsolaFlotanteY,
                Math.Max(1, config.ConsolaFlotanteAncho), Math.Max(1, config.ConsolaFlotanteAlto));
            Rectangle area = config.ConsolaFlotantePosicionGuardada
                ? PantallaParaRectangulo(solicitada, Bounds) : areaActual;
            var posicion = WindowLayoutPolicy.RestoreBounds(solicitada.X, solicitada.Y,
                solicitada.Width, solicitada.Height, area,
                ConsoleDockPolicy.MinWidth, ConsoleDockPolicy.MinHeight,
                config.ConsolaFlotantePosicionGuardada);
            flotante.StartPosition = FormStartPosition.Manual;
            flotante.Bounds = posicion;
            flotante.FormClosing += ConsolaFlotante_FormClosing;
            flotante.FormClosed += (_, _) => ventanaConsola = null;
            tabsActividad.TabPages.Remove(tabConsola);
            flotante.tabsConsolaFlotante.TabPages.Add(tabConsola);
            ventanaConsola = flotante;
            config.ConsolaFlotanteDesacoplada = true;
            config.Guardar();
            flotante.Show(this);
            ActualizarEstadoActividad();
        }

        private void ConsolaFlotante_FormClosing(object sender, FormClosingEventArgs e)
        {
            var flotante = (FrmConsolaFlotante)sender;
            if (config != null)
            {
                // RestoreBounds conserva tamaño y posición incluso si se cerró maximizada.
                var bounds = flotante.WindowState == FormWindowState.Normal ? flotante.Bounds : flotante.RestoreBounds;
                if (bounds.Width >= ConsoleDockPolicy.MinWidth && bounds.Height >= ConsoleDockPolicy.MinHeight)
                {
                    config.ConsolaFlotanteX = bounds.X;
                    config.ConsolaFlotanteY = bounds.Y;
                    config.ConsolaFlotanteAncho = bounds.Width;
                    config.ConsolaFlotanteAlto = bounds.Height;
                    config.ConsolaFlotantePosicionGuardada = true;
                }
                // X/Acoplar: volver acoplada al próximo inicio.
                // Cierre de la aplicación: restaurar flotante en el próximo inicio.
                bool cierreApp = cerrandoAplicacion || e.CloseReason == CloseReason.FormOwnerClosing
                    || e.CloseReason == CloseReason.ApplicationExitCall || e.CloseReason == CloseReason.WindowsShutDown;
                config.ConsolaFlotanteDesacoplada = cierreApp;
                config.Guardar();
            }
            // Trasladar antes de Dispose(): los mensajes existentes de consola no se pierden.
            if (flotante.tabsConsolaFlotante.TabPages.Contains(tabConsola))
            {
                flotante.tabsConsolaFlotante.TabPages.Remove(tabConsola);
                if (!tabsActividad.IsDisposed && !tabsActividad.TabPages.Contains(tabConsola))
                    tabsActividad.TabPages.Insert(2, tabConsola);
            }
            if (!IsDisposed && !Disposing) ActualizarEstadoActividad();
        }
    }
}
