using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void resolverConflictosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                FrmDialogoTematico.Mostrar(this, "Termina primero la operación Git activa.", "Conflictos Git");
                return;
            }
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath))
            {
                FrmDialogoTematico.Mostrar(this, "Selecciona un repositorio Git válido.", "Conflictos Git");
                return;
            }
            using var dialogo = new FrmResolverConflictos(repoPath, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, dialogo);
            ActualizarEstadoGitEnBarra();
        }
    }
}
