using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;
public partial class FrmBitbucketRepos : Form
{
    private readonly bool oscuro;
    private readonly System.Net.Http.HttpClient http = BitbucketApi.CrearCliente();
    private BitbucketRepos api;
    private bool cloud;
    private readonly BitbucketProjectPreferences preferenciasProyecto;
    private string cuentaCloud = "";
    private string grupoProyecto = "";
    private bool proyectoModificado;
    private bool GuardarProyecto()
    {
        if (!proyectoModificado || grupoProyecto.Length == 0) return true;
        if (!preferenciasProyecto.Guardar(cuentaCloud, grupoProyecto, ClaveProyecto)) return false;
        proyectoModificado = false;
        return true;
    }
    private bool ConfirmarGuardadoProyecto()
    {
        if (GuardarProyecto()) return true;
        FrmDialogoTematico.Mostrar(this, "No se pudo guardar la clave del proyecto Cloud.", "Bitbucket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }
    private CancellationTokenSource operacion;
    private List<BitbucketRepos.Repo> repos = new();
    public FrmBitbucketRepos() : this(false) { }
    public FrmBitbucketRepos(bool modoOscuro)
    {
        oscuro = modoOscuro;
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
        preferenciasProyecto = new BitbucketProjectPreferences();
        IconosPersonalizadosVentana.Registrar(this);
        TemaControlesOscuro.Aplicar(this, oscuro);
        TemaConfiguracion.Aplicar(this, oscuro);
        lista.BackColor = oscuro ? Color.FromArgb(40,40,43) : Color.White;
        lista.ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
        ActualizarAcciones();
        Shown += async (_, _) => await Consultar();
    }
    private BitbucketRepos.Grupo Grupo => cmbGrupo.SelectedItem as BitbucketRepos.Grupo;
    private string ClaveProyecto => cmbProyecto.SelectedItem is BitbucketRepos.Grupo g && cmbProyecto.Text == g.ToString() ? g.Id : cmbProyecto.Text.Trim();
    private void ProyectoChanged(object sender, EventArgs e)
    {
        if (operacion == null && cloud && grupoProyecto.Length != 0) proyectoModificado = true;
        ActualizarAcciones();
    }
    private BitbucketRepos.Repo Seleccion => lista.SelectedItems.Count == 1 ? lista.SelectedItems[0].Tag as BitbucketRepos.Repo : null;
    private void ActualizarAcciones()
    {
        bool libre = operacion == null;
        btnListar.Enabled = cmbGrupo.Enabled = txtNombre.Enabled = chkPrivado.Enabled = libre;
        cmbProyecto.Enabled = libre && cloud && Grupo != null;
        btnCrear.Enabled = libre && Grupo != null && (!cloud || !string.IsNullOrWhiteSpace(ClaveProyecto));
        btnCopiar.Enabled = libre && !string.IsNullOrEmpty(Seleccion?.Git);
        btnAbrir.Enabled = libre && !string.IsNullOrEmpty(Seleccion?.Web);
        btnCancelar.Enabled = !libre;
        btnPullRequests.Enabled = libre && Seleccion != null && api != null && Grupo != null;
    }
    private async Task Ejecutar(Func<CancellationToken, Task> tarea)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource();
        operacion = cts;
        ActualizarAcciones();
        try { lblEstado.Text = "Consultando Bitbucket…"; await tarea(cts.Token); }
        catch (OperationCanceledException) { lblEstado.Text = cts.IsCancellationRequested ? "Operación cancelada." : "Tiempo de conexión agotado."; }
        catch (InvalidOperationException ex) { lblEstado.Text = ex.Message.StartsWith("Bitbucket HTTP ", StringComparison.Ordinal) ? ex.Message : "Respuesta o configuración de Bitbucket no válida."; }
        catch (ArgumentException) { lblEstado.Text = "Revisa la configuración o el nombre del repositorio."; }
        catch (Exception) { lblEstado.Text = "No se pudo completar la operación. Revisa la red y los permisos."; }
        finally { operacion = null; if (!IsDisposed) ActualizarAcciones(); }
    }
    private Task Consultar()
    {
        if (!ConfirmarGuardadoProyecto()) return Task.CompletedTask;
        return Ejecutar(async ct =>
    {
        var datos = new BitbucketCredentialStore().Cargar();
        if (datos == null) { grupoProyecto = ""; cuentaCloud = ""; cloud = false; api = null; cmbGrupo.Items.Clear(); repos.Clear(); Mostrar(); lblEstado.Text = "Configura primero Bitbucket en Configuración → Integraciones."; return; }
        cloud = datos.Cloud;
        cuentaCloud = cloud ? datos.Correo : "";
        grupoProyecto = "";
        cmbProyecto.Visible = lblProyecto.Visible = cloud;
        api = new BitbucketRepos(http, datos);
        var grupos = await api.GruposAsync(ct);
        cmbGrupo.Items.Clear(); repos.Clear(); Mostrar();
        foreach (var g in grupos) cmbGrupo.Items.Add(g);
        if (grupos.Count == 0) { lblEstado.Text = "No hay espacios de trabajo o proyectos accesibles."; return; }
        cmbGrupo.SelectedIndex = 0;
        await CargarRepos(ct);
    });
    }
    private async Task CargarRepos(CancellationToken ct)
    {
        if (Grupo == null || api == null) return;
        grupoProyecto = "";
        proyectoModificado = false;
        cmbProyecto.Items.Clear(); cmbProyecto.Text = "";
        if (cloud)
        {
            grupoProyecto = Grupo.Id;
            cmbProyecto.Text = preferenciasProyecto.Cargar(cuentaCloud, grupoProyecto);
        }
        repos.Clear(); Mostrar();
        repos = await api.ListarAsync(Grupo.Id, ct);
        Mostrar(); lblEstado.Text = $"{repos.Count} repositorios disponibles.";
        if (cloud)
        {
            try
            {
                var proyectos = await api.ProyectosAsync(Grupo.Id, ct);
                foreach (var p in proyectos) cmbProyecto.Items.Add(p);
                string clave = preferenciasProyecto.Cargar(cuentaCloud, grupoProyecto);
                int indice = proyectos.FindIndex(p => string.Equals(p.Id, clave, StringComparison.OrdinalIgnoreCase));
                if (indice >= 0) cmbProyecto.SelectedIndex = indice;
                else if (clave.Length > 0) { cmbProyecto.SelectedIndex = -1; cmbProyecto.Text = clave; }
                else if (proyectos.Count > 0) cmbProyecto.SelectedIndex = 0;
            }
            catch (InvalidOperationException ex) when (ex.Message.StartsWith("Bitbucket HTTP 403", StringComparison.Ordinal) || ex.Message.StartsWith("Bitbucket HTTP 401", StringComparison.Ordinal))
            { lblEstado.Text += " Para listar proyectos: read:project:bitbucket. También puedes escribir su clave."; }
        }
    }
    private void Mostrar()
    {
        lista.BeginUpdate();
        try { lista.Items.Clear(); foreach (var r in repos.Where(r => (r.Nombre + " " + r.Ruta).Contains(txtFiltro.Text, StringComparison.OrdinalIgnoreCase))) lista.Items.Add(new ListViewItem(new[] { r.Nombre,r.Ruta,r.Visibilidad }) { Tag = r }); }
        finally { lista.EndUpdate(); }
        ColumnasAdaptables.Actualizar(lista, columnaRelleno: 1);
        ActualizarAcciones();
    }
    private async void GrupoChanged(object sender, EventArgs e)
    {
        if (operacion != null) return;
        if (!ConfirmarGuardadoProyecto())
        {
            // Restaurar el grupo anterior sin iniciar otra consulta.
            cmbGrupo.SelectedIndexChanged -= GrupoChanged;
            try { for (int i = 0; i < cmbGrupo.Items.Count; i++) if (cmbGrupo.Items[i] is BitbucketRepos.Grupo g && g.Id == grupoProyecto) { cmbGrupo.SelectedIndex = i; break; } }
            finally { cmbGrupo.SelectedIndexChanged += GrupoChanged; }
            return;
        }
        await Ejecutar(CargarRepos);
    }
    private void FiltroChanged(object sender, EventArgs e) => Mostrar();
    private void SeleccionChanged(object sender, EventArgs e) => ActualizarAcciones();
    private async void btnListar_Click(object sender, EventArgs e) => await Consultar();
    private async void btnCrear_Click(object sender, EventArgs e)
    {
        if (Grupo == null || api == null || operacion != null) return;
        if (!ConfirmarGuardadoProyecto()) return;
        string nombre = txtNombre.Text.Trim(); bool privado = chkPrivado.Checked; string grupo = Grupo.Id; string proyecto = ClaveProyecto;
        if (cloud && string.IsNullOrWhiteSpace(proyecto)) { lblEstado.Text = "Indica la clave del proyecto."; return; }
        if (!System.Text.RegularExpressions.Regex.IsMatch(nombre, @"\A[a-zA-Z0-9][a-zA-Z0-9._-]{0,99}\z")) { lblEstado.Text = "Nombre no válido: usa letras ASCII, números, puntos, guiones o guiones bajos."; return; }
        if (FrmDialogoTematico.Mostrar(this, $"¿Crear '{nombre}' en '{grupo}{(cloud ? "/" + proyecto : "")}' como {(privado ? "privado" : "público")}?", "Bitbucket", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await Ejecutar(async ct => { var r = await api.CrearAsync(grupo, nombre, privado, ct, proyecto); txtNombre.Clear(); repos.Add(r); Mostrar(); lblEstado.Text = "Repositorio creado. Visibilidad devuelta: " + r.Visibilidad; });
    }
    private void btnCopiar_Click(object sender, EventArgs e) { if (!string.IsNullOrEmpty(Seleccion?.Git)) try { Clipboard.SetText(Seleccion.Git); lblEstado.Text = "URL Git copiada."; } catch { lblEstado.Text = "No se pudo copiar la URL."; } }
    private void btnAbrir_Click(object sender, EventArgs e) { if (!string.IsNullOrEmpty(Seleccion?.Web)) try { Process.Start(new ProcessStartInfo(Seleccion.Web) { UseShellExecute = true }); } catch { lblEstado.Text = "No se pudo abrir el navegador."; } }
    private void btnPullRequests_Click(object sender, EventArgs e)
    {
        if (Seleccion == null || Grupo == null || api == null || operacion != null) return;
        if (!ConfirmarGuardadoProyecto()) return;
        string prefijo = Grupo.Id + "/";
        if (!Seleccion.Ruta.StartsWith(prefijo, StringComparison.Ordinal)) return;
        using var frm = new FrmBitbucketPullRequests(api, Grupo.Id, Seleccion.Ruta.Substring(prefijo.Length), oscuro);
        ReviewNavigation.Mostrar(this, frm);
    }
    private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
    private void btnCerrar_Click(object sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e) { if (operacion != null) { operacion.Cancel(); e.Cancel = true; } else if (!ConfirmarGuardadoProyecto()) e.Cancel = true; base.OnFormClosing(e); }
    protected override void OnFormClosed(FormClosedEventArgs e) { http.Dispose(); base.OnFormClosed(e); }
}
