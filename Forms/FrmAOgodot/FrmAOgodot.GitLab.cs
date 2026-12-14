using System;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private void gestionarReleasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "GitHub — Releases y tags"); return; }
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
            using var form = new FrmGitHubReleasesTags(config.ModoOscuro, repo);
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarLabelsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "GitHub — Etiquetas"); return; }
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
            using var form = new FrmGitHubLabels(config.ModoOscuro, repo);
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarIssuesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "GitHub — Issues"); return; }
            string repo = "";
            if (!string.IsNullOrWhiteSpace(repoPath))
            {
                try
                {
                    var remoto = EjecutarGit(repoPath, "remote", "get-url", "origin");
                    if (remoto.ExitCode == 0) repo = GitHubIssueLookup.ObtenerRepositorio(remoto.Output);
                }
                catch (Exception) { /* Puede introducir otro repositorio. */ }
            }
            using var form = new FrmGitHubIssues(config.ModoOscuro, repo);
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarActionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "GitHub Actions"); return; }
            using var form = new FrmGitHubActions(config.ModoOscuro);
            if (!string.IsNullOrWhiteSpace(repoPath))
            {
                try
                {
                    var remoto = EjecutarGit(repoPath, "remote", "get-url", "origin");
                    if (remoto.ExitCode == 0) form.RepositorioInicial = GitHubIssueLookup.ObtenerRepositorio(remoto.Output);
                }
                catch (Exception) { /* El selector sigue disponible sin origen GitHub. */ }
            }
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarBitbucketToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) { FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "Bitbucket"); return; }
            using var form = new FrmBitbucketRepos(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
        private void gestionarGitLabToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null)
            {
                FrmDialogoTematico.Mostrar(this, "Termina antes la operación Git activa.", "GitLab");
                return;
            }
            using var form = new FrmGitLab(config.ModoOscuro);
            ReviewNavigation.Mostrar(this, form);
        }
    }
}
