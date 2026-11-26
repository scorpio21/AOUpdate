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
        private CancellationTokenSource? operacion;
        private HashSet<string> remotos = new(StringComparer.Ordinal);

        public FrmTags(string rutaRepositorio, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            repositorio = rutaRepositorio;
            AplicarTema(modoOscuro);
            TemaControlesOscuro.Aplicar(this, modoOscuro);
            Shown += async (_, _) => await CargarAsync();
            ActualizarAcciones();
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 32) : SystemColors.Control;
            Color superficie = oscuro ? Color.FromArgb(44, 44, 48) : SystemColors.Window;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo; ForeColor = texto;
            layoutPrincipal.BackColor = fondo; layoutCrear.BackColor = fondo; barraAcciones.BackColor = fondo;
            foreach (var label in new[] { lblTitulo, lblNombre, lblMensaje, lblLista, lblEstado })
                { label.BackColor = fondo; label.ForeColor = texto; }
            chkEliminarRemoto.BackColor = fondo; chkEliminarRemoto.ForeColor = texto;
            foreach (var campo in new[] { txtNombre, txtMensaje })
                { campo.BackColor = superficie; campo.ForeColor = texto; }
            lvTags.BackColor = superficie; lvTags.ForeColor = texto;
            foreach (var boton in new[] { btnCrear, btnPublicar, btnCheckout, btnEliminar, btnActualizar, btnCancelarGit, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat; boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(65, 65, 71) : Color.FromArgb(237, 237, 237);
                boton.ForeColor = texto;
            }
        }

        private string? Seleccionado() => lvTags.SelectedItems.Count == 1 ? lvTags.SelectedItems[0].Tag as string : null;

        private void ActualizarAcciones()
        {
            bool hay = Seleccionado() != null && operacion == null;
            btnPublicar.Enabled = hay && !remotos.Contains(Seleccionado()!);
            btnCheckout.Enabled = hay;
            btnEliminar.Enabled = hay;
        }

        private async Task<(int ExitCode, string Output, string Error)> Git(CancellationToken token, params string[] args)
            => await GitProcessRunner.RunAsync(repositorio, token, args);

        private async Task EjecutarAsync(Func<CancellationToken, Task> accion)
        {
            if (operacion != null) return;
            using var cts = new CancellationTokenSource();
            operacion = cts;
            btnCrear.Enabled = false; btnActualizar.Enabled = false; lvTags.Enabled = false;
            btnPublicar.Enabled = false; btnCheckout.Enabled = false; btnEliminar.Enabled = false;
            btnCancelarGit.Visible = true; btnCancelarGit.Enabled = true;
            lblEstado.Text = "Ejecutando Git...";
            try { await accion(cts.Token); }
            catch (OperationCanceledException) { lblEstado.Text = "Operación cancelada. Comprueba el estado de Git."; }
            catch (Exception ex)
            { lblEstado.Text = "Error Git"; MessageBox.Show(this, ex.Message, "Git Tags", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally
            {
                operacion = null;
                btnCrear.Enabled = true; btnActualizar.Enabled = true; lvTags.Enabled = true;
                btnCancelarGit.Visible = false; ActualizarAcciones();
            }
        }

        private async Task ActualizarLista(CancellationToken token)
        {
            var local = await Git(token, "tag", "--list");
            if (local.ExitCode != 0) throw new InvalidOperationException(local.Error);
            var remoto = await Git(token, "ls-remote", "--tags", "--refs", "origin");
            bool tieneRemoto = remoto.ExitCode == 0;
            remotos = tieneRemoto ? GitTagParser.LeerReferenciasRemotas(remoto.Output) : new HashSet<string>(StringComparer.Ordinal);
            var items = GitTagParser.LeerTags(local.Output);
            lvTags.Items.Clear();
            foreach (var tag in items)
            {
                var item = new ListViewItem(tag);
                item.SubItems.Add(!tieneRemoto ? "No verificado" : remotos.Contains(tag) ? "Sí" : "No");
                item.SubItems.Add("—"); item.Tag = tag; lvTags.Items.Add(item);
            }
            lblEstado.Text = $"{items.Count} etiquetas locales · " + (tieneRemoto ? "origin consultado" : "origin no disponible");
            ActualizarAcciones();
        }
        private Task CargarAsync() => EjecutarAsync(ActualizarLista);

        private async void btnCrear_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim(); string mensaje = txtMensaje.Text.Trim();
            if (!GitTagParser.NombreValido(nombre))
            { MessageBox.Show(this, "Nombre de etiqueta no válido. Usa letras, números, puntos, guiones, _ y /.", "Git Tags"); return; }
            if (string.IsNullOrWhiteSpace(mensaje))
            { MessageBox.Show(this, "Introduce un mensaje para crear un tag anotado.", "Git Tags"); return; }
            await EjecutarAsync(async token =>
            {
                var resultado = await Git(token, "tag", "-a", nombre, "-m", mensaje);
                if (resultado.ExitCode != 0) throw new InvalidOperationException(resultado.Error);
                await ActualizarLista(token); lblEstado.Text = $"Tag local {nombre} creado. Pulsa Publicar para subirlo.";
            });
        }
        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            string? nombre = Seleccionado(); if (nombre == null) return;
            if (MessageBox.Show(this, $"¿Publicar el tag '{nombre}' en origin?", "Publicar Git Tag", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            await EjecutarAsync(async token =>
            {
                var r = await Git(token, "push", "origin", "refs/tags/" + nombre);
                if (r.ExitCode != 0) throw new InvalidOperationException(r.Error);
                await ActualizarLista(token); lblEstado.Text = $"Publicado: {nombre}";
            });
        }
        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            string? nombre = Seleccionado(); if (nombre == null) return;
            if (MessageBox.Show(this, $"Ver '{nombre}' dejará HEAD separado (detached HEAD). No podrás hacer commits sobre una rama sin crearla. ¿Continuar?", "Git Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            await EjecutarAsync(async token =>
            {
                var estado = await Git(token, "status", "--porcelain");
                if (estado.ExitCode != 0) throw new InvalidOperationException(estado.Error);
                if (!string.IsNullOrWhiteSpace(estado.Output))
                { MessageBox.Show(this, "Hay cambios locales. Haz commit o stash antes de cambiar a un tag.", "Git Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                var r = await Git(token, "checkout", "--detach", "refs/tags/" + nombre);
                if (r.ExitCode != 0) throw new InvalidOperationException(r.Error);
                lblEstado.Text = $"Estás viendo {nombre} en HEAD separado. Usa Cambiar rama para volver.";
            });
        }
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            string? nombre = Seleccionado(); if (nombre == null) return;
            bool borrarRemoto = chkEliminarRemoto.Checked;
            string mensaje = $"¿Eliminar el tag local '{nombre}'?" + (borrarRemoto ? "\nTambién se intentará eliminar en origin. Esta acción afecta al resto del equipo." : "\nEl remoto no se modificará.");
            if (MessageBox.Show(this, mensaje, "Eliminar Git Tag", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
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
            { e.Cancel = true; MessageBox.Show(this, "Cancela la operación Git antes de cerrar.", "Git Tags"); }
        }
    }
}
