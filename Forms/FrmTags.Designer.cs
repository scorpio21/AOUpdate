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
            layoutPrincipal = new TableLayoutPanel();
            layoutCrear = new TableLayoutPanel();
            barraAcciones = new FlowLayoutPanel();
            lblTitulo = new Label(); lblNombre = new Label(); lblMensaje = new Label(); lblLista = new Label(); lblEstado = new Label();
            txtNombre = new TextBox(); txtMensaje = new TextBox();
            lvTags = new ListView(); colTag = new ColumnHeader(); colPublicado = new ColumnHeader(); colCommit = new ColumnHeader();
            btnCrear = new Button(); btnPublicar = new Button(); btnCheckout = new Button(); btnEliminar = new Button();
            btnActualizar = new Button(); btnCancelarGit = new Button(); btnCerrar = new Button(); chkEliminarRemoto = new CheckBox();
            layoutPrincipal.SuspendLayout(); layoutCrear.SuspendLayout(); barraAcciones.SuspendLayout(); SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(layoutCrear, 0, 1);
            layoutPrincipal.Controls.Add(lblLista, 0, 2);
            layoutPrincipal.Controls.Add(lvTags, 0, 3);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4);
            layoutPrincipal.Controls.Add(lblEstado, 0, 5);
            layoutPrincipal.Name = "layoutPrincipal";
            // title
            lblTitulo.Dock = DockStyle.Fill; lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Padding = new Padding(4, 6, 0, 0); lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Git Tags — etiquetas de versión";
            // layoutCrear
            layoutCrear.Dock = DockStyle.Fill; layoutCrear.ColumnCount = 3; layoutCrear.RowCount = 2;
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCrear.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            layoutCrear.RowStyles.Add(new RowStyle(SizeType.Percent, 50F)); layoutCrear.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutCrear.Controls.Add(lblNombre, 0, 0); layoutCrear.Controls.Add(txtNombre, 1, 0);
            layoutCrear.Controls.Add(btnCrear, 2, 0); layoutCrear.Controls.Add(lblMensaje, 0, 1);
            layoutCrear.Controls.Add(txtMensaje, 1, 1); layoutCrear.Name = "layoutCrear";
            lblNombre.Dock = DockStyle.Fill; lblNombre.Text = "Nombre:"; lblNombre.TextAlign = ContentAlignment.MiddleLeft; lblNombre.Name = "lblNombre";
            lblMensaje.Dock = DockStyle.Fill; lblMensaje.Text = "Mensaje:"; lblMensaje.TextAlign = ContentAlignment.MiddleLeft; lblMensaje.Name = "lblMensaje";
            txtNombre.Dock = DockStyle.Fill; txtNombre.Margin = new Padding(3, 4, 3, 4); txtNombre.PlaceholderText = "v1.0.4"; txtNombre.Name = "txtNombre";
            txtMensaje.Dock = DockStyle.Fill; txtMensaje.Margin = new Padding(3, 4, 3, 4); txtMensaje.PlaceholderText = "Versión publicada"; txtMensaje.Name = "txtMensaje";
            btnCrear.Dock = DockStyle.Fill; btnCrear.Margin = new Padding(4); btnCrear.Text = "Crear tag";
            btnCrear.Name = "btnCrear"; btnCrear.Click += btnCrear_Click;
            lblLista.Dock = DockStyle.Fill; lblLista.Text = "Etiquetas locales y su estado en origin:"; lblLista.TextAlign = ContentAlignment.MiddleLeft; lblLista.Name = "lblLista";
            // lvTags
            lvTags.Dock = DockStyle.Fill; lvTags.FullRowSelect = true; lvTags.MultiSelect = false;
            lvTags.HideSelection = false; lvTags.View = View.Details; lvTags.Name = "lvTags";
            lvTags.Columns.AddRange(new ColumnHeader[] { colTag, colPublicado, colCommit });
            colTag.Text = "Tag"; colTag.Width = 260;
            colPublicado.Text = "Publicado en origin"; colPublicado.Width = 160;
            colCommit.Text = "Commit"; colCommit.Width = 220;
            lvTags.SelectedIndexChanged += lvTags_SelectedIndexChanged;
            // barraAcciones
            barraAcciones.Dock = DockStyle.Fill; barraAcciones.FlowDirection = FlowDirection.LeftToRight;
            barraAcciones.WrapContents = false; barraAcciones.AutoScroll = true; barraAcciones.Padding = new Padding(0, 4, 0, 0);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Controls.AddRange(new Control[] { btnPublicar, btnCheckout, btnEliminar, chkEliminarRemoto, btnActualizar, btnCancelarGit, btnCerrar });
            btnPublicar.Name = "btnPublicar"; btnPublicar.Text = "Publicar (Push)"; btnPublicar.Size = new Size(125, 31); btnPublicar.Click += btnPublicar_Click;
            btnCheckout.Name = "btnCheckout"; btnCheckout.Text = "Ver tag (checkout)"; btnCheckout.Size = new Size(142, 31); btnCheckout.Click += btnCheckout_Click;
            btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar"; btnEliminar.Size = new Size(90, 31); btnEliminar.Click += btnEliminar_Click;
            chkEliminarRemoto.Name = "chkEliminarRemoto"; chkEliminarRemoto.Text = "También en origin"; chkEliminarRemoto.AutoSize = true;
            chkEliminarRemoto.Margin = new Padding(7, 8, 5, 0);
            btnActualizar.Name = "btnActualizar"; btnActualizar.Text = "Actualizar"; btnActualizar.Size = new Size(95, 31); btnActualizar.Click += btnActualizar_Click;
            btnCancelarGit.Name = "btnCancelarGit"; btnCancelarGit.Text = "Cancelar Git"; btnCancelarGit.Size = new Size(105, 31);
            btnCancelarGit.Visible = false; btnCancelarGit.Click += btnCancelarGit_Click;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(85, 31); btnCerrar.Click += btnCerrar_Click;
            lblEstado.Dock = DockStyle.Fill; lblEstado.Name = "lblEstado"; lblEstado.Padding = new Padding(4, 7, 0, 0);
            lblEstado.Text = "Listo.";
            // FrmTags
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(940, 515); MinimumSize = new Size(830, 445);
            StartPosition = FormStartPosition.CenterParent; Text = "AOUpdate · Gestión de Git Tags";
            Name = "FrmTags"; Controls.Add(layoutPrincipal); FormClosing += FrmTags_FormClosing;
            layoutPrincipal.ResumeLayout(false); layoutCrear.ResumeLayout(false); layoutCrear.PerformLayout();
            barraAcciones.ResumeLayout(false); barraAcciones.PerformLayout(); ResumeLayout(false);
        }
    }
}
