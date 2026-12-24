using System;
using AOUpdate.Core;
using System.Drawing;
using System.Diagnostics;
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
        private void btnVerTokenIssue_Click(object sender, EventArgs e)
        {
            txtTokenIssue.UseSystemPasswordChar = !txtTokenIssue.UseSystemPasswordChar;
            ActualizarIconoTokenIssue();
            txtTokenIssue.Focus();
        }

        private void ActualizarIconoTokenIssue()
        {
            bool oculto = txtTokenIssue.UseSystemPasswordChar;
            btnVerTokenIssue.Image = oculto ? TokenVisibilityIcons.Oculto : TokenVisibilityIcons.Visible;
            btnVerTokenIssue.AccessibleName = oculto ? "Mostrar token" : "Ocultar token";
        }

        private void btnCopiarTokenIssue_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTokenIssue.Text)) return;
            try
            {
                Clipboard.SetText(txtTokenIssue.Text);
                FrmDialogoTematico.Mostrar(this,
                    "Token copiado. No lo compartas y limpia el portapapeles cuando termines.",
                    "Copiar token", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                FrmDialogoTematico.Mostrar(this, "Windows no pudo acceder al portapapeles.",
                    "Copiar token", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private readonly string remoteGitHub;
        private readonly HttpClient clienteIssues = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        private readonly TokenExpiryReminder recordatorioCaducidadIssue = new TokenExpiryReminder();
        private CancellationTokenSource consultaCts;
        private GitHubIssueLookup.Incidencia issueActual;
        public string Mensaje => JiraIssueCommitMessage.Crear(
            GitIssueCommitMessage.Crear(txtMensaje.Text, txtIncidencia.Text, chkCerrarIncidencia.Checked),
            txtJira.Text);

        public string[] ArchivosSeleccionados => GitCommitFileSelection.RutasSeleccionadas(
            listaArchivos.CheckedItems.Cast<GitCommitFileSelection.Item>());

        private readonly string carpetaRepositorio;
        private CancellationTokenSource generarCts;
        // Ajustes de Ollama (null: Generar crea solo el borrador sin IA).
        private readonly OllamaAjustes ollama;
        private bool generandoConIa;
        private bool generacionCanceladaPorUsuario;
        // Mientras es true, los avisos de Ollama escriben en el cuadro del mensaje (Issue #50).
        private bool mostrandoEnDirecto;

        public FrmMensajeCommit(IReadOnlyList<GitCommitFileSelection.Item> archivos, bool modoOscuro, string remoteGitHub = "",
            string carpetaRepositorio = "", OllamaAjustes ollama = null)
        {
            this.ollama = ollama;
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            ActualizarIconoTokenIssue();
            Icon = AOUpdate.Core.IconosAplicacion.CommitPush;
            this.remoteGitHub = remoteGitHub;
            this.carpetaRepositorio = carpetaRepositorio;
            // El PAT de Configuración es el predeterminado; cualquier edición aquí es temporal.
            // Nunca se registra, se exporta ni se añade al mensaje de commit.
            try { txtTokenIssue.Text = ConfigGit.CargarTokenHabitual() ?? ""; }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or
                System.Text.Json.JsonException or System.Security.Cryptography.CryptographicException)
            { lblEstadoIssue.Text = "No se pudo leer el token guardado. Puedes introducir uno temporal."; }
            txtTokenIssue.TextChanged += (_, _) => recordatorioCaducidadIssue.Reiniciar();
            if (string.IsNullOrWhiteSpace(txtTokenIssue.Text))
                lblEstadoIssue.Text = "Configura el PAT principal en Seguridad o introduce uno temporal.";
            btnConsultarIssue.Click += ConsultarIssue_Click;
            btnListarIssues.Click += ListarIssues_Click;
            btnConsultarJira.Click += (_, _) =>
            {
                using var ventana = new FrmConsultaJira(txtJira.Text, BackColor.GetBrightness() < 0.5f);
                ReviewNavigation.Mostrar(this, ventana);
            };
            btnDetallesIssue.Click += (_, _) => MostrarDetalles();
            btnAbrirIssue.Click += (_, _) => AbrirIssue();
            txtIncidencia.TextChanged += (_, _) =>
            {
                LimpiarIssueActual();
                lblEstadoIssue.Text = "Issue sin consultar.";
            };
            FormClosed += (_, _) =>
            {
                generarCts?.Cancel();
                CancelarConsultaPendiente();
                clienteIssues.Dispose();
            };
            foreach (var archivo in archivos)
                listaArchivos.Items.Add(archivo, archivo.MarcadoPorDefecto);
            listaArchivos.DisplayMember = nameof(GitCommitFileSelection.Item.Etiqueta);
            AplicarTema(modoOscuro);
            // Ajustes exclusivamente en ejecución; no cambiar el diseñador.
            txtTokenIssue.Width = 180;
            btnCopiarTokenIssue.Width = 73;
            btnConsultarIssue.Width = 98;
            btnListarIssues.Width = 115;
            btnDetallesIssue.Width = 92;
            btnAbrirIssue.Width = 122;
            btnConsultarJira.Width = 125;
            btnCancelar.Width = 100;
            var ayuda = new AyudaEmergente(modoOscuro);
            ayuda.SetToolTip(btnConsultarIssue, "Consulta la incidencia indicada en el repositorio actual.", "Consultar Issue");
            ayuda.SetToolTip(btnListarIssues, "Lista las incidencias abiertas del repositorio actual.", "Ver abiertas");
            ayuda.SetToolTip(btnCopiarTokenIssue, "Copia una credencial sensible. No la compartas y limpia el portapapeles después.", "Copiar token");
            ayuda.SetToolTip(btnVerTokenIssue, "Alterna la visibilidad de la credencial. No la muestres en capturas.", "Mostrar u ocultar token");
            ayuda.SetToolTip(btnDetallesIssue, "Muestra los detalles de la incidencia consultada.", "Detalles");
            ayuda.SetToolTip(btnAbrirIssue, "Abre la incidencia consultada en el navegador.", "Abrir GitHub");
            ayuda.SetToolTip(btnConsultarJira, "Abre la consulta de incidencias de Jira.", "Consultar Jira");
            ayuda.SetToolTip(btnGenerarMensaje, ollama == null
                ? "Propone un mensaje a partir de los archivos marcados y las líneas cambiadas (git diff), sin IA. Revisa y ajusta el título antes de subir."
                : "Redacta el mensaje con Ollama en este equipo (modelo " + ollama.Modelo + ") a partir del diff de los archivos marcados. Mientras genera, pulsa de nuevo para cancelar. Si Ollama falla, usa el borrador sin IA.",
                "Generar mensaje");
            ayuda.SetToolTip(btnSubir, "Valida el mensaje y los archivos seleccionados antes de confirmar el commit y push.", "Subir");
            ayuda.SetToolTip(btnCancelar, "Cierra sin realizar commit ni push.", "Cancelar");
            Disposed += (_, _) => ayuda.Dispose();
            foreach (var boton in new[] { btnGenerarMensaje, btnConsultarIssue, btnListarIssues, btnCopiarTokenIssue, btnVerTokenIssue, btnDetallesIssue, btnAbrirIssue, btnConsultarJira, btnSubir, btnCancelar })
                boton.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, modoOscuro);
            IconosBotonesSecundarios.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            ActualizarIconoTokenIssue();
            btnSubir.Click += ValidarAntesDeSubir;
        }

        // Borrador sin IA: archivos marcados + git diff --numstat. Nunca sustituye un mensaje escrito sin confirmación.
        private async void btnGenerarMensaje_Click(object sender, EventArgs e)
        {
            // Mientras Ollama redacta, el botón muestra «Cancelar».
            if (generandoConIa)
            {
                generacionCanceladaPorUsuario = true;
                generarCts?.Cancel();
                return;
            }
            var marcados = listaArchivos.CheckedItems.Cast<GitCommitFileSelection.Item>().ToList();
            if (marcados.Count == 0)
            {
                FrmDialogoTematico.Mostrar(this, "Marca al menos un archivo para generar el mensaje.", "Generar mensaje",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtMensaje.Text) &&
                FrmDialogoTematico.Mostrar(this, "¿Reemplazar el mensaje escrito por uno generado?", "Generar mensaje",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            IReadOnlyDictionary<string, GitCommitMessageGenerator.Lineas> lineas = new Dictionary<string, GitCommitMessageGenerator.Lineas>();
            if (System.IO.Directory.Exists(carpetaRepositorio))
            {
                generarCts?.Cancel();
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                generarCts = cts;
                btnGenerarMensaje.Enabled = false;
                try
                {
                    var args = new List<string> { "diff", "--numstat", "--no-renames", "HEAD", "--" };
                    args.AddRange(GitCommitFileSelection.RutasSeleccionadas(marcados));
                    var r = await GitProcessRunner.RunAsync(carpetaRepositorio, cts.Token, args.ToArray());
                    // Sin HEAD (primer commit) o con error, se genera sin recuento de líneas.
                    if (r.ExitCode == 0) lineas = GitCommitMessageGenerator.ParsearNumstat(r.Output);
                }
                catch (OperationCanceledException) { if (IsDisposed) return; }
                catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException) { }
                finally
                {
                    if (ReferenceEquals(generarCts, cts)) generarCts = null;
                    if (!IsDisposed) btnGenerarMensaje.Enabled = true;
                }
            }
            if (IsDisposed) return;
            var todas = GitCommitMessageGenerator.ContarLineasNuevas(carpetaRepositorio, marcados);
            foreach (var par in lineas) todas[par.Key] = par.Value;
            lineas = todas;
            string borrador = GitCommitMessageGenerator.Generar(marcados, lineas);
            string motivoSinIa = null;
            if (ollama != null)
            {
                var (mensajeIa, motivo) = await GenerarConOllamaAsync(marcados, borrador);
                if (IsDisposed) return;
                if (mensajeIa != null) borrador = mensajeIa;
                motivoSinIa = motivo;
            }
            txtMensaje.Text = borrador;
            if (motivoSinIa != null)
                FrmDialogoTematico.Mostrar(this, "No se pudo usar Ollama: " + motivoSinIa + "\n\nSe ha generado el borrador sin IA.",
                    "Generar mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMensaje.Focus();
            // Selecciona el título para retocarlo directamente.
            int fin = txtMensaje.Text.IndexOf('\r');
            txtMensaje.Select(0, fin < 0 ? txtMensaje.TextLength : fin);
        }

        /// <summary>
        /// Pide el mensaje a Ollama con el diff de los archivos marcados. Devuelve el mensaje, o null
        /// y el motivo (null si lo canceló el usuario) para usar el borrador sin IA.
        /// </summary>
        private async Task<(string Mensaje, string Motivo)> GenerarConOllamaAsync(
            IReadOnlyList<GitCommitFileSelection.Item> marcados, string borrador)
        {
            generarCts?.Cancel();
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(3));
            generarCts = cts;
            string textoBoton = btnGenerarMensaje.Text;
            generandoConIa = true;
            generacionCanceladaPorUsuario = false;
            btnGenerarMensaje.Text = "Cancelar";
            btnGenerarMensaje.Enabled = true;
            try
            {
                string diff = "";
                if (System.IO.Directory.Exists(carpetaRepositorio))
                {
                    var args = new List<string> { "diff", "--no-color", "--no-ext-diff", "HEAD", "--" };
                    args.AddRange(GitCommitFileSelection.RutasSeleccionadas(marcados));
                    var r = await GitProcessRunner.RunAsync(carpetaRepositorio, cts.Token, args.ToArray());
                    if (r.ExitCode == 0) diff = r.Output;
                    diff += OllamaCommitClient.ContenidoArchivosNuevos(carpetaRepositorio, marcados);
                }
                string peticion = OllamaCommitClient.ConstruirPeticionUsuario(borrador, diff);
                // El mensaje se ve mientras Ollama lo escribe; el cuadro no admite cambios hasta terminar.
                txtMensaje.ReadOnly = true;
                txtMensaje.Text = "Generando con Ollama («" + ollama.Modelo.Trim() + "»)…\r\n" +
                    "La primera vez puede tardar más mientras se carga el modelo.";
                mostrandoEnDirecto = true;
                var enDirecto = new Progress<string>(texto =>
                {
                    if (!mostrandoEnDirecto || IsDisposed) return;
                    txtMensaje.Text = OllamaCommitClient.ParaMostrar(texto);
                    txtMensaje.SelectionStart = txtMensaje.TextLength;
                    txtMensaje.ScrollToCaret();
                });
                return (await OllamaCommitClient.GenerarAsync(ollama, peticion, cts.Token, enDirecto), null);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is OperationCanceledException ||
                ex is InvalidOperationException || ex is System.Text.Json.JsonException || ex is System.ComponentModel.Win32Exception)
            {
                return (null, generacionCanceladaPorUsuario || IsDisposed ? null : OllamaCommitClient.Motivo(ex));
            }
            finally
            {
                generandoConIa = false;
                if (ReferenceEquals(generarCts, cts)) generarCts = null;
                // Los avisos pendientes de Progress llegan después: ya no deben escribir.
                mostrandoEnDirecto = false;
                if (!IsDisposed)
                {
                    btnGenerarMensaje.Text = textoBoton;
                    txtMensaje.ReadOnly = false;
                }
            }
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

        private void AvisarErrorIssue(Exception error)
        {
            lblEstadoIssue.Text = error.Message;
            var problema = TokenAuthDiagnostic.Clasificar(error, !string.IsNullOrWhiteSpace(txtTokenIssue.Text));
            if (problema == TokenAuthDiagnostic.Problema.Ninguno) return;
            if (FrmConfirmacionJira.Confirmar(this, "Revisar credencial",
                TokenAuthDiagnostic.Mensaje(problema, "GitHub"), "Revisar", BackColor.GetBrightness() < 0.5f))
            {
                txtTokenIssue.Focus();
                txtTokenIssue.SelectAll();
            }
            // La consulta no se repite automáticamente: requiere un clic explícito.
            // El token guardado mediante DPAPI nunca se reemplaza desde este aviso.
        }

        // Aviso preventivo: no se muestra el token ni se intenta renovarlo.
        private void MostrarAvisoVencimientoIssue(DateTimeOffset? fecha)
        {
            if (IsDisposed || Disposing) return;
            var aviso = recordatorioCaducidadIssue.ObtenerAviso(fecha, DateTimeOffset.UtcNow);
            if (aviso == null) return;
            if (FrmConfirmacionJira.Confirmar(this, "Caducidad próxima del token GitHub",
                aviso + "\n\n¿Quieres revisar y sustituir el token ahora?", "Revisar", BackColor.GetBrightness() < 0.5f))
            {
                txtTokenIssue.Focus();
                txtTokenIssue.SelectAll();
            }
        }

        private async void ConsultarIssue_Click(object sender, EventArgs e)
        {
            CancelarConsultaPendiente();
            LimpiarIssueActual();
            var cts = new CancellationTokenSource();
            consultaCts = cts;
            btnConsultarIssue.Enabled = false;
            btnListarIssues.Enabled = false;
            lblEstadoIssue.Text = "Consultando GitHub...";
            try
            {
                int numero = GitHubIssueLookup.ParsearNumero(txtIncidencia.Text);
                string repositorio = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                DateTimeOffset? fechaVencimiento = null;
                var issue = await GitHubIssueLookup.ConsultarAsync(clienteIssues, repositorio, numero,
                    cts.Token, txtTokenIssue.Text, fecha => fechaVencimiento = fecha);
                if (!IsDisposed && !Disposing && consultaCts == cts)
                {
                    EstablecerIssueActual(issue);
                    MostrarAvisoVencimientoIssue(fechaVencimiento);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing && consultaCts == cts) AvisarErrorIssue(ex);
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
            LimpiarIssueActual();
            var cts = new CancellationTokenSource();
            consultaCts = cts;
            btnConsultarIssue.Enabled = false;
            btnListarIssues.Enabled = false;
            lblEstadoIssue.Text = "Buscando incidencias abiertas...";
            try
            {
                var repo = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                DateTimeOffset? fechaVencimiento = null;
                var issues = await GitHubIssueLookup.ListarAbiertasAsync(clienteIssues, repo, cts.Token,
                    txtTokenIssue.Text, fecha => fechaVencimiento = !fechaVencimiento.HasValue || fecha < fechaVencimiento.Value
                        ? fecha : fechaVencimiento);
                if (IsDisposed || Disposing || consultaCts != cts) return;
                if (issues.Count == 0)
                {
                    lblEstadoIssue.Text = "No se encontraron incidencias abiertas.";
                    MostrarAvisoVencimientoIssue(fechaVencimiento);
                    return;
                }
                using var selector = new Form
                {
                    Text = "Seleccionar Issue de GitHub", Icon = AOUpdate.Core.IconosAplicacion.SelectorIssues, StartPosition = FormStartPosition.CenterParent,
                    MinimumSize = new Size(500, 330), Size = new Size(690, 440),
                    BackColor = BackColor, ForeColor = ForeColor
                };
                var lista = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false,
                    BackColor = txtMensaje.BackColor, ForeColor = txtMensaje.ForeColor };
                var barraBusqueda = new TableLayoutPanel
                {
                    Dock = DockStyle.Top, Height = 40, ColumnCount = 2, RowCount = 1,
                    Padding = new Padding(8, 6, 8, 4), BackColor = BackColor
                };
                barraBusqueda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                barraBusqueda.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                var buscar = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Buscar por #, título, etiqueta o asignado",
                    BackColor = txtMensaje.BackColor, ForeColor = txtMensaje.ForeColor };
                var contador = new Label { AutoSize = true, Anchor = AnchorStyles.Right,
                    ForeColor = ForeColor, TextAlign = ContentAlignment.MiddleRight };
                barraBusqueda.Controls.Add(buscar, 0, 0);
                barraBusqueda.Controls.Add(contador, 1, 0);
                var botonesSeleccion = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44,
                    FlowDirection = FlowDirection.RightToLeft };
                var elegir = new Button { Name = "btnElegirIssue", Text = "Seleccionar", Size = new Size(125, 30), FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
                var cancelar = new Button { Name = "btnCancelarElegirIssue", Text = "Cancelar", Size = new Size(105, 30), FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.Cancel };
                void FiltrarLista()
                {
                    var filtradas = GitHubIssueLookup.FiltrarAbiertas(issues, buscar.Text);
                    lista.BeginUpdate();
                    try
                    {
                        lista.Items.Clear();
                        foreach (var incidencia in filtradas) lista.Items.Add(new ElementoIssue(incidencia));
                    }
                    finally { lista.EndUpdate(); }
                    contador.Text = $"{filtradas.Count}/{issues.Count}";
                    elegir.Enabled = false;
                }
                buscar.TextChanged += (_, _) => FiltrarLista();
                lista.SelectedIndexChanged += (_, _) => elegir.Enabled = lista.SelectedItem != null;
                FiltrarLista();
                botonesSeleccion.Controls.Add(cancelar);
                botonesSeleccion.Controls.Add(elegir);
                selector.Controls.Add(lista);
                selector.Controls.Add(barraBusqueda);
                selector.Controls.Add(botonesSeleccion);
                selector.AcceptButton = elegir;
                selector.CancelButton = cancelar;
                lista.DoubleClick += (_, _) => { if (lista.SelectedItem != null) selector.DialogResult = DialogResult.OK; };
                TemaConfiguracion.Aplicar(selector, BackColor.GetBrightness() < 0.5f);
                using var ayudaSelector = new AyudaEmergente(BackColor.GetBrightness() < 0.5f);
                ayudaSelector.SetToolTip(elegir, "Vincula la incidencia seleccionada al formulario de commit sin realizar una subida.", "Seleccionar Issue");
                ayudaSelector.SetToolTip(cancelar, "Cierra el selector sin elegir una incidencia.", "Cancelar");
                IconosBotonesSecundarios.Aplicar(selector, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmMensajeCommit));
                TemaControlesOscuro.Aplicar(selector, BackColor.GetBrightness() < 0.5f);
                if (ReviewNavigation.Mostrar(this, selector) == DialogResult.OK && lista.SelectedItem is ElementoIssue elegido)
                {
                    txtIncidencia.Text = $"#{elegido.Issue.Numero}";
                    EstablecerIssueActual(elegido.Issue);
                }
                else lblEstadoIssue.Text = $"{issues.Count} incidencias abiertas (hasta 500 entradas consultadas).";
                MostrarAvisoVencimientoIssue(fechaVencimiento);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException or HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                if (!IsDisposed && !Disposing && consultaCts == cts) AvisarErrorIssue(ex);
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

        private void LimpiarIssueActual()
        {
            issueActual = null;
            lblEstadoIssue.Tag = null;
            btnDetallesIssue.Enabled = false;
            btnAbrirIssue.Enabled = false;
        }

        private void EstablecerIssueActual(GitHubIssueLookup.Incidencia issue)
        {
            issueActual = issue;
            lblEstadoIssue.Tag = issue.Url;
            lblEstadoIssue.Text = $"#{issue.Numero} [{(issue.Estado == "open" ? "Abierta" : "Cerrada")}] {issue.Titulo}";
            btnDetallesIssue.Enabled = true;
            btnAbrirIssue.Enabled = true;
        }

        private void MostrarDetalles()
        {
            if (issueActual == null) return;
            var issue = issueActual;
            using var dialogo = new Form
            {
                Text = $"GitHub Issue #{issue.Numero}", Icon = AOUpdate.Core.IconosAplicacion.SelectorIssues,
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(720, 510), MinimumSize = new Size(535, 350),
                BackColor = BackColor, ForeColor = ForeColor
            };
            var descripcion = string.IsNullOrWhiteSpace(issue.Descripcion)
                ? "(Sin descripción)" : issue.Descripcion;
            var contenido = new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill, BackColor = txtMensaje.BackColor,
                ForeColor = txtMensaje.ForeColor,
                Text = $"#{issue.Numero} — {issue.Titulo}\r\n" +
                       $"Estado: {(issue.Estado == "open" ? "Abierta" : "Cerrada")}\r\n" +
                       $"Autor: {(string.IsNullOrWhiteSpace(issue.Autor) ? "No disponible" : issue.Autor)}\r\n" +
                       $"Etiquetas: {(string.IsNullOrWhiteSpace(issue.Etiquetas) ? "Ninguna" : issue.Etiquetas)}\r\n" +
                       $"Asignados: {(string.IsNullOrWhiteSpace(issue.Asignados) ? "Ninguno" : issue.Asignados)}\r\n" +
                       $"URL: {issue.Url}\r\n\r\nDescripción:\r\n{descripcion}"
            };
            var acciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = 46,
                FlowDirection = FlowDirection.RightToLeft
            };
            var cerrar = new Button { Name = "btnCerrarDetalleIssue", Text = "Cerrar", FlatStyle = FlatStyle.Flat, Size = new Size(95, 30), DialogResult = DialogResult.Cancel };
            var abrir = new Button { Name = "btnAbrirDetalleIssue", Text = "Abrir GitHub", FlatStyle = FlatStyle.Flat, Size = new Size(135, 30) };
            var comentarios = new Button { Name = "btnComentariosDetalleIssue", Text = "Comentarios", FlatStyle = FlatStyle.Flat, Size = new Size(135, 30) };
            comentarios.Click += (_, _) =>
            {
                try
                {
                    var repo = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                    using var ventana = new FrmIssueComentarios(repo, issue.Numero, txtTokenIssue.Text,
                        BackColor.GetBrightness() < 0.5f);
                    ReviewNavigation.Mostrar(dialogo, ventana);
                }
                catch (ArgumentException ex) { FrmDialogoTematico.Mostrar(dialogo, ex.Message, "GitHub Issues"); }
            };
            var gestionar = new Button { Name = "btnGestionarDetalleIssue", Text = "Gestionar", FlatStyle = FlatStyle.Flat, Size = new Size(120, 30) };
            gestionar.Click += async (_, _) =>
            {
                try
                {
                    var repo = GitHubIssueLookup.ObtenerRepositorio(remoteGitHub);
                    using var ventana = new FrmIssueGestion(repo, issue, txtTokenIssue.Text,
                        BackColor.GetBrightness() < 0.5f);
                    ReviewNavigation.Mostrar(dialogo, ventana);
                    if (!ventana.HuboCambios || dialogo.IsDisposed || IsDisposed) return;
                    // Releer la Issue para mostrar valores confirmados por GitHub.
                    var actualizado = await GitHubIssueLookup.ConsultarAsync(clienteIssues, repo, issue.Numero,
                        CancellationToken.None, txtTokenIssue.Text);
                    if (dialogo.IsDisposed || IsDisposed) return;
                    EstablecerIssueActual(actualizado);
                    // El usuario puede volver a abrir Detalles para ver el estado actualizado.
                    dialogo.Close();
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or
                    FormatException or HttpRequestException or TaskCanceledException)
                {
                    if (!dialogo.IsDisposed) FrmDialogoTematico.Mostrar(dialogo, ex.Message, "GitHub Issues");
                }
            };
            abrir.Click += (_, _) => AbrirEnGitHub(issue.Url);
            acciones.Controls.Add(cerrar);
            acciones.Controls.Add(gestionar);
            acciones.Controls.Add(abrir);
            acciones.Controls.Add(comentarios);
            dialogo.Controls.Add(contenido);
            dialogo.Controls.Add(acciones);
            dialogo.CancelButton = cerrar;
            TemaConfiguracion.Aplicar(dialogo, BackColor.GetBrightness() < 0.5f);
            using var ayudaDetalles = new AyudaEmergente(BackColor.GetBrightness() < 0.5f);
            ayudaDetalles.SetToolTip(comentarios, "Consulta y gestiona los comentarios de esta incidencia.", "Comentarios");
            ayudaDetalles.SetToolTip(abrir, "Abre esta incidencia en GitHub desde el navegador.", "Abrir GitHub");
            ayudaDetalles.SetToolTip(gestionar, "Abre la gestión de etiquetas, asignados y estado.", "Gestionar");
            ayudaDetalles.SetToolTip(cerrar, "Cierra los detalles y vuelve al formulario anterior.", "Cerrar");
            IconosBotonesSecundarios.Aplicar(dialogo, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmMensajeCommit));
            TemaControlesOscuro.Aplicar(dialogo, BackColor.GetBrightness() < 0.5f);
            dialogo.Shown += (_, _) => { cerrar.Focus(); contenido.Select(0, 0); };
            ReviewNavigation.Mostrar(this, dialogo);
        }

        private void AbrirIssue()
        {
            if (issueActual != null) AbrirEnGitHub(issueActual.Url);
        }

        private void AbrirEnGitHub(string url)
        {
            // La URL viene de la API y fue validada por GitHubIssueLookup.Parsear.
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                FrmDialogoTematico.Mostrar(this, "No se pudo abrir GitHub: " + ex.Message,
                    "Issue de GitHub", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class ElementoIssue
        {
            public GitHubIssueLookup.Incidencia Issue { get; }
            public ElementoIssue(GitHubIssueLookup.Incidencia issue) => Issue = issue;
            public override string ToString() => $"#{Issue.Numero} — {Issue.Titulo}";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Enter) && txtMensaje.Focused)
            {
                btnSubir.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ValidarAntesDeSubir(object sender, EventArgs e)
        {
            try
            {
                _ = Mensaje;
                int cantidad = ArchivosSeleccionados.Length;
                if (cantidad == 0)
                    throw new ArgumentException("Selecciona al menos un archivo para el commit.");
                if (FrmConfirmacionJira.Confirmar(this, "Confirmar commit y push",
                    $"Se creará un commit con {cantidad} archivo(s) seleccionado(s) y se intentará subir al remoto.\n\n¿Continuar?",
                    "Continuar", BackColor.GetBrightness() < 0.5f))
                    DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                DialogResult = DialogResult.None;
                FrmDialogoTematico.Mostrar(this, ex.Message, "Mensaje de commit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            txtJira.BackColor = campo;
            txtJira.ForeColor = textoCampo;
            lblJira.ForeColor = texto;
            btnConsultarJira.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
            btnConsultarJira.ForeColor = texto;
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
            foreach (var boton in new[] { btnDetallesIssue, btnAbrirIssue, btnVerTokenIssue, btnCopiarTokenIssue })
            {
                boton.BackColor = btnConsultarIssue.BackColor;
                boton.ForeColor = texto;
            }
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
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }
    }
}
