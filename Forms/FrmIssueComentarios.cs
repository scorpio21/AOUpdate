using System;
using System.Drawing;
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
        private readonly TextBox historial = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, WordWrap = true };
        private readonly TextBox nuevo = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, MaxLength = 60000 };
        private readonly Label estado = new Label { AutoSize = true, Text = "Sin consultar" };
        private readonly Button actualizar = new Button { Text = "Actualizar", AutoSize = true };
        private readonly Button publicar = new Button { Text = "Publicar", AutoSize = true };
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
            var fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            var campo = oscuro ? Color.FromArgb(45, 45, 48) : Color.White;
            BackColor = fondo; ForeColor = texto;
            historial.BackColor = nuevo.BackColor = campo;
            historial.ForeColor = nuevo.ForeColor = texto;
            estado.ForeColor = texto;
            var pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 43, FlowDirection = FlowDirection.RightToLeft };
            var cerrar = new Button { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
            pie.Controls.Add(cerrar); pie.Controls.Add(publicar); pie.Controls.Add(actualizar); pie.Controls.Add(estado);
            var panelNuevo = new GroupBox { Dock = DockStyle.Bottom, Height = 160, Text = "Nuevo comentario", ForeColor = texto };
            panelNuevo.Controls.Add(nuevo);
            Controls.Add(historial);
            Controls.Add(panelNuevo);
            Controls.Add(pie);
            CancelButton = cerrar;
            actualizar.Click += async (_, _) => await CargarAsync();
            publicar.Click += async (_, _) => await EnviarAsync();
            Shown += async (_, _) => await CargarAsync();
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void Ocupar(bool valor)
        {
            ocupado = valor;
            actualizar.Enabled = publicar.Enabled = !valor;
        }

        private async Task CargarAsync()
        {
            if (ocupado || cierre.IsCancellationRequested) return;
            Ocupar(true);
            estado.Text = "Consultando comentarios...";
            try
            {
                var datos = await GitHubIssueComments.ListarAsync(http, repositorio, numero, cierre.Token, token);
                if (IsDisposed || Disposing || cierre.IsCancellationRequested) return;
                var salida = new System.Text.StringBuilder();
                foreach (var c in datos)
                {
                    salida.AppendLine($"{(string.IsNullOrEmpty(c.Autor) ? "Usuario desconocido" : c.Autor)} — {c.Fecha?.ToLocalTime():g}");
                    salida.AppendLine(c.Texto).AppendLine().AppendLine("────────────────────────");
                }
                historial.Text = datos.Count == 0 ? "(Sin comentarios)" : salida.ToString();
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
            if (MessageBox.Show(this, "¿Publicar este comentario en GitHub?", "Confirmar publicación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Ocupar(true);
            estado.Text = "Publicando...";
            bool enviado = false;
            try
            {
                await GitHubIssueComments.PublicarAsync(http, repositorio, numero, texto, cierre.Token, token);
                enviado = true;
                if (!IsDisposed && !Disposing) { nuevo.Clear(); estado.Text = "Comentario publicado."; }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or ArgumentException)
            { if (!IsDisposed && !Disposing) estado.Text = ex.Message; }
            finally { if (!IsDisposed && !Disposing) Ocupar(false); }
            if (enviado && !IsDisposed && !Disposing) await CargarAsync();
        }
    }
}
