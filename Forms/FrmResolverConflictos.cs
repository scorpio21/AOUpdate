#nullable enable annotations
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmResolverConflictos : Form
    {
        private string repo;
        private readonly bool oscuro;
        private CancellationTokenSource? operacion;
        private string? archivo;
        private string? hashOriginal;
        private string textoLocal = "", textoRemoto = "";
        private bool cambiosEditor;
        private bool cargando;

        public FrmResolverConflictos(string ruta, bool temaOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            repo = ruta; oscuro = temaOscuro;
            AplicarTema();
            TemaControlesOscuro.Aplicar(this, oscuro);
            txtResultado.TextChanged += (_, _) => { if (!cargando) cambiosEditor = true; };
            Shown += async (_, _) => await ActualizarAsync();
        }

        private void AplicarTema()
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 32) : SystemColors.Control;
            Color campo = oscuro ? Color.FromArgb(43, 43, 47) : Color.White;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo; ForeColor = texto;
            foreach (Control c in new Control[] { layoutPrincipal, panelVersiones, barraAcciones, lblTitulo, lblArchivo,
                lblBase, lblLocal, lblRemoto, lblResultado, lblEstado }) { c.BackColor = fondo; c.ForeColor = texto; }
            foreach (Control c in new Control[] { txtBase, txtLocal, txtRemoto, txtResultado, cmbArchivos })
            { c.BackColor = campo; c.ForeColor = texto; }
            foreach (var boton in new[] { btnRefrescar, btnUsarLocal, btnUsarRemoto, btnMarcadores, btnGuardar, btnCancelar, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat; boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(62, 62, 68) : Color.FromArgb(235, 235, 235);
                boton.ForeColor = texto; boton.FlatAppearance.BorderColor = oscuro ? Color.DimGray : Color.Silver;
            }
        }

        private async Task<(int ExitCode, string Output, string Error)> Git(CancellationToken token, params string[] args)
            => await GitProcessRunner.RunAsync(repo, token, args);

        private async Task ActualizarAsync()
        {
            if (operacion != null) return;
            if (cambiosEditor && FrmDialogoTematico.Mostrar(this, "Perderás la resolución aún no guardada. ¿Continuar?",
                "Resolver conflictos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            using var cts = new CancellationTokenSource(); operacion = cts;
            btnRefrescar.Enabled = false; btnCancelar.Enabled = true; lblEstado.Text = "Buscando archivos en conflicto...";
            try
            {
                // Validar el repositorio antes de ejecutar diff: Git devuelve una ayuda
                // larguísima cuando se usa diff fuera de un árbol de trabajo.
                var raizGit = await Git(cts.Token, "rev-parse", "--show-toplevel");
                if (raizGit.ExitCode != 0 || string.IsNullOrWhiteSpace(raizGit.Output))
                    throw new InvalidOperationException(
                        $"La carpeta seleccionada no es un repositorio Git válido:\n{repo}\n\n" +
                        "Selecciona una carpeta con repositorio Git desde AOUpdate. " +
                        "Si acabas de crearla, inicialízala primero con git init.");

                string raiz = Path.GetFullPath(raizGit.Output.Trim());
                if (!Directory.Exists(raiz))
                    throw new InvalidOperationException("Git ha devuelto una raíz de repositorio que no existe: " + raiz);
                // Git lista rutas relativas a la raíz; usaremos esa misma raíz al
                // recuperar :1:, :2:, :3: y al guardar la resolución.
                repo = raiz;

                var r = await Git(cts.Token, "diff", "--name-only", "--diff-filter=U", "-z");
                if (r.ExitCode != 0)
                    throw new InvalidOperationException(
                        "No se pudo consultar la lista de conflictos Git. " +
                        (string.IsNullOrWhiteSpace(r.Error) ? "Comprueba el estado del repositorio." : r.Error.Trim()));
                var paths = GitConflictService.ParseUnmergedPaths(r.Output);
                cargando = true;
                cmbArchivos.Items.Clear(); cmbArchivos.Items.AddRange(paths.Cast<object>().ToArray());
                archivo = null; hashOriginal = null; cambiosEditor = false;
                foreach (var t in new[] { txtBase, txtLocal, txtRemoto, txtResultado }) t.Clear();
                cargando = false;
                lblEstado.Text = paths.Count == 0 ? "No hay conflictos sin resolver." : $"{paths.Count} archivos en conflicto.";
                // La selección se realiza tras liberar la operación Git actual.
            }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada."; }
            catch (Exception e) { FrmDialogoTematico.Mostrar(this, e.Message, "Conflictos Git", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { operacion = null; btnRefrescar.Enabled = true; btnCancelar.Enabled = false; }
            if (cmbArchivos.Items.Count > 0) cmbArchivos.SelectedIndex = 0;
        }

        private async Task MostrarArchivoAsync(string relative)
        {
            if (operacion != null) return;
            using var cts = new CancellationTokenSource(); operacion = cts;
            btnRefrescar.Enabled = false; btnGuardar.Enabled = false; btnCancelar.Enabled = true;
            lblEstado.Text = "Cargando versiones del conflicto...";
            try
            {
                string full = GitConflictService.ResolvePath(repo, relative);
                var baseR = await Git(cts.Token, "show", ":1:" + relative);
                var oursR = await Git(cts.Token, "show", ":2:" + relative);
                var theirsR = await Git(cts.Token, "show", ":3:" + relative);
                if (oursR.ExitCode != 0 || theirsR.ExitCode != 0)
                    throw new InvalidOperationException("Este conflicto no contiene las dos versiones de texto. Puede ser un archivo añadido/eliminado o binario. Resuélvelo con Git manualmente.");
                byte[] bytes = File.Exists(full) ? await File.ReadAllBytesAsync(full, cts.Token) : Array.Empty<byte>();
                if (GitConflictService.LooksBinary(bytes) || bytes.Length > 2_000_000)
                    throw new InvalidOperationException("Archivo binario o demasiado grande para el editor visual.");
                string contenido = File.Exists(full) ? await File.ReadAllTextAsync(full, cts.Token) : "";
                cargando = true;
                txtBase.Text = baseR.ExitCode == 0 ? baseR.Output : "(sin ancestro común: conflicto add/add)";
                textoLocal = oursR.Output; textoRemoto = theirsR.Output;
                txtLocal.Text = textoLocal; txtRemoto.Text = textoRemoto; txtResultado.Text = contenido;
                archivo = relative; hashOriginal = GitConflictService.Hash(bytes); cambiosEditor = false;
                cargando = false;
                lblEstado.Text = "Edita el resultado o utiliza una versión; después pulsa Guardar y marcar resuelto.";
            }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada."; }
            catch (Exception e)
            {
                archivo = null; hashOriginal = null;
                lblEstado.Text = "No se puede resolver este archivo desde el editor.";
                FrmDialogoTematico.Mostrar(this, e.Message, "Conflictos Git", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { cargando = false; operacion = null; btnRefrescar.Enabled = true; btnCancelar.Enabled = false; btnGuardar.Enabled = archivo != null; }
        }

        private async void cmbArchivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando || cmbArchivos.SelectedItem is not string selected) return;
            if (cambiosEditor && FrmDialogoTematico.Mostrar(this, "La resolución actual no está guardada. ¿Descartar los cambios del editor?",
                "Cambiar archivo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                cargando = true; cmbArchivos.SelectedItem = archivo; cargando = false; return;
            }
            await MostrarArchivoAsync(selected);
        }
        private async void btnRefrescar_Click(object sender, EventArgs e) => await ActualizarAsync();
        private void btnUsarLocal_Click(object sender, EventArgs e) { if (archivo != null) txtResultado.Text = textoLocal; }
        private void btnUsarRemoto_Click(object sender, EventArgs e) { if (archivo != null) txtResultado.Text = textoRemoto; }
        private void btnMarcadores_Click(object sender, EventArgs e)
        { if (archivo != null) txtResultado.Text = GitConflictService.MarkedMerge(textoLocal, textoRemoto); }
        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (operacion != null || archivo == null || hashOriginal == null) return;
            if (GitConflictService.ContainsConflictMarkers(txtResultado.Text))
            {
                FrmDialogoTematico.Mostrar(this, "El resultado aún contiene marcadores de conflicto. Elimínalos antes de guardar.", "Resolver conflictos");
                return;
            }
            if (FrmDialogoTematico.Mostrar(this, $"Se sustituirá el contenido de:\n{archivo}\n\ny se marcará como resuelto con git add. ¿Continuar?",
                "Confirmar resolución", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            using var cts = new CancellationTokenSource(); operacion = cts;
            btnGuardar.Enabled = false; btnCancelar.Enabled = true;
            try
            {
                string full = GitConflictService.ResolvePath(repo, archivo);
                byte[] bytes = File.Exists(full) ? await File.ReadAllBytesAsync(full, cts.Token) : Array.Empty<byte>();
                if (GitConflictService.Hash(bytes) != hashOriginal)
                    throw new InvalidOperationException("El archivo ha cambiado desde que se cargó. Actualiza antes de guardar.");
                string resolved = txtResultado.Text;
                // Usar UTF-8. Evitar convertir accidentalmente archivos UTF-16 o binarios.
                if (bytes.Length >= 2 && ((bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF)))
                    throw new InvalidOperationException("Archivo UTF-16: utiliza una herramienta externa para conservar la codificación.");
                bool bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
                var utf8 = new UTF8Encoding(bom, true);
                // Verificar UTF-8 para no dañar codificaciones de 8 bits distintas.
                utf8.GetString(bytes);
                await File.WriteAllTextAsync(full, resolved, utf8, cts.Token);
                var r = await Git(cts.Token, "add", "--", archivo);
                if (r.ExitCode != 0) throw new InvalidOperationException("Contenido guardado, pero git add falló: " + r.Error);
                cambiosEditor = false;
                lblEstado.Text = "Archivo guardado y marcado como resuelto.";
                archivo = null; hashOriginal = null;
            }
            catch (OperationCanceledException) { lblEstado.Text = "Cancelado. Comprueba el estado del archivo en Git."; }
            catch (Exception ex) { FrmDialogoTematico.Mostrar(this, ex.Message, "Resolver conflictos", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { operacion = null; btnGuardar.Enabled = true; btnCancelar.Enabled = false; }
            if (archivo == null) await ActualizarAsync();
        }
        private void FrmResolverConflictos_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion != null) { e.Cancel = true; operacion.Cancel(); return; }
            if (cambiosEditor && FrmDialogoTematico.Mostrar(this, "Hay cambios en el editor sin guardar. ¿Cerrar?", "Resolver conflictos",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) e.Cancel = true;
        }
    }
}
