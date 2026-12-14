#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;

public partial class FrmGitHubIssues : Form
{
    private IReadOnlyList<GitHubIssueLookup.Incidencia> issues = Array.Empty<GitHubIssueLookup.Incidencia>();
    private string repoConsultado = "";
    private bool ocupado, oscuro, consultadoPorNumero;
    private CancellationTokenSource? consulta;
    public FrmGitHubIssues() { InitializeComponent(); }

    public FrmGitHubIssues(bool temaOscuro, string repo) : this()
    {
        if (IconosPersonalizadosVentana.EnDisenador(this)) return;
        oscuro = temaOscuro;
        Icon = IconosAplicacion.GestionIssues;
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        TemaControlesOscuro.AplicarRejilla(lista, oscuro);
        var ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnConsultar, "Consulta las incidencias del estado seleccionado con el token habitual.", "Consultar");
        ayuda.SetToolTip(btnNumero, "Consulta una incidencia concreta, abierta o cerrada, por su número.", "Buscar número");
        ayuda.SetToolTip(btnCrear, "Abre el editor Markdown para crear una incidencia previa confirmación.", "Crear");
        ayuda.SetToolTip(btnEditar, "Edita título y descripción de la incidencia seleccionada.", "Editar");
        ayuda.SetToolTip(btnGestionar, "Gestiona etiquetas, asignados y estado de la incidencia seleccionada.", "Gestionar");
        ayuda.SetToolTip(btnComentarios, "Consulta y gestiona los comentarios de la incidencia.", "Comentarios");
        ayuda.SetToolTip(btnCerrar, "Cierra la ventana sin iniciar ninguna operación Git.", "Cerrar");
        ayuda.SetToolTip(txtRepo, "Repositorio GitHub en formato propietario/repositorio. Usa la credencial habitual configurada.", "Repositorio");
        ayuda.SetToolTip(txtBuscar, "Filtra localmente las incidencias descargadas.", "Filtro");
        ayuda.SetToolTip(txtNumero, "Número de issue, con o sin #.", "Número");
        ayuda.SetToolTip(cmbEstado, "Selecciona abiertas o cerradas y pulsa Consultar.", "Estado");
        txtRepo.Text = repo;
        cmbEstado.SelectedIndex = 0;
        txtRepo.TextChanged += (_, _) => Invalidar();
        cmbEstado.SelectedIndexChanged += (_, _) => Invalidar();
        txtBuscar.TextChanged += (_, _) => MostrarLista();
        lista.SelectedIndexChanged += (_, _) => Actualizar();
        lista.DoubleClick += async (_, _) => await AbrirSeleccion(0);
        btnConsultar.Click += async (_, _) => await Consultar(false);
        btnNumero.Click += async (_, _) => await Consultar(true);
        btnCrear.Click += async (_, _) => await Crear();
        btnEditar.Click += async (_, _) => await AbrirSeleccion(0);
        btnGestionar.Click += async (_, _) => await AbrirSeleccion(1);
        btnComentarios.Click += async (_, _) => await AbrirSeleccion(2);
        btnCerrar.Click += (_, _) => Close();
        FormClosing += (_, e) => { if (ocupado) { consulta?.Cancel(); e.Cancel = true; } };
        Shown += async (_, _) => { if (!string.IsNullOrWhiteSpace(txtRepo.Text)) await Consultar(false); };
        Actualizar();
    }

    private static string TokenHabitual()
    {
        string token = ConfigGit.Cargar().ObtenerTokenHabitual();
        if (string.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Configura primero el token habitual de GitHub en Seguridad. No se usa el token de mantenimiento.");
        return GitHubMaintenanceCredentialStore.Validar(token);
    }
    private string Repo() => GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(txtRepo.Text);
    private GitHubIssueLookup.Incidencia? Seleccion => lista.SelectedItems.Count == 1 ? lista.SelectedItems[0].Tag as GitHubIssueLookup.Incidencia : null;
    private void Invalidar()
    {
        repoConsultado = "";
        issues = Array.Empty<GitHubIssueLookup.Incidencia>();
        lista.Items.Clear();
        lblEstado.Text = "Pulsa Consultar para actualizar el listado.";
        Actualizar();
    }
    private void Actualizar()
    {
        var item = Seleccion;
        bool seleccionValida = !ocupado && item != null && string.Equals(repoConsultado, txtRepo.Text.Trim(), StringComparison.OrdinalIgnoreCase);
        btnEditar.Enabled = btnGestionar.Enabled = btnComentarios.Enabled = seleccionValida;
        btnConsultar.Enabled = btnNumero.Enabled = btnCrear.Enabled = !ocupado && !string.IsNullOrWhiteSpace(txtRepo.Text);
        txtRepo.Enabled = cmbEstado.Enabled = txtNumero.Enabled = txtBuscar.Enabled = lista.Enabled = !ocupado;
        btnCerrar.Enabled = !ocupado;
        txtDetalle.Text = item == null ? "" : $"#{item.Numero} — {item.Titulo}\r\n{IssueMarkdown.SaltosWindows(item.Descripcion)}";
    }
    private void MostrarLista(int? seleccionar = null)
    {
        int numero = seleccionar ?? Seleccion?.Numero ?? 0;
        lista.BeginUpdate();
        try
        {
            lista.Items.Clear();
            foreach (var issue in GitHubIssueLookup.FiltrarAbiertas(issues, txtBuscar.Text))
            {
                var fila = new ListViewItem(new[] { "#" + issue.Numero, issue.Titulo, issue.Estado == "open" ? "Abierta" : "Cerrada" }) { Tag = issue };
                lista.Items.Add(fila);
                if (issue.Numero == numero) { fila.Selected = true; fila.Focused = true; fila.EnsureVisible(); }
            }
        }
        finally { lista.EndUpdate(); }
        ColumnasAdaptables.Actualizar(lista, columnaRelleno: colTitulo.Index);
        Actualizar();
    }
    private async Task Consultar(bool porNumero, GitHubIssueLookup.Incidencia? creada = null, int? seleccionar = null)
    {
        if (ocupado) return;
        ocupado = true;
        repoConsultado = "";
        issues = creada == null ? Array.Empty<GitHubIssueLookup.Incidencia>() : new[] { creada };
        MostrarLista(seleccionar);
        lblEstado.Text = "Consultando GitHub…";
        string token = "";
        using var cts = new CancellationTokenSource();
        consulta = cts;
        try
        {
            string repo = Repo(); token = TokenHabitual();
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
            issues = porNumero
                ? new[] { await GitHubIssueLookup.ConsultarAsync(http, repo, GitHubIssueLookup.ParsearNumero(txtNumero.Text), cts.Token, token) }
                : await GitHubIssueLookup.ListarAsync(http, repo, cmbEstado.SelectedIndex == 1 ? "closed" : "open", cts.Token, token);
            if (creada != null) issues = GitHubIssueEditing.IncorporarCreada(issues, creada);
            repoConsultado = repo;
            consultadoPorNumero = porNumero;
            if (porNumero) txtBuscar.Clear();
            MostrarLista(seleccionar);
            if (lista.Items.Count == 1) lista.Items[0].Selected = true;
            lblEstado.Text = porNumero ? "Incidencia consultada." : $"{issues.Count} incidencias descargadas (máximo 5 páginas API).";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or OperationCanceledException or FormatException or System.Text.Json.JsonException or System.Security.Cryptography.CryptographicException)
        {
            if (creada != null)
            {
                repoConsultado = Repo(); consultadoPorNumero = false;
                issues = new[] { creada }; MostrarLista(creada.Numero);
            }
            lblEstado.Text = (creada == null ? "" : $"Issue #{creada.Numero} creada. No se pudo actualizar el resto: ") + GitErrorDiagnostic.OcultarCredenciales(ex.Message, token);
        }
        finally { consulta = null; ocupado = false; Actualizar(); }
    }
    private async Task Crear()
    {
        if (ocupado) return;
        GitHubIssueLookup.Incidencia? creada = null;
        string token = "";
        try
        {
            string repo = Repo(); token = TokenHabitual();
            using var editor = new FrmIssueEditor(repo, token, oscuro);
            ReviewNavigation.Mostrar(this, editor);
            creada = editor.IncidenciaCreada;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.Security.Cryptography.CryptographicException)
        { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
        if (creada != null) { cmbEstado.SelectedIndex = 0; txtBuscar.Clear(); await Consultar(false, creada, creada.Numero); }
    }
    private async Task AbrirSeleccion(int accion)
    {
        var item = Seleccion;
        if (ocupado || item == null || !string.Equals(repoConsultado, txtRepo.Text.Trim(), StringComparison.OrdinalIgnoreCase)) return;
        bool cambio = false;
        string token = "";
        ocupado = true; Actualizar();
        try
        {
            string repo = Repo(); token = TokenHabitual();
            using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(20) };
            using var cts = new CancellationTokenSource(); consulta = cts;
            var actual = await GitHubIssueLookup.ConsultarAsync(http, repo, item.Numero, cts.Token, token);
            consulta = null;
            if (accion == 0)
            {
                using var editor = new FrmIssueEditor(repo, actual, token, oscuro);
                ReviewNavigation.Mostrar(this, editor); cambio = editor.HuboCambios;
            }
            else if (accion == 1)
            {
                using var gestion = new FrmIssueGestion(repo, actual, token, oscuro);
                ReviewNavigation.Mostrar(this, gestion); cambio = gestion.HuboCambios;
            }
            else
            {
                using var comentarios = new FrmIssueComentarios(repo, actual.Numero, token, oscuro);
                ReviewNavigation.Mostrar(this, comentarios);
            }
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or OperationCanceledException or FormatException or System.Text.Json.JsonException or System.Security.Cryptography.CryptographicException)
        { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
        finally { consulta = null; ocupado = false; Actualizar(); }
        if (cambio) await Consultar(consultadoPorNumero, seleccionar: item.Numero);
    }
}
