using AOUpdate.Core;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmBitbucketConfiguracion : Form
    {
        private readonly BitbucketCredentialStore almacen;
        private System.Threading.CancellationTokenSource comprobacion;
        public FrmBitbucketConfiguracion() : this(false) { }
        public FrmBitbucketConfiguracion(bool oscuro)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            almacen = new();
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
                FrmDialogoTematico.Mostrar(this, "Token copiado. Evita compartirlo y borra el portapapeles cuando termines.",
                    "Token copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                lblEstado.Text = "No se pudo acceder al portapapeles. Inténtalo de nuevo.";
            }
        }
        private async void ComprobarClick(object sender, EventArgs e)
        {
            if (comprobacion != null) return;
            var datos = new BitbucketCredentialStore.Datos(cmbTipo.SelectedIndex == 0, txtServidor.Text, txtCorreo.Text, txtToken.Text);
            try { datos = BitbucketCredentialStore.Validar(datos); }
            catch (ArgumentException ex) { lblEstado.Text = ex.Message; return; }
            using var cancelacion = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(20));
            comprobacion = cancelacion;
            btnComprobar.Enabled = btnGuardar.Enabled = btnEliminar.Enabled = false;
            cmbTipo.Enabled = campoServidor.Enabled = campoCorreo.Enabled = campoToken.Enabled = false;
            btnVerToken.Enabled = btnCopiarToken.Enabled = false;
            lblEstado.Text = "Comprobando conexión con Bitbucket…";
            try
            {
                using var http = BitbucketApi.CrearCliente();
                var resultado = await BitbucketApi.ComprobarAsync(http, datos, cancelacion.Token);
                if (!IsDisposed && !Disposing) lblEstado.Text = resultado.Mensaje;
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing) lblEstado.Text = "Comprobación cancelada o tiempo agotado.";
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing) lblEstado.Text = "No se pudo comprobar la conexión.";
            }
            finally
            {
                comprobacion = null;
                if (!IsDisposed && !Disposing)
                {
                    btnComprobar.Enabled = btnGuardar.Enabled = btnEliminar.Enabled = true;
                    cmbTipo.Enabled = campoServidor.Enabled = campoCorreo.Enabled = campoToken.Enabled = true;
                    btnVerToken.Enabled = btnCopiarToken.Enabled = true;
                    ActualizarTipo();
                }
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            comprobacion?.Cancel();
            base.OnFormClosing(e);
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
            if (FrmDialogoTematico.Mostrar(this, "¿Eliminar las credenciales de Bitbucket guardadas?", "Bitbucket", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { almacen.Eliminar(); txtToken.UseSystemPasswordChar = true; txtToken.Clear(); ActualizarIconoToken(); lblEstado.Text = "Credenciales eliminadas."; }
            catch (Exception) { lblEstado.Text = "No se pudieron eliminar las credenciales."; }
        }
    }
}
