using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;

public partial class FrmGitHubReleasesTags : Form
{
    private HttpClient cliente;
    private CancellationTokenSource operacion;
    private string repoConsultado;
    private int pagina = 1;
    private bool haySiguiente;
    public FrmGitHubReleasesTags() { InitializeComponent(); }
    public FrmGitHubReleasesTags(bool oscuro, string repo) : this()
    {
        if (IconosPersonalizadosVentana.EnDisenador(this)) return;
        cliente = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
        Disposed += (_, _) => cliente.Dispose();
        IconosPersonalizadosVentana.Registrar(this);
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40,40,43) : Color.White;
        lista.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
        var ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnConsultar, "Consulta la primera página del inventario seleccionado.");
        ayuda.SetToolTip(btnCargarRepos, "Carga los repositorios accesibles con tu credencial.");
        ayuda.SetToolTip(btnAnterior, "Muestra la página anterior.");
        ayuda.SetToolTip(btnSiguiente, "Muestra la página siguiente.");
        ayuda.SetToolTip(btnCancelar, "Cancela la consulta en curso.");
        ayuda.SetToolTip(btnCerrar, "Vuelve a la ventana principal.");
        txtRepo.Text = repo ?? "";
        cmbTipo.SelectedIndex = 0;
        txtRepo.TextChanged += (_, _) => Invalidar();
        cmbTipo.SelectedIndexChanged += (_, _) => Invalidar();
        btnConsultar.Click += async (_, _) => await Consultar(1);
        btnAnterior.Click += async (_, _) => await Consultar(pagina - 1);
        btnSiguiente.Click += async (_, _) => await Consultar(pagina + 1);
        btnCancelar.Click += (_, _) => operacion?.Cancel();
        btnCargarRepos.Click += async (_, _) => await Ejecutar(async (token, ct) =>
        {
            var repos = await new GitHubRepositoryCatalog(cliente).ReposAsync(token, ct);
            ct.ThrowIfCancellationRequested();
            string anterior = txtRepo.Text;
            txtRepo.Items.Clear();
            foreach (var r in repos) txtRepo.Items.Add(r.Nombre);
            txtRepo.Text = anterior;
            lblEstado.Text = $"{repos.Count} repositorios cargados. Selecciona uno y pulsa Consultar.";
        });
        FormClosing += (_, e) => { if (operacion != null) { operacion.Cancel(); e.Cancel = true; } };
        Actualizar();
    }
    private void Invalidar()
    {
        repoConsultado = null; haySiguiente = false; pagina = 1;
        lista.Items.Clear(); lista.Columns.Clear();
        lblEstado.Text = "Pulsa Consultar para cargar el inventario.";
        Actualizar();
    }
    private void Actualizar()
    {
        bool libre = operacion == null;
        txtRepo.Enabled = cmbTipo.Enabled = btnConsultar.Enabled = btnCargarRepos.Enabled = libre;
        btnCancelar.Enabled = !libre;
        btnCerrar.Enabled = libre;
        btnAnterior.Enabled = libre && repoConsultado != null && pagina > 1;
        btnSiguiente.Enabled = libre && repoConsultado != null && haySiguiente;
    }
    private async Task Ejecutar(Func<string,CancellationToken,Task> tarea)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts; Actualizar();
        lblEstado.Text = "Consultando GitHub…";
        try
        {
            var cfg = ConfigGit.Cargar();
            var almacen = new GitHubMaintenanceCredentialStore();
            var token = almacen.Existe ? almacen.Cargar() : cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null;
            if (string.IsNullOrWhiteSpace(token)) { lblEstado.Text = "Configura un token en Configuración → Seguridad."; return; }
            await tarea(token, cts.Token);
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo de consulta agotado."; }
        catch (ArgumentException) { lblEstado.Text = "Comprueba el repositorio y la credencial."; }
        catch (InvalidOperationException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message); }
        catch (Exception) { lblEstado.Text = "No se pudo consultar GitHub. Revisa conexión y permisos."; }
        finally { operacion = null; if (!IsDisposed) Actualizar(); }
    }
    private Task Consultar(int numero) => Ejecutar(async (token, ct) =>
    {
        string repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(txtRepo.Text);
        var api = new GitHubReleasesTagsReader(cliente);
        bool siguiente;
        if (cmbTipo.SelectedIndex == 0)
        {
            var datos = await api.ReleasesAsync(repo, token, numero, ct);
            ct.ThrowIfCancellationRequested();
            lista.BeginUpdate();
            try
            {
                lista.Items.Clear(); lista.Columns.Clear();
                lista.Columns.Add("ID", 95); lista.Columns.Add("Tag", 145); lista.Columns.Add("Nombre", 240);
                lista.Columns.Add("Estado", 110); lista.Columns.Add("Publicada", 150); lista.Columns.Add("Archivos", 75);
                foreach (var r in datos.Elementos) lista.Items.Add(new ListViewItem(new[] { r.Id.ToString(), r.Tag, r.Nombre, r.Estado, r.Publicada?.ToLocalTime().ToString("g") ?? "—", r.Archivos.ToString() }));
            }
            finally { lista.EndUpdate(); }
            siguiente = datos.HaySiguiente;
        }
        else
        {
            var datos = await api.TagsAsync(repo, token, numero, ct);
            ct.ThrowIfCancellationRequested();
            lista.BeginUpdate();
            try
            {
                lista.Items.Clear(); lista.Columns.Clear();
                lista.Columns.Add("Tag remoto", 300); lista.Columns.Add("Commit SHA", 475);
                foreach (var t in datos.Elementos) lista.Items.Add(new ListViewItem(new[] { t.Nombre, t.Sha }));
            }
            finally { lista.EndUpdate(); }
            siguiente = datos.HaySiguiente;
        }
        repoConsultado = repo; pagina = numero; haySiguiente = siguiente;
        lblEstado.Text = $"{repo} · Página {pagina} · {lista.Items.Count} elementos · Solo lectura";
    });
}
