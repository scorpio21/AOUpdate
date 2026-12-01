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
            raiz = new TableLayoutPanel();
            cabecera = new Panel();
            titulo = new Label();
            panelFormulario = new Panel();
            contenido = new TableLayoutPanel();
            lblProyecto = new Label();
            txtProyecto = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            btnCargarTipos = new Button();
            lblResumen = new Label();
            txtResumen = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            botones = new TableLayoutPanel();
            btnCrear = new Button();
            btnCancelar = new Button();
            lblEstado = new Label();
            raiz.SuspendLayout();
            cabecera.SuspendLayout();
            panelFormulario.SuspendLayout();
            contenido.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            // 
            // raiz
            // 
            raiz.ColumnCount = 1;
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            raiz.Controls.Add(cabecera, 0, 0);
            raiz.Controls.Add(panelFormulario, 0, 1);
            raiz.Controls.Add(botones, 0, 2);
            raiz.Controls.Add(lblEstado, 0, 3);
            raiz.Dock = DockStyle.Fill;
            raiz.Location = new Point(0, 0);
            raiz.Name = "raiz";
            raiz.Padding = new Padding(16);
            raiz.RowCount = 4;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            raiz.Size = new Size(740, 515);
            raiz.TabIndex = 0;
            // 
            // cabecera
            // 
            cabecera.Controls.Add(titulo);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(19, 19);
            cabecera.Name = "cabecera";
            cabecera.Padding = new Padding(16, 8, 8, 8);
            cabecera.Size = new Size(702, 59);
            cabecera.TabIndex = 0;
            cabecera.Tag = "card";
            // 
            // titulo
            // 
            titulo.Dock = DockStyle.Fill;
            titulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titulo.Location = new Point(16, 8);
            titulo.Name = "titulo";
            titulo.Size = new Size(678, 43);
            titulo.TabIndex = 0;
            titulo.Text = "✚  CREAR INCIDENCIA DE JIRA";
            titulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelFormulario
            // 
            panelFormulario.Controls.Add(contenido);
            panelFormulario.Dock = DockStyle.Fill;
            panelFormulario.Location = new Point(19, 84);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Padding = new Padding(16, 13, 16, 10);
            panelFormulario.Size = new Size(702, 325);
            panelFormulario.TabIndex = 1;
            panelFormulario.Tag = "card";
            // 
            // contenido
            // 
            contenido.ColumnCount = 3;
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            contenido.Controls.Add(lblProyecto, 0, 0);
            contenido.Controls.Add(txtProyecto, 1, 0);
            contenido.Controls.Add(lblTipo, 0, 1);
            contenido.Controls.Add(cmbTipo, 1, 1);
            contenido.Controls.Add(btnCargarTipos, 2, 1);
            contenido.Controls.Add(lblResumen, 0, 2);
            contenido.Controls.Add(txtResumen, 1, 2);
            contenido.Controls.Add(lblDescripcion, 0, 3);
            contenido.Controls.Add(txtDescripcion, 0, 4);
            contenido.Dock = DockStyle.Fill;
            contenido.Location = new Point(16, 13);
            contenido.Name = "contenido";
            contenido.RowCount = 6;
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            contenido.Size = new Size(670, 302);
            contenido.TabIndex = 0;
            // 
            // lblProyecto
            // 
            lblProyecto.Dock = DockStyle.Fill;
            lblProyecto.Location = new Point(3, 0);
            lblProyecto.Name = "lblProyecto";
            lblProyecto.Size = new Size(144, 48);
            lblProyecto.TabIndex = 0;
            lblProyecto.Text = "Proyecto";
            lblProyecto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtProyecto
            // 
            txtProyecto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProyecto.Location = new Point(153, 3);
            txtProyecto.Name = "txtProyecto";
            txtProyecto.PlaceholderText = "AO";
            txtProyecto.Size = new Size(369, 23);
            txtProyecto.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.Dock = DockStyle.Fill;
            lblTipo.Location = new Point(3, 48);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(144, 48);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo de incidencia";
            lblTipo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbTipo
            // 
            cmbTipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Location = new Point(153, 51);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(369, 23);
            cmbTipo.TabIndex = 3;
            // 
            // btnCargarTipos
            // 
            btnCargarTipos.Dock = DockStyle.Fill;
            btnCargarTipos.Location = new Point(528, 51);
            btnCargarTipos.Name = "btnCargarTipos";
            btnCargarTipos.Size = new Size(139, 42);
            btnCargarTipos.TabIndex = 4;
            btnCargarTipos.Text = "↻  Cargar tipos";
            // 
            // lblResumen
            // 
            lblResumen.Dock = DockStyle.Fill;
            lblResumen.Location = new Point(3, 96);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(144, 48);
            lblResumen.TabIndex = 5;
            lblResumen.Text = "Resumen";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtResumen
            // 
            contenido.SetColumnSpan(txtResumen, 2);
            txtResumen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtResumen.Location = new Point(153, 99);
            txtResumen.MaxLength = 255;
            txtResumen.Name = "txtResumen";
            txtResumen.PlaceholderText = "Título de la incidencia";
            txtResumen.Size = new Size(514, 23);
            txtResumen.TabIndex = 6;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Location = new Point(3, 144);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(144, 30);
            lblDescripcion.TabIndex = 7;
            lblDescripcion.Text = "Descripción (opcional)";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDescripcion
            // 
            contenido.SetColumnSpan(txtDescripcion, 3);
            txtDescripcion.Dock = DockStyle.Fill;
            txtDescripcion.Location = new Point(3, 177);
            txtDescripcion.MaxLength = 30000;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(664, 104);
            txtDescripcion.TabIndex = 8;
            // 
            // botones
            // 
            botones.ColumnCount = 3;
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            botones.Controls.Add(btnCrear, 1, 0);
            botones.Controls.Add(btnCancelar, 2, 0);
            botones.Dock = DockStyle.Fill;
            botones.Location = new Point(19, 415);
            botones.Name = "botones";
            botones.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            botones.Size = new Size(702, 46);
            botones.TabIndex = 2;
            // 
            // btnCrear
            // 
            btnCrear.Dock = DockStyle.Fill;
            btnCrear.Location = new Point(395, 3);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(154, 40);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "✓  Crear incidencia";
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.Location = new Point(555, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(144, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(19, 464);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(702, 35);
            lblEstado.TabIndex = 3;
            lblEstado.Tag = "muted";
            lblEstado.Text = "Selecciona un proyecto y carga los tipos de incidencia.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmCrearJira
            // 
            CancelButton = btnCancelar;
            ClientSize = new Size(740, 515);
            Controls.Add(raiz);
            MinimumSize = new Size(640, 460);
            Name = "FrmCrearJira";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Crear incidencia Jira";
            raiz.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            panelFormulario.ResumeLayout(false);
            contenido.ResumeLayout(false);
            contenido.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
