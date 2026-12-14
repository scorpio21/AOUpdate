using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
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

        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private readonly List<ReviewRequestApi.Solicitud> solicitudes = new();
        private readonly bool oscuro;
        private readonly ReviewTokenStore tokenStore = new ReviewTokenStore();
        private readonly TokenExpiryReminder recordatorioCaducidad = new TokenExpiryReminder();
        private Label lblPatPrincipal;
        private ComboBox cboRepositorios;
        private TableLayoutPanel panelProyecto;
        private Button btnCargarRepos;
        private readonly Dictionary<string, bool> visibilidadRepos = new(StringComparer.OrdinalIgnoreCase);
        private bool cargandoToken;
        private string claveCargada;
        private CancellationTokenSource operacion;

        public FrmSolicitudesRevision(bool oscuro, string repositorioInicial = "")
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            lblPatPrincipal = new Label
            {
                Name = "lblPatPrincipal", AutoSize = true, Margin = chkRecordarToken.Margin,
                Text = "PAT principal: Configuración > Seguridad", Visible = false
            };
            filaToken.Controls.Add(lblPatPrincipal);
            filaToken.Controls.SetChildIndex(lblPatPrincipal, 0);
            panelTokenSeguro.ColumnStyles[2].Width = 94F * DeviceDpi / 96F;

            ActualizarIconoToken();
            this.oscuro = oscuro;
            ConfigurarSelectorRepositorios(repositorioInicial);
            AplicarTema(oscuro);
            TemaConfiguracion.Aplicar(this, oscuro);
            lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
            lista.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31, 31, 31);
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnCargarRepos, "Carga los repositorios GitHub accesibles con el PAT actual. No modifica GitHub.", "Cargar repositorios");
            ayuda.SetToolTip(cboRepositorios, "Escribe para buscar o selecciona un repositorio público o privado.", "Repositorio GitHub");
            ayuda.SetToolTip(btnConsultar, "Consulta las solicitudes del proyecto y estado seleccionados.", "Consultar");
            ayuda.SetToolTip(btnAbrir, "Abre la solicitud seleccionada en el navegador.", "Abrir en web");
            ayuda.SetToolTip(btnDetalles, "Consulta los comentarios de la solicitud seleccionada.", "Comentarios");
            ayuda.SetToolTip(btnCancelar, "Cancela la consulta en curso.", "Cancelar consulta");
            ayuda.SetToolTip(btnCerrar, "Cierra la ventana de revisión de cambios.", "Cerrar");
            ayuda.SetToolTip(btnCopiarToken, "Copia el token al portapapeles. No lo compartas.", "Copiar token");
            ayuda.SetToolTip(btnVerToken, "Alterna la visibilidad del token sin guardarlo.", "Mostrar u ocultar token");
            ayuda.SetToolTip(btnOlvidarToken, "Elimina la credencial local de GitLab previa confirmación.", "Eliminar token guardado");
            ayuda.SetToolTip(chkRecordarToken, "Guarda la credencial GitLab cifrada con DPAPI al consultar.", "Recordar token");
            ayuda.SetToolTip(lblPatPrincipal, "GitHub utiliza el PAT principal. Los cambios manuales aquí son temporales.", "Credencial GitHub");
            cboProveedor.SelectedIndex = 0; // GitHub
            cboEstado.SelectedIndex = 0; // Abiertas
            txtServidor.Leave += (_, __) => CargarTokenDeProveedor();
            txtToken.TextChanged += (_, __) =>
            {
                recordatorioCaducidad.Reiniciar();
                LimpiarCatalogoRepositorios();
                InvalidarSolicitudes();
                if (!cargandoToken && cboProveedor.SelectedIndex == 0)
                    lblEstado.Text = "Cambio temporal. Gestiona el PAT principal en Configuración > Seguridad.";
                else if (!cargandoToken && chkRecordarToken.Checked) lblEstado.Text = "Token pendiente de guardar: pulsa Consultar.";
            };
            CargarTokenDeProveedor();
            ConfigurarEstadoInferior();
            ActualizarProveedorRepositorios();
            Shown += async (_, _) => { if (cboProveedor.SelectedIndex == 0 && !string.IsNullOrWhiteSpace(txtToken.Text)) await CargarRepositoriosAsync(); };
        }

        private void ConfigurarSelectorRepositorios(string inicial)
        {
            // Controles de ejecución: el TextBox original sigue editable en el diseñador y en GitLab.
            var panel = panelProyecto = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill, Margin = Padding.Empty };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148F * DeviceDpi / 96F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cboRepositorios = new ComboBox
            {
                Name = "cboRepositorios", Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems, DrawMode = DrawMode.OwnerDrawFixed,
                AccessibleName = "Repositorio GitHub", Text = inicial ?? ""
            };
            btnCargarRepos = new Button { Name = "btnCargarRepos", Text = "Cargar repositorios", Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 32 * DeviceDpi / 96, FlatStyle = FlatStyle.Flat };
            filaFiltros.Controls.Remove(txtProyecto);
            var campo = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            campo.Controls.Add(txtProyecto);
            campo.Controls.Add(cboRepositorios);
            void AjustarCampo()
            {
                foreach (Control control in campo.Controls)
                {
                    control.SetBounds(3, Math.Max(0, (campo.ClientSize.Height - control.Height) / 2), Math.Max(0, campo.ClientSize.Width - 6), control.Height);
                }
            }
            campo.Resize += (_, _) => AjustarCampo();
            panel.Controls.Add(campo, 0, 0);
            AjustarCampo();
            panel.Controls.Add(btnCargarRepos, 1, 0);
            filaFiltros.Controls.Add(panel, 3, 0);
            cboRepositorios.DrawItem += DibujarRepositorio;
            cboRepositorios.DropDown += (_, _) => cboRepositorios.DropDownWidth = Math.Max(cboRepositorios.Width, 420 * DeviceDpi / 96);
            cboRepositorios.TextChanged += (_, _) => InvalidarSolicitudes();
            txtProyecto.TextChanged += (_, _) => InvalidarSolicitudes();
            txtServidor.TextChanged += (_, _) => InvalidarSolicitudes();
            cboEstado.SelectedIndexChanged += (_, _) => InvalidarSolicitudes();
            btnCargarRepos.Click += async (_, _) => await CargarRepositoriosAsync();
        }

        private string ProyectoActual => cboProveedor.SelectedIndex == 1 ? txtProyecto.Text : cboRepositorios.Text;

        private void ActualizarProveedorRepositorios()
        {
            if (cboRepositorios == null) return;
            bool github = cboProveedor.SelectedIndex == 0;
            txtProyecto.Visible = !github;
            cboRepositorios.Visible = github;
            btnCargarRepos.Visible = github;
            panelProyecto.ColumnStyles[1].Width = github ? 148F * DeviceDpi / 96F : 0F;
            btnCargarRepos.Enabled = github && operacion == null;
        }

        private void InvalidarSolicitudes()
        {
            solicitudes.Clear();
            lista.Items.Clear();
            btnAbrir.Enabled = btnDetalles.Enabled = false;
            if (operacion == null) lblEstado.Text = "Pulsa Consultar para cargar las solicitudes.";
        }

        private void LimpiarCatalogoRepositorios()
        {
            if (cboRepositorios == null) return;
            string anterior = cboRepositorios.Text;
            visibilidadRepos.Clear();
            cboRepositorios.Items.Clear();
            cboRepositorios.Text = anterior;
        }

        private void DibujarRepositorio(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= cboRepositorios.Items.Count) return;
            string nombre = cboRepositorios.Items[e.Index].ToString();
            bool conocido = visibilidadRepos.TryGetValue(nombre, out bool privado);
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            Color color = e.ForeColor;
            if (conocido && !SystemInformation.HighContrast)
            {
                if (seleccionado)
                {
                    using var fondo = new SolidBrush(oscuro ? Color.FromArgb(65,65,68) : Color.FromArgb(224,230,238));
                    e.Graphics.FillRectangle(fondo, e.Bounds);
                }
                color = privado ? (oscuro ? Color.LightCoral : Color.DarkRed) : (oscuro ? Color.LightGreen : Color.DarkGreen);
            }
            string texto = nombre;
            if (conocido && (e.State & DrawItemState.ComboBoxEdit) == 0)
                texto += privado ? " (Privado)" : " (Público)";
            TextRenderer.DrawText(e.Graphics, texto, e.Font ?? cboRepositorios.Font, e.Bounds, color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private bool olvidarAntes;
        private void BloquearFiltros(bool ocupado)
        {
            if (ocupado) { olvidarAntes = btnOlvidarToken.Enabled; btnOlvidarToken.Enabled = false; }
            else if (!btnOlvidarToken.Enabled) btnOlvidarToken.Enabled = cboProveedor.SelectedIndex == 1 && olvidarAntes;
            cboProveedor.Enabled = cboEstado.Enabled = txtToken.Enabled = !ocupado;
            btnVerToken.Enabled = btnCopiarToken.Enabled = !ocupado;
            cboRepositorios.Enabled = txtProyecto.Enabled = !ocupado;
            txtServidor.Enabled = !ocupado && cboProveedor.SelectedIndex == 1;
            chkRecordarToken.Enabled = !ocupado && cboProveedor.SelectedIndex == 1;
            btnConsultar.Enabled = !ocupado;
            if (ocupado) btnAbrir.Enabled = btnDetalles.Enabled = false;
            btnCancelar.Enabled = ocupado;
            ActualizarProveedorRepositorios();
        }

        private async Task CargarRepositoriosAsync()
        {
            if (operacion != null || cboProveedor.SelectedIndex != 0) return;
            string token = txtToken.Text;
            if (string.IsNullOrWhiteSpace(token)) { lblEstado.Text = "Configura el PAT principal para cargar repositorios."; return; }
            operacion = new CancellationTokenSource();
            BloquearFiltros(true);
            try
            {
                lblEstado.Text = "Cargando repositorios GitHub...";
                var repos = await new GitHubRepositoryCatalog(http).ReposAsync(token, operacion.Token);
                operacion.Token.ThrowIfCancellationRequested();
                string anterior = cboRepositorios.Text;
                cboRepositorios.BeginUpdate();
                try
                {
                    LimpiarCatalogoRepositorios();
                    foreach (var repo in repos) visibilidadRepos[repo.Nombre] = repo.Privado;
                    cboRepositorios.Items.AddRange(repos.Select(r => (object)r.Nombre).ToArray());
                    int indice = cboRepositorios.FindStringExact(anterior);
                    if (indice >= 0) cboRepositorios.SelectedIndex = indice;
                    else if (string.IsNullOrWhiteSpace(anterior) && cboRepositorios.Items.Count > 0) cboRepositorios.SelectedIndex = 0;
                    else cboRepositorios.Text = anterior;
                }
                finally { cboRepositorios.EndUpdate(); }
                lblEstado.Text = $"{repos.Count} repositorios cargados. Selecciona uno y pulsa Consultar.";
            }
            catch (OperationCanceledException) { lblEstado.Text = "Carga cancelada o tiempo de espera agotado."; }
            catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException or System.Text.Json.JsonException)
            { lblEstado.Text = "No se pudo cargar el catálogo: " + GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
            finally
            {
                operacion.Dispose(); operacion = null;
                BloquearFiltros(false);
                lista_SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        private void ConfigurarEstadoInferior()
        {
            // Solo en ejecución: conservar el diseñador y liberar ancho para el estado.
            layout.SuspendLayout();
            filaBotones.Controls.Remove(lblEstado);
            filaBotones.WrapContents = true;
            layout.RowCount = 5;
            layout.RowStyles[3].SizeType = SizeType.AutoSize;
            filaBotones.AutoSize = true;
            filaBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            lblEstado.AutoSize = false;
            lblEstado.AutoEllipsis = false;
            lblEstado.UseMnemonic = false;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Margin = new Padding(3, 4, 3, 3);
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(lblEstado, 0, 4);
            layout.ResumeLayout(true);

            lblEstado.TextChanged += (_, _) => AjustarAlturaEstado();
            lblEstado.SizeChanged += (_, _) => AjustarAlturaEstado();
            lblEstado.FontChanged += (_, _) => AjustarAlturaEstado();
            Shown += (_, _) => AjustarAlturaEstado();
            AjustarAlturaEstado();
        }

        private void AjustarAlturaEstado()
        {
            if (lblEstado.Width <= 0 || layout.RowStyles.Count < 5) return;
            var medida = TextRenderer.MeasureText(lblEstado.Text, lblEstado.Font,
                new Size(lblEstado.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            float altura = Math.Max(lblEstado.Font.Height, medida.Height) + lblEstado.Margin.Vertical + 4F * DeviceDpi / 96F;
            if (Math.Abs(layout.RowStyles[4].Height - altura) > 0.5F)
                layout.RowStyles[4].Height = altura;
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
            foreach (ComboBox combo in new[] { cboProveedor, cboEstado, cboRepositorios })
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
            ActualizarProveedorRepositorios();
            InvalidarSolicitudes();
            CargarTokenDeProveedor();
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            if (cboProveedor.SelectedIndex < 0 || cboEstado.SelectedIndex < 0) return;
            operacion = new CancellationTokenSource();
            InvalidarSolicitudes();
            BloquearFiltros(true);
            btnConsultar.Enabled = false;
            btnCancelar.Enabled = true;
            btnAbrir.Enabled = false;
            btnDetalles.Enabled = false;
            try
            {
                lblEstado.Text = "Consultando solicitudes...";
                var gitlab = cboProveedor.SelectedIndex == 1;
                DateTimeOffset? fechaVencimientoGitHub = null;
                string servidorConsultado = txtServidor.Text;
                string tokenConsultado = txtToken.Text;
                var datos = await ReviewRequestApi.ListarAsync(http, gitlab, servidorConsultado,
                    ProyectoActual, tokenConsultado, cboEstado.SelectedIndex == 0, operacion.Token,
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
                ColumnasAdaptables.Actualizar(lista, columnaRelleno: 1);
                lblEstado.Text = $"{solicitudes.Count} solicitudes encontradas (máximo 150).";
                // Solo GitLab conserva su almacén independiente. No guardar un PAT
                // de otro proveedor ni uno editado durante la consulta.
                if (gitlab && cboProveedor.SelectedIndex == 1 && chkRecordarToken.Checked &&
                    servidorConsultado == txtServidor.Text && tokenConsultado == txtToken.Text &&
                    !string.IsNullOrWhiteSpace(tokenConsultado))
                {
                    try
                    {
                        tokenStore.Guardar(true, servidorConsultado, tokenConsultado);
                        btnOlvidarToken.Enabled = true;
                    }
                    catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or
                        UnauthorizedAccessException or System.Security.Cryptography.CryptographicException or
                        System.Text.Json.JsonException or PlatformNotSupportedException)
                    {
                        FrmDialogoTematico.Mostrar(this, "La consulta funcionó, pero no se pudo guardar el token: " + ex.Message,
                            "Credenciales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                var avisoVencimiento = gitlab ? null :
                    recordatorioCaducidad.ObtenerAviso(fechaVencimientoGitHub, DateTimeOffset.UtcNow);
                if (avisoVencimiento != null && FrmDialogoTematico.Mostrar(this,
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
                    if (FrmDialogoTematico.Mostrar(this, TokenAuthDiagnostic.Mensaje(problema, proveedor),
                        "Revisar credencial", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        txtToken.Focus();
                        txtToken.SelectAll();
                    }
                }
                else FrmDialogoTematico.Mostrar(this, ex.Message, "Solicitudes de revisión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                operacion.Dispose(); operacion = null;
                BloquearFiltros(false);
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
                txtServidor.Text, ProyectoActual, solicitud.Numero, txtToken.Text, solicitud.Titulo);
            ReviewNavigation.Mostrar(this, detalle);
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if (operacion != null || lista.SelectedItems.Count == 0 || lista.SelectedItems[0].Tag is not int indice ||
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
                chkRecordarToken.Enabled = gitlab;
                chkRecordarToken.Visible = gitlab;
                lblPatPrincipal.Visible = !gitlab;
                btnOlvidarToken.Visible = gitlab;
                btnOlvidarToken.Enabled = false;
                if (!gitlab)
                {
                    txtToken.Text = ConfigGit.CargarTokenHabitual() ?? "";
                    lblEstado.Text = string.IsNullOrWhiteSpace(txtToken.Text)
                        ? "Guarda el PAT principal en Seguridad o introduce uno temporal."
                        : "PAT principal cargado. Los cambios aquí son temporales.";
                    return;
                }
                try
                {
                    var guardado = tokenStore.Cargar(true, txtServidor.Text);
                    if (!string.IsNullOrEmpty(guardado))
                    {
                        txtToken.Text = guardado;
                        chkRecordarToken.Checked = true;
                    }
                    btnOlvidarToken.Enabled = tokenStore.Existe(true, txtServidor.Text);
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
            if (operacion != null || cboProveedor.SelectedIndex != 1) return;
            if (FrmDialogoTematico.Mostrar(this, "¿Eliminar el token guardado para esta plataforma/servidor?",
                "Eliminar credencial", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                tokenStore.Eliminar(true, txtServidor.Text);
                txtToken.Clear();
                chkRecordarToken.Checked = false;
                btnOlvidarToken.Enabled = false;
                lblEstado.Text = "Token guardado eliminado de este PC.";
            }
            catch (Exception ex) when (ex is ArgumentException or System.IO.IOException or
                System.UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                FrmDialogoTematico.Mostrar(this, ex.Message, "Eliminar credencial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
