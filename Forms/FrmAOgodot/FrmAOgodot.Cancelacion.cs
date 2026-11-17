using System;
using System.Threading;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private CancellationTokenSource? operacionGitCts;

        private CancellationToken IniciarOperacionGit()
        {
            if (operacionGitCts != null)
                throw new InvalidOperationException("Ya hay una operación Git en curso.");

            estadoGitCts?.Cancel();
            operacionGitCts = new CancellationTokenSource();
            barraAcciones.Enabled = false;
            gitToolStripMenuItem.Enabled = false;
            archivoToolStripMenuItem.Enabled = false;
            btnCancelarOperacion.Enabled = true;
            btnCancelarOperacion.Visible = true;
            MostrarProgreso();
            toolStripStatusLabelOperacion.Visible = true;
            return operacionGitCts.Token;
        }

        private void TerminarOperacionGit()
        {
            OcultarProgreso();
            toolStripStatusLabelOperacion.Visible = false;
            btnCancelarOperacion.Visible = false;
            btnCancelarOperacion.Enabled = false;
            gitToolStripMenuItem.Enabled = true;
            archivoToolStripMenuItem.Enabled = true;
            barraAcciones.Enabled = true;
            operacionGitCts?.Dispose();
            operacionGitCts = null;
            // Un commit, pull o cambio de rama puede alterar el historial local.
            historialRepoCargado = null;
            if (tabsActividad.SelectedTab == tabHistorial)
                _ = CargarHistorialRecienteAsync();
            ActualizarEstadoGitEnBarra();
        }

        private void FrmAOgodot_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacionGitCts == null) return;
            e.Cancel = true;
            if (!operacionGitCts.IsCancellationRequested)
                btnCancelarOperacion_Click(sender, EventArgs.Empty);
            MessageBox.Show("Se ha solicitado cancelar Git. Cierra la ventana cuando termine.",
                "Operación en curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelarOperacion_Click(object sender, EventArgs e)
        {
            if (operacionGitCts == null || operacionGitCts.IsCancellationRequested)
                return;

            btnCancelarOperacion.Enabled = false;
            AddLine("warning", "Cancelación solicitada. Deteniendo Git...");
            operacionGitCts.Cancel();
        }
    }
}
