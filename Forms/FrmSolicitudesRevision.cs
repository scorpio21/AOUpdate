using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmSolicitudesRevision : Form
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
                MessageBox.Show(this,
                    "Token copiado al portapapeles. Evita pegarlo en lugares públicos y borra el portapapeles cuando termines.",
                    "Token copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, "Windows no pudo acceder al portapapeles. Inténtalo otra vez.",
                    "Copiar token", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private readonly List<ReviewRequestApi.Solicitud> solicitudes = new();
        private readonly bool oscuro;
        private readonly ReviewTokenStore tokenStore = new ReviewTokenStore();
        private readonly TokenExpiryReminder recordatorioCaducidad = new TokenExpiryReminder();
        private bool cargandoToken;
        private string claveCargada;
        private CancellationTokenSource operacion;

        public FrmSolicitudesRevision(bool oscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            ActualizarIconoToken();
            this.oscuro = oscuro;
            AplicarTema(oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            cboProveedor.SelectedIndex = 0; // GitHub
            cboEstado.SelectedIndex = 0; // Abiertas
            txtServidor.Leave += (_, __) => CargarTokenDeProveedor();
            txtToken.TextChanged += (_, __) =>
            {
                recordatorioCaducidad.Reiniciar();
                if (!cargandoToken && chkRecordarToken.Checked) lblEstado.Text = "Token pendiente de guardar: pulsa Consultar.";
            };
            CargarTokenDeProveedor();
        }

        private void AplicarTema(bool oscuro)
        {
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (Control control in new Control[] { layout, filaFiltros, filaBotones, filaToken, panelTokenSeguro, lblTitulo,
                lblProveedor, lblServidor, lblProyecto, lblToken, lblEstado })
            { control.BackColor = fondo; control.ForeColor = texto; }
            chkRecordarToken.ForeColor = texto; chkRecordarToken.BackColor = fondo;
            foreach (TextBox campo in new[] { txtServidor, txtProyecto, txtToken })
            { campo.BackColor = panel; campo.ForeColor = texto; }
            foreach (ComboBox combo in new[] { cboProveedor, cboEstado })
            { combo.BackColor = panel; combo.ForeColor = texto; }
            lista.BackColor = panel; lista.ForeColor = texto;
            foreach (Button btn in new[] { btnConsultar, btnAbrir, btnDetalles, btnCancelar, btnCerrar, btnOlvidarToken, btnVerToken, btnCopiarToken })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                btn.ForeColor = texto;
            }
        }

        private void cboProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            var gitlab = cboProveedor.SelectedIndex == 1;
            txtServidor.Enabled = gitlab;
            // Mantener la etiqueta activa y legible en los temas claro y oscuro.
            // Solo el campo de servidor se deshabilita cuando se usa GitHub.
            lblServidor.Enabled = true;
            txtProyecto.PlaceholderText = gitlab ? "grupo/proyecto" : "usuario/repositorio";
            CargarTokenDeProveedor();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            if (cboProveedor.SelectedIndex < 0 || cboEstado.SelectedIndex < 0) return;
            operacion = new CancellationTokenSource();
            btnConsultar.Enabled = false;
            btnCancelar.Enabled = true;
            btnAbrir.Enabled = false;
            btnDetalles.Enabled = false;
            try
            {
                lblEstado.Text = "Consultando solicitudes...";
                var gitlab = cboProveedor.SelectedIndex == 1;
                DateTimeOffset? fechaVencimientoGitHub = null;
                var datos = await ReviewRequestApi.ListarAsync(http, gitlab, txtServidor.Text,
                    txtProyecto.Text, txtToken.Text, cboEstado.SelectedIndex == 0, operacion.Token,
                    fecha => fechaVencimientoGitHub = !fechaVencimientoGitHub.HasValue || fecha < fechaVencimientoGitHub.Value
                        ? fecha : fechaVencimientoGitHub);
                solicitudes.Clear(); solicitudes.AddRange(datos);
                lista.BeginUpdate();
                try
                {
                    lista.Items.Clear();
                    for (int i = 0; i < solicitudes.Count; i++)
                    {
                        var s = solicitudes[i];
                        var fila = new ListViewItem("#" + s.Numero) { Tag = i };
                        fila.SubItems.Add(s.Titulo + (s.Borrador ? " [Borrador]" : ""));
                        fila.SubItems.Add(s.Autor);
                        fila.SubItems.Add(s.RamaOrigen + " → " + s.RamaDestino);
                        fila.SubItems.Add(s.Estado);
                        lista.Items.Add(fila);
                    }
                }
                finally { lista.EndUpdate(); }
                lblEstado.Text = $"{solicitudes.Count} solicitudes encontradas (máximo 150).";
                // Un token nuevo se guarda solo tras recibir una respuesta correcta.
                if (chkRecordarToken.Checked && !string.IsNullOrWhiteSpace(txtToken.Text))
                {
                    try
                    {
                        tokenStore.Guardar(gitlab, txtServidor.Text, txtToken.Text);
                        btnOlvidarToken.Enabled = true;
                    }
                    catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or
                        UnauthorizedAccessException or System.Security.Cryptography.CryptographicException or
                        System.Text.Json.JsonException or PlatformNotSupportedException)
                    {
                        MessageBox.Show(this, "La consulta funcionó, pero no se pudo guardar el token: " + ex.Message,
                            "Credenciales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                var avisoVencimiento = gitlab ? null :
                    recordatorioCaducidad.ObtenerAviso(fechaVencimientoGitHub, DateTimeOffset.UtcNow);
                if (avisoVencimiento != null && MessageBox.Show(this,
                    avisoVencimiento + "\n\n¿Quieres revisar y sustituir el token ahora?",
                    "Caducidad próxima del token GitHub", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    txtToken.Focus();
                    txtToken.SelectAll();
                }
            }
            catch (OperationCanceledException) { lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex) when (ex is ArgumentException or FormatException or HttpRequestException or TaskCanceledException)
            {
                lblEstado.Text = "No se pudieron consultar las solicitudes.";
                var problema = ex is HttpRequestException error
                    ? TokenAuthDiagnostic.Clasificar(error, !string.IsNullOrWhiteSpace(txtToken.Text))
                    : TokenAuthDiagnostic.Problema.Ninguno;
                if (problema != TokenAuthDiagnostic.Problema.Ninguno)
                {
                    string proveedor = cboProveedor.SelectedIndex == 1 ? "GitLab" : "GitHub";
                    if (MessageBox.Show(this, TokenAuthDiagnostic.Mensaje(problema, proveedor),
                        "Revisar credencial", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        txtToken.Focus();
                        txtToken.SelectAll();
                    }
                }
                else MessageBox.Show(this, ex.Message, "Solicitudes de revisión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                operacion.Dispose(); operacion = null;
                btnConsultar.Enabled = true; btnCancelar.Enabled = false;
                btnAbrir.Enabled = lista.SelectedItems.Count > 0;
                btnDetalles.Enabled = lista.SelectedItems.Count > 0;
            }
        }

        private void lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool disponible = operacion == null && lista.SelectedItems.Count > 0;
            btnAbrir.Enabled = disponible;
            btnDetalles.Enabled = disponible;
        }

        private void btnDetalles_Click(object sender, EventArgs e)
        {
            if (operacion != null || lista.SelectedItems.Count == 0 ||
                lista.SelectedItems[0].Tag is not int indice || indice < 0 || indice >= solicitudes.Count) return;
            var solicitud = solicitudes[indice];
            using var detalle = new FrmDetalleRevision(oscuro, cboProveedor.SelectedIndex == 1,
                txtServidor.Text, txtProyecto.Text, solicitud.Numero, txtToken.Text, solicitud.Titulo);
            ReviewNavigation.Mostrar(this, detalle);
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (lista.SelectedItems.Count == 0 || lista.SelectedItems[0].Tag is not int indice ||
                indice < 0 || indice >= solicitudes.Count) return;
            var url = solicitudes[indice].Url;
            if (!ReviewRequestApi.UrlSegura(url, cboProveedor.SelectedIndex == 1)) return;
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void CargarTokenDeProveedor()
        {
            if (cargandoToken || cboProveedor.SelectedIndex < 0) return;
            string nuevaClave;
            try { nuevaClave = ReviewTokenStore.Clave(cboProveedor.SelectedIndex == 1, txtServidor.Text); }
            catch (ArgumentException) { return; }
            if (nuevaClave == claveCargada) return;
            claveCargada = nuevaClave;
            cargandoToken = true;
            try
            {
                var gitlab = cboProveedor.SelectedIndex == 1;
                // Al cambiar de servidor/proveedor nunca conservar un token de otro destino.
                txtToken.Clear();
                chkRecordarToken.Checked = false;
                try
                {
                    var guardado = tokenStore.Cargar(gitlab, txtServidor.Text);
                    if (!string.IsNullOrEmpty(guardado))
                    {
                        txtToken.Text = guardado;
                        chkRecordarToken.Checked = true;
                    }
                    btnOlvidarToken.Enabled = tokenStore.Existe(gitlab, txtServidor.Text);
                }
                catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or
                    System.UnauthorizedAccessException or System.Text.Json.JsonException)
                {
                    btnOlvidarToken.Enabled = false;
                    lblEstado.Text = "No se pudo leer el token protegido: " + ex.Message;
                }
            }
            finally { cargandoToken = false; }
        }

        private void chkRecordarToken_CheckedChanged(object sender, EventArgs e)
        {
            if (!cargandoToken && !chkRecordarToken.Checked)
                lblEstado.Text = "Token temporal. El guardado existente se mantiene hasta eliminarlo.";
        }

        private void btnOlvidarToken_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Eliminar el token guardado para esta plataforma/servidor?",
                "Eliminar credencial", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                tokenStore.Eliminar(cboProveedor.SelectedIndex == 1, txtServidor.Text);
                txtToken.Clear();
                chkRecordarToken.Checked = false;
                btnOlvidarToken.Enabled = false;
                lblEstado.Text = "Token guardado eliminado de este PC.";
            }
            catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or
                System.UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, ex.Message, "Eliminar credencial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (operacion != null) { operacion.Cancel(); e.Cancel = true; return; }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            txtToken.Clear(); http.Dispose(); base.OnFormClosed(e);
        }
    }
}
