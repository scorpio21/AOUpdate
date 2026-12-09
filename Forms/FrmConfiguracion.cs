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
            btnGuardarNombreHabitual.Text = "Gestionar token";
            lblNombreHabitual.Text = "Nombre token principal:";
            lblNombreMantenimiento.Text = "Nombre token respaldo:";
            lblMantenimiento.Text = "Token de respaldo (opcional, solo diagnóstico)";
            btnComprobarMantenimiento.Text = "Comprobar respaldo";
            ayudaCredenciales.SetToolTip(btnGuardarNombreHabitual, "Gestiona el PAT principal para las operaciones de GitHub. El respaldo no se utiliza automáticamente.");
            ayudaCredenciales.SetToolTip(txtNombreHabitual, "Nombre local del PAT principal. No introduzcas aquí el secreto.");
            ayudaCredenciales.SetToolTip(txtNombreMantenimiento, "Nombre local del PAT de respaldo. No introduzcas aquí el secreto.");
            ayudaCredenciales.SetToolTip(btnGuardarMantenimiento, "Guarda el respaldo cifrado o modifica su alias. No cambia la credencial principal.");
            ayudaCredenciales.SetToolTip(btnComprobarMantenimiento, "Comprueba únicamente el respaldo; no acredita escritura ni cambia la credencial principal.");
            ayudaCredenciales.SetToolTip(btnQuitarMantenimiento, "Quita el respaldo local previa confirmación. No revoca el PAT en GitHub ni cambia el principal.");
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

        private static string TokenHabitual(ConfigGit cfg) => cfg.ObtenerTokenHabitual();

        private void RefrescarMantenimiento()
        {
            string habitual = TokenHabitual(ConfigGit.Cargar());
            txtNombreHabitual.Text = GitHubCredentialMetadataStore.Habitual().Cargar(habitual)?.Nombre ?? "";
            btnGuardarNombreHabitual.Enabled = true;
            txtNombreHabitual.Enabled = btnGuardarNombreHabitual.Enabled;
            txtNombreMantenimiento.Clear();
            try
            {
                string separado = mantenimiento.Cargar();
                var datos = GitHubCredentialMetadataStore.Mantenimiento().Cargar(separado);
                txtNombreMantenimiento.Text = datos?.Nombre ?? "";
                lblMantenimientoEstado.Text = (string.IsNullOrWhiteSpace(habitual)
                    ? "Principal no configurado." : "Principal activo para las operaciones de GitHub.") + "\n" +
                    (separado != null ? GitHubCredentialMetadataStore.Identidad("Respaldo", separado, datos) + " (solo diagnóstico)."
                        : "Sin respaldo guardado.");
            }
            catch (Exception) { lblMantenimientoEstado.Text = "No se pudo leer el respaldo. No afecta al PAT principal; sustitúyelo o quítalo expresamente."; }
        }
        private void GuardarNombreHabitual_Click(object sender, EventArgs e)
        {
            string actual = ConfigGit.CargarTokenHabitual();
            using var dialogo = new Form { Text = "GitHub — Token principal", StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.Font, ClientSize = new Size(530, 265), Font = Font, Icon = Icon };
            var info = new Label { Location = new Point(16, 12), Size = new Size(498, 65), Text =
                string.IsNullOrWhiteSpace(actual) ? "No hay token principal guardado." :
                GitHubCredentialMetadataStore.Identidad("Principal", actual, GitHubCredentialMetadataStore.Habitual().Cargar(actual)) +
                "\nHuella SHA-256: " + GitHubCredentialMetadataStore.HuellaDiagnostica(actual) };
            var lblNombre = new Label { Location = new Point(16, 79), Size = new Size(498, 22), Text = "Nombre local (no verificado por GitHub)" };
            var nombre = new TextBox { Location = new Point(16, 102), Width = 498, MaxLength = 80, Text = txtNombreHabitual.Text };
            var lblToken = new Label { Location = new Point(16, 133), Size = new Size(498, 22), Text = "Nuevo PAT (vacío para conservar el actual)" };
            var secreto = new TextBox { Location = new Point(16, 156), Width = 498, MaxLength = 4096, UseSystemPasswordChar = true };
            var guardar = new Button { Location = new Point(264, 220), Size = new Size(120, 32), Text = "Guardar" };
            var cancelar = new Button { Location = new Point(394, 220), Size = new Size(120, 32), Text = "Cancelar", DialogResult = DialogResult.Cancel };
            var comprobar = new Button { Location = new Point(16, 220), Size = new Size(120, 32), Text = "Comprobar" };
            var escritura = new Button { Location = new Point(146, 220), Size = new Size(108, 32), Text = "Probar ambos" };
            dialogo.Controls.AddRange(new Control[] { info, lblNombre, nombre, lblToken, secreto, guardar, cancelar, comprobar, escritura });
            dialogo.CancelButton = cancelar;
            TemaConfiguracion.Aplicar(dialogo, chkModoOscuro.Checked);
            TemaControlesOscuro.Aplicar(dialogo, chkModoOscuro.Checked);
            using var ayuda = new AyudaEmergente(chkModoOscuro.Checked);
            ayuda.SetToolTip(guardar, "Guarda el PAT principal cifrado con DPAPI y su nombre. No modifica el token de mantenimiento.");
            ayuda.SetToolTip(comprobar, "Comprueba la cuenta y el acceso de lectura al repositorio indicado en Seguridad. No acredita permiso de escritura.");
            ayuda.SetToolTip(cancelar, "Cierra sin guardar cambios.");
            ayuda.SetToolTip(escritura, "Prueba los dos PAT guardados por separado en scorpio21/pruebas. Crea y elimina etiquetas temporales previa confirmación.");
            escritura.Click += async (_, _) =>
            {
                if (!txtRepositorioMantenimiento.Text.Trim().Equals("scorpio21/pruebas", StringComparison.OrdinalIgnoreCase))
                { MostrarResultadoCredencial(dialogo, "Prueba de escritura", "Indica scorpio21/pruebas en Seguridad antes de ejecutar la prueba."); return; }
                if (MostrarResultadoCredencial(dialogo, "Confirmar prueba de escritura", "Se creará y eliminará una etiqueta temporal por cada PAT guardado en scorpio21/pruebas. Si falla la eliminación se indicará su nombre. No se guardará ni cambiará ningún PAT.", true) != DialogResult.OK) return;
                escritura.Enabled = comprobar.Enabled = guardar.Enabled = cancelar.Enabled = nombre.Enabled = secreto.Enabled = false;
                dialogo.ControlBox = false;
                try
                {
                    using var handler = new System.Net.Http.HttpClientHandler { AllowAutoRedirect = false };
                    using var cliente = new System.Net.Http.HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
                    var api = new GitHubRepositoryLabels(cliente);
                    async System.Threading.Tasks.Task<string> Probar(string origen, Func<string> cargar)
                    {
                        try
                        {
                            string pat = cargar();
                            if (string.IsNullOrWhiteSpace(pat)) return origen + ": sin PAT guardado.";
                            return origen + " (" + GitHubCredentialMetadataStore.HuellaDiagnostica(pat) + "): " +
                                await api.ProbarEscrituraAsync("scorpio21/pruebas", pat);
                        }
                        catch (Exception) { return origen + ": no se pudo comprobar el PAT."; }
                    }
                    string principal = await Probar("Principal", () => actual);
                    string separado = await Probar("Mantenimiento separado", () => mantenimiento.Cargar());
                    if (!dialogo.IsDisposed) MostrarResultadoCredencial(dialogo, "Prueba de escritura GitHub", principal + "\n\n" + separado);
                }
                finally { if (!dialogo.IsDisposed) { escritura.Enabled = comprobar.Enabled = guardar.Enabled = cancelar.Enabled = nombre.Enabled = secreto.Enabled = true; dialogo.ControlBox = true; } }
            };
            secreto.TextChanged += (_, _) => { if (!string.IsNullOrWhiteSpace(secreto.Text)) nombre.Clear(); };
            guardar.Click += (_, _) =>
            {
                try
                {
                    string token = string.IsNullOrWhiteSpace(secreto.Text) ? actual : secreto.Text;
                    if (string.IsNullOrWhiteSpace(token)) { MessageBox.Show(dialogo, "Introduce un PAT de GitHub."); return; }
                    ConfigGit.GuardarTokenHabitual(token, nombre.Text);
                    dialogo.DialogResult = DialogResult.OK;
                }
                catch (Exception) { MessageBox.Show(dialogo, "No se pudo confirmar el guardado del PAT o su nombre. Comprueba los datos y vuelve a abrir Configuración para verificar el estado.", "GitHub", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
            comprobar.Click += async (_, _) =>
            {
                escritura.Enabled = comprobar.Enabled = guardar.Enabled = cancelar.Enabled = nombre.Enabled = secreto.Enabled = false;
                dialogo.ControlBox = false;
                try
                {
                    string token = GitHubMaintenanceCredentialStore.Validar(string.IsNullOrWhiteSpace(secreto.Text) ? actual : secreto.Text);
                    using var handler = new System.Net.Http.HttpClientHandler { AllowAutoRedirect = false };
                    using var cliente = new System.Net.Http.HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
                    string repo = txtRepositorioMantenimiento.Text.Trim();
                    string resultado = await GitHubMaintenanceCredentialStore.ComprobarAsync(cliente, token);
                    if (repo.Length > 0 && resultado.StartsWith("Credencial aceptada", StringComparison.Ordinal))
                    {
                        resultado = await new GitHubRepositoryLabels(cliente).DiagnosticarCredencialAsync(repo, token);
                        var permisos = await GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, token, repo);
                        resultado += "\n\nMantenimiento (solo lectura):\n" + string.Join("\n", permisos.Select(p => p.Area + ": " + p.Diagnostico + " " + p.PermisoEscritura));
                    }
                    if (!dialogo.IsDisposed) MostrarResultadoCredencial(dialogo, "Comprobación de solo lectura", GitErrorDiagnostic.OcultarCredenciales(resultado, token) + "\nHuella SHA-256: " + GitHubCredentialMetadataStore.HuellaDiagnostica(token));
                }
                catch (Exception) { if (!dialogo.IsDisposed) MessageBox.Show(dialogo, "No se pudo comprobar el PAT o el repositorio."); }
                finally { if (!dialogo.IsDisposed) { escritura.Enabled = comprobar.Enabled = guardar.Enabled = cancelar.Enabled = nombre.Enabled = secreto.Enabled = true; dialogo.ControlBox = true; } }
            };
            dialogo.FormClosing += (_, e2) => { if (!comprobar.Enabled) e2.Cancel = true; };
            MostrarModalCredencial(dialogo, this);
            secreto.Clear();
            RefrescarMantenimiento();
        }
        // Mantiene la relación modal y oculta visualmente el propietario sin cerrar
        // ni perder los valores pendientes. No oculta la ventana principal de AOUpdate.
        private static DialogResult MostrarModalCredencial(Form ventana, Form propietario)
        {
            double opacidad = propietario.Opacity;
            try
            {
                propietario.Opacity = 0;
                return ventana.ShowDialog(propietario);
            }
            finally
            {
                if (!propietario.IsDisposed) propietario.Opacity = opacidad;
            }
        }

        private DialogResult MostrarResultadoCredencial(Form propietario, string titulo, string texto, bool confirmar = false)
        {
            int ancho = 528;
            int alturaTexto = TextRenderer.MeasureText(texto, Font, new Size(ancho - 24, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            int altura = Math.Clamp(alturaTexto + 28, 72, 254);
            using var ventana = new Form { Text = titulo, StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.Font, ClientSize = new Size(560, altura + 76), Font = Font, Icon = Icon };
            var detalle = new TextBox { Location = new Point(16, 16), Size = new Size(ancho, altura), Multiline = true,
                ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = texto, TabStop = false };
            var aceptar = new Button { Location = new Point(424, altura + 30), Size = new Size(120, 32), Text = confirmar ? "Ejecutar" : "Aceptar", DialogResult = DialogResult.OK };
            ventana.Controls.AddRange(new Control[] { detalle, aceptar });
            Button foco = aceptar;
            if (confirmar)
            {
                var cancelar = new Button { Location = new Point(294, altura + 30), Size = new Size(120, 32), Text = "Cancelar", DialogResult = DialogResult.Cancel };
                ventana.Controls.Add(cancelar);
                ventana.CancelButton = cancelar;
                foco = cancelar; // No iniciar escritura por un Enter accidental.
            }
            else ventana.CancelButton = aceptar;
            ventana.AcceptButton = foco;
            TemaConfiguracion.Aplicar(ventana, chkModoOscuro.Checked);
            TemaControlesOscuro.Aplicar(ventana, chkModoOscuro.Checked);
            ventana.Shown += (_, _) => { detalle.Select(0, 0); ventana.ActiveControl = foco; foco.Focus(); };
            return MostrarModalCredencial(ventana, propietario);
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
                string origen = "Respaldo introducido (sin guardar)";
                string token = txtMantenimiento.Text;
                if (string.IsNullOrWhiteSpace(token))
                {
                    origen = "Respaldo guardado";
                    token = mantenimiento.Cargar();
                }
                if (string.IsNullOrWhiteSpace(token)) { lblMantenimientoEstado.Text = "Sin respaldo. Comprueba el principal en Gestionar token."; return; }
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
                var datos = origen == "Respaldo guardado" ? GitHubCredentialMetadataStore.Mantenimiento().Cargar(token.Trim()) : null;
                string identidad = GitHubCredentialMetadataStore.Identidad(origen, token.Trim(), datos);
                lblMantenimientoEstado.Text = identidad + "\n" + resultado;
                if (repositorio.Length > 0 && resultado.StartsWith("Credencial aceptada", StringComparison.Ordinal))
                {
                    var permisos = await GitHubMaintenanceRepositoryCheck.ConsultarAsync(cliente, token, repositorio);
                    if (IsDisposed) return;
                    lblMantenimientoEstado.Text = identidad + "\nConsulta del repositorio completada. Permisos de escritura no verificados.";
                    MostrarResultadoCredencial(this, "Permisos del respaldo (solo lectura)", identidad + "\n\n" + string.Join("\n\n", permisos.Select(p => p.Area + ": " + p.Diagnostico + "\nLectura: " + p.PermisoLectura + "\nEscritura: " + p.PermisoEscritura)));
                }
            }
            catch (Exception) { if (!IsDisposed) lblMantenimientoEstado.Text = "No se pudo comprobar la credencial. Revisa el token y la conexión."; }
            finally { if (!IsDisposed) { btnComprobarMantenimiento.Enabled = btnGuardarMantenimiento.Enabled = btnQuitarMantenimiento.Enabled = true; txtRepositorioMantenimiento.Enabled = txtMantenimiento.Enabled = txtNombreMantenimiento.Enabled = true; txtNombreHabitual.Enabled = btnGuardarNombreHabitual.Enabled = true; } }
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
