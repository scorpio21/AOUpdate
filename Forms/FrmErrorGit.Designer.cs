using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmErrorGit
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private Label lblAviso;
        private TextBox txtDetalle;
        private FlowLayoutPanel botones;
        private Button btnCopiar;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmErrorGit));
            layout = new TableLayoutPanel();
            lblAviso = new Label();
            txtDetalle = new TextBox();
            botones = new FlowLayoutPanel();
            btnCopiar = new Button();
            btnCerrar = new Button();
            SuspendLayout();
            layout.Name = "layout";
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            lblAviso.Name = "lblAviso";
            lblAviso.Dock = DockStyle.Fill;
            lblAviso.Text = "Git no completó la operación. Revisa los detalles antes de compartirlos; pueden contener datos privados.";
            lblAviso.TextAlign = ContentAlignment.MiddleLeft;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Dock = DockStyle.Fill;
            txtDetalle.Multiline = true;
            txtDetalle.ReadOnly = true;
            txtDetalle.ScrollBars = ScrollBars.Both;
            txtDetalle.WordWrap = false;
            botones.Name = "botones";
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.WrapContents = false;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(100, 34);
            btnCerrar.DialogResult = DialogResult.OK;
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Text = "Copiar detalle";
            btnCopiar.Size = new Size(130, 34);
            btnCopiar.Click += btnCopiar_Click;
            botones.Controls.Add(btnCerrar);
            botones.Controls.Add(btnCopiar);
            layout.Controls.Add(lblAviso, 0, 0);
            layout.Controls.Add(txtDetalle, 0, 1);
            layout.Controls.Add(botones, 0, 2);
            Controls.Add(layout);
            Name = "FrmErrorGit";
            Text = "Error de Git";
            ClientSize = new Size(720, 440);
            MinimumSize = new Size(480, 330);
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            CancelButton = btnCerrar;
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
