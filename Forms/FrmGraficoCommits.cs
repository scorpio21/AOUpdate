#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmGraficoCommits : Form
    {
        private const int AltoFila = 38;
        private const int Margen = 28;
        private const int AnchoCarril = 24;
        private readonly string repositorio;
        private bool oscuro;
        private bool retirado;
        private CancellationTokenSource? operacion;
        private List<GitVisualCommit> commits = new List<GitVisualCommit>();
        private string? shaSeleccionado;
        private int solicitudDetalles;
        private bool cerrarPendiente;

        public FrmGraficoCommits(string rutaRepositorio, bool temaOscuro, bool integrado = false)
        {
            InitializeComponent();
            IconosPersonalizadosVentana.Registrar(this);
            repositorio = rutaRepositorio;
            oscuro = temaOscuro;
            AplicarTema();
            if (integrado)
            {
                TopLevel = false;
                FormBorderStyle = FormBorderStyle.None;
                MinimumSize = Size.Empty;
                Dock = DockStyle.Fill;
                btnCerrar.Visible = false;
                lblTitulo.Visible = false;
                layoutPrincipal.RowStyles[0].Height = 0;
                layoutPrincipal.Padding = new Padding(3);
                layoutPrincipal.RowStyles[1].Height = 28;
                splitContenido.Panel1MinSize = 100;
                splitContenido.Panel2MinSize = 100;
            }
            else Shown += async (_, _) => await CargarAsync();
        }

        internal void CambiarTema(bool temaOscuro)
        {
            oscuro = temaOscuro;
            AplicarTema();
        }

        internal void Retirar()
        {
            Dispose();
        }

        private void AplicarTema()
        {
            var fondo = oscuro ? Color.FromArgb(30, 30, 32) : SystemColors.Control;
            var superficie = oscuro ? Color.FromArgb(43, 43, 47) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            BackColor = fondo;
            ForeColor = texto;
            foreach (var etiqueta in new[] { lblTitulo, lblDescripcion, lblDetalles, lblEstado })
            { etiqueta.BackColor = fondo; etiqueta.ForeColor = texto; }
            layoutPrincipal.BackColor = fondo;
            barraAcciones.BackColor = fondo;
            splitContenido.BackColor = fondo;
            panelGrafico.BackColor = superficie;
            lienzoGrafico.BackColor = superficie;
            txtDetalles.BackColor = superficie;
            txtDetalles.ForeColor = texto;
            foreach (var boton in new[] { btnActualizar, btnCopiarSha, btnCancelar, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(64, 64, 70) : Color.FromArgb(237, 237, 237);
                boton.ForeColor = texto;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(96, 96, 100) : Color.FromArgb(190, 190, 195);
            }
            TemaControlesOscuro.AplicarNativos(this, oscuro);
            lienzoGrafico.Invalidate();
        }

        internal async Task CargarAsync()
        {
            if (operacion != null || retirado || IsDisposed) return;
            using var cts = new CancellationTokenSource();
            operacion = cts;
            btnActualizar.Enabled = false;
            btnCancelar.Enabled = true;
            btnCancelar.Visible = true;
            btnCopiarSha.Enabled = false;
            shaSeleccionado = null;
            solicitudDetalles++;
            txtDetalles.Clear();
            lblEstado.Text = "Leyendo el historial local...";
            try
            {
                var resultado = await GitProcessRunner.RunAsync(repositorio, cts.Token,
                    "log", "--all", "--topo-order", "--date=short", "--max-count=200",
                    "--pretty=format:%H%x1f%P%x1f%ad%x1f%an%x1f%s%x1f%d");
                if (retirado || IsDisposed) return;
                cts.Token.ThrowIfCancellationRequested();
                if (resultado.ExitCode != 0)
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(resultado.Error)
                        ? "No se ha podido leer el historial Git." : resultado.Error);
                commits = GitVisualGraph.Parsear(resultado.Output);
                int maxCarril = commits.Count == 0 ? 0 : commits.Max(c => c.Lane);
                int ancho = Math.Max(panelGrafico.ClientSize.Width - 20, 690 + maxCarril * AnchoCarril);
                lienzoGrafico.Size = new Size(ancho, Math.Max(panelGrafico.ClientSize.Height - 4, Margen * 2 + commits.Count * AltoFila));
                panelGrafico.AutoScrollPosition = Point.Empty;
                lienzoGrafico.Invalidate();
                lblEstado.Text = $"{commits.Count} commits · gráfico local (sin fetch).";
                if (commits.Count > 0) await SeleccionarAsync(commits[0]);
            }
            catch (OperationCanceledException) { if (!retirado && !IsDisposed) lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex)
            {
                if (retirado || IsDisposed) return;
                lblEstado.Text = "Error al consultar Git.";
                FrmDialogoTematico.Mostrar(this, ex.Message, "Gráfico de commits", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                operacion = null;
                if (!retirado && !IsDisposed)
                {
                    btnActualizar.Enabled = true;
                    btnCancelar.Enabled = false;
                    btnCancelar.Visible = false;
                    if (cerrarPendiente) Close();
                }
            }
        }

        private void lienzoGrafico_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            var fondo = oscuro ? Color.FromArgb(43, 43, 47) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(38, 38, 42);
            var atenuado = oscuro ? Color.Silver : Color.DimGray;
            g.Clear(fondo);
            if (commits.Count == 0)
            {
                using var pincel = new SolidBrush(atenuado);
                g.DrawString("No hay commits que mostrar.", Font, pincel, 24, 24);
                return;
            }
            var posiciones = new Dictionary<string, Point>();
            for (int i = 0; i < commits.Count; i++)
                posiciones[commits[i].Sha] = new Point(Margen + commits[i].Lane * AnchoCarril, Margen + i * AltoFila);
            var paleta = new[] { Color.FromArgb(65, 165, 245), Color.FromArgb(235, 154, 52),
                Color.FromArgb(94, 190, 135), Color.FromArgb(188, 128, 235), Color.FromArgb(227, 99, 143) };
            // Dibujar relaciones padre-hijo reales, incluidos merges (varios padres).
            foreach (var c in commits)
            {
                var origen = posiciones[c.Sha];
                foreach (var parent in c.Parents)
                {
                    if (!posiciones.TryGetValue(parent, out var destino)) continue;
                    using var pluma = new Pen(paleta[c.Lane % paleta.Length], 2F);
                    if (origen.X == destino.X) g.DrawLine(pluma, origen, destino);
                    else
                    {
                        // Curva suave entre carriles (sin caracteres ASCII).
                        int dy = Math.Max(12, Math.Min(28, (destino.Y - origen.Y) / 2));
                        g.DrawBezier(pluma, origen, new Point(origen.X, origen.Y + dy),
                            new Point(destino.X, destino.Y - dy), destino);
                    }
                }
            }
            using var letra = new Font("Segoe UI", 9F, FontStyle.Regular);
            using var letraDestacada = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var pincelTexto = new SolidBrush(texto);
            using var pincelAtenuado = new SolidBrush(atenuado);
            int maxCarril = commits.Max(c => c.Lane);
            int xTexto = Math.Max(200, Margen + (maxCarril + 1) * AnchoCarril + 16);
            for (int i = 0; i < commits.Count; i++)
            {
                var c = commits[i];
                var pos = posiciones[c.Sha];
                bool seleccionado = c.Sha == shaSeleccionado;
                if (seleccionado)
                {
                    using var fondoFila = new SolidBrush(oscuro ? Color.FromArgb(55, 70, 88) : Color.FromArgb(222, 237, 251));
                    g.FillRectangle(fondoFila, 0, pos.Y - 17, lienzoGrafico.Width, AltoFila - 2);
                }
                using var relleno = new SolidBrush(paleta[c.Lane % paleta.Length]);
                using var borde = new Pen(oscuro ? Color.WhiteSmoke : Color.White, 1.5F);
                g.FillEllipse(relleno, pos.X - 6, pos.Y - 6, 12, 12);
                g.DrawEllipse(borde, pos.X - 6, pos.Y - 6, 12, 12);
                // Una columna estable deja legible el mensaje incluso con varios carriles.
                string descripcion = c.Sha.Substring(0, 8) + "   " + c.Asunto;
                g.DrawString(descripcion, seleccionado ? letraDestacada : letra, pincelTexto, xTexto, pos.Y - 13);
                if (!string.IsNullOrWhiteSpace(c.Referencias))
                    g.DrawString(c.Referencias, letra, pincelAtenuado, xTexto, pos.Y + 3);
            }
        }

        private async void lienzoGrafico_MouseClick(object sender, MouseEventArgs e)
        {
            int fila = (int)Math.Round((e.Y - Margen) / (double)AltoFila);
            if (fila < 0 || fila >= commits.Count) return;
            await SeleccionarAsync(commits[fila]);
        }

        private async Task SeleccionarAsync(GitVisualCommit commit)
        {
            shaSeleccionado = commit.Sha;
            btnCopiarSha.Enabled = true;
            lienzoGrafico.Invalidate();
            int solicitud = ++solicitudDetalles;
            txtDetalles.Text = "Consultando commit " + commit.Sha.Substring(0, 8) + "...";
            try
            {
                var resultado = await GitProcessRunner.RunAsync(repositorio, CancellationToken.None,
                    "show", "--no-patch", "--format=fuller", commit.Sha);
                if (solicitud != solicitudDetalles || IsDisposed) return;
                txtDetalles.Text = resultado.ExitCode == 0 ? resultado.Output : resultado.Error;
            }
            catch (Exception ex)
            {
                if (solicitud == solicitudDetalles && !IsDisposed) txtDetalles.Text = ex.Message;
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e) => await CargarAsync();
        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCopiarSha_Click(object sender, EventArgs e)
        { if (!string.IsNullOrEmpty(shaSeleccionado)) Clipboard.SetText(shaSeleccionado); }
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void FrmGraficoCommits_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion == null) return;
            e.Cancel = true;
            cerrarPendiente = true;
            operacion.Cancel();
        }
    }
}
