using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAuditoria
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private FlowLayoutPanel filtros;
        private Label lblDesde, lblHasta, lblRepo, lblOperacion, lblResultado, lblEstado;
        private CheckBox chkFechas;
        private DateTimePicker fechaDesde, fechaHasta;
        private TextBox txtRepo;
        private ComboBox cboOperacion, cboResultado;
        private ListView lista;
        private ColumnHeader colFecha, colRepositorio, colOperacion, colResultado;
        private FlowLayoutPanel botones;
        private Button btnAplicar, btnActualizar, btnExportar, btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel(); filtros = new FlowLayoutPanel(); botones = new FlowLayoutPanel();
            lblDesde = new Label(); lblHasta = new Label(); lblRepo = new Label();
            lblOperacion = new Label(); lblResultado = new Label(); lblEstado = new Label();
            chkFechas = new CheckBox(); fechaDesde = new DateTimePicker(); fechaHasta = new DateTimePicker();
            txtRepo = new TextBox(); cboOperacion = new ComboBox(); cboResultado = new ComboBox();
            lista = new ListView(); colFecha = new ColumnHeader(); colRepositorio = new ColumnHeader();
            colOperacion = new ColumnHeader(); colResultado = new ColumnHeader();
            btnAplicar = new Button(); btnActualizar = new Button(); btnExportar = new Button(); btnCerrar = new Button();
            SuspendLayout();
            layout.Dock = DockStyle.Fill; layout.Padding = new Padding(12); layout.RowCount = 3; layout.ColumnCount = 1;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layout.Controls.Add(filtros, 0, 0); layout.Controls.Add(lista, 0, 1); layout.Controls.Add(botones, 0, 2);
            filtros.Dock = DockStyle.Fill; filtros.WrapContents = true; filtros.AutoScroll = true;
            chkFechas.Text = "Filtrar fechas"; chkFechas.AutoSize = true; chkFechas.Margin = new Padding(4, 9, 8, 4);
            chkFechas.CheckedChanged += chkFechas_CheckedChanged;
            lblDesde.Text = "Desde"; lblDesde.AutoSize = true; lblDesde.Margin = new Padding(4, 10, 4, 4);
            fechaDesde.Format = DateTimePickerFormat.Short; fechaDesde.Width = 110; fechaDesde.Enabled = false;
            lblHasta.Text = "Hasta"; lblHasta.AutoSize = true; lblHasta.Margin = new Padding(10, 10, 4, 4);
            fechaHasta.Format = DateTimePickerFormat.Short; fechaHasta.Width = 110; fechaHasta.Enabled = false;
            lblRepo.Text = "Repositorio"; lblRepo.AutoSize = true; lblRepo.Margin = new Padding(10, 10, 4, 4);
            txtRepo.Width = 170; txtRepo.PlaceholderText = "Filtrar ruta";
            lblOperacion.Text = "Operación"; lblOperacion.AutoSize = true; lblOperacion.Margin = new Padding(10, 10, 4, 4);
            cboOperacion.DropDownStyle = ComboBoxStyle.DropDownList; cboOperacion.Width = 125;
            lblResultado.Text = "Resultado"; lblResultado.AutoSize = true; lblResultado.Margin = new Padding(10, 10, 4, 4);
            cboResultado.DropDownStyle = ComboBoxStyle.DropDownList; cboResultado.Width = 120;
            filtros.Controls.AddRange(new Control[] { chkFechas, lblDesde, fechaDesde, lblHasta, fechaHasta, lblRepo, txtRepo,
                lblOperacion, cboOperacion, lblResultado, cboResultado });
            lista.Dock = DockStyle.Fill; lista.View = View.Details; lista.FullRowSelect = true;
            lista.HideSelection = false; lista.MultiSelect = false;
            lista.Columns.AddRange(new ColumnHeader[] { colFecha, colRepositorio, colOperacion, colResultado });
            colFecha.Text = "Fecha"; colFecha.Width = 160; colRepositorio.Text = "Repositorio"; colRepositorio.Width = 420;
            colOperacion.Text = "Operación"; colOperacion.Width = 130; colResultado.Text = "Resultado"; colResultado.Width = 125;
            botones.Dock = DockStyle.Fill; botones.WrapContents = false;
            btnAplicar.Text = "Filtrar"; btnAplicar.Size = new Size(98, 32); btnAplicar.Click += btnAplicar_Click;
            btnActualizar.Text = "Actualizar"; btnActualizar.Size = new Size(110, 32); btnActualizar.Click += btnActualizar_Click;
            btnExportar.Text = "Exportar CSV"; btnExportar.Size = new Size(125, 32); btnExportar.Click += btnExportar_Click;
            btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(95, 32); btnCerrar.Click += btnCerrar_Click;
            lblEstado.AutoSize = true; lblEstado.Text = "Auditoría local"; lblEstado.Margin = new Padding(12, 10, 0, 0);
            botones.Controls.AddRange(new Control[] { btnAplicar, btnActualizar, btnExportar, btnCerrar, lblEstado });
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1020, 620); MinimumSize = new Size(730, 450);
            Controls.Add(layout); StartPosition = FormStartPosition.CenterParent; Text = "Auditoría de operaciones Git — AOUpdate";
            ResumeLayout(false);
        }
    }
}
