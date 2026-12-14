using AOUpdate.Core;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Detalle directo de una incidencia Jira, sin pantalla de credenciales.</summary>
    public partial class FrmDetalleJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly bool modoOscuro;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new();
        private bool cerrando;

        // Necesario para el diseñador de Windows Forms.
        public FrmDetalleJira() : this("", "AO-1", "", "", true) { }

        public FrmDetalleJira(string sitio, string clave, string correo, string token, bool modoOscuro)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.sitio = sitio;
            this.clave = clave;
            this.correo = correo;
            this.token = token;
            this.modoOscuro = modoOscuro;
            Text = "Detalle Jira — " + clave;
            lblTitulo.Text = "▤  DETALLES DE JIRA  ·  " + clave;
            lblClave.Text = clave;
            Icon = IconosAplicacion.DetalleJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnGestionar, "success");
            JiraModernUI.EstilizarBoton(btnEditar, "primary");
            JiraModernUI.EstilizarBoton(btnComentarios, "primary");
            JiraModernUI.EstilizarBoton(btnAdjuntos, "primary");
            btnActualizar.Click += async (_, _) => await CargarAsync();
            btnEditar.Click += (_, _) => Mostrar(new FrmEditarJira(sitio, clave, correo, token));
            btnGestionar.Click += (_, _) => Mostrar(new FrmGestionJira(sitio, clave, correo, token, modoOscuro));
            btnComentarios.Click += (_, _) => Mostrar(new FrmComentariosJira(sitio, clave, correo, token, modoOscuro));
            btnAdjuntos.Click += (_, _) => Mostrar(new FrmAdjuntosJira(sitio, clave, correo, token));
            btnAbrir.Click += (_, _) => AbrirJira();
            Shown += async (_, _) =>
            {
                // El diseñador no debe iniciar peticiones ni requerir credenciales.
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                    await CargarAsync();
            };
            FormClosing += (_, _) => { cerrando = true; cierre.Cancel(); };
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void Mostrar(Form ventana)
        {
            using (ventana)
                ReviewNavigation.Mostrar(this, ventana);
            // Gestión puede modificar el estado: actualizar los detalles al regresar.
            if (!cerrando && !IsDisposed) _ = CargarAsync();
        }

        private async Task CargarAsync()
        {
            if (cerrando || cierre.IsCancellationRequested || !btnActualizar.Enabled) return;
            btnActualizar.Enabled = false;
            lblEstadoConsulta.Text = "Consultando incidencia en Jira...";
            txtDescripcion.Text = "Cargando descripción...";
            try
            {
                var issue = await JiraIssueLookup.ConsultarAsync(http, sitio, clave, correo, token, cierre.Token);
                if (cerrando || IsDisposed) return;
                lblClave.Text = issue.Clave;
                txtResumen.Text = issue.Titulo;
                lblEstadoValor.Text = issue.Estado;
                // La descripción utiliza el formato ADF de Jira Cloud.
                // En documentos enriquecidos se muestra el texto que puede extraerse sin alterar los datos.
                try
                {
                    var descripcion = await JiraIssueEditing.ConsultarAsync(http, sitio, correo, token, clave, cierre.Token);
                    if (cerrando || IsDisposed) return;
                    txtDescripcion.Text = string.IsNullOrWhiteSpace(descripcion.Descripcion)
                        ? (descripcion.DescripcionEditable ? "(Sin descripción)" : "(Descripción con formato enriquecido)")
                        : descripcion.Descripcion;
                    lblEstadoConsulta.Text = descripcion.DescripcionEditable
                        ? "Datos actualizados desde Jira Cloud."
                        : "Descripción con formato enriquecido: algunos elementos pueden no mostrarse.";
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or JsonException)
                {
                    if (cerrando || IsDisposed) return;
                    txtDescripcion.Text = "No se pudo consultar la descripción.";
                    lblEstadoConsulta.Text = "Resumen y estado actualizados; descripción no disponible: " + ex.Message;
                }
                btnEditar.Enabled = btnGestionar.Enabled = btnComentarios.Enabled = btnAdjuntos.Enabled = btnAbrir.Enabled = true;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or JsonException)
            {
                if (!cerrando && !IsDisposed)
                {
                    lblEstadoConsulta.Text = ex.Message;
                    btnEditar.Enabled = btnGestionar.Enabled = btnComentarios.Enabled = btnAdjuntos.Enabled = btnAbrir.Enabled = false;
                }
            }
            finally
            {
                if (!cerrando && !IsDisposed) btnActualizar.Enabled = true;
            }
        }

        private void AbrirJira()
        {
            try
            {
                Process.Start(new ProcessStartInfo(JiraIssueLookup.CrearUrlNavegador(sitio, clave).AbsoluteUri)
                { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or System.IO.IOException or ArgumentException)
            {
                FrmDialogoTematico.Mostrar(this, "No se pudo abrir la incidencia en Jira.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
