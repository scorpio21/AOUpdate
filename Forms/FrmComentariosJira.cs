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
        private readonly TextBox nuevoComentario = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, MaxLength = 10000 };
        private JiraIssueComments.Resultado resultado = new(Array.Empty<JiraIssueComments.Comentario>(), 0);
        private bool ocupado, cerrando;

        public FrmComentariosJira(string sitio, string clave, string correo, string token, bool oscuro)
        {
            this.sitio = sitio;
            this.clave = JiraIssueLookup.ValidarClave(clave);
            this.correo = correo;
            this.token = token;
            Text = $"Comentarios Jira — {this.clave}";
            Size = new Size(760, 530);
            MinimumSize = new Size(520, 440);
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
            pie.Controls.Add(cerrar); pie.Controls.Add(publicar); pie.Controls.Add(actualizar); pie.Controls.Add(estado);
            Controls.Add(panel); Controls.Add(escribir); Controls.Add(pie);
            CancelButton = cerrar;
            lista.SelectedIndexChanged += (_, _) =>
            {
                detalle.Text = lista.SelectedIndex >= 0 && lista.SelectedIndex < resultado.Comentarios.Count
                    ? resultado.Comentarios[lista.SelectedIndex].Texto : "";
            };
            actualizar.Click += async (_, _) => await CargarAsync();
            publicar.Click += async (_, _) => await PublicarAsync();
            Shown += async (_, _) => await CargarAsync();
            FormClosing += (_, _) => { cerrando = true; cierre.Cancel(); };
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private async Task CargarAsync()
        {
            if (ocupado || cerrando) return;
            ocupado = true;
            actualizar.Enabled = publicar.Enabled = false;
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
                if (!cerrando && !IsDisposed) actualizar.Enabled = publicar.Enabled = true;
            }
        }

        private async Task PublicarAsync()
        {
            if (ocupado || cerrando) return;
            string texto = nuevoComentario.Text;
            if (string.IsNullOrWhiteSpace(texto))
            {
                MessageBox.Show(this, "Escribe un comentario antes de publicarlo.", "Jira", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show(this, $"¿Publicar este comentario en Jira {clave}?", "Confirmar publicación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            ocupado = true;
            actualizar.Enabled = publicar.Enabled = false;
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
                if (!cerrando && !IsDisposed) actualizar.Enabled = publicar.Enabled = true;
            }
            if (!cerrando && !IsDisposed) await CargarAsync();
        }
    }
}
