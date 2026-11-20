using System;
using System.Windows.Forms;
namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void gestionarPluginsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new FrmPlugins(config.ModoOscuro, repoPath);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
