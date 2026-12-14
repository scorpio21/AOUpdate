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
    public partial class FrmComentariosJira : Form
    {
        private readonly string sitio, clave, correo, token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private readonly CancellationTokenSource cierre = new();
        private JiraIssueComments.Resultado resultado = new(Array.Empty<JiraIssueComments.Comentario>(), 0);
        private bool ocupado, cerrando;
        private string cuentaId = "";
        private string idEnEdicion = "";

        public FrmComentariosJira() : this("", "AO-1", "", "", true) { }

        public FrmComentariosJira(string sitio, string clave, string correo, string token, bool oscuro)
        {
            this.sitio = sitio;
            this.clave = JiraIssueLookup.ValidarClave(clave);
            this.correo = correo;
            this.token = token;
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            Icon = IconosAplicacion.ComentariosJira;
            Text = $"Comentarios Jira — {this.clave}";
            lblTitulo.Text = "💬  COMENTARIOS DE JIRA  ·  " + this.clave;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(publicar, "success");
            JiraModernUI.EstilizarBoton(editar, "primary");
            JiraModernUI.EstilizarBoton(eliminar, "danger");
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
                    FrmDialogoTematico.Mostrar(this, ex.Message, "Error al editar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    FrmDialogoTematico.Mostrar(this, ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                FrmDialogoTematico.Mostrar(this, "Termina o cancela la edición antes de publicar un comentario nuevo.",
                    "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string texto = nuevoComentario.Text;
            if (string.IsNullOrWhiteSpace(texto))
            {
                FrmDialogoTematico.Mostrar(this, "Escribe un comentario antes de publicarlo.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    FrmDialogoTematico.Mostrar(this, ex.Message, "Error al publicar en Jira", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
