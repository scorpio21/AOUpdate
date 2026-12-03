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
            txtNombreToken.Text = GitHubCredentialMetadataStore.Habitual().Cargar(TokenGitHub)?.Nombre ?? "";
            txtNombreToken.Enabled = chkRecordar.Checked;
            chkRecordar.CheckedChanged += (_, _) => txtNombreToken.Enabled = chkRecordar.Checked;
            txtToken.TextChanged += (_, _) => txtNombreToken.Clear();
        }

        private void AplicarTema(bool oscuro)
        {
            BackColor = oscuro ? Color.FromArgb(30, 32, 38) : SystemColors.Control;
            ForeColor = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            tabla.BackColor = BackColor;
            panelBotones.BackColor = BackColor;
            foreach (Control control in new Control[] { lblNombre, lblToken, lblNombreToken, rbPublico, rbPrivado, chkRecordar })
            {
                control.ForeColor = ForeColor;
                control.BackColor = BackColor;
            }
            foreach (TextBox control in new[] { txtNombre, txtToken, txtNombreToken })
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
            var almacen = GitHubCredentialMetadataStore.Habitual();
            string nombre = "";
            try { if (chkRecordar.Checked) nombre = GitHubCredentialMetadataStore.ValidarNombre(txtNombreToken.Text, TokenGitHub); }
            catch (ArgumentException) { MessageBox.Show(this, "Introduce un nombre identificativo válido, nunca el token.", "Nombre del token", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string anterior = configuracion.RecordarToken ? ConfigGit.Descifrar(configuracion.TokenCifrado, configuracion.Salt) : null;
            var fecha = string.Equals(anterior, TokenGitHub, StringComparison.Ordinal) ? almacen.Cargar(TokenGitHub)?.GuardadoUtc : DateTimeOffset.UtcNow;
            configuracion.RecordarToken = chkRecordar.Checked;
            configuracion.TokenCifrado = chkRecordar.Checked
                ? (string.Equals(anterior, TokenGitHub, StringComparison.Ordinal) ? configuracion.TokenCifrado : ConfigGit.Cifrar(TokenGitHub, configuracion.Salt))
                : string.Empty;
            configuracion.Guardar();
            try
            {
                var guardada = ConfigGit.Cargar();
                if (chkRecordar.Checked)
                {
                    if (!guardada.RecordarToken || !string.Equals(ConfigGit.Descifrar(guardada.TokenCifrado, guardada.Salt), TokenGitHub, StringComparison.Ordinal))
                        throw new System.IO.IOException();
                    almacen.Guardar(TokenGitHub, nombre, fecha);
                }
                else
                {
                    if (guardada.RecordarToken) throw new System.IO.IOException();
                    almacen.Eliminar();
                }
            }
            catch (Exception) { MessageBox.Show(this, "No se pudo confirmar el almacenamiento local del token o de su nombre. La operación actual puede continuar.", "Credenciales GitHub", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
