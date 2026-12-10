using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;
public partial class FrmGitHubActions : Form
{
    private readonly HttpClient cliente = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
    private CancellationTokenSource operacion;
    private string repoCargado;
    private int paginaWorkflow, paginaRuns;
    private bool masWorkflows, masRuns;
    private long? filtroWorkflow;
    private string filtroEstado, filtroRama;
    private GitHubActionsReader.Pagina<GitHubActionsReader.Ejecucion> ultimaPagina;
    private bool temaOscuro;
    private bool requiereConsulta;
    private System.Collections.Generic.IReadOnlyList<GitHubRepositoryCatalog.Repo> catalogo = Array.Empty<GitHubRepositoryCatalog.Repo>();
    private string repositorioInicial;
    private CancellationTokenSource cargaContadores;
    private Color colorTextoRepo;
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string RepositorioInicial { set { repositorioInicial = value; txtRepo.Text = value ?? ""; } }
    private int Conservar => (int)numConservar.Value;
    private int Dias => int.TryParse(cmbAntiguedad.Text, out int dias) ? dias : 0;
    public FrmGitHubActions() { InitializeComponent(); }
    public FrmGitHubActions(bool oscuro) : this()
    {
        temaOscuro = oscuro;
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        colorTextoRepo = txtRepo.ForeColor;
        if (!SystemInformation.HighContrast)
        {
            lblReleases.ForeColor = oscuro ? Color.Plum : Color.DarkMagenta;
            lblContadorWorkflows.ForeColor = oscuro ? Color.LightGreen : Color.DarkGreen;
            lblContadorEjecuciones.ForeColor = oscuro ? Color.SandyBrown : Color.SaddleBrown;
        }
        foreach (var lista in new[] { lstWorkflows, lstEjecuciones })
        {
            lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40,40,43) : Color.White;
            lista.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
            TemaControlesOscuro.AplicarRejilla(lista, oscuro);
            ColumnasAdaptables.Actualizar(lista);
        }
        if (oscuro && !SystemInformation.HighContrast)
        {
            foreach (var casilla in new[] { chkWorkflow })
            {
                casilla.Paint += DibujarCasillaInactiva;
                casilla.EnabledChanged += (_, _) => casilla.Invalidate();
            }
        }
        foreach (var boton in new[] { btnConsultar, btnCancelar, btnWorkflowAnterior, btnWorkflowSiguiente,
            btnFiltrar, btnAnterior, btnSiguiente, btnCerrar, btnVistaPrevia, btnBorrarEjecuciones, btnBorrarLogs, btnCargarRepos, btnHistorial })
            ConfigurarAspectoDeshabilitado(boton, oscuro);
        var ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnConsultar, "Consulta workflows y ejecuciones del repositorio seleccionado.");
        ayuda.SetToolTip(btnCancelar, "Cancela la consulta o carga de contadores en curso.");
        ayuda.SetToolTip(btnCargarRepos, "Recarga los repositorios accesibles y sus contadores.");
        ayuda.SetToolTip(btnWorkflowAnterior, "Muestra la página anterior de workflows.", "Workflows anteriores");
        ayuda.SetToolTip(btnWorkflowSiguiente, "Muestra la página siguiente de workflows.", "Workflows siguientes");
        ayuda.SetToolTip(btnAnterior, "Muestra la página anterior de ejecuciones.", "Ejecuciones anteriores");
        ayuda.SetToolTip(btnSiguiente, "Muestra la página siguiente de ejecuciones.", "Ejecuciones siguientes");
        ayuda.SetToolTip(btnFiltrar, "Aplica los filtros de consulta, no los de borrado global.");
        ayuda.SetToolTip(btnVistaPrevia, "Simula la limpieza global sin borrar nada.");
        ayuda.SetToolTip(btnBorrarEjecuciones, "Previsualiza y elimina ejecuciones antiguas del repositorio, protegiendo las recientes y activas.");
        ayuda.SetToolTip(btnBorrarLogs, "Previsualiza y elimina solo los logs antiguos; conserva las ejecuciones.");
        ayuda.SetToolTip(btnCerrar, "Cierra el mantenimiento de GitHub Actions.");
        ayuda.SetToolTip(btnHistorial, "Consulta los informes locales de mantenimiento anteriores.");
        ayuda.SetToolTip(numConservar, "Número mínimo de ejecuciones recientes protegidas (al menos cinco).", "Conservar ejecuciones");
        btnHistorial.Click += (_, _) => MostrarHistorial();
        cmbAntiguedad.SelectedIndexChanged += (_, _) => { if (ultimaPagina != null && RepoVigente && operacion == null) MostrarRuns(ultimaPagina); };
        lstEjecuciones.SelectedIndexChanged += (_, _) => ActualizarAcciones();
        btnBorrarEjecuciones.Click += async (_, _) => await Borrar(GitHubMaintenancePolicy.Operacion.BorrarEjecucion);
        btnBorrarLogs.Click += async (_, _) => await Borrar(GitHubMaintenancePolicy.Operacion.BorrarLogs);
        btnVistaPrevia.Click += async (_, _) => await MostrarVistaPrevia();
        btnCargarRepos.Click += async (_, _) => await CargarCatalogo();
        Shown += async (_, _) => await CargarCatalogo();
        txtRepo.DrawItem += DibujarRepo;
        numConservar.ValueChanged += (_, _) => ActualizarAcciones();
        btnConsultar.Click += async (_, _) => await Ejecutar(async (api, token, ct) =>
        {
            string repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(txtRepo.Text);
            var workflows = await api.WorkflowsAsync(repo, token, 1, ct);
            var runs = await api.EjecucionesAsync(repo, token, 1, ct: ct);
            ct.ThrowIfCancellationRequested();
            repoCargado = repo; chkWorkflow.Checked = false; txtRama.Clear(); cmbEstado.SelectedIndex = 0;
            filtroWorkflow = null; filtroEstado = filtroRama = null;
            MostrarWorkflows(workflows); MostrarRuns(runs);
            var ficha = catalogo.FirstOrDefault(r => string.Equals(r.Nombre, repo, StringComparison.OrdinalIgnoreCase));
            if (ficha != null)
            {
                ficha.Workflows = workflows.Total; ficha.Ejecuciones = runs.Total;
                txtRepo.Invalidate(); ActualizarColorRepo();
                if (!ficha.Releases.HasValue && cargaContadores == null)
                {
                    try { ficha.Releases = await new GitHubRepositoryCatalog(cliente).ReleasesAsync(repo, token, ct); }
                    catch (InvalidOperationException) { }
                    catch (HttpRequestException) { }
                    catch (System.Text.Json.JsonException) { }
                    txtRepo.Invalidate(); ActualizarColorRepo();
                }
            }
        });
        btnWorkflowAnterior.Click += async (_, _) => await CargarWorkflows(paginaWorkflow - 1);
        btnWorkflowSiguiente.Click += async (_, _) => await CargarWorkflows(paginaWorkflow + 1);
        btnAnterior.Click += async (_, _) => await CargarRuns(paginaRuns - 1, filtroWorkflow, filtroEstado, filtroRama);
        btnSiguiente.Click += async (_, _) => await CargarRuns(paginaRuns + 1, filtroWorkflow, filtroEstado, filtroRama);
        btnFiltrar.Click += async (_, _) =>
        {
            long? workflow = null;
            if (chkWorkflow.Checked)
            {
                if (lstWorkflows.SelectedItems.Count != 1 || lstWorkflows.SelectedItems[0].Tag is not long id)
                { lblEstado.Text = "Selecciona un workflow antes de filtrar."; return; }
                workflow = id;
            }
            await CargarRuns(1, workflow, cmbEstado.SelectedIndex > 0 ? cmbEstado.Text : null, txtRama.Text.Trim());
        };
        btnCancelar.Click += (_, _) => { operacion?.Cancel(); cargaContadores?.Cancel(); };
        btnCerrar.Click += (_, _) => Close();
        FormClosing += (_, e) => { cargaContadores?.Cancel(); if (operacion != null) { e.Cancel = true; operacion.Cancel(); } };
        Disposed += (_, _) => { cargaContadores?.Cancel(); cliente.Dispose(); };
        txtRepo.TextChanged += (_, _) => { ActualizarColorRepo(); ActualizarAcciones(); };
        txtRepo.SelectedIndexChanged += (_, _) => { ActualizarColorRepo(); ActualizarAcciones(); };
        ActualizarAcciones();
    }
    private static void DibujarCasillaInactiva(object sender, PaintEventArgs e)
    {
        if (sender is not CheckBox casilla || casilla.Enabled || SystemInformation.HighContrast) return;
        e.Graphics.Clear(casilla.BackColor);
        var estado = casilla.Checked
            ? System.Windows.Forms.VisualStyles.CheckBoxState.CheckedDisabled
            : System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedDisabled;
        Size tamano = CheckBoxRenderer.GetGlyphSize(e.Graphics, estado);
        int y = Math.Max(0, (casilla.Height - tamano.Height) / 2);
        CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(1, y), estado);
        var area = new Rectangle(tamano.Width + 5, 0, Math.Max(0, casilla.Width - tamano.Width - 5), casilla.Height);
        TextRenderer.DrawText(e.Graphics, casilla.Text, casilla.Font, area, Color.FromArgb(180, 185, 195),
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
    private bool RepoVigente => repoCargado != null && string.Equals(repoCargado, txtRepo.Text.Trim(), StringComparison.OrdinalIgnoreCase);
    private void ActualizarAcciones()
    {
        bool libre = operacion == null, vigente = libre && RepoVigente && !requiereConsulta;
        btnHistorial.Enabled = libre;
        btnConsultar.Enabled = txtRepo.Enabled = btnCargarRepos.Enabled = libre;
        btnCancelar.Enabled = !libre || cargaContadores != null;
        btnFiltrar.Enabled = chkWorkflow.Enabled = txtRama.Enabled = cmbEstado.Enabled = vigente;
        btnWorkflowAnterior.Enabled = vigente && paginaWorkflow > 1;
        btnWorkflowSiguiente.Enabled = vigente && masWorkflows;
        btnAnterior.Enabled = vigente && paginaRuns > 1;
        btnSiguiente.Enabled = vigente && masRuns;
        // Las listas siguen siendo superficies de lectura: deshabilitarlas
        // hace que el control nativo pinte el fondo claro de Windows.
        // Las acciones y las consultas siguen protegidas por vigente.
        cmbAntiguedad.Enabled = vigente;
        numConservar.Enabled = vigente;
        btnVistaPrevia.Enabled = btnBorrarEjecuciones.Enabled = btnBorrarLogs.Enabled = vigente;
    }
    private async Task Ejecutar(Func<GitHubActionsReader,string,CancellationToken,Task> accion, bool mantenimiento = false)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts; ActualizarAcciones();
        lblEstado.Text = "Consultando GitHub…";
        string token = null;
        try
        {
            // Una sola credencial para consultas y escrituras. No reintentar con otro PAT.
            token = ConfigGit.CargarTokenHabitual();
            if (string.IsNullOrWhiteSpace(token)) { lblEstado.Text = "Guarda el token principal en Configuración → Seguridad → Gestionar token."; return; }
            await accion(new GitHubActionsReader(cliente), token, cts.Token);
            if (!mantenimiento) lblEstado.Text = $"Consulta completada · {repoCargado}.";
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo de consulta agotado."; }
        catch (ArgumentException) { lblEstado.Text = "Comprueba el repositorio (propietario/repositorio), filtros y credencial."; }
        catch (InvalidOperationException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
        catch (Exception) { lblEstado.Text = "No se pudo completar la consulta. Revisa credenciales, conexión y permisos."; }
        finally { operacion = null; if (!IsDisposed) ActualizarAcciones(); }
    }
    private Task CargarWorkflows(int pagina) => Ejecutar(async (api, token, ct) => MostrarWorkflows(await api.WorkflowsAsync(repoCargado, token, pagina, ct)));
    private Task CargarRuns(int pagina, long? workflow, string estado, string rama) => Ejecutar(async (api, token, ct) =>
    {
        var datos = await api.EjecucionesAsync(repoCargado, token, pagina, workflow, estado, rama, ct);
        ct.ThrowIfCancellationRequested();
        filtroWorkflow = workflow; filtroEstado = estado; filtroRama = rama; MostrarRuns(datos);
    });
    private void MostrarWorkflows(GitHubActionsReader.Pagina<GitHubActionsReader.Workflow> datos)
    {
        lstWorkflows.BeginUpdate();
        try { lstWorkflows.Items.Clear(); foreach (var w in datos.Elementos) lstWorkflows.Items.Add(new ListViewItem(new[] { w.Id.ToString(), w.Nombre, w.Estado, w.Ruta }) { Tag = w.Id }); }
        finally { lstWorkflows.EndUpdate(); }
        ColumnasAdaptables.Actualizar(lstWorkflows);
        paginaWorkflow = datos.Numero; masWorkflows = datos.HaySiguiente;
        lblPaginaWorkflow.Text = $"Página {datos.Numero} · Total {datos.Total}";
    }
    private void MostrarRuns(GitHubActionsReader.Pagina<GitHubActionsReader.Ejecucion> datos)
    {
        requiereConsulta = false;
        ultimaPagina = datos;
        var ahora = DateTimeOffset.UtcNow;
        lstEjecuciones.BeginUpdate();
        try { lstEjecuciones.Items.Clear(); foreach (var r in datos.Elementos.Where(r => GitHubActionsCleanupPreview.CumpleAntiguedad(r, Dias, ahora))) lstEjecuciones.Items.Add(new ListViewItem(new[] { r.Id.ToString(), r.Nombre, r.Rama, r.Estado, r.Resultado, Fecha(r.Creada), Fecha(r.Actualizada) }) { Tag = r }); }
        finally { lstEjecuciones.EndUpdate(); }
        ColumnasAdaptables.Actualizar(lstEjecuciones);
        paginaRuns = datos.Numero; masRuns = datos.HaySiguiente;
        lblEjecuciones.Text = "Ejecuciones";
        lblPagina.Text = $"Página {datos.Numero} · Visibles {lstEjecuciones.Items.Count} de {datos.Elementos.Count} · Total API {datos.Total} · Antigüedad: {cmbAntiguedad.Text}";
    }
    private async Task CargarCatalogo()
    {
        if (operacion != null) return;
        cargaContadores?.Cancel();
        string credencial = null;
        await Ejecutar(async (api, token, ct) =>
        {
            var servicio = new GitHubRepositoryCatalog(cliente);
            string anterior = txtRepo.Text;
            var nuevos = await servicio.ReposAsync(token, ct);
            ct.ThrowIfCancellationRequested();
            catalogo = nuevos;
            txtRepo.BeginUpdate();
            try
            {
                txtRepo.Items.Clear();
                txtRepo.Items.AddRange(catalogo.Select(r => (object)r.Nombre).ToArray());
                string elegido = string.IsNullOrWhiteSpace(anterior) ? repositorioInicial ?? "" : anterior;
                int indice = txtRepo.FindStringExact(elegido);
                if (indice >= 0) txtRepo.SelectedIndex = indice;
                else txtRepo.Text = elegido;
            }
            finally { txtRepo.EndUpdate(); }
            ActualizarColorRepo();
            lblCatalogo.Text = $"{catalogo.Count} repositorios cargados";
            lblEstado.Text = "Selecciona un repositorio y pulsa Consultar. Los contadores se cargan en segundo plano.";
            credencial = token;
        }, mantenimiento: true);
        if (credencial != null && !IsDisposed && !Disposing)
            await ActualizarContadores(credencial, catalogo);
    }
    private async Task ActualizarContadores(string token, System.Collections.Generic.IReadOnlyList<GitHubRepositoryCatalog.Repo> repos)
    {
        using var cts = new CancellationTokenSource();
        cargaContadores = cts;
        ActualizarAcciones();
        var api = new GitHubActionsReader(cliente);
        var servicio = new GitHubRepositoryCatalog(cliente);
        int hechos = 0;
        bool limite = false;
        // Las continuaciones vuelven al hilo UI: la cola y los controles no se tocan desde otros hilos.
        var pendientes = repos.ToList();
        async Task<int?> Leer(Func<Task<int>> consulta)
        {
            cts.Token.ThrowIfCancellationRequested();
            try { return await consulta(); }
            catch (InvalidOperationException ex)
            {
                // Ante un posible límite o una credencial rechazada, no bombardear la API.
                if (ex.Message.StartsWith("HTTP 429", StringComparison.Ordinal) ||
                    ex.Message.StartsWith("HTTP 403", StringComparison.Ordinal) ||
                    ex.Message.StartsWith("HTTP 401", StringComparison.Ordinal))
                { limite = true; cts.Cancel(); }
                return null;
            }
            catch (HttpRequestException) { return null; }
            catch (System.Text.Json.JsonException) { return null; }
            catch (OperationCanceledException) when (!cts.IsCancellationRequested) { return null; }
        }
        void Refrescar()
        {
            if (!cts.IsCancellationRequested && !IsDisposed && !Disposing && cargaContadores == cts)
            { txtRepo.Invalidate(); ActualizarColorRepo(); }
        }
        async Task Trabajador()
        {
            while (pendientes.Count > 0 && !cts.IsCancellationRequested)
            {
                int indice = pendientes.FindIndex(r => string.Equals(r.Nombre, txtRepo.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (indice < 0) indice = 0;
                var r = pendientes[indice]; pendientes.RemoveAt(indice);
                if (!r.Workflows.HasValue)
                {
                    var valor = await Leer(() => api.TotalWorkflowsAsync(r.Nombre, token, cts.Token));
                    if (!cts.IsCancellationRequested) r.Workflows ??= valor;
                    Refrescar();
                }
                if (!r.Ejecuciones.HasValue)
                {
                    var valor = await Leer(() => api.TotalEjecucionesAsync(r.Nombre, token, cts.Token));
                    if (!cts.IsCancellationRequested) r.Ejecuciones ??= valor;
                    Refrescar();
                }
                if (!r.Releases.HasValue)
                {
                    var valor = await Leer(() => servicio.ReleasesAsync(r.Nombre, token, cts.Token));
                    if (!cts.IsCancellationRequested) r.Releases ??= valor;
                    Refrescar();
                }
                if (cts.IsCancellationRequested || IsDisposed || Disposing || cargaContadores != cts) return;
                hechos++;
                lblCatalogo.Text = $"{repos.Count} repos · contadores {hechos}/{repos.Count}";
                txtRepo.Invalidate(); ActualizarColorRepo();
            }
        }
        try
        {
            await Task.WhenAll(Enumerable.Range(0, Math.Min(5, repos.Count)).Select(_ => Trabajador()));
        }
        catch (OperationCanceledException) { }
        catch (Exception) { /* Los contadores no confirmados quedan como desconocidos. */ }
        finally
        {
            if (cargaContadores == cts)
            {
                cargaContadores = null;
                if (!IsDisposed && !Disposing)
                {
                    lblCatalogo.Text = $"{repos.Count} repos · {repos.Count(r => r.Releases.HasValue && r.Workflows.HasValue && r.Ejecuciones.HasValue)} verificados";
                    if (limite && operacion == null) lblEstado.Text = "Contadores pausados: GitHub rechazó solicitudes o indicó un límite. Revisa permisos o vuelve a cargar más tarde.";
                    ActualizarColorRepo();
                    ActualizarAcciones();
                }
            }
        }
    }
    private Color ColorRepo(bool privado) => SystemInformation.HighContrast ? SystemColors.WindowText : privado
        ? (temaOscuro ? Color.LightCoral : Color.Firebrick) : (temaOscuro ? Color.LightGreen : Color.DarkGreen);
    private void ActualizarColorRepo()
    {
        var r = catalogo.FirstOrDefault(x => string.Equals(x.Nombre, txtRepo.Text, StringComparison.OrdinalIgnoreCase));
        txtRepo.ForeColor = r == null ? colorTextoRepo : ColorRepo(r.Privado);
        lblReleases.Text = $"● R: {r?.Releases?.ToString() ?? "?"} releases";
        lblContadorWorkflows.Text = $"● W: {r?.Workflows?.ToString() ?? "?"} workflows";
        lblContadorEjecuciones.Text = $"● E: {r?.Ejecuciones?.ToString() ?? "?"} ejecuciones";
    }
    private void DibujarRepo(object sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index < 0 || e.Index >= txtRepo.Items.Count) return;
        string nombre = txtRepo.Items[e.Index].ToString();
        var r = catalogo.FirstOrDefault(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
        if (r == null) return;
        bool seleccionado = (e.State & DrawItemState.Selected) != 0;
        if (seleccionado && !SystemInformation.HighContrast)
        {
            using var fondo = new SolidBrush(temaOscuro ? Color.FromArgb(65,65,68) : Color.FromArgb(224,230,238));
            e.Graphics.FillRectangle(fondo, e.Bounds);
        }
        var fuente = e.Font ?? txtRepo.Font;
        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        int xPos = e.Bounds.X + 3;
        void Contador(string letra, int? valor, Color color)
        {
            string texto = $"● {letra} {valor?.ToString() ?? "?"}";
            int ancho = TextRenderer.MeasureText(texto, fuente).Width + 9;
            TextRenderer.DrawText(e.Graphics, texto, fuente, new Rectangle(xPos, e.Bounds.Y, ancho, e.Bounds.Height),
                SystemInformation.HighContrast ? e.ForeColor : color, flags);
            xPos += ancho;
        }
        Contador("R", r.Releases, temaOscuro ? Color.Plum : Color.DarkMagenta);
        Contador("W", r.Workflows, temaOscuro ? Color.LightGreen : Color.DarkGreen);
        Contador("E", r.Ejecuciones, temaOscuro ? Color.SandyBrown : Color.SaddleBrown);
        TextRenderer.DrawText(e.Graphics, $"{r.Nombre} ({(r.Privado ? "Privado" : "Público")})", fuente,
            new Rectangle(xPos, e.Bounds.Y, Math.Max(0, e.Bounds.Right - xPos), e.Bounds.Height),
            SystemInformation.HighContrast ? e.ForeColor : ColorRepo(r.Privado), flags);
        e.DrawFocusRectangle();
    }
    private async Task<System.Collections.Generic.IReadOnlyList<GitHubActionsReader.Ejecucion>> PrepararPlan(
        GitHubActionsReader api, string token, string repo, int conservar, int dias, CancellationToken ct)
    {
        var inventario = await GitHubActionsRetention.InventarioAsync(api, repo, token, ct);
        return GitHubActionsRetention.Plan(inventario, conservar, dias, DateTimeOffset.UtcNow);
    }
    private DialogResult MostrarDialogoMantenimiento(Form dialogo)
    {
        double opacidadAnterior = Opacity;
        dialogo.StartPosition = FormStartPosition.Manual;
        var area = Screen.FromControl(this).WorkingArea;
        dialogo.Location = new Point(Math.Max(area.Left, Math.Min(area.Right - dialogo.Width, Left + (Width - dialogo.Width) / 2)),
            Math.Max(area.Top, Math.Min(area.Bottom - dialogo.Height, Top + (Height - dialogo.Height) / 2)));
        // No ocultar con Hide(): esta ventana también se abre de forma modal.
        // La opacidad conserva su bucle modal y el estado mientras la hija recibe el foco.
        Opacity = 0;
        try { return dialogo.ShowDialog(this); }
        finally { if (!IsDisposed && !Disposing) { Opacity = opacidadAnterior; Activate(); } }
    }
    private async Task Borrar(GitHubMaintenancePolicy.Operacion op)
    {
        if (!RepoVigente || operacion != null || requiereConsulta) return;
        string repo = repoCargado;
        int dias = Dias, conservar = Conservar;
        await Ejecutar(async (api, token, ct) =>
        {
            var plan = await PrepararPlan(api, token, repo, conservar, dias, ct);
            if (plan.Count == 0) { lblEstado.Text = $"No hay candidatas: se conservan al menos {conservar} ejecuciones recientes y todas las activas."; return; }
            string consecuencia = GitHubMaintenanceGuard.Preparar(repo, op, plan[0].Id.ToString()).Consecuencia;
            string detalle = $"Repositorio: {repo}\n{consecuencia}\nAcción irreversible. Elegibles: {plan.Count}. Conservar al menos {conservar} recientes y todas las activas. Antigüedad: {dias} días.\nTodo el repositorio, sin filtros de rama/workflow/estado.\n" +
                string.Join("\n", plan.Select(r => $"#{r.Id} | {r.Nombre} | {Fecha(r.Creada)}"));
            string accion = op == GitHubMaintenancePolicy.Operacion.BorrarLogs ? "Borrar logs" : "Borrar ejecuciones";
            using (var vista = new FrmGitHubActionsPreview(detalle, temaOscuro, accion))
            {
                if (MostrarDialogoMantenimiento(vista) != DialogResult.Yes)
                { lblEstado.Text = "Borrado cancelado. No se envió ninguna eliminación."; return; }
            }
            ct.ThrowIfCancellationRequested();
            var fresco = await PrepararPlan(api, token, repo, conservar, dias, ct);
            var ids = plan.Select(r => r.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToHashSet();
            if (!ids.SetEquals(fresco.Select(r => r.Id.ToString(System.Globalization.CultureInfo.InvariantCulture))))
            { requiereConsulta = true; lblEstado.Text = "El inventario cambió. No se borró nada. Consulta de nuevo."; return; }
            requiereConsulta = true;
            cargaContadores?.Cancel();
            var ficha = catalogo.FirstOrDefault(r => string.Equals(r.Nombre, repo, StringComparison.OrdinalIgnoreCase));
            if (ficha != null) { ficha.Ejecuciones = null; txtRepo.Invalidate(); ActualizarColorRepo(); }
            using var progreso = new FrmGitHubActionsProgress(repo, op, plan.Count, temaOscuro);
            System.Collections.Generic.IReadOnlyList<GitHubActionsCleanup.Item> resultados = Array.Empty<GitHubActionsCleanup.Item>();
            Exception errorLote = null;
            progreso.Shown += async (_, _) =>
            {
                try
                {
                    resultados = await new GitHubActionsCleanup(cliente, new GitHubMaintenanceGuard()).EjecutarAsync(repo, token, op, plan, dias,
                        p => p.Repositorio == repo && p.Operacion == op && ids.Contains(p.Objetivo), ct,
                        (run, cancelacion) => GitHubActionsRetention.VerificarNuevasAsync(api, repo, token, run, conservar, cancelacion),
                        progreso.Informar, () => progreso.DetenerSolicitado);
                }
                catch (Exception ex) { errorLote = ex; }
                finally { progreso.Terminar(); }
            };
            MostrarDialogoMantenimiento(progreso);
            string resumen = $"Fecha: {DateTimeOffset.Now:g}\nRepositorio: {repo}\nOperación: {accion} | Conservar: {conservar} | Antigüedad: {dias} días\nObjetivos autorizados: {plan.Count}\n" + string.Join("\n", resultados.Select(r => $"#{r.Id}: {r.Estado}" + (r.AuditoriaCompleta ? "" : " · Auditoría incompleta")));
            int aceptadas = resultados.Count(r => r.Estado == "Aceptada");
            resumen += $"\nAceptadas: {aceptadas} | Otras: {resultados.Count - aceptadas} | Sin procesar: {plan.Count - resultados.Count}.";
            if (progreso.DetenerSolicitado) resumen += "\nCancelación solicitada; no se iniciaron más elementos después de atenderla.";
            if (resultados.Any(r => r.Estado.StartsWith("NoConfirmada", StringComparison.Ordinal)))
                resumen += "\nResultado incierto: consulta GitHub y la auditoría antes de repetir. No se reintentó el borrado.";
            if (errorLote != null) resumen += "\nEl lote terminó con un error inesperado; consulta la auditoría y GitHub antes de repetir.";
            bool verificacionPendiente = errorLote != null || resultados.Count != plan.Count || resultados.Any(r => r.Estado != "Aceptada" || !r.AuditoriaCompleta);
            if (op == GitHubMaintenancePolicy.Operacion.BorrarEjecucion && aceptadas > 0)
            {
                lblEstado.Text = "Verificando las eliminaciones aceptadas (solo lectura)…";
                try
                {
                    var verificacion = await GitHubActionsVerification.VerificarAsync(
                        resultados.Where(r => r.Estado == "Aceptada").Select(r => r.Id),
                        cancelacion => GitHubActionsRetention.InventarioAsync(api, repo, token, cancelacion), ct);
                    resumen += $"\nAusentes del inventario: {verificacion.Confirmadas} | Sin confirmar: {verificacion.Pendientes} | Consultas: {verificacion.Consultas}.";
                    if (!verificacion.InventarioVerificado) resumen += " Inventario no verificable tras agotar las consultas. No se repitió ningún borrado.";
                    else if (verificacion.Pendientes == 0) resumen += " Todas las eliminaciones aceptadas están confirmadas por el inventario completo.";
                    else resumen += " Algunas eliminaciones aceptadas todavía aparecen en GitHub. No se repitió ningún borrado.";
                    verificacionPendiente |= !verificacion.InventarioVerificado || verificacion.Pendientes > 0;
                }
                catch (Exception) { verificacionPendiente = true; resumen += "\nVerificación posterior interrumpida o no disponible."; }
            }
            else if (op == GitHubMaintenancePolicy.Operacion.BorrarLogs)
                resumen += "\nLa aceptación HTTP no verifica independientemente la ausencia de logs.";
            lblEstado.Text = "Mantenimiento terminado. Actualizando listado…";
            try
            {
                var datos = await api.EjecucionesAsync(repo, token, paginaRuns, filtroWorkflow, filtroEstado, filtroRama, ct);
                ct.ThrowIfCancellationRequested();
                if (datos.Elementos.Count == 0 && paginaRuns > 1)
                    datos = await api.EjecucionesAsync(repo, token, 1, filtroWorkflow, filtroEstado, filtroRama, ct);
                MostrarRuns(datos);
                if (ficha != null)
                {
                    if (filtroWorkflow == null && string.IsNullOrEmpty(filtroEstado) && string.IsNullOrEmpty(filtroRama)) ficha.Ejecuciones = datos.Total;
                    else
                    {
                        try { ficha.Ejecuciones = await api.TotalEjecucionesAsync(repo, token, ct); }
                        catch (Exception) { ficha.Ejecuciones = null; }
                    }
                    txtRepo.Invalidate(); ActualizarColorRepo();
                }
                lblEstado.Text = "Mantenimiento terminado. Listado actualizado.";
                if (verificacionPendiente)
                { requiereConsulta = true; lblEstado.Text = "Lote parcial o verificación pendiente. Consulta de nuevo antes de borrar."; }
            }
            catch (Exception) { requiereConsulta = true; lblEstado.Text = "Mantenimiento terminado. No se pudo actualizar; pulsa Consultar."; }
            resumen += "\n" + lblEstado.Text;
            resumen = GitErrorDiagnostic.OcultarCredenciales(resumen, token);
            try
            {
                string ruta = RutasConfiguracion.Archivo("historial-actions.txt");
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ruta));
                System.IO.File.AppendAllText(ruta, resumen + "\n" + new string('-', 60) + "\n");
            }
            catch (Exception) { resumen += "\nNo se pudo guardar el historial local; copia este informe antes de cerrarlo."; }
            using var vistaResultado = new FrmGitHubActionsPreview(resumen, temaOscuro) { Text = "Resultado de mantenimiento" };
            MostrarDialogoMantenimiento(vistaResultado);
        }, mantenimiento: true);
    }
    private void MostrarHistorial()
    {
        string detalle;
        try
        {
            string ruta = RutasConfiguracion.Archivo("historial-actions.txt");
            detalle = System.IO.File.Exists(ruta) ? System.IO.File.ReadAllText(ruta) : "Todavía no hay informes de mantenimiento guardados.";
        }
        catch (Exception) { detalle = "No se pudo leer el historial local."; }
        using var vista = new FrmGitHubActionsPreview(detalle, temaOscuro) { Text = "Historial de mantenimiento" };
        MostrarDialogoMantenimiento(vista);
    }
    private async Task MostrarVistaPrevia()
    {
        if (!RepoVigente || operacion != null || requiereConsulta) return;
        string repo = repoCargado;
        int dias = Dias, conservar = Conservar;
        await Ejecutar(async (api, token, ct) =>
        {
            var plan = await PrepararPlan(api, token, repo, conservar, dias, ct);
            var detalle = $"Repositorio: {repo}\nModo: Automático (todas las páginas, sin filtros de rama/workflow/estado)\nConservar al menos {conservar} recientes y todas las activas. Antigüedad: {dias} días.\nElegibles: {plan.Count}\nSolo simulación. No se ejecutará ningún borrado.\n" + string.Join("\n", plan.Select(r => $"#{r.Id} | {r.Nombre} | {r.Rama} | {Fecha(r.Creada)} | {r.Resultado}"));
            using var dialogo = new FrmGitHubActionsPreview(detalle, temaOscuro);
            MostrarDialogoMantenimiento(dialogo);
            lblEstado.Text = $"Vista previa: {plan.Count} candidatas. No se borró nada.";
        }, mantenimiento: true);
    }
    private static void ConfigurarAspectoDeshabilitado(Button boton, bool oscuro)
    {
        Color fondo = boton.BackColor, texto = boton.ForeColor, borde = boton.FlatAppearance.BorderColor;
        void Actualizar(object sender, EventArgs e)
        {
            bool normal = boton.Enabled || SystemInformation.HighContrast;
            boton.BackColor = normal ? fondo : oscuro ? Color.FromArgb(55,55,55) : Color.FromArgb(213,215,218);
            boton.ForeColor = normal ? texto : oscuro ? Color.FromArgb(175,175,175) : Color.FromArgb(95,95,95);
            boton.FlatAppearance.BorderColor = normal ? borde : oscuro ? Color.FromArgb(85,85,85) : Color.FromArgb(180,180,180);
            boton.Invalidate();
        }
        boton.EnabledChanged += Actualizar;
        Actualizar(boton, EventArgs.Empty);
    }
    private static string Fecha(DateTimeOffset? fecha) => fecha?.ToLocalTime().ToString("g") ?? "—";
}
