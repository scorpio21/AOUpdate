using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmPublicarProyecto : Form
    {
        private CancellationTokenSource inspeccion;
        private bool usoReal;
        private bool temaOscuro;
        private readonly System.Collections.Generic.HashSet<Button> completados = new();

        private Button[] BotonesPaso() => new[] { btnInspeccionar, btnInicializar, btnGuardarGitignore, btnPrimerCommit, btnRemoto, btnPublicar, btnPlantilla, btnExaminar, btnCerrar };

        private void ActualizarAspecto()
        {
            if (!usoReal || IsDisposed || Disposing) return;
            foreach (var boton in BotonesPaso())
            {
                bool hecho = completados.Contains(boton);
                boton.BackColor = hecho ? (temaOscuro ? Color.FromArgb(28, 76, 49) : Color.FromArgb(220, 243, 225))
                    : boton.Enabled ? (temaOscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243))
                    : (temaOscuro ? Color.FromArgb(43, 45, 49) : Color.FromArgb(235, 235, 235));
                boton.FlatAppearance.BorderColor = hecho ? Color.SeaGreen : boton.Enabled ? ForeColor : Color.Gray;
                boton.ForeColor = ForeColor;
                boton.Invalidate();
            }
        }

        private void PintarBotonInactivo(object sender, PaintEventArgs e)
        {
            if (!usoReal || sender is not Button boton || boton.Enabled) return;
            bool hecho = completados.Contains(boton);
            var color = hecho ? (temaOscuro ? Color.FromArgb(167, 230, 185) : Color.FromArgb(25, 100, 48))
                : (temaOscuro ? Color.FromArgb(157, 161, 168) : Color.FromArgb(105, 105, 105));
            var area = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            using var fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, area);
            TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, area, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void Actividad(bool activa)
        {
            if (IsDisposed || Disposing) return;
            progreso.Visible = activa;
            progreso.Style = activa ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            UseWaitCursor = activa;
            ActualizarAspecto();
        }
        public FrmPublicarProyecto() { InitializeComponent(); IconosPersonalizadosVentana.Registrar(this); }
        // usarCarpeta: la carpeta viene elegida por el usuario (p. ej. al añadir una sin Git) y tiene prioridad sobre la recordada.
        public FrmPublicarProyecto(string carpeta, bool oscuro, bool usarCarpeta = false) : this()
        {
            Icon = IconosAplicacion.PublicarProyecto;
            usoReal = true;
            temaOscuro = oscuro;
            cboPlantilla.SelectedIndex = 0;
            BackColor = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            // Con el tema ya aplicado: el aviso copia ForeColor al fijar la carpeta y, si se hacía antes,
            // se quedaba con el color por defecto (negro) sobre el fondo oscuro.
            txtCarpeta.Text = usarCarpeta && Directory.Exists(carpeta) ? carpeta : PublicacionProyectoGit.RecuperarCarpeta(carpeta);
            txtCarpeta_TextChanged(this, EventArgs.Empty);
            foreach (var texto in new[] { txtCarpeta, txtResultado, txtRama, txtGitignore })
            {
                texto.BackColor = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
                texto.ForeColor = ForeColor;
            }
            cboPlantilla.BackColor = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            cboPlantilla.ForeColor = ForeColor;
            // El desplegable nativo ignora BackColor y sale blanco en oscuro: dibujo oscuro (en claro, sin cambios).
            if (oscuro) TemaControlesOscuro.AplicarComboOscuro(cboPlantilla);
            foreach (var boton in new[] { btnExaminar, btnInspeccionar, btnCerrar, btnInicializar, btnPlantilla, btnGuardarGitignore, btnPrimerCommit, btnRemoto, btnPublicar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                boton.ForeColor = ForeColor;
                boton.Paint += PintarBotonInactivo;
                boton.EnabledChanged += (_, _) => ActualizarAspecto();
            }
            ActualizarAspecto();
            TemaControlesOscuro.AplicarBarraTitulo(this, oscuro);
            // Los cuatro cuadros de texto: marco fino y barras oscuras en oscuro; sin cambios en claro.
            foreach (var cuadro in new[] { txtCarpeta, txtResultado, txtRama, txtGitignore })
                TemaControlesOscuro.AplicarBordeTexto(cuadro, oscuro);
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog { Description = "Selecciona la carpeta del proyecto", SelectedPath = txtCarpeta.Text };
            if (dialogo.ShowDialog(this) == DialogResult.OK) { txtCarpeta.Text = dialogo.SelectedPath; btnInspeccionar_Click(this, EventArgs.Empty); }
        }

        private void txtCarpeta_TextChanged(object sender, EventArgs e)
        {
            if (!usoReal) return;
            completados.Clear();
            lblAviso.ForeColor = ForeColor;
            txtResultado.Clear();
            txtGitignore.Clear();
            BloquearPasos();
            btnInspeccionar.Enabled = Directory.Exists(txtCarpeta.Text);
            lblAviso.Text = btnInspeccionar.Enabled ? "2. Inspeccionar el proyecto." : "1. Selecciona una carpeta.";
            btnPrimerCommit.Enabled = false;
            btnRemoto.Enabled = false;
            btnInicializar.Enabled = false;
            btnGuardarGitignore.Enabled = false;
            ActualizarAspecto();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (usoReal && Directory.Exists(txtCarpeta.Text)) btnInspeccionar_Click(this, EventArgs.Empty);
        }

        private void BloquearPasos()
        {
            btnInicializar.Enabled = btnGuardarGitignore.Enabled = btnPrimerCommit.Enabled = btnRemoto.Enabled = btnPublicar.Enabled = false;
            txtRama.Enabled = cboPlantilla.Enabled = btnPlantilla.Enabled = txtGitignore.Enabled = false;
        }

        private async void btnInspeccionar_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            inspeccion = fuente;
            Actividad(true);
            btnInspeccionar.Enabled = false; btnExaminar.Enabled = false; txtCarpeta.Enabled = false;
            btnPrimerCommit.Enabled = false;
            btnRemoto.Enabled = false;
            btnInicializar.Enabled = false; btnGuardarGitignore.Enabled = false;
            BloquearPasos();
            completados.Clear();
            lblAviso.ForeColor = ForeColor;
            ActualizarAspecto();
            lblAviso.Text = "2. Inspeccionando...";
            txtResultado.Text = "Inspeccionando carpeta...";
            try
            {
                var r = await ProyectoLocalGit.InspeccionarAsync(txtCarpeta.Text, fuente.Token);
                if (IsDisposed || Disposing) return;
                bool git = r.Tipo == ProyectoLocalGit.Estado.Repositorio;
                if (git || r.Tipo == ProyectoLocalGit.Estado.SinGit) PublicacionProyectoGit.RecordarCarpeta(r.Carpeta);
                bool activa = git && r.Rama != "HEAD separado" && !string.IsNullOrWhiteSpace(r.Rama);
                bool ignore = File.Exists(Path.Combine(r.Carpeta, ".gitignore"));
                bool commit = false, origin = false, publicado = false;
                string detalle = "";
                if (git && activa)
                {
                    var head = await GitProcessRunner.RunAsync(r.Carpeta, fuente.Token, "rev-parse", "--verify", "--quiet", "HEAD");
                    if (head.ExitCode != 0 && head.ExitCode != 1) throw new InvalidOperationException("No se pudo comprobar HEAD.");
                    commit = head.ExitCode == 0;
                    if (r.Remotos.Trim() == "origin")
                    {
                        try
                        {
                            await PublicacionProyectoGit.OriginAsync(r.Carpeta, fuente.Token);
                            origin = true;
                            if (commit)
                            {
                                var refs = await PublicacionProyectoGit.GitAsync(r.Carpeta, fuente.Token, "ls-remote", "--refs", "origin");
                                publicado = PublicacionProyectoGit.Coincide(refs, r.Rama, head.Output.Trim());
                                detalle = publicado ? "Publicado y verificado en GitHub." : refs.Length == 0 ? "Remoto vacío." : "Remoto no vacío: no se permite el primer push.";
                                if (refs.Length != 0 && !publicado) origin = false;
                            }
                        }
                        catch (InvalidOperationException ex) { detalle = "Remoto pendiente de verificar: " + GitErrorDiagnostic.OcultarCredenciales(ex.Message); }
                    }
                }
                if (IsDisposed || Disposing) return;
                var pasos = PublicacionProyectoGit.Pasos(r.Tipo, activa, ignore, commit, string.IsNullOrWhiteSpace(r.Remotos), origin, publicado);
                btnInicializar.Enabled = txtRama.Enabled = pasos.Inicializar;
                btnGuardarGitignore.Enabled = cboPlantilla.Enabled = btnPlantilla.Enabled = txtGitignore.Enabled = pasos.Gitignore;
                btnPrimerCommit.Enabled = pasos.PrimerCommit;
                btnRemoto.Enabled = pasos.Remoto;
                btnPublicar.Enabled = pasos.Publicar;
                if (pasos.Gitignore && (txtGitignore.TextLength == 0 || txtGitignore.Text == ".gitignore existente: se conserva sin modificar.") && cboPlantilla.SelectedItem != null)
                    txtGitignore.Text = PreparacionProyectoGit.Plantilla(cboPlantilla.SelectedItem.ToString()).Replace("\n", Environment.NewLine);
                if (ignore) { txtGitignore.Clear(); txtGitignore.Text = ".gitignore existente: se conserva sin modificar."; }
                if (git || r.Tipo == ProyectoLocalGit.Estado.SinGit) completados.Add(btnInspeccionar);
                if (git) completados.Add(btnInicializar);
                if (git && ignore) completados.Add(btnGuardarGitignore);
                if (commit) completados.Add(btnPrimerCommit);
                if (origin || publicado) completados.Add(btnRemoto);
                if (publicado) completados.Add(btnPublicar);
                lblAviso.Text = publicado ? "Proyecto publicado correctamente en GitHub." : "Siguiente: " + pasos.Siguiente;
                lblAviso.ForeColor = publicado ? (temaOscuro ? Color.LightGreen : Color.DarkGreen) : ForeColor;
                ActualizarAspecto();
                txtResultado.Text = $"Carpeta: {r.Carpeta}\r\nEstado: {r.Detalle}\r\nRaíz Git: {Valor(r.Raiz)}\r\nRama: {Valor(r.Rama)}\r\nRemotos: {Valor(r.Remotos)}\r\n3. Git: {(git ? "completado" : "pendiente")}\r\n4. .gitignore: {(ignore ? "existente" : "pendiente")}\r\n5. Commit: {(commit ? "existente" : "pendiente")}\r\n6. Remoto: {(string.IsNullOrWhiteSpace(r.Remotos) ? "pendiente" : "configurado")}\r\n7. {detalle}";
            }
            catch (OperationCanceledException) { if (!IsDisposed && !Disposing) { lblAviso.Text = "2. Repite la inspección."; txtResultado.Text = "Inspección cancelada o tiempo agotado. Pulsa 2. Inspeccionar para reintentar."; } }
            catch (Exception ex) { if (!IsDisposed && !Disposing) { lblAviso.Text = "2. Revisa la carpeta y repite la inspección."; txtResultado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message); } }
            finally
            {
                inspeccion = null;
                Actividad(false);
                if (!IsDisposed && !Disposing) { btnInspeccionar.Enabled = Directory.Exists(txtCarpeta.Text); btnExaminar.Enabled = true; txtCarpeta.Enabled = true; }
            }
        }

        private void btnPlantilla_Click(object sender, EventArgs e)
        {
            if (!usoReal || cboPlantilla.SelectedItem == null) return;
            if (txtGitignore.TextLength > 0 && FrmDialogoTematico.Mostrar(this, "¿Sustituir el texto de la vista previa?", "Plantilla", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            txtGitignore.Text = PreparacionProyectoGit.Plantilla(cboPlantilla.SelectedItem.ToString()).Replace("\n", Environment.NewLine);
        }

        private async void btnInicializar_Click(object sender, EventArgs e)
        {
            if (FrmDialogoTematico.Mostrar(this, $"¿Inicializar Git en {txtCarpeta.Text} con rama {txtRama.Text}? No se realizará commit ni push.", "Inicializar Git", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await EjecutarCambio(async token => { await PreparacionProyectoGit.InicializarAsync(txtCarpeta.Text, txtRama.Text, token); });
        }

        private async void btnGuardarGitignore_Click(object sender, EventArgs e)
        {
            if (FrmDialogoTematico.Mostrar(this, $"¿Crear .gitignore en {txtCarpeta.Text}? No se reemplazará un archivo existente.", "Crear .gitignore", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await EjecutarCambio(token => PreparacionProyectoGit.CrearGitignoreAsync(txtCarpeta.Text, txtGitignore.Text, token));
        }

        private async System.Threading.Tasks.Task EjecutarCambio(Func<CancellationToken, System.Threading.Tasks.Task> accion)
        {
            if (!usoReal || inspeccion != null) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            inspeccion = fuente;
            Actividad(true);
            BloquearPasos();
            lblAviso.Text = "Preparando el proyecto local...";
            btnPrimerCommit.Enabled = false;
            btnRemoto.Enabled = false;
            btnInicializar.Enabled = false; btnGuardarGitignore.Enabled = false;
            btnExaminar.Enabled = false; btnInspeccionar.Enabled = false; txtCarpeta.Enabled = false;
            try
            {
                await accion(fuente.Token);
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, "Operación local completada.", "Preparación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message) + "\r\nInspecciona el estado antes de repetir la operación.", "Preparación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                inspeccion = null;
                Actividad(false);
                if (!IsDisposed && !Disposing) { btnExaminar.Enabled = true; btnInspeccionar.Enabled = true; txtCarpeta.Enabled = true; btnInspeccionar_Click(this, EventArgs.Empty); }
            }
        }

        private void btnPrimerCommit_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null) return;
            using var dialogo = new FrmPrimerCommitProyecto(txtCarpeta.Text, temaOscuro);
            dialogo.ShowDialog(this);
            btnInspeccionar_Click(this, EventArgs.Empty);
        }

        private async void btnRemoto_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null) return;
            var opcion = FrmDialogoTematico.Mostrar(this, "¿Crear un repositorio nuevo?\r\nSí: crear. No: conectar uno existente vacío de tu cuenta. Cancelar: salir.", "Remoto GitHub", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (opcion == DialogResult.Cancel) return;
            bool crear = opcion == DialogResult.Yes;
            using var dialogo = new FrmCrearRepoGitHub(ConfigGit.Cargar(), temaOscuro, !crear);
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            var carpeta = txtCarpeta.Text;
            var nombre = dialogo.NombreRepositorio;
            var privado = dialogo.EsPrivado;
            using var fuente = new CancellationTokenSource(TimeSpan.FromMinutes(3));
            inspeccion = fuente;
            Actividad(true);
            BloquearPasos();
            btnRemoto.Enabled = false; btnPrimerCommit.Enabled = false; btnInicializar.Enabled = false; btnGuardarGitignore.Enabled = false;
            btnExaminar.Enabled = false; btnInspeccionar.Enabled = false; txtCarpeta.Enabled = false;
            try
            {
                using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
                var servicio = new RemotoProyectoGitHub(http, dialogo.TokenGitHub);
                lblAviso.Text = "6. Verificando proyecto y autenticación GitHub...";
                txtResultado.Text = "Verificando proyecto y autenticación GitHub...";
                await RemotoProyectoGitHub.VerificarLocalAsync(carpeta, fuente.Token);
                var usuario = await servicio.UsuarioAsync(fuente.Token);
                var url = RemotoProyectoGitHub.Url(usuario, nombre);
                if (IsDisposed || Disposing) return;
                if (crear)
                {
                    if (FrmDialogoTematico.Mostrar(this, $"¿Crear {url} ({(privado ? "privado" : "público")}) vacío? No se enviarán archivos.", "Confirmar creación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    await RemotoProyectoGitHub.VerificarLocalAsync(carpeta, fuente.Token);
                    await servicio.CrearAsync(nombre, privado, fuente.Token);
                    if (IsDisposed || Disposing) return;
                    txtResultado.Text = "Repositorio creado: " + url;
                }
                await servicio.VerificarVacioAsync(usuario, nombre, fuente.Token);
                if (IsDisposed || Disposing) return;
                if (FrmDialogoTematico.Mostrar(this, $"¿Añadir origin a {carpeta} apuntando a {url}? No se realizará push.", "Confirmar conexión", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                await servicio.ConectarAsync(carpeta, usuario, nombre, fuente.Token);
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, "Remoto origin conectado. No se han enviado archivos.", "Remoto GitHub", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message) + "\r\nComprueba GitHub y el estado local antes de repetir. Una creación remota podría haberse completado.", "Remoto GitHub", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                inspeccion = null;
                Actividad(false);
                if (!IsDisposed && !Disposing) { btnExaminar.Enabled = true; btnInspeccionar.Enabled = true; txtCarpeta.Enabled = true; btnInspeccionar_Click(this, EventArgs.Empty); }
            }
        }

        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            if (!usoReal || inspeccion != null || !btnPublicar.Enabled) return;
            using var fuente = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            inspeccion = fuente;
            Actividad(true);
            BloquearPasos();
            btnExaminar.Enabled = btnInspeccionar.Enabled = txtCarpeta.Enabled = false;
            try
            {
                lblAviso.Text = "7. Comprobando el remoto y el commit...";
                var plan = await PublicacionProyectoGit.PrepararAsync(txtCarpeta.Text, fuente.Token);
                if (IsDisposed || Disposing) return;
                if (FrmDialogoTematico.Mostrar(this, $"¿Publicar el commit {plan.Sha} y su historial alcanzable?\r\nRama: {plan.Rama}\r\nDestino: {plan.Url}\r\nRevisa que el historial no contenga secretos. Los archivos sin commit no se enviarán.", "Confirmar primer push", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                lblAviso.Text = "7. Publicando y verificando GitHub...";
                await PublicacionProyectoGit.PublicarAsync(plan, fuente.Token);
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, "Publicación verificada en GitHub.", "Publicar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing) FrmDialogoTematico.Mostrar(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message) + "\r\nComprueba GitHub antes de repetir; el push podría haberse completado.", "Publicar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                inspeccion = null;
                Actividad(false);
                if (!IsDisposed && !Disposing) { btnExaminar.Enabled = btnInspeccionar.Enabled = txtCarpeta.Enabled = true; btnInspeccionar_Click(this, EventArgs.Empty); }
            }
        }

        private static string Valor(string texto) => string.IsNullOrWhiteSpace(texto) ? "—" : texto;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel) inspeccion?.Cancel();
        }
    }
}
