using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void estadisticasRepositorioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                MessageBox.Show(this, "Finaliza primero la operación Git activa.", "Estadísticas Git");
                return;
            }
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath) ||
                (!Directory.Exists(Path.Combine(repoPath, ".git")) && !File.Exists(Path.Combine(repoPath, ".git"))))
            {
                MessageBox.Show(this, "Selecciona primero un repositorio Git válido.", "Estadísticas Git");
                return;
            }
            using var dialogo = new FrmEstadisticas(repoPath, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, dialogo);
        }
    }
}
