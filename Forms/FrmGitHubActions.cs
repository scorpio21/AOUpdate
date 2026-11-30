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
        }
        if (oscuro && !SystemInformation.HighContrast)
        {
            foreach (var casilla in new[] { chkWorkflow, chkLimpiezaAuto })
            {
                casilla.Paint += DibujarCasillaInactiva;
                casilla.EnabledChanged += (_, _) => casilla.Invalidate();
            }
        }
        foreach (var boton in new[] { btnConsultar, btnCancelar, btnWorkflowAnterior, btnWorkflowSiguiente,
            btnFiltrar, btnAnterior, btnSiguiente, btnCerrar, btnVistaPrevia, btnBorrarEjecuciones, btnBorrarLogs, btnCargarRepos })
            ConfigurarAspectoDeshabilitado(boton, oscuro);
        cmbAntiguedad.SelectedIndexChanged += (_, _) => { if (ultimaPagina != null && RepoVigente && operacion == null) MostrarRuns(ultimaPagina); };
        lstEjecuciones.SelectedIndexChanged += (_, _) => ActualizarAcciones();
        btnBorrarEjecuciones.Click += async (_, _) => await Borrar(GitHubMaintenancePolicy.Operacion.BorrarEjecucion);
        btnBorrarLogs.Click += async (_, _) => await Borrar(GitHubMaintenancePolicy.Operacion.BorrarLogs);
        btnVistaPrevia.Click += async (_, _) => await MostrarVistaPrevia();
        btnCargarRepos.Click += async (_, _) => await CargarCatalogo();
        Shown += async (_, _) => await CargarCatalogo();
        txtRepo.DrawItem += DibujarRepo;
        chkLimpiezaAuto.CheckedChanged += (_, _) => ActualizarAcciones();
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
            if (ficha != null) { ficha.Workflows = workflows.Total; ficha.Ejecuciones = runs.Total; txtRepo.Invalidate(); }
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
        chkLimpiezaAuto.Enabled = numConservar.Enabled = vigente;
        btnVistaPrevia.Enabled = vigente && (chkLimpiezaAuto.Checked || lstEjecuciones.SelectedItems.Count > 0);
        btnBorrarEjecuciones.Enabled = btnBorrarLogs.Enabled = vigente && (chkLimpiezaAuto.Checked || SeleccionElegible().Count > 0);
    }
    private async Task Ejecutar(Func<GitHubActionsReader,string,CancellationToken,Task> accion, bool mantenimiento = false)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts; ActualizarAcciones();
        lblEstado.Text = "Consultando GitHub…";
        try
        {
            var cfg = ConfigGit.Cargar();
            var almacen = new GitHubMaintenanceCredentialStore();
            var token = almacen.Existe ? almacen.Cargar() : cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null;
            if (string.IsNullOrWhiteSpace(token)) { lblEstado.Text = "Configura un token en Configuración → Seguridad."; return; }
            await accion(new GitHubActionsReader(cliente), token, cts.Token);
            if (!mantenimiento) lblEstado.Text = $"Consulta completada · {repoCargado}.";
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo de consulta agotado."; }
        catch (ArgumentException) { lblEstado.Text = "Comprueba el repositorio (propietario/repositorio), filtros y credencial."; }
        catch (InvalidOperationException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message); }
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
        paginaRuns = datos.Numero; masRuns = datos.HaySiguiente;
        lblEjecuciones.Text = "Ejecuciones";
        lblPagina.Text = $"Página {datos.Numero} · Visibles {lstEjecuciones.Items.Count} de {datos.Elementos.Count} · Total API {datos.Total} · Antigüedad: {cmbAntiguedad.Text}";
    }
    private System.Collections.Generic.IReadOnlyList<GitHubActionsReader.Ejecucion> SeleccionElegible() =>
        GitHubActionsCleanupPreview.Preparar(lstEjecuciones.SelectedItems.Cast<ListViewItem>()
            .Select(i => i.Tag).OfType<GitHubActionsReader.Ejecucion>(), Dias, DateTimeOffset.UtcNow);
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
        try
        {
            foreach (var r in repos.OrderByDescending(r => string.Equals(r.Nombre, txtRepo.Text, StringComparison.OrdinalIgnoreCase)))
            {
                cts.Token.ThrowIfCancellationRequested();
                try { r.Workflows ??= (await api.WorkflowsAsync(r.Nombre, token, 1, cts.Token)).Total; } catch (InvalidOperationException) { }
                try { r.Ejecuciones ??= (await api.EjecucionesAsync(r.Nombre, token, 1, ct: cts.Token)).Total; } catch (InvalidOperationException) { }
                try { r.Releases ??= await servicio.ReleasesAsync(r.Nombre, token, cts.Token); } catch (InvalidOperationException) { }
                hechos++;
                if (IsDisposed || Disposing || cargaContadores != cts) return;
                lblCatalogo.Text = $"{repos.Count} repos · contadores {hechos}/{repos.Count}";
                txtRepo.Invalidate();
            }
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
                    lblCatalogo.Text = hechos == repos.Count ? $"{repos.Count} repositorios cargados" : $"{repos.Count} repos · {hechos} comprobados";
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
        GitHubActionsReader api, string token, string repo, int conservar, int dias, bool automatico,
        System.Collections.Generic.IReadOnlyList<GitHubActionsReader.Ejecucion> seleccion, CancellationToken ct)
    {
        var inventario = await GitHubActionsRetention.InventarioAsync(api, repo, token, ct);
        var plan = GitHubActionsRetention.Plan(inventario, conservar, dias, DateTimeOffset.UtcNow);
        if (automatico) return plan;
        var ids = seleccion.Select(r => r.Id).ToHashSet();
        return plan.Where(r => ids.Contains(r.Id)).ToArray();
    }
    private async Task Borrar(GitHubMaintenancePolicy.Operacion op)
    {
        if (!RepoVigente || operacion != null || requiereConsulta) return;
        string repo = repoCargado;
        int dias = Dias, conservar = Conservar;
        bool automatico = chkLimpiezaAuto.Checked;
        var seleccion = SeleccionElegible();
        await Ejecutar(async (api, token, ct) =>
        {
            var plan = await PrepararPlan(api, token, repo, conservar, dias, automatico, seleccion, ct);
            if (plan.Count == 0) { lblEstado.Text = $"No hay candidatas: se conservan al menos {conservar} ejecuciones recientes y todas las activas."; return; }
            string consecuencia = GitHubMaintenanceGuard.Preparar(repo, op, plan[0].Id.ToString()).Consecuencia;
            string detalle = $"Repositorio: {repo}\n{consecuencia}\nAcción irreversible. Elegibles: {plan.Count}. Conservar al menos {conservar}.\n" +
                string.Join("\n", plan.Select(r => $"#{r.Id} | {r.Nombre} | {Fecha(r.Creada)}"));
            using (var vista = new FrmGitHubActionsPreview(detalle, temaOscuro)) vista.ShowDialog(this);
            if (MessageBox.Show(this, $"{repo}\n{consecuencia}\n¿Confirmas el borrado irreversible de {plan.Count} elementos mostrados?", "Confirmar mantenimiento", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            { lblEstado.Text = "Borrado cancelado. No se envió ninguna eliminación."; return; }
            ct.ThrowIfCancellationRequested();
            var fresco = await PrepararPlan(api, token, repo, conservar, dias, automatico, seleccion, ct);
            var ids = plan.Select(r => r.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToHashSet();
            if (!ids.SetEquals(fresco.Select(r => r.Id.ToString(System.Globalization.CultureInfo.InvariantCulture))))
            { requiereConsulta = true; lblEstado.Text = "El inventario cambió. No se borró nada. Consulta de nuevo."; return; }
            requiereConsulta = true;
            cargaContadores?.Cancel();
            var ficha = catalogo.FirstOrDefault(r => string.Equals(r.Nombre, repo, StringComparison.OrdinalIgnoreCase));
            if (ficha != null) { ficha.Ejecuciones = null; txtRepo.Invalidate(); }
            var resultados = await new GitHubActionsCleanup(cliente, new GitHubMaintenanceGuard()).EjecutarAsync(repo, token, op, plan, dias,
                p => p.Repositorio == repo && p.Operacion == op && ids.Contains(p.Objetivo), ct,
                (run, cancelacion) => GitHubActionsRetention.VerificarNuevasAsync(api, repo, token, run, conservar, cancelacion));
            string resumen = string.Join("\n", resultados.Select(r => $"#{r.Id}: {r.Estado}" + (r.AuditoriaCompleta ? "" : " · Auditoría incompleta")));
            resumen += $"\nSin procesar: {plan.Count - resultados.Count}. Consulta de nuevo antes de otra operación.";
            lblEstado.Text = "Mantenimiento terminado. Pulsa Consultar para actualizar el estado.";
            using var vistaResultado = new FrmGitHubActionsPreview(resumen, temaOscuro) { Text = "Resultado de mantenimiento" };
            vistaResultado.ShowDialog(this);
        }, mantenimiento: true);
    }
    private async Task MostrarVistaPrevia()
    {
        if (!RepoVigente || operacion != null || requiereConsulta) return;
        string repo = repoCargado;
        int dias = Dias, conservar = Conservar;
        bool automatico = chkLimpiezaAuto.Checked;
        var seleccion = SeleccionElegible();
        await Ejecutar(async (api, token, ct) =>
        {
            var plan = await PrepararPlan(api, token, repo, conservar, dias, automatico, seleccion, ct);
            var detalle = $"Repositorio: {repo}\nModo: {(automatico ? "Automático (todas las páginas, sin filtros de rama/workflow/estado)" : "Selección manual protegida")}\nConservar al menos {conservar} recientes y todas las activas. Antigüedad: {dias} días.\nElegibles: {plan.Count}\nSolo simulación. No se ejecutará ningún borrado.\n" + string.Join("\n", plan.Select(r => $"#{r.Id} | {r.Nombre} | {r.Rama} | {Fecha(r.Creada)} | {r.Resultado}"));
            using var dialogo = new FrmGitHubActionsPreview(detalle, temaOscuro);
            dialogo.ShowDialog(this);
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
