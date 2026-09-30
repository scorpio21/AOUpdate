using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private void VerLogs()
        {
            if (!File.Exists("logs.txt"))
            {
                AddLine("info", "No hay logs.");
                return;
            }

            lvCambios.Items.Clear();
            AddLine("info", "Logs:");
            AddSeparator();

            foreach (var linea in File.ReadAllLines("logs.txt"))
                AddLine("file", linea);
        }

        private void LimpiarLogs()
        {
            File.WriteAllText("logs.txt", "");
            AddLine("success", "Logs limpiados.");
        }

        private void MostrarAcercaDe()
        {
            MessageBox.Show("Argentum Godot Updater\nCreado por scorpio21", "Acerca de");
        }

        private void AbrirGitHub()
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = "https://github.com/scorpio21/ArgentumOnlineGodot",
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
                    repoPath = config.RutaRepo ?? repoPath;
                    AplicarConfiguracion();
                    ActualizarInfoRepo();
                    AddLine("success", "Configuración guardada correctamente.");
                }
            }
        }

        private void modoClaroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetModoClaro();
        }

        private void modoOscuroToolStripMenuItem_Click(object sender, EventArgs e)
        {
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
