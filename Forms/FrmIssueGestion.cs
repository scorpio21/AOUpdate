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
    public partial class FrmIssueGestion : Form
    {
        private readonly string repo = "";
        private readonly int numero;
        private readonly string token = "";
        private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };
        private readonly CancellationTokenSource cierre = new();
        private string estadoActual = "";
        private bool trabajando;
        public bool HuboCambios { get; private set; }

        public FrmIssueGestion()
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
        }

        public FrmIssueGestion(string repo, GitHubIssueLookup.Incidencia issue, string? token, bool oscuro) : this()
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
            btnEtiquetas.Click += async (_, _) => await GuardarAsync(true);
            btnAsignados.Click += async (_, _) => await GuardarAsync(false);
            btnEstado.Click += async (_, _) => await CambiarEstadoAsync();
            FormClosing += (_, _) => cierre.Cancel();
            FormClosed += (_, _) => { http.Dispose(); cierre.Dispose(); };
        }

        private void cerrar_Click(object sender, EventArgs e) => Close();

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
