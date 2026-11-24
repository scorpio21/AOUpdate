using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmVisorCodigo
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private Label lblUbicacion;
        private RichTextBox editor;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            lblUbicacion = new Label();
            editor = new RichTextBox();
            btnCerrar = new Button();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.RowCount = 3;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            layoutPrincipal.Controls.Add(lblUbicacion, 0, 0);
            layoutPrincipal.Controls.Add(editor, 0, 1);
            layoutPrincipal.Controls.Add(btnCerrar, 0, 2);
            // lblUbicacion
            lblUbicacion.Dock = DockStyle.Fill;
            lblUbicacion.AutoEllipsis = true;
            lblUbicacion.TextAlign = ContentAlignment.MiddleLeft;
            lblUbicacion.Text = "Archivo · Línea";
            // editor
            editor.Dock = DockStyle.Fill;
            editor.ReadOnly = true;
            editor.WordWrap = false;
            editor.HideSelection = false;
            editor.Font = new Font("Consolas", 10F);
            editor.ScrollBars = RichTextBoxScrollBars.Both;
            // btnCerrar
            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(95, 32);
            btnCerrar.Anchor = AnchorStyles.Right;
            btnCerrar.Click += btnCerrar_Click;
            // FrmVisorCodigo
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(660, 400);
            Controls.Add(layoutPrincipal);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Visor de código — AOUpdate";
            ResumeLayout(false);
        }
    }
}
