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
    public sealed class FrmConsultaJira : Form
    {
        private readonly TextBox txtSitio = new() { Dock = DockStyle.Fill, PlaceholderText = "https://empresa.atlassian.net" };
        private readonly TextBox txtCorreo = new() { Dock = DockStyle.Fill, PlaceholderText = "correo@empresa.com" };
        private readonly TextBox txtToken = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
        private readonly TextBox txtClave = new() { Dock = DockStyle.Fill };
        private readonly CheckBox chkRecordar = new() { Text = "Recordar mis datos en este PC (cifrados)", AutoSize = true, Dock = DockStyle.Left };
        private readonly JiraCredentialStore credenciales = new();
        private readonly Label lblResultado = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Text = "Introduce tus datos y pulsa Consultar." };
        private readonly Button btnConsultar = new() { Text = "Consultar", Width = 100 };
        private readonly Button btnAbrirJira = new() { Text = "Abrir en Jira", Width = 112, Enabled = false };
        private readonly Button btnComentarios = new() { Text = "Comentarios", Width = 105, Enabled = false };
        private readonly Button btnGestionar = new() { Text = "Gestionar", Width = 94, Enabled = false };
        private string urlConsultada;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private CancellationTokenSource consultaCts;
        private bool cerrando;

        public FrmConsultaJira(string clave, bool modoOscuro)
        {
            Text = "Consultar incidencia Jira";
            Icon = IconosAplicacion.ConsultaJira;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(720, 440);
            txtClave.Text = clave;
            var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 7 };
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (var i = 0; i < 4; i++) tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            AddField(tabla, "Sitio Jira Cloud:", txtSitio, 0);
            AddField(tabla, "Correo Atlassian:", txtCorreo, 1);
            AddField(tabla, "Token temporal:", txtToken, 2);
            AddField(tabla, "Clave de la Issue:", txtClave, 3);
            tabla.Controls.Add(chkRecordar, 1, 4);
            tabla.Controls.Add(lblResultado, 0, 5);
            tabla.SetColumnSpan(lblResultado, 2);
            var acciones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var btnCerrar = new Button { Text = "Cerrar", Width = 90, DialogResult = DialogResult.Cancel };
            acciones.Controls.Add(btnCerrar);
            acciones.Controls.Add(btnConsultar);
            acciones.Controls.Add(btnAbrirJira);
            acciones.Controls.Add(btnComentarios);
            acciones.Controls.Add(btnGestionar);
            tabla.Controls.Add(acciones, 0, 6);
            tabla.SetColumnSpan(acciones, 2);
            Controls.Add(tabla);
            var cabecera = new Panel { Dock = DockStyle.Top, Height = 68, Padding = new Padding(19, 13, 19, 7), Tag = "card" };
            cabecera.Controls.Add(JiraModernUI.Encabezado("⌕  CONSULTAR INCIDENCIA DE JIRA"));
            Controls.Add(cabecera);
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnConsultar, "primary");
            JiraModernUI.EstilizarBoton(btnGestionar, "success");
            AcceptButton = btnConsultar;
            CancelButton = btnCerrar;
            btnConsultar.Click += Consultar_Click;
            btnAbrirJira.Click += AbrirJira_Click;
            btnComentarios.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(urlConsultada)) return;
                using var ventana = new FrmComentariosJira(txtSitio.Text, txtClave.Text, txtCorreo.Text, txtToken.Text, modoOscuro);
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
                MessageBox.Show(this, "No se pudo abrir Jira en el navegador.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void AddField(TableLayoutPanel tabla, string texto, TextBox campo, int fila)
        {
            tabla.Controls.Add(new Label { Text = texto, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, fila);
            tabla.Controls.Add(campo, 1, fila);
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
                if (!cerrando && !IsDisposed) lblResultado.Text = ex.Message;
            }
            finally
            {
                if (ReferenceEquals(consultaCts, cts)) consultaCts = null;
                if (!cerrando && !IsDisposed) btnConsultar.Enabled = true;
            }
        }
    }
}
