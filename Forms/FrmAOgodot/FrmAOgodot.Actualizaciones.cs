using System;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private async Task ComprobarActualizacionesInicioAsync()
        {
            try
            {
                var cfg = ConfigGit.Cargar();
                string token = cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : "";
                var ultima = await GitHubReleaseClient.ObtenerUltimaAsync(token, CancellationToken.None);
                if (!IsDisposed && !Disposing && GitHubReleaseUpdate.EsPosterior(Version, ultima.Version))
                    NotificarResultado("success", $"AOUpdate v{ultima.Version} disponible. Ayuda → Buscar actualizaciones.");
            }
            catch
            {
                // La ausencia de red o de una Release no impide arrancar la aplicación.
            }
        }

        private void buscarActualizacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                MessageBox.Show(this, "Espera a que termine la operación Git activa.", "Actualizaciones");
                return;
            }
            using var ventana = new FrmActualizacion(Version, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, ventana);
        }
    }
}
