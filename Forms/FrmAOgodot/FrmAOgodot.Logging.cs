using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private static readonly string RutaLogs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "logs.txt");

        private void Log(string mensaje)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RutaLogs)!);
            File.AppendAllText(RutaLogs,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + mensaje + Environment.NewLine);

            if (lvCambios.InvokeRequired)
            {
                lvCambios.Invoke(new Action(() =>
                {
                    AddLine("file", DateTime.Now.ToString("HH:mm:ss") + " - " + mensaje);
                    AutoScrollAlFinal();
                }));
            }
            else
            {
                AddLine("file", DateTime.Now.ToString("HH:mm:ss") + " - " + mensaje);
                AutoScrollAlFinal();
            }
        }

        private void AutoScrollAlFinal()
        {
            if (lvCambios.Items.Count > 0)
            {
                lvCambios.EnsureVisible(lvCambios.Items.Count - 1);
            }
        }

        private void MostrarProgreso()
        {
            progressBar1.Visible = true;
            progressBar1.Value = 0;
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.BackColor = System.Drawing.Color.LightBlue; // color temporal para que lo veas
            progressBar1.BringToFront();
            progressBar1.Refresh(); // fuerza repintado inmediato
        }

        private void OcultarProgreso()
        {
            progressBar1.Visible = false;
            progressBar1.Style = ProgressBarStyle.Blocks;
            progressBar1.MarqueeAnimationSpeed = 0;
            progressBar1.Value = 0;
        }

        private void AddLine(string iconKey, string text)
        {
            ListViewItem item = new ListViewItem(text);

            if (!string.IsNullOrEmpty(iconKey))
                item.ImageKey = iconKey;

            lvCambios.Items.Add(item);
            RegistrarEnConsola(iconKey, text);
            ActualizarEstadoActividad();
            NotificarResultado(iconKey, text);
        }

        private void AddSeparator()
        {
            AddLine("", "───────────────────────────────");
        }
    }
}
