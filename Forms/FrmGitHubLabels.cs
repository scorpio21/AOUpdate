using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;

public partial class FrmGitHubLabels : Form
{
    private HttpClient cliente;
    private CancellationTokenSource operacion;
    private bool escribiendo;
    private AyudaEmergente ayuda;
    private string repoConsultado;
    private Label repoOcupado;
    private Button btnEditarEtiqueta, btnEliminarEtiqueta;
    private bool temaOscuro;

    public FrmGitHubLabels() { InitializeComponent(); }

    public FrmGitHubLabels(bool oscuro, string repo) : this()
    {
        if (IconosPersonalizadosVentana.EnDisenador(this)) return;
        temaOscuro = oscuro;
        btnEditarEtiqueta = new Button { Name = "btnEditarEtiqueta", Text = "Editar…", Bounds = new Rectangle(302, 79, 132, 34), TabIndex = 19 };
        btnEliminarEtiqueta = new Button { Name = "btnEliminarEtiqueta", Text = "Eliminar…", Bounds = new Rectangle(446, 79, 132, 34), TabIndex = 20 };
        Controls.Add(btnEditarEtiqueta);
        Controls.Add(btnEliminarEtiqueta);
        btnEditarEtiqueta.Click += async (_, _) => await EditarSeleccionada();
        btnEliminarEtiqueta.Click += async (_, _) => await EliminarSeleccionada();
        lista.SelectedIndexChanged += (_, _) => Actualizar();
        cliente = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
        Disposed += (_, _) => cliente.Dispose();
        IconosPersonalizadosVentana.Registrar(this);
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40,40,43) : Color.White;
        lista.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31,31,31);
        // En modo oscuro, el pintor común dibuja también los iconos de la primera columna.
        // En claro conservamos el dibujo nativo. Crear el handle antes de añadir imágenes
        // asegura que ImageList copie los bitmaps temporales antes de liberarlos.
        var colores = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };
        lista.SmallImageList = colores;
        TemaControlesOscuro.AplicarRejilla(lista, oscuro);
        _ = colores.Handle;
        Disposed += (_, _) => colores.Dispose();
        ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTipCeldasRecortadas(lista);
        lista.SizeChanged += (_, _) => AjustarDescripcion();
        ayuda.SetToolTip(btnCargarRepos, "Carga los repositorios accesibles con el token habitual, incluidos los privados autorizados.");
        ayuda.SetToolTip(btnConsultar, "Consulta todas las etiquetas del repositorio seleccionado.");
        ayuda.SetToolTip(btnColor, "Abre el selector de color y rellena el código hexadecimal de seis dígitos.");
        ayuda.SetToolTip(btnEditarEtiqueta, "Edita el nombre, color y descripción de la etiqueta seleccionada.");
        ayuda.SetToolTip(btnEliminarEtiqueta, "Elimina la etiqueta seleccionada del repositorio y de las incidencias que la utilizan, previa confirmación.");
        ayuda.SetToolTip(btnCrear, "Crea una etiqueta en el repositorio consultado. Requiere permiso de escritura de Issues o Pull requests.");
        ayuda.SetToolTip(btnCancelar, "Cancela una consulta. Una escritura ya enviada debe terminar antes de cerrar.");
        ayuda.SetToolTip(btnCerrar, "Cierra el gestor de etiquetas.");
        ayuda.SetToolTip(txtNombre, "Nombre de la nueva etiqueta (hasta 50 caracteres).");
        ayuda.SetToolTip(txtColor, "Color hexadecimal de seis dígitos, con o sin #.");
        ayuda.SetToolTip(txtDescripcion, "Descripción opcional de hasta 100 caracteres.");
        // AutoEllipsis de Label crea un segundo ToolTip nativo sin formato.
        lblEstado.AutoEllipsis = false;
        lblCredencial.AutoEllipsis = false;
        ayuda.SetToolTipAnclado(lblEstado, lblEstado.Text, "Estado de GitHub");
        ayuda.SetToolTipAnclado(lblCredencial, lblCredencial.Text, "Credencial utilizada");
        lblEstado.TextChanged += (_, _) => ayuda.SetToolTipAnclado(lblEstado, lblEstado.Text, "Estado de GitHub");
        lblCredencial.TextChanged += (_, _) => ayuda.SetToolTipAnclado(lblCredencial, lblCredencial.Text, "Credencial utilizada");
        txtRepo.Text = repo ?? "";
        txtRepo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txtRepo.AutoCompleteSource = AutoCompleteSource.ListItems;
        txtRepo.TextChanged += (_, _) => Invalidar();
        txtNombre.TextChanged += (_, _) => Actualizar();
        txtColor.TextChanged += (_, _) => { ActualizarMuestra(); Actualizar(); };
        btnCargarRepos.Click += async (_, _) => await CargarRepositorios();
        btnConsultar.Click += async (_, _) => await Consultar();
        btnCrear.Click += async (_, _) => await Crear();
        btnColor.Click += (_, _) => ElegirColor();
        btnCancelar.Click += (_, _) => { if (!escribiendo) operacion?.Cancel(); };
        btnCerrar.Click += (_, _) => Close();
        FormClosing += (_, e) => { if (operacion != null) { if (!escribiendo) operacion.Cancel(); e.Cancel = true; } };
        Shown += async (_, _) => await CargarRepositorios();
        // El ComboBox editable deshabilitado es blanco en algunos temas nativos.
        repoOcupado = new Label
        {
            Bounds = txtRepo.Bounds, Anchor = txtRepo.Anchor,
            BackColor = txtRepo.BackColor, ForeColor = txtRepo.ForeColor,
            BorderStyle = BorderStyle.FixedSingle, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(3, 0, 0, 0), AutoEllipsis = true,
            AccessibleName = "Repositorio durante la consulta", Visible = false
        };
        Controls.Add(repoOcupado);
        repoOcupado.BringToFront();
        ActualizarMuestra();
        Actualizar();
    }

    private void Invalidar()
    {
        repoConsultado = null;
        lista.Items.Clear();
        lista.SmallImageList?.Images.Clear();
        lblEstado.Text = "Selecciona un repositorio y pulsa Consultar.";
        Actualizar();
    }

    private void Actualizar()
    {
        bool libre = operacion == null;
        if (repoOcupado != null)
        {
            repoOcupado.Text = txtRepo.Text;
            repoOcupado.Visible = !libre;
            txtRepo.Visible = libre;
        }
        btnConsultar.Enabled = btnCargarRepos.Enabled = libre;
        txtNombre.ReadOnly = txtColor.ReadOnly = txtDescripcion.ReadOnly = !libre;
        btnColor.Enabled = btnCerrar.Enabled = libre;
        btnCancelar.Enabled = !libre && !escribiendo;
        btnEditarEtiqueta.Enabled = btnEliminarEtiqueta.Enabled = libre && repoConsultado != null && lista.SelectedItems.Count == 1;
        btnCrear.Enabled = libre && repoConsultado != null && !string.IsNullOrWhiteSpace(txtNombre.Text) && ObtenerColor(txtColor.Text, out _);
    }

    private static bool ObtenerColor(string valor, out Color color)
    {
        string hex = valor.Trim().TrimStart('#');
        if (hex.Length == 6 && int.TryParse(hex, System.Globalization.NumberStyles.AllowHexSpecifier,
            System.Globalization.CultureInfo.InvariantCulture, out int rgb))
        {
            color = Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
            return true;
        }
        color = SystemColors.Control;
        return false;
    }

    private void ActualizarMuestra() => muestraColor.BackColor = ObtenerColor(txtColor.Text, out var c) ? c : SystemColors.Control;

    private void ElegirColor()
    {
        using var dialogo = new ColorDialog { FullOpen = true };
        if (ObtenerColor(txtColor.Text, out var c)) dialogo.Color = c;
        if (dialogo.ShowDialog(this) == DialogResult.OK)
            txtColor.Text = $"{dialogo.Color.R:X2}{dialogo.Color.G:X2}{dialogo.Color.B:X2}";
    }

    private async Task Ejecutar(Func<string, CancellationToken, Task> tarea, bool escritura = false)
    {
        if (operacion != null) return;
        using var cts = new CancellationTokenSource();
        operacion = cts;
        escribiendo = escritura;
        Actualizar();
        lblEstado.Text = "Procesando solicitud de GitHub…";
        string token = null;
        try
        {
            var cfg = ConfigGit.Cargar();
            token = cfg.ObtenerTokenHabitual();
            if (string.IsNullOrWhiteSpace(token))
            {
                lblCredencial.Text = "Credencial habitual: no disponible";
                lblEstado.Text = "Guarda el token principal en Configuración > Seguridad > Gestionar token. No se usa el token de mantenimiento.";
                return;
            }
            token = GitHubMaintenanceCredentialStore.Validar(token);
            lblCredencial.Text = GitHubCredentialMetadataStore.Identidad("Habitual", token, GitHubCredentialMetadataStore.Habitual().Cargar(token));
            lblCredencial.Text += " · Huella SHA-256: " + GitHubCredentialMetadataStore.HuellaDiagnostica(token);
            await tarea(token, cts.Token);
        }
        catch (OperationCanceledException) { lblEstado.Text = escritura ? "Resultado de escritura incierto. Consulta antes de reintentar." : cts.IsCancellationRequested ? "Consulta cancelada." : "Tiempo de consulta agotado."; }
        catch (ArgumentException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
        catch (InvalidOperationException ex) { lblEstado.Text = GitErrorDiagnostic.OcultarCredenciales(ex.Message, token); }
        catch (Exception) { lblEstado.Text = escritura ? "No se pudo confirmar la escritura. Consulta antes de reintentar." : "No se pudo consultar GitHub. Revisa conexión y permisos."; }
        finally { operacion = null; escribiendo = false; if (!IsDisposed) Actualizar(); }
    }

    private Task CargarRepositorios() => Ejecutar(async (token, ct) =>
    {
        var repos = await new GitHubRepositoryCatalog(cliente).ReposAsync(token, ct);
        ct.ThrowIfCancellationRequested();
        string anterior = txtRepo.Text;
        txtRepo.BeginUpdate();
        try
        {
            txtRepo.Items.Clear();
            txtRepo.Items.AddRange(repos.Select(r => (object)r.Nombre).ToArray());
            txtRepo.Text = anterior;
            if (string.IsNullOrWhiteSpace(anterior) && txtRepo.Items.Count > 0) txtRepo.SelectedIndex = 0;
        }
        finally { txtRepo.EndUpdate(); }
        lblEstado.Text = $"{repos.Count} repositorios cargados. Pulsa Consultar para ver sus etiquetas.";
    });

    private Task Consultar() => Ejecutar(async (token, ct) =>
    {
        string repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(txtRepo.Text);
        Invalidar();
        lblEstado.Text = "Consultando etiquetas…";
        var datos = await new GitHubRepositoryLabels(cliente).ConsultarAsync(repo, token, ct);
        ct.ThrowIfCancellationRequested();
        Mostrar(datos);
        repoConsultado = repo;
        lblEstado.Text = $"{datos.Count} etiquetas en {repo}.";
    });

    private void Mostrar(IReadOnlyList<GitHubRepositoryLabels.Etiqueta> datos)
    {
        lista.BeginUpdate();
        try
        {
            lista.Items.Clear();
            lista.SmallImageList.Images.Clear();
            foreach (var etiqueta in datos) Agregar(etiqueta);
        }
        finally { lista.EndUpdate(); }
        AjustarColumnas();
    }

    private int AnchoContenido(ColumnHeader columna)
    {
        const TextFormatFlags formato = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        var limite = new Size(int.MaxValue, int.MaxValue);
        int ancho = TextRenderer.MeasureText(columna.Text, lista.Font, limite, formato).Width;
        foreach (ListViewItem fila in lista.Items)
            if (columna.Index < fila.SubItems.Count)
            {
                int texto = TextRenderer.MeasureText(fila.SubItems[columna.Index].Text, lista.Font, limite, formato).Width;
                if (columna.Index == 0 && lista.SmallImageList != null)
                    texto += lista.SmallImageList.ImageSize.Width + Math.Max(4, DeviceDpi * 4 / 96);
                ancho = Math.Max(ancho, texto);
            }
        return ancho + Math.Max(24, DeviceDpi * 24 / 96);
    }

    private void AjustarColumnas()
    {
        colNombre.Width = AnchoContenido(colNombre);
        colColor.Width = AnchoContenido(colColor);
        AjustarDescripcion();
    }

    private void AjustarDescripcion()
    {
        if (lista.Columns.Count != 3 || lista.ClientSize.Width <= 0) return;
        int restante = lista.ClientSize.Width - colNombre.Width - colColor.Width - 2;
        int ancho = Math.Max(AnchoContenido(colDescripcion), restante);
        if (colDescripcion.Width != ancho) colDescripcion.Width = ancho;
        lista.Invalidate();
    }

    private void Agregar(GitHubRepositoryLabels.Etiqueta etiqueta)
    {
        var item = new ListViewItem(etiqueta.Nombre) { Tag = etiqueta };
        if (ObtenerColor(etiqueta.Color, out var c))
        {
            using var imagen = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(imagen))
            {
                g.Clear(c);
                g.DrawRectangle(SystemPens.ControlDark, 0, 0, 15, 15);
            }
            lista.SmallImageList.Images.Add(imagen);
            item.ImageIndex = lista.SmallImageList.Images.Count - 1;
        }
        item.SubItems.Add("#" + etiqueta.Color);
        item.SubItems.Add(etiqueta.Descripcion);
        lista.Items.Add(item);
    }

    private Task Crear() => Ejecutar(async (token, ct) =>
    {
        string repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(txtRepo.Text);
        if (!string.Equals(repoConsultado, repo, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Consulta el repositorio antes de crear una etiqueta.");
        var nueva = GitHubRepositoryLabels.Validar(txtNombre.Text, txtColor.Text, txtDescripcion.Text);
        if (lista.Items.Cast<ListViewItem>().Any(i => string.Equals(i.Text, nueva.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe una etiqueta con ese nombre.");
        // Bloquea otro POST si hay un resultado incierto: exige consultar de nuevo.
        repoConsultado = null;
        var servicio = new GitHubRepositoryLabels(cliente);
        GitHubRepositoryLabels.Etiqueta creada;
        try { creada = await servicio.CrearAsync(repo, token, nueva.Nombre, nueva.Color, nueva.Descripcion, ct); }
        catch (InvalidOperationException ex)
        {
            string diagnostico;
            try { diagnostico = await servicio.DiagnosticarCredencialAsync(repo, token, ct); }
            catch (Exception) when (!ct.IsCancellationRequested) { diagnostico = "No se pudo completar la comprobación de cuenta y repositorio."; }
            throw new InvalidOperationException(ex.Message + " " + diagnostico);
        }
        Agregar(creada);
        lista.Sorting = SortOrder.Ascending;
        lista.Sort();
        AjustarColumnas();
        repoConsultado = repo;
        txtNombre.Clear();
        txtDescripcion.Clear();
        lblEstado.Text = $"Etiqueta creada en {repo}. Total: {lista.Items.Count}.";
    }, true);

    private GitHubRepositoryLabels.Etiqueta Seleccionada() =>
        lista.SelectedItems.Count == 1 ? lista.SelectedItems[0].Tag as GitHubRepositoryLabels.Etiqueta : null;

    private async Task EditarSeleccionada()
    {
        var original = Seleccionada();
        if (operacion != null || repoConsultado == null || original == null) return;
        string repo = repoConsultado;
        using var ventana = new Form { Text = "Editar etiqueta — " + repo, Font = Font, Icon = Icon,
            ClientSize = new Size(540, 300), FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.Font };
        var nombre = new TextBox { Text = original.Nombre, Bounds = new Rectangle(16, 38, 508, 24), MaxLength = 50 };
        var color = new TextBox { Text = original.Color, Bounds = new Rectangle(16, 92, 250, 24), MaxLength = 7 };
        var descripcion = new TextBox { Text = original.Descripcion, Bounds = new Rectangle(16, 146, 508, 24), MaxLength = 100 };
        var elegir = new Button { Name = "btnColorEdicionEtiqueta", Text = "Elegir color", Bounds = new Rectangle(280, 88, 140, 32) };
        var guardar = new Button { Name = "btnGuardarEdicionEtiqueta", Text = "Guardar", Bounds = new Rectangle(260, 250, 126, 34) };
        var cancelar = new Button { Name = "btnCancelarEdicionEtiqueta", Text = "Cancelar", Bounds = new Rectangle(398, 250, 126, 34), DialogResult = DialogResult.Cancel };
        var estado = new Label { Bounds = new Rectangle(16, 180, 508, 60), Text = "Los cambios se aplicarán en GitHub a todas las incidencias que usan esta etiqueta." };
        ventana.Controls.AddRange(new Control[] {
            new Label { Text = "Nombre", Bounds = new Rectangle(16, 16, 508, 20) }, nombre,
            new Label { Text = "Color hexadecimal", Bounds = new Rectangle(16, 70, 508, 20) }, color, elegir,
            new Label { Text = "Descripción", Bounds = new Rectangle(16, 124, 508, 20) }, descripcion, estado, guardar, cancelar });
        ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;
        GitHubRepositoryLabels.Etiqueta nueva = null;
        elegir.Click += (_, _) => {
            using var dialogo = new ColorDialog { FullOpen = true };
            if (ObtenerColor(color.Text, out var c)) dialogo.Color = c;
            if (dialogo.ShowDialog(ventana) == DialogResult.OK)
                color.Text = $"{dialogo.Color.R:X2}{dialogo.Color.G:X2}{dialogo.Color.B:X2}";
        };
        guardar.Click += (_, _) => {
            try {
                nueva = GitHubRepositoryLabels.Validar(nombre.Text, color.Text, descripcion.Text);
                if (lista.Items.Cast<ListViewItem>().Any(i => i.Tag is GitHubRepositoryLabels.Etiqueta e &&
                    e != original && string.Equals(e.Nombre, nueva.Nombre, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Ya existe otra etiqueta con ese nombre.");
                ventana.DialogResult = DialogResult.Yes;
            } catch (ArgumentException ex) { estado.Text = ex.Message; }
        };
        TemaConfiguracion.Aplicar(ventana, temaOscuro);
        IconosBotonesSecundarios.Aplicar(ventana, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmGitHubLabels));
        TemaControlesOscuro.Aplicar(ventana, temaOscuro);
        using var ayudaEdicion = new AyudaEmergente(temaOscuro);
        ayudaEdicion.SetToolTip(elegir, "Selecciona el nuevo color hexadecimal.");
        ayudaEdicion.SetToolTip(guardar, "Aplica los cambios de esta etiqueta en GitHub.");
        ayudaEdicion.SetToolTip(cancelar, "Cierra sin modificar GitHub.");
        ventana.Shown += (_, _) => { ventana.ActiveControl = cancelar; cancelar.Focus(); };
        if (ReviewNavigation.Mostrar(this, ventana) != DialogResult.Yes || nueva == null || nueva == original) return;
        await Modificar(repo, original, nueva);
    }

    private async Task EliminarSeleccionada()
    {
        var original = Seleccionada();
        if (operacion != null || repoConsultado == null || original == null) return;
        string repo = repoConsultado;
        using var vista = new FrmGitHubActionsPreview(
            $"Repositorio: {repo}\r\nEtiqueta: {original.Nombre}\r\nColor: #{original.Color}\r\nDescripción: {original.Descripcion}\r\n\r\nSe eliminará la etiqueta del repositorio y de todas las incidencias y Pull Requests que la utilizan. ¿Confirmas el borrado?",
            temaOscuro, "Borrar", ajustarTexto: true) { Text = "Confirmar eliminación de etiqueta" };
        if (ReviewNavigation.Mostrar(this, vista) != DialogResult.Yes) return;
        await Modificar(repo, original, null);
    }

    private Task Modificar(string repo, GitHubRepositoryLabels.Etiqueta original, GitHubRepositoryLabels.Etiqueta nueva) => Ejecutar(async (token, ct) =>
    {
        if (!string.Equals(repoConsultado, repo, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Consulta el repositorio de nuevo antes de modificar etiquetas.");
        repoConsultado = null;
        var servicio = new GitHubRepositoryLabels(cliente);
        var actuales = await servicio.ConsultarAsync(repo, token, ct);
        if (!actuales.Contains(original))
            throw new InvalidOperationException("La etiqueta cambió desde la consulta. Vuelve a consultar antes de continuar.");
        if (nueva != null && actuales.Any(e => e != original && string.Equals(e.Nombre, nueva.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe otra etiqueta con ese nombre. Vuelve a consultar.");
        if (nueva == null) await servicio.EliminarAsync(repo, token, original.Nombre, ct);
        else await servicio.EditarAsync(repo, token, original.Nombre, nueva.Nombre, nueva.Color, nueva.Descripcion, ct);
        try
        {
            var datos = await servicio.ConsultarAsync(repo, token, ct);
            Mostrar(datos);
            repoConsultado = repo;
            lblEstado.Text = $"Etiqueta {(nueva == null ? "eliminada" : "editada")} en {repo}. Total: {datos.Count}.";
        }
        catch (Exception)
        {
            lblEstado.Text = "Escritura aceptada, pero no se pudo recargar el inventario. Consulta antes de continuar.";
        }
    }, true);

}
