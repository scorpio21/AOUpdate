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
    /// <summary>Editor Jira: solo cambia los campos modificados, sin alterar otros datos.</summary>
    public partial class FrmEditarJira : Form
    {
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(25) };
        private readonly string sitio, clave, correo, token;
        private CancellationTokenSource cancelacion;
        private JiraIssueEditing.Datos originales;
        private bool ocupado, cerrando;
        public bool CambiosGuardados { get; private set; }

        public FrmEditarJira() : this("", "AO-1", "", "") { }

        public FrmEditarJira(string sitio, string clave, string correo, string token)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.sitio = sitio; this.clave = clave; this.correo = correo; this.token = token;
            Text = "Editar incidencia Jira — " + clave;
            lblTitulo.Text = "✎  EDITAR INCIDENCIA DE JIRA  ·  " + clave;
            Icon = IconosAplicacion.EditarJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnGuardar, "success");
            btnGuardar.Click += async (_, _) => await GuardarAsync();
            FormClosing += (_, _) => { cerrando = true; cancelacion?.Cancel(); };
            FormClosed += (_, _) => http.Dispose();
            Shown += async (_, _) =>
            {
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) await CargarAsync();
            };
        }

        private void Bloquear(bool valor)
        {
            ocupado = valor;
            btnGuardar.Enabled = !valor && originales != null;
            txtResumen.Enabled = !valor && originales != null;
            txtDescripcion.Enabled = !valor && originales?.DescripcionEditable == true;
        }

        private async Task CargarAsync()
        {
            if (ocupado) return;
            using var cts = new CancellationTokenSource();
            cancelacion = cts; Bloquear(true);
            lblEstado.Text = "Cargando datos actuales desde Jira...";
            try
            {
                var datos = await JiraIssueEditing.ConsultarAsync(http, sitio, correo, token, clave, cts.Token);
                if (cerrando || IsDisposed || cts.IsCancellationRequested) return;
                originales = datos;
                txtResumen.Text = datos.Resumen;
                txtDescripcion.Text = datos.Descripcion;
                lblEstado.Text = datos.DescripcionEditable
                    ? "Edita los campos necesarios y guarda los cambios."
                    : "La descripción tiene formato enriquecido: solo puedes cambiar el resumen desde aquí.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or JsonException)
            { if (!cerrando && !IsDisposed) lblEstado.Text = ex.Message; }
            finally
            {
                if (ReferenceEquals(cancelacion, cts)) cancelacion = null;
                if (!cerrando && !IsDisposed) Bloquear(false);
            }
        }

        private async Task GuardarAsync()
        {
            if (ocupado || originales == null) return;
            try
            {
                var cambiaResumen = txtResumen.Text.Trim() != originales.Resumen;
                var cambiaDescripcion = originales.DescripcionEditable &&
                    txtDescripcion.Text.Replace("\r\n", "\n") != originales.Descripcion.Replace("\r\n", "\n");
                if (!cambiaResumen && !cambiaDescripcion)
                { lblEstado.Text = "No hay cambios que guardar."; return; }
                JiraIssueEditing.CuerpoActualizar(txtResumen.Text, txtDescripcion.Text, cambiaResumen, cambiaDescripcion);
                if (!JiraModernUI.Confirmar(this, "Editar incidencia Jira", "¿Guardar los cambios de " + clave + " en Jira Cloud?")) return;
                using var cts = new CancellationTokenSource();
                cancelacion = cts; Bloquear(true);
                lblEstado.Text = "Guardando cambios en Jira...";
                try
                {
                    await JiraIssueEditing.ActualizarAsync(http, sitio, correo, token, clave,
                        txtResumen.Text, txtDescripcion.Text, cambiaResumen, cambiaDescripcion, cts.Token);
                    if (cerrando || IsDisposed || cts.IsCancellationRequested) return;
                    CambiosGuardados = true;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                finally { if (ReferenceEquals(cancelacion, cts)) cancelacion = null; }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or JsonException)
            { if (!cerrando && !IsDisposed) lblEstado.Text = ex.Message; }
            finally { if (!cerrando && !IsDisposed) Bloquear(false); }
        }
    }
}
