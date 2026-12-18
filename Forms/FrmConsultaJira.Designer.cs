using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmConsultaJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tabla;
        private Panel cabecera;
        private Label lblTitulo;
        private TextBox txtSitio;
        private TextBox txtCorreo;
        private TextBox txtToken;
        private TableLayoutPanel panelTokenSeguro;
        private Button btnVerToken;
        private Button btnCopiarToken;
        private TextBox txtClave;
        private CheckBox chkRecordar;
        private Label lblResultado;
        private FlowLayoutPanel acciones;
        private Button btnCerrar;
        private Button btnConsultar;
        private Button btnAbrirJira;
        private Button btnComentarios;
        private Button btnGestionar;
        private Button btnIncidencias;
        private Label lblSitio;
        private Label lblCorreo;
        private Label lblToken;
        private Label lblClave;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabla = new TableLayoutPanel();
            lblSitio = new Label();
            txtSitio = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblToken = new Label();
            panelTokenSeguro = new TableLayoutPanel();
            txtToken = new TextBox();
            btnVerToken = new Button();
            btnCopiarToken = new Button();
            lblClave = new Label();
            txtClave = new TextBox();
            chkRecordar = new CheckBox();
            lblResultado = new Label();
            acciones = new FlowLayoutPanel();
            btnCerrar = new Button();
            btnConsultar = new Button();
            btnAbrirJira = new Button();
            btnComentarios = new Button();
            btnGestionar = new Button();
            btnIncidencias = new Button();
            cabecera = new Panel();
            lblTitulo = new Label();
            tabla.SuspendLayout();
            panelTokenSeguro.SuspendLayout();
            acciones.SuspendLayout();
            cabecera.SuspendLayout();
            SuspendLayout();
            // 
            // tabla
            // 
            tabla.ColumnCount = 2;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.Controls.Add(lblSitio, 0, 0);
            tabla.Controls.Add(txtSitio, 1, 0);
            tabla.Controls.Add(lblCorreo, 0, 1);
            tabla.Controls.Add(txtCorreo, 1, 1);
            tabla.Controls.Add(lblToken, 0, 2);
            tabla.Controls.Add(panelTokenSeguro, 1, 2);
            tabla.Controls.Add(lblClave, 0, 3);
            tabla.Controls.Add(txtClave, 1, 3);
            tabla.Controls.Add(chkRecordar, 1, 4);
            tabla.Controls.Add(lblResultado, 0, 5);
            tabla.Controls.Add(acciones, 0, 6);
            tabla.Dock = DockStyle.Fill;
            tabla.Location = new Point(0, 68);
            tabla.Name = "tabla";
            tabla.Padding = new Padding(12);
            tabla.RowCount = 7;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tabla.Size = new Size(720, 372);
            tabla.TabIndex = 0;
            // 
            // lblSitio
            // 
            lblSitio.Dock = DockStyle.Fill;
            lblSitio.Location = new Point(15, 12);
            lblSitio.Name = "lblSitio";
            lblSitio.Size = new Size(126, 36);
            lblSitio.TabIndex = 0;
            lblSitio.Text = "Sitio Jira Cloud:";
            lblSitio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSitio
            // 
            txtSitio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSitio.Location = new Point(147, 15);
            txtSitio.Name = "txtSitio";
            txtSitio.PlaceholderText = "https://empresa.atlassian.net";
            txtSitio.Size = new Size(558, 23);
            txtSitio.TabIndex = 1;
            // 
            // lblCorreo
            // 
            lblCorreo.Dock = DockStyle.Fill;
            lblCorreo.Location = new Point(15, 48);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(126, 36);
            lblCorreo.TabIndex = 2;
            lblCorreo.Text = "Correo Atlassian:";
            lblCorreo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCorreo
            // 
            txtCorreo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCorreo.Location = new Point(147, 51);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "correo@empresa.com";
            txtCorreo.Size = new Size(558, 23);
            txtCorreo.TabIndex = 3;
            // 
            // lblToken
            // 
            lblToken.Dock = DockStyle.Fill;
            lblToken.Location = new Point(15, 84);
            lblToken.Name = "lblToken";
            lblToken.Size = new Size(126, 36);
            lblToken.TabIndex = 4;
            lblToken.Text = "Token temporal:";
            lblToken.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelTokenSeguro
            // 
            panelTokenSeguro.ColumnCount = 3;
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            panelTokenSeguro.Controls.Add(txtToken, 0, 0);
            panelTokenSeguro.Controls.Add(btnVerToken, 1, 0);
            panelTokenSeguro.Controls.Add(btnCopiarToken, 2, 0);
            panelTokenSeguro.Dock = DockStyle.Fill;
            panelTokenSeguro.Location = new Point(147, 87);
            panelTokenSeguro.Name = "panelTokenSeguro";
            panelTokenSeguro.RowCount = 1;
            panelTokenSeguro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelTokenSeguro.Size = new Size(558, 30);
            panelTokenSeguro.TabIndex = 7;
            // 
            // txtToken
            // 
            txtToken.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtToken.Location = new Point(0, 3);
            txtToken.Margin = new Padding(0, 0, 2, 0);
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(444, 23);
            txtToken.TabIndex = 5;
            txtToken.UseSystemPasswordChar = true;
            // 
            // btnVerToken
            // 
            btnVerToken.AccessibleName = "Mostrar token";
            btnVerToken.Dock = DockStyle.Fill;
            btnVerToken.Location = new Point(448, 3);
            btnVerToken.Margin = new Padding(2, 3, 2, 3);
            btnVerToken.Name = "btnVerToken";
            btnVerToken.Size = new Size(40, 24);
            btnVerToken.TabIndex = 8;
            btnVerToken.Click += btnVerToken_Click;
            // 
            // btnCopiarToken
            // 
            btnCopiarToken.Dock = DockStyle.Fill;
            btnCopiarToken.Location = new Point(492, 0);
            btnCopiarToken.Margin = new Padding(2, 0, 0, 0);
            btnCopiarToken.Name = "btnCopiarToken";
            btnCopiarToken.Size = new Size(78, 30);
            btnCopiarToken.TabIndex = 9;
            btnCopiarToken.Text = "Copiar";
            btnCopiarToken.Click += btnCopiarToken_Click;
            // 
            // lblClave
            // 
            lblClave.Dock = DockStyle.Fill;
            lblClave.Location = new Point(15, 120);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(126, 36);
            lblClave.TabIndex = 6;
            lblClave.Text = "Clave de la Issue:";
            lblClave.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtClave
            // 
            txtClave.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtClave.Location = new Point(147, 123);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(558, 23);
            txtClave.TabIndex = 7;
            // 
            // chkRecordar
            // 
            chkRecordar.AutoSize = true;
            chkRecordar.Dock = DockStyle.Left;
            chkRecordar.Location = new Point(147, 159);
            chkRecordar.Name = "chkRecordar";
            chkRecordar.Size = new Size(238, 28);
            chkRecordar.TabIndex = 8;
            chkRecordar.Text = "Recordar mis datos en este PC (cifrados)";
            // 
            // lblResultado
            // 
            lblResultado.AutoEllipsis = true;
            tabla.SetColumnSpan(lblResultado, 2);
            lblResultado.Dock = DockStyle.Fill;
            lblResultado.Location = new Point(15, 190);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(690, 128);
            lblResultado.TabIndex = 9;
            lblResultado.Text = "Introduce tus datos y pulsa Consultar.";
            // 
            // acciones
            // 
            tabla.SetColumnSpan(acciones, 2);
            acciones.Controls.Add(btnCerrar);
            acciones.Controls.Add(btnConsultar);
            acciones.Controls.Add(btnAbrirJira);
            acciones.Controls.Add(btnComentarios);
            acciones.Controls.Add(btnGestionar);
            acciones.Controls.Add(btnIncidencias);
            acciones.Dock = DockStyle.Fill;
            acciones.FlowDirection = FlowDirection.RightToLeft;
            acciones.Location = new Point(15, 321);
            acciones.Name = "acciones";
            acciones.Size = new Size(690, 36);
            acciones.TabIndex = 10;
            // 
            // btnCerrar
            // 
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(597, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(90, 23);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "Cerrar";
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(491, 3);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(100, 23);
            btnConsultar.TabIndex = 1;
            btnConsultar.Text = "Consultar";
            // 
            // btnAbrirJira
            // 
            btnAbrirJira.Enabled = false;
            btnAbrirJira.Location = new Point(373, 3);
            btnAbrirJira.Name = "btnAbrirJira";
            btnAbrirJira.Size = new Size(112, 23);
            btnAbrirJira.TabIndex = 2;
            btnAbrirJira.Text = "Abrir en Jira";
            // 
            // btnComentarios
            // 
            btnComentarios.Enabled = false;
            btnComentarios.Location = new Point(262, 3);
            btnComentarios.Name = "btnComentarios";
            btnComentarios.Size = new Size(112, 23);
            btnComentarios.TabIndex = 3;
            btnComentarios.Text = "Comentarios";
            // 
            // btnGestionar
            // 
            btnGestionar.Enabled = false;
            btnGestionar.Location = new Point(162, 3);
            btnGestionar.Name = "btnGestionar";
            btnGestionar.Size = new Size(94, 23);
            btnGestionar.TabIndex = 4;
            btnGestionar.Text = "Gestionar";
            // 
            // btnIncidencias
            // 
            btnIncidencias.Location = new Point(56, 3);
            btnIncidencias.Name = "btnIncidencias";
            btnIncidencias.Size = new Size(106, 23);
            btnIncidencias.TabIndex = 5;
            btnIncidencias.Text = "Incidencias";
            // 
            // cabecera
            // 
            cabecera.Controls.Add(lblTitulo);
            cabecera.Dock = DockStyle.Top;
            cabecera.Location = new Point(0, 0);
            cabecera.Name = "cabecera";
            cabecera.Padding = new Padding(19, 13, 19, 7);
            cabecera.Size = new Size(720, 68);
            cabecera.TabIndex = 1;
            cabecera.Tag = "card";
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(19, 13);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(682, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "⌕  CONSULTAR INCIDENCIA DE JIRA";
            // 
            // FrmConsultaJira
            // 
            AcceptButton = btnConsultar;
            CancelButton = btnCerrar;
            ClientSize = new Size(720, 440);
            Controls.Add(tabla);
            Controls.Add(cabecera);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConsultaJira";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consultar incidencia Jira";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            panelTokenSeguro.ResumeLayout(false);
            panelTokenSeguro.PerformLayout();
            acciones.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            ResumeLayout(false);

        }
    }
}
