#nullable enable annotations
using AOUpdate.Core;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Edición explícita e independiente de etiquetas y asignados de una Issue de GitHub.</summary>
    public sealed class FrmIssueGestion : Form
    {
        private readonly string repo;
        private readonly int numero;
        private readonly string token;
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private readonly CancellationTokenSource cierre = new();
        private readonly TextBox txtEtiquetas = new() { Dock = DockStyle.Fill };
        private readonly TextBox txtAsignados = new() { Dock = DockStyle.Fill };
        private readonly Label estado = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Text = "Separa los nombres por comas. Vacío significa quitar todos." };
        private readonly Button btnEtiquetas = new() { Text = "Guardar etiquetas", Width = 155 };
        private readonly Button btnAsignados = new() { Text = "Guardar asignados", Width = 155 };
        private readonly Button btnEstado = new() { Width = 145 };
        private readonly Label lblEstadoActual = new() { AutoSize = true };
        private string estadoActual;
        private bool trabajando;
        public bool HuboCambios { get; private set; }

        public FrmIssueGestion(string repo, GitHubIssueLookup.Incidencia issue, string? token, bool oscuro)
        {
            this.repo = repo;
            numero = issue.Numero;
            estadoActual = issue.Estado;
            ActualizarEstadoVisual();
            this.token = token ?? "";
            Text = $"Gestionar Issue #{numero}";
            StartPosition = FormStartPosition.CenterParent;
            Icon = AOUpdate.Core.IconosAplicacion.GestionIssues;
            Size = new Size(720, 318);
            MinimumSize = new Size(620, 300);
            var fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo;
            ForeColor = texto;
            txtEtiquetas.Text = issue.Etiquetas;
            txtAsignados.Text = issue.Asignados;
            foreach (var campo in new[] { txtEtiquetas, txtAsignados })
            {
                campo.BackColor = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
                campo.ForeColor = oscuro ? Color.WhiteSmoke : SystemColors.WindowText;
            }
            var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 7 };
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tabla.Controls.Add(new Label { Text = "Etiquetas (separadas por comas):", Dock = DockStyle.Fill }, 0, 0);
            tabla.Controls.Add(txtEtiquetas, 0, 1);
            tabla.Controls.Add(new Label { Text = "Usuarios asignados (logins separados por comas):", Dock = DockStyle.Fill }, 0, 2);
            tabla.Controls.Add(txtAsignados, 0, 3);
            var panelEstado = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            panelEstado.Controls.Add(lblEstadoActual);
            tabla.Controls.Add(panelEstado, 0, 4);
            tabla.Controls.Add(estado, 0, 5);
            var botones = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var cerrar = new Button { Text = "Cerrar", Width = 90 };
            cerrar.Click += (_, _) => Close();
            botones.Controls.Add(cerrar);
            botones.Controls.Add(btnEstado);
            botones.Controls.Add(btnAsignados);
            botones.Controls.Add(btnEtiquetas);
            tabla.Controls.Add(botones, 0, 6);
            Controls.Add(tabla);
            btnEtiquetas.Click += async (_, _) => await GuardarAsync(true);
            btnAsignados.Click += async (_, _) => await GuardarAsync(false);
            btnEstado.Click += async (_, _) => await CambiarEstadoAsync();
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void ActualizarEstadoVisual()
        {
            lblEstadoActual.Text = "Estado: " + (estadoActual == "closed" ? "Cerrada" : "Abierta");
            btnEstado.Text = estadoActual == "closed" ? "Reabrir incidencia" : "Cerrar incidencia";
        }

        private async Task CambiarEstadoAsync()
        {
            if (trabajando) return;
            var nuevoEstado = estadoActual == "closed" ? "open" : "closed";
            var accion = nuevoEstado == "closed" ? "cerrar" : "reabrir";
            if (MessageBox.Show(this, $"¿Quieres {accion} la Issue #{numero} en GitHub?",
                "Confirmar cambio de estado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                trabajando = true;
                btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                estado.Text = "Actualizando estado en GitHub...";
                await GitHubIssueManagement.CambiarEstadoAsync(http, repo, numero, nuevoEstado, cierre.Token, token);
                if (!IsDisposed && !Disposing)
                {
                    estadoActual = nuevoEstado;
                    ActualizarEstadoVisual();
                    HuboCambios = true;
                    estado.Text = "Estado actualizado correctamente en GitHub.";
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, "GitHub Issues", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                trabajando = false;
                if (!IsDisposed && !Disposing) btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
            }
        }

        private async Task GuardarAsync(bool etiquetas)
        {
            if (trabajando) return;
            var tipo = etiquetas ? "etiquetas" : "usuarios asignados";
            var valor = etiquetas ? txtEtiquetas.Text : txtAsignados.Text;
            try
            {
                var nombres = GitHubIssueManagement.ParsearNombres(valor);
                if (MessageBox.Show(this,
                    $"¿Reemplazar {tipo} de la Issue #{numero} por {(nombres.Length == 0 ? "ninguno" : string.Join(", ", nombres))}?",
                    "Confirmar cambio en GitHub", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                trabajando = true;
                btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = false;
                estado.Text = "Guardando en GitHub...";
                if (etiquetas)
                    await GitHubIssueManagement.ActualizarEtiquetasAsync(http, repo, numero, valor, cierre.Token, token);
                else
                    await GitHubIssueManagement.ActualizarAsignadosAsync(http, repo, numero, valor, cierre.Token, token);
                if (!IsDisposed && !Disposing)
                {
                    HuboCambios = true;
                    estado.Text = $"{tipo} guardados correctamente en GitHub.";
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or HttpRequestException or TaskCanceledException)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, ex.Message, "GitHub Issues", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                trabajando = false;
                if (!IsDisposed && !Disposing) btnEtiquetas.Enabled = btnAsignados.Enabled = btnEstado.Enabled = true;
            }
        }
    }
}
