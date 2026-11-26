using System;
using AOUpdate.Core;
#nullable enable annotations
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private FrmGraficoCommits? graficaIntegrada;
        private string? rutaGrafica;

        private void ActualizarGraficaIntegrada(bool recargar = false)
        {
            if (tabGraficaCommits == null || IsDisposed || Disposing) return;
            if (recargar || !string.Equals(rutaGrafica, repoPath, StringComparison.OrdinalIgnoreCase))
            {
                graficaIntegrada?.Retirar();
                graficaIntegrada = null;
                rutaGrafica = null;
            }
            if (tabsActividad.SelectedTab != tabGraficaCommits || config == null || operacionGitCts != null) return;
            if (graficaIntegrada != null) return;
            if (!GitRepositoryCatalog.EsRepositorioLocal(repoPath))
            {
                lblActividadHelp.Text = "Selecciona un repositorio Git válido";
                return;
            }
            rutaGrafica = repoPath;
            graficaIntegrada = new FrmGraficoCommits(repoPath, config.ModoOscuro, integrado: true);
            tabGraficaCommits.Controls.Add(graficaIntegrada);
            graficaIntegrada.Show();
            _ = graficaIntegrada.CargarAsync();
        }

    }
}
