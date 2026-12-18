using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmCrearRepoGitHub
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tabla;
        private Label lblNombre;
        private Label lblToken;
        private Label lblNombreToken;
        private TextBox txtNombreToken;
        private ToolTip ayudaToken;
        private TextBox txtNombre;
        private TextBox txtToken;
        private RadioButton rbPublico;
        private RadioButton rbPrivado;
        private CheckBox chkRecordar;
        private FlowLayoutPanel panelBotones;
        private Button btnAceptar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ayudaToken = new ToolTip(components);
            tabla = new TableLayoutPanel();
            lblNombre = new Label();
            lblToken = new Label();
            lblNombreToken = new Label();
            txtNombreToken = new TextBox();
            txtNombre = new TextBox();
            txtToken = new TextBox();
            rbPublico = new RadioButton();
            rbPrivado = new RadioButton();
            chkRecordar = new CheckBox();
            panelBotones = new FlowLayoutPanel();
            btnAceptar = new Button();
            btnCancelar = new Button();
            tabla.SuspendLayout();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // tabla
            tabla.ColumnCount = 2;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabla.RowCount = 8;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabla.Dock = DockStyle.Fill;
            tabla.Padding = new Padding(14);
            tabla.Controls.Add(lblNombre, 0, 0);
            tabla.Controls.Add(txtNombre, 0, 1);
            tabla.Controls.Add(lblToken, 0, 2);
            tabla.Controls.Add(txtToken, 0, 3);
            tabla.Controls.Add(lblNombreToken, 0, 4);
            tabla.Controls.Add(txtNombreToken, 0, 5);
            tabla.Controls.Add(rbPublico, 0, 6);
            tabla.Controls.Add(rbPrivado, 1, 6);
            tabla.Controls.Add(chkRecordar, 0, 7);
            tabla.Controls.Add(panelBotones, 1, 7);
            tabla.SetColumnSpan(lblNombre, 2);
            tabla.SetColumnSpan(txtNombre, 2);
            tabla.SetColumnSpan(lblToken, 2);
            tabla.SetColumnSpan(txtToken, 2);
            tabla.SetColumnSpan(lblNombreToken, 2);
            tabla.SetColumnSpan(txtNombreToken, 2);
            // lblNombre
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre del repositorio:";
            lblNombre.AutoSize = true;
            lblNombre.Anchor = AnchorStyles.Left;
            // txtNombre
            txtNombre.Name = "txtNombre";
            txtNombre.Dock = DockStyle.Top;
            txtNombre.TabIndex = 0;
            // lblToken
            lblToken.Name = "lblToken";
            lblToken.Text = "Token personal de GitHub (PAT):";
            lblToken.AutoSize = true;
            lblToken.Anchor = AnchorStyles.Left;
            // txtToken
            txtToken.Name = "txtToken";
            txtToken.Dock = DockStyle.Top;
            txtToken.UseSystemPasswordChar = true;
            txtToken.TabIndex = 1;
            lblNombreToken.Name = "lblNombreToken";
            lblNombreToken.Text = "Nombre del token (opcional):";
            lblNombreToken.AutoSize = true;
            lblNombreToken.Anchor = AnchorStyles.Left;
            txtNombreToken.Name = "txtNombreToken";
            txtNombreToken.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNombreToken.MaxLength = 80;
            txtNombreToken.TabIndex = 2;
            txtNombreToken.PlaceholderText = "Sin nombre asignado";
            ayudaToken.SetToolTip(txtNombreToken, "Alias local para identificar el PAT guardado. No escribas el secreto aquí.");
            // rbPublico
            rbPublico.Name = "rbPublico";
            rbPublico.Text = "Público";
            rbPublico.AutoSize = true;
            rbPublico.Checked = true;
            rbPublico.TabIndex = 3;
            // rbPrivado
            rbPrivado.Name = "rbPrivado";
            rbPrivado.Text = "Privado";
            rbPrivado.AutoSize = true;
            rbPrivado.TabIndex = 4;
            // chkRecordar
            chkRecordar.Name = "chkRecordar";
            chkRecordar.Text = "Recordar token cifrado";
            chkRecordar.AutoSize = true;
            chkRecordar.TabIndex = 5;
            // panelBotones
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.FlowDirection = FlowDirection.RightToLeft;
            panelBotones.WrapContents = false;
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnAceptar);
            // btnAceptar
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Text = "Crear";
            btnAceptar.Size = new Size(87, 32);
            btnAceptar.Click += btnAceptar_Click;
            // btnCancelar
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Text = "Cancelar";
            btnCancelar.Size = new Size(92, 32);
            btnCancelar.DialogResult = DialogResult.Cancel;
            // FrmCrearRepoGitHub
            AcceptButton = btnAceptar;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 329);
            Controls.Add(tabla);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCrearRepoGitHub";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Crear repositorio en GitHub";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            panelBotones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
