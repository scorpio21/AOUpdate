#nullable enable annotations
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmEstadisticas : Form
    {
        private readonly string repositorio;
        private readonly bool oscuro;
        private CancellationTokenSource? operacion;
        private GitRepositoryStatistics.Summary? resumen;
        private bool cerrarPendiente;

        public FrmEstadisticas(string rutaRepositorio, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            repositorio = rutaRepositorio;
            oscuro = modoOscuro;
            AplicarTema();
            TemaControlesOscuro.Aplicar(this, oscuro);
            Shown += async (_, _) => await CargarAsync();
        }

        private void AplicarTema()
        {
            var fondo = oscuro ? Color.FromArgb(30, 30, 32) : Color.FromArgb(245, 247, 250);
            var superficie = oscuro ? Color.FromArgb(43, 43, 47) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(30, 40, 55);
            BackColor = fondo;
            ForeColor = texto;
            foreach (var c in new Control[] { layoutPrincipal, layoutGraficos, barraAcciones,
                lblTitulo, lblDescripcion, lblMetricas, lblAutores, lblMeses, lblEstado })
            { c.BackColor = fondo; c.ForeColor = texto; }
            foreach (var panel in new[] { graficoAutores, graficoMeses })
            { panel.BackColor = superficie; panel.ForeColor = texto; }
            foreach (var boton in new[] { btnActualizar, btnCancelar, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(64, 64, 70) : Color.FromArgb(227, 235, 243);
                boton.ForeColor = texto;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(97, 97, 100) : Color.FromArgb(187, 194, 203);
            }
        }

        private async Task CargarAsync()
        {
            if (operacion != null) return;
            using var cts = new CancellationTokenSource();
            operacion = cts;
            btnActualizar.Enabled = false;
            btnCancelar.Enabled = true;
            btnCancelar.Visible = true;
            lblEstado.Text = "Leyendo estadísticas del historial local...";
            try
            {
                var resultado = await GitProcessRunner.RunAsync(repositorio, cts.Token,
                    "log", "--all", "--date=short", "--max-count=2000",
                    "--pretty=format:%H%x1f%an%x1f%ae%x1f%ad%x1f%P%x1e");
                if (resultado.ExitCode != 0)
                    throw new InvalidOperationException(string.IsNullOrWhiteSpace(resultado.Error)
                        ? "No se ha podido consultar git log." : resultado.Error);
                var commits = GitRepositoryStatistics.Parse(resultado.Output);
                resumen = GitRepositoryStatistics.Calculate(commits, DateTime.Today);
                lblMetricas.Text = $"Commits: {resumen.Total:N0}     Autores: {resumen.AuthorsCount:N0}     " +
                                   $"Merges: {resumen.MergeCount:N0}     Días activos: {resumen.ActiveDays:N0}";
                lblEstado.Text = $"{resumen.Total} commits analizados · datos locales, sin conexión ni fetch" +
                    (resumen.Total == 2000 ? " · límite de 2.000 alcanzado" : "") + ".";
                graficoAutores.Invalidate();
                graficoMeses.Invalidate();
            }
            catch (OperationCanceledException) { lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex)
            {
                lblEstado.Text = "No se pudieron calcular las estadísticas.";
                FrmDialogoTematico.Mostrar(this, ex.Message, "Estadísticas Git", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                operacion = null;
                btnActualizar.Enabled = true;
                btnCancelar.Enabled = false;
                btnCancelar.Visible = false;
                if (cerrarPendiente) Close();
            }
        }

        private void graficos_Resize(object sender, EventArgs e)
        { graficoAutores.Invalidate(); graficoMeses.Invalidate(); }

        private void graficoAutores_Paint(object sender, PaintEventArgs e)
        {
            Preparar(e.Graphics);
            if (resumen == null || resumen.Total == 0) { DibujarVacio(e.Graphics); return; }
            var datos = resumen.Authors.Take(10).ToArray();
            int h = graficoAutores.ClientSize.Height, w = graficoAutores.ClientSize.Width;
            if (h < 80 || w < 160) return;
            int fila = Math.Max(24, (h - 25) / Math.Max(1, datos.Length));
            int anchoMax = Math.Max(12, w - 188);
            int maximo = Math.Max(1, datos.Max(a => a.Count));
            using var fuente = new Font("Segoe UI", 9F);
            using var tinta = new SolidBrush(ForeColor);
            using var azul = new SolidBrush(oscuro ? Color.FromArgb(86, 174, 241) : Color.FromArgb(47, 118, 194));
            for (int i = 0; i < datos.Length; i++)
            {
                int y = 15 + i * fila;
                if (y + 24 > h) break;
                string nombre = datos[i].Name.Length > 17 ? datos[i].Name.Substring(0, 16) + "…" : datos[i].Name;
                e.Graphics.DrawString(nombre, fuente, tinta, 10, y + 2);
                float longitud = anchoMax * datos[i].Count / (float)maximo;
                e.Graphics.FillRectangle(azul, 145, y + 4, longitud, 15);
                e.Graphics.DrawString(datos[i].Count.ToString(), fuente, tinta, 150 + longitud, y + 2);
            }
        }

        private void graficoMeses_Paint(object sender, PaintEventArgs e)
        {
            Preparar(e.Graphics);
            if (resumen == null) { DibujarVacio(e.Graphics); return; }
            int w = graficoMeses.ClientSize.Width, h = graficoMeses.ClientSize.Height;
            if (w < 140 || h < 110) return;
            const int left = 40, right = 15, top = 32, bottom = 50;
            float ancho = w - left - right, alto = h - top - bottom;
            int maximo = Math.Max(1, resumen.Months.Max(m => m.Count));
            using var fuente = new Font("Segoe UI", 8F);
            using var tinta = new SolidBrush(ForeColor);
            using var linea = new Pen(oscuro ? Color.FromArgb(86, 174, 241) : Color.FromArgb(47, 118, 194), 2.2F);
            using var puntos = new SolidBrush(linea.Color);
            using var eje = new Pen(oscuro ? Color.FromArgb(100, 100, 107) : Color.FromArgb(190, 190, 195));
            e.Graphics.DrawLine(eje, left, top, left, top + alto);
            e.Graphics.DrawLine(eje, left, top + alto, left + ancho, top + alto);
            e.Graphics.DrawString(maximo.ToString(), fuente, tinta, 5, top - 9);
            e.Graphics.DrawString("0", fuente, tinta, 22, top + alto - 8);
            PointF? anterior = null;
            for (int i = 0; i < 12; i++)
            {
                var dato = resumen.Months[i];
                float x = left + ancho * i / 11F;
                float y = top + alto * (1F - dato.Count / (float)maximo);
                if (anterior.HasValue) e.Graphics.DrawLine(linea, anterior.Value, new PointF(x, y));
                e.Graphics.FillEllipse(puntos, x - 4, y - 4, 8, 8);
                if (i % 2 == 0 || i == 11)
                    e.Graphics.DrawString(dato.Month.ToString("MM/yy"), fuente, tinta, x - 18, top + alto + 10);
                anterior = new PointF(x, y);
            }
        }

        private void Preparar(Graphics g)
        { g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit; }
        private void DibujarVacio(Graphics g)
        {
            using var tinta = new SolidBrush(ForeColor);
            g.DrawString("Sin datos de commits.", Font, tinta, 14, 18);
        }
        private async void btnActualizar_Click(object sender, EventArgs e) => await CargarAsync();
        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void FrmEstadisticas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (operacion == null) return;
            e.Cancel = true;
            cerrarPendiente = true;
            operacion.Cancel();
        }
    }
}
