using AOUpdate.Core;
using System;
using System.Drawing;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Consulta de Jira Cloud con opción de recordar credenciales cifradas.</summary>
    public partial class FrmConsultaJira : Form
    {
        private void btnVerToken_Click(object sender, EventArgs e)
        {
            txtToken.UseSystemPasswordChar = !txtToken.UseSystemPasswordChar;
            ActualizarIconoToken();
            // El valor no se persiste ni se registra por usar este botón.
            txtToken.Focus();
        }

        private void ActualizarIconoToken()
        {
            bool oculto = txtToken.UseSystemPasswordChar;
            btnVerToken.Image = oculto ? TokenVisibilityIcons.Oculto : TokenVisibilityIcons.Visible;
            btnVerToken.AccessibleName = oculto ? "Mostrar token" : "Ocultar token";
            btnVerToken.Text = string.Empty;
        }

        private void btnCopiarToken_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtToken.Text)) return;
            try
            {
                Clipboard.SetText(txtToken.Text);
                FrmDialogoTematico.Mostrar(this,
                    "Token copiado al portapapeles. Evita pegarlo en lugares públicos y borra el portapapeles cuando termines.",
                    "Token copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                FrmDialogoTematico.Mostrar(this, "Windows no pudo acceder al portapapeles. Inténtalo otra vez.",
                    "Copiar token", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private readonly JiraCredentialStore credenciales;
        private string urlConsultada;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private CancellationTokenSource consultaCts;
        private bool cerrando;

        public FrmConsultaJira() : this("", true) { }

        public FrmConsultaJira(string clave, bool modoOscuro)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            credenciales = new();
            IconosPersonalizadosVentana.Registrar(this);
            ActualizarIconoToken();
            Icon = IconosAplicacion.ConsultaJira;
            txtClave.Text = clave;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnConsultar, "primary");
            JiraModernUI.EstilizarBoton(btnGestionar, "success");
            // Botones de credenciales con el mismo tema del formulario.
            JiraModernUI.EstilizarBoton(btnVerToken, "secondary");
            JiraModernUI.EstilizarBoton(btnCopiarToken, "secondary");
            btnConsultar.Click += Consultar_Click;
            btnAbrirJira.Click += AbrirJira_Click;
            btnComentarios.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(urlConsultada)) return;
                using var ventana = new FrmComentariosJira(txtSitio.Text, txtClave.Text, txtCorreo.Text, txtToken.Text, modoOscuro);
                ReviewNavigation.Mostrar(this, ventana);
            };
            btnIncidencias.Click += (_, _) =>
            {
                string proyecto = "";
                var clave = txtClave.Text.Trim();
                var separador = clave.IndexOf('-');
                if (separador > 0) proyecto = clave.Substring(0, separador);
                using var ventana = new FrmIncidenciasJira(txtSitio.Text, txtCorreo.Text,
                    txtToken.Text, proyecto, modoOscuro);
                ReviewNavigation.Mostrar(this, ventana);
            };
            btnGestionar.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(urlConsultada)) return;
                using var ventana = new FrmGestionJira(txtSitio.Text, txtClave.Text, txtCorreo.Text, txtToken.Text, modoOscuro);
                ReviewNavigation.Mostrar(this, ventana);
                // El estado puede haber cambiado: exige una nueva consulta para ver datos actualizados.
                InvalidarConsulta();
                lblResultado.Text = "Gestión finalizada. Pulsa Consultar para actualizar el estado.";
            };
            foreach (var campo in new[] { txtSitio, txtClave, txtCorreo, txtToken })
                campo.TextChanged += (_, _) => InvalidarConsulta();
            chkRecordar.CheckedChanged += (_, _) =>
            {
                if (!chkRecordar.Checked)
                {
                    try { credenciales.Eliminar(); }
                    catch (System.IO.IOException) { lblResultado.Text = "No se pudieron borrar los datos guardados."; }
                    catch (UnauthorizedAccessException) { lblResultado.Text = "No hay permisos para borrar los datos guardados."; }
                }
            };
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            try
            {
                var guardados = credenciales.Cargar();
                if (guardados != null)
                {
                    txtSitio.Text = guardados.Sitio;
                    txtCorreo.Text = guardados.Correo;
                    txtToken.Text = guardados.Token;
                    if (string.IsNullOrWhiteSpace(txtClave.Text)) txtClave.Text = guardados.Clave;
                    chkRecordar.Checked = true;
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or PlatformNotSupportedException)
            {
                lblResultado.Text = "No se pudieron recuperar las credenciales guardadas.";
            }
            FormClosing += (_, _) => { cerrando = true; try { consultaCts?.Cancel(); } catch (ObjectDisposedException) { } };
            FormClosed += (_, _) => http.Dispose();

        }

        public FrmConsultaJira(string clave, bool modoOscuro, string sitio, string correo, string token)
            : this(clave, modoOscuro)
        {
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            txtSitio.Text = sitio;
            txtCorreo.Text = correo;
            txtToken.Text = token;
            txtClave.Text = clave;
        }

        private void InvalidarConsulta()
        {
            urlConsultada = null;
            btnAbrirJira.Enabled = false;
            btnComentarios.Enabled = false;
            btnGestionar.Enabled = false;
        }

        private void AbrirJira_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(urlConsultada)) return;
            try
            {
                // La URL procede exclusivamente de un sitio Jira validado y una clave validada.
                Process.Start(new ProcessStartInfo(urlConsultada) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or System.IO.IOException)
            {
                FrmDialogoTematico.Mostrar(this, "No se pudo abrir Jira en el navegador.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void Consultar_Click(object sender, EventArgs e)
        {
            if (consultaCts != null) return;
            using var cts = new CancellationTokenSource();
            consultaCts = cts;
            btnConsultar.Enabled = false;
            InvalidarConsulta();
            lblResultado.Text = "Consultando Jira Cloud...";
            try
            {
                var issue = await JiraIssueLookup.ConsultarAsync(http, txtSitio.Text, txtClave.Text,
                    txtCorreo.Text, txtToken.Text, cts.Token);
                if (!cerrando && !IsDisposed)
                {
                    lblResultado.Text = $"{issue.Clave} — {issue.Titulo}\nEstado: {issue.Estado}";
                    urlConsultada = JiraIssueLookup.CrearUrlNavegador(txtSitio.Text, issue.Clave).AbsoluteUri;
                    btnAbrirJira.Enabled = true;
                    btnComentarios.Enabled = true;
                    btnGestionar.Enabled = true;
                    if (chkRecordar.Checked)
                    {
                        try
                        {
                            credenciales.Guardar(new JiraCredentialStore.Datos(
                                txtSitio.Text, txtCorreo.Text, txtToken.Text, txtClave.Text));
                        }
                        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or
                            CryptographicException or PlatformNotSupportedException or ArgumentException)
                        {
                            lblResultado.Text += "\nNo se pudieron guardar las credenciales en este PC.";
                        }
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or System.Text.Json.JsonException)
            {
                if (!cerrando && !IsDisposed)
                {
                    lblResultado.Text = ex.Message;
                    var problema = ex is HttpRequestException error
                        ? TokenAuthDiagnostic.Clasificar(error, !string.IsNullOrWhiteSpace(txtToken.Text))
                        : TokenAuthDiagnostic.Problema.Ninguno;
                    if (problema != TokenAuthDiagnostic.Problema.Ninguno &&
                        FrmDialogoTematico.Mostrar(this, TokenAuthDiagnostic.Mensaje(problema, "Jira Cloud"),
                            "Revisar credencial", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        txtToken.Focus();
                        txtToken.SelectAll();
                    }
                }
            }
            finally
            {
                if (ReferenceEquals(consultaCts, cts)) consultaCts = null;
                if (!cerrando && !IsDisposed) btnConsultar.Enabled = true;
            }
        }
    }
}
