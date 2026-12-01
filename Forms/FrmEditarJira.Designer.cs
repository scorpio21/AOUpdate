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
            raiz = new TableLayoutPanel();
            cabecera = new Panel();
            lblTitulo = new Label();
            tarjeta = new Panel();
            campos = new TableLayoutPanel();
            lblResumen = new Label();
            txtResumen = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            botones = new TableLayoutPanel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            lblEstado = new Label();
            raiz.SuspendLayout();
            cabecera.SuspendLayout();
            tarjeta.SuspendLayout();
            campos.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            // 
            // raiz
            // 
            raiz.ColumnCount = 1;
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            raiz.Controls.Add(cabecera, 0, 0);
            raiz.Controls.Add(tarjeta, 0, 1);
            raiz.Controls.Add(botones, 0, 2);
            raiz.Controls.Add(lblEstado, 0, 3);
            raiz.Dock = DockStyle.Fill;
            raiz.Location = new Point(0, 0);
            raiz.Name = "raiz";
            raiz.Padding = new Padding(16);
            raiz.RowCount = 4;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            raiz.Size = new Size(760, 510);
            raiz.TabIndex = 0;
            // 
            // cabecera
            // 
            cabecera.Controls.Add(lblTitulo);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(19, 19);
            cabecera.Name = "cabecera";
            cabecera.Size = new Size(722, 59);
            cabecera.TabIndex = 0;
            cabecera.Tag = "card";
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(18, 0, 0, 0);
            lblTitulo.Size = new Size(722, 59);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "✎  EDITAR INCIDENCIA DE JIRA";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tarjeta
            // 
            tarjeta.Controls.Add(campos);
            tarjeta.Dock = DockStyle.Fill;
            tarjeta.Location = new Point(19, 84);
            tarjeta.Name = "tarjeta";
            tarjeta.Padding = new Padding(20, 14, 20, 14);
            tarjeta.Size = new Size(722, 322);
            tarjeta.TabIndex = 1;
            tarjeta.Tag = "card";
            // 
            // campos
            // 
            campos.ColumnCount = 1;
            campos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            campos.Controls.Add(lblResumen, 0, 0);
            campos.Controls.Add(txtResumen, 0, 1);
            campos.Controls.Add(lblDescripcion, 0, 2);
            campos.Controls.Add(txtDescripcion, 0, 3);
            campos.Dock = DockStyle.Fill;
            campos.Location = new Point(20, 14);
            campos.Name = "campos";
            campos.RowCount = 4;
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            campos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            campos.Size = new Size(682, 294);
            campos.TabIndex = 0;
            // 
            // lblResumen
            // 
            lblResumen.Dock = DockStyle.Fill;
            lblResumen.Location = new Point(3, 0);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(676, 34);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "RESUMEN";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtResumen
            // 
            txtResumen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtResumen.Location = new Point(3, 37);
            txtResumen.MaxLength = 255;
            txtResumen.Name = "txtResumen";
            txtResumen.Size = new Size(676, 23);
            txtResumen.TabIndex = 1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Location = new Point(3, 82);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(676, 34);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "DESCRIPCIÓN";
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Dock = DockStyle.Fill;
            txtDescripcion.Location = new Point(3, 119);
            txtDescripcion.MaxLength = 30000;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(676, 172);
            txtDescripcion.TabIndex = 3;
            // 
            // botones
            // 
            botones.ColumnCount = 3;
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            botones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            botones.Controls.Add(btnGuardar, 1, 0);
            botones.Controls.Add(btnCancelar, 2, 0);
            botones.Dock = DockStyle.Fill;
            botones.Location = new Point(19, 412);
            botones.Name = "botones";
            botones.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            botones.Size = new Size(722, 44);
            botones.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Dock = DockStyle.Fill;
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(415, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(164, 38);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "✓  Guardar cambios";
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.Location = new Point(585, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(134, 38);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(19, 459);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(722, 35);
            lblEstado.TabIndex = 3;
            lblEstado.Tag = "muted";
            lblEstado.Text = "Cargando incidencia...";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmEditarJira
            // 
            CancelButton = btnCancelar;
            ClientSize = new Size(760, 510);
            Controls.Add(raiz);
            MinimumSize = new Size(660, 450);
            Name = "FrmEditarJira";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar incidencia Jira";
            raiz.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            tarjeta.ResumeLayout(false);
            campos.ResumeLayout(false);
            campos.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
