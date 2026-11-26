using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Threading;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmDetalleRevision : Form
    {
        private readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private readonly bool oscuro;
        private readonly bool gitLab;
        private readonly string servidor;
        private readonly string proyecto;
        private readonly string token;
        private readonly int numero;
        private CancellationTokenSource operacion;
        private IReadOnlyList<ReviewDiscussionApi.Entrada> entradas = Array.Empty<ReviewDiscussionApi.Entrada>();

        public FrmDetalleRevision(bool oscuro, bool gitLab, string servidor, string proyecto,
            int numero, string token, string titulo)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            this.oscuro = oscuro;
            this.gitLab = gitLab;
            this.servidor = servidor;
            this.proyecto = proyecto;
            this.numero = numero;
            this.token = token;
            lblTitulo.Text = $"#{numero} · {titulo}";
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (Control c in new Control[] { layout, lblTitulo, filaBotones, lblEstado })
            { c.BackColor = fondo; c.ForeColor = texto; }
            listaEntradas.BackColor = panel; listaEntradas.ForeColor = texto;
            txtComentario.BackColor = panel; txtComentario.ForeColor = texto;
            foreach (Button boton in new[] { btnActualizar, btnPublicar, btnCancelar, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                boton.ForeColor = texto;
            }
            Shown += async (_, __) => await ConsultarAsync();
        }

        // Establecer la distancia solo cuando WinForms haya calculado el tamaño real.
        // En InitializeComponent el SplitContainer todavía puede ser demasiado pequeño.
        protected override void OnShown(EventArgs e)
        {
            // Evitar el acoplamiento durante InitializeComponent: WinForms puede
            // calcular temporalmente una altura cero y lanzar InvalidOperationException.
            separador.Dock = DockStyle.Fill;
            int disponible = separador.ClientSize.Height
                - separador.SplitterWidth - separador.Panel2MinSize;

            if (disponible >= separador.Panel1MinSize)
            {
                separador.SplitterDistance = Math.Clamp(
                    260, separador.Panel1MinSize, disponible);
            }

            base.OnShown(e);
        }

        private async System.Threading.Tasks.Task ConsultarAsync()
        {
            if (operacion != null) return;
            var actual = new CancellationTokenSource();
            operacion = actual;
            btnActualizar.Enabled = false;
            btnPublicar.Enabled = false;
            btnCancelar.Enabled = true;
            try
            {
                lblEstado.Text = "Consultando comentarios y revisiones...";
                var datos = await ReviewDiscussionApi.ConsultarAsync(http, gitLab, servidor,
                    proyecto, numero, token, actual.Token);
                entradas = datos;
                listaEntradas.BeginUpdate();
                try
                {
                    listaEntradas.Items.Clear();
                    txtComentario.Clear();
                    for (int i = 0; i < entradas.Count; i++)
                    {
                        var e = entradas[i];
                        var fila = new ListViewItem(e.Tipo) { Tag = i };
                        fila.SubItems.Add(e.Autor);
                        fila.SubItems.Add(e.Estado);
                        fila.SubItems.Add(e.Fecha?.LocalDateTime.ToString("g") ?? "");
                        listaEntradas.Items.Add(fila);
                    }
                }
                finally { listaEntradas.EndUpdate(); }
                lblEstado.Text = $"{entradas.Count} entradas encontradas. Solo lectura.";
            }
            catch (OperationCanceledException) { lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex) when (ex is ArgumentException or FormatException or HttpRequestException or System.Threading.Tasks.TaskCanceledException)
            {
                lblEstado.Text = "No se pudieron consultar las entradas.";
                MessageBox.Show(this, ex.Message, "Comentarios y revisiones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                operacion = null;
                actual.Dispose();
                btnActualizar.Enabled = true;
                btnPublicar.Enabled = true;
                btnCancelar.Enabled = false;
            }
        }
        private void listaEntradas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listaEntradas.SelectedItems.Count == 0 || listaEntradas.SelectedItems[0].Tag is not int i ||
                i < 0 || i >= entradas.Count) { txtComentario.Clear(); return; }
            var entrada = entradas[i];
            txtComentario.Text = string.IsNullOrWhiteSpace(entrada.Texto)
                ? "(Sin comentario de texto)" : entrada.Texto;
        }
        private async void btnPublicar_Click(object sender, EventArgs e)
        {
            if (operacion != null) return;
            if (string.IsNullOrWhiteSpace(token))
            {
                MessageBox.Show(this, "Para publicar necesitas un token con permisos de escritura.\nVuelve a abrir el visor e introduce el token.",
                    "Autenticación requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var ventana = new FrmPublicarRevision(oscuro, gitLab, servidor, proyecto, numero, token);
            if (ReviewNavigation.Mostrar(this, ventana) == DialogResult.OK && ventana.Publicado)
                await ConsultarAsync();
        }
        private async void btnActualizar_Click(object sender, EventArgs e) => await ConsultarAsync();
        private void btnCancelar_Click(object sender, EventArgs e) => operacion?.Cancel();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (operacion != null) { operacion.Cancel(); e.Cancel = true; return; }
            base.OnFormClosing(e);
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            http.Dispose(); base.OnFormClosed(e);
        }
    }
}
