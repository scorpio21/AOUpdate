using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        
        private string repoPath;
        private ImageList iconosModernos;
        private Configuracion config;
        private int animStep = 0;
        private static string Version =>
            string.IsNullOrWhiteSpace(Application.ProductVersion)
                ? "1.0.0"
                : Application.ProductVersion.Split('+')[0];
        public FrmAOgodot()
        {
            InitializeComponent();
            this.Text += $" - v{Version}";
            CargarConfig();
            InicializarIconos();
            AplicarConfiguracion();
            ActualizarStatusBar();
        }

        private void ActualizarStatusBar()
        {
            toolStripStatusLabelVersion.Text = $"v{Version}";
            ActualizarFecha();
            ActualizarInfoRepo();
        }

        private void ActualizarFecha()
        {
            toolStripStatusLabelFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        protected void ActualizarInfoRepo()
        {
            if (string.IsNullOrWhiteSpace(repoPath))
            {
                toolStripStatusLabelRepo.Text = "Repo: No configurado";
            }
            else
            {
                var nombreRepo = Path.GetFileName(repoPath);
                toolStripStatusLabelRepo.Text = $"Repo: {nombreRepo}";
            }
        }

        private void timerFecha_Tick(object sender, EventArgs e)
        {
            ActualizarFecha();
        }
    }
}
