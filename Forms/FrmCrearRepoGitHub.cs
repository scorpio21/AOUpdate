using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Drawing;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmCrearRepoGitHub : Form
    {
        private readonly ConfigGit configuracion;
        public string NombreRepositorio => txtNombre.Text.Trim();
        public string TokenGitHub => txtToken.Text.Trim();
        public bool EsPrivado => rbPrivado.Checked;

        public FrmCrearRepoGitHub(ConfigGit configGit, bool modoOscuro) : this(configGit, modoOscuro, false) { }

        public FrmCrearRepoGitHub(ConfigGit configGit, bool modoOscuro, bool conectarExistente)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            Icon = IconosAplicacion.RemotoGitHub;
            configuracion = configGit;
            AplicarTema(modoOscuro);
            if (conectarExistente)
            {
                Text = "Conectar repositorio GitHub vacío de tu cuenta";
                btnAceptar.Text = "Continuar";
                rbPublico.Enabled = false;
                rbPrivado.Enabled = false;
            }
            chkRecordar.Checked = configGit.RecordarToken;
            if (configGit.RecordarToken && !string.IsNullOrWhiteSpace(configGit.TokenCifrado))
            {
                try { txtToken.Text = ConfigGit.Descifrar(configGit.TokenCifrado, configGit.Salt); }
                catch { txtToken.Clear(); }
            }
        }

        private void AplicarTema(bool oscuro)
        {
            BackColor = oscuro ? Color.FromArgb(30, 32, 38) : SystemColors.Control;
            ForeColor = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            tabla.BackColor = BackColor;
            panelBotones.BackColor = BackColor;
            foreach (Control control in new Control[] { lblNombre, lblToken, rbPublico, rbPrivado, chkRecordar })
            {
                control.ForeColor = ForeColor;
                control.BackColor = BackColor;
            }
            foreach (TextBox control in new[] { txtNombre, txtToken })
            {
                control.BackColor = oscuro ? Color.FromArgb(48, 50, 56) : Color.White;
                control.ForeColor = oscuro ? Color.White : Color.Black;
            }
            foreach (Button control in new[] { btnAceptar, btnCancelar })
            {
                control.UseVisualStyleBackColor = false;
                control.FlatStyle = FlatStyle.Flat;
                control.BackColor = oscuro ? Color.FromArgb(65, 70, 80) : SystemColors.Control;
                control.ForeColor = oscuro ? Color.White : SystemColors.ControlText;
            }
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(NombreRepositorio, @"^[a-zA-Z0-9._-]+$"))
            {
                MessageBox.Show(this, "Escribe un nombre válido (letras, números, punto, guion o guion bajo).",
                    "Nombre incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TokenGitHub))
            {
                MessageBox.Show(this, "Introduce tu token de GitHub.", "Token necesario",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            configuracion.RecordarToken = chkRecordar.Checked;
            configuracion.TokenCifrado = chkRecordar.Checked
                ? ConfigGit.Cifrar(TokenGitHub, configuracion.Salt)
                : string.Empty;
            configuracion.Guardar();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
