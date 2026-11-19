using System;
using AOUpdate.Core;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmMensajeCommit : Form
    {
        private readonly string remoteGitHub;
        private readonly HttpClient clienteIssues = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        private CancellationTokenSource consultaCts;
        public string Mensaje => GitIssueCommitMessage.Crear(txtMensaje.Text, txtIncidencia.Text, chkCerrarIncidencia.Checked);

        public string[] ArchivosSeleccionados => GitCommitFileSelection.RutasSeleccionadas(
            listaArchivos.CheckedItems.Cast<GitCommitFileSelection.Item>());

        public FrmMensajeCommit(IReadOnlyList<GitCommitFileSelection.Item> archivos, bool modoOscuro, string remoteGitHub = "")
        {
            InitializeComponent();
            this.remoteGitHub = remoteGitHub;
            // Reutiliza exclusivamente la credencial GitHub guardada por el visor de revisiones.
            // Nunca se registra, se exporta ni se añade al mensaje de commit.
            try { txtTokenIssue.Text = new ReviewTokenStore().Cargar(false, ""); }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or
                System.Text.Json.JsonException or System.Security.Cryptography.CryptographicException)
            { lblEstadoIssue.Text = "No se pudo leer el token guardado. Puedes introducir uno temporal."; }
            btnConsultarIssue.Click += ConsultarIssue_Click;
            txtIncidencia.TextChanged += (_, _) => lblEstadoIssue.Text = "Issue sin consultar.";
            FormClosed += (_, _) =>
            {
                CancelarConsultaPendiente();
                clienteIssues.Dispose();
            };
            foreach (var archivo in archivos)
                listaArchivos.Items.Add(archivo, true);
            listaArchivos.DisplayMember = nameof(GitCommitFileSelection.Item.Etiqueta);
            AplicarTema(modoOscuro);
            btnSubir.Click += ValidarAntesDeSubir;
        }

        // No conservar una referencia a CancellationTokenSource una vez liberado.
        // Cancelar una consulta ya terminada no debe lanzar ObjectDisposedException.
        private void CancelarConsultaPendiente()
        {
            var anterior = consultaCts;
            consultaCts = null;
            if (anterior == null) return;
            try { anterior.Cancel(); }
            catch (ObjectDisposedException) { /* La consulta ya finalizó. */ }
        }

        private async void ConsultarIssue_Click(object sender, EventArgs e)
        {
            CancelarConsultaPendiente();
            var cts = new CancellationTokenSource();
            consultaCts = cts;
            btnConsultarIssue.Enabled = false;
            lblEstadoIssue.Text = "Consultando GitHub...";
            try
            {
                int numero = GitHubIssueLookup.ParsearNumero(txtIncidencia.Text);
                string repositorio = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                var issue = await GitHubIssueLookup.ConsultarAsync(clienteIssues, repositorio, numero,
                    cts.Token, txtTokenIssue.Text);
                if (!IsDisposed && consultaCts == cts)
                {
                    lblEstadoIssue.Text = $"#{issue.Numero} [{(issue.Estado == "open" ? "Abierta" : "Cerrada")}] {issue.Titulo}";
                    lblEstadoIssue.Tag = issue.Url;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && consultaCts == cts) lblEstadoIssue.Text = ex.Message;
            }
            finally
            {
                // Limpiar la referencia antes de Dispose evita que FormClosed o una
                // consulta posterior intenten cancelar un objeto ya liberado.
                if (ReferenceEquals(consultaCts, cts))
                {
                    consultaCts = null;
                    if (!IsDisposed && !Disposing) btnConsultarIssue.Enabled = true;
                }
                cts.Dispose();
            }
        }

        private void ValidarAntesDeSubir(object sender, EventArgs e)
        {
            try
            {
                _ = Mensaje;
                if (ArchivosSeleccionados.Length == 0)
                    throw new ArgumentException("Selecciona al menos un archivo para el commit.");
            }
            catch (ArgumentException ex)
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, ex.Message, "Mensaje de commit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            Color campo = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
            Color textoCampo = oscuro ? Color.WhiteSmoke : SystemColors.WindowText;

            BackColor = fondo;
            ForeColor = texto;
            tabla.BackColor = fondo;
            botones.BackColor = fondo;
            lblMensaje.BackColor = fondo;
            lblMensaje.ForeColor = texto;
            lblArchivos.BackColor = fondo;
            lblArchivos.ForeColor = texto;

            txtTokenIssue.BackColor = campo;
            txtTokenIssue.ForeColor = textoCampo;
            lblTokenIssue.ForeColor = texto;
            txtIncidencia.BackColor = campo;
            txtIncidencia.ForeColor = textoCampo;
            chkCerrarIncidencia.ForeColor = texto;
            lblIncidencia.ForeColor = texto;
            lblNotaIncidencia.ForeColor = texto;
            lblEstadoIssue.ForeColor = texto;
            btnConsultarIssue.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
            btnConsultarIssue.ForeColor = texto;
            txtMensaje.BackColor = campo;
            txtMensaje.ForeColor = textoCampo;
            listaArchivos.BackColor = campo;
            listaArchivos.ForeColor = textoCampo;

            foreach (Button boton in new[] { btnSubir, btnCancelar })
            {
                boton.UseVisualStyleBackColor = false;
                boton.FlatStyle = FlatStyle.Flat;
                boton.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
                boton.ForeColor = oscuro ? Color.WhiteSmoke : Color.Black;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(105, 105, 110) : Color.FromArgb(180, 180, 180);
            }
        }
    }
}
