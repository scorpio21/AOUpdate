using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmEstadisticas
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel layoutGraficos;
        private FlowLayoutPanel barraAcciones;
        private Label lblTitulo;
        private Label lblDescripcion;
        private Label lblMetricas;
        private Label lblAutores;
        private Label lblMeses;
        private Label lblEstado;
        private Panel graficoAutores;
        private Panel graficoMeses;
        private Button btnActualizar;
        private Button btnCancelar;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEstadisticas));
            layoutPrincipal = new TableLayoutPanel();
            layoutGraficos = new TableLayoutPanel();
            barraAcciones = new FlowLayoutPanel();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            lblMetricas = new Label();
            lblAutores = new Label();
            lblMeses = new Label();
            lblEstado = new Label();
            graficoAutores = new Panel();
            graficoMeses = new Panel();
            btnActualizar = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            layoutPrincipal.SuspendLayout();
            layoutGraficos.SuspendLayout();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // Contenedor principal: elementos editables en el diseñador.
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(18, 12, 18, 12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 7;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblDescripcion, 0, 1);
            layoutPrincipal.Controls.Add(lblMetricas, 0, 2);
            layoutPrincipal.Controls.Add(layoutGraficos, 0, 4);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 5);
            layoutPrincipal.Controls.Add(lblEstado, 0, 6);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Text = "Estadísticas del repositorio";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Text = "Historial Git local de todas las ramas (máximo 2.000 commits; sin fetch).";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            lblMetricas.Name = "lblMetricas";
            lblMetricas.Dock = DockStyle.Fill;
            lblMetricas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMetricas.Text = "Commits: —     Autores: —     Merges: —     Días activos: —";
            lblMetricas.TextAlign = ContentAlignment.MiddleLeft;
            // Dos gráficos redimensionables sin SplitContainer (evita problemas en EndInit).
            layoutGraficos.Name = "layoutGraficos";
            layoutGraficos.Dock = DockStyle.Fill;
            layoutGraficos.ColumnCount = 2;
            layoutGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutGraficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutGraficos.RowCount = 2;
            layoutGraficos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutGraficos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGraficos.Controls.Add(lblAutores, 0, 0);
            layoutGraficos.Controls.Add(lblMeses, 1, 0);
            layoutGraficos.Controls.Add(graficoAutores, 0, 1);
            layoutGraficos.Controls.Add(graficoMeses, 1, 1);
            lblAutores.Name = "lblAutores";
            lblAutores.Text = "Commits por autor (10 principales)";
            lblAutores.Dock = DockStyle.Fill;
            lblAutores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMeses.Name = "lblMeses";
            lblMeses.Text = "Actividad mensual (12 meses)";
            lblMeses.Dock = DockStyle.Fill;
            lblMeses.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            graficoAutores.Name = "graficoAutores";
            graficoAutores.Dock = DockStyle.Fill;
            graficoAutores.Margin = new Padding(0, 0, 8, 0);
            graficoAutores.BorderStyle = BorderStyle.FixedSingle;
            graficoAutores.Paint += graficoAutores_Paint;
            graficoAutores.Resize += graficos_Resize;
            graficoMeses.Name = "graficoMeses";
            graficoMeses.Dock = DockStyle.Fill;
            graficoMeses.Margin = new Padding(8, 0, 0, 0);
            graficoMeses.BorderStyle = BorderStyle.FixedSingle;
            graficoMeses.Paint += graficoMeses_Paint;
            graficoMeses.Resize += graficos_Resize;
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.WrapContents = false;
            barraAcciones.Padding = new Padding(0, 6, 0, 0);
            barraAcciones.Controls.AddRange(new Control[] { btnActualizar, btnCancelar, btnCerrar });
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Text = "Actualizar";
            btnActualizar.Size = new Size(110, 30);
            btnActualizar.Click += btnActualizar_Click;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar Git";
            btnCancelar.Size = new Size(115, 30);
            btnCancelar.Enabled = false;
            btnCancelar.Visible = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(90, 30);
            btnCerrar.Click += btnCerrar_Click;
            lblEstado.Name = "lblEstado";
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Text = "Listo.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // FrmEstadisticas
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 635);
            MinimumSize = new Size(810, 500);
            StartPosition = FormStartPosition.CenterParent;
            Name = "FrmEstadisticas";
            Text = "AOUpdate · Estadísticas Git";
            Controls.Add(layoutPrincipal);
            FormClosing += FrmEstadisticas_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            layoutGraficos.ResumeLayout(false);
            barraAcciones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
