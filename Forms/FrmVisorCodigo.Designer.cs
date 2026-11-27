using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmVisorCodigo
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private Label lblUbicacion;
        private TableLayoutPanel layoutCodigo;
        private Panel panelNumerosLinea;
        private RichTextBox editor;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVisorCodigo));
            layoutPrincipal = new TableLayoutPanel();
            lblUbicacion = new Label();
            layoutCodigo = new TableLayoutPanel();
            panelNumerosLinea = new Panel();
            editor = new RichTextBox();
            btnCerrar = new Button(); btnCerrar.Name = "btnCerrar";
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
            layoutPrincipal.Controls.Add(layoutCodigo, 0, 1);
            layoutPrincipal.Controls.Add(btnCerrar, 0, 2);
            // lblUbicacion
            lblUbicacion.Dock = DockStyle.Fill;
            lblUbicacion.AutoEllipsis = true;
            lblUbicacion.TextAlign = ContentAlignment.MiddleLeft;
            lblUbicacion.Text = "Archivo · Línea";
            // layoutCodigo: margen de números y editor (editable en el diseñador)
            layoutCodigo.Dock = DockStyle.Fill;
            layoutCodigo.Margin = Padding.Empty;
            layoutCodigo.ColumnCount = 2;
            layoutCodigo.RowCount = 1;
            layoutCodigo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
            layoutCodigo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCodigo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutCodigo.Controls.Add(panelNumerosLinea, 0, 0);
            layoutCodigo.Controls.Add(editor, 1, 0);
            // panelNumerosLinea
            panelNumerosLinea.Dock = DockStyle.Fill;
            panelNumerosLinea.Margin = Padding.Empty;
            panelNumerosLinea.Paint += panelNumerosLinea_Paint;
            // editor
            editor.Dock = DockStyle.Fill;
            editor.ReadOnly = true;
            editor.WordWrap = false;
            editor.HideSelection = false;
            editor.Font = new Font("Consolas", 10F);
            editor.ScrollBars = RichTextBoxScrollBars.Both;
            editor.Margin = Padding.Empty;
            editor.VScroll += editor_VScroll;
            editor.MouseWheel += editor_MouseWheel;
            editor.SelectionChanged += editor_SelectionChanged;
            editor.Resize += editor_Resize;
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
            Icon = (Icon)resources.GetObject("$this.Icon");
            Text = "Visor de código — AOUpdate";
            ResumeLayout(false);
        }
    }
}
