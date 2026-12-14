using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;
public partial class FrmBitbucketPullRequests : Form
{
    private readonly BitbucketRepos api;
    private readonly string grupo, repo;
    private CancellationTokenSource operacion;
    private int filtroCargado = -1;
    private bool ramasCargadas;
    private bool estadoIncierto;
    public FrmBitbucketPullRequests() { InitializeComponent(); }
    public FrmBitbucketPullRequests(BitbucketRepos api, string grupo, string repo, bool oscuro) : this()
    {
        this.api = api; this.grupo = grupo; this.repo = repo;
        lblRepo.Text = grupo + "/" + repo;
        IconosPersonalizadosVentana.Registrar(this);
        TemaControlesOscuro.Aplicar(this, oscuro);
        TemaConfiguracion.Aplicar(this, oscuro);
        lista.BackColor = oscuro ? Color.FromArgb(40,40,43) : Color.White;
        lista.ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
        cmbEstado.SelectedIndexChanged += (_, _) => ActualizarAcciones();
        foreach (var boton in new[] { btnConsultar, btnCancelar, btnCrear, btnFusionar, btnRechazar, btnCerrar })
            ConfigurarAspectoDeshabilitado(boton, oscuro);
        ActualizarAcciones();
        Shown += async (_, _) => await Consultar();
    }
    // Mantiene los colores originales del tema al recuperar la disponibilidad.
    private static void ConfigurarAspectoDeshabilitado(Button boton, bool oscuro)
    {
        Color fondo = boton.BackColor, texto = boton.ForeColor;
        Color borde = boton.FlatAppearance.BorderColor;
        void Actualizar(object sender, EventArgs e)
        {
            bool normal = boton.Enabled || SystemInformation.HighContrast;
            boton.BackColor = normal ? fondo : oscuro ? Color.FromArgb(55, 55, 55) : Color.FromArgb(213, 215, 218);
            boton.ForeColor = normal ? texto : oscuro ? Color.FromArgb(175, 175, 175) : Color.FromArgb(95, 95, 95);
            boton.FlatAppearance.BorderColor = normal ? borde : oscuro ? Color.FromArgb(85, 85, 85) : Color.FromArgb(180, 180, 180);
            boton.Invalidate();
        }
        boton.EnabledChanged += Actualizar;
        Actualizar(boton, EventArgs.Empty);
    }
    private async Task Consultar()
    {
        if (api == null || operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts;
        btnConsultar.Enabled = cmbEstado.Enabled = false; btnCancelar.Enabled = true;
        ActualizarAcciones();
        lblEstado.Text = "Consultando…";
        int? seleccionAnterior = Seleccion?.Id;
        estadoIncierto = true;
        try
        {
            string estado = cmbEstado.SelectedIndex switch { 1 => "MERGED", 2 => "DECLINED", _ => "OPEN" };
            var prs = await api.PullRequestsAsync(grupo, repo, estado, cts.Token);
            lista.BeginUpdate();
            try
            {
                lista.Items.Clear(); txtDetalle.Clear();
                foreach (var pr in prs)
                {
                    var item = new ListViewItem(new[]{pr.Id.ToString(),pr.Titulo,pr.Estado,pr.Origen,pr.Destino}) { Tag = pr };
                    lista.Items.Add(item);
                    if (pr.Id == seleccionAnterior) item.Selected = true;
                }
            }
            finally { lista.EndUpdate(); }
            ColumnasAdaptables.Actualizar(lista);
            filtroCargado = cmbEstado.SelectedIndex;
            estadoIncierto = false;
            SeleccionChanged(this, EventArgs.Empty);
            lblEstado.Text = $"{prs.Count} Pull Requests.";
            if (api.PermiteEscrituraPullRequests)
            {
                try
                {
                    var ramas = await api.RamasAsync(grupo, repo, cts.Token);
                    ActualizarRamas(txtOrigen, ramas);
                    ActualizarRamas(txtDestino, ramas, destino: true);
                    ramasCargadas = true;
                }
                catch (OperationCanceledException) { ramasCargadas = false; lblEstado.Text += " Consulta de ramas cancelada o agotada."; }
                catch (Exception) { ramasCargadas = false; lblEstado.Text += " No se pudieron consultar las ramas. Revisa permisos y conexión."; }
            }
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo agotado."; }
        catch (InvalidOperationException ex) { lblEstado.Text = BitbucketRepos.ErrorPullRequest(ex.Message); }
        catch (Exception) { lblEstado.Text = "No se pudo consultar. Revisa conexión y permisos."; }
        finally { operacion = null; btnConsultar.Enabled = cmbEstado.Enabled = true; btnCancelar.Enabled = false; if (filtroCargado >= 0 && filtroCargado != cmbEstado.SelectedIndex) cmbEstado.SelectedIndex = filtroCargado; ActualizarAcciones(); }
    }
    private static void ActualizarRamas(Krypton.Toolkit.KryptonComboBox combo, System.Collections.Generic.List<string> ramas, bool destino = false)
    {
        string anterior = BitbucketRepos.RamaSeleccionada(ramas, combo.Text, destino);
        combo.Items.Clear();
        foreach (var rama in ramas) combo.Items.Add(rama);
        combo.SelectedIndex = -1;
        for (int i = 0; i < combo.Items.Count; i++)
            if (string.Equals(combo.Items[i]?.ToString(), anterior, StringComparison.Ordinal)) { combo.SelectedIndex = i; break; }
    }
    private async void ConsultarClick(object sender, EventArgs e) => await Consultar();
    private BitbucketRepos.PullRequest Seleccion => lista.SelectedItems.Count == 1 ? lista.SelectedItems[0].Tag as BitbucketRepos.PullRequest : null;
    private void ActualizarAcciones()
    {
        bool libre = api?.PermiteEscrituraPullRequests == true && operacion == null;
        btnCrear.Enabled = txtTituloPR.Enabled = txtOrigen.Enabled = txtDestino.Enabled = libre && ramasCargadas && !estadoIncierto;
        btnFusionar.Enabled = btnRechazar.Enabled = libre && !estadoIncierto && filtroCargado == cmbEstado.SelectedIndex && api.PuedeCambiarPullRequest(Seleccion);
    }
    private async void CrearClick(object sender, EventArgs e)
    {
        string titulo = txtTituloPR.Text.Trim(), origen = txtOrigen.Text.Trim(), destino = txtDestino.Text.Trim();
        if (titulo.Length == 0 || origen.Length == 0 || destino.Length == 0 || origen == destino)
        { lblEstado.Text = "Indica título y dos ramas diferentes."; return; }
        if (FrmDialogoTematico.Mostrar(this, $"Crear PR en {grupo}/{repo} desde {origen} hacia {destino}?", "Confirmar creación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await Escribir(ct => api.CrearPullRequestAsync(grupo, repo, titulo, origen, destino, ct), 0);
    }
    private async void FusionarClick(object sender, EventArgs e) => await Cambiar(true);
    private async void RechazarClick(object sender, EventArgs e) => await Cambiar(false);
    private async Task Cambiar(bool fusionar)
    {
        var pr = Seleccion;
        if (!api.PuedeCambiarPullRequest(pr)) return;
        string accion = fusionar ? "Fusionar" : "Rechazar";
        if (FrmDialogoTematico.Mostrar(this, $"{accion} PR #{pr.Id} — {pr.Titulo} ({pr.Origen} → {pr.Destino})?", "Confirmar operación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await Escribir(ct => api.CambiarPullRequestAsync(grupo, repo, pr.Id, fusionar, ct, pr.Version), fusionar ? 1 : 2);
    }
    private async Task Escribir(Func<CancellationToken, Task> accion, int filtro)
    {
        if (api?.PermiteEscrituraPullRequests != true || operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts;
        btnConsultar.Enabled = cmbEstado.Enabled = false; btnCancelar.Enabled = true;
        ActualizarAcciones(); lblEstado.Text = "Enviando operación…";
        bool exito = false;
        try { await accion(cts.Token); exito = true; }
        catch (InvalidOperationException ex) { lblEstado.Text = BitbucketRepos.ErrorPullRequest(ex.Message); }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested
            ? "Operación cancelada; el servidor podría haberla recibido."
            : "Tiempo agotado; el servidor podría haber recibido la operación."; }
        catch (System.Net.Http.HttpRequestException) { lblEstado.Text = "Error de conexión. El resultado de la operación no está confirmado."; }
        catch (Exception) { lblEstado.Text = "Resultado no confirmado. Consulta el estado antes de repetir la operación."; }
        finally { operacion = null; btnConsultar.Enabled = cmbEstado.Enabled = true; btnCancelar.Enabled = false; ActualizarAcciones(); }
        if (exito)
        {
            estadoIncierto = true;
            if (filtro == 0) { txtTituloPR.Clear(); txtOrigen.SelectedIndex = -1; txtDestino.SelectedIndex = -1; }
            cmbEstado.SelectedIndex = filtro;
            await Consultar();
            lblEstado.Text = estadoIncierto
                ? "Solicitud aceptada por Bitbucket, pero no se pudo actualizar el estado. " + lblEstado.Text
                : "Solicitud aceptada por Bitbucket. " + lblEstado.Text;
        }
        else { estadoIncierto = true; ActualizarAcciones(); lblEstado.Text += " Pulsa Consultar para actualizar."; }
    }
    private void SeleccionChanged(object sender, EventArgs e)
    {
        txtDetalle.Text = lista.SelectedItems.Count == 1 && lista.SelectedItems[0].Tag is BitbucketRepos.PullRequest pr
            ? $"#{pr.Id} — {pr.Titulo}\r\nAutor: {pr.Autor}\r\n{pr.Origen} → {pr.Destino}\r\n\r\n{pr.Descripcion}" : "";
        ActualizarAcciones();
    }
    private void CancelarClick(object sender, EventArgs e) => operacion?.Cancel();
    private void CerrarClick(object sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e) { if (operacion != null) { operacion.Cancel(); e.Cancel = true; } base.OnFormClosing(e); }
}
