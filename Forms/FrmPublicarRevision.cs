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
        private readonly bool oscuro;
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
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.oscuro = oscuro;
            this.gitLab = gitLab;
            this.servidor = servidor;
            this.proyecto = proyecto;
            this.numero = numero;
            this.token = token;
            cboAccion.Items.Add("Publicar comentario");
            cboAccion.Items.Add("Aprobar revisión");
            if (!gitLab) cboAccion.Items.Add("Solicitar cambios");
            cboAccion.SelectedIndex = 0;
            foreach (Button boton in new[] { btnPublicar, btnCancelar }) boton.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnPublicar, "Valida el contenido y solicita confirmación antes de enviarlo al servidor.", "Publicar");
            ayuda.SetToolTip(btnCancelar, "Cierra el editor sin publicar.", "Cancelar");
            AcceptButton = null;
            ConfigurarEstadoInferior();

        }

        private void ConfigurarEstadoInferior()
        {
            // Exclusivamente en ejecución, sin alterar los recursos del diseñador.
            layout.SuspendLayout();
            filaBotones.Controls.Remove(lblInformacion);
            filaBotones.WrapContents = true;
            filaBotones.AutoSize = true;
            filaBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.RowStyles[5].SizeType = SizeType.AutoSize;
            layout.RowCount = 7;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            lblInformacion.AutoSize = false;
            lblInformacion.AutoEllipsis = false;
            lblInformacion.UseMnemonic = false;
            lblInformacion.Dock = DockStyle.Fill;
            lblInformacion.Margin = new Padding(3, 4, 3, 3);
            layout.Controls.Add(lblInformacion, 0, 6);
            layout.ResumeLayout(true);
            lblInformacion.TextChanged += (_, _) => AjustarAlturaEstado();
            lblInformacion.SizeChanged += (_, _) => AjustarAlturaEstado();
            lblInformacion.FontChanged += (_, _) => AjustarAlturaEstado();
            Shown += (_, _) => AjustarAlturaEstado();
            AjustarAlturaEstado();
        }

        private void AjustarAlturaEstado()
        {
            if (lblInformacion.Width <= 0 || layout.RowStyles.Count < 7) return;
            var medida = TextRenderer.MeasureText(lblInformacion.Text, lblInformacion.Font,
                new Size(lblInformacion.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            float altura = Math.Max(lblInformacion.Font.Height, medida.Height) + lblInformacion.Margin.Vertical + 4F * DeviceDpi / 96F;
            if (Math.Abs(layout.RowStyles[6].Height - altura) > 0.5F)
                layout.RowStyles[6].Height = altura;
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
                FrmDialogoTematico.Mostrar(this, ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string mensaje = accion switch
            {
                ReviewWriteApi.Accion.Aprobar => "¿Confirmas la APROBACIÓN de esta solicitud?",
                ReviewWriteApi.Accion.SolicitarCambios => "¿Confirmas que quieres SOLICITAR CAMBIOS?",
                _ => "¿Publicar el comentario?"
            };
            if (!ConfirmarPublicacion(mensaje)) return;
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
                FrmDialogoTematico.Mostrar(this, ex.Message + "\n\nComprueba la solicitud en la web antes de repetir la acción.",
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
        private bool ConfirmarPublicacion(string mensaje)
        {
            using var ventana = new Form
            {
                Text = "Confirmar publicación", Font = Font, Icon = Icon,
                StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false,
                AutoScaleMode = AutoScaleMode.Font, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            var panel = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, Padding = new Padding(16), Dock = DockStyle.Fill };
            var texto = new Label { Text = mensaje + "\nEsta acción se realizará en el servidor.",
                AutoSize = true, MaximumSize = new Size(480, 0), UseMnemonic = false, Margin = new Padding(0, 0, 0, 16) };
            var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false };
            var cancelar = new Button { Name = "btnNoPublicarRevision", Text = "Cancelar", DialogResult = DialogResult.No,
                Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            var aceptar = new Button { Name = "btnConfirmarPublicarRevision", Text = "Publicar", DialogResult = DialogResult.Yes,
                Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            botones.Controls.Add(cancelar); botones.Controls.Add(aceptar);
            panel.Controls.Add(texto, 0, 0); panel.Controls.Add(botones, 0, 1);
            ventana.Controls.Add(panel);
            ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;
            TemaConfiguracion.Aplicar(ventana, oscuro);
            IconosBotonesSecundarios.Aplicar(ventana, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmPublicarRevision));
            TemaControlesOscuro.Aplicar(ventana, oscuro);
            using var ayuda = new AyudaEmergente(oscuro);
            ayuda.SetToolTip(aceptar, "Confirma el envío de la acción seleccionada al servidor.", "Publicar");
            ayuda.SetToolTip(cancelar, "Vuelve al editor sin enviar nada al servidor.", "Cancelar");
            ventana.Shown += (_, _) => { ventana.ActiveControl = cancelar; cancelar.Focus(); };
            return ReviewNavigation.Mostrar(this, ventana) == DialogResult.Yes;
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
