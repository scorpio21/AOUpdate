using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void verGraficoCommitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                MessageBox.Show(this, "Finaliza primero la operación Git en curso.", "Gráfico de commits");
                return;
            }
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath) ||
                (!Directory.Exists(Path.Combine(repoPath, ".git")) && !File.Exists(Path.Combine(repoPath, ".git"))))
            {
                MessageBox.Show(this, "Selecciona primero un repositorio Git válido.", "Gráfico de commits");
                return;
            }
            using var dialogo = new FrmGraficoCommits(repoPath, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, dialogo);
        }
    }
}
