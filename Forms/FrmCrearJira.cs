using AOUpdate.Core;
using System;
using System.ComponentModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Formulario WinForms editable en el diseñador para crear incidencias Jira.</summary>
    public partial class FrmCrearJira : Form
    {
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(25) };
        private readonly string sitio, correo, token;
        private CancellationTokenSource cancelacion;
        private bool ocupado;
        private string proyectoTipos = "";
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ClaveCreada { get; private set; }

        public FrmCrearJira() : this("", "", "", "") { }

        public FrmCrearJira(string sitio, string correo, string token, string proyecto)
        {
            InitializeComponent();
            this.sitio = sitio; this.correo = correo; this.token = token;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            IconosPersonalizadosVentana.Registrar(this);
            txtProyecto.Text = proyecto;
            Icon = IconosAplicacion.CrearJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnCargarTipos, "primary");
            JiraModernUI.EstilizarBoton(btnCrear, "success");
            btnCargarTipos.Click += async (_, _) => await CargarTiposAsync();
            btnCrear.Click += async (_, _) => await CrearAsync();
            txtProyecto.TextChanged += (_, _) => { proyectoTipos = ""; cmbTipo.DataSource = null; };
            FormClosing += (_, _) => cancelacion?.Cancel();
            FormClosed += (_, _) => http.Dispose();
            Shown += async (_, _) => { if (!string.IsNullOrWhiteSpace(txtProyecto.Text)) await CargarTiposAsync(); };
        }

        private void CambiarOcupado(bool valor)
        {
            ocupado = valor;
            btnCargarTipos.Enabled = !valor;
            btnCrear.Enabled = !valor;
            txtProyecto.Enabled = !valor;
            cmbTipo.Enabled = !valor;
            txtResumen.Enabled = !valor;
            txtDescripcion.Enabled = !valor;
        }

        private async Task CargarTiposAsync()
        {
            if (ocupado) return;
            try
            {
                var proyecto = JiraIssueCreation.ValidarProyecto(txtProyecto.Text);
                using var cts = new CancellationTokenSource();
                cancelacion = cts;
                CambiarOcupado(true);
                lblEstado.Text = "Consultando tipos disponibles en Jira...";
                try
                {
                    var tipos = await JiraIssueCreation.TiposAsync(http, sitio, correo, token, proyecto, cts.Token);
                    if (IsDisposed || cts.IsCancellationRequested) return;
                    proyectoTipos = proyecto;
                    cmbTipo.DataSource = new BindingList<JiraIssueCreation.Tipo>(new System.Collections.Generic.List<JiraIssueCreation.Tipo>(tipos));
                    cmbTipo.DisplayMember = nameof(JiraIssueCreation.Tipo.Nombre);
                    cmbTipo.ValueMember = nameof(JiraIssueCreation.Tipo.Id);
                    lblEstado.Text = tipos.Count == 0 ? "Jira no ofrece tipos para este proyecto." : $"{tipos.Count} tipo(s) disponibles.";
                }
                finally { if (ReferenceEquals(cancelacion, cts)) cancelacion = null; }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or JsonException or FormatException)
            { if (!IsDisposed) lblEstado.Text = ex.Message; }
            finally { if (!IsDisposed) CambiarOcupado(false); }
        }

        private async Task CrearAsync()
        {
            if (ocupado) return;
            try
            {
                var proyecto = JiraIssueCreation.ValidarProyecto(txtProyecto.Text);
                if (proyectoTipos != proyecto || cmbTipo.SelectedItem is not JiraIssueCreation.Tipo tipo)
                { lblEstado.Text = "Carga primero los tipos del proyecto seleccionado."; return; }
                JiraIssueCreation.CuerpoCrear(proyecto, tipo.Id, txtResumen.Text, txtDescripcion.Text);
                if (!JiraModernUI.Confirmar(this, "Crear incidencia Jira",
                    $"¿Crear una incidencia del tipo {tipo.Nombre} en {proyecto}?")) return;
                using var cts = new CancellationTokenSource();
                cancelacion = cts;
                CambiarOcupado(true);
                lblEstado.Text = "Creando incidencia en Jira...";
                try
                {
                    var clave = await JiraIssueCreation.CrearAsync(http, sitio, correo, token, proyecto,
                        tipo.Id, txtResumen.Text, txtDescripcion.Text, cts.Token);
                    if (IsDisposed || cts.IsCancellationRequested) return;
                    ClaveCreada = clave;
                    FrmDialogoTematico.Mostrar(this, $"Incidencia {clave} creada correctamente.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                finally { if (ReferenceEquals(cancelacion, cts)) cancelacion = null; }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or JsonException or FormatException)
            { if (!IsDisposed) lblEstado.Text = ex.Message; }
            finally { if (!IsDisposed) CambiarOcupado(false); }
        }
    }
}
