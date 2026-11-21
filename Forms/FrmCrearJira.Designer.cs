using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmCrearJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel raiz, contenido, botones;
        private Panel cabecera, panelFormulario;
        private Label titulo, lblProyecto, lblTipo, lblResumen, lblDescripcion, lblEstado;
        private TextBox txtProyecto, txtResumen, txtDescripcion;
        private ComboBox cmbTipo;
        private Button btnCargarTipos, btnCrear, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            raiz = new TableLayoutPanel(); contenido = new TableLayoutPanel(); botones = new TableLayoutPanel();
            cabecera = new Panel(); panelFormulario = new Panel();
            titulo = new Label(); lblProyecto = new Label(); lblTipo = new Label(); lblResumen = new Label();
            lblDescripcion = new Label(); lblEstado = new Label();
            txtProyecto = new TextBox(); txtResumen = new TextBox(); txtDescripcion = new TextBox();
            cmbTipo = new ComboBox(); btnCargarTipos = new Button(); btnCrear = new Button(); btnCancelar = new Button();
            SuspendLayout();
            Name = "FrmCrearJira"; Text = "Crear incidencia Jira";
            StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
            ClientSize = new Size(740, 515); MinimumSize = new Size(640, 460);
            raiz.Name = "raiz"; raiz.Dock = DockStyle.Fill; raiz.Padding = new Padding(16); raiz.ColumnCount = 1; raiz.RowCount = 4;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            cabecera.Name = "cabecera"; cabecera.Tag = "card"; cabecera.Dock = DockStyle.Fill; cabecera.Padding = new Padding(16, 8, 8, 8);
            titulo.Name = "titulo"; titulo.Text = "✚  CREAR INCIDENCIA DE JIRA"; titulo.Dock = DockStyle.Fill;
            titulo.TextAlign = ContentAlignment.MiddleLeft; titulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            cabecera.Controls.Add(titulo); raiz.Controls.Add(cabecera, 0, 0);
            panelFormulario.Name = "panelFormulario"; panelFormulario.Tag = "card"; panelFormulario.Dock = DockStyle.Fill;
            panelFormulario.Padding = new Padding(16, 13, 16, 10);
            contenido.Name = "contenido"; contenido.Dock = DockStyle.Fill; contenido.ColumnCount = 3; contenido.RowCount = 6;
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            lblProyecto.Name = "lblProyecto"; lblProyecto.Text = "Proyecto";
            lblTipo.Name = "lblTipo"; lblTipo.Text = "Tipo de incidencia";
            lblResumen.Name = "lblResumen"; lblResumen.Text = "Resumen";
            lblDescripcion.Name = "lblDescripcion"; lblDescripcion.Text = "Descripción (opcional)";
            foreach (var etiqueta in new[] { lblProyecto, lblTipo, lblResumen, lblDescripcion })
            { etiqueta.Dock = DockStyle.Fill; etiqueta.TextAlign = ContentAlignment.MiddleLeft; }
            txtProyecto.Name = "txtProyecto"; txtProyecto.PlaceholderText = "AO";
            txtResumen.Name = "txtResumen"; txtResumen.PlaceholderText = "Título de la incidencia";
            txtResumen.MaxLength = 255;
            txtDescripcion.Name = "txtDescripcion"; txtDescripcion.Multiline = true; txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.MaxLength = 30000;
            cmbTipo.Name = "cmbTipo"; cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            btnCargarTipos.Name = "btnCargarTipos"; btnCargarTipos.Text = "↻  Cargar tipos";
            txtProyecto.Dock = DockStyle.Fill; txtResumen.Dock = DockStyle.Fill;
            txtDescripcion.Dock = DockStyle.Fill; cmbTipo.Dock = DockStyle.Fill; btnCargarTipos.Dock = DockStyle.Fill;
            contenido.Controls.Add(lblProyecto, 0, 0); contenido.Controls.Add(txtProyecto, 1, 0);
            contenido.Controls.Add(lblTipo, 0, 1); contenido.Controls.Add(cmbTipo, 1, 1);
            contenido.Controls.Add(btnCargarTipos, 2, 1);
            contenido.Controls.Add(lblResumen, 0, 2); contenido.Controls.Add(txtResumen, 1, 2);
            contenido.SetColumnSpan(txtResumen, 2);
            contenido.Controls.Add(lblDescripcion, 0, 3);
            contenido.Controls.Add(txtDescripcion, 0, 4); contenido.SetColumnSpan(txtDescripcion, 3);
            panelFormulario.Controls.Add(contenido); raiz.Controls.Add(panelFormulario, 0, 1);
            botones.Name = "botones"; botones.Dock = DockStyle.Fill; botones.ColumnCount = 3;
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            btnCrear.Name = "btnCrear"; btnCrear.Text = "✓  Crear incidencia"; btnCrear.Dock = DockStyle.Fill;
            btnCancelar.Name = "btnCancelar"; btnCancelar.Text = "Cancelar"; btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.DialogResult = DialogResult.Cancel;
            botones.Controls.Add(btnCrear, 1, 0); botones.Controls.Add(btnCancelar, 2, 0);
            raiz.Controls.Add(botones, 0, 2);
            lblEstado.Name = "lblEstado"; lblEstado.Tag = "muted"; lblEstado.Text = "Selecciona un proyecto y carga los tipos de incidencia.";
            lblEstado.Dock = DockStyle.Fill; lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            raiz.Controls.Add(lblEstado, 0, 3);
            Controls.Add(raiz); CancelButton = btnCancelar;
            ResumeLayout(false);
        }
    }
}
