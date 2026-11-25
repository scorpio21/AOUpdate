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
        private ComboBoxTemaAnalizador cboRegla, cboGravedad;
        private Label lblGravedad, lblUmbral;
        private NumericUpDown numUmbral;
        private CheckBox chkExcluirDesigner;
        private Label lblRegla, lblLimite;
        private NumericUpDown numLimite;
        private Button btnCancelar, btnExportar, btnResumen, btnRecomendacion, btnCorregir, btnAbrir, btnRestaurar;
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
            lblCarpeta = new Label();
            txtCarpeta = new TextBox();
            btnExaminar = new Button();
            listaHallazgos = new ListView();
            colArchivo = new ColumnHeader();
            colLinea = new ColumnHeader();
            colRegla = new ColumnHeader();
            colGravedad = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            panelAcciones = new TableLayoutPanel();
            panelFiltros = new FlowLayoutPanel();
            btnAnalizar = new Button();
            lblRegla = new Label();
            cboRegla = new ComboBoxTemaAnalizador();
            btnExportar = new Button();
            btnResumen = new Button();
            lblGravedad = new Label();
            cboGravedad = new ComboBoxTemaAnalizador();
            panelOpciones = new FlowLayoutPanel();
            chkLinterCSharp = new CheckBox();
            chkLinterPhp = new CheckBox();
            chkLinterJs = new CheckBox();
            chkEstiloJson = new CheckBox();
            chkExcluirDesigner = new CheckBox();
            lblUmbral = new Label();
            numUmbral = new NumericUpDown();
            panelProgreso = new FlowLayoutPanel();
            lblLimite = new Label();
            numLimite = new NumericUpDown();
            barraProgreso = new ProgressBar();
            btnCancelar = new Button();
            panelResultado = new TableLayoutPanel();
            btnCopiar = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            panelCorrecciones = new FlowLayoutPanel();
            btnRecomendacion = new Button();
            btnCorregir = new Button();
            btnAbrir = new Button();
            btnRestaurar = new Button();
            layoutPrincipal.SuspendLayout();
            panelCarpeta.SuspendLayout();
            panelAcciones.SuspendLayout();
            panelFiltros.SuspendLayout();
            panelOpciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numUmbral).BeginInit();
            panelProgreso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLimite).BeginInit();
            panelResultado.SuspendLayout();
            panelCorrecciones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(panelCarpeta, 0, 0);
            layoutPrincipal.Controls.Add(listaHallazgos, 0, 1);
            layoutPrincipal.Controls.Add(panelAcciones, 0, 2);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 216F));
            layoutPrincipal.Size = new Size(1030, 620);
            layoutPrincipal.TabIndex = 0;
            // 
            // panelCarpeta
            // 
            panelCarpeta.ColumnCount = 3;
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelCarpeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            panelCarpeta.Controls.Add(lblCarpeta, 0, 0);
            panelCarpeta.Controls.Add(txtCarpeta, 1, 0);
            panelCarpeta.Controls.Add(btnExaminar, 2, 0);
            panelCarpeta.Dock = DockStyle.Fill;
            panelCarpeta.Location = new Point(15, 15);
            panelCarpeta.Name = "panelCarpeta";
            panelCarpeta.RowCount = 1;
            panelCarpeta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelCarpeta.Size = new Size(1000, 48);
            panelCarpeta.TabIndex = 0;
            // 
            // lblCarpeta
            // 
            lblCarpeta.Anchor = AnchorStyles.Left;
            lblCarpeta.AutoSize = true;
            lblCarpeta.Location = new Point(3, 16);
            lblCarpeta.Name = "lblCarpeta";
            lblCarpeta.Size = new Size(51, 15);
            lblCarpeta.TabIndex = 0;
            lblCarpeta.Text = "Carpeta:";
            // 
            // txtCarpeta
            // 
            txtCarpeta.Dock = DockStyle.Fill;
            txtCarpeta.Location = new Point(74, 10);
            txtCarpeta.Margin = new Padding(4, 10, 4, 4);
            txtCarpeta.Name = "txtCarpeta";
            txtCarpeta.PlaceholderText = "Selecciona una carpeta de código";
            txtCarpeta.Size = new Size(807, 23);
            txtCarpeta.TabIndex = 1;
            txtCarpeta.TextChanged += OpcionesAnalisis_Changed;
            // 
            // btnExaminar
            // 
            btnExaminar.Dock = DockStyle.Fill;
            btnExaminar.Location = new Point(889, 7);
            btnExaminar.Margin = new Padding(4, 7, 4, 8);
            btnExaminar.Name = "btnExaminar";
            btnExaminar.Size = new Size(107, 33);
            btnExaminar.TabIndex = 2;
            btnExaminar.Text = "Examinar...";
            btnExaminar.Click += btnExaminar_Click;
            // 
            // listaHallazgos
            // 
            listaHallazgos.Columns.AddRange(new ColumnHeader[] { colArchivo, colLinea, colRegla, colGravedad, colDescripcion });
            listaHallazgos.Dock = DockStyle.Fill;
            listaHallazgos.FullRowSelect = true;
            listaHallazgos.Location = new Point(15, 69);
            listaHallazgos.Name = "listaHallazgos";
            listaHallazgos.OwnerDraw = true;
            listaHallazgos.Size = new Size(1000, 320);
            listaHallazgos.TabIndex = 1;
            listaHallazgos.UseCompatibleStateImageBehavior = false;
            listaHallazgos.View = View.Details;
            listaHallazgos.DrawColumnHeader += listaHallazgos_DrawColumnHeader;
            listaHallazgos.DrawItem += listaHallazgos_DrawItem;
            listaHallazgos.DrawSubItem += listaHallazgos_DrawSubItem;
            listaHallazgos.SelectedIndexChanged += listaHallazgos_SelectedIndexChanged;
            listaHallazgos.SizeChanged += listaHallazgos_SizeChanged;
            listaHallazgos.DoubleClick += listaHallazgos_DoubleClick;
            // 
            // colArchivo
            // 
            colArchivo.Text = "Archivo";
            colArchivo.Width = 320;
            // 
            // colLinea
            // 
            colLinea.Text = "Línea";
            colLinea.Width = 75;
            // 
            // colRegla
            // 
            colRegla.Text = "Regla";
            colRegla.Width = 175;
            // 
            // colGravedad
            // 
            colGravedad.Text = "Gravedad";
            colGravedad.Width = 100;
            // 
            // colDescripcion
            // 
            colDescripcion.Text = "Descripción";
            colDescripcion.Width = 365;
            // 
            // panelAcciones
            // 
            panelAcciones.ColumnCount = 1;
            panelAcciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelAcciones.Controls.Add(panelFiltros, 0, 0);
            panelAcciones.Controls.Add(panelOpciones, 0, 1);
            panelAcciones.Controls.Add(panelProgreso, 0, 2);
            panelAcciones.Controls.Add(panelResultado, 0, 4);
            panelAcciones.Controls.Add(panelCorrecciones, 0, 3);
            panelAcciones.Dock = DockStyle.Fill;
            panelAcciones.Location = new Point(12, 392);
            panelAcciones.Margin = new Padding(0);
            panelAcciones.Name = "panelAcciones";
            panelAcciones.RowCount = 5;
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            panelAcciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelAcciones.Size = new Size(1006, 216);
            panelAcciones.TabIndex = 2;
            // 
            // panelFiltros
            // 
            panelFiltros.Controls.Add(btnAnalizar);
            panelFiltros.Controls.Add(lblRegla);
            panelFiltros.Controls.Add(cboRegla);
            panelFiltros.Controls.Add(btnExportar);
            panelFiltros.Controls.Add(btnResumen);
            panelFiltros.Controls.Add(lblGravedad);
            panelFiltros.Controls.Add(cboGravedad);
            panelFiltros.Dock = DockStyle.Fill;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Margin = new Padding(0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(1006, 38);
            panelFiltros.TabIndex = 0;
            panelFiltros.WrapContents = false;
            // 
            // btnAnalizar
            // 
            btnAnalizar.Location = new Point(3, 3);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(102, 32);
            btnAnalizar.TabIndex = 0;
            btnAnalizar.Text = "Analizar";
            btnAnalizar.Click += btnAnalizar_Click;
            // 
            // lblRegla
            // 
            lblRegla.AutoSize = true;
            lblRegla.Location = new Point(118, 10);
            lblRegla.Margin = new Padding(10, 10, 3, 0);
            lblRegla.Name = "lblRegla";
            lblRegla.Size = new Size(51, 15);
            lblRegla.TabIndex = 1;
            lblRegla.Text = "Mostrar:";
            // 
            // cboRegla
            // 
            cboRegla.DrawMode = DrawMode.OwnerDrawFixed;
            cboRegla.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRegla.FlatStyle = FlatStyle.Flat;
            cboRegla.Location = new Point(175, 4);
            cboRegla.Margin = new Padding(3, 4, 4, 0);
            cboRegla.Name = "cboRegla";
            cboRegla.Size = new Size(220, 24);
            cboRegla.TabIndex = 2;
            cboRegla.DrawItem += cboRegla_DrawItem;
            cboRegla.SelectedIndexChanged += cboRegla_SelectedIndexChanged;
            // 
            // btnExportar
            // 
            btnExportar.Enabled = false;
            btnExportar.Location = new Point(402, 3);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(110, 32);
            btnExportar.TabIndex = 3;
            btnExportar.Text = "Exportar CSV";
            btnExportar.Click += btnExportar_Click;
            // 
            // btnResumen
            // 
            btnResumen.Enabled = false;
            btnResumen.Location = new Point(518, 3);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(90, 32);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Resumen";
            btnResumen.Click += btnResumen_Click;
            // 
            // lblGravedad
            // 
            lblGravedad.AutoSize = true;
            lblGravedad.Location = new Point(618, 10);
            lblGravedad.Margin = new Padding(7, 10, 3, 0);
            lblGravedad.Name = "lblGravedad";
            lblGravedad.Size = new Size(60, 15);
            lblGravedad.TabIndex = 5;
            lblGravedad.Text = "Gravedad:";
            // 
            // cboGravedad
            // 
            cboGravedad.DrawMode = DrawMode.OwnerDrawFixed;
            cboGravedad.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGravedad.FlatStyle = FlatStyle.Flat;
            cboGravedad.Location = new Point(684, 4);
            cboGravedad.Margin = new Padding(3, 4, 3, 0);
            cboGravedad.Name = "cboGravedad";
            cboGravedad.Size = new Size(125, 24);
            cboGravedad.TabIndex = 6;
            cboGravedad.DrawItem += cboRegla_DrawItem;
            cboGravedad.SelectedIndexChanged += cboRegla_SelectedIndexChanged;
            // 
            // panelOpciones
            // 
            panelOpciones.Controls.Add(chkLinterCSharp);
            panelOpciones.Controls.Add(chkLinterPhp);
            panelOpciones.Controls.Add(chkLinterJs);
            panelOpciones.Controls.Add(chkEstiloJson);
            panelOpciones.Controls.Add(chkExcluirDesigner);
            panelOpciones.Controls.Add(lblUmbral);
            panelOpciones.Controls.Add(numUmbral);
            panelOpciones.Dock = DockStyle.Fill;
            panelOpciones.Location = new Point(0, 38);
            panelOpciones.Margin = new Padding(0);
            panelOpciones.Name = "panelOpciones";
            panelOpciones.Size = new Size(1006, 38);
            panelOpciones.TabIndex = 1;
            panelOpciones.WrapContents = false;
            // 
            // chkLinterCSharp
            // 
            chkLinterCSharp.AutoSize = true;
            chkLinterCSharp.Location = new Point(7, 9);
            chkLinterCSharp.Margin = new Padding(7, 9, 12, 0);
            chkLinterCSharp.Name = "chkLinterCSharp";
            chkLinterCSharp.Size = new Size(87, 19);
            chkLinterCSharp.TabIndex = 0;
            chkLinterCSharp.Text = "C# (Roslyn)";
            chkLinterCSharp.CheckedChanged += OpcionesAnalisis_Changed;
            // 
            // chkLinterPhp
            // 
            chkLinterPhp.AutoSize = true;
            chkLinterPhp.Location = new Point(113, 9);
            chkLinterPhp.Margin = new Padding(7, 9, 4, 0);
            chkLinterPhp.Name = "chkLinterPhp";
            chkLinterPhp.Size = new Size(117, 19);
            chkLinterPhp.TabIndex = 1;
            chkLinterPhp.Text = "PHP -l (opcional)";
            chkLinterPhp.CheckedChanged += OpcionesAnalisis_Changed;
            // 
            // chkLinterJs
            // 
            chkLinterJs.AutoSize = true;
            chkLinterJs.Location = new Point(241, 9);
            chkLinterJs.Margin = new Padding(7, 9, 4, 0);
            chkLinterJs.Name = "chkLinterJs";
            chkLinterJs.Size = new Size(120, 19);
            chkLinterJs.TabIndex = 2;
            chkLinterJs.Text = "JS (Node --check)";
            chkLinterJs.CheckedChanged += OpcionesAnalisis_Changed;
            // 
            // chkEstiloJson
            // 
            chkEstiloJson.AutoSize = true;
            chkEstiloJson.Location = new Point(372, 9);
            chkEstiloJson.Margin = new Padding(7, 9, 4, 0);
            chkEstiloJson.Name = "chkEstiloJson";
            chkEstiloJson.Size = new Size(85, 19);
            chkEstiloJson.TabIndex = 3;
            chkEstiloJson.Text = "Estilo JSON";
            chkEstiloJson.CheckedChanged += OpcionesAnalisis_Changed;
            // 
            // chkExcluirDesigner
            // 
            chkExcluirDesigner.AutoSize = true;
            chkExcluirDesigner.Location = new Point(468, 9);
            chkExcluirDesigner.Margin = new Padding(7, 9, 4, 0);
            chkExcluirDesigner.Name = "chkExcluirDesigner";
            chkExcluirDesigner.Size = new Size(126, 19);
            chkExcluirDesigner.TabIndex = 4;
            chkExcluirDesigner.Text = "Excluir .Designer.cs";
            chkExcluirDesigner.CheckedChanged += OpcionesAnalisis_Changed;
            // 
            // lblUmbral
            // 
            lblUmbral.AutoSize = true;
            lblUmbral.Location = new Point(605, 9);
            lblUmbral.Margin = new Padding(7, 9, 3, 0);
            lblUmbral.Name = "lblUmbral";
            lblUmbral.Size = new Size(78, 15);
            lblUmbral.TabIndex = 5;
            lblUmbral.Text = "Complejidad:";
            // 
            // numUmbral
            // 
            numUmbral.Location = new Point(689, 5);
            numUmbral.Margin = new Padding(3, 5, 3, 0);
            numUmbral.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numUmbral.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numUmbral.Name = "numUmbral";
            numUmbral.Size = new Size(65, 23);
            numUmbral.TabIndex = 6;
            numUmbral.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numUmbral.ValueChanged += OpcionesAnalisis_Changed;
            // 
            // panelProgreso
            // 
            panelProgreso.Controls.Add(lblLimite);
            panelProgreso.Controls.Add(numLimite);
            panelProgreso.Controls.Add(barraProgreso);
            panelProgreso.Controls.Add(btnCancelar);
            panelProgreso.Dock = DockStyle.Fill;
            panelProgreso.Location = new Point(0, 76);
            panelProgreso.Margin = new Padding(0);
            panelProgreso.Name = "panelProgreso";
            panelProgreso.Size = new Size(1006, 50);
            panelProgreso.TabIndex = 2;
            panelProgreso.WrapContents = false;
            // 
            // lblLimite
            // 
            lblLimite.AutoSize = true;
            lblLimite.Location = new Point(3, 9);
            lblLimite.Margin = new Padding(3, 9, 3, 0);
            lblLimite.Name = "lblLimite";
            lblLimite.Size = new Size(223, 15);
            lblLimite.TabIndex = 0;
            lblLimite.Text = "Máx. archivos por análisis (0 = sin límite):";
            // 
            // numLimite
            // 
            numLimite.Location = new Point(232, 5);
            numLimite.Margin = new Padding(3, 5, 3, 0);
            numLimite.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numLimite.Name = "numLimite";
            numLimite.Size = new Size(80, 23);
            numLimite.TabIndex = 1;
            numLimite.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            numLimite.ValueChanged += OpcionesAnalisis_Changed;
            // 
            // barraProgreso
            // 
            barraProgreso.Location = new Point(321, 5);
            barraProgreso.Margin = new Padding(6, 5, 3, 0);
            barraProgreso.Name = "barraProgreso";
            barraProgreso.Size = new Size(130, 23);
            barraProgreso.TabIndex = 2;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(457, 3);
            btnCancelar.Margin = new Padding(3, 3, 3, 5);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 32);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            btnCancelar.Paint += botonDeshabilitado_Paint;
            // 
            // panelResultado
            // 
            panelResultado.ColumnCount = 3;
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            panelResultado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelResultado.Controls.Add(btnCopiar, 0, 0);
            panelResultado.Controls.Add(btnCerrar, 1, 0);
            panelResultado.Controls.Add(lblEstado, 2, 0);
            panelResultado.Dock = DockStyle.Fill;
            panelResultado.Location = new Point(0, 170);
            panelResultado.Margin = new Padding(0);
            panelResultado.Name = "panelResultado";
            panelResultado.RowCount = 1;
            panelResultado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelResultado.Size = new Size(1006, 46);
            panelResultado.TabIndex = 3;
            // 
            // btnCopiar
            // 
            btnCopiar.Dock = DockStyle.Fill;
            btnCopiar.Enabled = false;
            btnCopiar.Location = new Point(3, 2);
            btnCopiar.Margin = new Padding(3, 2, 7, 8);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(135, 36);
            btnCopiar.TabIndex = 0;
            btnCopiar.Text = "Copiar hallazgo";
            btnCopiar.Click += btnCopiar_Click;
            btnCopiar.Paint += botonDeshabilitado_Paint;
            // 
            // btnCerrar
            // 
            btnCerrar.Dock = DockStyle.Fill;
            btnCerrar.Location = new Point(148, 2);
            btnCerrar.Margin = new Padding(3, 2, 7, 8);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(90, 36);
            btnCerrar.TabIndex = 1;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoEllipsis = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(255, 0);
            lblEstado.Margin = new Padding(10, 0, 0, 6);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(751, 40);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Selecciona una carpeta para analizar.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelCorrecciones
            // 
            panelCorrecciones.Controls.Add(btnRecomendacion);
            panelCorrecciones.Controls.Add(btnCorregir);
            panelCorrecciones.Controls.Add(btnAbrir);
            panelCorrecciones.Controls.Add(btnRestaurar);
            panelCorrecciones.Dock = DockStyle.Fill;
            panelCorrecciones.Location = new Point(0, 126);
            panelCorrecciones.Margin = new Padding(0);
            panelCorrecciones.Name = "panelCorrecciones";
            panelCorrecciones.Size = new Size(1006, 44);
            panelCorrecciones.TabIndex = 4;
            panelCorrecciones.WrapContents = false;
            // 
            // btnRecomendacion
            // 
            btnRecomendacion.Enabled = false;
            btnRecomendacion.Location = new Point(3, 3);
            btnRecomendacion.Name = "btnRecomendacion";
            btnRecomendacion.Size = new Size(145, 32);
            btnRecomendacion.TabIndex = 0;
            btnRecomendacion.Text = "Recomendación";
            btnRecomendacion.Click += btnRecomendacion_Click;
            btnRecomendacion.Paint += botonDeshabilitado_Paint;
            // 
            // btnCorregir
            // 
            btnCorregir.Enabled = false;
            btnCorregir.Location = new Point(154, 3);
            btnCorregir.Name = "btnCorregir";
            btnCorregir.Size = new Size(180, 32);
            btnCorregir.TabIndex = 1;
            btnCorregir.Text = "Vista previa / corregir";
            btnCorregir.Click += btnCorregir_Click;
            btnCorregir.Paint += botonDeshabilitado_Paint;
            // 
            // btnAbrir
            // 
            btnAbrir.Enabled = false;
            btnAbrir.Location = new Point(340, 3);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(110, 32);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir línea";
            btnAbrir.Click += listaHallazgos_DoubleClick;
            btnAbrir.Paint += botonDeshabilitado_Paint;
            // 
            // btnRestaurar
            // 
            btnRestaurar.Enabled = false;
            btnRestaurar.Location = new Point(456, 3);
            btnRestaurar.Name = "btnRestaurar";
            btnRestaurar.Size = new Size(165, 32);
            btnRestaurar.TabIndex = 3;
            btnRestaurar.Text = "Deshacer corrección";
            btnRestaurar.Click += btnRestaurar_Click;
            btnRestaurar.Paint += botonDeshabilitado_Paint;
            // 
            // FrmAnalizadorCodigo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 620);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(940, 460);
            Name = "FrmAnalizadorCodigo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Análisis básico de código — AOUpdate";
            layoutPrincipal.ResumeLayout(false);
            panelCarpeta.ResumeLayout(false);
            panelCarpeta.PerformLayout();
            panelAcciones.ResumeLayout(false);
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelOpciones.ResumeLayout(false);
            panelOpciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numUmbral).EndInit();
            panelProgreso.ResumeLayout(false);
            panelProgreso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLimite).EndInit();
            panelResultado.ResumeLayout(false);
            panelCorrecciones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
