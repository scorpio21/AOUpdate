using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private void VerLogs()
        {
            if (!File.Exists(RutaLogs))
            {
                AddLine("info", "No hay logs.");
                return;
            }

            lvCambios.Items.Clear();
            AddLine("info", "Logs:");
            AddSeparator();

            foreach (var linea in File.ReadAllLines(RutaLogs))
                AddLine("file", linea);
        }

        private void LimpiarLogs()
        {
            File.WriteAllText(RutaLogs, "");
            AddLine("success", "Logs limpiados.");
        }

        private void MostrarAcercaDe()
        {
            using var ventana = new FrmAcercaDe(Version, config.ModoOscuro);
            ventana.ShowDialog(this);
        }

        private void AbrirGitHub()
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = "https://github.com/scorpio21/AOUpdate",
                UseShellExecute = true
            });
        }

        private void abrirCarpetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAbrirCarpeta_Click(sender, e);
        }

        private void abrirCarpetaDelRepoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAbrirCarpeta_Click(sender, e);
        }

        private void elegirRutaDelRepoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ElegirRutaRepo();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // F5: consulta el estado local sin hacer fetch, pull ni modificar archivos.
        private void refrescarEstadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActualizarInfoRepo();
        }

        private void verLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerLogs();
        }

        private void limpiarLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LimpiarLogs();
        }

        private void configuracionAvanzadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmConfiguracion(config))
            {
                var resultado = frm.ShowDialog(this);
                if (resultado == DialogResult.OK)
                {
                    config = frm.ObtenerConfiguracion();
                    config.Guardar();
                    if (!string.IsNullOrWhiteSpace(config.RutaRepo) &&
                        AOUpdate.Core.GitRepositoryCatalog.EsRepositorioLocal(config.RutaRepo))
                    {
                        RegistrarRepositorio(config.RutaRepo);
                    }
                    else
                    {
                        config.RutaRepo = repoPath;
                        config.Guardar();
                    }
                    AplicarConfiguracion();
                    ActualizarInfoRepo();
                    AddLine("success", "Configuración guardada correctamente.");
                }
            }
        }

        private void modoClaroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            config.ModoOscuro = false;
            config.Guardar();
            SetModoClaro();
        }

        private void modoOscuroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            config.ModoOscuro = true;
            config.Guardar();
            SetModoOscuro();
        }

        private void iconosModernosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActivarIconosModernos();
        }

        private void verCommitsRecientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerCommitsRecientes();
        }

        private void subirCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SubirCambios();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MostrarAcercaDe();
        }

        private void abrirGitHubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirGitHub();
        }
    }
}
