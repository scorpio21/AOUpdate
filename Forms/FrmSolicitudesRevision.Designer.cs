using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmSolicitudesRevision
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private TableLayoutPanel filaFiltros;
        private FlowLayoutPanel filaBotones;
        private Label lblTitulo;
        private Label lblProveedor;
        private Label lblServidor;
        private Label lblProyecto;
        private Label lblToken;
        private Label lblEstado;
        private FlowLayoutPanel filaToken;
        private CheckBox chkRecordarToken;
        private Button btnOlvidarToken;
        private ComboBox cboProveedor;
        private ComboBox cboEstado;
        private TextBox txtServidor;
        private TextBox txtProyecto;
        private TextBox txtToken;
        private TableLayoutPanel panelTokenSeguro;
        private Button btnVerToken;
        private Button btnCopiarToken;
        private ListView lista;
        private ColumnHeader colNumero;
        private ColumnHeader colTitulo;
        private ColumnHeader colAutor;
        private ColumnHeader colRamas;
        private ColumnHeader colEstado;
        private Button btnConsultar;
        private Button btnAbrir;
        private Button btnDetalles;
        private Button btnCancelar;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSolicitudesRevision));
            layout = new TableLayoutPanel();
            lblTitulo = new Label();
            filaFiltros = new TableLayoutPanel();
            lblProveedor = new Label();
            cboProveedor = new ComboBox();
            lblProyecto = new Label();
            txtProyecto = new TextBox();
            lblServidor = new Label();
            txtServidor = new TextBox();
            lblToken = new Label();
            txtToken = new TextBox();
            panelTokenSeguro = new TableLayoutPanel();
            btnVerToken = new Button();
            btnCopiarToken = new Button();
            filaToken = new FlowLayoutPanel();
            chkRecordarToken = new CheckBox();
            btnOlvidarToken = new Button();
            lista = new ListView();
            colNumero = new ColumnHeader();
            colTitulo = new ColumnHeader();
            colAutor = new ColumnHeader();
            colRamas = new ColumnHeader();
            colEstado = new ColumnHeader();
            filaBotones = new FlowLayoutPanel();
            cboEstado = new ComboBox();
            btnConsultar = new Button();
            btnAbrir = new Button();
            btnDetalles = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            layout.SuspendLayout();
            filaFiltros.SuspendLayout();
            filaBotones.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            layout.Controls.Add(lblTitulo, 0, 0);
            layout.Controls.Add(filaFiltros, 0, 1);
            layout.Controls.Add(lista, 0, 2);
            layout.Controls.Add(filaBotones, 0, 3);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(15);
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layout.Size = new Size(1030, 600);
            layout.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(18, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(994, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Pull Requests y Merge Requests";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // filaFiltros
            // 
            filaFiltros.ColumnCount = 4;
            filaFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            filaFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            filaFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            filaFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            filaFiltros.Controls.Add(lblProveedor, 0, 0);
            filaFiltros.Controls.Add(cboProveedor, 1, 0);
            filaFiltros.Controls.Add(lblProyecto, 2, 0);
            filaFiltros.Controls.Add(txtProyecto, 3, 0);
            filaFiltros.Controls.Add(lblServidor, 0, 1);
            filaFiltros.Controls.Add(txtServidor, 1, 1);
            filaFiltros.Controls.Add(lblToken, 2, 1);
            filaFiltros.Controls.Add(panelTokenSeguro, 3, 1);
            filaFiltros.Controls.Add(filaToken, 0, 2);
            filaFiltros.SetColumnSpan(filaToken, 4);
            filaFiltros.Dock = DockStyle.Fill;
            filaFiltros.Location = new Point(18, 66);
            filaFiltros.Name = "filaFiltros";
            filaFiltros.RowCount = 3;
            filaFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            filaFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            filaFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            filaFiltros.Size = new Size(994, 128);
            filaFiltros.TabIndex = 1;
            // 
            // lblProveedor
            // 
            lblProveedor.Dock = DockStyle.Fill;
            lblProveedor.Location = new Point(3, 0);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(114, 47);
            lblProveedor.TabIndex = 0;
            lblProveedor.Text = "Plataforma";
            lblProveedor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboProveedor
            // 
            cboProveedor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProveedor.Items.AddRange(new object[] { "GitHub", "GitLab" });
            cboProveedor.Location = new Point(123, 3);
            cboProveedor.Name = "cboProveedor";
            cboProveedor.Size = new Size(337, 23);
            cboProveedor.TabIndex = 1;
            cboProveedor.SelectedIndexChanged += cboProveedor_SelectedIndexChanged;
            // 
            // lblProyecto
            // 
            lblProyecto.Dock = DockStyle.Fill;
            lblProyecto.Location = new Point(466, 0);
            lblProyecto.Name = "lblProyecto";
            lblProyecto.Size = new Size(104, 47);
            lblProyecto.TabIndex = 2;
            lblProyecto.Text = "Proyecto";
            lblProyecto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtProyecto
            // 
            txtProyecto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProyecto.Location = new Point(576, 3);
            txtProyecto.Name = "txtProyecto";
            txtProyecto.PlaceholderText = "usuario/repositorio";
            txtProyecto.Size = new Size(415, 23);
            txtProyecto.TabIndex = 3;
            // 
            // lblServidor
            // 
            lblServidor.Dock = DockStyle.Fill;
            lblServidor.Location = new Point(3, 47);
            lblServidor.Name = "lblServidor";
            lblServidor.Size = new Size(114, 47);
            lblServidor.TabIndex = 4;
            lblServidor.Text = "Servidor GitLab";
            lblServidor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtServidor
            // 
            txtServidor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtServidor.Location = new Point(123, 50);
            txtServidor.Name = "txtServidor";
            txtServidor.Size = new Size(337, 23);
            txtServidor.TabIndex = 5;
            txtServidor.Text = "https://gitlab.com";
            // 
            // lblToken
            // 
            lblToken.Dock = DockStyle.Fill;
            lblToken.Location = new Point(466, 47);
            lblToken.Name = "lblToken";
            lblToken.Size = new Size(104, 47);
            lblToken.TabIndex = 6;
            lblToken.Text = "Token (opcional)";
            lblToken.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelTokenSeguro - controles editables desde Visual Studio
            //
            panelTokenSeguro.ColumnCount = 3;
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            panelTokenSeguro.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            panelTokenSeguro.Controls.Add(txtToken, 0, 0);
            panelTokenSeguro.Controls.Add(btnVerToken, 1, 0);
            panelTokenSeguro.Controls.Add(btnCopiarToken, 2, 0);
            panelTokenSeguro.Dock = DockStyle.Fill;
            panelTokenSeguro.Margin = new Padding(3);
            panelTokenSeguro.Name = "panelTokenSeguro";
            panelTokenSeguro.RowCount = 1;
            panelTokenSeguro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelTokenSeguro.TabIndex = 7;
            //
            // btnVerToken
            //
            btnVerToken.Dock = DockStyle.Fill;
            btnVerToken.Margin = new Padding(2, 3, 2, 3);
            btnVerToken.Name = "btnVerToken";
            btnVerToken.Text = "";
            btnVerToken.ImageAlign = ContentAlignment.MiddleCenter;
            btnVerToken.TextImageRelation = TextImageRelation.Overlay;
            btnVerToken.TabIndex = 8;
            btnVerToken.AccessibleName = "Mostrar token";
            btnVerToken.Click += btnVerToken_Click;
            //
            // btnCopiarToken
            //
            btnCopiarToken.Dock = DockStyle.Fill;
            btnCopiarToken.Margin = new Padding(2, 0, 0, 0);
            btnCopiarToken.Name = "btnCopiarToken";
            btnCopiarToken.Text = "Copiar";
            btnCopiarToken.TabIndex = 9;
            btnCopiarToken.Click += btnCopiarToken_Click;
            //
            // txtToken
            // 
            txtToken.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtToken.Location = new Point(576, 50);
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(415, 23);
            txtToken.TabIndex = 7;
            txtToken.UseSystemPasswordChar = true;
            txtToken.Margin = new Padding(0, 0, 2, 0);
            //
            // filaToken - controles editables en el diseñador
            //
            filaToken.Dock = DockStyle.Fill;
            filaToken.Name = "filaToken";
            filaToken.WrapContents = false;
            filaToken.Controls.Add(chkRecordarToken);
            filaToken.Controls.Add(btnOlvidarToken);
            chkRecordarToken.AutoSize = true;
            chkRecordarToken.Name = "chkRecordarToken";
            chkRecordarToken.Text = "Recordar token en este PC (DPAPI)";
            chkRecordarToken.Margin = new Padding(3, 8, 15, 0);
            chkRecordarToken.CheckedChanged += chkRecordarToken_CheckedChanged;
            btnOlvidarToken.AutoSize = true;
            btnOlvidarToken.Name = "btnOlvidarToken";
            btnOlvidarToken.Text = "Eliminar token guardado";
            btnOlvidarToken.Click += btnOlvidarToken_Click;
            // 
            // lista
            // 
            lista.Columns.AddRange(new ColumnHeader[] { colNumero, colTitulo, colAutor, colRamas, colEstado });
            lista.Dock = DockStyle.Fill;
            lista.FullRowSelect = true;
            lista.Location = new Point(18, 166);
            lista.MultiSelect = false;
            lista.Name = "lista";
            lista.Size = new Size(994, 340);
            lista.TabIndex = 2;
            lista.UseCompatibleStateImageBehavior = false;
            lista.View = View.Details;
            lista.SelectedIndexChanged += lista_SelectedIndexChanged;
            lista.DoubleClick += btnAbrir_Click;
            // 
            // colNumero
            // 
            colNumero.Text = "N.º";
            colNumero.Width = 65;
            // 
            // colTitulo
            // 
            colTitulo.Text = "Título";
            colTitulo.Width = 355;
            // 
            // colAutor
            // 
            colAutor.Text = "Autor";
            colAutor.Width = 125;
            // 
            // colRamas
            // 
            colRamas.Text = "Ramas";
            colRamas.Width = 190;
            // 
            // colEstado
            // 
            colEstado.Text = "Estado";
            colEstado.Width = 85;
            // 
            // filaBotones
            // 
            filaBotones.Controls.Add(cboEstado);
            filaBotones.Controls.Add(btnConsultar);
            filaBotones.Controls.Add(btnAbrir);
            filaBotones.Controls.Add(btnDetalles);
            filaBotones.Controls.Add(btnCancelar);
            filaBotones.Controls.Add(btnCerrar);
            filaBotones.Controls.Add(lblEstado);
            filaBotones.Dock = DockStyle.Fill;
            filaBotones.Location = new Point(18, 512);
            filaBotones.Name = "filaBotones";
            filaBotones.Size = new Size(994, 70);
            filaBotones.TabIndex = 3;
            filaBotones.WrapContents = false;
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] { "Abiertas", "Cerradas" });
            cboEstado.Location = new Point(3, 3);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(125, 23);
            cboEstado.TabIndex = 0;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(134, 3);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(120, 34);
            btnConsultar.TabIndex = 1;
            btnConsultar.Text = "Consultar";
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Enabled = false;
            btnAbrir.Location = new Point(260, 3);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(125, 34);
            btnAbrir.TabIndex = 2;
            btnAbrir.Text = "Abrir en web";
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnDetalles
            // 
            btnDetalles.Enabled = false;
            btnDetalles.Location = new Point(391, 3);
            btnDetalles.Name = "btnDetalles";
            btnDetalles.Size = new Size(125, 34);
            btnDetalles.TabIndex = 3;
            btnDetalles.Text = "Comentarios";
            btnDetalles.Click += btnDetalles_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(522, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(102, 34);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(630, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 34);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(741, 9);
            lblEstado.Margin = new Padding(8, 9, 0, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(256, 15);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Tokens cifrados solo si marcas Recordar.";
            // 
            // FrmSolicitudesRevision
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 600);
            Controls.Add(layout);
            MinimumSize = new Size(780, 450);
            Name = "FrmSolicitudesRevision";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Revisión de cambios — AOUpdate";
            layout.ResumeLayout(false);
            filaFiltros.ResumeLayout(false);
            filaFiltros.PerformLayout();
            filaBotones.ResumeLayout(false);
            filaBotones.PerformLayout();
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
