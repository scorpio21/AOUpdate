using System;
using System.Drawing;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    /// <summary>Gestión de comentarios de una incidencia; el token solo reside en memoria.</summary>
    public sealed class FrmIssueComentarios : Form
    {
        private readonly string repositorio;
        private readonly int numero;
        private readonly string token;
        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new CancellationTokenSource();
        private readonly ListBox historial = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false };
        private readonly TextBox nuevo = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, MaxLength = 60000 };
        private readonly Label estado = new Label { AutoSize = true, Text = "Sin consultar" };
        private readonly Button actualizar = new Button { Text = "Actualizar", AutoSize = true };
        private readonly Button publicar = new Button { Text = "Publicar", AutoSize = true };
        private readonly Button editar = new Button { Text = "Editar", AutoSize = true };
        private readonly Button eliminar = new Button { Text = "Eliminar", AutoSize = true };
        private readonly Button cancelarEdicion = new Button { Text = "Cancelar edición", AutoSize = true };
        private readonly TextBox detalle = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
        private IReadOnlyList<GitHubIssueComments.Comentario> comentarios = Array.Empty<GitHubIssueComments.Comentario>();
        private string usuarioActual = "";
        private long? comentarioEditando;
        private bool ocupado;

        public FrmIssueComentarios(string repo, int issue, string tokenGitHub, bool oscuro)
        {
            repositorio = repo;
            numero = issue;
            token = tokenGitHub ?? "";
            Text = $"Comentarios de GitHub Issue #{numero}";
            Size = new Size(760, 600);
            MinimumSize = new Size(520, 430);
            StartPosition = FormStartPosition.CenterParent;
            Icon = AOUpdate.Core.IconosAplicacion.ComentariosIssue;
            var fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            var campo = oscuro ? Color.FromArgb(45, 45, 48) : Color.White;
            BackColor = fondo; ForeColor = texto;
            historial.BackColor = nuevo.BackColor = detalle.BackColor = campo;
            historial.ForeColor = nuevo.ForeColor = detalle.ForeColor = texto;
            estado.ForeColor = texto;
            var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 43, FlowDirection = FlowDirection.RightToLeft };
            var cerrar = new Button { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
            pie.WrapContents = false;
            pie.AutoScroll = true;
            pie.Controls.Add(cerrar); pie.Controls.Add(publicar); pie.Controls.Add(cancelarEdicion);
            pie.Controls.Add(eliminar); pie.Controls.Add(editar); pie.Controls.Add(actualizar); pie.Controls.Add(estado);
            var panelNuevo = new GroupBox { Dock = DockStyle.Bottom, Height = 160, Text = "Nuevo comentario", ForeColor = texto };
            panelNuevo.Controls.Add(nuevo);
            var panelHistorial = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 225 };
            panelHistorial.Panel1.Controls.Add(historial);
            panelHistorial.Panel2.Controls.Add(detalle);
            Controls.Add(panelHistorial);
            Controls.Add(panelNuevo);
            Controls.Add(pie);
            CancelButton = cerrar;
            actualizar.Click += async (_, _) => await CargarAsync();
            historial.SelectedIndexChanged += (_, _) => ActualizarSeleccion();
            editar.Click += (_, _) => IniciarEdicion();
            eliminar.Click += async (_, _) => await EliminarSeleccionadoAsync();
            cancelarEdicion.Click += (_, _) => CancelarEdicion();
            publicar.Click += async (_, _) => await EnviarAsync();
            Shown += async (_, _) => await CargarAsync();
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
            ActualizarBotones();
        }

        private void Ocupar(bool valor)
        {
            ocupado = valor;
            actualizar.Enabled = !valor;
            ActualizarBotones();
        }

        private GitHubIssueComments.Comentario Seleccionado =>
            historial.SelectedIndex >= 0 && historial.SelectedIndex < comentarios.Count
                ? comentarios[historial.SelectedIndex] : null;

        private void ActualizarBotones()
        {
            var propio = Seleccionado is { } c && GitHubIssueComments.EsPropio(c, usuarioActual);
            editar.Enabled = eliminar.Enabled = !ocupado && propio && !comentarioEditando.HasValue;
            publicar.Text = comentarioEditando.HasValue ? "Guardar edición" : "Publicar";
            publicar.Enabled = !ocupado;
            cancelarEdicion.Enabled = !ocupado && comentarioEditando.HasValue;
        }

        private void ActualizarSeleccion()
        {
            detalle.Text = Seleccionado?.Texto ?? "";
            ActualizarBotones();
        }

        private void CancelarEdicion()
        {
            comentarioEditando = null;
            nuevo.Clear();
            ActualizarBotones();
        }

        private void IniciarEdicion()
        {
            if (ocupado || Seleccionado is not { } c || !GitHubIssueComments.EsPropio(c, usuarioActual)) return;
            comentarioEditando = c.Id;
            nuevo.Text = c.Texto;
            nuevo.Focus();
            estado.Text = $"Editando comentario #{c.Id}";
            ActualizarBotones();
        }

        private async Task CargarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested) return;
            Ocupar(true);
            estado.Text = "Consultando comentarios...";
            try
            {
                // Si no se puede identificar al usuario, mantenemos la lectura pero no la edición.
                usuarioActual = "";
                if (!string.IsNullOrWhiteSpace(token))
                {
                    try { usuarioActual = await GitHubIssueComments.UsuarioActualAsync(http, cierre.Token, token); }
                    catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException or FormatException or System.Text.Json.JsonException)
                    { usuarioActual = ""; }
                }
                var datos = await GitHubIssueComments.ListarAsync(http, repositorio, numero, cierre.Token, token);
                if (IsDisposed || Disposing || cierre.IsCancellationRequested) return;
                comentarios = datos;
                historial.BeginUpdate();
                try
                {
                    historial.Items.Clear();
                    foreach (var c in datos)
                        historial.Items.Add($"{c.Autor} — {c.Fecha?.ToLocalTime():g} — #{c.Id}");
                }
                finally { historial.EndUpdate(); }
                detalle.Text = datos.Count == 0 ? "(Sin comentarios)" : "Selecciona un comentario para leerlo.";
                estado.Text = $"{datos.Count} comentarios (primeros 100)";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException or FormatException or System.Text.Json.JsonException)
            { if (!IsDisposed && !Disposing) estado.Text = ex.Message; }
            finally { if (!IsDisposed && !Disposing) Ocupar(false); }
        }

        private async Task EnviarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested) return;
            string texto;
            try { texto = GitHubIssueComments.ValidarTexto(nuevo.Text); }
            catch (ArgumentException ex) { MessageBox.Show(this, ex.Message); return; }
            long? id = comentarioEditando;
            if (id.HasValue && !PuedeModificar(id.Value)) return;
            var pregunta = id.HasValue ? "¿Guardar los cambios de este comentario en GitHub?" : "¿Publicar este comentario en GitHub?";
            if (MessageBox.Show(this, pregunta, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Ocupar(true);
            estado.Text = id.HasValue ? "Guardando cambios..." : "Publicando...";
            bool enviado = false;
            try
            {
                if (id.HasValue) await GitHubIssueComments.EditarAsync(http, repositorio, id.Value, texto, cierre.Token, token);
                else await GitHubIssueComments.PublicarAsync(http, repositorio, numero, texto, cierre.Token, token);
                enviado = true;
                if (!IsDisposed && !Disposing)
                {
                    comentarioEditando = null;
                    nuevo.Clear();
                    estado.Text = id.HasValue ? "Comentario actualizado." : "Comentario publicado.";
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException)
            { if (!IsDisposed && !Disposing) estado.Text = ex.Message; }
            finally { if (!IsDisposed && !Disposing) Ocupar(false); }
            if (enviado && !IsDisposed && !Disposing) await CargarAsync();
        }

        private bool PuedeModificar(long id)
        {
            foreach (var comentario in comentarios)
                if (comentario.Id == id) return GitHubIssueComments.EsPropio(comentario, usuarioActual);
            return false;
        }

        private async Task EliminarSeleccionadoAsync()
        {
            if (ocupado || cierre.IsCancellationRequested || Seleccionado is not { } comentario || !PuedeModificar(comentario.Id)) return;
            if (MessageBox.Show(this, $"¿Eliminar definitivamente el comentario #{comentario.Id} de GitHub?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            Ocupar(true);
            estado.Text = "Eliminando comentario...";
            bool eliminado = false;
            try
            {
                await GitHubIssueComments.EliminarAsync(http, repositorio, comentario.Id, cierre.Token, token);
                eliminado = true;
                if (!IsDisposed && !Disposing) estado.Text = "Comentario eliminado.";
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException)
            { if (!IsDisposed && !Disposing) estado.Text = ex.Message; }
            finally { if (!IsDisposed && !Disposing) Ocupar(false); }
            if (eliminado && !IsDisposed && !Disposing) await CargarAsync();
        }
    }
}
