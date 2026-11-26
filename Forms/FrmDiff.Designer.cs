using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmDiff
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitPrincipal;
        private ListView lstArchivos;
        private ColumnHeader colEstado;
        private ColumnHeader colArchivo;
        private RichTextBox txtDiff;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel layoutCabecera;
        private Panel panelInformacion;
        private FlowLayoutPanel panelHerramientas;
        private Label lblTitulo;
        private CheckBox chkAjustarLineas;
        private Button btnRecargar;
        private Button btnCerrar;
        private Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDiff));
            splitPrincipal = new SplitContainer();
            lstArchivos = new ListView();
            colEstado = new ColumnHeader();
            colArchivo = new ColumnHeader();
            txtDiff = new RichTextBox();
            layoutPrincipal = new TableLayoutPanel();
            layoutCabecera = new TableLayoutPanel();
            panelInformacion = new Panel();
            panelHerramientas = new FlowLayoutPanel();
            lblTitulo = new Label();
            chkAjustarLineas = new CheckBox();
            btnRecargar = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).BeginInit();
            splitPrincipal.Panel1.SuspendLayout();
            splitPrincipal.Panel2.SuspendLayout();
            splitPrincipal.SuspendLayout();
            layoutPrincipal.SuspendLayout();
            layoutCabecera.SuspendLayout();
            panelInformacion.SuspendLayout();
            panelHerramientas.SuspendLayout();
            SuspendLayout();
            //
            // splitPrincipal
            //
            splitPrincipal.Dock = DockStyle.Fill;
            splitPrincipal.Margin = new Padding(0);
            splitPrincipal.Location = new Point(0, 54);
            splitPrincipal.Name = "splitPrincipal";
            splitPrincipal.Panel1.Controls.Add(lstArchivos);
            splitPrincipal.Panel2.Controls.Add(txtDiff);
            splitPrincipal.Size = new Size(980, 526);
            splitPrincipal.SplitterDistance = 310;
            splitPrincipal.TabIndex = 1;
            //
            // lstArchivos
            //
            lstArchivos.Columns.AddRange(new ColumnHeader[] { colEstado, colArchivo });
            lstArchivos.Dock = DockStyle.Fill;
            lstArchivos.FullRowSelect = true;
            lstArchivos.HideSelection = false;
            lstArchivos.MultiSelect = false;
            lstArchivos.Name = "lstArchivos";
            lstArchivos.View = View.Details;
            lstArchivos.SelectedIndexChanged += lstArchivos_SelectedIndexChanged;
            colEstado.Text = "Estado";
            colEstado.Width = 65;
            colArchivo.Text = "Archivo";
            colArchivo.Width = 225;
            //
            // txtDiff
            //
            txtDiff.Dock = DockStyle.Fill;
            txtDiff.Font = new Font("Consolas", 10F);
            txtDiff.Name = "txtDiff";
            txtDiff.ReadOnly = true;
            txtDiff.WordWrap = true;
            txtDiff.ScrollBars = RichTextBoxScrollBars.Both;
            txtDiff.Text = "Selecciona un archivo para ver sus diferencias.";
            //
            // layoutPrincipal: two permanent rows prevent the diff pane from covering the toolbar.
            //
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 2;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(layoutCabecera, 0, 0);
            layoutPrincipal.Controls.Add(splitPrincipal, 0, 1);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Margin = new Padding(0);
            layoutPrincipal.Padding = new Padding(0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Size = new Size(980, 580);
            //
            // layoutCabecera: fixed-width tools at right; flexible information at left.
            //
            layoutCabecera.ColumnCount = 2;
            layoutCabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            layoutCabecera.RowCount = 1;
            layoutCabecera.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutCabecera.Controls.Add(panelInformacion, 0, 0);
            layoutCabecera.Controls.Add(panelHerramientas, 1, 0);
            layoutCabecera.Dock = DockStyle.Fill;
            layoutCabecera.Margin = new Padding(0);
            layoutCabecera.Name = "layoutCabecera";
            //
            // panelInformacion
            //
            panelInformacion.Controls.Add(lblTitulo);
            panelInformacion.Controls.Add(lblEstado);
            panelInformacion.Dock = DockStyle.Fill;
            panelInformacion.Margin = new Padding(0);
            panelInformacion.Name = "panelInformacion";
            //
            // panelHerramientas
            //
            panelHerramientas.Controls.Add(chkAjustarLineas);
            panelHerramientas.Controls.Add(btnRecargar);
            panelHerramientas.Controls.Add(btnCerrar);
            panelHerramientas.Dock = DockStyle.Fill;
            panelHerramientas.FlowDirection = FlowDirection.LeftToRight;
            panelHerramientas.WrapContents = false;
            panelHerramientas.Margin = new Padding(0);
            panelHerramientas.Size = new Size(350, 54);
            panelHerramientas.Name = "panelHerramientas";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Diferencias locales (sin modificar archivos)";
            //
            // chkAjustarLineas
            //
            chkAjustarLineas.AutoSize = false;
            chkAjustarLineas.Margin = new Padding(2, 12, 4, 0);
            chkAjustarLineas.Size = new Size(120, 28);
            chkAjustarLineas.Name = "chkAjustarLineas";
            chkAjustarLineas.Text = "Ajustar líneas";
            chkAjustarLineas.Checked = true;
            chkAjustarLineas.UseVisualStyleBackColor = true;
            chkAjustarLineas.CheckedChanged += chkAjustarLineas_CheckedChanged;
            //
            // btnRecargar
            //
            btnRecargar.Margin = new Padding(0, 10, 5, 0);
            btnRecargar.Size = new Size(96, 30);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Text = "Actualizar";
            btnRecargar.Click += btnRecargar_Click;
            //
            // btnCerrar
            //
            btnCerrar.Margin = new Padding(0, 10, 0, 0);
            btnCerrar.Size = new Size(96, 30);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.DialogResult = DialogResult.Cancel;
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(12, 32);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Cargando...";
            //
            // FrmDiff
            //
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 580);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(760, 420);
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = btnCerrar;
            Name = "FrmDiff";
            Text = "AOUpdate - Ver diferencias";
            splitPrincipal.Panel1.ResumeLayout(false);
            splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitPrincipal).EndInit();
            splitPrincipal.ResumeLayout(false);
            panelHerramientas.ResumeLayout(false);
            layoutCabecera.ResumeLayout(false);
            panelInformacion.ResumeLayout(false);
            panelInformacion.PerformLayout();
            layoutPrincipal.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
