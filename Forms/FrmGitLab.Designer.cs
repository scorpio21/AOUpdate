using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmGitLab
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private TableLayoutPanel cabecera;
        private FlowLayoutPanel acciones;
        private Label lblTitulo, lblServidor, lblToken, lblNombre, lblEstado;
        private TextBox txtServidor, txtToken, txtNombre;
        private CheckBox chkPrivado;
        private ListView lvProyectos;
        private ColumnHeader colNombre, colRuta, colVisibilidad;
        private Button btnListar, btnCrear, btnCopiarUrl, btnCancelarOperacion, btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            layout = new TableLayoutPanel(); cabecera = new TableLayoutPanel(); acciones = new FlowLayoutPanel();
            lblTitulo = new Label(); lblServidor = new Label(); lblToken = new Label();
            lblNombre = new Label(); lblEstado = new Label();
            txtServidor = new TextBox(); txtToken = new TextBox(); txtNombre = new TextBox();
            chkPrivado = new CheckBox(); lvProyectos = new ListView();
            colNombre = new ColumnHeader(); colRuta = new ColumnHeader(); colVisibilidad = new ColumnHeader();
            btnListar = new Button(); btnCrear = new Button(); btnCopiarUrl = new Button();
            btnCancelarOperacion = new Button(); btnCerrar = new Button();
            layout.SuspendLayout(); cabecera.SuspendLayout(); acciones.SuspendLayout(); SuspendLayout();
            layout.Dock = DockStyle.Fill; layout.Name = "layout"; layout.Padding = new Padding(16);
            layout.ColumnCount = 1; layout.RowCount = 5;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            lblTitulo.Text = "GitLab — gestionar proyectos"; lblTitulo.Name = "lblTitulo";
            lblTitulo.Dock = DockStyle.Fill; lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            cabecera.Dock = DockStyle.Fill; cabecera.Name = "cabecera";
            cabecera.ColumnCount = 3; cabecera.RowCount = 3;
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            for (int i = 0; i < 3; i++) cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            lblServidor.Name = "lblServidor"; lblServidor.Text = "Servidor:"; lblServidor.Dock = DockStyle.Fill; lblServidor.TextAlign = ContentAlignment.MiddleLeft;
            txtServidor.Name = "txtServidor"; txtServidor.Text = "https://gitlab.com"; txtServidor.Dock = DockStyle.Fill; txtServidor.Margin = new Padding(3, 7, 5, 4);
            lblToken.Name = "lblToken"; lblToken.Text = "Token API:"; lblToken.Dock = DockStyle.Fill; lblToken.TextAlign = ContentAlignment.MiddleLeft;
            txtToken.Name = "txtToken"; txtToken.Dock = DockStyle.Fill; txtToken.UseSystemPasswordChar = true; txtToken.Margin = new Padding(3, 7, 5, 4);
            lblNombre.Name = "lblNombre"; lblNombre.Text = "Nuevo proyecto:"; lblNombre.Dock = DockStyle.Fill; lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            txtNombre.Name = "txtNombre"; txtNombre.Dock = DockStyle.Fill; txtNombre.Margin = new Padding(3, 7, 5, 4);
            chkPrivado.Name = "chkPrivado"; chkPrivado.Text = "Privado"; chkPrivado.Checked = true; chkPrivado.AutoSize = true; chkPrivado.Margin = new Padding(8, 11, 0, 0);
            cabecera.Controls.Add(lblServidor, 0, 0); cabecera.Controls.Add(txtServidor, 1, 0);
            cabecera.Controls.Add(lblToken, 0, 1); cabecera.Controls.Add(txtToken, 1, 1);
            cabecera.Controls.Add(lblNombre, 0, 2); cabecera.Controls.Add(txtNombre, 1, 2);
            cabecera.Controls.Add(chkPrivado, 2, 2);
            lvProyectos.Name = "lvProyectos"; lvProyectos.Dock = DockStyle.Fill;
            lvProyectos.FullRowSelect = true; lvProyectos.MultiSelect = false; lvProyectos.View = View.Details;
            lvProyectos.HideSelection = false; lvProyectos.Columns.AddRange(new ColumnHeader[] { colNombre, colRuta, colVisibilidad });
            colNombre.Text = "Proyecto"; colNombre.Width = 190;
            colRuta.Text = "Ruta GitLab"; colRuta.Width = 390;
            colVisibilidad.Text = "Visibilidad"; colVisibilidad.Width = 105;
            acciones.Name = "acciones"; acciones.Dock = DockStyle.Fill; acciones.FlowDirection = FlowDirection.LeftToRight;
            acciones.WrapContents = false; acciones.Padding = new Padding(0, 5, 0, 0);
            btnListar.Name = "btnListar"; btnListar.Text = "Consultar"; btnListar.Size = new Size(100, 31); btnListar.Click += btnListar_Click;
            btnCrear.Name = "btnCrear"; btnCrear.Text = "Crear proyecto"; btnCrear.Size = new Size(120, 31); btnCrear.Click += btnCrear_Click;
            btnCopiarUrl.Name = "btnCopiarUrl"; btnCopiarUrl.Text = "Copiar URL Git"; btnCopiarUrl.Size = new Size(120, 31); btnCopiarUrl.Click += btnCopiarUrl_Click;
            btnCancelarOperacion.Name = "btnCancelarOperacion"; btnCancelarOperacion.Text = "Cancelar operación"; btnCancelarOperacion.Size = new Size(135, 31); btnCancelarOperacion.Enabled = false; btnCancelarOperacion.Click += btnCancelarOperacion_Click;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(85, 31); btnCerrar.Click += btnCerrar_Click;
            acciones.Controls.AddRange(new Control[] { btnListar, btnCrear, btnCopiarUrl, btnCancelarOperacion, btnCerrar });
            lblEstado.Name = "lblEstado"; lblEstado.Text = "Token solo en memoria. No se modifica origin ni se publica código automáticamente.";
            lblEstado.Dock = DockStyle.Fill; lblEstado.AutoEllipsis = true;
            layout.Controls.Add(lblTitulo, 0, 0); layout.Controls.Add(cabecera, 0, 1);
            layout.Controls.Add(lvProyectos, 0, 2); layout.Controls.Add(acciones, 0, 3);
            layout.Controls.Add(lblEstado, 0, 4);
            ClientSize = new Size(850, 570); MinimumSize = new Size(650, 410);
            Name = "FrmGitLab"; Text = "AOUpdate · Proyectos GitLab";
            StartPosition = FormStartPosition.CenterParent; Controls.Add(layout);
            cabecera.ResumeLayout(false); cabecera.PerformLayout(); acciones.ResumeLayout(false);
            layout.ResumeLayout(false); ResumeLayout(false);
        }
    }
}
