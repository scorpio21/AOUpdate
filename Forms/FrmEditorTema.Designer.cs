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
            components = new System.ComponentModel.Container();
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
            btnQuitarImagen = new Button();
            panelMuestra = new Panel();
            lblMuestra = new Label();
            lblAviso = new Label();
            barraBotones = new FlowLayoutPanel();
            btnPredeterminado = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            barraPerfiles = new TableLayoutPanel();
            lblPerfiles = new Label();
            cboPerfiles = new ComboBox();
            txtNombrePerfil = new TextBox();
            btnGuardarPerfil = new Button();
            btnCargarPerfil = new Button();
            btnEliminarPerfil = new Button();
            dialogoColor = new ColorDialog();
            dialogoImagen = new OpenFileDialog();
            layoutPrincipal.SuspendLayout();
            tablaPaleta.SuspendLayout();
            panelMuestra.SuspendLayout();
            barraBotones.SuspendLayout();
            barraPerfiles.SuspendLayout();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(20);
            layoutPrincipal.RowCount = 7;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 194F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 61F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblDescripcion, 0, 1);
            layoutPrincipal.Controls.Add(tablaPaleta, 0, 2);
            layoutPrincipal.Controls.Add(panelMuestra, 0, 3);
            layoutPrincipal.Controls.Add(lblAviso, 0, 4);
            layoutPrincipal.Controls.Add(barraPerfiles, 0, 5);
            layoutPrincipal.Controls.Add(barraBotones, 0, 6);
            // lblTitulo
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Text = "Editor completo de colores y fondo";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // lblDescripcion
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Text = "Personaliza el acento, el fondo, los paneles, el texto y una imagen JPG/PNG. Los colores poco legibles se corrigen automáticamente.";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            // tablaPaleta
            tablaPaleta.ColumnCount = 3;
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablaPaleta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            tablaPaleta.Dock = DockStyle.Fill;
            tablaPaleta.RowCount = 5;
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tablaPaleta.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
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
            // labels
            lblAcento.Text = "Acento";
            lblFondo.Text = "Fondo";
            lblPanel.Text = "Paneles";
            lblTexto.Text = "Texto";
            lblImagen.Text = "Imagen fondo";
            foreach (Label label in new[] { lblAcento, lblFondo, lblPanel, lblTexto, lblImagen })
            {
                label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleLeft;
            }
            // buttons
            foreach (Button boton in new[] { btnAcento, btnFondo, btnPanel, btnTexto })
            {
                boton.Dock = DockStyle.Fill;
                boton.Margin = new Padding(0, 2, 4, 2);
                boton.FlatStyle = FlatStyle.Flat;
            }
            btnAcento.Click += btnAcento_Click;
            btnFondo.Click += btnFondo_Click;
            btnPanel.Click += btnPanel_Click;
            btnTexto.Click += btnTexto_Click;
            // imagen
            txtImagen.Dock = DockStyle.Fill;
            txtImagen.ReadOnly = true;
            txtImagen.Margin = new Padding(0, 7, 4, 6);
            btnImagen.Dock = DockStyle.Fill;
            btnImagen.Text = "Buscar imagen...";
            btnImagen.Click += btnImagen_Click;
            dialogoImagen.Filter = "Imágenes JPG/PNG|*.jpg;*.jpeg;*.png";
            dialogoImagen.Title = "Elegir fondo de AOUpdate";
            // panelMuestra
            panelMuestra.Dock = DockStyle.Fill;
            panelMuestra.Margin = new Padding(0, 7, 0, 7);
            panelMuestra.BorderStyle = BorderStyle.FixedSingle;
            panelMuestra.Controls.Add(lblMuestra);
            // lblMuestra
            lblMuestra.Dock = DockStyle.Fill;
            lblMuestra.TextAlign = ContentAlignment.MiddleCenter;
            lblMuestra.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMuestra.Text = "Vista previa · AOUpdate";
            // lblAviso
            lblAviso.Dock = DockStyle.Fill;
            lblAviso.Text = "La imagen se dibuja en las zonas libres del formulario. Los paneles mantienen fondos opacos para conservar la lectura.";
            lblAviso.TextAlign = ContentAlignment.MiddleLeft;
            // barraPerfiles: todos los controles editables en el diseñador.
            barraPerfiles.Dock = DockStyle.Fill;
            barraPerfiles.ColumnCount = 5;
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            barraPerfiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            barraPerfiles.RowCount = 2;
            barraPerfiles.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            barraPerfiles.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            barraPerfiles.Controls.Add(lblPerfiles, 0, 0);
            barraPerfiles.SetColumnSpan(lblPerfiles, 5);
            lblPerfiles.Dock = DockStyle.Fill;
            lblPerfiles.Text = "PERFILES DE TEMAS · introduce un nombre o selecciona uno guardado";
            lblPerfiles.TextAlign = ContentAlignment.MiddleLeft;
            barraPerfiles.Controls.Add(txtNombrePerfil, 0, 1);
            barraPerfiles.Controls.Add(cboPerfiles, 1, 1);
            barraPerfiles.Controls.Add(btnGuardarPerfil, 2, 1);
            barraPerfiles.Controls.Add(btnCargarPerfil, 3, 1);
            barraPerfiles.Controls.Add(btnEliminarPerfil, 4, 1);
            txtNombrePerfil.Dock = DockStyle.Fill;
            txtNombrePerfil.PlaceholderText = "Nombre del tema";
            txtNombrePerfil.MaxLength = 48;
            cboPerfiles.Dock = DockStyle.Fill;
            cboPerfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPerfiles.SelectedIndexChanged += cboPerfiles_SelectedIndexChanged;
            btnGuardarPerfil.Dock = DockStyle.Fill;
            btnGuardarPerfil.Text = "Guardar tema";
            btnGuardarPerfil.Click += btnGuardarPerfil_Click;
            btnCargarPerfil.Dock = DockStyle.Fill;
            btnCargarPerfil.Text = "Cargar";
            btnCargarPerfil.Click += btnCargarPerfil_Click;
            btnEliminarPerfil.Dock = DockStyle.Fill;
            btnEliminarPerfil.Text = "Eliminar";
            btnEliminarPerfil.Click += btnEliminarPerfil_Click;
            // barraBotones
            barraBotones.Dock = DockStyle.Fill;
            barraBotones.FlowDirection = FlowDirection.LeftToRight;
            barraBotones.WrapContents = true;
            barraBotones.Controls.Add(btnPredeterminado);
            barraBotones.Controls.Add(btnQuitarImagen);
            barraBotones.Controls.Add(btnGuardar);
            barraBotones.Controls.Add(btnCancelar);
            btnPredeterminado.Size = new Size(117, 34);
            btnPredeterminado.Text = "Restablecer";
            btnPredeterminado.Click += btnPredeterminado_Click;
            btnQuitarImagen.Size = new Size(126, 34);
            btnQuitarImagen.Text = "Quitar imagen";
            btnQuitarImagen.Click += btnQuitarImagen_Click;
            btnGuardar.Size = new Size(105, 34);
            btnGuardar.Text = "Guardar";
            btnGuardar.DialogResult = DialogResult.OK;
            btnCancelar.Size = new Size(105, 34);
            btnCancelar.Text = "Cancelar";
            btnCancelar.DialogResult = DialogResult.Cancel;
            // FrmEditorTema
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 650);
            MinimumSize = new Size(780, 650);
            Controls.Add(layoutPrincipal);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Editor de temas";
            layoutPrincipal.ResumeLayout(false);
            tablaPaleta.ResumeLayout(false);
            tablaPaleta.PerformLayout();
            panelMuestra.ResumeLayout(false);
            barraBotones.ResumeLayout(false);
            barraPerfiles.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
