using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void solicitudesRevisionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new FrmSolicitudesRevision(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
