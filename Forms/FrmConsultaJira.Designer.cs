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
            cabecera = new Panel();
            lblTitulo = new Label();
            txtSitio = new TextBox();
            txtCorreo = new TextBox();
            txtToken = new TextBox();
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
            lblSitio = new Label();
            lblCorreo = new Label();
            lblToken = new Label();
            lblClave = new Label();

            SuspendLayout();
            Name = "FrmConsultaJira";
            Text = "Consultar incidencia Jira";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(720, 440);
            tabla.Name = "tabla";
            tabla.Dock = DockStyle.Fill;
            tabla.Padding = new Padding(12);
            tabla.ColumnCount = 2;
            tabla.RowCount = 7;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));

            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            lblSitio.Name = "lblSitio"; lblSitio.Text = "Sitio Jira Cloud:";
            lblCorreo.Name = "lblCorreo"; lblCorreo.Text = "Correo Atlassian:";
            lblToken.Name = "lblToken"; lblToken.Text = "Token temporal:";
            lblClave.Name = "lblClave"; lblClave.Text = "Clave de la Issue:";
            lblSitio.Dock = DockStyle.Fill; lblSitio.TextAlign = ContentAlignment.MiddleLeft;
            lblCorreo.Dock = DockStyle.Fill; lblCorreo.TextAlign = ContentAlignment.MiddleLeft;
            lblToken.Dock = DockStyle.Fill; lblToken.TextAlign = ContentAlignment.MiddleLeft;
            lblClave.Dock = DockStyle.Fill; lblClave.TextAlign = ContentAlignment.MiddleLeft;

            txtSitio.Name = "txtSitio"; txtSitio.Dock = DockStyle.Fill;
            txtSitio.PlaceholderText = "https://empresa.atlassian.net";
            txtCorreo.Name = "txtCorreo"; txtCorreo.Dock = DockStyle.Fill;
            txtCorreo.PlaceholderText = "correo@empresa.com";
            txtToken.Name = "txtToken"; txtToken.Dock = DockStyle.Fill;
            txtToken.UseSystemPasswordChar = true;
            txtClave.Name = "txtClave"; txtClave.Dock = DockStyle.Fill;
            tabla.Controls.Add(lblSitio, 0, 0); tabla.Controls.Add(txtSitio, 1, 0);
            tabla.Controls.Add(lblCorreo, 0, 1); tabla.Controls.Add(txtCorreo, 1, 1);
            tabla.Controls.Add(lblToken, 0, 2); tabla.Controls.Add(txtToken, 1, 2);
            tabla.Controls.Add(lblClave, 0, 3); tabla.Controls.Add(txtClave, 1, 3);
            chkRecordar.Name = "chkRecordar";
            chkRecordar.Text = "Recordar mis datos en este PC (cifrados)";
            chkRecordar.AutoSize = true;
            chkRecordar.Dock = DockStyle.Left;
            tabla.Controls.Add(chkRecordar, 1, 4);
            lblResultado.Name = "lblResultado";
            lblResultado.Text = "Introduce tus datos y pulsa Consultar.";
            lblResultado.Dock = DockStyle.Fill;
            lblResultado.AutoEllipsis = true;
            tabla.Controls.Add(lblResultado, 0, 5);
            tabla.SetColumnSpan(lblResultado, 2);
            acciones.Name = "acciones";
            acciones.Dock = DockStyle.Fill;
            acciones.FlowDirection = FlowDirection.RightToLeft;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar";
            btnCerrar.Width = 90; btnCerrar.DialogResult = DialogResult.Cancel;
            btnConsultar.Name = "btnConsultar"; btnConsultar.Text = "Consultar"; btnConsultar.Width = 100;
            btnAbrirJira.Name = "btnAbrirJira"; btnAbrirJira.Text = "Abrir en Jira";
            btnAbrirJira.Width = 112; btnAbrirJira.Enabled = false;
            btnComentarios.Name = "btnComentarios"; btnComentarios.Text = "Comentarios";
            btnComentarios.Width = 105; btnComentarios.Enabled = false;
            btnGestionar.Name = "btnGestionar"; btnGestionar.Text = "Gestionar";
            btnGestionar.Width = 94; btnGestionar.Enabled = false;
            btnIncidencias.Name = "btnIncidencias"; btnIncidencias.Text = "Incidencias"; btnIncidencias.Width = 100;
            acciones.Controls.Add(btnCerrar); acciones.Controls.Add(btnConsultar);
            acciones.Controls.Add(btnAbrirJira); acciones.Controls.Add(btnComentarios);
            acciones.Controls.Add(btnGestionar); acciones.Controls.Add(btnIncidencias);
            tabla.Controls.Add(acciones, 0, 6);
            tabla.SetColumnSpan(acciones, 2);
            Controls.Add(tabla);
            cabecera.Name = "cabecera";
            cabecera.Dock = DockStyle.Top;
            cabecera.Height = 68;
            cabecera.Padding = new Padding(19, 13, 19, 7);
            cabecera.Tag = "card";
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "⌕  CONSULTAR INCIDENCIA DE JIRA";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            cabecera.Controls.Add(lblTitulo);
            Controls.Add(cabecera);
            AcceptButton = btnConsultar;
            CancelButton = btnCerrar;
            ResumeLayout(false);

        }
    }
}
