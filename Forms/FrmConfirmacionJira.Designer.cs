using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmConfirmacionJira
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblPregunta;
        private FlowLayoutPanel pie;
        private Button btnCancelar;
        private Button btnConfirmar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPregunta = new Label();
            pie = new FlowLayoutPanel();
            btnCancelar = new Button();
            btnConfirmar = new Button();
            SuspendLayout();
            Name = "FrmConfirmacionJira";
            Text = "Confirmar acción Jira";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(450, 185);
            lblPregunta.Name = "lblPregunta";
            lblPregunta.Text = "¿Confirmas la operación?";
            lblPregunta.Dock = DockStyle.Fill;
            lblPregunta.Padding = new Padding(19, 14, 19, 5);
            lblPregunta.TextAlign = ContentAlignment.MiddleLeft;
            pie.Name = "pie";
            pie.Dock = DockStyle.Bottom;
            pie.Height = 55;
            pie.Padding = new Padding(10, 8, 14, 8);
            pie.FlowDirection = FlowDirection.RightToLeft;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Width = 112;
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.Width = 120;
            btnConfirmar.DialogResult = DialogResult.Yes;
            pie.Controls.Add(btnCancelar);
            pie.Controls.Add(btnConfirmar);
            Controls.Add(lblPregunta);
            Controls.Add(pie);
            AcceptButton = btnConfirmar;
            CancelButton = btnCancelar;
            ResumeLayout(false);
        }
    }
}
