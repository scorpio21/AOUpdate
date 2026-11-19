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
            btnListarIssues.Click += ListarIssues_Click;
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
            btnListarIssues.Enabled = false;
            lblEstadoIssue.Text = "Consultando GitHub...";
            try
            {
                int numero = GitHubIssueLookup.ParsearNumero(txtIncidencia.Text);
                string repositorio = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                var issue = await GitHubIssueLookup.ConsultarAsync(clienteIssues, repositorio, numero,
                    cts.Token, txtTokenIssue.Text);
                if (!IsDisposed && !Disposing && consultaCts == cts)
                {
                    lblEstadoIssue.Text = $"#{issue.Numero} [{(issue.Estado == "open" ? "Abierta" : "Cerrada")}] {issue.Titulo}";
                    lblEstadoIssue.Tag = issue.Url;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing && consultaCts == cts) lblEstadoIssue.Text = ex.Message;
            }
            finally
            {
                // Limpiar la referencia antes de Dispose evita que FormClosed o una
                // consulta posterior intenten cancelar un objeto ya liberado.
                if (ReferenceEquals(consultaCts, cts))
                {
                    consultaCts = null;
                    if (!IsDisposed && !Disposing) { btnConsultarIssue.Enabled = true; btnListarIssues.Enabled = true; }
                }
                cts.Dispose();
            }
        }

        private async void ListarIssues_Click(object sender, EventArgs e)
        {
            CancelarConsultaPendiente();
            var cts = new CancellationTokenSource();
            consultaCts = cts;
            btnConsultarIssue.Enabled = false;
            btnListarIssues.Enabled = false;
            lblEstadoIssue.Text = "Buscando incidencias abiertas...";
            try
            {
                var repo = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                var issues = await GitHubIssueLookup.ListarAbiertasAsync(clienteIssues, repo, cts.Token, txtTokenIssue.Text);
                if (IsDisposed || Disposing || consultaCts != cts) return;
                if (issues.Count == 0) { lblEstadoIssue.Text = "No se encontraron incidencias abiertas."; return; }
                using var selector = new Form
                {
                    Text = "Seleccionar Issue de GitHub", StartPosition = FormStartPosition.CenterParent,
                    MinimumSize = new Size(500, 330), Size = new Size(690, 440),
                    BackColor = BackColor, ForeColor = ForeColor
                };
                var lista = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false,
                    BackColor = txtMensaje.BackColor, ForeColor = txtMensaje.ForeColor };
                foreach (var issue in issues) lista.Items.Add(new ElementoIssue(issue));
                var botonesSeleccion = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44,
                    FlowDirection = FlowDirection.RightToLeft };
                var elegir = new Button { Text = "Seleccionar", Width = 110, DialogResult = DialogResult.OK };
                var cancelar = new Button { Text = "Cancelar", Width = 100, DialogResult = DialogResult.Cancel };
                botonesSeleccion.Controls.Add(cancelar);
                botonesSeleccion.Controls.Add(elegir);
                selector.Controls.Add(lista);
                selector.Controls.Add(botonesSeleccion);
                selector.AcceptButton = elegir;
                selector.CancelButton = cancelar;
                lista.DoubleClick += (_, _) => { if (lista.SelectedItem != null) selector.DialogResult = DialogResult.OK; };
                if (selector.ShowDialog(this) == DialogResult.OK && lista.SelectedItem is ElementoIssue elegido)
                {
                    txtIncidencia.Text = $"#{elegido.Issue.Numero}";
                    lblEstadoIssue.Text = $"#{elegido.Issue.Numero} [Abierta] {elegido.Issue.Titulo}";
                    lblEstadoIssue.Tag = elegido.Issue.Url;
                }
                else lblEstadoIssue.Text = $"{issues.Count} incidencias abiertas (primeras 100 como máximo).";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                if (!IsDisposed && !Disposing && consultaCts == cts) lblEstadoIssue.Text = ex.Message;
            }
            finally
            {
                if (ReferenceEquals(consultaCts, cts))
                {
                    consultaCts = null;
                    if (!IsDisposed && !Disposing) { btnConsultarIssue.Enabled = true; btnListarIssues.Enabled = true; }
                }
                cts.Dispose();
            }
        }

        private sealed class ElementoIssue
        {
            public GitHubIssueLookup.Incidencia Issue { get; }
            public ElementoIssue(GitHubIssueLookup.Incidencia issue) => Issue = issue;
            public override string ToString() => $"#{Issue.Numero} — {Issue.Titulo}";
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
            btnListarIssues.BackColor = btnConsultarIssue.BackColor;
            btnListarIssues.ForeColor = texto;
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
