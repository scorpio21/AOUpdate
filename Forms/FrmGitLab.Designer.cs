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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGitLab));
            layout = new TableLayoutPanel();
            lblTitulo = new Label();
            cabecera = new TableLayoutPanel();
            lblServidor = new Label();
            txtServidor = new TextBox();
            lblToken = new Label();
            txtToken = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            chkPrivado = new CheckBox();
            lvProyectos = new ListView();
            colNombre = new ColumnHeader();
            colRuta = new ColumnHeader();
            colVisibilidad = new ColumnHeader();
            acciones = new FlowLayoutPanel();
            btnListar = new Button();
            btnCrear = new Button();
            btnCopiarUrl = new Button();
            btnCancelarOperacion = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            layout.SuspendLayout();
            cabecera.SuspendLayout();
            acciones.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            layout.Controls.Add(lblTitulo, 0, 0);
            layout.Controls.Add(cabecera, 0, 1);
            layout.Controls.Add(lvProyectos, 0, 2);
            layout.Controls.Add(acciones, 0, 3);
            layout.Controls.Add(lblEstado, 0, 4);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(16);
            layout.RowCount = 5;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            layout.Size = new Size(850, 570);
            layout.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.Location = new Point(19, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(812, 42);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GitLab — gestionar proyectos";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cabecera
            // 
            cabecera.ColumnCount = 3;
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            cabecera.Controls.Add(lblServidor, 0, 0);
            cabecera.Controls.Add(txtServidor, 1, 0);
            cabecera.Controls.Add(lblToken, 0, 1);
            cabecera.Controls.Add(txtToken, 1, 1);
            cabecera.Controls.Add(lblNombre, 0, 2);
            cabecera.Controls.Add(txtNombre, 1, 2);
            cabecera.Controls.Add(chkPrivado, 2, 2);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(19, 61);
            cabecera.Name = "cabecera";
            cabecera.RowCount = 3;
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            cabecera.Size = new Size(812, 124);
            cabecera.TabIndex = 1;
            // 
            // lblServidor
            // 
            lblServidor.Dock = DockStyle.Fill;
            lblServidor.Location = new Point(3, 0);
            lblServidor.Name = "lblServidor";
            lblServidor.Size = new Size(89, 40);
            lblServidor.TabIndex = 0;
            lblServidor.Text = "Servidor:";
            lblServidor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtServidor
            // 
            txtServidor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtServidor.Location = new Point(98, 7);
            txtServidor.Margin = new Padding(3, 7, 5, 4);
            txtServidor.Name = "txtServidor";
            txtServidor.Size = new Size(584, 23);
            txtServidor.TabIndex = 1;
            txtServidor.Text = "https://gitlab.com";
            // 
            // lblToken
            // 
            lblToken.Dock = DockStyle.Fill;
            lblToken.Location = new Point(3, 40);
            lblToken.Name = "lblToken";
            lblToken.Size = new Size(89, 40);
            lblToken.TabIndex = 2;
            lblToken.Text = "Token API:";
            lblToken.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtToken
            // 
            txtToken.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtToken.Location = new Point(98, 47);
            txtToken.Margin = new Padding(3, 7, 5, 4);
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(584, 23);
            txtToken.TabIndex = 3;
            txtToken.UseSystemPasswordChar = true;
            // 
            // lblNombre
            // 
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.Location = new Point(3, 80);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(89, 44);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nuevo proyecto:";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(98, 87);
            txtNombre.Margin = new Padding(3, 7, 5, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(584, 23);
            txtNombre.TabIndex = 5;
            // 
            // chkPrivado
            // 
            chkPrivado.AutoSize = true;
            chkPrivado.Checked = true;
            chkPrivado.CheckState = CheckState.Checked;
            chkPrivado.Location = new Point(695, 91);
            chkPrivado.Margin = new Padding(8, 11, 0, 0);
            chkPrivado.Name = "chkPrivado";
            chkPrivado.Size = new Size(66, 19);
            chkPrivado.TabIndex = 6;
            chkPrivado.Text = "Privado";
            // 
            // lvProyectos
            // 
            lvProyectos.Columns.AddRange(new ColumnHeader[] { colNombre, colRuta, colVisibilidad });
            lvProyectos.Dock = DockStyle.Fill;
            lvProyectos.FullRowSelect = true;
            lvProyectos.Location = new Point(19, 191);
            lvProyectos.MultiSelect = false;
            lvProyectos.Name = "lvProyectos";
            lvProyectos.Size = new Size(812, 286);
            lvProyectos.TabIndex = 2;
            lvProyectos.UseCompatibleStateImageBehavior = false;
            lvProyectos.View = View.Details;
            // 
            // colNombre
            // 
            colNombre.Text = "Proyecto";
            colNombre.Width = 190;
            // 
            // colRuta
            // 
            colRuta.Text = "Ruta GitLab";
            colRuta.Width = 390;
            // 
            // colVisibilidad
            // 
            colVisibilidad.Text = "Visibilidad";
            colVisibilidad.Width = 105;
            // 
            // acciones
            // 
            acciones.Controls.Add(btnListar);
            acciones.Controls.Add(btnCrear);
            acciones.Controls.Add(btnCopiarUrl);
            acciones.Controls.Add(btnCancelarOperacion);
            acciones.Controls.Add(btnCerrar);
            acciones.Dock = DockStyle.Fill;
            acciones.Location = new Point(19, 483);
            acciones.Name = "acciones";
            acciones.Padding = new Padding(0, 5, 0, 0);
            acciones.Size = new Size(812, 41);
            acciones.TabIndex = 3;
            acciones.WrapContents = false;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(3, 8);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(100, 31);
            btnListar.TabIndex = 0;
            btnListar.Text = "Consultar";
            btnListar.Click += btnListar_Click;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(109, 8);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(120, 31);
            btnCrear.TabIndex = 1;
            btnCrear.Text = "Crear proyecto";
            btnCrear.Click += btnCrear_Click;
            // 
            // btnCopiarUrl
            // 
            btnCopiarUrl.Location = new Point(235, 8);
            btnCopiarUrl.Name = "btnCopiarUrl";
            btnCopiarUrl.Size = new Size(120, 31);
            btnCopiarUrl.TabIndex = 2;
            btnCopiarUrl.Text = "Copiar URL Git";
            btnCopiarUrl.Click += btnCopiarUrl_Click;
            // 
            // btnCancelarOperacion
            // 
            btnCancelarOperacion.Enabled = false;
            btnCancelarOperacion.Location = new Point(361, 8);
            btnCancelarOperacion.Name = "btnCancelarOperacion";
            btnCancelarOperacion.Size = new Size(135, 31);
            btnCancelarOperacion.TabIndex = 3;
            btnCancelarOperacion.Text = "Cancelar operación";
            btnCancelarOperacion.Click += btnCancelarOperacion_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(502, 8);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(85, 31);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoEllipsis = true;
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(19, 527);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(812, 27);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Token solo en memoria. No se modifica origin ni se publica código automáticamente.";
            // 
            // FrmGitLab
            // 
            ClientSize = new Size(850, 570);
            Controls.Add(layout);
            MinimumSize = new Size(650, 410);
            Name = "FrmGitLab";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Proyectos GitLab";
            layout.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            cabecera.PerformLayout();
            acciones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
