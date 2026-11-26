#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private readonly Dictionary<string, string> consolasPorRepositorio =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private CancellationTokenSource? historialGitCts;
        private string? historialRepoCargado;

        private void PrepararPestanasActividad()
        {
            AjustarColumnasHistorial();
            ActualizarEstadoActividad();
            RegistrarEnConsola("info", "AOUpdate iniciado. Los comandos Git se ejecutan desde la aplicación.");
        }

        private void RegistrarEnConsola(string tipo, string mensaje)
        {
            if (string.IsNullOrWhiteSpace(repoPath)) return;
            string entrada = $"[{DateTime.Now:HH:mm:ss}] [{tipo}] {mensaje}{Environment.NewLine}";
            txtConsola.AppendText(entrada);
            // Solo conserva los mensajes más recientes de la sesión, para limitar la memoria.
            if (txtConsola.TextLength > 50000)
                txtConsola.Text = txtConsola.Text.Substring(txtConsola.TextLength - 40000);
            txtConsola.SelectionStart = txtConsola.TextLength;
            txtConsola.ScrollToCaret();
            ActualizarEstadoActividad();
        }

        private void GuardarConsolaActual()
        {
            if (!string.IsNullOrWhiteSpace(repoPath))
                consolasPorRepositorio[repoPath] = txtConsola.Text;
        }

        private void RestaurarConsola(string ruta)
        {
            txtConsola.Text = consolasPorRepositorio.TryGetValue(ruta, out var texto)
                ? texto : string.Empty;
        }

        private void LimpiarHistorialVisible()
        {
            historialRepoCargado = null;
            lvHistorial.Items.Clear();
        }

        private void CancelarConsultaHistorial()
        {
            try { historialGitCts?.Cancel(); }
            catch (ObjectDisposedException) { }
        }

        private void tabsActividad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarEstadoActividad();
            if (tabsActividad.SelectedTab == tabHistorial)
                _ = CargarHistorialRecienteAsync();
            if (tabsActividad.SelectedTab == tabGraficaCommits) ActualizarGraficaIntegrada(true);
        }

        private void ActualizarEstadoActividad()
        {
            if (tabsActividad.SelectedTab == tabHistorial)
                lblActividadHelp.Text = "Doble clic para copiar el SHA";
            else if (tabsActividad.SelectedTab == tabGraficaCommits)
                lblActividadHelp.Text = "Historial gráfico del repositorio";
            else if (tabsActividad.SelectedTab == tabConsola)
                lblActividadHelp.Text = "Mensajes de la sesión";
            else
                lblActividadHelp.Text = lvCambios.Items.Count == 0
                    ? "Sin actividad. Pulsa Comprobar o Actualizar"
                    : "Resultados de las operaciones Git";
        }

        private async Task CargarHistorialRecienteAsync()
        {
            string? ruta = repoPath;
            if (string.IsNullOrWhiteSpace(ruta) || !Directory.Exists(ruta))
            {
                lvHistorial.Items.Clear();
                return;
            }
            // Una única consulta de historial activa; al alternar repositorios se cancela.
            CancelarConsultaHistorial();
            var cts = new CancellationTokenSource();
            historialGitCts = cts;
            lvHistorial.BeginUpdate();
            try
            {
                lvHistorial.Items.Clear();
                lvHistorial.Items.Add(new ListViewItem(new[] { "", "", "Cargando historial…" }));
            }
            finally { lvHistorial.EndUpdate(); }
            try
            {
                // Validar HEAD antes de recuperar historial persistido.
                var head = await GitProcessRunner.RunAsync(ruta, cts.Token, "rev-parse", "HEAD");
                string salidaHistorial = "";
                int codigoHistorial = 0;
                string errorHistorial = "";
                if (head.ExitCode == 0 && GitRepositoryCache.Shared.TryGet(
                    ruta, "history", head.Output.Trim(), out salidaHistorial, persistent: true))
                {
                    // Historial en cache: no es necesario ejecutar git log.
                }
                else
                {
                    var resultado = await GitProcessRunner.RunAsync(ruta, cts.Token,
                        "log", "-n", "50", "--date=short", "--pretty=format:%h%x09%ad%x09%s");
                    codigoHistorial = resultado.ExitCode;
                    errorHistorial = resultado.Error;
                    salidaHistorial = resultado.Output;
                    if (codigoHistorial == 0 && head.ExitCode == 0 && !cts.IsCancellationRequested)
                        GitRepositoryCache.Shared.Set(ruta, "history", head.Output.Trim(),
                            salidaHistorial, TimeSpan.FromHours(12), persistent: true);
                }
                if (cts.IsCancellationRequested || !string.Equals(repoPath, ruta, StringComparison.OrdinalIgnoreCase)) return;
                lvHistorial.BeginUpdate();
                try
                {
                    lvHistorial.Items.Clear();
                    if (codigoHistorial != 0)
                    {
                        lvHistorial.Items.Add(new ListViewItem(new[] { "", "", "Error Git: " + errorHistorial.Trim() }));
                        return;
                    }
                    foreach (var commit in GitRecentHistoryParser.Parsear(salidaHistorial))
                        lvHistorial.Items.Add(new ListViewItem(new[] { commit.Sha, commit.Fecha, commit.Mensaje }));
                    if (lvHistorial.Items.Count == 0)
                        lvHistorial.Items.Add(new ListViewItem(new[] { "", "", "Este repositorio todavía no tiene commits." }));
                    historialRepoCargado = ruta;
                }
                finally { lvHistorial.EndUpdate(); }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!cts.IsCancellationRequested && string.Equals(repoPath, ruta, StringComparison.OrdinalIgnoreCase))
                {
                    lvHistorial.Items.Clear();
                    lvHistorial.Items.Add(new ListViewItem(new[] { "", "", "No se pudo consultar Git: " + ex.Message }));
                }
            }
            finally
            {
                if (ReferenceEquals(historialGitCts, cts)) historialGitCts = null;
                cts.Dispose();
            }
        }

        private void lvHistorial_Resize(object sender, EventArgs e) => AjustarColumnasHistorial();

        private void AjustarColumnasHistorial()
        {
            if (lvHistorial.Columns.Count == 3)
                colHistorialMensaje.Width = Math.Max(120, lvHistorial.ClientSize.Width -
                    colHistorialSha.Width - colHistorialFecha.Width - 8);
        }

        private void lvHistorial_DoubleClick(object sender, EventArgs e)
        {
            if (lvHistorial.SelectedItems.Count == 0) return;
            string sha = lvHistorial.SelectedItems[0].Text;
            if (!string.IsNullOrWhiteSpace(sha))
            {
                Clipboard.SetText(sha);
                lblActividadHelp.Text = "SHA copiado al portapapeles";
            }
        }

        private void tabsActividad_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool oscuro = config?.ModoOscuro ?? false;
            bool seleccionado = e.Index == tabsActividad.SelectedIndex;
            var fondo = oscuro
                ? (seleccionado ? Color.FromArgb(62, 88, 121) : Color.FromArgb(43, 43, 43))
                : (seleccionado ? Color.FromArgb(225, 239, 255) : Color.FromArgb(235, 239, 245));
            int? rgbAcento = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorAcentoPersonalizado);
            int? rgbPanel = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorPanelPersonalizado);
            if (seleccionado && rgbAcento.HasValue)
                fondo = Color.FromArgb((rgbAcento.Value >> 16) & 255, (rgbAcento.Value >> 8) & 255, rgbAcento.Value & 255);
            else if (rgbPanel.HasValue)
                fondo = Color.FromArgb((rgbPanel.Value >> 16) & 255, (rgbPanel.Value >> 8) & 255, rgbPanel.Value & 255);
            int textoRgb = AOUpdate.Core.ThemePalettePolicy.TextoLegibleOAutomatico(fondo.ToArgb() & 0xFFFFFF,
                (seleccionado && rgbAcento.HasValue) ? null : AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorTextoPersonalizado));
            Color colorTexto = Color.FromArgb((textoRgb >> 16) & 255, (textoRgb >> 8) & 255, textoRgb & 255);
            using var brush = new SolidBrush(fondo);
            e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabsActividad.TabPages[e.Index].Text,
                tabsActividad.Font, e.Bounds, colorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void AplicarTemaActividad(bool oscuro)
        {
            var fondo = oscuro ? Color.FromArgb(40, 40, 40) : Color.White;
            var primerPlano = oscuro ? Color.White : Color.FromArgb(29, 55, 86);
            tabsActividad.BackColor = fondo;
            tabsActividad.Invalidate();
            tabsActividad.ForeColor = primerPlano;
            foreach (var pagina in new[] { tabCambios, tabHistorial, tabConsola, tabGraficaCommits })
            {
                pagina.BackColor = fondo;
                pagina.ForeColor = primerPlano;
                pagina.UseVisualStyleBackColor = false;
            }
            lvHistorial.BackColor = fondo;
            lvHistorial.ForeColor = primerPlano;
            txtConsola.BackColor = fondo;
            txtConsola.ForeColor = primerPlano;
            graficaIntegrada?.CambiarTema(oscuro);
        }
    }
}
