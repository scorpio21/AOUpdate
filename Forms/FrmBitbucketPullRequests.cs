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
        Shown += async (_, _) => await Consultar();
    }
    private async Task Consultar()
    {
        if (api == null || operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts;
        btnConsultar.Enabled = cmbEstado.Enabled = false; btnCancelar.Enabled = true;
        lista.Items.Clear(); txtDetalle.Clear(); lblEstado.Text = "Consultando…";
        try
        {
            string estado = cmbEstado.SelectedIndex switch { 1 => "MERGED", 2 => "DECLINED", _ => "OPEN" };
            var prs = await api.PullRequestsAsync(grupo, repo, estado, cts.Token);
            foreach (var pr in prs) lista.Items.Add(new ListViewItem(new[]{pr.Id.ToString(),pr.Titulo,pr.Estado,pr.Origen,pr.Destino}) { Tag = pr });
            lblEstado.Text = $"{prs.Count} Pull Requests.";
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo agotado."; }
        catch (InvalidOperationException ex) { lblEstado.Text = ex.Message.StartsWith("Bitbucket HTTP ", StringComparison.Ordinal) ? ex.Message : "Respuesta no válida."; }
        catch (Exception) { lblEstado.Text = "No se pudo consultar. Revisa conexión y permisos."; }
        finally { operacion = null; btnConsultar.Enabled = cmbEstado.Enabled = true; btnCancelar.Enabled = false; }
    }
    private async void ConsultarClick(object sender, EventArgs e) => await Consultar();
    private void SeleccionChanged(object sender, EventArgs e)
    {
        txtDetalle.Text = lista.SelectedItems.Count == 1 && lista.SelectedItems[0].Tag is BitbucketRepos.PullRequest pr
            ? $"#{pr.Id} — {pr.Titulo}\r\nAutor: {pr.Autor}\r\n{pr.Origen} → {pr.Destino}\r\n\r\n{pr.Descripcion}" : "";
    }
    private void CancelarClick(object sender, EventArgs e) => operacion?.Cancel();
    private void CerrarClick(object sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e) { if (operacion != null) { operacion.Cancel(); e.Cancel = true; } base.OnFormClosing(e); }
}
