#nullable enable annotations
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmIssueEditor : Form
    {
        private string repo = "", token = "", tituloOriginal = "", cuerpoOriginal = "";
        private int numero;
        private bool listo, guardando, creando, oscuro;
        public GitHubIssueLookup.Incidencia? IncidenciaCreada { get; private set; }
        public bool HuboCambios { get; private set; }
        public FrmIssueEditor() { InitializeComponent(); }
        public FrmIssueEditor(string repo, string token, bool oscuro) : this(repo, new GitHubIssueLookup.Incidencia(0, "", "open", ""), token, oscuro) { }
        public FrmIssueEditor(string repo, GitHubIssueLookup.Incidencia issue, string token, bool oscuro) : this()
        {
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.oscuro = oscuro; this.repo = repo; this.token = token; numero = issue.Numero; creando = numero == 0;
            Text = creando ? $"Crear Issue — {repo}" : $"Editar Issue #{numero} — {repo}";
            if (creando) btnGuardar.Text = "Crear incidencia";
            Icon = IconosAplicacion.GestionIssues;
            txtTitulo.Text = tituloOriginal = issue.Titulo;
            txtFuente.Text = IssueMarkdown.SaltosWindows(issue.Descripcion);
            cuerpoOriginal = txtFuente.Text;
            TemaConfiguracion.Aplicar(this, oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            ayuda.SetToolTip(btnNegrita, "Envuelve la selección en **negrita**.", "Negrita");
            ayuda.SetToolTip(btnCursiva, "Envuelve la selección en *cursiva*.", "Cursiva");
            ayuda.SetToolTip(btnTitulo, "Inserta un encabezado Markdown.", "Encabezado");
            ayuda.SetToolTip(btnCodigo, "Inserta código en línea.", "Código");
            ayuda.SetToolTip(btnBloque, "Inserta un bloque de código cercado.", "Bloque de código");
            ayuda.SetToolTip(btnLista, "Inserta una viñeta.", "Lista");
            ayuda.SetToolTip(btnNumerada, "Inserta un elemento numerado.", "Lista numerada");
            ayuda.SetToolTip(btnTarea, "Inserta una tarea Markdown.", "Tarea");
            ayuda.SetToolTip(btnEnlace, "Inserta una plantilla de enlace; sustituye la URL.", "Enlace");
            ayuda.SetToolTip(btnImagen, "Inserta una referencia de imagen; no carga ni sube archivos.", "Imagen");
            ayuda.SetToolTip(btnGuardar, creando ? "Crea una incidencia tras confirmar." : "Confirma y guarda exclusivamente título y descripción.", "Guardar cambios");
            ayuda.SetToolTip(btnCancelar, "Cierra sin publicar cambios pendientes.", "Cancelar");
            Disposed += (_, _) => ayuda.Dispose();
            listo = true; ContenidoCambiado(this, EventArgs.Empty);
        }
        private bool Modificado => txtTitulo.Text != tituloOriginal || txtFuente.Text != cuerpoOriginal;
        private void ContenidoCambiado(object sender, EventArgs e)
        {
            if (!listo) return;
            btnGuardar.Enabled = !guardando && Modificado && !string.IsNullOrWhiteSpace(txtTitulo.Text);
            lblEstado.Text = $"{txtFuente.TextLength:N0} caracteres · " + (Modificado ? "Cambios sin guardar" : "Sin cambios");
            txtVista.SuspendLayout();
            try
            {
                txtVista.Clear();
                foreach (var parte in IssueMarkdown.Renderizar(txtFuente.Text))
                {
                    var estilo = (parte.Negrita || parte.Encabezado > 0 ? FontStyle.Bold : FontStyle.Regular) | (parte.Cursiva ? FontStyle.Italic : FontStyle.Regular);
                    using var fuente = new Font(parte.Codigo ? FontFamily.GenericMonospace.Name : txtVista.Font.FontFamily.Name,
                        txtVista.Font.Size + (parte.Encabezado > 0 ? Math.Max(1, 7 - parte.Encabezado) : 0), estilo);
                    int inicio = txtVista.TextLength;
                    txtVista.AppendText(parte.Texto);
                    txtVista.Select(inicio, txtVista.TextLength - inicio);
                    txtVista.SelectionFont = fuente;
                    txtVista.SelectionColor = txtVista.ForeColor;
                }
                txtVista.Select(0, 0);
                txtVista.ScrollToCaret();
            }
            finally { txtVista.ResumeLayout(); }
        }
        private void FormatoClick(object sender, EventArgs e)
        {
            if (!listo || guardando) return;
            var (prefijo, sufijo, ejemplo) = ((Button)sender).Name switch
            {
                "btnNegrita" => ("**", "**", "texto"), "btnCursiva" => ("*", "*", "texto"),
                "btnTitulo" => ("## ", "", "Encabezado"), "btnCodigo" => ("`", "`", "código"),
                "btnBloque" => ("\r\n```\r\n", "\r\n```\r\n", "código"), "btnLista" => ("- ", "", "elemento"),
                "btnNumerada" => ("1. ", "", "elemento"), "btnTarea" => ("- [ ] ", "", "tarea"),
                "btnEnlace" => ("[", "](https://example.com)", "texto"), "btnImagen" => ("![", "](https://example.com/imagen.png)", "descripción"),
                _ => ("", "", "")
            };
            int inicio = txtFuente.SelectionStart;
            string seleccion = txtFuente.SelectedText;
            string insercion = IssueMarkdown.Envolver(seleccion, prefijo, sufijo, ejemplo);
            if (txtFuente.TextLength - seleccion.Length + insercion.Length > txtFuente.MaxLength) return;
            txtFuente.SelectedText = insercion;
            txtFuente.Select(inicio + prefijo.Length, seleccion.Length == 0 ? ejemplo.Length : seleccion.Length);
            txtFuente.Focus();
        }
        private bool Confirmar(string titulo, string pregunta, string accion)
        {
            using var dialogo = new FrmConfirmacionJira(titulo, pregunta, accion, oscuro);
            return dialogo.ShowDialog(this) == DialogResult.Yes;
        }
        private void CancelarClick(object sender, EventArgs e) => Close();
        private void EditorCerrando(object sender, FormClosingEventArgs e)
        {
            if (guardando) { e.Cancel = true; return; }
            if (listo && Modificado && !Confirmar("Cancelar edición", "¿Descartar los cambios sin publicar?", "Descartar")) e.Cancel = true;
        }
        private async void GuardarClick(object sender, EventArgs e)
        {
            if (!listo || guardando || !Modificado || string.IsNullOrWhiteSpace(txtTitulo.Text)) return;
            if (!Confirmar(creando ? "Confirmar creación" : "Confirmar edición", creando ? $"¿Crear una incidencia en {repo}?" : $"¿Guardar título y descripción de la Issue #{numero} en GitHub?", creando ? "Crear" : "Guardar")) return;
            guardando = true; btnGuardar.Enabled = btnCancelar.Enabled = barra.Enabled = false;
            txtTitulo.ReadOnly = txtFuente.ReadOnly = true;
            lblEstado.Text = "Comprobando y guardando en GitHub…";
            try
            {
                using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(20) };
                if (creando) IncidenciaCreada = await GitHubIssueEditing.CrearAsync(http, repo, txtTitulo.Text, IssueMarkdown.NormalizarSaltos(txtFuente.Text), token, CancellationToken.None);
                else
                {
                    var actual = await GitHubIssueLookup.ConsultarAsync(http, repo, numero, CancellationToken.None, token);
                    if (actual.Titulo != tituloOriginal || IssueMarkdown.NormalizarSaltos(actual.Descripcion) != IssueMarkdown.NormalizarSaltos(cuerpoOriginal))
                        throw new InvalidOperationException("La incidencia cambió en GitHub. Copia tus cambios y vuelve a abrirla antes de guardar.");
                    await GitHubIssueEditing.ActualizarAsync(http, repo, numero, txtTitulo.Text, IssueMarkdown.NormalizarSaltos(txtFuente.Text), token, CancellationToken.None);
                }
                tituloOriginal = txtTitulo.Text; cuerpoOriginal = txtFuente.Text;
                HuboCambios = true;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or OperationCanceledException or FormatException or System.Text.Json.JsonException)
            { MessageBox.Show(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message, token) + (creando ? "\nConsulta las incidencias antes de repetir la creación." : ""), "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally
            {
                guardando = false; btnCancelar.Enabled = barra.Enabled = true;
                txtTitulo.ReadOnly = txtFuente.ReadOnly = false;
                ContenidoCambiado(this, EventArgs.Empty);
            }
            if (HuboCambios) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
