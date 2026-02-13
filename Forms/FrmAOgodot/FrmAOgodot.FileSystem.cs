using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private void timerAbrir_Tick(object sender, EventArgs e)
        {
            if (lvCambios.Items.Count == 0)
                return;

            animStep++;

            string[] frames =
            {
                " Abriendo carpeta.",
                " Abriendo carpeta..",
                " Abriendo carpeta..."
            };

            lvCambios.Items[0].Text = frames[animStep % frames.Length];
        }

        private void btnAbrirCarpeta_Click(object sender, EventArgs e)
        {
            lvCambios.Items.Clear();
            Log("Carpeta abierta correctamente.");
            animStep = 0;
            timerAbrir.Enabled = true;

            AddLine("folder", " Abriendo carpeta.");

            var stopwatch = new Stopwatch();
            stopwatch.Start();

            if (!Directory.Exists(repoPath))
            {
                timerAbrir.Enabled = false;
                AddLine("error", "ERROR: La carpeta no existe.");
                AddLine("info", "Ruta: " + repoPath);
                return;
            }

            try
            {
                DateTime lastWrite = Directory.GetLastWriteTime(repoPath);
                long sizeBytes = GetDirectorySize(repoPath);
                int fileCount = Directory.GetFiles(repoPath, "*", SearchOption.AllDirectories).Length;

                timerAbrir.Enabled = false;

                AddSeparator();
                AddLine("time", $" Última modificación: {lastWrite}");
                AddLine("size", $" Tamaño total: {FormatSize(sizeBytes)}");
                AddLine("folder", $" Archivos totales: {fileCount}");
                AddSeparator();

                Process.Start(new ProcessStartInfo()
                {
                    FileName = repoPath.TrimEnd('\\'),
                    UseShellExecute = true
                });

                stopwatch.Stop();
                AddLine("success", "Carpeta abierta correctamente.");
                AddLine("time", $" Tiempo total: {stopwatch.Elapsed.TotalSeconds:F2} segundos");
            }
            catch (Exception ex)
            {
                timerAbrir.Enabled = false;
                AddLine("error", "ERROR al abrir la carpeta:");
                AddLine("error", ex.Message);
            }
        }

        private long GetDirectorySize(string path)
        {
            return Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                            .Sum(f => new FileInfo(f).Length);
        }

        private string FormatSize(long bytes)
        {
            double kb = bytes / 1024.0;
            double mb = kb / 1024.0;
            double gb = mb / 1024.0;

            if (gb >= 1) return $"{gb:F2} GB";
            if (mb >= 1) return $"{mb:F2} MB";
            if (kb >= 1) return $"{kb:F2} KB";
            return $"{bytes} bytes";
        }
    }
}
