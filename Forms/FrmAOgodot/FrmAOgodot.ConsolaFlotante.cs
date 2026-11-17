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
        }

        private void menuDesacoplarConsola_Click(object sender, EventArgs e)
        {
            if (ventanaConsola != null)
            {
                ventanaConsola.Activate();
                return;
            }
            if (!tabsActividad.TabPages.Contains(tabConsola)) return;

            var flotante = new FrmConsolaFlotante(config.ModoOscuro);
            var area = Screen.FromControl(this).WorkingArea;
            flotante.Size = new Size(
                ConsoleDockPolicy.WindowWidth(config.ConsolaFlotanteAncho, area.Width),
                ConsoleDockPolicy.WindowHeight(config.ConsolaFlotanteAlto, area.Height));
            flotante.FormClosing += ConsolaFlotante_FormClosing;
            flotante.FormClosed += (_, _) => ventanaConsola = null;
            tabsActividad.TabPages.Remove(tabConsola);
            flotante.tabsConsolaFlotante.TabPages.Add(tabConsola);
            ventanaConsola = flotante;
            flotante.Show(this);
            ActualizarEstadoActividad();
        }

        private void ConsolaFlotante_FormClosing(object sender, FormClosingEventArgs e)
        {
            var flotante = (FrmConsolaFlotante)sender;
            if (flotante.WindowState == FormWindowState.Normal)
            {
                config.ConsolaFlotanteAncho = flotante.Width;
                config.ConsolaFlotanteAlto = flotante.Height;
                config.Guardar();
            }
            // Trasladar antes de Dispose(): los mensajes existentes de consola no se pierden.
            if (flotante.tabsConsolaFlotante.TabPages.Contains(tabConsola))
            {
                flotante.tabsConsolaFlotante.TabPages.Remove(tabConsola);
                if (!tabsActividad.IsDisposed && !tabsActividad.TabPages.Contains(tabConsola))
                    tabsActividad.TabPages.Add(tabConsola);
            }
            if (!IsDisposed && !Disposing) ActualizarEstadoActividad();
        }
    }
}
