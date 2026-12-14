#nullable enable annotations
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmStash : Form
    {
        private readonly string repositorio;
        private CancellationTokenSource? operacion;
        private bool iniciando;
        private int versionSeleccion;
        private bool primeraDistribucion = true;

        public FrmStash(string rutaRepositorio, bool oscuro)
        {
            InitializeComponent();
            repositorio = rutaRepositorio;
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            AplicarTema(oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            Shown += async (_, _) =>
            {
                AjustarVistaPreviaInicial();
                await CargarListaAsync();
            };
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 32) : SystemColors.Control;
            Color superficie = oscuro ? Color.FromArgb(44, 44, 48) : SystemColors.Window;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo;
            ForeColor = texto;
            layoutPrincipal.BackColor = fondo;
            layoutGuardar.BackColor = fondo;
            barraAcciones.BackColor = fondo;
            foreach (Label label in new[] { lblTitulo, lblMensaje, lblLista, lblEstado }) label.ForeColor = texto;
            chkAjustarLineas.ForeColor = texto;
            chkAjustarLineas.BackColor = fondo;
            layoutVistaPrevia.BackColor = fondo;
            chkIncluirNoSeguidos.ForeColor = texto;
            chkIncluirNoSeguidos.BackColor = fondo;
            txtMensaje.BackColor = superficie;
            txtMensaje.ForeColor = texto;
            txtVistaPrevia.BackColor = superficie;
            txtVistaPrevia.ForeColor = texto;
            lvStashes.BackColor = superficie;
            lvStashes.ForeColor = texto;
            foreach (Button btn in new[] { btnGuardar, btnAplicar, btnPop, btnEliminar, btnActualizar, btnCancelarOperacion, btnCerrar })
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = oscuro ? Color.FromArgb(66, 66, 72) : Color.FromArgb(237, 237, 237);
                btn.ForeColor = texto;
            }
        }

        // Se ajusta solo al abrir. Después el usuario puede mover el separador.
        private void AjustarVistaPreviaInicial()
        {
            if (!primeraDistribucion) return;
            primeraDistribucion = false;
            if (splitDatos.Width < 610) return;
            int anchoLista = (int)(splitDatos.Width * 0.38);
            int maximo = splitDatos.Width - splitDatos.SplitterWidth - 300;
            splitDatos.SplitterDistance = Math.Max(220, Math.Min(anchoLista, maximo));
            splitDatos.Panel1MinSize = 220;
            splitDatos.Panel2MinSize = 300;
        }

        private void chkAjustarLineas_CheckedChanged(object sender, EventArgs e)
        {
            txtVistaPrevia.WordWrap = chkAjustarLineas.Checked;
        }

        private async Task<(int ExitCode, string Output, string Error)> GitAsync(CancellationToken token, params string[] args)
            => await GitProcessRunner.RunAsync(repositorio, token, args);

        private bool BeginOperation()
        {
            if (operacion != null || iniciando) return false;
            iniciando = true;
            operacion = new CancellationTokenSource();
            btnGuardar.Enabled = false;
            btnAplicar.Enabled = false;
            btnPop.Enabled = false;
            btnEliminar.Enabled = false;
            btnActualizar.Enabled = false;
            lvStashes.Enabled = false;
            btnCancelarOperacion.Visible = true;
            btnCancelarOperacion.Enabled = true;
            lblEstado.Text = "Operación Git en curso...";
            iniciando = false;
            return true;
        }

        private void EndOperation()
        {
            operacion?.Dispose();
            operacion = null;
            btnGuardar.Enabled = true;
            btnActualizar.Enabled = true;
            lvStashes.Enabled = true;
            btnCancelarOperacion.Visible = false;
            btnCancelarOperacion.Enabled = false;
            ActualizarAcciones();
        }

        private void ActualizarAcciones()
        {
            bool activo = lvStashes.SelectedItems.Count > 0 && operacion is null;
            btnAplicar.Enabled = activo;
            btnPop.Enabled = activo;
            btnEliminar.Enabled = activo;
        }

        private async Task EjecutarAsync(Func<CancellationToken, Task> tarea)
        {
            if (!BeginOperation()) return;
            try { await tarea(operacion!.Token); }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada. Comprueba el estado de Git."; }
            catch (Exception ex)
            {
                lblEstado.Text = "Error de Git. Comprueba el repositorio.";
                FrmDialogoTematico.Mostrar(this, ex.Message, "Git Stash", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { EndOperation(); }
        }

        private async Task RefrescarLista(CancellationToken token)
        {
            var resultado = await GitAsync(token, "stash", "list", "--format=%gd%x09%gs");
            if (resultado.ExitCode != 0)
                throw new InvalidOperationException(resultado.Error.Trim());
            ++versionSeleccion;
            lvStashes.Items.Clear();
            foreach (var stash in GitStashParser.Parse(resultado.Output))
            {
                var item = new ListViewItem(stash.Reference);
                item.SubItems.Add(stash.Description);
                item.Tag = stash.Reference;
                lvStashes.Items.Add(item);
            }
            ColumnasAdaptables.Actualizar(lvStashes);
            txtVistaPrevia.Text = "Selecciona un stash para ver el diff.";
            lblEstado.Text = $"Guardados encontrados: {lvStashes.Items.Count}";
            ActualizarAcciones();
        }

        private Task CargarListaAsync() => EjecutarAsync(RefrescarLista);

        private string? Seleccionado()
        {
            string? referencia = lvStashes.SelectedItems.Count == 1 ? lvStashes.SelectedItems[0].Tag as string : null;
            return GitStashParser.IsValidReference(referencia) ? referencia : null;
        }

        private async void lvStashes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarAcciones();
            var referencia = Seleccionado();
            int version = ++versionSeleccion;
            if (referencia == null || operacion != null) return;
            await EjecutarAsync(async token =>
            {
                var resultado = await GitAsync(token, "stash", "show", "--include-untracked", "--patch", "--no-ext-diff", referencia);
                if (version == versionSeleccion && !IsDisposed)
                {
                    txtVistaPrevia.Text = resultado.ExitCode == 0 ? resultado.Output : resultado.Error;
                    lblEstado.Text = $"Vista previa: {referencia}";
                }
            });
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await EjecutarAsync(async token =>
            {
                var estado = await GitAsync(token, "status", "--porcelain");
                if (estado.ExitCode != 0) throw new InvalidOperationException(estado.Error);
                if (string.IsNullOrWhiteSpace(estado.Output))
                { lblEstado.Text = "No hay cambios que guardar."; return; }
                string mensaje = txtMensaje.Text.Trim();
                var args = chkIncluirNoSeguidos.Checked
                    ? new[] { "stash", "push", "--include-untracked", "-m", mensaje.Length == 0 ? "AOUpdate stash" : mensaje }
                    : new[] { "stash", "push", "-m", mensaje.Length == 0 ? "AOUpdate stash" : mensaje };
                var resultado = await GitAsync(token, args);
                if (resultado.ExitCode != 0) throw new InvalidOperationException(resultado.Error);
                await RefrescarLista(token);
                lblEstado.Text = resultado.Output.Trim();
            });
        }

        // Para Drop/Pop comprobamos el hash antes de actuar: si cambió el índice,
        // jamás ejecutamos una acción destructiva sobre otro stash.
        private async Task<bool> SigueSiendoMismoStash(string referencia, string hash, CancellationToken token)
        {
            var actual = await GitAsync(token, "rev-parse", "--verify", referencia);
            return actual.ExitCode == 0 && string.Equals(actual.Output.Trim(), hash, StringComparison.OrdinalIgnoreCase);
        }

        private async Task OperarSeleccionAsync(string operacionStash)
        {
            string? referencia = Seleccionado();
            if (referencia == null) return;
            await EjecutarAsync(async token =>
            {
                var antes = await GitAsync(token, "rev-parse", "--verify", referencia);
                if (antes.ExitCode != 0) throw new InvalidOperationException("El stash seleccionado ya no existe.");
                var estado = await GitAsync(token, "status", "--porcelain");
                if (estado.ExitCode != 0) throw new InvalidOperationException(estado.Error);
                string aviso = operacionStash switch
                {
                    "drop" => $"Se eliminará definitivamente {referencia}. ¿Continuar?",
                    "pop" => $"Se aplicará {referencia} y, si no hay conflictos, se eliminará de la lista. ¿Continuar?",
                    _ => $"Se aplicará {referencia} sin eliminarlo. ¿Continuar?"
                };
                bool hayCambiosLocales = !string.IsNullOrWhiteSpace(estado.Output);
                if (operacionStash != "drop" && hayCambiosLocales)
                {
                    // Se muestran solo unas pocas entradas para no desbordar la ventana.
                    var archivos = estado.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                        .Take(6).Select(linea => linea.Length > 3 ? linea.Substring(3) : linea);
                    string resumen = string.Join("\n", archivos.Select(archivo => "  • " + archivo));
                    string mas = estado.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length > 6
                        ? "\n  • ... y otros archivos" : string.Empty;
                    aviso = $"ATENCIÓN: Tienes cambios locales sin guardar en un commit o stash.\n\n" +
                        $"Archivos detectados:\n{resumen}{mas}\n\n" +
                        $"Si recuperas {referencia} ahora, Git podría impedir la operación para " +
                        "evitar sobrescribir tus cambios o provocar conflictos.\n\n" +
                        "RECOMENDADO: pulsa No y guarda primero los cambios actuales " +
                        "en otro stash (botón Guardar). Después selecciona el stash original.\n\n" +
                        "¿Quieres intentarlo de todas formas?";
                }
                if (FrmDialogoTematico.Mostrar(this, aviso, "Confirmar Git Stash", MessageBoxButtons.YesNo,
                    operacionStash == "drop" || (operacionStash != "drop" && hayCambiosLocales)
                        ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                { lblEstado.Text = "Operación no realizada."; return; }
                if (!await SigueSiendoMismoStash(referencia, antes.Output.Trim(), token))
                    throw new InvalidOperationException("La lista de stashes cambió. Actualízala y vuelve a seleccionar.");
                var resultado = await GitAsync(token, "stash", operacionStash, referencia);
                if (resultado.ExitCode != 0)
                {
                    string detalle = resultado.Error + "\n" + resultado.Output;
                    bool archivosProtegidos = detalle.Contains("would be overwritten by merge", StringComparison.OrdinalIgnoreCase)
                        || detalle.Contains("Please commit your changes or stash them", StringComparison.OrdinalIgnoreCase);
                    if (archivosProtegidos && operacionStash != "drop")
                    {
                        lblEstado.Text = "No se ha recuperado el stash: existen cambios locales incompatibles.";
                        FrmDialogoTematico.Mostrar(this,
                            "Git ha detenido la recuperación para proteger tus modificaciones locales.\n\n" +
                            "1. Pulsa Guardar para almacenar los cambios actuales en otro stash.\n" +
                            "2. Vuelve a seleccionar el stash que querías recuperar.\n" +
                            "3. Pulsa Aplicar o Recuperar (Pop) otra vez.\n\n" +
                            "El stash original se ha conservado. No se han descartado tus cambios locales.",
                            "Stash no recuperado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        lblEstado.Text = "Git no pudo completar la operación. Revisa los posibles conflictos.";
                        FrmDialogoTematico.Mostrar(this, detalle.Trim(), "Git Stash", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else lblEstado.Text = resultado.Output.Trim();
                await RefrescarLista(token);
            });
        }

        private async void btnAplicar_Click(object sender, EventArgs e) => await OperarSeleccionAsync("apply");
        private async void btnPop_Click(object sender, EventArgs e) => await OperarSeleccionAsync("pop");
        private async void btnEliminar_Click(object sender, EventArgs e) => await OperarSeleccionAsync("drop");
        private async void btnActualizar_Click(object sender, EventArgs e) => await CargarListaAsync();
        private void btnCancelarOperacion_Click(object sender, EventArgs e)
        {
            btnCancelarOperacion.Enabled = false;
            operacion?.Cancel();
        }
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void FrmStash_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion == null) return;
            e.Cancel = true;
            if (!operacion.IsCancellationRequested) operacion.Cancel();
            lblEstado.Text = "Cancelando operación. Cierra después de que termine.";
        }
    }
}
