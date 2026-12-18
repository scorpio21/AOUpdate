using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmActualizacion
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private Label lblTitulo;
        private Label lblVersion;
        private Label lblEstado;
        private RichTextBox txtNotas;
        private ProgressBar barraProgreso;
        private FlowLayoutPanel panelBotones;
        private Button btnBuscar;
        private Button btnInstalar;
        private Button btnVerRelease;
        private Button btnCancelar;
        private Button btnOmitir;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmActualizacion));
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            lblVersion = new Label();
            lblEstado = new Label();
            txtNotas = new RichTextBox();
            barraProgreso = new ProgressBar();
            panelBotones = new FlowLayoutPanel();
            btnBuscar = new Button(); btnBuscar.Name = "btnBuscar";
            btnInstalar = new Button(); btnInstalar.Name = "btnInstalar";
            btnVerRelease = new Button(); btnVerRelease.Name = "btnVerRelease";
            btnCancelar = new Button(); btnCancelar.Name = "btnCancelar";
            btnOmitir = new Button(); btnOmitir.Name = "btnOmitir";
            btnCerrar = new Button(); btnCerrar.Name = "btnCerrar";
            layoutPrincipal.SuspendLayout();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(16);
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblVersion, 0, 1);
            layoutPrincipal.Controls.Add(lblEstado, 0, 2);
            layoutPrincipal.Controls.Add(txtNotas, 0, 3);
            layoutPrincipal.Controls.Add(barraProgreso, 0, 4);
            layoutPrincipal.Controls.Add(panelBotones, 0, 5);
            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.Text = "Actualizaciones de AOUpdate";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // lblVersion
            lblVersion.AutoSize = true;
            lblVersion.Dock = DockStyle.Fill;
            lblVersion.Text = "Versión instalada:";
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;
            // lblEstado
            lblEstado.AutoSize = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Text = "Consulta la última versión publicada en GitHub Releases.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // txtNotas
            txtNotas.Dock = DockStyle.Fill;
            txtNotas.BorderStyle = BorderStyle.FixedSingle;
            txtNotas.DetectUrls = false;
            txtNotas.WordWrap = true;
            txtNotas.Font = new Font("Segoe UI", 10F);
            txtNotas.ReadOnly = true;
            txtNotas.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtNotas.Text = "Las actualizaciones requieren una Release publicada en GitHub.\r\nNo se modifica el código fuente del repositorio local.";
            // barraProgreso
            barraProgreso.Dock = DockStyle.Fill;
            barraProgreso.Visible = false;
            // panelBotones
            panelBotones.AutoSize = false;
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.FlowDirection = FlowDirection.LeftToRight;
            panelBotones.WrapContents = false;
            panelBotones.Controls.AddRange(new Control[] { btnBuscar, btnInstalar, btnVerRelease, btnCancelar, btnOmitir, btnCerrar });
            // btnBuscar
            btnBuscar.Size = new Size(108, 32);
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // btnInstalar
            btnInstalar.Size = new Size(155, 32);
            btnInstalar.Text = "Descargar e instalar";
            btnInstalar.Enabled = false;
            btnInstalar.Click += btnInstalar_Click;
            // btnVerRelease
            btnVerRelease.Size = new Size(130, 32);
            btnVerRelease.Text = "Ver en GitHub";
            btnVerRelease.Click += btnVerRelease_Click;
            // btnCancelar
            btnCancelar.Size = new Size(100, 32);
            btnCancelar.Text = "Cancelar";
            btnCancelar.Visible = false;
            btnCancelar.Click += btnCancelar_Click;
            // btnOmitir: solo visible en el aviso automático de inicio
            btnOmitir.Size = new Size(150, 32);
            btnOmitir.Text = "Omitir esta versión";
            btnOmitir.Visible = false;
            btnOmitir.Click += btnOmitir_Click;
            // btnCerrar
            btnCerrar.Size = new Size(100, 32);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // FrmActualizacion
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(710, 430);
            MinimumSize = new Size(635, 360);
            Controls.Add(layoutPrincipal);
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Buscar actualizaciones";
            Name = "FrmActualizacion";
            FormClosing += FrmActualizacion_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            layoutPrincipal.PerformLayout();
            panelBotones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
