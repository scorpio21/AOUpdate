using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void gestionarTagsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            { FrmDialogoTematico.Mostrar(this, "Termina primero la operación Git en curso.", "Git Tags"); return; }
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath) ||
                (!Directory.Exists(Path.Combine(repoPath, ".git")) && !File.Exists(Path.Combine(repoPath, ".git"))))
            { FrmDialogoTematico.Mostrar(this, "Selecciona un repositorio Git válido.", "Git Tags"); return; }
            using var formulario = new FrmTags(repoPath, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, formulario);
            ActualizarInfoRepo();
        }
    }
}
