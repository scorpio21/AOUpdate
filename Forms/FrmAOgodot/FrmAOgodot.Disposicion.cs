using System;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private bool arrastrandoSeparador;
        private int anchoAntesArrastre;
        private int xPantallaInicioArrastre;

        private void AplicarDisposicionRepositorios()
        {
            if (config == null || IsDisposed || panelRepositorios == null || tabsActividad == null)
                return;

            int ancho = RepositoryLayoutPolicy.ClampSidebarWidth(
                config.AnchoPanelRepositorios, ClientSize.Width);
            int izquierda = RepositoryLayoutPolicy.ContentLeft(ancho);
            int anchoContenido = RepositoryLayoutPolicy.ContentWidth(ClientSize.Width, ancho);

            SuspendLayout();
            try
            {
                panelRepositorios.Width = ancho;
                separadorRepositorios.Left = RepositoryLayoutPolicy.LeftMargin + ancho;
                // Conserva las pestañas y todas sus funciones existentes.
                tabsRepositorios.SetBounds(izquierda, tabsRepositorios.Top,
                    anchoContenido, tabsRepositorios.Height);
                tabsActividad.SetBounds(izquierda, tabsActividad.Top,
                    anchoContenido, tabsActividad.Height);
            }
            finally { ResumeLayout(false); }
        }

        private void FrmAOgodot_ResizeDisposicion(object sender, EventArgs e)
        {
            AplicarDisposicionRepositorios();
        }

        private void separadorRepositorios_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || config == null) return;
            arrastrandoSeparador = true;
            anchoAntesArrastre = panelRepositorios.Width;
            xPantallaInicioArrastre = Cursor.Position.X;
            separadorRepositorios.Capture = true;
        }

        private void separadorRepositorios_MouseMove(object sender, MouseEventArgs e)
        {
            if (!arrastrandoSeparador || config == null) return;
            // Cursor.Position está en coordenadas de pantalla; estable aunque se mueva el control.
            int distancia = Cursor.Position.X - xPantallaInicioArrastre;
            config.AnchoPanelRepositorios = RepositoryLayoutPolicy.ClampSidebarWidth(
                anchoAntesArrastre + distancia, ClientSize.Width);
            AplicarDisposicionRepositorios();
        }

        private void separadorRepositorios_MouseUp(object sender, MouseEventArgs e)
        {
            if (!arrastrandoSeparador) return;
            arrastrandoSeparador = false;
            separadorRepositorios.Capture = false;
            config.Guardar();
        }

        private void separadorRepositorios_DoubleClick(object sender, EventArgs e)
        {
            if (config == null) return;
            config.AnchoPanelRepositorios = RepositoryLayoutPolicy.DefaultSidebarWidth;
            AplicarDisposicionRepositorios();
            config.Guardar();
        }
    }
}
