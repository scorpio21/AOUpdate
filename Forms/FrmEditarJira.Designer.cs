using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmEditarJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel raiz, campos, botones;
        private Panel cabecera, tarjeta;
        private Label lblTitulo, lblResumen, lblDescripcion, lblEstado;
        private TextBox txtResumen, txtDescripcion;
        private Button btnGuardar, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            raiz = new TableLayoutPanel(); campos = new TableLayoutPanel(); botones = new TableLayoutPanel();
            cabecera = new Panel(); tarjeta = new Panel();
            lblTitulo = new Label(); lblResumen = new Label(); lblDescripcion = new Label(); lblEstado = new Label();
            txtResumen = new TextBox(); txtDescripcion = new TextBox();
            btnGuardar = new Button(); btnCancelar = new Button();
            SuspendLayout();
            Name = "FrmEditarJira"; Text = "Editar incidencia Jira";
            StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
            ClientSize = new Size(760, 510); MinimumSize = new Size(660, 450);
            raiz.Name = "raiz"; raiz.Dock = DockStyle.Fill; raiz.Padding = new Padding(16);
            raiz.ColumnCount = 1; raiz.RowCount = 4;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            cabecera.Name = "cabecera"; cabecera.Tag = "card"; cabecera.Dock = DockStyle.Fill;
            lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "✎  EDITAR INCIDENCIA DE JIRA";
            lblTitulo.Dock = DockStyle.Fill; lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(18, 0, 0, 0);
            lblTitulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            cabecera.Controls.Add(lblTitulo); raiz.Controls.Add(cabecera, 0, 0);
            tarjeta.Name = "tarjeta"; tarjeta.Tag = "card"; tarjeta.Dock = DockStyle.Fill;
            tarjeta.Padding = new Padding(20, 14, 20, 14);
            campos.Name = "campos"; campos.Dock = DockStyle.Fill; campos.ColumnCount = 1; campos.RowCount = 4;
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            lblResumen.Name = "lblResumen"; lblResumen.Text = "RESUMEN"; lblResumen.Dock = DockStyle.Fill;
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            txtResumen.Name = "txtResumen"; txtResumen.Dock = DockStyle.Fill;
            txtResumen.MaxLength = 255;
            lblDescripcion.Name = "lblDescripcion"; lblDescripcion.Text = "DESCRIPCIÓN";
            lblDescripcion.Dock = DockStyle.Fill; lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            txtDescripcion.Name = "txtDescripcion"; txtDescripcion.Dock = DockStyle.Fill;
            txtDescripcion.Multiline = true; txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.MaxLength = 30000;
            campos.Controls.Add(lblResumen, 0, 0); campos.Controls.Add(txtResumen, 0, 1);
            campos.Controls.Add(lblDescripcion, 0, 2); campos.Controls.Add(txtDescripcion, 0, 3);
            tarjeta.Controls.Add(campos); raiz.Controls.Add(tarjeta, 0, 1);
            botones.Name = "botones"; botones.Dock = DockStyle.Fill;
            botones.ColumnCount = 3;
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            btnGuardar.Name = "btnGuardar"; btnGuardar.Text = "✓  Guardar cambios"; btnGuardar.Dock = DockStyle.Fill;
            btnGuardar.Enabled = false;
            btnCancelar.Name = "btnCancelar"; btnCancelar.Text = "Cancelar"; btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.DialogResult = DialogResult.Cancel;
            botones.Controls.Add(btnGuardar, 1, 0); botones.Controls.Add(btnCancelar, 2, 0);
            raiz.Controls.Add(botones, 0, 2);
            lblEstado.Name = "lblEstado"; lblEstado.Tag = "muted";
            lblEstado.Text = "Cargando incidencia..."; lblEstado.Dock = DockStyle.Fill;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            raiz.Controls.Add(lblEstado, 0, 3);
            Controls.Add(raiz); CancelButton = btnCancelar;
            ResumeLayout(false);
        }
    }
}
