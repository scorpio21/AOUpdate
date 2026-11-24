using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAnalizadorCodigo
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel panelCarpeta;
        private TableLayoutPanel panelAcciones;
        private FlowLayoutPanel panelFiltros, panelOpciones;
        private TableLayoutPanel panelResultado;
        private Label lblCarpeta, lblEstado;
        private TextBox txtCarpeta;
        private Button btnExaminar, btnAnalizar, btnCopiar, btnCerrar;
        private CheckBox chkLinterPhp, chkLinterJs, chkLinterCSharp, chkEstiloJson;
        private ComboBoxTemaAnalizador cboRegla;
        private Label lblRegla, lblLimite;
        private NumericUpDown numLimite;
        private Button btnCancelar, btnExportar, btnResumen, btnRecomendacion, btnCorregir;
        private ProgressBar barraProgreso;
        private FlowLayoutPanel panelProgreso, panelCorrecciones;
        private ListView listaHallazgos;
        private ColumnHeader colArchivo, colLinea, colRegla, colGravedad, colDescripcion;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            panelCarpeta = new TableLayoutPanel();
            panelAcciones = new TableLayoutPanel();
            panelFiltros = new FlowLayoutPanel();
            panelOpciones = new FlowLayoutPanel();
            panelResultado = new TableLayoutPanel();
            lblCarpeta = new Label(); lblEstado = new Label(); lblRegla = new Label();
            txtCarpeta = new TextBox();
            btnExaminar = new Button(); btnAnalizar = new Button(); btnCopiar = new Button(); btnCerrar = new Button();
            chkLinterPhp = new CheckBox();
            chkLinterJs = new CheckBox();
            chkLinterCSharp = new CheckBox();
            chkEstiloJson = new CheckBox();
            cboRegla = new ComboBoxTemaAnalizador();
            listaHallazgos = new ListView();
            colArchivo = new ColumnHeader(); colLinea = new ColumnHeader();
            colRegla = new ColumnHeader(); colGravedad = new ColumnHeader(); colDescripcion = new ColumnHeader();
            panelProgreso = new FlowLayoutPanel();
            panelCorrecciones = new FlowLayoutPanel();
            lblLimite = new Label(); numLimite = new NumericUpDown();
            btnCancelar = new Button(); btnExportar = new Button(); btnResumen = new Button();
            barraProgreso = new ProgressBar();
            btnRecomendacion = new Button(); btnCorregir = new Button();
            ((System.ComponentModel.ISupportInitialize)numLimite).BeginInit();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 216F));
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
            listaHallazgos.OwnerDraw = true;
            listaHallazgos.DrawColumnHeader += listaHallazgos_DrawColumnHeader;
            listaHallazgos.DrawItem += listaHallazgos_DrawItem;
            listaHallazgos.DrawSubItem += listaHallazgos_DrawSubItem;
            listaHallazgos.FullRowSelect = true;
            listaHallazgos.MultiSelect = true;
            listaHallazgos.HideSelection = false;
            listaHallazgos.Columns.AddRange(new ColumnHeader[] { colArchivo, colLinea, colRegla, colGravedad, colDescripcion });
            colArchivo.Text = "Archivo"; colArchivo.Width = 320;
            colLinea.Text = "Línea"; colLinea.Width = 75;
            colRegla.Text = "Regla"; colRegla.Width = 175;
            colGravedad.Text = "Gravedad"; colGravedad.Width = 100;
            colDescripcion.Text = "Descripción"; colDescripcion.Width = 365;
            listaHallazgos.SelectedIndexChanged += listaHallazgos_SelectedIndexChanged;
            listaHallazgos.DoubleClick += listaHallazgos_DoubleClick;
            listaHallazgos.SizeChanged += listaHallazgos_SizeChanged;
            // panelAcciones: filtros, opciones y estado en filas independientes
            panelAcciones.Dock = DockStyle.Fill;
            panelAcciones.Margin = new Padding(0);
            panelAcciones.ColumnCount = 1;
            panelAcciones.RowCount = 5;
            panelAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelAcciones.Controls.Add(panelFiltros, 0, 0);
            panelAcciones.Controls.Add(panelOpciones, 0, 1);
            panelAcciones.Controls.Add(panelProgreso, 0, 2);
            panelAcciones.Controls.Add(panelResultado, 0, 4);
            panelAcciones.Controls.Add(panelCorrecciones, 0, 3);
            // Primera fila: opciones de análisis
            panelFiltros.Dock = DockStyle.Fill;
            panelFiltros.Margin = new Padding(0);
            panelFiltros.WrapContents = false;
            panelFiltros.AutoScroll = false;
            btnAnalizar.Text = "Analizar";
            btnAnalizar.Size = new Size(102, 32);
            btnAnalizar.Click += btnAnalizar_Click;
            lblRegla.Text = "Mostrar:";
            lblRegla.AutoSize = true;
            lblRegla.Margin = new Padding(10, 10, 3, 0);
            cboRegla.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRegla.Width = 220;
            cboRegla.FlatStyle = FlatStyle.Flat;
            cboRegla.DrawMode = DrawMode.OwnerDrawFixed;
            cboRegla.DrawItem += cboRegla_DrawItem;
            cboRegla.Margin = new Padding(3, 4, 4, 0);
            cboRegla.SelectedIndexChanged += cboRegla_SelectedIndexChanged;
            chkLinterPhp.Text = "PHP -l (opcional)";
            chkLinterPhp.AutoSize = true;
            chkLinterPhp.Margin = new Padding(7, 9, 4, 0);
            chkLinterPhp.Checked = false;
            chkLinterJs.Text = "JS (Node --check)";
            chkLinterJs.AutoSize = true;
            chkLinterJs.Margin = new Padding(7, 9, 4, 0);
            chkLinterJs.Checked = false;
            panelFiltros.Controls.AddRange(new Control[] { btnAnalizar, lblRegla, cboRegla });
            // Segunda fila: opciones independientes, sin solaparse con los filtros
            panelOpciones.Dock = DockStyle.Fill;
            panelOpciones.Margin = new Padding(0);
            panelOpciones.WrapContents = false;
            panelOpciones.AutoScroll = false;
            chkLinterCSharp.Text = "C# (Roslyn)";
            chkLinterCSharp.AutoSize = true;
            chkLinterCSharp.Margin = new Padding(7, 9, 12, 0);
            chkEstiloJson.Text = "Estilo JSON";
            chkEstiloJson.AutoSize = true;
            chkEstiloJson.Margin = new Padding(7, 9, 4, 0);
            panelOpciones.Controls.AddRange(new Control[] { chkLinterCSharp, chkLinterPhp, chkLinterJs, chkEstiloJson });
            // Tercera fila: límite, progreso y cancelación
            panelProgreso.Dock = DockStyle.Fill;
            panelProgreso.Margin = new Padding(0);
            panelProgreso.WrapContents = false;
            lblLimite.Text = "Máx. archivos por análisis (0 = sin límite):";
            lblLimite.AutoSize = true;
            lblLimite.Margin = new Padding(3, 9, 3, 0);
            numLimite.Minimum = 0;
            numLimite.Maximum = 1000000;
            numLimite.Value = 2000;
            numLimite.Width = 80;
            numLimite.Margin = new Padding(3, 5, 3, 0);
            barraProgreso.Width = 130;
            barraProgreso.Height = 23;
            barraProgreso.Margin = new Padding(6, 5, 3, 0);
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(90, 32);
            btnCancelar.Margin = new Padding(3, 3, 3, 5);
            btnCancelar.Enabled = false;
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.Paint += botonDeshabilitado_Paint;
            panelProgreso.Controls.AddRange(new Control[] { lblLimite, numLimite, barraProgreso, btnCancelar });
            btnExportar.Text = "Exportar CSV";
            btnExportar.Size = new Size(110, 32);
            btnExportar.Enabled = false;
            btnExportar.Click += btnExportar_Click;
            btnResumen.Text = "Resumen";
            btnResumen.Size = new Size(90, 32);
            btnResumen.Enabled = false;
            btnResumen.Click += btnResumen_Click;
            panelFiltros.Controls.AddRange(new Control[] { btnExportar, btnResumen });
            // Cuarta fila: recomendaciones y corrección individual
            panelCorrecciones.Dock = DockStyle.Fill;
            panelCorrecciones.Margin = Padding.Empty;
            panelCorrecciones.WrapContents = false;
            btnRecomendacion.Text = "Recomendación";
            btnRecomendacion.Size = new Size(145, 32);
            btnRecomendacion.Enabled = false;
            btnRecomendacion.Click += btnRecomendacion_Click;
            btnRecomendacion.Paint += botonDeshabilitado_Paint;
            btnCorregir.Text = "Vista previa / corregir";
            btnCorregir.Size = new Size(180, 32);
            btnCorregir.Enabled = false;
            btnCorregir.Click += btnCorregir_Click;
            btnCorregir.Paint += botonDeshabilitado_Paint;
            panelCorrecciones.Controls.AddRange(new Control[] { btnRecomendacion, btnCorregir });
            // Quinta fila: acciones y resumen, con espacio flexible para el mensaje
            panelResultado.Dock = DockStyle.Fill;
            panelResultado.Margin = new Padding(0);
            panelResultado.ColumnCount = 3;
            panelResultado.RowCount = 1;
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelResultado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            btnCopiar.Text = "Copiar hallazgo";
            btnCopiar.Dock = DockStyle.Fill;
            btnCopiar.Margin = new Padding(3, 2, 7, 8);
            btnCopiar.Enabled = false;
            btnCopiar.Click += btnCopiar_Click;
            btnCopiar.Paint += botonDeshabilitado_Paint;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Dock = DockStyle.Fill;
            btnCerrar.Margin = new Padding(3, 2, 7, 8);
            btnCerrar.Click += btnCerrar_Click;
            lblEstado.Text = "Selecciona una carpeta para analizar.";
            lblEstado.AutoSize = false;
            lblEstado.AutoEllipsis = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Margin = new Padding(10, 0, 0, 6);
            panelResultado.Controls.Add(btnCopiar, 0, 0);
            panelResultado.Controls.Add(btnCerrar, 1, 0);
            panelResultado.Controls.Add(lblEstado, 2, 0);
            // FrmAnalizadorCodigo
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 620);
            MinimumSize = new Size(850, 460);
            Controls.Add(layoutPrincipal);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Análisis básico de código — AOUpdate";
            ((System.ComponentModel.ISupportInitialize)numLimite).EndInit();
            ResumeLayout(false);
        }
    }
}
