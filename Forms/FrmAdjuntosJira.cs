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
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            Text = "Adjuntos Jira — " + clave;
            lblTitulo.Text = "ADJUNTOS JIRA  ·  " + clave;
            Icon = IconosAplicacion.AdjuntosJira;
            JiraModernUI.Aplicar(this);
            TemaControlesOscuro.AplicarListaOscura(lista);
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
            btnEliminar.Enabled = !ocupado && lista.SelectedItems.Count > 0;
            btnEliminar.Text = lista.SelectedItems.Count > 1 ? "Eliminar varios" : "Eliminar";
            btnDescargar.Text = lista.SelectedItems.Count > 1 ? "Descargar varios" : "Descargar";
        }

        // Las operaciones de lote usan ConfigureAwait(false) y pueden comunicar progreso
        // desde un hilo de trabajo. Los controles WinForms solo se modifican en el hilo UI.
        private void MostrarProgresoSeguro(string mensaje)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => MostrarProgresoSeguro(mensaje)));
                    return;
                }
                if (!IsDisposed && !Disposing) lblEstado.Text = mensaje;
            }
            catch (InvalidOperationException)
            {
                // La ventana puede cerrar su handle mientras llega un progreso pendiente.
            }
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
            ColumnasAdaptables.Actualizar(lista, columnaRelleno: 0);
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
                FrmDialogoTematico.Mostrar(this, "El archivo ya existe. Elige un nombre diferente para no sobrescribirlo.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            { if (!IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message, "Descargar adjunto", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
                FrmDialogoTematico.Mostrar(this, ex.Message, "Descarga múltiple", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        MostrarProgresoSeguro($"Descargando {actual}/{cantidad}: {nombre}");
                    }, cierre.Token);
                if (!IsDisposed) lblEstado.Text = $"Descargados {total} archivo(s) correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or IOException or ArgumentException or UnauthorizedAccessException)
            {
                if (!IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message,
                    "Descarga múltiple", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { ocupado = false; if (!IsDisposed) ActualizarBotones(); }
        }

        private async Task EliminarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested || lista.SelectedItems.Count == 0) return;
            if (lista.SelectedItems.Count > 1)
            {
                await EliminarVariosAsync();
                return;
            }
            if (lista.SelectedItems[0].Tag is not JiraIssueAttachments.Adjunto adjunto) return;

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
                if (!IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message, "Eliminar adjunto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private async Task EliminarVariosAsync()
        {
            var seleccionados = new List<JiraIssueAttachments.Adjunto>();
            foreach (ListViewItem item in lista.SelectedItems)
                if (item.Tag is JiraIssueAttachments.Adjunto adjunto) seleccionados.Add(adjunto);

            IReadOnlyList<JiraIssueAttachments.Adjunto> plan;
            try { plan = JiraIssueAttachments.PrepararEliminacionLote(seleccionados); }
            catch (ArgumentException ex)
            {
                FrmDialogoTematico.Mostrar(this, ex.Message, "Eliminar adjuntos Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var nombres = new System.Text.StringBuilder();
            foreach (var adjunto in plan) nombres.AppendLine("• " + adjunto.Nombre);
            if (!JiraModernUI.Confirmar(this, "Eliminar varios adjuntos de Jira",
                $"¿Eliminar definitivamente estos {plan.Count} adjuntos de {clave}?\n\n" +
                nombres + "\nEsta acción no se puede deshacer. Si falla uno, los anteriores ya estarán eliminados.", true)) return;

            ocupado = true; ActualizarBotones();
            bool refrescar = false;
            try
            {
                int eliminados = await JiraIssueAttachments.EliminarLoteAsync(
                    http, sitio, correo, token, plan,
                    (actual, total, nombre) =>
                    {
                        MostrarProgresoSeguro($"Eliminando {actual}/{total}: {nombre}");
                    }, cierre.Token);
                refrescar = eliminados > 0;
                if (!IsDisposed) lblEstado.Text = $"Eliminados {eliminados} adjunto(s) correctamente.";
            }
            catch (OperationCanceledException)
            {
                refrescar = true;
            }
            catch (HttpRequestException ex)
            {
                refrescar = true;
                if (!IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message, "Eliminar varios adjuntos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                ocupado = false;
                if (!IsDisposed)
                {
                    ActualizarBotones();
                    if (refrescar && !cierre.IsCancellationRequested) await ActualizarAsync();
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
                FrmDialogoTematico.Mostrar(this, ex.Message, "Adjuntos Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        MostrarProgresoSeguro($"Subiendo {actual}/{total}: {nombre}");
                    }, cierre.Token);
                if (!IsDisposed) lblEstado.Text = $"Se subieron {subidos} archivo(s) correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or ArgumentException or IOException or UnauthorizedAccessException)
            {
                if (!IsDisposed) FrmDialogoTematico.Mostrar(this, ex.Message,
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
