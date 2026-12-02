using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmPublicarRevision
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private Label lblCabecera;
        private Label lblAccion;
        private ComboBox cboAccion;
        private Label lblComentario;
        private TextBox txtNuevoComentario;
        private Label lblInformacion;
        private FlowLayoutPanel filaBotones;
        private Button btnPublicar;
        private Button btnCancelar;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPublicarRevision));
            layout = new TableLayoutPanel();
            lblCabecera = new Label();
            lblAccion = new Label();
            cboAccion = new ComboBox();
            lblComentario = new Label();
            txtNuevoComentario = new TextBox();
            lblInformacion = new Label();
            filaBotones = new FlowLayoutPanel();
            btnPublicar = new Button(); btnPublicar.Name = "btnPublicar";
            btnCancelar = new Button(); btnCancelar.Name = "btnCancelar";
            SuspendLayout();
            layout.ColumnCount = 1;
            layout.RowCount = 6;
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(16);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            layout.Controls.Add(lblCabecera, 0, 0);
            layout.Controls.Add(lblAccion, 0, 1);
            layout.Controls.Add(cboAccion, 0, 2);
            layout.Controls.Add(lblComentario, 0, 3);
            layout.Controls.Add(txtNuevoComentario, 0, 4);
            layout.Controls.Add(filaBotones, 0, 5);
            lblCabecera.Dock = DockStyle.Fill;
            lblCabecera.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblCabecera.Text = "Publicar en la solicitud";
            lblCabecera.TextAlign = ContentAlignment.MiddleLeft;
            lblAccion.Text = "Acción";
            lblAccion.Dock = DockStyle.Fill;
            cboAccion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboAccion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccion.SelectedIndexChanged += cboAccion_SelectedIndexChanged;
            lblComentario.Text = "Comentario (hasta 10.000 caracteres)";
            lblComentario.Dock = DockStyle.Fill;
            txtNuevoComentario.Dock = DockStyle.Fill;
            txtNuevoComentario.Multiline = true;
            txtNuevoComentario.ScrollBars = ScrollBars.Vertical;
            txtNuevoComentario.MaxLength = 10000;
            filaBotones.Dock = DockStyle.Fill;
            filaBotones.WrapContents = true;
            filaBotones.Controls.Add(btnPublicar);
            filaBotones.Controls.Add(btnCancelar);
            filaBotones.Controls.Add(lblInformacion);
            btnPublicar.Text = "Publicar";
            btnPublicar.Size = new Size(130, 34);
            btnPublicar.Click += btnPublicar_Click;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(110, 34);
            btnCancelar.Click += btnCancelar_Click;
            lblInformacion.AutoSize = true;
            lblInformacion.Margin = new Padding(8, 12, 0, 0);
            lblInformacion.Text = "La publicación requiere confirmación.";
            AcceptButton = btnPublicar;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 495);
            MinimumSize = new Size(520, 400);
            Controls.Add(layout);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Publicar comentario o revisión — AOUpdate";
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
