using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void gestionarBitbucketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { MessageBox.Show(this, "Termina antes la operación Git activa.", "Bitbucket"); return; }
            using var form = new FrmBitbucketRepos(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarGitLabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                MessageBox.Show(this, "Termina antes la operación Git activa.", "GitLab");
                return;
            }
            using var form = new FrmGitLab(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
