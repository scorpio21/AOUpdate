using AOUpdate.Core;
using System;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Lista, descarga y sube adjuntos de una incidencia Jira.</summary>
    public partial class FrmAdjuntosJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromMinutes(3) };
        private readonly CancellationTokenSource cierre = new();
        private bool ocupado;

        public FrmAdjuntosJira() : this("", "AO-1", "", "") { }

        public FrmAdjuntosJira(string sitio, string clave, string correo, string token)
        {
            InitializeComponent();
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            Text = "Adjuntos Jira — " + clave;
            lblTitulo.Text = "ADJUNTOS JIRA  ·  " + clave;
            Icon = IconosAplicacion.AdjuntosJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnSubir, "success");
            JiraModernUI.EstilizarBoton(btnDescargar, "primary");
            JiraModernUI.EstilizarBoton(btnEliminar, "danger");
            btnActualizar.Click += async (_, _) => await ActualizarAsync();
            btnDescargar.Click += async (_, _) => await DescargarAsync();
            btnSubir.Click += async (_, _) => await SubirAsync();
            btnEliminar.Click += async (_, _) => await EliminarAsync();
            lista.SelectedIndexChanged += (_, _) => ActualizarBotones();
            Shown += async (_, _) =>
            {
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) await ActualizarAsync();
            };
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void ActualizarBotones()
        {
            btnActualizar.Enabled = btnSubir.Enabled = !ocupado;
            btnDescargar.Enabled = btnEliminar.Enabled = !ocupado && lista.SelectedItems.Count == 1;
        }

        private async Task ActualizarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested) return;
            ocupado = true; ActualizarBotones(); lblEstado.Text = "Consultando adjuntos...";
            try
            {
                var items = await JiraIssueAttachments.ListarAsync(http, sitio, clave, correo, token, cierre.Token);
                if (IsDisposed || cierre.IsCancellationRequested) return;
                lista.Items.Clear();
                foreach (var a in items)
                {
                    var item = new ListViewItem(a.Nombre);
                    item.SubItems.Add((a.Tamano / 1024.0).ToString("N1") + " KB");
                    item.SubItems.Add(a.Autor);
                    item.Tag = a;
                    lista.Items.Add(item);
                }
                lblEstado.Text = items.Count + " archivo(s) adjunto(s).";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or FormatException or System.Text.Json.JsonException)
            { if (!IsDisposed) lblEstado.Text = ex.Message; }
            finally { ocupado = false; if (!IsDisposed) ActualizarBotones(); }
        }

        private async Task DescargarAsync()
        {
            if (ocupado || lista.SelectedItems.Count != 1 || lista.SelectedItems[0].Tag is not JiraIssueAttachments.Adjunto a) return;
            using var dialogo = new SaveFileDialog { FileName = Path.GetFileName(a.Nombre), Title = "Guardar adjunto de Jira", OverwritePrompt = true };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            if (File.Exists(dialogo.FileName))
            {
                MessageBox.Show(this, "El archivo ya existe. Elige un nombre diferente para no sobrescribirlo.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ocupado = true; ActualizarBotones(); lblEstado.Text = "Descargando archivo...";
            try
            {
                await JiraIssueAttachments.DescargarAsync(http, sitio, a.Id, correo, token, dialogo.FileName, cierre.Token);
                if (!IsDisposed) lblEstado.Text = "Descargado: " + a.Nombre;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or IOException or UnauthorizedAccessException)
            { if (!IsDisposed) MessageBox.Show(this, ex.Message, "Descargar adjunto", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { ocupado = false; if (!IsDisposed) ActualizarBotones(); }
        }

        private async Task EliminarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested || lista.SelectedItems.Count != 1 ||
                lista.SelectedItems[0].Tag is not JiraIssueAttachments.Adjunto adjunto) return;

            if (!JiraModernUI.Confirmar(this, "Eliminar adjunto Jira",
                "¿Eliminar definitivamente el adjunto '" + adjunto.Nombre + "' de " + clave + "?\nEsta acción no se puede deshacer.")) return;

            ocupado = true; ActualizarBotones(); lblEstado.Text = "Eliminando adjunto...";
            bool eliminado = false;
            try
            {
                await JiraIssueAttachments.EliminarAsync(http, sitio, adjunto.Id, correo, token, cierre.Token);
                if (!IsDisposed && !cierre.IsCancellationRequested)
                {
                    eliminado = true;
                    lblEstado.Text = "Adjunto eliminado: " + adjunto.Nombre;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Message, "Eliminar adjunto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                ocupado = false;
                if (!IsDisposed)
                {
                    ActualizarBotones();
                    if (eliminado && !cierre.IsCancellationRequested) await ActualizarAsync();
                }
            }
        }

        private async Task SubirAsync()
        {
            if (ocupado) return;
            using var dialogo = new OpenFileDialog { Title = "Seleccionar archivo para Jira", CheckFileExists = true };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                var info = new FileInfo(dialogo.FileName);
                if (info.Length == 0 || info.Length > JiraIssueAttachments.MaximoSubida)
                { MessageBox.Show(this, "El archivo debe tener entre 1 byte y 25 MB.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { MessageBox.Show(this, ex.Message, "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!JiraModernUI.Confirmar(this, "Subir adjunto", "¿Subir '" + Path.GetFileName(dialogo.FileName) + "' a " + clave + "?")) return;
            ocupado = true; ActualizarBotones(); lblEstado.Text = "Subiendo archivo...";
            try
            {
                await JiraIssueAttachments.SubirAsync(http, sitio, clave, correo, token, dialogo.FileName, cierre.Token);
                if (!IsDisposed) lblEstado.Text = "Archivo subido correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or IOException or UnauthorizedAccessException)
            { if (!IsDisposed) MessageBox.Show(this, ex.Message, "Subir adjunto", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { ocupado = false; if (!IsDisposed) { ActualizarBotones(); await ActualizarAsync(); } }
        }
    }
}
