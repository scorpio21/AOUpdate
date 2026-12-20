#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmTags : Form
    {
        private readonly string repositorio;
        private readonly bool oscuro;
        private CancellationTokenSource? operacion;
        private HashSet<string> remotos = new(StringComparer.Ordinal);

        public FrmTags(string rutaRepositorio, bool modoOscuro)
        {
            InitializeComponent();
            repositorio = rutaRepositorio;
            oscuro = modoOscuro;
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            foreach (var boton in new[] { btnCrear, btnPublicar, btnCheckout, btnEliminar, btnActualizar, btnCancelarGit, btnCerrar })
                boton.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.Aplicar(this, oscuro);
            lvTags.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40,40,43) : Color.White;
            lvTags.ForeColor = ForeColor;
            TemaControlesOscuro.AplicarRejilla(lvTags, oscuro);
            // No deshabilitar el ListView nativo: Windows sustituye su fondo.
            // El bloqueo de escrituras depende de operacion y de los botones.
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnCrear, "Crea una etiqueta anotada local con el nombre y mensaje indicados.");
            ayuda.SetToolTip(btnPublicar, "Publica la etiqueta seleccionada en origin previa confirmación.");
            ayuda.SetToolTip(btnCheckout, "Consulta el commit etiquetado en HEAD separado, si no hay cambios locales.");
            ayuda.SetToolTip(btnEliminar, "Elimina la etiqueta seleccionada previa confirmación; origin solo si está marcado.");
            ayuda.SetToolTip(chkEliminarRemoto, "Incluye la eliminación de la etiqueta en origin.");
            ayuda.SetToolTip(btnActualizar, "Actualiza las etiquetas locales y consulta origin.");
            ayuda.SetToolTip(btnCancelarGit, "Solicita cancelar la operación Git en curso.");
            ayuda.SetToolTip(btnCerrar, "Cierra la gestión de etiquetas.");
            ayuda.SetToolTipCeldasRecortadas(lvTags);
            lvTags.SizeChanged += (_, _) => AjustarColumnaCommit();
            Shown += async (_, _) => await CargarAsync();
            ActualizarAcciones();
        }

        private int AnchoContenido(ColumnHeader columna)
        {
            int ancho = TextRenderer.MeasureText(columna.Text, lvTags.Font).Width;
            foreach (ListViewItem fila in lvTags.Items)
                if (columna.Index < fila.SubItems.Count)
                    ancho = Math.Max(ancho, TextRenderer.MeasureText(fila.SubItems[columna.Index].Text, lvTags.Font).Width);
            return ancho + Math.Max(24, DeviceDpi * 24 / 96);
        }

        private void AjustarColumnas()
        {
            colTag.Width = AnchoContenido(colTag);
            colPublicado.Width = AnchoContenido(colPublicado);
            AjustarColumnaCommit();
        }

        private void AjustarColumnaCommit()
        {
            if (lvTags.Columns.Count != 3 || lvTags.ClientSize.Width <= 0) return;
            // Si el SHA no cabe, conservar su ancho de contenido y permitir scroll.
            int ancho = PoliticaColumnas.Relleno(AnchoContenido(colCommit), lvTags.ClientSize.Width, colTag.Width + colPublicado.Width + 2);
            if (colCommit.Width != ancho) colCommit.Width = ancho;
            lvTags.Invalidate();
        }

        private bool MostrarDialogo(string titulo, string mensaje, string? accion = null)
        {
            using var ventana = new Form
            {
                Text = titulo, Font = Font, Icon = Icon, FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false,
                AutoScaleMode = AutoScaleMode.Font, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            var panel = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, Padding = new Padding(16), Dock = DockStyle.Fill };
            var texto = new TextBox { Multiline = true, ReadOnly = true, WordWrap = true, ScrollBars = ScrollBars.Vertical,
                Text = mensaje.ReplaceLineEndings("\r\n"), Width = 480, Height = Math.Clamp(TextRenderer.MeasureText(mensaje, Font,
                    new Size(460, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 20, 54, 240) };
            var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false };
            var cerrar = new Button { Name = "btnCerrarDialogoTag", Text = accion == null ? "Cerrar" : "Cancelar",
                DialogResult = DialogResult.Cancel, Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            botones.Controls.Add(cerrar);
            using var ayuda = new AyudaEmergente(oscuro);
            if (accion != null)
            {
                var confirmar = new Button { Name = "btnConfirmarDialogoTag", Text = accion,
                    DialogResult = DialogResult.Yes, Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
                botones.Controls.Add(confirmar);
                ayuda.SetToolTip(confirmar, "Confirma únicamente la operación Git indicada.", accion);
            }
            panel.Controls.Add(texto, 0, 0); panel.Controls.Add(botones, 0, 1);
            ventana.Controls.Add(panel);
            ventana.AcceptButton = cerrar; ventana.CancelButton = cerrar;
            TemaConfiguracion.Aplicar(ventana, oscuro);
            IconosBotonesSecundarios.Aplicar(ventana, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmTags));
            TemaControlesOscuro.Aplicar(ventana, oscuro);
            ayuda.SetToolTip(cerrar, "Cierra el diálogo sin iniciar otra operación.");
            ventana.Shown += (_, _) => { texto.Select(0, 0); ventana.ActiveControl = cerrar; cerrar.Focus(); };
            return ReviewNavigation.Mostrar(this, ventana) == DialogResult.Yes;
        }

        private void AplicarAcciones(GitTagsAcciones.Estado e)
        {
            btnCrear.Enabled = e.Crear; btnActualizar.Enabled = e.Actualizar;
            btnPublicar.Enabled = e.Publicar; btnCheckout.Enabled = e.Checkout; btnEliminar.Enabled = e.Eliminar;
        }

        private string? Seleccionado() => lvTags.SelectedItems.Count == 1 ? lvTags.SelectedItems[0].Tag as string : null;

        private void ActualizarAcciones()
        {
            AplicarAcciones(GitTagsAcciones.Calcular(operacion != null, Seleccionado() != null, Seleccionado() is { } tag && remotos.Contains(tag)));
        }

        private async Task<(int ExitCode, string Output, string Error)> Git(CancellationToken token, params string[] args)
            => await GitProcessRunner.RunAsync(repositorio, token, args);

        private async Task EjecutarAsync(Func<CancellationToken, Task> accion)
        {
            if (operacion != null) return;
            using var cts = new CancellationTokenSource();
            operacion = cts;
            AplicarAcciones(GitTagsAcciones.Calcular(true, false, false));
            btnCancelarGit.Visible = true; btnCancelarGit.Enabled = true;
            lblEstado.Text = "Ejecutando Git...";
            try { await accion(cts.Token); }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada. Comprueba el estado de Git."; }
            catch (Exception ex)
            { lblEstado.Text = "Error Git"; MostrarDialogo("Error Git Tags", ex.Message); }
            finally
            {
                operacion = null;
                btnCancelarGit.Visible = false; ActualizarAcciones();
            }
        }

        private async Task ActualizarLista(CancellationToken token)
        {
            var local = await Git(token, "for-each-ref", "--format=%(refname:strip=2)%09%(objecttype)%09%(objectname)%09%(*objecttype)%09%(*objectname)", "refs/tags/");
            if (local.ExitCode != 0) throw new InvalidOperationException(local.Error);
            var remoto = await Git(token, "ls-remote", "--tags", "--refs", "origin");
            bool tieneRemoto = remoto.ExitCode == 0;
            remotos = tieneRemoto ? GitTagParser.LeerReferenciasRemotas(remoto.Output) : new HashSet<string>(StringComparer.Ordinal);
            var items = GitTagParser.LeerTagsConCommit(local.Output);
            var filas = new List<ListViewItem>();
            foreach (var tag in items)
            {
                token.ThrowIfCancellationRequested();
                string sha = tag.ShaCommit;
                // Un tag anotado puede apuntar a otro tag anotado: resolver hasta el commit.
                if (tag.ResolverAnidado)
                {
                    var destino = await Git(token, "rev-parse", "--verify", "refs/tags/" + tag.Nombre + "^{commit}");
                    string valor = destino.Output.Trim();
                    if (destino.ExitCode == 0 && GitTagParser.ShaValido(valor)) sha = valor;
                }
                var item = new ListViewItem(tag.Nombre);
                item.SubItems.Add(!tieneRemoto ? "No verificado" : remotos.Contains(tag.Nombre) ? "Sí" : "No");
                item.SubItems.Add(string.IsNullOrEmpty(sha) ? "—" : sha);
                item.Tag = tag.Nombre; filas.Add(item);
            }
            token.ThrowIfCancellationRequested();
            lvTags.BeginUpdate();
            try
            {
                lvTags.Items.Clear();
                lvTags.Items.AddRange(filas.ToArray());
            }
            finally { lvTags.EndUpdate(); }
            AjustarColumnas();
            lblEstado.Text = $"{items.Count} etiquetas locales · " + (tieneRemoto ? "origin consultado" : "origin no disponible");
            ActualizarAcciones();
        }
        private Task CargarAsync() => EjecutarAsync(ActualizarLista);

        private async void btnCrear_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            string nombre = txtNombre.Text.Trim(); string mensaje = txtMensaje.Text.Trim();
            if (!GitTagParser.NombreValido(nombre))
            { MostrarDialogo("Git Tags", "Nombre de etiqueta no válido. Usa letras, números, puntos, guiones, _ y /."); return; }
            if (string.IsNullOrWhiteSpace(mensaje))
            { MostrarDialogo("Git Tags", "Introduce un mensaje para crear un tag anotado."); return; }
            await EjecutarAsync(async token =>
            {
                var resultado = await Git(token, "tag", "-a", nombre, "-m", mensaje);
                if (resultado.ExitCode != 0) throw new InvalidOperationException(resultado.Error);
                await ActualizarLista(token); lblEstado.Text = $"Tag local {nombre} creado. Pulsa Publicar para subirlo.";
            });
        }
        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            string? nombre = Seleccionado(); if (nombre == null) return;
            if (!MostrarDialogo("Publicar Git Tag", $"¿Publicar el tag '{nombre}' en origin?", "Publicar")) return;
            await EjecutarAsync(async token =>
            {
                var r = await Git(token, "push", "origin", "refs/tags/" + nombre);
                if (r.ExitCode != 0) throw new InvalidOperationException(r.Error);
                await ActualizarLista(token); lblEstado.Text = $"Publicado: {nombre}";
            });
        }
        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            string? nombre = Seleccionado(); if (nombre == null) return;
            if (!MostrarDialogo("Git Checkout", $"Ver '{nombre}' dejará HEAD separado (detached HEAD). No podrás hacer commits sobre una rama sin crearla. ¿Continuar?", "Continuar")) return;
            await EjecutarAsync(async token =>
            {
                var estado = await Git(token, "status", "--porcelain");
                if (estado.ExitCode != 0) throw new InvalidOperationException(estado.Error);
                if (!string.IsNullOrWhiteSpace(estado.Output))
                { MostrarDialogo("Git Checkout", "Hay cambios locales. Haz commit o stash antes de cambiar a un tag."); return; }
                var r = await Git(token, "checkout", "--detach", "refs/tags/" + nombre);
                if (r.ExitCode != 0) throw new InvalidOperationException(r.Error);
                lblEstado.Text = $"Estás viendo {nombre} en HEAD separado. Usa Cambiar rama para volver.";
            });
        }
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            string? nombre = Seleccionado(); if (nombre == null) return;
            bool borrarRemoto = chkEliminarRemoto.Checked;
            string mensaje = $"¿Eliminar el tag local '{nombre}'?" + (borrarRemoto ? "\nTambién se intentará eliminar en origin. Esta acción afecta al resto del equipo." : "\nEl remoto no se modificará.");
            if (!MostrarDialogo("Eliminar Git Tag", mensaje, "Eliminar")) return;
            await EjecutarAsync(async token =>
            {
                if (borrarRemoto)
                {
                    var remoto = await Git(token, "push", "origin", "--delete", "refs/tags/" + nombre);
                    if (remoto.ExitCode != 0) throw new InvalidOperationException("No se eliminó en origin: " + remoto.Error);
                }
                var local = await Git(token, "tag", "-d", nombre);
                if (local.ExitCode != 0) throw new InvalidOperationException(local.Error);
                await ActualizarLista(token); lblEstado.Text = $"Tag {nombre} eliminado";
            });
        }
        private async void btnActualizar_Click(object sender, EventArgs e) => await CargarAsync();
        private void lvTags_SelectedIndexChanged(object sender, EventArgs e) => ActualizarAcciones();
        private void btnCancelarGit_Click(object sender, EventArgs e) { btnCancelarGit.Enabled = false; operacion?.Cancel(); }
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void FrmTags_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion != null)
            { e.Cancel = true; MostrarDialogo("Git Tags", "Cancela la operación Git antes de cerrar."); }
        }
    }
}
