using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void auditoriaGitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ventana = new FrmAuditoria(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, ventana);
        }
    }
}
