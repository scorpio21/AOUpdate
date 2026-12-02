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
    private Label repoOcupado;
    private bool temaOscuro;
    private AyudaEmergente ayuda;
    public FrmGitHubReleasesTags() { InitializeComponent(); }
    public FrmGitHubReleasesTags(bool oscuro, string repo) : this()
    {
        if (IconosPersonalizadosVentana.EnDisenador(this)) return;
        temaOscuro = oscuro;
        cliente = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
        Disposed += (_, _) => cliente.Dispose();
        IconosPersonalizadosVentana.Registrar(this);
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40,40,43) : Color.White;
        lista.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
        // WinForms pinta de blanco el ComboBox editable deshabilitado.
        // Durante la consulta se muestra su valor en una etiqueta temática de solo lectura.
        repoOcupado = new Label
        {
            Bounds = txtRepo.Bounds, Anchor = txtRepo.Anchor,
            BackColor = txtRepo.BackColor, ForeColor = txtRepo.ForeColor,
            BorderStyle = BorderStyle.FixedSingle, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(3, 0, 0, 0), AutoEllipsis = true,
            AccessibleName = "Repositorio durante la consulta", Visible = false
        };
        Controls.Add(repoOcupado);
        repoOcupado.BringToFront();
        ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnConsultar, "Consulta la primera página del inventario seleccionado.");
        ayuda.SetToolTip(btnCargarRepos, "Carga los repositorios accesibles con tu credencial.");
        ayuda.SetToolTip(btnAnterior, "Muestra la página anterior.");
        ayuda.SetToolTip(btnSiguiente, "Muestra la página siguiente.");
        ayuda.SetToolTip(btnCancelar, "Solicita cancelar la consulta o la comprobación previa; una escritura enviada debe terminar.");
        ayuda.SetToolTip(btnBorrarRelease, "Comprueba la release seleccionada, protege la última estable y solicita confirmación. No elimina el tag.");
        ayuda.SetToolTip(btnHistorial, "Consulta la auditoría local de releases y tags, sin realizar operaciones remotas.");
        ayuda.SetToolTip(btnCerrar, "Vuelve a la ventana principal.");
        txtRepo.Text = repo ?? "";
        cmbTipo.SelectedIndex = 0;
        txtRepo.TextChanged += (_, _) => Invalidar();
        cmbTipo.SelectedIndexChanged += (_, _) => Invalidar();
        btnConsultar.Click += async (_, _) => await Consultar(1);
        btnAnterior.Click += async (_, _) => await Consultar(pagina - 1);
        btnSiguiente.Click += async (_, _) => await Consultar(pagina + 1);
        lista.SelectedIndexChanged += (_, _) => Actualizar();
        btnBorrarRelease.Click += async (_, _) => await (cmbTipo.SelectedIndex == 0 ? BorrarRelease() : BorrarTag());
        btnCancelar.Click += (_, _) => operacion?.Cancel();
        btnCargarRepos.Click += async (_, _) => await CargarRepositorios();
        Shown += async (_, _) => await CargarRepositorios();
        btnHistorial.Click += (_, _) => MostrarHistorial();
        txtRepo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtRepo.AutoCompleteSource = AutoCompleteSource.ListItems;
        FormClosing += (_, e) => { if (operacion != null) { operacion.Cancel(); e.Cancel = true; } };
        Actualizar();
    }
    private Task CargarRepositorios() => Ejecutar(async (token, ct) =>
    {
        var cfg = ConfigGit.Cargar();
        string habitual = cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null;
        var catalogo = await new GitHubRepositoryCatalog(cliente).ReposCombinadosAsync(token, habitual, ct);
        ct.ThrowIfCancellationRequested();
        string anterior = txtRepo.Text;
        txtRepo.BeginUpdate();
        try
        {
            txtRepo.Items.Clear();
            txtRepo.Items.AddRange(catalogo.Repositorios.Select(r => (object)r.Nombre).ToArray());
            int indice = txtRepo.FindStringExact(anterior);
            if (indice >= 0) txtRepo.SelectedIndex = indice;
            else if (string.IsNullOrWhiteSpace(anterior) && txtRepo.Items.Count > 0) txtRepo.SelectedIndex = 0;
            else txtRepo.Text = anterior;
        }
        finally { txtRepo.EndUpdate(); }
        lblEstado.Text = $"{catalogo.Repositorios.Count} repositorios cargados. Selecciona uno y pulsa Consultar." + (catalogo.Parcial ? " Catálogo parcial: revisa las credenciales." : "");
    });
    private void MostrarHistorial()
    {
        string detalle;
        try
        {
            string ruta = RutasConfiguracion.Archivo("historial-releases.txt");
            string informes = System.IO.File.Exists(ruta) ? System.IO.File.ReadAllText(ruta) : "No hay informes legibles nuevos.";
            var repos = txtRepo.Items.Cast<object>().Select(x => x.ToString()).Append(txtRepo.Text);
            detalle = "INFORMES LOCALES (nuevas operaciones)\n\n" + informes + "\n\nAUDITORÍA ORIGINAL (incluye operaciones anteriores)\n\n" + new GitHubMaintenanceGuard().HistorialReleases(repos);
        }
        catch (Exception) { detalle = "No se pudo leer el historial local."; }
        using var vista = new FrmGitHubActionsPreview(detalle, temaOscuro) { Text = "Historial de releases y tags" };
        ReviewNavigation.Mostrar(this, vista);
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
        if (repoOcupado != null)
        {
            repoOcupado.Text = txtRepo.Text;
            repoOcupado.Visible = !libre;
            txtRepo.Visible = libre;
        }
        cmbTipo.Enabled = btnConsultar.Enabled = btnCargarRepos.Enabled = libre;
        btnCancelar.Enabled = !libre;
        // Mantener el ListView habilitado evita el fondo nativo blanco.
        // La selección es inocua: todas las acciones remotas siguen bloqueadas
        // durante la operación y el borrado utiliza la release capturada previamente.
        btnCerrar.Enabled = btnHistorial.Enabled = libre;
        btnAnterior.Enabled = libre && repoConsultado != null && pagina > 1;
        btnSiguiente.Enabled = libre && repoConsultado != null && haySiguiente;
        bool tags = cmbTipo.SelectedIndex == 1;
        btnBorrarRelease.Text = tags ? "Borrar tag..." : "Borrar release...";
        ayuda?.SetToolTip(btnBorrarRelease, tags ? "Borra exclusivamente el tag remoto si no tiene ninguna release asociada. Requiere confirmación." : "Comprueba la release seleccionada, protege la última estable y solicita confirmación. No elimina el tag.");
        btnBorrarRelease.Enabled = libre && repoConsultado != null && lista.SelectedItems.Count == 1 &&
            (tags ? lista.SelectedItems[0].Tag is GitHubReleasesTagsReader.Tag : lista.SelectedItems[0].Tag is GitHubReleasesTagsReader.Release r && !r.Inmutable);
    }
    private async Task Ejecutar(Func<string,CancellationToken,Task> tarea)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource(); operacion = cts; Actualizar();
        lblEstado.Text = "Procesando solicitud de GitHub…";
        string token = null;
        try
        {
            var cfg = ConfigGit.Cargar();
            var almacen = new GitHubMaintenanceCredentialStore();
            token = almacen.ResolverConAlternativa(() => cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null);
            if (string.IsNullOrWhiteSpace(token)) { lblEstado.Text = "Configura un token en Configuración → Seguridad."; return; }
            await tarea(token, cts.Token);
        }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Operación cancelada." : "Tiempo de consulta agotado."; }
        catch (ArgumentException) { lblEstado.Text = "Comprueba el repositorio y la credencial."; }
        catch (InvalidOperationException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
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
                lista.Columns.Add("ID", 90); lista.Columns.Add("Tag", 130); lista.Columns.Add("Nombre", 190);
                lista.Columns.Add("Estado", 105); lista.Columns.Add("Publicada", 145); lista.Columns.Add("Archivos", 85);
                foreach (var r in datos.Elementos) lista.Items.Add(new ListViewItem(new[] { r.Id.ToString(), r.Tag, r.Nombre, r.Estado, r.Publicada?.ToLocalTime().ToString("g") ?? "—", r.Archivos.ToString() }) { Tag = r });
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
                foreach (var t in datos.Elementos) lista.Items.Add(new ListViewItem(new[] { t.Nombre, t.Sha }) { Tag = t });
            }
            finally { lista.EndUpdate(); }
            siguiente = datos.HaySiguiente;
        }
        repoConsultado = repo; pagina = numero; haySiguiente = siguiente;
        lblEstado.Text = $"{repo} · Página {pagina} · {lista.Items.Count} elementos · {(cmbTipo.SelectedIndex == 0 ? "Releases" : "Tags remotos")}";
    });
    private Task BorrarRelease()
    {
        if (repoConsultado == null || lista.SelectedItems.Count != 1 || lista.SelectedItems[0].Tag is not GitHubReleasesTagsReader.Release release)
            return Task.CompletedTask;
        string repo = repoConsultado;
        return Ejecutar(async (token, ct) =>
        {
            var servicio = new GitHubReleaseDeletion(cliente, new GitHubMaintenanceGuard());
            lblEstado.Text = "Verificando protección de la release…";
            var resultado = await servicio.BorrarAsync(repo, token, release, plan =>
                MessageBox.Show(this, $"Repositorio: {plan.Repositorio}\nID: {plan.Objetivo}\nTag: {release.Tag}\nNombre: {release.Nombre}\nEstado: {release.Estado}\nArchivos adjuntos: {release.Archivos}\n\nSe eliminará la release y sus archivos. No se eliminará el tag. Esta acción no se puede deshacer desde AOUpdate.\n\n¿Confirmas el borrado?", "Confirmar borrado de release", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes, ct);
            Invalidar();
            bool informeGuardado = true;
            try
            {
                string ruta = RutasConfiguracion.Archivo("historial-releases.txt");
                string tag = GitErrorDiagnostic.OcultarCredenciales(release.Tag, token).ReplaceLineEndings(" ");
                string repoSeguro = GitErrorDiagnostic.OcultarCredenciales(repo, token);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ruta));
                System.IO.File.AppendAllText(ruta, $"{DateTimeOffset.Now:g} | {repoSeguro} | Borrar release | ID {release.Id} | Tag {tag} | {resultado.Auditoria.EstadoOperacion} | HTTP {resultado.Auditoria.Http?.ToString() ?? "—"} | Ausencia confirmada: {(resultado.AusenciaConfirmada ? "Sí" : "No")} | Auditoría completa: {(resultado.Auditoria.AuditoriaCompleta ? "Sí" : "No")}\n");
            }
            catch (Exception) { informeGuardado = false; }
            lblEstado.Text = resultado.Auditoria.EstadoOperacion == GitHubMaintenanceGuard.Estado.Cancelada ? "Borrado cancelado." : GitErrorDiagnostic.OcultarCredenciales(resultado.Detalle, token);
            if (!resultado.Auditoria.AuditoriaCompleta) lblEstado.Text += " Auditoría incompleta.";
            if (!informeGuardado) lblEstado.Text += " No se pudo guardar el informe legible.";
            MessageBox.Show(this, lblEstado.Text + "\n\nPulsa Consultar para actualizar el inventario.", "Resultado del borrado", MessageBoxButtons.OK, resultado.AusenciaConfirmada ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        });
    }

    private Task BorrarTag()
    {
        if (repoConsultado == null || lista.SelectedItems.Count != 1 || lista.SelectedItems[0].Tag is not GitHubReleasesTagsReader.Tag tag)
            return Task.CompletedTask;
        string repo = repoConsultado;
        return Ejecutar(async (token, ct) =>
        {
            var servicio = new GitHubTagDeletion(cliente, new GitHubMaintenanceGuard());
            lblEstado.Text = "Verificando protección del tag…";
            var resultado = await servicio.BorrarAsync(repo, token, tag, plan =>
                MessageBox.Show(this, $"Repositorio: {plan.Repositorio}\nTag remoto: {plan.Objetivo}\nCommit SHA: {tag.Sha}\n\nSe eliminará exclusivamente el tag remoto. No se eliminará ninguna release ni tag local. Esta acción no se puede deshacer desde AOUpdate.\n\n¿Confirmas el borrado?", "Confirmar borrado de tag", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes, ct);
            Invalidar();
            bool informeGuardado = true;
            try
            {
                string ruta = RutasConfiguracion.Archivo("historial-releases.txt");
                string nombre = GitErrorDiagnostic.OcultarCredenciales(tag.Nombre, token).ReplaceLineEndings(" ");
                string repoSeguro = GitErrorDiagnostic.OcultarCredenciales(repo, token);
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ruta));
                System.IO.File.AppendAllText(ruta, $"{DateTimeOffset.Now:g} | {repoSeguro} | Borrar tag | Tag {nombre} | {resultado.Auditoria.EstadoOperacion} | HTTP {resultado.Auditoria.Http?.ToString() ?? "—"} | Ausencia confirmada: {(resultado.AusenciaConfirmada ? "Sí" : "No")} | Auditoría completa: {(resultado.Auditoria.AuditoriaCompleta ? "Sí" : "No")}\n");
            }
            catch (Exception) { informeGuardado = false; }
            lblEstado.Text = resultado.Auditoria.EstadoOperacion == GitHubMaintenanceGuard.Estado.Cancelada ? "Borrado cancelado." : GitErrorDiagnostic.OcultarCredenciales(resultado.Detalle, token);
            if (!resultado.Auditoria.AuditoriaCompleta) lblEstado.Text += " Auditoría incompleta.";
            if (!informeGuardado) lblEstado.Text += " No se pudo guardar el informe legible.";
            MessageBox.Show(this, lblEstado.Text + "\n\nPulsa Consultar para actualizar el inventario.", "Resultado del borrado", MessageBoxButtons.OK, resultado.AusenciaConfirmada ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        });
    }

}
