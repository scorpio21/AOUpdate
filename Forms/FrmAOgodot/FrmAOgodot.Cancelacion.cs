#nullable enable annotations
using System;
using System.Threading;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private CancellationTokenSource? operacionGitCts;
        // Consultas Git previas al diálogo: la ventana sigue activa mientras responden
        // y un segundo clic no debe abrir otro diálogo ni otra operación.
        private bool preparandoOperacionGit;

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
            // Cualquier operación Git (también cancelada) puede alterar estado o historial.
            if (!string.IsNullOrWhiteSpace(repoPath))
                AOUpdate.Core.GitRepositoryCache.Shared.Invalidate(repoPath);
            historialRepoCargado = null;
            if (tabsActividad.SelectedTab == tabHistorial)
                _ = CargarHistorialRecienteAsync();
            ActualizarGraficaIntegrada(true);
            ActualizarEstadoGitEnBarra();
        }

        private void FrmAOgodot_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacionGitCts == null) return;
            e.Cancel = true;
            if (!operacionGitCts.IsCancellationRequested)
                btnCancelarOperacion_Click(sender, EventArgs.Empty);
            FrmDialogoTematico.Mostrar(this, "Se ha solicitado cancelar Git. Cierra la ventana cuando termine.",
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
