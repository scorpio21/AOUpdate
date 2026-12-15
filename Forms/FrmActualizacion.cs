using AOUpdate.Core;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmActualizacion : Form
    {
        private readonly string versionActual;
        private readonly bool oscuro;
        private GitHubReleaseInfo ultima;
        private GitHubReleaseAsset instalador;
        private CancellationTokenSource operacion;
        private AyudaEmergente ayuda;
        private bool credencialRechazada;
        private bool modoAviso;

        // Versión mostrada al pulsar «Omitir esta versión»; el aviso automático la guarda al cerrarse.
        internal string VersionOmitidaSolicitada { get; private set; } = "";

        public FrmActualizacion(string versionActual, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            this.versionActual = versionActual;
            oscuro = modoOscuro;
            lblVersion.Text = $"Versión instalada: v{versionActual}";
            AplicarTema();
            TemaControlesOscuro.Aplicar(this, oscuro);
            MostrarNotas(txtNotas.Text);
            ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnBuscar, "Consulta la última release publicada en GitHub.");
            ayuda.SetToolTip(btnInstalar, "Descarga y verifica el instalador antes de solicitar confirmación.");
            ayuda.SetToolTip(btnVerRelease, "Abre la release en GitHub.");
            ayuda.SetToolTip(btnCancelar, "Cancela la consulta o descarga en curso.");
            ayuda.SetToolTip(btnCerrar, "Cierra la ventana sin instalar.");
            ayuda.SetToolTip(btnOmitir, "No vuelve a avisar de esta versión al iniciar. Ayuda > Buscar actualizaciones la sigue mostrando.");
        }

        internal FrmActualizacion(string versionActual, bool modoOscuro, GitHubReleaseInfo release)
            : this(versionActual, modoOscuro)
        {
            modoAviso = true;
            PresentarRelease(release);
            Text = "AOUpdate · Nueva versión disponible";
            btnCerrar.Text = "Más tarde";
            CancelButton = btnCerrar;
            AcceptButton = btnCerrar;
            Shown += (_, _) => { ActiveControl = btnCerrar; btnCerrar.Focus(); };
            Ocupado(false);
        }

        private void PresentarRelease(GitHubReleaseInfo release)
        {
            ultima = release;
            instalador = null;
            var hayNueva = GitHubReleaseUpdate.EsPosterior(versionActual, ultima.Version);
            lblEstado.Text = hayNueva ? $"Nueva versión disponible: v{ultima.Version}" : $"Ya tienes la versión actual (última Release: v{ultima.Version}).";
            string notas = string.IsNullOrWhiteSpace(ultima.Notas) ? "La Release no contiene notas." : ultima.Notas;
            if (hayNueva)
            {
                instalador = GitHubReleaseUpdate.BuscarInstaladorSeguro(ultima);
                if (instalador != null && instalador.Id <= 0) instalador = null;
                if (instalador == null)
                    notas += "\n\nNo hay instalador .exe con identificador y digest SHA-256 válidos. Abre GitHub para instalar manualmente.";
            }
            // El aviso de credencial precede a las notas para que no quede oculto al desplazarse.
            if (credencialRechazada)
                notas = "**Aviso:** " + GitHubReleaseClient.AvisoCredencialRechazada + "\n\n" + notas;
            MostrarNotas(notas);
        }

        // Aviso automático: la consulta de inicio se repitió sin credencial tras un HTTP 401.
        internal void MostrarAvisoCredencialRechazada()
        {
            credencialRechazada = true;
            if (ultima != null) PresentarRelease(ultima);
        }

        private bool ConfirmarInstalacion(string titulo, string detalle, string accion)
        {
            // Diálogo breve, temático y con Cancelar como opción predeterminada.
            using var ventana = new Form
            {
                Text = titulo, Font = Font, Icon = Icon, StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.Font, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            var panel = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, Padding = new Padding(16), Dock = DockStyle.Fill };
            var mensaje = new Label { Text = detalle, AutoSize = true, MaximumSize = new Size(460, 0),
                UseMnemonic = false, Margin = new Padding(0, 0, 0, 16) };
            var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false };
            var cancelar = new Button { Name = "btnCancelar", Text = "Cancelar", DialogResult = DialogResult.No, Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            var aceptar = new Button { Name = "btnInstalar", Text = accion, DialogResult = DialogResult.Yes, Width = 130, Height = 32, FlatStyle = FlatStyle.Flat };
            botones.Controls.Add(cancelar); botones.Controls.Add(aceptar);
            panel.Controls.Add(mensaje, 0, 0); panel.Controls.Add(botones, 0, 1);
            ventana.Controls.Add(panel);
            ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;
            TemaConfiguracion.Aplicar(ventana, oscuro);
            TemaControlesOscuro.Aplicar(ventana, oscuro);
            IconosBotonesSecundarios.Aplicar(ventana, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmActualizacion));
            using var ayudaDialogo = new AyudaEmergente(oscuro);
            ayudaDialogo.SetToolTip(aceptar, "Autoriza únicamente el paso descrito en esta ventana.");
            ayudaDialogo.SetToolTip(cancelar, "Cancela este paso sin instalar la actualización.");
            ventana.Shown += (_, _) => { ventana.ActiveControl = cancelar; cancelar.Focus(); };
            return ventana.ShowDialog(this) == DialogResult.Yes;
        }

        private void AplicarTema()
        {
            var fondo = oscuro ? Color.FromArgb(30, 30, 32) : Color.FromArgb(248, 249, 251);
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(35, 45, 57);
            BackColor = fondo;
            ForeColor = texto;
            foreach (var label in new[] { lblTitulo, lblVersion, lblEstado }) label.ForeColor = texto;
            txtNotas.BackColor = oscuro ? Color.FromArgb(42, 42, 45) : Color.White;
            txtNotas.ForeColor = texto;
            foreach (Control c in panelBotones.Controls)
            {
                c.BackColor = oscuro ? Color.FromArgb(64, 64, 68) : Color.White;
                c.ForeColor = texto;
                if (c is Button b) { b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderColor = oscuro ? Color.Gray : Color.LightGray; }
            }
        }

        // Presentación segura del subconjunto Markdown admitido; nunca interpreta HTML.
        private void MostrarNotas(string markdown)
        {
            txtNotas.SuspendLayout();
            try
            {
                txtNotas.Clear();
                var normal = oscuro ? Color.FromArgb(237, 239, 244) : Color.FromArgb(38, 44, 55);
                var acento = oscuro ? Color.FromArgb(119, 186, 255) : Color.FromArgb(28, 96, 174);
                var fuente = txtNotas.Font;
                using var titulo = new Font(fuente.FontFamily, 13.5F, FontStyle.Bold);
                using var subtitulo = new Font(fuente.FontFamily, 11F, FontStyle.Bold);
                using var negrita = new Font(fuente, FontStyle.Bold);
                using var codigo = new Font(FontFamily.GenericMonospace, fuente.Size, FontStyle.Regular);
                txtNotas.SelectionColor = normal;
                foreach (var linea in ReleaseNotesMarkdown.Parse(markdown ?? ""))
                {
                    if (linea.IsBullet) Agregar("  •  ", fuente, acento);
                    foreach (var parte in linea.Parts)
                    {
                        var estilo = linea.HeadingLevel == 1 || linea.HeadingLevel == 2 ? titulo
                            : linea.HeadingLevel > 2 ? subtitulo : parte.Code ? codigo
                            : parte.Bold ? negrita : fuente;
                        var color = linea.HeadingLevel > 0 || parte.Code ? acento : normal;
                        Agregar(parte.Text, estilo, color);
                    }
                    Agregar("\n", fuente, normal);
                }
                txtNotas.SelectionStart = 0;
                txtNotas.SelectionLength = 0;
                txtNotas.ScrollToCaret();
            }
            finally { txtNotas.ResumeLayout(); }
        }

        private void Agregar(string texto, Font fuente, Color color)
        {
            txtNotas.SelectionStart = txtNotas.TextLength;
            txtNotas.SelectionLength = 0;
            txtNotas.SelectionFont = fuente;
            txtNotas.SelectionColor = color;
            txtNotas.AppendText(texto);
        }

        private void Ocupado(bool busy)
        {
            btnBuscar.Enabled = !busy;
            btnInstalar.Enabled = !busy && instalador != null;
            btnCerrar.Enabled = !busy;
            btnCancelar.Visible = busy;
            // Se oculta durante la descarga para dejar sitio a Cancelar.
            btnOmitir.Visible = modoAviso && !busy;
            barraProgreso.Visible = busy;
            barraProgreso.Style = ProgressBarStyle.Marquee;
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            operacion = new CancellationTokenSource();
            ultima = null;
            instalador = null;
            credencialRechazada = false;
            Ocupado(true);
            lblEstado.Text = "Consultando Releases...";
            try
            {
                var cfg = ConfigGit.Cargar();
                string token = cfg.ObtenerTokenHabitual() ?? "";
                var consulta = await GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(token, operacion.Token);
                credencialRechazada = consulta.CredencialRechazada;
                PresentarRelease(consulta.Release);
            }
            catch (OperationCanceledException) { lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex) { lblEstado.Text = "No se pudo comprobar la versión."; MostrarNotas(ex.Message); }
            finally { operacion.Dispose(); operacion = null; Ocupado(false); }
        }

        private async void btnInstalar_Click(object sender, EventArgs e)
        {
            if (operacion != null || instalador == null) return;
            if (!ConfirmarInstalacion("Instalar actualización",
                $"Se descargará AOUpdate v{ultima.Version} desde GitHub y se verificará su SHA-256.\n\nTras verificarlo, se solicitará autorización para ejecutar el instalador en modo silencioso y cerrar AOUpdate.",
                "Descargar")) return;
            string esperado = GitHubReleaseUpdate.ExtraerSha256(instalador.Sha256);
            if (esperado == null) { lblEstado.Text = "Instalador sin SHA-256 válido."; return; }
            string dir = Path.Combine(Path.GetTempPath(), "AOUpdate", "updates");
            Directory.CreateDirectory(dir);
            string destino = Path.Combine(dir, $"AOUpdate_v{ultima.Version}_setup.exe");
            operacion = new CancellationTokenSource();
            Ocupado(true);
            lblEstado.Text = "Descargando instalador verificado...";
            bool lanzado = false;
            try
            {
                string token = ConfigGit.Cargar().ObtenerTokenHabitual() ?? "";
                // HttpClientHandler elimina Authorization en redirecciones automáticas.
                // No se configura la credencial como cabecera predeterminada.
                using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true, UseCookies = false })
                    { Timeout = TimeSpan.FromMinutes(5) };
                using var limite = CancellationTokenSource.CreateLinkedTokenSource(operacion.Token);
                limite.CancelAfter(TimeSpan.FromMinutes(5));
                // Ante HTTP 401 se repite una sola vez sin credencial (Release pública).
                var envio = await GitHubReleaseClient.EnviarConRespaldoAnonimoAsync(http,
                    credencial => GitHubReleaseClient.CrearSolicitudInstalador(instalador, credencial), token, limite.Token);
                using var response = envio.Respuesta;
                GitHubReleaseClient.ValidarRespuestaInstalador(response);
                using var entrada = await response.Content.ReadAsStreamAsync(limite.Token);
                using (var salida = new FileStream(destino, FileMode.Create, FileAccess.Write, FileShare.None))
                    await entrada.CopyToAsync(salida, limite.Token);
                using var sha = SHA256.Create();
                string calculado;
                using (var archivo = File.OpenRead(destino))
                    calculado = Convert.ToHexString(await sha.ComputeHashAsync(archivo, limite.Token)).ToLowerInvariant();
                if (!string.Equals(calculado, esperado, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("La comprobación SHA-256 del instalador ha fallado. No se ejecutará.");
                if (!ConfirmarInstalacion("Confirmar instalación", "SHA-256 verificado. ¿Ejecutar el instalador y cerrar AOUpdate?", "Instalar"))
                { lblEstado.Text = "Instalación cancelada por el usuario."; return; }
                // Inno Setup. No se pasa el token ni argumentos de archivos del usuario.
                Process.Start(new ProcessStartInfo
                {
                    FileName = destino,
                    Arguments = "/SILENT /NORESTART /CLOSEAPPLICATIONS",
                    UseShellExecute = true
                });
                lanzado = true;
                operacion.Dispose();
                operacion = null;
                DialogResult = DialogResult.OK;
                Application.Exit();
            }
            catch (OperationCanceledException) { lblEstado.Text = operacion?.IsCancellationRequested == true ? "Descarga cancelada." : "Tiempo de descarga agotado."; }
            catch (Exception ex) { lblEstado.Text = "Actualización no instalada."; MostrarNotas(ex.Message); }
            finally
            {
                operacion?.Dispose(); operacion = null;
                if (!lanzado)
                {
                    try { if (File.Exists(destino)) File.Delete(destino); } catch { }
                    Ocupado(false);
                }
            }
        }

        private void btnVerRelease_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = ultima?.UrlWeb ?? GitHubReleaseUpdate.PaginaReleases, UseShellExecute = true });
        }
        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void btnOmitir_Click(object sender, EventArgs e)
        {
            VersionOmitidaSolicitada = ultima?.Version ?? "";
            Close();
        }
        private void FrmActualizacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion != null) { operacion.Cancel(); e.Cancel = true; }
        }
    }
}
