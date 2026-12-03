using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmConfiguracion : Form
    {
        private Configuracion config;

        public FrmConfiguracion(Configuracion configActual)
        {
            config = new Configuracion();
            config.RutaRepo = configActual.RutaRepo;
            config.Repositorios = new System.Collections.Generic.List<string>(configActual.Repositorios ?? new());
            config.RamaPorDefecto = configActual.RamaPorDefecto;
            config.ModoOscuro = configActual.ModoOscuro;
            config.IconosModernos = configActual.IconosModernos;
            config.LogsEnTiempoReal = configActual.LogsEnTiempoReal;
            config.AutoScroll = configActual.AutoScroll;
            config.ConfirmarDestructivos = configActual.ConfirmarDestructivos;
            config.Tema = configActual.Tema;

            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            CargarValores();
            AplicarTema(chkModoOscuro.Checked);
            chkModoOscuro.CheckedChanged += ChkModoOscuro_CheckedChanged;
            RefrescarEstadoContexto();
            RefrescarBitbucket();
            RefrescarMantenimiento();
            txtMantenimiento.TextChanged += (_, _) => { if (!string.IsNullOrWhiteSpace(txtMantenimiento.Text)) txtNombreMantenimiento.Clear(); };
            picBitbucket.Image = FrmGestorIconos.ImagenRecurso("IconoBitbucketVentana");
            Disposed += (_, _) => picBitbucket.Image?.Dispose();
            lstSecciones.SelectedIndex = 0;
            txtRutaRepo.TextChanged += (_, _) => ActualizarCambios();
            cmbRamaPorDefecto.TextChanged += (_, _) => ActualizarCambios();
            foreach (var opcion in new[] { chkModoOscuro, chkIconosModernos, chkLogsEnTiempoReal, chkAutoScroll, chkConfirmarDestructivos })
                opcion.CheckedChanged += (_, _) => ActualizarCambios();
        }

        // Estilos en tiempo de ejecución; todos los controles y su disposición
        // permanecen definidos por el diseñador en FrmConfiguracion.Designer.cs.
        private void ChkModoOscuro_CheckedChanged(object sender, EventArgs e)
        {
            AplicarTema(chkModoOscuro.Checked);
        }

        private void AplicarTema(bool oscuro)
        {
            TemaConfiguracion.Aplicar(this, oscuro);
            lstSecciones.Invalidate();
        }

        private void SeccionChanged(object sender, EventArgs e)
        {
            var secciones = new[] { grpRepositorio, grpApariencia, grpRegistro, grpSeguridad, grpIntegraciones, grpExplorador };
            for (int i = 0; i < secciones.Length; i++) secciones[i].Visible = i == lstSecciones.SelectedIndex;
            if (lstSecciones.SelectedIndex >= 0) secciones[lstSecciones.SelectedIndex].BringToFront();
        }

        private void DibujarSeccion(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            bool oscuro = lstSecciones.BackColor.GetBrightness() < 0.5f;
            bool altoContraste = SystemInformation.HighContrast;
            Color acento = altoContraste ? SystemColors.Highlight : oscuro ? Color.FromArgb(96, 174, 245) : Color.FromArgb(15, 108, 189);
            Color fondo = seleccionado ? (altoContraste ? SystemColors.Highlight : oscuro ? Color.FromArgb(44, 60, 77) : Color.FromArgb(225, 237, 250)) : lstSecciones.BackColor;
            using var pincel = new SolidBrush(lstSecciones.BackColor);
            e.Graphics.FillRectangle(pincel, e.Bounds);
            var fila = Rectangle.Inflate(e.Bounds, -4, -3);
            using var relleno = new SolidBrush(fondo);
            e.Graphics.FillRectangle(relleno, fila);
            if (seleccionado && !altoContraste)
            {
                using var marca = new SolidBrush(acento);
                e.Graphics.FillRectangle(marca, fila.X, fila.Y + 8, 3, Math.Max(1, fila.Height - 16));
            }
            Color texto = seleccionado && altoContraste ? SystemColors.HighlightText : lstSecciones.ForeColor;
            string[] simbolos = { "\uE8B7", "\uE790", "\uE9D9", "\uE72E", "\uE774", "\uE770" };
            using var iconFont = new Font("Segoe Fluent Icons", 15F);
            if (iconFont.Name != "Segoe Fluent Icons")
            {
                using var alternativa = new Font("Segoe MDL2 Assets", 15F);
                TextRenderer.DrawText(e.Graphics, simbolos[e.Index], alternativa, new Rectangle(fila.X + 12, fila.Y, 24, fila.Height), texto, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
            else TextRenderer.DrawText(e.Graphics, simbolos[e.Index], iconFont, new Rectangle(fila.X + 12, fila.Y, 24, fila.Height), texto, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            var area = new Rectangle(fila.X + 44, fila.Y, Math.Max(1, fila.Width - 48), fila.Height);
            TextRenderer.DrawText(e.Graphics, lstSecciones.Items[e.Index].ToString(), lstSecciones.Font, area, texto, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
        }

        private void ActualizarCambios()
        {
            bool cambios = txtRutaRepo.Text != (config.RutaRepo ?? "") || cmbRamaPorDefecto.Text != (config.RamaPorDefecto ?? "main") ||
                chkModoOscuro.Checked != config.ModoOscuro || chkIconosModernos.Checked != config.IconosModernos ||
                chkLogsEnTiempoReal.Checked != config.LogsEnTiempoReal || chkAutoScroll.Checked != config.AutoScroll ||
                chkConfirmarDestructivos.Checked != config.ConfirmarDestructivos;
            lblCambios.Text = cambios ? "Cambios de configuración pendientes" : "Sin cambios pendientes";
        }

        private readonly GitHubMaintenanceCredentialStore mantenimiento = new();

        private static string TokenHabitual(ConfigGit cfg) => cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null;

        private void RefrescarMantenimiento()
        {
            string habitual = TokenHabitual(ConfigGit.Cargar());
            txtNombreHabitual.Text = GitHubCredentialMetadataStore.Habitual().Cargar(habitual)?.Nombre ?? "";
            btnGuardarNombreHabitual.Enabled = !string.IsNullOrWhiteSpace(habitual);
            txtNombreHabitual.Enabled = btnGuardarNombreHabitual.Enabled;
            txtNombreMantenimiento.Clear();
            try
            {
                string separado = mantenimiento.Cargar();
                var datos = GitHubCredentialMetadataStore.Mantenimiento().Cargar(separado);
                txtNombreMantenimiento.Text = datos?.Nombre ?? "";
                lblMantenimientoEstado.Text = separado != null
                    ? GitHubCredentialMetadataStore.Identidad("Token separado", separado, datos) + " (sin verificar)."
                    : !string.IsNullOrWhiteSpace(habitual)
                        ? GitHubCredentialMetadataStore.Identidad("Token habitual", habitual, GitHubCredentialMetadataStore.Habitual().Cargar(habitual)) + " (sin verificar)."
                        : "Sin token guardado para mantenimiento.";
            }
            catch (Exception) { lblMantenimientoEstado.Text = "No se pudo leer el token separado. Sustitúyelo o quítalo expresamente."; }
        }
        private void GuardarNombreHabitual_Click(object sender, EventArgs e)
        {
            try
            {
                string token = TokenHabitual(ConfigGit.Cargar());
                if (string.IsNullOrWhiteSpace(token)) { lblMantenimientoEstado.Text = "No hay token habitual guardado."; return; }
                var almacen = GitHubCredentialMetadataStore.Habitual();
                almacen.Guardar(token, txtNombreHabitual.Text, almacen.Cargar(token)?.GuardadoUtc);
                RefrescarMantenimiento();
                MessageBox.Show(this, GitHubCredentialMetadataStore.Identidad("Token habitual", token, almacen.Cargar(token)), "Nombre guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException) { lblMantenimientoEstado.Text = "Nombre no válido: usa hasta 80 caracteres, nunca el secreto."; }
            catch (Exception) { lblMantenimientoEstado.Text = "No se pudo guardar el nombre del token habitual."; }
        }
        private void GuardarMantenimiento_Click(object sender, EventArgs e)
        {
            bool credencialGuardada = false;
            try
            {
                bool nuevo = !string.IsNullOrWhiteSpace(txtMantenimiento.Text);
                string token = nuevo ? GitHubMaintenanceCredentialStore.Validar(txtMantenimiento.Text) : mantenimiento.Cargar();
                if (string.IsNullOrWhiteSpace(token)) { lblMantenimientoEstado.Text = "Introduce un token separado antes de asignarle un nombre."; return; }
                var almacen = GitHubCredentialMetadataStore.Mantenimiento();
                string nombre = GitHubCredentialMetadataStore.ValidarNombre(txtNombreMantenimiento.Text, token);
                var fecha = almacen.Cargar(token)?.GuardadoUtc;
                if (nuevo)
                {
                    mantenimiento.Guardar(token);
                    credencialGuardada = true;
                    fecha = DateTimeOffset.UtcNow;
                    txtMantenimiento.Clear();
                }
                almacen.Guardar(token, nombre, fecha);
                RefrescarMantenimiento();
            }
            catch (ArgumentException) { lblMantenimientoEstado.Text = "Token o nombre no válido. No escribas el secreto en el nombre."; }
            catch (Exception) { lblMantenimientoEstado.Text = credencialGuardada ? "Token guardado; no se pudo guardar su nombre." : "No se pudo guardar el token o su nombre. Comprueba los permisos de escritura."; }
        }
        private void QuitarMantenimiento_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Quitar el token separado local? No se revoca en GitHub.", "Mantenimiento GitHub", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { mantenimiento.Eliminar(); txtMantenimiento.Clear(); }
            catch (Exception) { lblMantenimientoEstado.Text = "No se pudo quitar el token."; return; }
            try { GitHubCredentialMetadataStore.Mantenimiento().Eliminar(); RefrescarMantenimiento(); }
            catch (Exception) { RefrescarMantenimiento(); lblMantenimientoEstado.Text = "Token separado quitado; no se pudieron eliminar sus metadatos locales."; }
        }
        private async void ComprobarMantenimiento_Click(object sender, EventArgs e)
        {
            btnComprobarMantenimiento.Enabled = btnGuardarMantenimiento.Enabled = btnQuitarMantenimiento.Enabled = false;
            txtRepositorioMantenimiento.Enabled = txtMantenimiento.Enabled = txtNombreMantenimiento.Enabled = false;
            txtNombreHabitual.Enabled = btnGuardarNombreHabitual.Enabled = false;
            try
            {
                var cfg = ConfigGit.Cargar();
                string origen = "Token introducido (sin guardar)";
                string token = txtMantenimiento.Text;
                if (string.IsNullOrWhiteSpace(token))
                {
                    origen = "Token separado";
                    token = mantenimiento.ResolverConAlternativa(() => { origen = "Token habitual"; return cfg.RecordarToken ? ConfigGit.Descifrar(cfg.TokenCifrado, cfg.Salt) : null; });
                }
                if (string.IsNullOrWhiteSpace(token)) { lblMantenimientoEstado.Text = "No hay token disponible para comprobar."; return; }
                using var handler = new System.Net.Http.HttpClientHandler { AllowAutoRedirect = false };
                using var cliente = new System.Net.Http.HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
                string repositorio = txtRepositorioMantenimiento.Text.Trim();
                if (repositorio.Length > 0)
                {
                    try { repositorio = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repositorio); }
                    catch (ArgumentException) { lblMantenimientoEstado.Text = "Introduce propietario/repositorio de GitHub."; return; }
                }
                var resultado = await GitHubMaintenanceCredentialStore.ComprobarAsync(cliente, token);
                if (IsDisposed) return;
                var datos = origen == "Token habitual" ? GitHubCredentialMetadataStore.Habitual().Cargar(token.Trim()) :
                    origen == "Token separado" ? GitHubCredentialMetadataStore.Mantenimiento().Cargar(token.Trim()) : null;
                string identidad = GitHubCredentialMetadataStore.Identidad(origen, token.Trim(), datos);
                lblMantenimientoEstado.Text = identidad + "\n" + resultado;
                if (repositorio.Length > 0 && resultado.StartsWith("Credencial aceptada", StringComparison.Ordinal))
                {
                    var permisos = await GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, token, repositorio);
                    if (IsDisposed) return;
                    lblMantenimientoEstado.Text = identidad + "\nConsulta del repositorio completada. Permisos de escritura no verificados.";
                    MessageBox.Show(this, identidad + "\n\n" + string.Join("\n\n", permisos.Select(p => p.Area + ": " + p.Diagnostico + "\nLectura: " + p.PermisoLectura + "\nEscritura: " + p.PermisoEscritura)),
                        "Permisos de mantenimiento (solo lectura)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception) { if (!IsDisposed) lblMantenimientoEstado.Text = "No se pudo comprobar la credencial. Revisa el token y la conexión."; }
            finally { if (!IsDisposed) { btnComprobarMantenimiento.Enabled = btnGuardarMantenimiento.Enabled = btnQuitarMantenimiento.Enabled = true; txtRepositorioMantenimiento.Enabled = txtMantenimiento.Enabled = txtNombreMantenimiento.Enabled = true; txtNombreHabitual.Enabled = btnGuardarNombreHabitual.Enabled = !string.IsNullOrWhiteSpace(TokenHabitual(ConfigGit.Cargar())); } }
        }

        private void RefrescarBitbucket()
        {
            try { lblBitbucketEstado.Text = new BitbucketCredentialStore().Cargar() != null ? "Estado: credenciales guardadas (sin verificar)" : "Estado: no configurado"; }
            catch (Exception) { lblBitbucketEstado.Text = "Estado: no se pudo leer la configuración"; }
        }

        private void BtnBitbucket_Click(object sender, EventArgs e)
        {
            using var dialogo = new FrmBitbucketConfiguracion(chkModoOscuro.Checked);
            dialogo.ShowDialog(this);
            RefrescarBitbucket();
        }

        private void RefrescarEstadoContexto()
        {
            try
            {
                bool activo = WindowsContextMenuService.EstaActivado();
                lblExplorador.Text = activo ? "Menú contextual: activado para este usuario" :
                    "Menú contextual: desactivado";
                btnActivarContexto.Enabled = !activo;
                btnDesactivarContexto.Enabled = activo;
            }
            catch (Exception ex)
            {
                lblExplorador.Text = "No se pudo consultar el menú contextual";
                btnActivarContexto.Enabled = btnDesactivarContexto.Enabled = false;
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void BtnActivarContexto_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this,
                "Añadir 'Abrir con AOUpdate' al menú contextual de las carpetas de Windows para este usuario?",
                "Integración con Windows", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                WindowsContextMenuService.Activar(Application.ExecutablePath);
                MessageBox.Show(this, "Integración activada. En Windows 11 puede aparecer en 'Mostrar más opciones'.",
                    "AOUpdate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo activar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefrescarEstadoContexto();
        }

        private void BtnDesactivarContexto_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Quitar 'Abrir con AOUpdate' del menú contextual de Windows?",
                "Integración con Windows", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try { WindowsContextMenuService.Desactivar(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo desactivar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefrescarEstadoContexto();
        }

        public Configuracion ObtenerConfiguracion() => config;

        private void CargarValores()
        {
            txtRutaRepo.Text = config.RutaRepo ?? "";
            cmbRamaPorDefecto.Text = config.RamaPorDefecto ?? "main";
            chkModoOscuro.Checked = config.ModoOscuro;
            chkIconosModernos.Checked = config.IconosModernos;
            chkLogsEnTiempoReal.Checked = config.LogsEnTiempoReal;
            chkAutoScroll.Checked = config.AutoScroll;
            chkConfirmarDestructivos.Checked = config.ConfirmarDestructivos;
        }

        private void BtnExaminar_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Selecciona la carpeta del repositorio Git";
                fbd.ShowNewFolderButton = false;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtRutaRepo.Text = fbd.SelectedPath;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                config.RutaRepo = txtRutaRepo.Text;
                config.RamaPorDefecto = cmbRamaPorDefecto.Text ?? "main";
                config.ModoOscuro = chkModoOscuro.Checked;
                config.IconosModernos = chkIconosModernos.Checked;
                config.LogsEnTiempoReal = chkLogsEnTiempoReal.Checked;
                config.AutoScroll = chkAutoScroll.Checked;
                config.ConfirmarDestructivos = chkConfirmarDestructivos.Checked;
                config.Tema = chkModoOscuro.Checked ? "oscuro" : "claro";
            }
            base.OnFormClosing(e);
        }
    }
}
