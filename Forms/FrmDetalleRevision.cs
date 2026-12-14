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
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            this.oscuro = oscuro;
            this.gitLab = gitLab;
            this.servidor = servidor;
            this.proyecto = proyecto;
            this.numero = numero;
            this.token = token;
            lblTitulo.Text = $"#{numero} · {titulo}";
            foreach (Button boton in new[] { btnActualizar, btnPublicar, btnCancelar, btnCerrar }) boton.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            listaEntradas.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
            listaEntradas.ForeColor = ForeColor;
            txtComentario.ScrollBars = ScrollBars.Vertical;
            btnPublicar.Enabled = !string.IsNullOrWhiteSpace(token);
            ayuda.SetToolTip(btnActualizar, "Consulta de nuevo los comentarios y revisiones del servidor.", "Actualizar");
            ayuda.SetToolTip(btnPublicar, "Abre el editor para publicar un comentario o revisión previa confirmación.", "Publicar");
            ayuda.SetToolTip(btnCancelar, "Cancela la consulta en curso.", "Cancelar consulta");
            ayuda.SetToolTip(btnCerrar, "Cierra el detalle de la solicitud.", "Cerrar");
            ConfigurarEstadoInferior();
            Shown += async (_, __) => await ConsultarAsync();
        }

        private void ConfigurarEstadoInferior()
        {
            // Exclusivamente en ejecución, sin alterar los recursos del diseñador.
            layout.SuspendLayout();
            filaBotones.Controls.Remove(lblEstado);
            filaBotones.WrapContents = true;
            filaBotones.AutoSize = true;
            filaBotones.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.RowStyles[2].SizeType = SizeType.AutoSize;
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            lblEstado.AutoSize = false;
            lblEstado.AutoEllipsis = false;
            lblEstado.UseMnemonic = false;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Margin = new Padding(3, 4, 3, 3);
            layout.Controls.Add(lblEstado, 0, 3);
            layout.ResumeLayout(true);
            lblEstado.TextChanged += (_, _) => AjustarAlturaEstado();
            lblEstado.SizeChanged += (_, _) => AjustarAlturaEstado();
            lblEstado.FontChanged += (_, _) => AjustarAlturaEstado();
            Shown += (_, _) => AjustarAlturaEstado();
            AjustarAlturaEstado();
        }

        private void AjustarAlturaEstado()
        {
            if (lblEstado.Width <= 0 || layout.RowStyles.Count < 4) return;
            var medida = TextRenderer.MeasureText(lblEstado.Text, lblEstado.Font,
                new Size(lblEstado.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            float altura = Math.Max(lblEstado.Font.Height, medida.Height) + lblEstado.Margin.Vertical + 4F * DeviceDpi / 96F;
            if (Math.Abs(layout.RowStyles[3].Height - altura) > 0.5F)
                layout.RowStyles[3].Height = altura;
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
                ColumnasAdaptables.Actualizar(listaEntradas);
                lblEstado.Text = $"{entradas.Count} entradas encontradas. " + (string.IsNullOrWhiteSpace(token) ? "Sin token para publicar." : "Selecciona una entrada para leerla o pulsa Publicar.");
            }
            catch (OperationCanceledException) { lblEstado.Text = "Consulta cancelada."; }
            catch (Exception ex) when (ex is ArgumentException or FormatException or HttpRequestException or System.Threading.Tasks.TaskCanceledException)
            {
                lblEstado.Text = "No se pudieron consultar las entradas.";
                FrmDialogoTematico.Mostrar(this, ex.Message, "Comentarios y revisiones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                operacion = null;
                actual.Dispose();
                btnActualizar.Enabled = true;
                btnPublicar.Enabled = !string.IsNullOrWhiteSpace(token);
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
                FrmDialogoTematico.Mostrar(this, "Para publicar necesitas un token con permisos de escritura.\nVuelve a abrir el visor e introduce el token.",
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
