using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmResolverConflictos
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel panelVersiones;
        private FlowLayoutPanel barraAcciones;
        private Label lblTitulo, lblArchivo, lblBase, lblLocal, lblRemoto, lblResultado, lblEstado;
        private ComboBox cmbArchivos;
        private TextBox txtBase, txtLocal, txtRemoto, txtResultado;
        private Button btnRefrescar, btnUsarLocal, btnUsarRemoto, btnMarcadores, btnGuardar, btnCancelar, btnCerrar;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmResolverConflictos));
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            lblArchivo = new Label();
            cmbArchivos = new ComboBox();
            panelVersiones = new TableLayoutPanel();
            lblBase = new Label();
            lblLocal = new Label();
            lblRemoto = new Label();
            txtBase = new TextBox();
            txtLocal = new TextBox();
            txtRemoto = new TextBox();
            lblResultado = new Label();
            txtResultado = new TextBox();
            barraAcciones = new FlowLayoutPanel();
            btnRefrescar = new Button();
            btnUsarLocal = new Button();
            btnUsarRemoto = new Button();
            btnMarcadores = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            layoutPrincipal.SuspendLayout();
            panelVersiones.SuspendLayout();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // layoutPrincipal
            // 
            layoutPrincipal.ColumnCount = 2;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lblArchivo, 0, 1);
            layoutPrincipal.Controls.Add(cmbArchivos, 1, 1);
            layoutPrincipal.Controls.Add(panelVersiones, 0, 2);
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4);
            layoutPrincipal.Controls.Add(lblEstado, 0, 5);
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Location = new Point(0, 0);
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layoutPrincipal.Size = new Size(1140, 720);
            layoutPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            layoutPrincipal.SetColumnSpan(lblTitulo, 2);
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Location = new Point(15, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1110, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Resolver conflictos — comparar versiones";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblArchivo
            // 
            lblArchivo.Dock = DockStyle.Fill;
            lblArchivo.Location = new Point(15, 52);
            lblArchivo.Name = "lblArchivo";
            lblArchivo.Size = new Size(114, 38);
            lblArchivo.TabIndex = 1;
            lblArchivo.Text = "Archivo en conflicto:";
            lblArchivo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbArchivos
            // 
            cmbArchivos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbArchivos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArchivos.Location = new Point(135, 56);
            cmbArchivos.Margin = new Padding(3, 4, 3, 4);
            cmbArchivos.Name = "cmbArchivos";
            cmbArchivos.Size = new Size(990, 23);
            cmbArchivos.TabIndex = 2;
            cmbArchivos.SelectedIndexChanged += cmbArchivos_SelectedIndexChanged;
            // 
            // panelVersiones
            // 
            panelVersiones.ColumnCount = 3;
            layoutPrincipal.SetColumnSpan(panelVersiones, 2);
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            panelVersiones.Controls.Add(lblBase, 0, 0);
            panelVersiones.Controls.Add(lblLocal, 1, 0);
            panelVersiones.Controls.Add(lblRemoto, 2, 0);
            panelVersiones.Controls.Add(txtBase, 0, 1);
            panelVersiones.Controls.Add(txtLocal, 1, 1);
            panelVersiones.Controls.Add(txtRemoto, 2, 1);
            panelVersiones.Controls.Add(lblResultado, 0, 2);
            panelVersiones.Controls.Add(txtResultado, 0, 3);
            panelVersiones.Dock = DockStyle.Fill;
            panelVersiones.Location = new Point(15, 93);
            panelVersiones.Name = "panelVersiones";
            panelVersiones.RowCount = 4;
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Percent, 47F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Percent, 53F));
            panelVersiones.Size = new Size(1110, 512);
            panelVersiones.TabIndex = 3;
            // 
            // lblBase
            // 
            lblBase.Dock = DockStyle.Fill;
            lblBase.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBase.Location = new Point(3, 0);
            lblBase.Name = "lblBase";
            lblBase.Size = new Size(363, 27);
            lblBase.TabIndex = 0;
            lblBase.Text = "Base (antepasado común)";
            lblBase.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLocal
            // 
            lblLocal.Dock = DockStyle.Fill;
            lblLocal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLocal.Location = new Point(372, 0);
            lblLocal.Name = "lblLocal";
            lblLocal.Size = new Size(363, 27);
            lblLocal.TabIndex = 1;
            lblLocal.Text = "Local (ours)";
            lblLocal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRemoto
            // 
            lblRemoto.Dock = DockStyle.Fill;
            lblRemoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemoto.Location = new Point(741, 0);
            lblRemoto.Name = "lblRemoto";
            lblRemoto.Size = new Size(366, 27);
            lblRemoto.TabIndex = 2;
            lblRemoto.Text = "Otro lado (theirs)";
            lblRemoto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBase
            // 
            txtBase.Dock = DockStyle.Fill;
            txtBase.Font = new Font("Consolas", 9F);
            txtBase.Location = new Point(3, 30);
            txtBase.Multiline = true;
            txtBase.Name = "txtBase";
            txtBase.ReadOnly = true;
            txtBase.ScrollBars = ScrollBars.Both;
            txtBase.Size = new Size(363, 208);
            txtBase.TabIndex = 3;
            txtBase.WordWrap = false;
            // 
            // txtLocal
            // 
            txtLocal.Dock = DockStyle.Fill;
            txtLocal.Font = new Font("Consolas", 9F);
            txtLocal.Location = new Point(372, 30);
            txtLocal.Multiline = true;
            txtLocal.Name = "txtLocal";
            txtLocal.ReadOnly = true;
            txtLocal.ScrollBars = ScrollBars.Both;
            txtLocal.Size = new Size(363, 208);
            txtLocal.TabIndex = 4;
            txtLocal.WordWrap = false;
            // 
            // txtRemoto
            // 
            txtRemoto.Dock = DockStyle.Fill;
            txtRemoto.Font = new Font("Consolas", 9F);
            txtRemoto.Location = new Point(741, 30);
            txtRemoto.Multiline = true;
            txtRemoto.Name = "txtRemoto";
            txtRemoto.ReadOnly = true;
            txtRemoto.ScrollBars = ScrollBars.Both;
            txtRemoto.Size = new Size(366, 208);
            txtRemoto.TabIndex = 5;
            txtRemoto.WordWrap = false;
            // 
            // lblResultado
            // 
            panelVersiones.SetColumnSpan(lblResultado, 3);
            lblResultado.Dock = DockStyle.Fill;
            lblResultado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultado.Location = new Point(3, 241);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(1104, 28);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Resultado editable — revisa antes de guardar";
            lblResultado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtResultado
            // 
            panelVersiones.SetColumnSpan(txtResultado, 3);
            txtResultado.Dock = DockStyle.Fill;
            txtResultado.Font = new Font("Consolas", 9F);
            txtResultado.Location = new Point(3, 272);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.ScrollBars = ScrollBars.Both;
            txtResultado.Size = new Size(1104, 237);
            txtResultado.TabIndex = 7;
            txtResultado.WordWrap = false;
            // 
            // barraAcciones
            // 
            layoutPrincipal.SetColumnSpan(barraAcciones, 2);
            barraAcciones.Controls.Add(btnRefrescar);
            barraAcciones.Controls.Add(btnUsarLocal);
            barraAcciones.Controls.Add(btnUsarRemoto);
            barraAcciones.Controls.Add(btnMarcadores);
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Controls.Add(btnCerrar);
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.Location = new Point(15, 637);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Size = new Size(1110, 38);
            barraAcciones.TabIndex = 4;
            barraAcciones.WrapContents = false;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Location = new Point(3, 3);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(92, 23);
            btnRefrescar.TabIndex = 0;
            btnRefrescar.Text = "Actualizar";
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnUsarLocal
            // 
            btnUsarLocal.Location = new Point(101, 3);
            btnUsarLocal.Name = "btnUsarLocal";
            btnUsarLocal.Size = new Size(98, 23);
            btnUsarLocal.TabIndex = 1;
            btnUsarLocal.Text = "Usar local";
            btnUsarLocal.Click += btnUsarLocal_Click;
            // 
            // btnUsarRemoto
            // 
            btnUsarRemoto.Location = new Point(205, 3);
            btnUsarRemoto.Name = "btnUsarRemoto";
            btnUsarRemoto.Size = new Size(120, 23);
            btnUsarRemoto.TabIndex = 2;
            btnUsarRemoto.Text = "Usar otro lado";
            btnUsarRemoto.Click += btnUsarRemoto_Click;
            // 
            // btnMarcadores
            // 
            btnMarcadores.Location = new Point(331, 3);
            btnMarcadores.Name = "btnMarcadores";
            btnMarcadores.Size = new Size(156, 23);
            btnMarcadores.TabIndex = 3;
            btnMarcadores.Text = "Comparar con marcas";
            btnMarcadores.Click += btnMarcadores_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Location = new Point(493, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(188, 23);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar y marcar resuelto";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(687, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar Git";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(803, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(85, 23);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblEstado
            // 
            layoutPrincipal.SetColumnSpan(lblEstado, 2);
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(15, 678);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(1110, 30);
            lblEstado.TabIndex = 5;
            lblEstado.Text = "Lista de conflictos sin cargar.";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmResolverConflictos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 720);
            Controls.Add(layoutPrincipal);
            MinimumSize = new Size(930, 550);
            Name = "FrmResolverConflictos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Resolver conflictos Git";
            FormClosing += FrmResolverConflictos_FormClosing;
            layoutPrincipal.ResumeLayout(false);
            panelVersiones.ResumeLayout(false);
            panelVersiones.PerformLayout();
            barraAcciones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
