using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmEditorTema
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private Label lblTitulo;
        private Label lblDescripcion;
        private TableLayoutPanel tablaPaleta;
        private Label lblAcento;
        private Label lblFondo;
        private Label lblPanel;
        private Label lblTexto;
        private Button btnAcento;
        private Button btnFondo;
        private Button btnPanel;
        private Button btnTexto;
        private Label lblImagen;
        private TextBox txtImagen;
        private Button btnImagen;
        private Button btnQuitarImagen;
        private Panel panelMuestra;
        private Label lblMuestra;
        private Label lblAviso;
        private FlowLayoutPanel barraBotones;
        private Button btnPredeterminado;
        private Button btnGuardar;
        private Button btnCancelar;
        private TableLayoutPanel barraPerfiles;
        private Label lblPerfiles;
        private ComboBox cboPerfiles;
        private TextBox txtNombrePerfil;
        private Button btnGuardarPerfil;
        private Button btnCargarPerfil;
        private Button btnEliminarPerfil;
        private ColorDialog dialogoColor;
        private OpenFileDialog dialogoImagen;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEditorTema));
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            lblDescripcion = new Label();
            tablaPaleta = new TableLayoutPanel();
            lblAcento = new Label();
            lblFondo = new Label();
            lblPanel = new Label();
            lblTexto = new Label();
            btnAcento = new Button();
            btnFondo = new Button();
            btnPanel = new Button();
            btnTexto = new Button();
            lblImagen = new Label();
            txtImagen = new TextBox();
            btnImagen = new Button();
            panelMuestra = new Panel();
            lblMuestra = new Label();
            lblAviso = new Label();
            barraPerfiles = new TableLayoutPanel();
            lblPerfiles = new Label();
            txtNombrePerfil = new TextBox();
            cboPerfiles = new ComboBox();
            btnGuardarPerfil = new Button();
            btnCargarPerfil = new Button();
            btnEliminarPerfil = new Button();
            barraBotones = new FlowLayoutPanel();
            btnPredeterminado = new Button();
            btnQuitarImagen = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            dialogoColor = new ColorDialog();
            dialogoImagen = new OpenFileDialog();
            layoutPrincipal.SuspendLayout();
            tablaPaleta.SuspendLayout();
            panelMuestra.SuspendLayout();
            barraPerfiles.SuspendLayout();
            barraBotones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblDescripcion, 0, 1);
            layoutPrincipal.Controls.Add(tablaPaleta, 0, 2);
            layoutPrincipal.Controls.Add(panelMuestra, 0, 3);
            layoutPrincipal.Controls.Add(lblAviso, 0, 4);
            layoutPrincipal.Controls.Add(barraPerfiles, 0, 5);
            layoutPrincipal.Controls.Add(barraBotones, 0, 6);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(20);
            layoutPrincipal.RowCount = 7;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 194F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Size = new Size(790, 650);
            layoutPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(23, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(744, 44);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Editor completo de colores y fondo";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Location = new Point(23, 64);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(744, 51);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Personaliza el acento, el fondo, los paneles, el texto y una imagen JPG/PNG. Los colores poco legibles se corrigen automáticamente.";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tablaPaleta
            // 
            tablaPaleta.ColumnCount = 3;
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 136F));
            tablaPaleta.Controls.Add(lblAcento, 0, 0);
            tablaPaleta.Controls.Add(lblFondo, 0, 1);
            tablaPaleta.Controls.Add(lblPanel, 0, 2);
            tablaPaleta.Controls.Add(lblTexto, 0, 3);
            tablaPaleta.Controls.Add(btnAcento, 1, 0);
            tablaPaleta.Controls.Add(btnFondo, 1, 1);
            tablaPaleta.Controls.Add(btnPanel, 1, 2);
            tablaPaleta.Controls.Add(btnTexto, 1, 3);
            tablaPaleta.Controls.Add(lblImagen, 0, 4);
            tablaPaleta.Controls.Add(txtImagen, 1, 4);
            tablaPaleta.Controls.Add(btnImagen, 2, 4);
            tablaPaleta.Dock = DockStyle.Fill;
            tablaPaleta.Location = new Point(23, 118);
            tablaPaleta.Name = "tablaPaleta";
            tablaPaleta.RowCount = 5;
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tablaPaleta.Size = new Size(744, 188);
            tablaPaleta.TabIndex = 2;
            // 
            // lblAcento
            // 
            lblAcento.Dock = DockStyle.Fill;
            lblAcento.Location = new Point(3, 0);
            lblAcento.Name = "lblAcento";
            lblAcento.Size = new Size(106, 34);
            lblAcento.TabIndex = 0;
            lblAcento.Text = "Acento";
            lblAcento.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFondo
            // 
            lblFondo.Dock = DockStyle.Fill;
            lblFondo.Location = new Point(3, 34);
            lblFondo.Name = "lblFondo";
            lblFondo.Size = new Size(106, 34);
            lblFondo.TabIndex = 1;
            lblFondo.Text = "Fondo";
            lblFondo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPanel
            // 
            lblPanel.Dock = DockStyle.Fill;
            lblPanel.Location = new Point(3, 68);
            lblPanel.Name = "lblPanel";
            lblPanel.Size = new Size(106, 34);
            lblPanel.TabIndex = 2;
            lblPanel.Text = "Paneles";
            lblPanel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTexto
            // 
            lblTexto.Dock = DockStyle.Fill;
            lblTexto.Location = new Point(3, 102);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(106, 34);
            lblTexto.TabIndex = 3;
            lblTexto.Text = "Texto";
            lblTexto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAcento
            // 
            btnAcento.Dock = DockStyle.Fill;
            btnAcento.FlatStyle = FlatStyle.Flat;
            btnAcento.Location = new Point(112, 2);
            btnAcento.Margin = new Padding(0, 2, 4, 2);
            btnAcento.Name = "btnAcento";
            btnAcento.Size = new Size(502, 30);
            btnAcento.TabIndex = 4;
            btnAcento.Click += btnAcento_Click;
            // 
            // btnFondo
            // 
            btnFondo.Dock = DockStyle.Fill;
            btnFondo.FlatStyle = FlatStyle.Flat;
            btnFondo.Location = new Point(112, 36);
            btnFondo.Margin = new Padding(0, 2, 4, 2);
            btnFondo.Name = "btnFondo";
            btnFondo.Size = new Size(502, 30);
            btnFondo.TabIndex = 5;
            btnFondo.Click += btnFondo_Click;
            // 
            // btnPanel
            // 
            btnPanel.Dock = DockStyle.Fill;
            btnPanel.FlatStyle = FlatStyle.Flat;
            btnPanel.Location = new Point(112, 70);
            btnPanel.Margin = new Padding(0, 2, 4, 2);
            btnPanel.Name = "btnPanel";
            btnPanel.Size = new Size(502, 30);
            btnPanel.TabIndex = 6;
            btnPanel.Click += btnPanel_Click;
            // 
            // btnTexto
            // 
            btnTexto.Dock = DockStyle.Fill;
            btnTexto.FlatStyle = FlatStyle.Flat;
            btnTexto.Location = new Point(112, 104);
            btnTexto.Margin = new Padding(0, 2, 4, 2);
            btnTexto.Name = "btnTexto";
            btnTexto.Size = new Size(502, 30);
            btnTexto.TabIndex = 7;
            btnTexto.Click += btnTexto_Click;
            // 
            // lblImagen
            // 
            lblImagen.Dock = DockStyle.Fill;
            lblImagen.Location = new Point(3, 136);
            lblImagen.Name = "lblImagen";
            lblImagen.Size = new Size(106, 52);
            lblImagen.TabIndex = 8;
            lblImagen.Text = "Imagen fondo";
            lblImagen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtImagen
            // 
            txtImagen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtImagen.Location = new Point(112, 143);
            txtImagen.Margin = new Padding(0, 7, 4, 6);
            txtImagen.Name = "txtImagen";
            txtImagen.ReadOnly = true;
            txtImagen.Size = new Size(502, 23);
            txtImagen.TabIndex = 9;
            // 
            // btnImagen
            // 
            btnImagen.Dock = DockStyle.Fill;
            btnImagen.Location = new Point(621, 139);
            btnImagen.Name = "btnImagen";
            btnImagen.Size = new Size(130, 46);
            btnImagen.TabIndex = 10;
            btnImagen.Text = "Buscar imagen...";
            btnImagen.Click += btnImagen_Click;
            // 
            // panelMuestra
            // 
            panelMuestra.BorderStyle = BorderStyle.FixedSingle;
            panelMuestra.Controls.Add(lblMuestra);
            panelMuestra.Dock = DockStyle.Fill;
            panelMuestra.Location = new Point(20, 316);
            panelMuestra.Margin = new Padding(0, 7, 0, 7);
            panelMuestra.Name = "panelMuestra";
            panelMuestra.Size = new Size(750, 74);
            panelMuestra.TabIndex = 3;
            // 
            // lblMuestra
            // 
            lblMuestra.Dock = DockStyle.Fill;
            lblMuestra.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMuestra.Location = new Point(0, 0);
            lblMuestra.Name = "lblMuestra";
            lblMuestra.Size = new Size(748, 72);
            lblMuestra.TabIndex = 0;
            lblMuestra.Text = "Vista previa · AOUpdate";
            lblMuestra.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAviso
            // 
            lblAviso.Dock = DockStyle.Fill;
            lblAviso.Location = new Point(23, 397);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(744, 61);
            lblAviso.TabIndex = 4;
            lblAviso.Text = "La imagen se dibuja en las zonas libres del formulario. Los paneles mantienen fondos opacos para conservar la lectura.";
            lblAviso.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // barraPerfiles
            // 
            barraPerfiles.ColumnCount = 5;
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            barraPerfiles.Controls.Add(lblPerfiles, 0, 0);
            barraPerfiles.Controls.Add(txtNombrePerfil, 0, 1);
            barraPerfiles.Controls.Add(cboPerfiles, 1, 1);
            barraPerfiles.Controls.Add(btnGuardarPerfil, 2, 1);
            barraPerfiles.Controls.Add(btnCargarPerfil, 3, 1);
            barraPerfiles.Controls.Add(btnEliminarPerfil, 4, 1);
            barraPerfiles.Dock = DockStyle.Fill;
            barraPerfiles.Location = new Point(23, 461);
            barraPerfiles.Name = "barraPerfiles";
            barraPerfiles.RowCount = 2;
            barraPerfiles.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            barraPerfiles.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            barraPerfiles.Size = new Size(744, 76);
            barraPerfiles.TabIndex = 5;
            // 
            // lblPerfiles
            // 
            barraPerfiles.SetColumnSpan(lblPerfiles, 5);
            lblPerfiles.Dock = DockStyle.Fill;
            lblPerfiles.Location = new Point(3, 0);
            lblPerfiles.Name = "lblPerfiles";
            lblPerfiles.Size = new Size(738, 23);
            lblPerfiles.TabIndex = 0;
            lblPerfiles.Text = "PERFILES DE TEMAS · introduce un nombre o selecciona uno guardado";
            lblPerfiles.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombrePerfil
            // 
            txtNombrePerfil.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNombrePerfil.Location = new Point(3, 26);
            txtNombrePerfil.MaxLength = 48;
            txtNombrePerfil.Name = "txtNombrePerfil";
            txtNombrePerfil.PlaceholderText = "Nombre del tema";
            txtNombrePerfil.Size = new Size(276, 23);
            txtNombrePerfil.TabIndex = 1;
            // 
            // cboPerfiles
            // 
            cboPerfiles.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPerfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPerfiles.Location = new Point(285, 26);
            cboPerfiles.Name = "cboPerfiles";
            cboPerfiles.Size = new Size(157, 23);
            cboPerfiles.TabIndex = 2;
            cboPerfiles.SelectedIndexChanged += cboPerfiles_SelectedIndexChanged;
            // 
            // btnGuardarPerfil
            // 
            btnGuardarPerfil.Dock = DockStyle.Fill;
            btnGuardarPerfil.Location = new Point(448, 26);
            btnGuardarPerfil.Name = "btnGuardarPerfil";
            btnGuardarPerfil.Size = new Size(118, 47);
            btnGuardarPerfil.TabIndex = 3;
            btnGuardarPerfil.Text = "Guardar tema";
            btnGuardarPerfil.Click += btnGuardarPerfil_Click;
            // 
            // btnCargarPerfil
            // 
            btnCargarPerfil.Dock = DockStyle.Fill;
            btnCargarPerfil.Location = new Point(552, 26);
            btnCargarPerfil.Name = "btnCargarPerfil";
            btnCargarPerfil.Size = new Size(90, 47);
            btnCargarPerfil.TabIndex = 4;
            btnCargarPerfil.Text = "Cargar";
            btnCargarPerfil.Click += btnCargarPerfil_Click;
            // 
            // btnEliminarPerfil
            // 
            btnEliminarPerfil.Dock = DockStyle.Fill;
            btnEliminarPerfil.Location = new Point(648, 26);
            btnEliminarPerfil.Name = "btnEliminarPerfil";
            btnEliminarPerfil.Size = new Size(93, 47);
            btnEliminarPerfil.TabIndex = 5;
            btnEliminarPerfil.Text = "Eliminar";
            btnEliminarPerfil.Click += btnEliminarPerfil_Click;
            // 
            // barraBotones
            // 
            barraBotones.Controls.Add(btnPredeterminado);
            barraBotones.Controls.Add(btnQuitarImagen);
            barraBotones.Controls.Add(btnGuardar);
            barraBotones.Controls.Add(btnCancelar);
            barraBotones.Dock = DockStyle.Fill;
            barraBotones.Location = new Point(23, 543);
            barraBotones.Name = "barraBotones";
            barraBotones.Size = new Size(744, 84);
            barraBotones.TabIndex = 6;
            // 
            // btnPredeterminado
            // 
            btnPredeterminado.Location = new Point(3, 3);
            btnPredeterminado.Name = "btnPredeterminado";
            btnPredeterminado.Size = new Size(117, 34);
            btnPredeterminado.TabIndex = 0;
            btnPredeterminado.Text = "Restablecer";
            btnPredeterminado.Click += btnPredeterminado_Click;
            // 
            // btnQuitarImagen
            // 
            btnQuitarImagen.Location = new Point(126, 3);
            btnQuitarImagen.Name = "btnQuitarImagen";
            btnQuitarImagen.Size = new Size(126, 34);
            btnQuitarImagen.TabIndex = 1;
            btnQuitarImagen.Text = "Quitar imagen";
            btnQuitarImagen.Click += btnQuitarImagen_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.DialogResult = DialogResult.OK;
            btnGuardar.Location = new Point(258, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(105, 34);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar";
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(369, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 34);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            // 
            // dialogoImagen
            // 
            dialogoImagen.Filter = "Imágenes JPG/PNG|*.jpg;*.jpeg;*.png";
            dialogoImagen.Title = "Elegir fondo de AOUpdate";
            // 
            // FrmEditorTema
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancelar;
            ClientSize = new Size(790, 650);
            Controls.Add(layoutPrincipal);
            Font = new Font("Segoe UI", 9F);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(780, 650);
            Name = "FrmEditorTema";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Editor de temas";
            layoutPrincipal.ResumeLayout(false);
            tablaPaleta.ResumeLayout(false);
            tablaPaleta.PerformLayout();
            panelMuestra.ResumeLayout(false);
            barraPerfiles.ResumeLayout(false);
            barraPerfiles.PerformLayout();
            barraBotones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
