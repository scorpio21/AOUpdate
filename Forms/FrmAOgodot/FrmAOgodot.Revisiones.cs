using System;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void solicitudesRevisionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string repo = "";
            if (!string.IsNullOrWhiteSpace(repoPath))
            {
                try
                {
                    var remoto = EjecutarGit(repoPath, "remote", "get-url", "origin");
                    if (remoto.ExitCode == 0) repo = GitHubIssueLookup.ObtenerRepositorio(remoto.Output);
                }
                catch (Exception) { /* El selector permite elegir otro repositorio. */ }
            }
            using var form = new FrmSolicitudesRevision(config.ModoOscuro, repo);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
