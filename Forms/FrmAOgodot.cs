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
        public FrmAOgodot() : this(null) { }

        public FrmAOgodot(string rutaInicio)
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            Icon = AOUpdate.Core.IconosAplicacion.Principal;
            FormClosing += GuardarVentanaPrincipal_FormClosing;
            this.Text += $" - v{Version}";
            CargarConfig();
            RestaurarVentanaPrincipal();
            AplicarDisposicionRepositorios();
            InicializarRepositorios();
            PrepararPestanasActividad();
            InicializarIconos();
            AplicarConfiguracion();
            ActualizarStatusBar();
            AjustarAnchoActividad();
            Shown += (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(rutaInicio))
                    RegistrarRepositorio(rutaInicio);
                RestaurarConsolaFlotante();
                ActualizarEstadoGitEnBarra();
                _ = ComprobarActualizacionesInicioAsync();
            };
        }

        private void ActualizarStatusBar()
        {
            toolStripStatusLabelVersion.Text = $"v{Version}";
            ActualizarInfoRepo();
        }

        protected void ActualizarInfoRepo()
        {
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath))
            {
                toolStripStatusLabelRepo.Text = "Repo: sin configurar";
                lblRepoActual.Text = "Sin repositorio configurado";
                toolStripStatusLabelRama.Text = "Rama: —";
                toolStripStatusLabelCambios.Text = "Cambios: —";
                toolStripStatusLabelFecha.Text = "Remoto: —";
            }
            else
            {
                var nombreRepo = Path.GetFileName(Path.TrimEndingDirectorySeparator(repoPath));
                toolStripStatusLabelRepo.Text = "Repo: " + (nombreRepo.Length > 19 ? nombreRepo[..16] + "…" : nombreRepo);
                toolStripStatusLabelRepo.ToolTipText = repoPath;
                lblRepoActual.Text = nombreRepo;
            }
            if (config != null) ActualizarEstadoGitEnBarra();
        }

        // Mantiene visible todo el texto del ListView al cambiar el tamaño de la ventana.
        // El control y su disposición se definen en FrmAOgodot.Designer.cs.
        private void AjustarAnchoActividad()
        {
            if (lvCambios.Columns.Count > 0)
                columnHeader1.Width = Math.Max(100, lvCambios.ClientSize.Width - 5);
        }

        private void lvCambios_Resize(object sender, EventArgs e)
        {
            AjustarAnchoActividad();
        }

        private void timerFecha_Tick(object sender, EventArgs e)
        {
            ActualizarEstadoGitEnBarra();
        }
}
}
