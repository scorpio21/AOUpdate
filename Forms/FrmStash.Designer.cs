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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmStash));
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            layoutGuardar = new TableLayoutPanel();
            lblMensaje = new Label();
            txtMensaje = new TextBox();
            chkIncluirNoSeguidos = new CheckBox();
            lblLista = new Label();
            splitDatos = new SplitContainer();
            lvStashes = new ListView();
            colRef = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            layoutVistaPrevia = new TableLayoutPanel();
            chkAjustarLineas = new CheckBox();
            txtVistaPrevia = new RichTextBox();
            barraAcciones = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnAplicar = new Button();
            btnPop = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnCancelarOperacion = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            layoutPrincipal.SuspendLayout();
            layoutGuardar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitDatos).BeginInit();
            splitDatos.Panel1.SuspendLayout();
            splitDatos.Panel2.SuspendLayout();
            splitDatos.SuspendLayout();
            layoutVistaPrevia.SuspendLayout();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(layoutGuardar, 0, 1);
            layoutPrincipal.Controls.Add(lblLista, 0, 2);
            layoutPrincipal.Controls.Add(splitDatos, 0, 3);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4);
            layoutPrincipal.Controls.Add(lblEstado, 0, 5);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layoutPrincipal.Size = new Size(970, 590);
            layoutPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Location = new Point(3, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(12, 8, 0, 0);
            lblTitulo.Size = new Size(964, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Git Stash — guardar cambios temporalmente";
            // 
            // layoutGuardar
            // 
            layoutGuardar.ColumnCount = 3;
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutGuardar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
            layoutGuardar.Controls.Add(lblMensaje, 0, 0);
            layoutGuardar.Controls.Add(txtMensaje, 1, 0);
            layoutGuardar.Controls.Add(chkIncluirNoSeguidos, 2, 0);
            layoutGuardar.Dock = DockStyle.Fill;
            layoutGuardar.Location = new Point(3, 51);
            layoutGuardar.Name = "layoutGuardar";
            layoutGuardar.Padding = new Padding(10, 4, 10, 4);
            layoutGuardar.RowCount = 1;
            layoutGuardar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutGuardar.Size = new Size(964, 42);
            layoutGuardar.TabIndex = 1;
            // 
            // lblMensaje
            // 
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.Location = new Point(13, 4);
            lblMensaje.Margin = new Padding(3, 0, 3, 0);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(72, 34);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "Mensaje:";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMensaje
            // 
            txtMensaje.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMensaje.Location = new Point(92, 9);
            txtMensaje.Margin = new Padding(4, 0, 5, 0);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.PlaceholderText = "Descripción opcional del guardado";
            txtMensaje.Size = new Size(662, 23);
            txtMensaje.TabIndex = 1;
            // 
            // chkIncluirNoSeguidos
            // 
            chkIncluirNoSeguidos.Dock = DockStyle.Fill;
            chkIncluirNoSeguidos.Location = new Point(762, 7);
            chkIncluirNoSeguidos.Name = "chkIncluirNoSeguidos";
            chkIncluirNoSeguidos.Size = new Size(189, 28);
            chkIncluirNoSeguidos.TabIndex = 2;
            chkIncluirNoSeguidos.Text = "Incluir archivos nuevos (-u)";
            // 
            // lblLista
            // 
            lblLista.Dock = DockStyle.Fill;
            lblLista.Location = new Point(3, 96);
            lblLista.Name = "lblLista";
            lblLista.Padding = new Padding(12, 4, 0, 0);
            lblLista.Size = new Size(964, 29);
            lblLista.TabIndex = 2;
            lblLista.Text = "Guardados temporales (selecciona uno para ver sus cambios)";
            // 
            // splitDatos
            // 
            splitDatos.Dock = DockStyle.Fill;
            splitDatos.Location = new Point(10, 125);
            splitDatos.Margin = new Padding(10, 0, 10, 0);
            splitDatos.Name = "splitDatos";
            // 
            // splitDatos.Panel1
            // 
            splitDatos.Panel1.Controls.Add(lvStashes);
            // 
            // splitDatos.Panel2
            // 
            splitDatos.Panel2.Controls.Add(layoutVistaPrevia);
            splitDatos.Size = new Size(950, 381);
            splitDatos.SplitterDistance = 766;
            splitDatos.SplitterWidth = 6;
            splitDatos.TabIndex = 3;
            // 
            // lvStashes
            // 
            lvStashes.Columns.AddRange(new ColumnHeader[] { colRef, colDescripcion });
            lvStashes.Dock = DockStyle.Fill;
            lvStashes.FullRowSelect = true;
            lvStashes.Location = new Point(0, 0);
            lvStashes.MultiSelect = false;
            lvStashes.Name = "lvStashes";
            lvStashes.Size = new Size(766, 381);
            lvStashes.TabIndex = 0;
            lvStashes.UseCompatibleStateImageBehavior = false;
            lvStashes.View = View.Details;
            lvStashes.SelectedIndexChanged += lvStashes_SelectedIndexChanged;
            // 
            // colRef
            // 
            colRef.Text = "Stash";
            colRef.Width = 90;
            // 
            // colDescripcion
            // 
            colDescripcion.Text = "Descripción";
            colDescripcion.Width = 255;
            // 
            // layoutVistaPrevia
            // 
            layoutVistaPrevia.ColumnCount = 1;
            layoutVistaPrevia.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutVistaPrevia.Controls.Add(chkAjustarLineas, 0, 0);
            layoutVistaPrevia.Controls.Add(txtVistaPrevia, 0, 1);
            layoutVistaPrevia.Dock = DockStyle.Fill;
            layoutVistaPrevia.Location = new Point(0, 0);
            layoutVistaPrevia.Margin = new Padding(0);
            layoutVistaPrevia.Name = "layoutVistaPrevia";
            layoutVistaPrevia.RowCount = 2;
            layoutVistaPrevia.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            layoutVistaPrevia.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutVistaPrevia.Size = new Size(178, 381);
            layoutVistaPrevia.TabIndex = 0;
            // 
            // chkAjustarLineas
            // 
            chkAjustarLineas.Anchor = AnchorStyles.Left;
            chkAjustarLineas.AutoSize = true;
            chkAjustarLineas.Checked = true;
            chkAjustarLineas.CheckState = CheckState.Checked;
            chkAjustarLineas.Location = new Point(7, 9);
            chkAjustarLineas.Margin = new Padding(7, 5, 0, 0);
            chkAjustarLineas.Name = "chkAjustarLineas";
            chkAjustarLineas.Size = new Size(136, 19);
            chkAjustarLineas.TabIndex = 0;
            chkAjustarLineas.Text = "Ajustar líneas del diff";
            chkAjustarLineas.CheckedChanged += chkAjustarLineas_CheckedChanged;
            // 
            // txtVistaPrevia
            // 
            txtVistaPrevia.Dock = DockStyle.Fill;
            txtVistaPrevia.Font = new Font("Consolas", 9.5F);
            txtVistaPrevia.Location = new Point(3, 35);
            txtVistaPrevia.Name = "txtVistaPrevia";
            txtVistaPrevia.ReadOnly = true;
            txtVistaPrevia.Size = new Size(172, 343);
            txtVistaPrevia.TabIndex = 1;
            txtVistaPrevia.Text = "Selecciona un stash para ver el diff.";
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnAplicar);
            barraAcciones.Controls.Add(btnPop);
            barraAcciones.Controls.Add(btnEliminar);
            barraAcciones.Controls.Add(btnActualizar);
            barraAcciones.Controls.Add(btnCancelarOperacion);
            barraAcciones.Controls.Add(btnCerrar);
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.Location = new Point(3, 509);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(10, 5, 0, 0);
            barraAcciones.Size = new Size(964, 46);
            barraAcciones.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(13, 8);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 31);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(111, 8);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(90, 31);
            btnAplicar.TabIndex = 1;
            btnAplicar.Text = "Aplicar";
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnPop
            // 
            btnPop.Location = new Point(207, 8);
            btnPop.Name = "btnPop";
            btnPop.Size = new Size(132, 31);
            btnPop.TabIndex = 2;
            btnPop.Text = "Recuperar (Pop)";
            btnPop.Click += btnPop_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(340, 8);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 31);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(441, 8);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(95, 31);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCancelarOperacion
            // 
            btnCancelarOperacion.Location = new Point(542, 8);
            btnCancelarOperacion.Name = "btnCancelarOperacion";
            btnCancelarOperacion.Size = new Size(110, 31);
            btnCancelarOperacion.TabIndex = 5;
            btnCancelarOperacion.Text = "Cancelar Git";
            btnCancelarOperacion.Visible = false;
            btnCancelarOperacion.Click += btnCancelarOperacion_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(653, 8);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(85, 31);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(3, 558);
            lblEstado.Name = "lblEstado";
            lblEstado.Padding = new Padding(12, 5, 0, 0);
            lblEstado.Size = new Size(964, 32);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Listo.";
            // 
            // FrmStash
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 590);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(900, 480);
            Name = "FrmStash";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Gestión de Git Stash";
            FormClosing += FrmStash_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            layoutPrincipal.PerformLayout();
            layoutGuardar.ResumeLayout(false);
            layoutGuardar.PerformLayout();
            splitDatos.Panel1.ResumeLayout(false);
            splitDatos.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitDatos).EndInit();
            splitDatos.ResumeLayout(false);
            layoutVistaPrevia.ResumeLayout(false);
            layoutVistaPrevia.PerformLayout();
            barraAcciones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
