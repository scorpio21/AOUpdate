using AOUpdate.Core;
using System;
using System.ComponentModel;
using System.IO;
using System.Collections.Generic;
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
        private IReadOnlyList<JiraIssueAttachments.Adjunto> adjuntos = Array.Empty<JiraIssueAttachments.Adjunto>();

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
            txtBuscar.TextChanged += (_, _) => MostrarAdjuntos();
            cmbOrden.SelectedIndexChanged += (_, _) => MostrarAdjuntos();
            cmbOrden.SelectedIndex = 0;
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
            btnDescargar.Enabled = !ocupado && lista.SelectedItems.Count > 0;
            btnEliminar.Enabled = !ocupado && lista.SelectedItems.Count == 1;
            btnDescargar.Text = lista.SelectedItems.Count > 1 ? "Descargar varios" : "Descargar";
        }

        private void MostrarAdjuntos()
        {
            if (IsDisposed || lista.IsDisposed) return;
            var seleccionados = new HashSet<long>();
            foreach (ListViewItem item in lista.SelectedItems)
                if (item.Tag is JiraIssueAttachments.Adjunto elegido) seleccionados.Add(elegido.Id);
            var orden = (JiraAttachmentView.Orden)Math.Max(0, cmbOrden.SelectedIndex);
            var visibles = JiraAttachmentView.FiltrarOrdenar(adjuntos, txtBuscar.Text, orden);
            lista.BeginUpdate();
            try
            {
                lista.Items.Clear();
                foreach (var archivo in visibles)
                {
                    var fila = new ListViewItem(archivo.Nombre);
                    fila.SubItems.Add((archivo.Tamano / 1024.0).ToString("N1") + " KB");
                    fila.SubItems.Add(archivo.Autor);
                    fila.Tag = archivo;
                    lista.Items.Add(fila);
                    if (seleccionados.Contains(archivo.Id)) fila.Selected = true;
                }
            }
            finally { lista.EndUpdate(); }
            lblEstado.Text = $"Mostrando {visibles.Count} de {adjuntos.Count} adjunto(s) · " +
                $"Total: {JiraAttachmentView.TamanoTotal(adjuntos) / 1024.0:N1} KB";
            ActualizarBotones();
        }

        private async Task ActualizarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested) return;
            ocupado = true; ActualizarBotones(); lblEstado.Text = "Consultando adjuntos...";
            try
            {
                var items = await JiraIssueAttachments.ListarAsync(http, sitio, clave, correo, token, cierre.Token);
                if (IsDisposed || cierre.IsCancellationRequested) return;
                adjuntos = items;
                MostrarAdjuntos();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or FormatException or System.Text.Json.JsonException)
            { if (!IsDisposed) lblEstado.Text = ex.Message; }
            finally { ocupado = false; if (!IsDisposed) ActualizarBotones(); }
        }

        private async Task DescargarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested || lista.SelectedItems.Count == 0) return;
            if (lista.SelectedItems.Count > 1)
            {
                await DescargarVariosAsync();
                return;
            }
            if (lista.SelectedItems[0].Tag is not JiraIssueAttachments.Adjunto a) return;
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

        private async Task DescargarVariosAsync()
        {
            var seleccionados = new List<JiraIssueAttachments.Adjunto>();
            foreach (ListViewItem item in lista.SelectedItems)
                if (item.Tag is JiraIssueAttachments.Adjunto a) seleccionados.Add(a);
            if (seleccionados.Count < 2) return;
            using var dialogo = new FolderBrowserDialog
            {
                Description = "Selecciona la carpeta para descargar los adjuntos de Jira",
                ShowNewFolderButton = true
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try { JiraIssueAttachments.PrepararDescargaLote(seleccionados, dialogo.SelectedPath); }
            catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Descarga múltiple", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!JiraModernUI.Confirmar(this, "Descargar adjuntos",
                $"¿Descargar {seleccionados.Count} archivos de {clave} a la carpeta seleccionada?")) return;
            ocupado = true; ActualizarBotones();
            try
            {
                int total = await JiraIssueAttachments.DescargarLoteAsync(
                    http, sitio, correo, token, seleccionados, dialogo.SelectedPath,
                    (actual, cantidad, nombre) =>
                    {
                        if (!IsDisposed) lblEstado.Text = $"Descargando {actual}/{cantidad}: {nombre}";
                    }, cierre.Token);
                if (!IsDisposed) lblEstado.Text = $"Descargados {total} archivo(s) correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or IOException or ArgumentException or UnauthorizedAccessException)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Message,
                    "Descarga múltiple", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            if (ocupado || cierre.IsCancellationRequested) return;
            using var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivos para Jira",
                CheckFileExists = true,
                Multiselect = true
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            IReadOnlyList<string> archivos;
            try { archivos = JiraIssueAttachments.ValidarLote(dialogo.FileNames); }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Adjuntos Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string pregunta = archivos.Count == 1
                ? "¿Subir '" + Path.GetFileName(archivos[0]) + "' a " + clave + "?"
                : "¿Subir los " + archivos.Count + " archivos seleccionados a " + clave + "? " +
                  "Se subirán uno a uno. Si uno falla, los anteriores permanecerán en Jira.";
            if (!JiraModernUI.Confirmar(this, "Subir adjuntos", pregunta)) return;

            ocupado = true; ActualizarBotones();
            try
            {
                int subidos = await JiraIssueAttachments.SubirLoteAsync(
                    http, sitio, clave, correo, token, archivos,
                    (actual, total, nombre) =>
                    {
                        if (!IsDisposed) lblEstado.Text = $"Subiendo {actual}/{total}: {nombre}";
                    }, cierre.Token);
                if (!IsDisposed) lblEstado.Text = $"Se subieron {subidos} archivo(s) correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or IOException or UnauthorizedAccessException)
            {
                if (!IsDisposed) MessageBox.Show(this, ex.Message,
                    "Subir adjuntos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                ocupado = false;
                if (!IsDisposed && !cierre.IsCancellationRequested)
                {
                    ActualizarBotones();
                    await ActualizarAsync();
                }
            }
        }
    }
}
