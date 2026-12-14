using System;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private CancellationTokenSource consultaActualizacionInicio;
        private bool actualizacionesInicioComprobadas;

        private async Task ComprobarActualizacionesInicioAsync()
        {
            if (actualizacionesInicioComprobadas) return;
            actualizacionesInicioComprobadas = true;
            if (!config.BuscarActualizacionesAlIniciar) return;
            using var cancelacion = new CancellationTokenSource();
            consultaActualizacionInicio = cancelacion;
            void AlCerrar(object sender, FormClosedEventArgs e) => cancelacion.Cancel();
            FormClosed += AlCerrar;
            try
            {
                var cfg = ConfigGit.Cargar();
                string token = cfg.ObtenerTokenHabitual() ?? "";
                var ultima = await GitHubReleaseClient.ObtenerUltimaAsync(token, cancelacion.Token);
                if (!GitHubReleaseUpdate.EsPosterior(Version, ultima.Version)) return;
                // No interrumpir una operación Git ni superponer otro diálogo modal.
                while (!cancelacion.IsCancellationRequested && !IsDisposed && !Disposing && config.BuscarActualizacionesAlIniciar)
                {
                    if (Visible && Enabled && WindowState != FormWindowState.Minimized &&
                        Form.ActiveForm == this && operacionGitCts == null)
                    {
                        using var ventana = new FrmActualizacion(Version, config.ModoOscuro, ultima);
                        ventana.ShowDialog(this);
                        return;
                    }
                    await Task.Delay(1000, cancelacion.Token);
                }
            }
            catch (OperationCanceledException) { }
            catch
            {
                // Sin red, token válido o release: la búsqueda manual sigue disponible.
            }
            finally
            {
                FormClosed -= AlCerrar;
                consultaActualizacionInicio = null;
            }
        }

        private void buscarActualizacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                FrmDialogoTematico.Mostrar(this, "Espera a que termine la operación Git activa.", "Actualizaciones");
                return;
            }
            consultaActualizacionInicio?.Cancel();
            using var ventana = new FrmActualizacion(Version, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, ventana);
        }
    }
}
