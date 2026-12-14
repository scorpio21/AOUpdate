using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmDialogoTematico
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTipo;
        private TextBox txtMensaje;
        private FlowLayoutPanel pie;
        private Button btnConfirmar;
        private Button btnNo;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTipo = new Label();
            txtMensaje = new TextBox();
            pie = new FlowLayoutPanel();
            btnConfirmar = new Button();
            btnNo = new Button();
            btnCancelar = new Button();
            pie.SuspendLayout();
            SuspendLayout();
            lblTipo.Name = "lblTipo";
            lblTipo.Text = "Información";
            lblTipo.Location = new Point(16, 12);
            lblTipo.Size = new Size(568, 24);
            lblTipo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Location = new Point(16, 43);
            txtMensaje.Size = new Size(568, 226);
            txtMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMensaje.Multiline = true;
            txtMensaje.ReadOnly = true;
            txtMensaje.WordWrap = true;
            txtMensaje.ScrollBars = ScrollBars.Vertical;
            txtMensaje.TabIndex = 0;
            pie.Name = "pie";
            pie.Dock = DockStyle.Bottom;
            pie.Height = 54;
            pie.Padding = new Padding(12, 8, 12, 8);
            pie.FlowDirection = FlowDirection.RightToLeft;
            pie.WrapContents = false;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(112, 32);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.TabIndex = 3;
            btnNo.Name = "btnNo";
            btnNo.Text = "No";
            btnNo.Size = new Size(112, 32);
            btnNo.FlatStyle = FlatStyle.Flat;
            btnNo.DialogResult = DialogResult.No;
            btnNo.TabIndex = 2;
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Text = "Sí";
            btnConfirmar.Size = new Size(112, 32);
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.DialogResult = DialogResult.Yes;
            btnConfirmar.TabIndex = 1;
            pie.Controls.Add(btnCancelar);
            pie.Controls.Add(btnNo);
            pie.Controls.Add(btnConfirmar);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 339);
            MinimumSize = new Size(430, 250);
            Controls.Add(lblTipo);
            Controls.Add(txtMensaje);
            Controls.Add(pie);
            Name = "FrmDialogoTematico";
            Text = "AOUpdate";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            pie.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
