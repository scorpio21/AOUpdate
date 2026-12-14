using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void verDiffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath) ||
                !Directory.Exists(Path.Combine(repoPath, ".git")) && !File.Exists(Path.Combine(repoPath, ".git")))
            {
                FrmDialogoTematico.Mostrar(this, "Selecciona primero un repositorio Git válido.", "Ver diferencias",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var form = new FrmDiff(repoPath, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
