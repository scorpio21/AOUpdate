using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAnalizadorCodigo
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel panelCarpeta;
        private FlowLayoutPanel panelAcciones;
        private Label lblCarpeta, lblEstado;
        private TextBox txtCarpeta;
        private Button btnExaminar, btnAnalizar, btnCopiar, btnCerrar;
        private CheckBox chkLinterPhp, chkLinterJs;
        private ComboBox cboRegla;
        private Label lblRegla;
        private ListView listaHallazgos;
        private ColumnHeader colArchivo, colLinea, colRegla, colDescripcion;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            panelCarpeta = new TableLayoutPanel();
            panelAcciones = new FlowLayoutPanel();
            lblCarpeta = new Label(); lblEstado = new Label(); lblRegla = new Label();
            txtCarpeta = new TextBox();
            btnExaminar = new Button(); btnAnalizar = new Button(); btnCopiar = new Button(); btnCerrar = new Button();
            chkLinterPhp = new CheckBox();
            chkLinterJs = new CheckBox();
            cboRegla = new ComboBox();
            listaHallazgos = new ListView();
            colArchivo = new ColumnHeader(); colLinea = new ColumnHeader();
            colRegla = new ColumnHeader(); colDescripcion = new ColumnHeader();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            layoutPrincipal.Controls.Add(panelCarpeta, 0, 0);
            layoutPrincipal.Controls.Add(listaHallazgos, 0, 1);
            layoutPrincipal.Controls.Add(panelAcciones, 0, 2);
            // panelCarpeta
            panelCarpeta.Dock = DockStyle.Fill;
            panelCarpeta.ColumnCount = 3;
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            panelCarpeta.RowCount = 1;
            panelCarpeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelCarpeta.Controls.Add(lblCarpeta, 0, 0);
            panelCarpeta.Controls.Add(txtCarpeta, 1, 0);
            panelCarpeta.Controls.Add(btnExaminar, 2, 0);
            lblCarpeta.Text = "Carpeta:";
            lblCarpeta.AutoSize = true;
            lblCarpeta.Anchor = AnchorStyles.Left;
            txtCarpeta.Dock = DockStyle.Fill;
            txtCarpeta.Margin = new Padding(4, 10, 4, 4);
            txtCarpeta.PlaceholderText = "Selecciona una carpeta de código";
            btnExaminar.Text = "Examinar...";
            btnExaminar.Dock = DockStyle.Fill;
            btnExaminar.Margin = new Padding(4, 7, 4, 8);
            btnExaminar.Click += btnExaminar_Click;
            // listaHallazgos
            listaHallazgos.Dock = DockStyle.Fill;
            listaHallazgos.View = View.Details;
            listaHallazgos.FullRowSelect = true;
            listaHallazgos.MultiSelect = true;
            listaHallazgos.HideSelection = false;
            listaHallazgos.Columns.AddRange(new ColumnHeader[] { colArchivo, colLinea, colRegla, colDescripcion });
            colArchivo.Text = "Archivo"; colArchivo.Width = 320;
            colLinea.Text = "Línea"; colLinea.Width = 75;
            colRegla.Text = "Regla"; colRegla.Width = 175;
            colDescripcion.Text = "Descripción"; colDescripcion.Width = 365;
            listaHallazgos.SelectedIndexChanged += listaHallazgos_SelectedIndexChanged;
            listaHallazgos.DoubleClick += listaHallazgos_DoubleClick;
            // panelAcciones
            panelAcciones.Dock = DockStyle.Fill;
            panelAcciones.WrapContents = false;
            panelAcciones.AutoScroll = true;
            btnAnalizar.Text = "Analizar"; btnAnalizar.Size = new Size(102, 32);
            btnAnalizar.Click += btnAnalizar_Click;
            lblRegla.Text = "Mostrar:"; lblRegla.AutoSize = true; lblRegla.Margin = new Padding(10, 10, 3, 0);
            cboRegla.DropDownStyle = ComboBoxStyle.DropDownList; cboRegla.Width = 170; cboRegla.Margin = new Padding(3, 4, 4, 0);
            cboRegla.SelectedIndexChanged += cboRegla_SelectedIndexChanged;
            chkLinterPhp.Text = "PHP -l (opcional)"; chkLinterPhp.AutoSize = true;
            chkLinterPhp.Margin = new Padding(7, 9, 4, 0);
            chkLinterPhp.Checked = false;
            chkLinterJs.Text = "JS (Node --check)"; chkLinterJs.AutoSize = true;
            chkLinterJs.Margin = new Padding(7, 9, 4, 0);
            chkLinterJs.Checked = false;
            btnCopiar.Text = "Copiar hallazgo"; btnCopiar.Size = new Size(135, 32); btnCopiar.Enabled = false;
            btnCopiar.Click += btnCopiar_Click;
            btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(88, 32);
            btnCerrar.Click += btnCerrar_Click;
            lblEstado.AutoSize = true; lblEstado.Text = "Selecciona una carpeta para analizar.";
            lblEstado.Margin = new Padding(10, 10, 0, 0);
            panelAcciones.Controls.AddRange(new Control[] { btnAnalizar, lblRegla, cboRegla, chkLinterPhp, chkLinterJs, btnCopiar, btnCerrar, lblEstado });
            // FrmAnalizadorCodigo
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 620);
            MinimumSize = new Size(780, 420);
            Controls.Add(layoutPrincipal);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Análisis básico de código — AOUpdate";
            ResumeLayout(false);
        }
    }
}
