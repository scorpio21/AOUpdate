#nullable enable annotations
using AOUpdate.Core;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Edición explícita e independiente de etiquetas y asignados de una Issue de GitHub.</summary>
    public partial class FrmIssueGestion : Form
    {
        private readonly string repo = "";
        private readonly int numero;
        private readonly string token = "";
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private readonly CancellationTokenSource cierre = new();
        private string estadoActual = "";
        private bool trabajando;
        private bool cargandoCatalogo;
        private bool modoOscuro;
        public bool HuboCambios { get; private set; }

        public FrmIssueGestion()
        {
            InitializeComponent();
        }

        public FrmIssueGestion(string repo, GitHubIssueLookup.Incidencia issue, string? token, bool oscuro) : this()
        {
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.repo = repo;
            modoOscuro = oscuro;
            numero = issue.Numero;
            estadoActual = issue.Estado;
            ActualizarEstadoVisual();
            this.token = token ?? "";
            Text = $"Gestionar Issue #{numero}";
            StartPosition = FormStartPosition.CenterParent;
            Icon = AOUpdate.Core.IconosAplicacion.GestionIssues;
            var fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo;
            ForeColor = texto;
            txtEtiquetas.Text = issue.Etiquetas;
            txtAsignados.Text = issue.Asignados;
            foreach (var campo in new[] { txtEtiquetas, txtAsignados })
            {
                campo.BackColor = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
                campo.ForeColor = oscuro ? Color.WhiteSmoke : SystemColors.WindowText;
            }
            var ayuda = new AyudaEmergente(oscuro);
            AgregarSelector(lblEtiquetas, txtEtiquetas, true, ayuda);
            AgregarSelector(lblAsignados, txtAsignados, false, ayuda);
            foreach (Button boton in new[] { btnEtiquetas, btnAsignados, btnEstado, cerrar })
            {
                boton.Height = 30;
                boton.FlatStyle = FlatStyle.Flat;
            }
            ayuda.SetToolTip(btnEtiquetas, "Guarda únicamente las etiquetas, previa confirmación.", "Guardar etiquetas");
            ayuda.SetToolTip(btnAsignados, "Guarda únicamente los usuarios asignados, previa confirmación.", "Guardar asignados");
            ayuda.SetToolTip(btnEstado, "Cambia el estado de la incidencia previa confirmación.", "Estado de Issue");
            ayuda.SetToolTip(cerrar, "Cierra la ventana sin guardar campos pendientes.", "Cerrar");
            estado.AutoEllipsis = false;
            TemaConfiguracion.Aplicar(this, oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            ayuda.SetToolTip(btnEditarContenido, "Edita título y descripción con Markdown y vista previa local.", "Editar contenido");
            btnEditarContenido.Click += async (_, _) =>
            {
                if (trabajando || cargandoCatalogo) return;
                trabajando = true;
                btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                try
                {
                    var actual = await GitHubIssueLookup.ConsultarAsync(http, repo, numero, cierre.Token, this.token);
                    if (IsDisposed || Disposing) return;
                    using var editor = new FrmIssueEditor(repo, actual, this.token, modoOscuro);
                    ReviewNavigation.Mostrar(this, editor);
                    if (editor.HuboCambios) { HuboCambios = true; estado.Text = "Contenido actualizado en GitHub."; }
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or OperationCanceledException or FormatException or System.Text.Json.JsonException)
                { if (!IsDisposed && !Disposing) estado.Text = ex.Message; }
                finally
                {
                    trabajando = false;
                    if (!IsDisposed && !Disposing) btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
                }
            };
            FormClosed += (_, _) => ayuda.Dispose();
            btnEtiquetas.Click += async (_, _) => await GuardarAsync(true);
            btnAsignados.Click += async (_, _) => await GuardarAsync(false);
            btnEstado.Click += async (_, _) => await CambiarEstadoAsync();
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void AgregarSelector(Label rotulo, TextBox campo, bool etiquetas, AyudaEmergente ayuda)
        {
            int fila = tabla.GetRow(rotulo);
            tabla.Controls.Remove(rotulo);
            var panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            rotulo.Dock = DockStyle.Fill;
            var boton = new Button { Name = etiquetas ? "btnSeleccionarEtiquetas" : "btnSeleccionarAsignados", Text = "Seleccionar…", Dock = DockStyle.Right, Width = 125, FlatStyle = FlatStyle.Flat };
            panel.Controls.Add(rotulo);
            panel.Controls.Add(boton);
            tabla.Controls.Add(panel, 0, fila);
            ayuda.SetToolTip(boton, "Consulta el catálogo y selecciona varios elementos. No guarda cambios en GitHub.", "Seleccionar");
            boton.Click += async (_, _) =>
            {
                if (trabajando || cargandoCatalogo) return;
                cargandoCatalogo = true;
                boton.Enabled = false;
                btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                try
                {
                    var actuales = new HashSet<string>(GitHubIssueManagement.ParsearNombres(campo.Text), StringComparer.OrdinalIgnoreCase);
                    var opciones = new List<(string Nombre, string Color)>();
                    if (etiquetas)
                    {
                        var catalogo = await new GitHubRepositoryLabels(http).ConsultarAsync(repo, token, cierre.Token);
                        opciones.AddRange(catalogo.Select(e => (e.Nombre, e.Color)));
                    }
                    else
                    {
                        var catalogo = await GitHubIssueManagement.ConsultarAsignablesAsync(http, repo, cierre.Token, token);
                        opciones.AddRange(catalogo.Select(e => (e, "")));
                    }
                    if (IsDisposed || Disposing) return;
                    // No perder selecciones existentes ausentes del catálogo.
                    foreach (var nombre in actuales)
                        if (!opciones.Any(e => string.Equals(e.Nombre, nombre, StringComparison.OrdinalIgnoreCase)))
                            opciones.Add((nombre, ""));
                    using var selector = new Form
                    {
                        Text = etiquetas ? "Seleccionar etiquetas" : "Seleccionar asignados",
                        Size = new Size(520, 260), MinimumSize = new Size(360, 180),
                        StartPosition = FormStartPosition.CenterParent, Icon = Icon
                    };
                    var lista = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true,
                        FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(8) };
                    var checks = new List<(CheckBox Control, string Nombre, Control Fila)>();
                    foreach (var opcion in opciones)
                    {
                        var check = new CheckBox { Text = opcion.Nombre.Replace("&", "&&"), AutoSize = true,
                            Checked = actuales.Contains(opcion.Nombre) };
                        var filaOpcion = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
                        if (etiquetas && opcion.Color.Length == 6 && int.TryParse(opcion.Color,
                            System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out int rgb))
                        {
                            var muestra = new Label { Size = new Size(16, 16), Margin = new Padding(3, 5, 5, 0) };
                            Color color = Color.FromArgb(255, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
                            muestra.Paint += (_, e) => { using var pincel = new SolidBrush(color); e.Graphics.FillRectangle(pincel, muestra.ClientRectangle); };
                            filaOpcion.Controls.Add(muestra);
                        }
                        filaOpcion.Controls.Add(check);
                        lista.Controls.Add(filaOpcion);
                        checks.Add((check, opcion.Nombre, filaOpcion));
                    }
                    var cabecera = new Panel { Dock = DockStyle.Top, Height = 66, Padding = new Padding(8) };
                    var buscar = new TextBox { Dock = DockStyle.Top, PlaceholderText = etiquetas ? "Buscar etiquetas…" : "Buscar usuarios…" };
                    var contador = new Label { Dock = DockStyle.Bottom, Height = 22, TextAlign = ContentAlignment.MiddleLeft };
                    cabecera.Controls.Add(buscar);
                    cabecera.Controls.Add(contador);
                    void Filtrar()
                    {
                        string filtro = buscar.Text.Trim();
                        int visibles = 0;
                        lista.SuspendLayout();
                        try
                        {
                            foreach (var item in checks)
                            {
                                bool coincide = item.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase);
                                item.Fila.Visible = coincide;
                                if (coincide) visibles++;
                            }
                        }
                        finally { lista.ResumeLayout(true); }
                        contador.Text = $"{visibles}/{checks.Count} elementos · {checks.Count(c => c.Control.Checked)} seleccionados";
                    }
                    buscar.TextChanged += (_, _) => Filtrar();
                    foreach (var item in checks) item.Control.CheckedChanged += (_, _) => Filtrar();
                    var acciones = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
                    var cancelar = new Button { Name = "btnCancelarSeleccionIssue", Text = "Cancelar", DialogResult = DialogResult.Cancel, Size = new Size(105, 30), FlatStyle = FlatStyle.Flat };
                    var aceptar = new Button { Name = "btnAplicarSeleccionIssue", Text = "Aplicar selección", Size = new Size(165, 30), FlatStyle = FlatStyle.Flat };
                    aceptar.Click += (_, _) =>
                    {
                        var elegidos = checks.Where(c => c.Control.Checked).Select(c => c.Nombre).ToArray();
                        if (elegidos.Any(n => n.Contains(',')) || elegidos.Length > 30)
                        {
                            FrmDialogoTematico.Mostrar(selector, "El editor admite hasta 30 nombres sin comas.", "Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        campo.Text = string.Join(", ", elegidos);
                        selector.DialogResult = DialogResult.OK;
                    };
                    acciones.Controls.Add(cancelar);
                    acciones.Controls.Add(aceptar);
                    selector.Controls.Add(lista);
                    selector.Controls.Add(acciones);
                    selector.Controls.Add(cabecera);
                    // Altura limitada: los catálogos grandes conservan desplazamiento.
                    int alturaFilas = checks.Sum(c => c.Fila.PreferredSize.Height + c.Fila.Margin.Vertical);
                    int limite = Math.Min(580, Math.Max(180, Screen.FromControl(this).WorkingArea.Height - 40));
                    selector.Height = Math.Clamp(alturaFilas + cabecera.Height + acciones.Height + 65, 180, limite);
                    selector.CancelButton = cancelar;
                    TemaConfiguracion.Aplicar(selector, modoOscuro);
                    TemaControlesOscuro.Aplicar(selector, modoOscuro);
                    using var ayudaSelector = new AyudaEmergente(modoOscuro);
                    ayudaSelector.SetToolTip(buscar, "Filtra por nombre sin perder las marcas de elementos ocultos.", "Buscar");
                    ayudaSelector.SetToolTip(aceptar, "Copia todas las selecciones al campo local, incluidas las ocultas por el filtro. No guarda en GitHub.", "Aplicar selección");
                    ayudaSelector.SetToolTip(cancelar, "Cierra sin modificar el campo local.", "Cancelar");
                    IconosBotonesSecundarios.Aplicar(selector, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmIssueGestion));
                    Filtrar();
                    selector.Shown += (_, _) => buscar.Focus();
                    ReviewNavigation.Mostrar(this, selector);
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or System.Text.Json.JsonException)
                {
                    if (!IsDisposed && !Disposing) estado.Text = "No se pudo cargar el catálogo: " + ex.Message;
                }
                finally
                {
                    cargandoCatalogo = false;
                    if (!IsDisposed && !Disposing)
                    {
                        boton.Enabled = true;
                        btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
                    }
                }
            };
        }

        private void cerrar_Click(object sender, EventArgs e) => Close();

        private void ActualizarEstadoVisual()
        {
            lblEstadoActual.Text = "Estado: " + (estadoActual == "closed" ? "Cerrada" : "Abierta");
            btnEstado.Text = estadoActual == "closed" ? "Reabrir incidencia" : "Cerrar incidencia";
        }

        private async Task CambiarEstadoAsync()
        {
            if (trabajando || cargandoCatalogo) return;
            var nuevoEstado = estadoActual == "closed" ? "open" : "closed";
            var accion = nuevoEstado == "closed" ? "cerrar" : "reabrir";
            if (!FrmConfirmacionJira.Confirmar(this, "Confirmar cambio de estado",
                $"¿Quieres {accion} la Issue #{numero} en GitHub?", nuevoEstado == "closed" ? "Cerrar" : "Reabrir", modoOscuro))
                return;
            try
            {
                trabajando = true;
                btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                estado.Text = "Actualizando estado en GitHub...";
                await GitHubIssueManagement.CambiarEstadoAsync(http, repo, numero, nuevoEstado, cierre.Token, token);
                if (!IsDisposed && !Disposing)
                {
                    estadoActual = nuevoEstado;
                    ActualizarEstadoVisual();
                    HuboCambios = true;
                    estado.Text = "Estado actualizado correctamente en GitHub.";
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing)
                    FrmDialogoTematico.Mostrar(this, ex.Message, "GitHub Issues", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                trabajando = false;
                if (!IsDisposed && !Disposing) btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
            }
        }

        private async Task GuardarAsync(bool etiquetas)
        {
            if (trabajando || cargandoCatalogo) return;
            var tipo = etiquetas ? "etiquetas" : "usuarios asignados";
            var valor = etiquetas ? txtEtiquetas.Text : txtAsignados.Text;
            try
            {
                var nombres = GitHubIssueManagement.ParsearNombres(valor);
                if (FrmDialogoTematico.Mostrar(this,
                    $"¿Reemplazar {tipo} de la Issue #{numero} por {(nombres.Length == 0 ? "ninguno" : string.Join(", ", nombres))}?",
                    "Confirmar cambio en GitHub", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                trabajando = true;
                btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                estado.Text = "Guardando en GitHub...";
                if (etiquetas)
                    await GitHubIssueManagement.ActualizarEtiquetasAsync(http, repo, numero, valor, cierre.Token, token);
                else
                    await GitHubIssueManagement.ActualizarAsignadosAsync(http, repo, numero, valor, cierre.Token, token);
                if (!IsDisposed && !Disposing)
                {
                    HuboCambios = true;
                    estado.Text = $"{tipo} guardados correctamente en GitHub.";
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing)
                    FrmDialogoTematico.Mostrar(this, ex.Message, "GitHub Issues", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                trabajando = false;
                if (!IsDisposed && !Disposing) btnEditarContenido.Enabled = btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
            }
        }
    }
}
