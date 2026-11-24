using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void analizarCodigoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ventana = new FrmAnalizadorCodigo(
                !string.IsNullOrWhiteSpace(repoPath) && Directory.Exists(repoPath) ? repoPath : string.Empty,
                config.ModoOscuro);
            ReviewNavigation.Mostrar(this, ventana);
        }
    }
}
