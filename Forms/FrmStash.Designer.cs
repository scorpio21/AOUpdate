using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmStash
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel layoutGuardar;
        private FlowLayoutPanel barraAcciones;
        private Label lblTitulo;
        private Label lblMensaje;
        private Label lblLista;
        private TextBox txtMensaje;
        private CheckBox chkIncluirNoSeguidos;
        private Button btnGuardar;
        private Button btnAplicar;
        private Button btnPop;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnCancelarOperacion;
        private Button btnCerrar;
        private ListView lvStashes;
        private ColumnHeader colRef;
        private ColumnHeader colDescripcion;
        private RichTextBox txtVistaPrevia;
        private TableLayoutPanel layoutVistaPrevia;
        private CheckBox chkAjustarLineas;
        private SplitContainer splitDatos;
        private Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutPrincipal = new TableLayoutPanel();
            layoutGuardar = new TableLayoutPanel();
            barraAcciones = new FlowLayoutPanel();
            lblTitulo = new Label();
            lblMensaje = new Label();
            lblLista = new Label();
            txtMensaje = new TextBox();
            chkIncluirNoSeguidos = new CheckBox();
            btnGuardar = new Button();
            btnAplicar = new Button();
            btnPop = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnCancelarOperacion = new Button();
            btnCerrar = new Button();
            lvStashes = new ListView();
            colRef = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            txtVistaPrevia = new RichTextBox();
            layoutVistaPrevia = new TableLayoutPanel();
            chkAjustarLineas = new CheckBox();
            splitDatos = new SplitContainer();
            lblEstado = new Label();
            layoutPrincipal.SuspendLayout();
            layoutGuardar.SuspendLayout();
            barraAcciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitDatos).BeginInit();
            splitDatos.Panel1.SuspendLayout();
            splitDatos.Panel2.SuspendLayout();
            splitDatos.SuspendLayout();
            SuspendLayout();
            // layoutPrincipal
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(layoutGuardar, 0, 1);
            layoutPrincipal.Controls.Add(lblLista, 0, 2);
            layoutPrincipal.Controls.Add(splitDatos, 0, 3);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4);
            layoutPrincipal.Controls.Add(lblEstado, 0, 5);
            layoutPrincipal.Name = "layoutPrincipal";
            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Padding = new Padding(12, 8, 0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Git Stash — guardar cambios temporalmente";
            // layoutGuardar
            layoutGuardar.ColumnCount = 3;
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
            layoutGuardar.RowCount = 1;
            layoutGuardar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGuardar.Dock = DockStyle.Fill;
            layoutGuardar.Padding = new Padding(10, 4, 10, 4);
            layoutGuardar.Controls.Add(lblMensaje, 0, 0);
            layoutGuardar.Controls.Add(txtMensaje, 1, 0);
            layoutGuardar.Controls.Add(chkIncluirNoSeguidos, 2, 0);
            layoutGuardar.Name = "layoutGuardar";
            // lblMensaje
            lblMensaje.Text = "Mensaje:";
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            lblMensaje.Name = "lblMensaje";
            // txtMensaje
            txtMensaje.Dock = DockStyle.Fill;
            txtMensaje.Margin = new Padding(4, 8, 5, 8);
            txtMensaje.PlaceholderText = "Descripción opcional del guardado";
            txtMensaje.Name = "txtMensaje";
            // chkIncluirNoSeguidos
            chkIncluirNoSeguidos.Text = "Incluir archivos nuevos (-u)";
            chkIncluirNoSeguidos.Dock = DockStyle.Fill;
            chkIncluirNoSeguidos.Name = "chkIncluirNoSeguidos";
            // lblLista
            lblLista.Dock = DockStyle.Fill;
            lblLista.Padding = new Padding(12, 4, 0, 0);
            lblLista.Name = "lblLista";
            lblLista.Text = "Guardados temporales (selecciona uno para ver sus cambios)";
            // splitDatos
            splitDatos.Dock = DockStyle.Fill;
            splitDatos.Margin = new Padding(10, 0, 10, 0);
            splitDatos.Name = "splitDatos";
            splitDatos.SplitterDistance = 360;
            splitDatos.SplitterWidth = 6;
            splitDatos.Panel1.Controls.Add(lvStashes);
            splitDatos.Panel2.Controls.Add(layoutVistaPrevia);
            // layoutVistaPrevia
            layoutVistaPrevia.Name = "layoutVistaPrevia";
            layoutVistaPrevia.Dock = DockStyle.Fill;
            layoutVistaPrevia.Margin = new Padding(0);
            layoutVistaPrevia.ColumnCount = 1;
            layoutVistaPrevia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutVistaPrevia.RowCount = 2;
            layoutVistaPrevia.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layoutVistaPrevia.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutVistaPrevia.Controls.Add(chkAjustarLineas, 0, 0);
            layoutVistaPrevia.Controls.Add(txtVistaPrevia, 0, 1);
            // chkAjustarLineas
            chkAjustarLineas.Name = "chkAjustarLineas";
            chkAjustarLineas.Text = "Ajustar líneas del diff";
            chkAjustarLineas.Checked = true;
            chkAjustarLineas.AutoSize = true;
            chkAjustarLineas.Anchor = AnchorStyles.Left;
            chkAjustarLineas.Margin = new Padding(7, 5, 0, 0);
            chkAjustarLineas.CheckedChanged += chkAjustarLineas_CheckedChanged;
            // lvStashes
            lvStashes.Dock = DockStyle.Fill;
            lvStashes.FullRowSelect = true;
            lvStashes.HideSelection = false;
            lvStashes.MultiSelect = false;
            lvStashes.View = View.Details;
            lvStashes.Columns.AddRange(new ColumnHeader[] { colRef, colDescripcion });
            lvStashes.Name = "lvStashes";
            lvStashes.SelectedIndexChanged += lvStashes_SelectedIndexChanged;
            colRef.Text = "Stash";
            colRef.Width = 90;
            colDescripcion.Text = "Descripción";
            colDescripcion.Width = 255;
            // txtVistaPrevia
            txtVistaPrevia.Dock = DockStyle.Fill;
            txtVistaPrevia.ReadOnly = true;
            txtVistaPrevia.WordWrap = true;
            txtVistaPrevia.ScrollBars = RichTextBoxScrollBars.Both;
            txtVistaPrevia.Font = new Font("Consolas", 9.5F);
            txtVistaPrevia.Text = "Selecciona un stash para ver el diff.";
            txtVistaPrevia.Name = "txtVistaPrevia";
            // barraAcciones
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.FlowDirection = FlowDirection.LeftToRight;
            barraAcciones.WrapContents = true;
            barraAcciones.Padding = new Padding(10, 5, 0, 0);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnAplicar);
            barraAcciones.Controls.Add(btnPop);
            barraAcciones.Controls.Add(btnEliminar);
            barraAcciones.Controls.Add(btnActualizar);
            barraAcciones.Controls.Add(btnCancelarOperacion);
            barraAcciones.Controls.Add(btnCerrar);
            // buttons
            btnGuardar.Name = "btnGuardar"; btnGuardar.Text = "Guardar"; btnGuardar.Size = new Size(92, 31); btnGuardar.Click += btnGuardar_Click;
            btnAplicar.Name = "btnAplicar"; btnAplicar.Text = "Aplicar"; btnAplicar.Size = new Size(90, 31); btnAplicar.Click += btnAplicar_Click;
            btnPop.Name = "btnPop"; btnPop.Text = "Recuperar (Pop)"; btnPop.Size = new Size(127, 31); btnPop.Click += btnPop_Click;
            btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar"; btnEliminar.Size = new Size(95, 31); btnEliminar.Click += btnEliminar_Click;
            btnActualizar.Name = "btnActualizar"; btnActualizar.Text = "Actualizar"; btnActualizar.Size = new Size(95, 31); btnActualizar.Click += btnActualizar_Click;
            btnCancelarOperacion.Name = "btnCancelarOperacion"; btnCancelarOperacion.Text = "Cancelar Git"; btnCancelarOperacion.Size = new Size(105, 31); btnCancelarOperacion.Visible = false; btnCancelarOperacion.Click += btnCancelarOperacion_Click;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(85, 31); btnCerrar.Click += btnCerrar_Click;
            // lblEstado
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Padding = new Padding(12, 5, 0, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Listo.";
            // FrmStash
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 590);
            MinimumSize = new Size(900, 480);
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Gestión de Git Stash";
            Name = "FrmStash";
            Controls.Add(layoutPrincipal);
            FormClosing += FrmStash_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            layoutPrincipal.PerformLayout();
            layoutGuardar.ResumeLayout(false);
            layoutGuardar.PerformLayout();
            barraAcciones.ResumeLayout(false);
            splitDatos.Panel1.ResumeLayout(false);
            splitDatos.Panel2.ResumeLayout(false);
            layoutVistaPrevia.ResumeLayout(false);
            layoutVistaPrevia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitDatos).EndInit();
            splitDatos.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
