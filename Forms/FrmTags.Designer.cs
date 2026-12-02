using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmTags
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel layoutCrear;
        private FlowLayoutPanel barraAcciones;
        private Label lblTitulo;
        private Label lblNombre;
        private Label lblMensaje;
        private Label lblLista;
        private Label lblEstado;
        private TextBox txtNombre;
        private TextBox txtMensaje;
        private ListView lvTags;
        private ColumnHeader colTag;
        private ColumnHeader colPublicado;
        private ColumnHeader colCommit;
        private Button btnCrear;
        private Button btnPublicar;
        private Button btnCheckout;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnCancelarGit;
        private Button btnCerrar;
        private CheckBox chkEliminarRemoto;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTags));
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            layoutCrear = new TableLayoutPanel();
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnCrear = new Button();
            lblMensaje = new Label();
            txtMensaje = new TextBox();
            lblLista = new Label();
            lvTags = new ListView();
            colTag = new ColumnHeader();
            colPublicado = new ColumnHeader();
            colCommit = new ColumnHeader();
            barraAcciones = new FlowLayoutPanel();
            btnPublicar = new Button();
            btnCheckout = new Button();
            btnEliminar = new Button();
            chkEliminarRemoto = new CheckBox();
            btnActualizar = new Button();
            btnCancelarGit = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            layoutPrincipal.SuspendLayout();
            layoutCrear.SuspendLayout();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(layoutCrear, 0, 1);
            layoutPrincipal.Controls.Add(lblLista, 0, 2);
            layoutPrincipal.Controls.Add(lvTags, 0, 3);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4);
            layoutPrincipal.Controls.Add(lblEstado, 0, 5);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutPrincipal.Size = new Size(940, 515);
            layoutPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Location = new Point(15, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(4, 6, 0, 0);
            lblTitulo.Size = new Size(910, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Git Tags — etiquetas de versión";
            // 
            // layoutCrear
            // 
            layoutCrear.ColumnCount = 3;
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            layoutCrear.Controls.Add(lblNombre, 0, 0);
            layoutCrear.Controls.Add(txtNombre, 1, 0);
            layoutCrear.Controls.Add(btnCrear, 2, 0);
            layoutCrear.Controls.Add(lblMensaje, 0, 1);
            layoutCrear.Controls.Add(txtMensaje, 1, 1);
            layoutCrear.Dock = DockStyle.Fill;
            layoutCrear.Location = new Point(15, 61);
            layoutCrear.Name = "layoutCrear";
            layoutCrear.RowCount = 2;
            layoutCrear.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutCrear.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutCrear.Size = new Size(910, 70);
            layoutCrear.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.Location = new Point(3, 0);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(94, 35);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(103, 4);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "v1.0.6";
            txtNombre.Size = new Size(669, 23);
            txtNombre.TabIndex = 1;
            // 
            // btnCrear
            // 
            btnCrear.Dock = DockStyle.Fill;
            btnCrear.Location = new Point(779, 4);
            btnCrear.Margin = new Padding(4);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(127, 27);
            btnCrear.TabIndex = 2;
            btnCrear.Text = "Crear tag";
            btnCrear.Click += btnCrear_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.Location = new Point(3, 35);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(94, 35);
            lblMensaje.TabIndex = 3;
            lblMensaje.Text = "Mensaje:";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMensaje
            // 
            txtMensaje.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMensaje.Location = new Point(103, 39);
            txtMensaje.Margin = new Padding(3, 4, 3, 4);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.PlaceholderText = "Versión publicada";
            txtMensaje.Size = new Size(669, 23);
            txtMensaje.TabIndex = 4;
            // 
            // lblLista
            // 
            lblLista.Dock = DockStyle.Fill;
            lblLista.Location = new Point(15, 134);
            lblLista.Name = "lblLista";
            lblLista.Size = new Size(910, 28);
            lblLista.TabIndex = 2;
            lblLista.Text = "Etiquetas locales y su estado en origin:";
            lblLista.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lvTags
            // 
            lvTags.Columns.AddRange(new ColumnHeader[] { colTag, colPublicado, colCommit });
            lvTags.Dock = DockStyle.Fill;
            lvTags.FullRowSelect = true;
            lvTags.Location = new Point(15, 165);
            lvTags.MultiSelect = false;
            lvTags.Name = "lvTags";
            lvTags.Size = new Size(910, 253);
            lvTags.TabIndex = 3;
            lvTags.UseCompatibleStateImageBehavior = false;
            lvTags.View = View.Details;
            lvTags.SelectedIndexChanged += lvTags_SelectedIndexChanged;
            // 
            // colTag
            // 
            colTag.Text = "Tag";
            colTag.Width = 260;
            // 
            // colPublicado
            // 
            colPublicado.Text = "Publicado en origin";
            colPublicado.Width = 160;
            // 
            // colCommit
            // 
            colCommit.Text = "Commit";
            colCommit.Width = 220;
            // 
            // barraAcciones
            // 
            barraAcciones.AutoScroll = true;
            barraAcciones.Controls.Add(btnPublicar);
            barraAcciones.Controls.Add(btnCheckout);
            barraAcciones.Controls.Add(btnEliminar);
            barraAcciones.Controls.Add(chkEliminarRemoto);
            barraAcciones.Controls.Add(btnActualizar);
            barraAcciones.Controls.Add(btnCancelarGit);
            barraAcciones.Controls.Add(btnCerrar);
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.Location = new Point(15, 424);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(0, 4, 0, 0);
            barraAcciones.Size = new Size(910, 42);
            barraAcciones.TabIndex = 4;
            barraAcciones.WrapContents = false;
            // 
            // btnPublicar
            // 
            btnPublicar.Location = new Point(3, 7);
            btnPublicar.Name = "btnPublicar";
            btnPublicar.Size = new Size(125, 31);
            btnPublicar.TabIndex = 0;
            btnPublicar.Text = "Publicar (Push)";
            btnPublicar.Click += btnPublicar_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.Location = new Point(134, 7);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(142, 31);
            btnCheckout.TabIndex = 1;
            btnCheckout.Text = "Ver tag (checkout)";
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(282, 7);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 31);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // chkEliminarRemoto
            // 
            chkEliminarRemoto.AutoSize = true;
            chkEliminarRemoto.Location = new Point(382, 12);
            chkEliminarRemoto.Margin = new Padding(7, 8, 5, 0);
            chkEliminarRemoto.Name = "chkEliminarRemoto";
            chkEliminarRemoto.Size = new Size(122, 19);
            chkEliminarRemoto.TabIndex = 3;
            chkEliminarRemoto.Text = "También en origin";
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(512, 7);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(95, 31);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCancelarGit
            // 
            btnCancelarGit.Location = new Point(613, 7);
            btnCancelarGit.Name = "btnCancelarGit";
            btnCancelarGit.Size = new Size(105, 31);
            btnCancelarGit.TabIndex = 5;
            btnCancelarGit.Text = "Cancelar Git";
            btnCancelarGit.Visible = false;
            btnCancelarGit.Click += btnCancelarGit_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(724, 7);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(85, 31);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(15, 469);
            lblEstado.Name = "lblEstado";
            lblEstado.Padding = new Padding(4, 7, 0, 0);
            lblEstado.Size = new Size(910, 34);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Listo.";
            // 
            // FrmTags
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 515);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(830, 445);
            Name = "FrmTags";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Gestión de Git Tags";
            FormClosing += FrmTags_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            layoutCrear.ResumeLayout(false);
            layoutCrear.PerformLayout();
            barraAcciones.ResumeLayout(false);
            barraAcciones.PerformLayout();
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
