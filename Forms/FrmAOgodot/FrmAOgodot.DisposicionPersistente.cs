using System;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private bool cerrandoAplicacion;

        private static Rectangle PantallaParaRectangulo(Rectangle guardado, Rectangle alternativa)
        {
            // Elige un monitor que todavía exista; si fue desconectado, usa el principal.
            foreach (var screen in Screen.AllScreens)
                if (screen.WorkingArea.IntersectsWith(guardado)) return screen.WorkingArea;
            return Screen.FromRectangle(alternativa).WorkingArea;
        }

        private void RestaurarVentanaPrincipal()
        {
            if (config == null || !config.VentanaPrincipalPosicionGuardada) return;
            var guardado = new Rectangle(config.VentanaPrincipalX, config.VentanaPrincipalY,
                Math.Max(1, config.VentanaPrincipalAncho), Math.Max(1, config.VentanaPrincipalAlto));
            var area = PantallaParaRectangulo(guardado, Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080));
            Bounds = WindowLayoutPolicy.RestoreBounds(guardado.X, guardado.Y, guardado.Width,
                guardado.Height, area, WindowLayoutPolicy.MinMainWidth, WindowLayoutPolicy.MinMainHeight, true);
            StartPosition = FormStartPosition.Manual;
            if (config.VentanaPrincipalMaximizada) WindowState = FormWindowState.Maximized;
        }

        private void GuardarVentanaPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // FormClosing se registra DESPUÉS del manejador de cancelación de operaciones Git.
            if (e.Cancel || config == null) return;
            cerrandoAplicacion = true;
            Rectangle bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            if (bounds.Width >= WindowLayoutPolicy.MinMainWidth && bounds.Height >= WindowLayoutPolicy.MinMainHeight)
            {
                config.VentanaPrincipalX = bounds.X;
                config.VentanaPrincipalY = bounds.Y;
                config.VentanaPrincipalAncho = bounds.Width;
                config.VentanaPrincipalAlto = bounds.Height;
                config.VentanaPrincipalPosicionGuardada = true;
            }
            config.VentanaPrincipalMaximizada = WindowState == FormWindowState.Maximized;
            config.ConsolaFlotanteDesacoplada = ventanaConsola != null && !ventanaConsola.IsDisposed;
            config.Guardar();
        }

        private void RestaurarConsolaFlotante()
        {
            if (config != null && config.ConsolaFlotanteDesacoplada && ventanaConsola == null)
                AbrirConsolaFlotante();
        }
    }
}
