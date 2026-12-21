#nullable enable annotations
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Net.Http;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmGitHubReleaseEditor : Form
    {
        private string repo = "", token = "";
        private bool listo, guardando, oscuro, intento, bloqueado;
        private CancellationTokenSource? consulta;
        private string[] archivos = Array.Empty<string>();
        public long ReleaseId { get; private set; }
        public FrmGitHubReleaseEditor() { InitializeComponent(); }
        public FrmGitHubReleaseEditor(string repo, string token, bool oscuro, string tag = "") : this()
        {
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            this.repo = repo; this.token = token; this.oscuro = oscuro;
            Text = "Crear release — " + repo;
            txtTag.Text = tag; cmbModo.SelectedIndex = 0;
            var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
            if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
            IconosPersonalizadosVentana.Registrar(this);
            TemaConfiguracion.Aplicar(this, oscuro); TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            foreach (Button b in barra.Controls.OfType<Button>()) ayuda.SetToolTip(b, "Inserta formato Markdown: " + b.Text);
            ayuda.SetToolTip(btnAdjuntos, "Selecciona todos los archivos que deseas subir; sustituye la selección anterior.");
            ayuda.SetToolTip(btnQuitarAdjuntos, "Quita todos los adjuntos de la selección local sin eliminar archivos.");
            ayuda.SetToolTip(btnGuardar, "Crea primero un borrador y publica solo si todos los adjuntos se han confirmado.");
            ayuda.SetToolTip(btnCancelar, "Cierra sin realizar nuevas operaciones remotas.");
            ayuda.SetToolTip(txtDestino, "Selecciona una rama o introduce el SHA de un commit. GitHub ignora este valor si el tag ya existe.");
            Disposed += (_, _) => ayuda.Dispose();
            listo = true; ContenidoCambiado(this, EventArgs.Empty); ActualizarQuitarAdjuntos();
            Shown += async (_, _) => await CargarReferencias();
        }
        private async Task CargarReferencias()
        {
            using var cts = new CancellationTokenSource();
            consulta = cts; guardando = true; btnGuardar.Enabled = false;
            bool incompleto = false;
            try
            {
                using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(30) };
                var lector = new GitHubReleasesTagsReader(http);
                for (int p = 1; p <= 10; p++)
                {
                    var tags = await lector.TagsAsync(repo, token, p, cts.Token);
                    txtTag.Items.AddRange(tags.Elementos.Select(t => (object)t.Nombre).ToArray());
                    if (!tags.HaySiguiente) break;
                    if (p == 10) incompleto = true;
                }
                // Catálogo acotado; la entrada editable admite cualquier rama o SHA válido.
                for (int p = 1; p <= 10; p++)
                {
                    using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/branches?per_page=100&page={p}");
                    req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                    req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
                    using var res = await http.SendAsync(req, cts.Token);
                    if (!res.IsSuccessStatusCode) { incompleto = true; break; }
                    using var doc = System.Text.Json.JsonDocument.Parse(await res.Content.ReadAsStringAsync(cts.Token));
                    txtDestino.Items.AddRange(doc.RootElement.EnumerateArray().Select(x => (object)(x.GetProperty("name").GetString() ?? "")).ToArray());
                    if (!res.Headers.TryGetValues("Link", out var links) || !links.Any(l => l.Contains("rel=\"next\"", StringComparison.Ordinal))) break;
                    if (p == 10) incompleto = true;
                }
            }
            catch (Exception) { incompleto = true; }
            finally
            {
                consulta = null; guardando = false; ContenidoCambiado(this, EventArgs.Empty);
                if (cts.IsCancellationRequested) Close();
                else if (incompleto) lblEstado.Text = "Catálogo parcial. Puedes introducir tag y rama/SHA manualmente.";
            }
        }
        private void QuitarAdjuntosClick(object sender, EventArgs e)
        {
            if (guardando || intento) return;
            archivos = Array.Empty<string>(); lblAdjuntos.Text = "Sin archivos adjuntos";
            ActualizarQuitarAdjuntos();
        }
        // «Quitar adjuntos» solo tiene sentido con adjuntos seleccionados y la edición sin bloquear.
        private void ActualizarQuitarAdjuntos() => btnQuitarAdjuntos.Enabled = !bloqueado && archivos.Length > 0;
        private void AdjuntosClick(object sender, EventArgs e)
        {
            if (guardando || intento) return;
            using var dialogo = new OpenFileDialog { Multiselect = true, Title = "Seleccionar adjuntos de release" };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            archivos = dialogo.FileNames;
            lblAdjuntos.Text = $"{archivos.Length} archivo(s): " + string.Join("; ", archivos.Select(r => Path.GetFileName(r)));
            ActualizarQuitarAdjuntos();
        }
        private void ContenidoCambiado(object sender, EventArgs e)
        {
            if (!listo) return;
            btnGuardar.Enabled = !guardando && !string.IsNullOrWhiteSpace(txtTitulo.Text) && !string.IsNullOrWhiteSpace(txtTag.Text) && !string.IsNullOrWhiteSpace(txtDestino.Text);
            lblEstado.Text = $"{txtFuente.TextLength:N0} caracteres · " + "Borrador local";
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
        private void CancelarClick(object sender, EventArgs e) => Close();
        // Etiquetas, cuadros de texto, combos editables y RichTextBox desactivados ignoran el tema oscuro
        // (texto gris oscuro o fondo blanco). Solo se desactivan botones y la lista no editable;
        // los textos pasan a solo lectura y los combos editables ignoran el teclado mientras dure el bloqueo.
        private void BloquearEdicion(bool bloquear)
        {
            bloqueado = bloquear;
            foreach (Control c in new Control[] { barra, cmbModo, btnAdjuntos, btnGuardar, btnCancelar }) c.Enabled = !bloquear;
            ActualizarQuitarAdjuntos();
            txtTitulo.ReadOnly = txtFuente.ReadOnly = bloquear;
            if (!bloquear) ContenidoCambiado(this, EventArgs.Empty); // «Crear release» depende de los datos.
        }
        private void ComboTeclaPulsada(object sender, KeyEventArgs e)
        {
            if (bloqueado) e.SuppressKeyPress = e.Handled = true;
        }
        private void EditorCerrando(object sender, FormClosingEventArgs e)
        {
            if (guardando) { consulta?.Cancel(); e.Cancel = true; }
            else if (!intento && listo && (!string.IsNullOrWhiteSpace(txtTitulo.Text) || txtFuente.TextLength > 0) && !FrmConfirmacionJira.Confirmar(this, "Cancelar", "¿Descartar el borrador local?", "Descartar", oscuro)) e.Cancel = true;
        }
        private async void GuardarClick(object sender, EventArgs e)
        {
            if (guardando || intento || !listo) return;
            var s = new GitHubReleaseCreation.Solicitud(txtTag.Text.Trim(), txtDestino.Text.Trim(), txtTitulo.Text.Trim(), IssueMarkdown.NormalizarSaltos(txtFuente.Text), cmbModo.SelectedIndex == 0, cmbModo.SelectedIndex == 1);
            try { GitHubReleaseCreation.Validar(s, archivos); }
            catch (ArgumentException ex) { FrmDialogoTematico.Mostrar(this, ex.Message, "Revisar datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!FrmConfirmacionJira.Confirmar(this, "Confirmar release", $"Repositorio: {repo}\nTag: {s.Tag}\nDestino: {s.Destino}\nTipo: {cmbModo.Text}\nAdjuntos: {archivos.Length}\nNo se marcará como latest. ¿Continuar?", "Crear", oscuro)) return;
            intento = guardando = true; BloquearEdicion(true);
            bool auditoriaCompleta = true;
            void Registrar(long id, string estado)
            {
                try { File.AppendAllText(RutasConfiguracion.Archivo("historial-releases.txt"), $"{DateTimeOffset.Now:g} | {repo} | Crear release | ID {id} | {GitErrorDiagnostic.OcultarCredenciales(estado, token).ReplaceLineEndings(" ")}\n"); }
                catch (Exception) { auditoriaCompleta = false; }
            }
            try
            {
                Registrar(0, "Inicio confirmado");
                if (!auditoriaCompleta) throw new InvalidOperationException("No se pudo registrar el inicio local. No se ha enviado ninguna escritura.");
                using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromMinutes(30) };
                var resultado = await new GitHubReleaseCreation(http).CrearAsync(repo, token, s, archivos, (id, estado) => { ReleaseId = id; Registrar(id, estado); });
                ReleaseId = resultado.Id;
                FrmDialogoTematico.Mostrar(this, "Release creada correctamente." + (auditoriaCompleta ? "" : " Auditoría local incompleta."), "GitHub", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (GitHubReleaseCreation.SinEscrituraException ex)
            {
                // Rechazo antes de escribir: nada que revisar en GitHub; el editor sigue abierto para corregir los datos.
                Registrar(0, "Rechazada sin escritura: " + ex.Message);
                intento = false;
                FrmDialogoTematico.Mostrar(this, ex.Message + "\nNo se ha enviado ninguna escritura a GitHub. Cambia el tag y vuelve a intentarlo." + (auditoriaCompleta ? "" : " Auditoría local incompleta."), "Release no creada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                Registrar(ReleaseId, "Resultado no confirmado");
                FrmDialogoTematico.Mostrar(this, GitErrorDiagnostic.OcultarCredenciales(ex.Message, token) + $"\nID conocido: {ReleaseId}. Puede quedar un borrador parcial. Consulta GitHub antes de repetir; no se ha borrado nada." + (auditoriaCompleta ? "" : " Auditoría local incompleta."), "Resultado no confirmado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { guardando = false; BloquearEdicion(false); }
            DialogResult = DialogResult.OK; Close();
        }
    }
}
