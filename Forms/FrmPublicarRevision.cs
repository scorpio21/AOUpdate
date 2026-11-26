using AOUpdate.Core;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmPublicarRevision : Form
    {
        private readonly bool gitLab;
        private readonly string servidor;
        private readonly string proyecto;
        private readonly string token;
        private readonly int numero;
        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        private bool enviando;
        public bool Publicado { get; private set; }

        public FrmPublicarRevision(bool oscuro, bool gitLab, string servidor, string proyecto,
            int numero, string token)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            this.gitLab = gitLab;
            this.servidor = servidor;
            this.proyecto = proyecto;
            this.numero = numero;
            this.token = token;
            cboAccion.Items.Add("Publicar comentario");
            cboAccion.Items.Add("Aprobar revisión");
            if (!gitLab) cboAccion.Items.Add("Solicitar cambios");
            cboAccion.SelectedIndex = 0;
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (Control c in new Control[] { layout, lblCabecera, lblAccion, lblComentario, filaBotones, lblInformacion })
            { c.BackColor = fondo; c.ForeColor = texto; }
            cboAccion.BackColor = panel; cboAccion.ForeColor = texto;
            txtNuevoComentario.BackColor = panel; txtNuevoComentario.ForeColor = texto;
            foreach (Button b in new[] { btnPublicar, btnCancelar })
            {
                b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false;
                b.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                b.ForeColor = texto;
            }
        }

        private void cboAccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool aprobarGitLab = gitLab && cboAccion.SelectedIndex == 1;
            txtNuevoComentario.Enabled = !aprobarGitLab;
            lblComentario.Text = aprobarGitLab ? "GitLab no admite texto en la aprobación" :
                cboAccion.SelectedIndex == 1 ? "Comentario opcional" : "Comentario obligatorio (máximo 10.000 caracteres)";
            if (aprobarGitLab) txtNuevoComentario.Clear();
        }

        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            if (enviando || cboAccion.SelectedIndex < 0) return;
            var accion = (ReviewWriteApi.Accion)cboAccion.SelectedIndex;
            try { ReviewWriteApi.CrearContenido(gitLab, accion, txtNuevoComentario.Text); }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
            {
                MessageBox.Show(this, ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string mensaje = accion switch
            {
                ReviewWriteApi.Accion.Aprobar => "¿Confirmas la APROBACIÓN de esta solicitud?",
                ReviewWriteApi.Accion.SolicitarCambios => "¿Confirmas que quieres SOLICITAR CAMBIOS?",
                _ => "¿Publicar el comentario?"
            };
            if (MessageBox.Show(this, mensaje + "\nEsta acción se realizará en el servidor.",
                "Confirmar publicación", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            enviando = true;
            btnPublicar.Enabled = false;
            btnCancelar.Enabled = false;
            cboAccion.Enabled = false;
            lblInformacion.Text = "Enviando una sola vez...";
            try
            {
                // No se reintenta un POST: el servidor pudo recibirlo aunque la conexión falle.
                await ReviewWriteApi.PublicarAsync(http, gitLab, servidor, proyecto,
                    numero, token, accion, txtNuevoComentario.Text, CancellationToken.None);
                Publicado = true;
                enviando = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or HttpRequestException or TaskCanceledException)
            {
                lblInformacion.Text = "No se confirmó la publicación. Comprueba el servidor antes de reintentar.";
                MessageBox.Show(this, ex.Message + "\n\nComprueba la solicitud en la web antes de repetir la acción.",
                    "Publicación no confirmada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                enviando = false;
                btnPublicar.Enabled = true;
                btnCancelar.Enabled = true;
                cboAccion.Enabled = true;
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e) { if (!enviando) Close(); }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (enviando) { e.Cancel = true; return; }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            http.Dispose(); base.OnFormClosed(e);
        }
    }
}
