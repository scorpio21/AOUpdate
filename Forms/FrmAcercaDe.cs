using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAcercaDe : Form
    {
        private readonly bool oscuro;

        public FrmAcercaDe(string version, bool modoOscuro)
        {
            InitializeComponent();
            oscuro = modoOscuro;
            lblVersion.Text = $"Versión {version}";
            Icon = Application.OpenForms.Count > 0 ? Application.OpenForms[0].Icon : SystemIcons.Application;
            picLogo.Image = Icon.ToBitmap();
            AplicarTema();
        }

        private void AplicarTema()
        {
            var fondo = oscuro ? Color.FromArgb(30, 30, 32) : Color.FromArgb(248, 249, 251);
            var texto = oscuro ? Color.FromArgb(239, 242, 248) : Color.FromArgb(36, 43, 53);
            var secundario = oscuro ? Color.FromArgb(175, 187, 204) : Color.FromArgb(91, 101, 116);
            var acento = oscuro ? Color.FromArgb(120, 185, 255) : Color.FromArgb(23, 101, 181);
            BackColor = fondo;
            ForeColor = texto;
            foreach (Control control in new Control[] { layoutPrincipal, cabecera, textosCabecera, contenido, barraBotones })
                control.BackColor = fondo;
            lblNombre.ForeColor = texto;
            lblSubtitulo.ForeColor = secundario;
            lblVersion.ForeColor = acento;
            lblSeccion.ForeColor = texto;
            lblDescripcion.ForeColor = secundario;
            lblAutor.ForeColor = texto;
            lblTecnologia.ForeColor = secundario;
            linea.BackColor = oscuro ? Color.FromArgb(69, 74, 83) : Color.FromArgb(218, 225, 232);
            foreach (var boton in new[] { btnGitHub, btnReleases, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.BackColor = oscuro ? Color.FromArgb(60, 65, 73) : Color.White;
                boton.ForeColor = texto;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(100, 108, 120) : Color.FromArgb(196, 204, 213);
            }
            btnGitHub.BackColor = oscuro ? Color.FromArgb(39, 93, 152) : Color.FromArgb(36, 112, 194);
            btnGitHub.ForeColor = Color.White;
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }

        private static void Abrir(string url)
        {
            try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show("No se pudo abrir el navegador: " + ex.Message, "AOUpdate", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnGitHub_Click(object sender, EventArgs e) => Abrir("https://github.com/scorpio21/AOUpdate");
        private void btnReleases_Click(object sender, EventArgs e) => Abrir("https://github.com/scorpio21/AOUpdate/releases");
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
