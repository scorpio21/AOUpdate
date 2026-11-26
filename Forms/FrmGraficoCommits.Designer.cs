using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmGraficoCommits
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private FlowLayoutPanel barraAcciones;
        private SplitContainer splitContenido;
        private Label lblTitulo;
        private Label lblDescripcion;
        private Label lblDetalles;
        private Label lblEstado;
        private Panel panelGrafico;
        private PictureBox lienzoGrafico;
        private RichTextBox txtDetalles;
        private Button btnActualizar;
        private Button btnCopiarSha;
        private Button btnCancelar;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                retirado = true;
                solicitudDetalles++;
                operacion?.Cancel();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGraficoCommits));
            layoutPrincipal = new TableLayoutPanel();
            barraAcciones = new FlowLayoutPanel();
            splitContenido = new SplitContainer();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            lblDetalles = new Label();
            lblEstado = new Label();
            panelGrafico = new Panel();
            lienzoGrafico = new PictureBox();
            txtDetalles = new RichTextBox();
            btnActualizar = new Button();
            btnCopiarSha = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            layoutPrincipal.SuspendLayout();
            barraAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContenido).BeginInit();
            splitContenido.Panel1.SuspendLayout();
            splitContenido.Panel2.SuspendLayout();
            splitContenido.SuspendLayout();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(15, 12, 15, 12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 5;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblDescripcion, 0, 1);
            layoutPrincipal.Controls.Add(splitContenido, 0, 2);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 3);
            layoutPrincipal.Controls.Add(lblEstado, 0, 4);
            // titulo
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Text = "Gráfico de commits — ramas y merges";
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Text = "Historial local de todas las ramas (máximo 200 commits). Selecciona un SHA para ver los detalles.";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            // splitContenido
            splitContenido.Name = "splitContenido";
            splitContenido.Dock = DockStyle.Fill;
            // Tamaño inicial válido durante EndInit, antes del layout del formulario.
            splitContenido.Size = new Size(1014, 420);
            splitContenido.Orientation = Orientation.Vertical;
            splitContenido.SplitterWidth = 6;
            splitContenido.Panel1MinSize = 250;
            splitContenido.Panel2MinSize = 210;
            splitContenido.SplitterDistance = 650;
            splitContenido.Panel1.Controls.Add(panelGrafico);
            splitContenido.Panel2.Controls.Add(txtDetalles);
            splitContenido.Panel2.Controls.Add(lblDetalles);
            // Área gráfica desplazable (ambos controles son editables en el diseñador)
            panelGrafico.Name = "panelGrafico";
            panelGrafico.Dock = DockStyle.Fill;
            panelGrafico.AutoScroll = true;
            panelGrafico.BorderStyle = BorderStyle.FixedSingle;
            panelGrafico.Controls.Add(lienzoGrafico);
            lienzoGrafico.Name = "lienzoGrafico";
            lienzoGrafico.Location = new Point(0, 0);
            lienzoGrafico.Size = new Size(1500, 420);
            lienzoGrafico.BackColor = Color.White;
            lienzoGrafico.Paint += lienzoGrafico_Paint;
            lienzoGrafico.MouseClick += lienzoGrafico_MouseClick;
            // detalles
            lblDetalles.Name = "lblDetalles";
            lblDetalles.Dock = DockStyle.Top;
            lblDetalles.Height = 28;
            lblDetalles.Text = "  Detalles del commit";
            lblDetalles.TextAlign = ContentAlignment.MiddleLeft;
            txtDetalles.Name = "txtDetalles";
            txtDetalles.Dock = DockStyle.Fill;
            txtDetalles.ReadOnly = true;
            txtDetalles.WordWrap = true;
            txtDetalles.Font = new Font("Consolas", 9F);
            txtDetalles.ScrollBars = RichTextBoxScrollBars.Vertical;
            // acciones
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.FlowDirection = FlowDirection.LeftToRight;
            barraAcciones.WrapContents = false;
            barraAcciones.Padding = new Padding(0, 5, 0, 0);
            barraAcciones.Controls.AddRange(new Control[] { btnActualizar, btnCopiarSha, btnCancelar, btnCerrar });
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Text = "Actualizar";
            btnActualizar.Size = new Size(108, 31);
            btnActualizar.Click += btnActualizar_Click;
            btnCopiarSha.Name = "btnCopiarSha";
            btnCopiarSha.Text = "Copiar SHA";
            btnCopiarSha.Size = new Size(112, 31);
            btnCopiarSha.Enabled = false;
            btnCopiarSha.Click += btnCopiarSha_Click;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar Git";
            btnCancelar.Size = new Size(116, 31);
            btnCancelar.Enabled = false;
            btnCancelar.Visible = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(90, 31);
            btnCerrar.Click += btnCerrar_Click;
            lblEstado.Name = "lblEstado";
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Text = "Listo.";
            // formulario
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 620);
            MinimumSize = new Size(790, 440);
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Gráfico de commits";
            Name = "FrmGraficoCommits";
            Controls.Add(layoutPrincipal);
            FormClosing += FrmGraficoCommits_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            barraAcciones.ResumeLayout(false);
            splitContenido.Panel1.ResumeLayout(false);
            splitContenido.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContenido).EndInit();
            splitContenido.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
