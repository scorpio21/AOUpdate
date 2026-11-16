using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmMensajeCommit
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMensaje;
        private TextBox txtMensaje;
        private Label lblArchivos;
        private TextBox txtArchivos;
        private Button btnSubir;
        private Button btnCancelar;
        private TableLayoutPanel tabla;
        private FlowLayoutPanel botones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMensaje = new Label();
            txtMensaje = new TextBox();
            lblArchivos = new Label();
            txtArchivos = new TextBox();
            btnSubir = new Button();
            btnCancelar = new Button();
            tabla = new TableLayoutPanel();
            botones = new FlowLayoutPanel();
            tabla.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            //
            // lblMensaje
            //
            lblMensaje.AutoSize = true;
            lblMensaje.Text = "Mensaje del commit:";
            lblMensaje.Anchor = AnchorStyles.Left;
            //
            // txtMensaje
            //
            txtMensaje.Multiline = true;
            txtMensaje.ScrollBars = ScrollBars.Vertical;
            txtMensaje.Dock = DockStyle.Fill;
            txtMensaje.Name = "txtMensaje";
            //
            // lblArchivos
            //
            lblArchivos.AutoSize = true;
            lblArchivos.Text = "Se incluirán estos archivos (git add .):";
            lblArchivos.Anchor = AnchorStyles.Left;
            //
            // txtArchivos
            //
            txtArchivos.Multiline = true;
            txtArchivos.ReadOnly = true;
            txtArchivos.ScrollBars = ScrollBars.Both;
            txtArchivos.WordWrap = false;
            txtArchivos.Dock = DockStyle.Fill;
            txtArchivos.Name = "txtArchivos";
            //
            // btnSubir
            //
            btnSubir.Text = "Subir";
            btnSubir.Name = "btnSubir";
            btnSubir.DialogResult = DialogResult.OK;
            btnSubir.Size = new Size(88, 31);
            //
            // btnCancelar
            //
            btnCancelar.Text = "Cancelar";
            btnCancelar.Name = "btnCancelar";
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Size = new Size(88, 31);
            //
            // botones
            //
            botones.AutoSize = true;
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.Controls.Add(btnCancelar);
            botones.Controls.Add(btnSubir);
            //
            // tabla
            //
            tabla.ColumnCount = 1;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.Dock = DockStyle.Fill;
            tabla.Padding = new Padding(12);
            tabla.RowCount = 5;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tabla.Controls.Add(lblMensaje, 0, 0);
            tabla.Controls.Add(txtMensaje, 0, 1);
            tabla.Controls.Add(lblArchivos, 0, 2);
            tabla.Controls.Add(txtArchivos, 0, 3);
            tabla.Controls.Add(botones, 0, 4);
            //
            // FrmMensajeCommit
            //
            AcceptButton = btnSubir;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 410);
            Controls.Add(tabla);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMensajeCommit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Subir cambios";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
