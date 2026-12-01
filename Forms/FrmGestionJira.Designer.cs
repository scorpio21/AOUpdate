using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmGestionJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel contenedor;
        private TableLayoutPanel cabecera;
        private Label lblTitulo;
        private Label lblDatos;
        private TableLayoutPanel estadoCard;
        private Label lblEstadoTitulo;
        private TableLayoutPanel estadoLinea;
        private ComboBox cboTransiciones;
        private Button btnEstado;
        private TableLayoutPanel prioridadCard;
        private Label lblPrioridadTitulo;
        private TableLayoutPanel prioridadLinea;
        private ComboBox cboPrioridades;
        private Button btnPrioridad;
        private TableLayoutPanel usuariosCard;
        private Label lblUsuariosTitulo;
        private TableLayoutPanel buscarLinea;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private ListBox lstUsuarios;
        private FlowLayoutPanel usuarioAcciones;
        private Button btnAsignar;
        private Button btnQuitar;
        private TableLayoutPanel etiquetasCard;
        private Label lblEtiquetasTitulo;
        private TableLayoutPanel etiquetaLinea;
        private TextBox txtEtiquetas;
        private Button btnEtiquetas;
        private Label lblAyudaEtiquetas;
        private FlowLayoutPanel pie;
        private Button btnCerrar;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            contenedor = new TableLayoutPanel();
            cabecera = new TableLayoutPanel();
            lblTitulo = new Label();
            lblDatos = new Label();
            estadoCard = new TableLayoutPanel();
            lblEstadoTitulo = new Label();
            estadoLinea = new TableLayoutPanel();
            cboTransiciones = new ComboBox();
            btnEstado = new Button();
            prioridadCard = new TableLayoutPanel();
            lblPrioridadTitulo = new Label();
            prioridadLinea = new TableLayoutPanel();
            cboPrioridades = new ComboBox();
            btnPrioridad = new Button();
            usuariosCard = new TableLayoutPanel();
            lblUsuariosTitulo = new Label();
            buscarLinea = new TableLayoutPanel();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            lstUsuarios = new ListBox();
            usuarioAcciones = new FlowLayoutPanel();
            btnQuitar = new Button();
            btnAsignar = new Button();
            etiquetasCard = new TableLayoutPanel();
            lblEtiquetasTitulo = new Label();
            etiquetaLinea = new TableLayoutPanel();
            txtEtiquetas = new TextBox();
            btnEtiquetas = new Button();
            lblAyudaEtiquetas = new Label();
            pie = new FlowLayoutPanel();
            btnCerrar = new Button();
            contenedor.SuspendLayout();
            cabecera.SuspendLayout();
            estadoCard.SuspendLayout();
            estadoLinea.SuspendLayout();
            prioridadCard.SuspendLayout();
            prioridadLinea.SuspendLayout();
            usuariosCard.SuspendLayout();
            buscarLinea.SuspendLayout();
            usuarioAcciones.SuspendLayout();
            etiquetasCard.SuspendLayout();
            etiquetaLinea.SuspendLayout();
            pie.SuspendLayout();
            SuspendLayout();
            // 
            // contenedor
            // 
            contenedor.ColumnCount = 1;
            contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenedor.Controls.Add(cabecera, 0, 0);
            contenedor.Controls.Add(estadoCard, 0, 1);
            contenedor.Controls.Add(prioridadCard, 0, 2);
            contenedor.Controls.Add(usuariosCard, 0, 3);
            contenedor.Controls.Add(etiquetasCard, 0, 4);
            contenedor.Controls.Add(pie, 0, 5);
            contenedor.Dock = DockStyle.Fill;
            contenedor.Location = new Point(0, 0);
            contenedor.Name = "contenedor";
            contenedor.Padding = new Padding(18, 14, 18, 14);
            contenedor.RowCount = 6;
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            contenedor.Size = new Size(790, 866);
            contenedor.TabIndex = 0;
            // 
            // cabecera
            // 
            cabecera.ColumnCount = 1;
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            cabecera.Controls.Add(lblTitulo, 0, 0);
            cabecera.Controls.Add(lblDatos, 0, 1);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(21, 17);
            cabecera.Name = "cabecera";
            cabecera.RowCount = 2;
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            cabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            cabecera.Size = new Size(748, 84);
            cabecera.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTitulo.Location = new Point(3, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(742, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "⚙  GESTIONAR JIRA";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDatos
            // 
            lblDatos.Dock = DockStyle.Fill;
            lblDatos.Location = new Point(3, 30);
            lblDatos.Name = "lblDatos";
            lblDatos.Padding = new Padding(0, 3, 0, 0);
            lblDatos.Size = new Size(742, 58);
            lblDatos.TabIndex = 1;
            lblDatos.Text = "Cargando Jira...";
            // 
            // estadoCard
            // 
            estadoCard.ColumnCount = 1;
            estadoCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            estadoCard.Controls.Add(lblEstadoTitulo, 0, 0);
            estadoCard.Controls.Add(estadoLinea, 0, 1);
            estadoCard.Dock = DockStyle.Fill;
            estadoCard.Location = new Point(18, 104);
            estadoCard.Margin = new Padding(0, 0, 0, 10);
            estadoCard.Name = "estadoCard";
            estadoCard.Padding = new Padding(15, 6, 15, 10);
            estadoCard.RowCount = 3;
            estadoCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            estadoCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            estadoCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            estadoCard.Size = new Size(754, 106);
            estadoCard.TabIndex = 1;
            estadoCard.Tag = "card";
            // 
            // lblEstadoTitulo
            // 
            lblEstadoTitulo.Dock = DockStyle.Fill;
            lblEstadoTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblEstadoTitulo.Location = new Point(18, 6);
            lblEstadoTitulo.Name = "lblEstadoTitulo";
            lblEstadoTitulo.Size = new Size(718, 30);
            lblEstadoTitulo.TabIndex = 0;
            lblEstadoTitulo.Text = "CAMBIAR ESTADO";
            lblEstadoTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // estadoLinea
            // 
            estadoLinea.ColumnCount = 2;
            estadoLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            estadoLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163F));
            estadoLinea.Controls.Add(cboTransiciones, 0, 0);
            estadoLinea.Controls.Add(btnEstado, 1, 0);
            estadoLinea.Dock = DockStyle.Fill;
            estadoLinea.Location = new Point(18, 39);
            estadoLinea.Name = "estadoLinea";
            estadoLinea.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            estadoLinea.Size = new Size(718, 37);
            estadoLinea.TabIndex = 1;
            // 
            // cboTransiciones
            // 
            cboTransiciones.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTransiciones.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTransiciones.Location = new Point(3, 3);
            cboTransiciones.Name = "cboTransiciones";
            cboTransiciones.Size = new Size(549, 23);
            cboTransiciones.TabIndex = 0;
            // 
            // btnEstado
            // 
            btnEstado.Dock = DockStyle.Fill;
            btnEstado.Enabled = false;
            btnEstado.Location = new Point(558, 3);
            btnEstado.Name = "btnEstado";
            btnEstado.Size = new Size(157, 31);
            btnEstado.TabIndex = 1;
            btnEstado.Text = "↻  Cambiar estado";
            // 
            // prioridadCard
            //
            prioridadCard.ColumnCount = 1;
            prioridadCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            prioridadCard.Controls.Add(lblPrioridadTitulo, 0, 0);
            prioridadCard.Controls.Add(prioridadLinea, 0, 1);
            prioridadCard.Dock = DockStyle.Fill;
            prioridadCard.Location = new Point(18, 220);
            prioridadCard.Margin = new Padding(0, 0, 0, 10);
            prioridadCard.Name = "prioridadCard";
            prioridadCard.Padding = new Padding(15, 6, 15, 10);
            prioridadCard.RowCount = 2;
            prioridadCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            prioridadCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            prioridadCard.Size = new Size(754, 96);
            prioridadCard.TabIndex = 2;
            prioridadCard.Tag = "card";
            //
            // lblPrioridadTitulo
            //
            lblPrioridadTitulo.Dock = DockStyle.Fill;
            lblPrioridadTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPrioridadTitulo.Location = new Point(18, 6);
            lblPrioridadTitulo.Name = "lblPrioridadTitulo";
            lblPrioridadTitulo.Size = new Size(718, 30);
            lblPrioridadTitulo.TabIndex = 0;
            lblPrioridadTitulo.Text = "PRIORIDAD ACTUAL";
            lblPrioridadTitulo.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prioridadLinea
            //
            prioridadLinea.ColumnCount = 2;
            prioridadLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            prioridadLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 163F));
            prioridadLinea.Controls.Add(cboPrioridades, 0, 0);
            prioridadLinea.Controls.Add(btnPrioridad, 1, 0);
            prioridadLinea.Dock = DockStyle.Fill;
            prioridadLinea.Location = new Point(18, 39);
            prioridadLinea.Name = "prioridadLinea";
            prioridadLinea.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            prioridadLinea.Size = new Size(718, 44);
            prioridadLinea.TabIndex = 1;
            //
            // cboPrioridades
            //
            cboPrioridades.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPrioridades.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrioridades.Location = new Point(3, 3);
            cboPrioridades.Name = "cboPrioridades";
            cboPrioridades.Size = new Size(549, 23);
            cboPrioridades.TabIndex = 0;
            //
            // btnPrioridad
            //
            btnPrioridad.Dock = DockStyle.Fill;
            btnPrioridad.Enabled = false;
            btnPrioridad.Location = new Point(558, 3);
            btnPrioridad.Name = "btnPrioridad";
            btnPrioridad.Size = new Size(157, 38);
            btnPrioridad.TabIndex = 1;
            btnPrioridad.Text = "✓  Cambiar prioridad";
            //
            // usuariosCard
            // 
            usuariosCard.ColumnCount = 1;
            usuariosCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            usuariosCard.Controls.Add(lblUsuariosTitulo, 0, 0);
            usuariosCard.Controls.Add(buscarLinea, 0, 1);
            usuariosCard.Controls.Add(lstUsuarios, 0, 2);
            usuariosCard.Controls.Add(usuarioAcciones, 0, 3);
            usuariosCard.Dock = DockStyle.Fill;
            usuariosCard.Location = new Point(18, 326);
            usuariosCard.Margin = new Padding(0, 0, 0, 10);
            usuariosCard.Name = "usuariosCard";
            usuariosCard.Padding = new Padding(15, 6, 15, 10);
            usuariosCard.RowCount = 4;
            usuariosCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            usuariosCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            usuariosCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            usuariosCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            usuariosCard.Size = new Size(754, 338);
            usuariosCard.TabIndex = 2;
            usuariosCard.Tag = "card";
            // 
            // lblUsuariosTitulo
            // 
            lblUsuariosTitulo.Dock = DockStyle.Fill;
            lblUsuariosTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblUsuariosTitulo.Location = new Point(18, 6);
            lblUsuariosTitulo.Name = "lblUsuariosTitulo";
            lblUsuariosTitulo.Size = new Size(718, 30);
            lblUsuariosTitulo.TabIndex = 0;
            lblUsuariosTitulo.Text = "BUSCAR Y ASIGNAR USUARIOS";
            lblUsuariosTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buscarLinea
            // 
            buscarLinea.ColumnCount = 2;
            buscarLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buscarLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 161F));
            buscarLinea.Controls.Add(txtBuscar, 0, 0);
            buscarLinea.Controls.Add(btnBuscar, 1, 0);
            buscarLinea.Dock = DockStyle.Fill;
            buscarLinea.Location = new Point(18, 39);
            buscarLinea.Name = "buscarLinea";
            buscarLinea.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            buscarLinea.Size = new Size(718, 38);
            buscarLinea.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Location = new Point(3, 3);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Nombre o correo Atlassian";
            txtBuscar.Size = new Size(551, 23);
            txtBuscar.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Dock = DockStyle.Fill;
            btnBuscar.Location = new Point(560, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(155, 32);
            btnBuscar.TabIndex = 1;
            btnBuscar.Text = "⌕  Buscar usuarios";
            // 
            // lstUsuarios
            // 
            lstUsuarios.DisplayMember = "Nombre";
            lstUsuarios.Dock = DockStyle.Fill;
            lstUsuarios.Location = new Point(18, 83);
            lstUsuarios.Name = "lstUsuarios";
            lstUsuarios.Size = new Size(718, 194);
            lstUsuarios.TabIndex = 2;
            // 
            // usuarioAcciones
            // 
            usuarioAcciones.Controls.Add(btnQuitar);
            usuarioAcciones.Controls.Add(btnAsignar);
            usuarioAcciones.Dock = DockStyle.Fill;
            usuarioAcciones.FlowDirection = FlowDirection.RightToLeft;
            usuarioAcciones.Location = new Point(18, 283);
            usuarioAcciones.Name = "usuarioAcciones";
            usuarioAcciones.Size = new Size(718, 42);
            usuarioAcciones.TabIndex = 3;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(565, 3);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(150, 23);
            btnQuitar.TabIndex = 0;
            btnQuitar.Text = "−  Quitar asignado";
            // 
            // btnAsignar
            // 
            btnAsignar.Enabled = false;
            btnAsignar.Location = new Point(379, 3);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(180, 23);
            btnAsignar.TabIndex = 1;
            btnAsignar.Text = "✓  Asignar seleccionado";
            // 
            // etiquetasCard
            // 
            etiquetasCard.ColumnCount = 1;
            etiquetasCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            etiquetasCard.Controls.Add(lblEtiquetasTitulo, 0, 0);
            etiquetasCard.Controls.Add(etiquetaLinea, 0, 1);
            etiquetasCard.Controls.Add(lblAyudaEtiquetas, 0, 2);
            etiquetasCard.Dock = DockStyle.Fill;
            etiquetasCard.Location = new Point(18, 674);
            etiquetasCard.Margin = new Padding(0, 0, 0, 10);
            etiquetasCard.Name = "etiquetasCard";
            etiquetasCard.Padding = new Padding(15, 6, 15, 10);
            etiquetasCard.RowCount = 3;
            etiquetasCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            etiquetasCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            etiquetasCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            etiquetasCard.Size = new Size(754, 115);
            etiquetasCard.TabIndex = 3;
            etiquetasCard.Tag = "card";
            // 
            // lblEtiquetasTitulo
            // 
            lblEtiquetasTitulo.Dock = DockStyle.Fill;
            lblEtiquetasTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblEtiquetasTitulo.Location = new Point(18, 6);
            lblEtiquetasTitulo.Name = "lblEtiquetasTitulo";
            lblEtiquetasTitulo.Size = new Size(718, 30);
            lblEtiquetasTitulo.TabIndex = 0;
            lblEtiquetasTitulo.Text = "GESTIONAR ETIQUETAS";
            lblEtiquetasTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // etiquetaLinea
            // 
            etiquetaLinea.ColumnCount = 2;
            etiquetaLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            etiquetaLinea.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172F));
            etiquetaLinea.Controls.Add(txtEtiquetas, 0, 0);
            etiquetaLinea.Controls.Add(btnEtiquetas, 1, 0);
            etiquetaLinea.Dock = DockStyle.Fill;
            etiquetaLinea.Location = new Point(18, 39);
            etiquetaLinea.Name = "etiquetaLinea";
            etiquetaLinea.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            etiquetaLinea.Size = new Size(718, 37);
            etiquetaLinea.TabIndex = 1;
            // 
            // txtEtiquetas
            // 
            txtEtiquetas.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEtiquetas.Location = new Point(3, 3);
            txtEtiquetas.Name = "txtEtiquetas";
            txtEtiquetas.PlaceholderText = "etiqueta1, etiqueta2";
            txtEtiquetas.Size = new Size(540, 23);
            txtEtiquetas.TabIndex = 0;
            // 
            // btnEtiquetas
            // 
            btnEtiquetas.Dock = DockStyle.Fill;
            btnEtiquetas.Location = new Point(549, 3);
            btnEtiquetas.Name = "btnEtiquetas";
            btnEtiquetas.Size = new Size(166, 31);
            btnEtiquetas.TabIndex = 1;
            btnEtiquetas.Text = "✓  Guardar etiquetas";
            // 
            // lblAyudaEtiquetas
            // 
            lblAyudaEtiquetas.Dock = DockStyle.Fill;
            lblAyudaEtiquetas.Location = new Point(18, 79);
            lblAyudaEtiquetas.Name = "lblAyudaEtiquetas";
            lblAyudaEtiquetas.Size = new Size(718, 26);
            lblAyudaEtiquetas.TabIndex = 2;
            lblAyudaEtiquetas.Tag = "muted";
            lblAyudaEtiquetas.Text = "Separa las etiquetas con comas. Dejar vacío elimina todas.";
            lblAyudaEtiquetas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pie
            // 
            pie.Controls.Add(btnCerrar);
            pie.Dock = DockStyle.Fill;
            pie.FlowDirection = FlowDirection.RightToLeft;
            pie.Location = new Point(21, 802);
            pie.Name = "pie";
            pie.Size = new Size(748, 47);
            pie.TabIndex = 4;
            // 
            // btnCerrar
            // 
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(625, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 23);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "✕  Cerrar";
            // 
            // FrmGestionJira
            // 
            CancelButton = btnCerrar;
            ClientSize = new Size(790, 866);
            Controls.Add(contenedor);
            MinimumSize = new Size(690, 770);
            Name = "FrmGestionJira";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestionar Jira";
            contenedor.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            estadoCard.ResumeLayout(false);
            estadoLinea.ResumeLayout(false);
            prioridadCard.ResumeLayout(false);
            prioridadLinea.ResumeLayout(false);
            usuariosCard.ResumeLayout(false);
            buscarLinea.ResumeLayout(false);
            buscarLinea.PerformLayout();
            usuarioAcciones.ResumeLayout(false);
            etiquetasCard.ResumeLayout(false);
            etiquetaLinea.ResumeLayout(false);
            etiquetaLinea.PerformLayout();
            pie.ResumeLayout(false);
            ResumeLayout(false);

        }
    }
}
