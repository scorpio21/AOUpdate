using AOUpdate.Core;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Consulta y publicación de comentarios Jira Cloud.</summary>
    public sealed class FrmComentariosJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new();
        private readonly ListBox lista = new() { Dock = DockStyle.Fill, IntegralHeight = false };
        private readonly TextBox detalle = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
        private readonly Label estado = new() { AutoSize = true, Text = "Sin consultar" };
        private readonly Button actualizar = new() { Text = "Actualizar", AutoSize = true };
        private readonly Button publicar = new() { Text = "Publicar", AutoSize = true };
        private readonly Button editar = new() { Text = "Editar", AutoSize = true, Enabled = false };
        private readonly Button eliminar = new() { Text = "Eliminar", AutoSize = true, Enabled = false };
        private readonly Button cancelarEdicion = new() { Text = "Cancelar edición", AutoSize = true, Visible = false };
        private readonly TextBox nuevoComentario = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 10000 };
        private JiraIssueComments.Resultado resultado = new(Array.Empty<JiraIssueComments.Comentario>(), 0);
        private bool ocupado, cerrando;
        private string cuentaId = "";
        private string idEnEdicion = "";

        public FrmComentariosJira(string sitio, string clave, string correo, string token, bool oscuro)
        {
            this.sitio = sitio;
            this.clave = JiraIssueLookup.ValidarClave(clave);
            this.correo = correo;
            this.token = token;
            Text = $"Comentarios Jira — {this.clave}";
            Icon = IconosAplicacion.ComentariosJira;
            Size = new Size(850, 650);
            MinimumSize = new Size(680, 510);
            StartPosition = FormStartPosition.CenterScreen;
            var fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            var campo = oscuro ? Color.FromArgb(45, 45, 48) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo; ForeColor = texto;
            lista.BackColor = detalle.BackColor = nuevoComentario.BackColor = campo;
            lista.ForeColor = detalle.ForeColor = nuevoComentario.ForeColor = texto;
            estado.ForeColor = texto;
            var panel = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 170 };
            panel.Panel1.Controls.Add(lista);
            panel.Panel2.Controls.Add(detalle);
            var escribir = new GroupBox { Dock = DockStyle.Bottom, Height = 105, Text = "Nuevo comentario" };
            escribir.Controls.Add(nuevoComentario);
            var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
            var cerrar = new Button { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
            pie.Controls.Add(cerrar); pie.Controls.Add(eliminar); pie.Controls.Add(editar); pie.Controls.Add(cancelarEdicion);
            pie.Controls.Add(publicar); pie.Controls.Add(actualizar); pie.Controls.Add(estado);
            Controls.Add(panel); Controls.Add(escribir); Controls.Add(pie);
            var cabecera = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(18, 8, 18, 8), Tag = "card" };
            cabecera.Controls.Add(JiraModernUI.Encabezado("💬  COMENTARIOS DE JIRA  ·  " + this.clave));
            Controls.Add(cabecera);
            panel.Padding = new Padding(16, 14, 16, 8);
            escribir.Padding = new Padding(16, 4, 16, 10);
            pie.Padding = new Padding(13, 7, 13, 4);
            pie.Height = 55;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(publicar, "success");
            JiraModernUI.EstilizarBoton(editar, "primary");
            JiraModernUI.EstilizarBoton(eliminar, "danger");
            CancelButton = cerrar;
            lista.SelectedIndexChanged += (_, _) =>
            {
                detalle.Text = ComentarioSeleccionado()?.Texto ?? "";
                idEnEdicion = "";
                editar.Text = "Editar";
                cancelarEdicion.Visible = false;
                ActualizarPermisos();
            };
            actualizar.Click += async (_, _) => await CargarAsync();
            publicar.Click += async (_, _) => await PublicarAsync();
            editar.Click += async (_, _) => await EditarAsync();
            eliminar.Click += async (_, _) => await EliminarAsync();
            cancelarEdicion.Click += (_, _) =>
            {
                idEnEdicion = "";
                nuevoComentario.Clear();
                editar.Text = "Editar";
                cancelarEdicion.Visible = false;
                estado.Text = "Edición cancelada.";
            };
            Shown += async (_, _) =>
            {
                await IdentificarAsync();
                if (!cerrando && !IsDisposed) await CargarAsync();
            };
            FormClosing += (_, _) => { cerrando = true; cierre.Cancel(); };
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private JiraIssueComments.Comentario ComentarioSeleccionado() =>
            lista.SelectedIndex >= 0 && lista.SelectedIndex < resultado.Comentarios.Count
                ? resultado.Comentarios[lista.SelectedIndex] : null;

        private void ActualizarPermisos()
        {
            bool propio = !ocupado && !cerrando &&
                ComentarioSeleccionado() is { } comentario && JiraIssueComments.EsComentarioPropio(comentario, cuentaId);
            editar.Enabled = eliminar.Enabled = propio;
        }

        private async Task IdentificarAsync()
        {
            try
            {
                cuentaId = await JiraIssueComments.ConsultarMiCuentaAsync(http, sitio, correo, token, cierre.Token);
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) when (cerrando) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or System.Text.Json.JsonException)
            {
                if (!cerrando && !IsDisposed)
                    estado.Text = "No se pudo comprobar tu usuario: " + ex.Message;
            }
        }

        private async Task EditarAsync()
        {
            if (ocupado || cerrando || ComentarioSeleccionado() is not { } comentario ||
                !JiraIssueComments.EsComentarioPropio(comentario, cuentaId)) return;
            // El texto se copia al editor para permitir revisarlo antes de enviarlo.
            if (idEnEdicion != comentario.Id)
            {
                idEnEdicion = comentario.Id;
                nuevoComentario.Text = comentario.Texto;
                nuevoComentario.Focus();
                editar.Text = "Guardar edición";
                cancelarEdicion.Visible = true;
                estado.Text = "Modifica el texto y pulsa Guardar edición.";
                return;
            }
            if (!JiraModernUI.Confirmar(this, "Confirmar edición", $"¿Guardar los cambios de tu comentario en {clave}?")) return;
            ocupado = true;
            actualizar.Enabled = publicar.Enabled = editar.Enabled = eliminar.Enabled = false;
            try
            {
                await JiraIssueComments.EditarAsync(http, sitio, clave, comentario.Id, correo, token,
                    cuentaId, nuevoComentario.Text, cierre.Token);
                if (cerrando || IsDisposed) return;
                nuevoComentario.Clear();
                idEnEdicion = "";
                editar.Text = "Editar";
                cancelarEdicion.Visible = false;
                estado.Text = "Comentario editado.";
            }
            catch (OperationCanceledException) { return; }
            catch (ObjectDisposedException) when (cerrando) { return; }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or UnauthorizedAccessException)
            {
                if (!cerrando && !IsDisposed)
                    MessageBox.Show(this, ex.Message, "Error al editar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                ocupado = false;
                if (!cerrando && !IsDisposed) { actualizar.Enabled = publicar.Enabled = true; ActualizarPermisos(); }
            }
            if (!cerrando && !IsDisposed) await CargarAsync();
        }

        private async Task EliminarAsync()
        {
            if (ocupado || cerrando || ComentarioSeleccionado() is not { } comentario ||
                !JiraIssueComments.EsComentarioPropio(comentario, cuentaId)) return;
            if (!JiraModernUI.Confirmar(this, "Confirmar eliminación", $"¿Eliminar definitivamente este comentario de {clave}?", true)) return;
            ocupado = true;
            actualizar.Enabled = publicar.Enabled = editar.Enabled = eliminar.Enabled = false;
            try
            {
                await JiraIssueComments.EliminarAsync(http, sitio, clave, comentario.Id, correo, token, cuentaId, cierre.Token);
                if (cerrando || IsDisposed) return;
                nuevoComentario.Clear();
                idEnEdicion = "";
                editar.Text = "Editar";
                cancelarEdicion.Visible = false;
                estado.Text = "Comentario eliminado.";
            }
            catch (OperationCanceledException) { return; }
            catch (ObjectDisposedException) when (cerrando) { return; }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or UnauthorizedAccessException)
            {
                if (!cerrando && !IsDisposed)
                    MessageBox.Show(this, ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                ocupado = false;
                if (!cerrando && !IsDisposed) { actualizar.Enabled = publicar.Enabled = true; ActualizarPermisos(); }
            }
            if (!cerrando && !IsDisposed) await CargarAsync();
        }

        private async Task CargarAsync()
        {
            if (ocupado || cerrando) return;
            ocupado = true;
            actualizar.Enabled = publicar.Enabled = editar.Enabled = eliminar.Enabled = false;
            estado.Text = "Consultando comentarios...";
            try
            {
                var datos = await JiraIssueComments.ConsultarAsync(http, sitio, clave, correo, token, cierre.Token);
                if (cerrando || IsDisposed) return;
                resultado = datos;
                lista.Items.Clear();
                detalle.Clear();
                foreach (var comentario in datos.Comentarios)
                    lista.Items.Add($"{comentario.Autor} — {comentario.Fecha}");
                estado.Text = $"{datos.Comentarios.Count} comentarios (de {datos.Total}, primeros 50)";
                if (lista.Items.Count > 0) lista.SelectedIndex = 0;
                else detalle.Text = "(Sin comentarios)";
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) when (cerrando) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException or System.Text.Json.JsonException)
            {
                if (!cerrando && !IsDisposed) estado.Text = ex.Message;
            }
            finally
            {
                ocupado = false;
                if (!cerrando && !IsDisposed)
                {
                    actualizar.Enabled = publicar.Enabled = true;
                    ActualizarPermisos();
                }
            }
        }

        private async Task PublicarAsync()
        {
            if (ocupado || cerrando) return;
            if (idEnEdicion.Length > 0)
            {
                MessageBox.Show(this, "Termina o cancela la edición antes de publicar un comentario nuevo.",
                    "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string texto = nuevoComentario.Text;
            if (string.IsNullOrWhiteSpace(texto))
            {
                MessageBox.Show(this, "Escribe un comentario antes de publicarlo.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!JiraModernUI.Confirmar(this, "Confirmar publicación", $"¿Publicar este comentario en Jira {clave}?")) return;

            ocupado = true;
            actualizar.Enabled = publicar.Enabled = editar.Enabled = eliminar.Enabled = false;
            estado.Text = "Publicando comentario...";
            try
            {
                await JiraIssueComments.PublicarAsync(http, sitio, clave, correo, token, texto, cierre.Token);
                if (cerrando || IsDisposed) return;
                nuevoComentario.Clear();
                estado.Text = "Comentario publicado correctamente.";
            }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) when (cerrando) { }
            catch (Exception ex) when (ex is ArgumentException or HttpRequestException or FormatException)
            {
                if (!cerrando && !IsDisposed)
                    MessageBox.Show(this, ex.Message, "Error al publicar en Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                ocupado = false;
                if (!cerrando && !IsDisposed)
                {
                    actualizar.Enabled = publicar.Enabled = true;
                    ActualizarPermisos();
                }
            }
            if (!cerrando && !IsDisposed) await CargarAsync();
        }
    }
}
