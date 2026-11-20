using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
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
