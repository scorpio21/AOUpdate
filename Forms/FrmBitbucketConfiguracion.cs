using AOUpdate.Core;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmBitbucketConfiguracion : Form
    {
        private readonly BitbucketCredentialStore almacen = new();
        public FrmBitbucketConfiguracion() : this(false) { }
        public FrmBitbucketConfiguracion(bool oscuro)
        {
            InitializeComponent();
            IconosPersonalizadosVentana.Registrar(this);
            TemaConfiguracion.Aplicar(this, oscuro);
            picMarca.Image = FrmGestorIconos.ImagenRecurso("IconoBitbucketVentana");
            Disposed += (_, _) => picMarca.Image?.Dispose();
            cmbTipo.SelectedIndex = 0;
            try
            {
                var datos = almacen.Cargar();
                if (datos != null)
                {
                    cmbTipo.SelectedIndex = datos.Cloud ? 0 : 1;
                    txtServidor.Text = datos.Sitio;
                    txtCorreo.Text = datos.Correo;
                    txtToken.Text = datos.Token;
                }
            }
            catch (Exception) { lblEstado.Text = "No se pudieron leer las credenciales locales."; }
            ActualizarTipo();
            ActualizarIconoToken();

        }
        private void ActualizarIconoToken()
        {
            bool oculto = txtToken.UseSystemPasswordChar;
            btnVerToken.Image = oculto ? TokenVisibilityIcons.Oculto : TokenVisibilityIcons.Visible;
            btnVerToken.AccessibleName = oculto ? "Mostrar token" : "Ocultar token";
        }
        private void VerTokenClick(object sender, EventArgs e)
        {
            txtToken.UseSystemPasswordChar = !txtToken.UseSystemPasswordChar;
            ActualizarIconoToken();
        }
        private void CopiarTokenClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtToken.Text)) return;
            try
            {
                Clipboard.SetText(txtToken.Text);
                MessageBox.Show(this, "Token copiado. Evita compartirlo y borra el portapapeles cuando termines.",
                    "Token copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                lblEstado.Text = "No se pudo acceder al portapapeles. Inténtalo de nuevo.";
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            txtToken.UseSystemPasswordChar = true;
            txtToken.Clear();
            base.OnFormClosed(e);
        }
        private void ActualizarTipo()
        {
            bool cloud = cmbTipo.SelectedIndex == 0;
            campoServidor.Visible = txtServidor.Visible = lblServidor.Visible = !cloud;
            campoCorreo.Visible = txtCorreo.Visible = lblCorreo.Visible = cloud;
            txtServidor.Enabled = !cloud;
            txtCorreo.Enabled = cloud;
            lblNota.Text = cloud ? "Cloud: correo Atlassian y token API." : "Server / Data Center: URL HTTPS y token personal.";
        }
        private void TipoChanged(object sender, EventArgs e) => ActualizarTipo();
        private void GuardarClick(object sender, EventArgs e)
        {
            try
            {
                almacen.Guardar(new BitbucketCredentialStore.Datos(cmbTipo.SelectedIndex == 0, txtServidor.Text, txtCorreo.Text, txtToken.Text));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex) { lblEstado.Text = ex.Message; }
            catch (Exception) { lblEstado.Text = "No se pudieron guardar las credenciales locales."; }
        }
        private void EliminarClick(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Eliminar las credenciales de Bitbucket guardadas?", "Bitbucket", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { almacen.Eliminar(); txtToken.UseSystemPasswordChar = true; txtToken.Clear(); ActualizarIconoToken(); lblEstado.Text = "Credenciales eliminadas."; }
            catch (Exception) { lblEstado.Text = "No se pudieron eliminar las credenciales."; }
        }
    }
}
