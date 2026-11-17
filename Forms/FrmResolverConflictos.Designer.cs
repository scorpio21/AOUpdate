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
            components = new System.ComponentModel.Container();
            layoutPrincipal = new TableLayoutPanel();
            panelVersiones = new TableLayoutPanel();
            barraAcciones = new FlowLayoutPanel();
            lblTitulo = new Label(); lblArchivo = new Label(); lblBase = new Label();
            lblLocal = new Label(); lblRemoto = new Label(); lblResultado = new Label(); lblEstado = new Label();
            cmbArchivos = new ComboBox();
            txtBase = new TextBox(); txtLocal = new TextBox(); txtRemoto = new TextBox(); txtResultado = new TextBox();
            btnRefrescar = new Button(); btnUsarLocal = new Button(); btnUsarRemoto = new Button();
            btnMarcadores = new Button(); btnGuardar = new Button(); btnCancelar = new Button(); btnCerrar = new Button();
            // Identificadores persistentes para el diseñador visual.
            layoutPrincipal.Name = "layoutPrincipal"; panelVersiones.Name = "panelVersiones";
            barraAcciones.Name = "barraAcciones";
            lblTitulo.Name = "lblTitulo"; lblArchivo.Name = "lblArchivo";
            lblBase.Name = "lblBase"; lblLocal.Name = "lblLocal";
            lblRemoto.Name = "lblRemoto"; lblResultado.Name = "lblResultado";
            lblEstado.Name = "lblEstado"; cmbArchivos.Name = "cmbArchivos";
            txtBase.Name = "txtBase"; txtLocal.Name = "txtLocal";
            txtRemoto.Name = "txtRemoto"; txtResultado.Name = "txtResultado";
            btnRefrescar.Name = "btnRefrescar"; btnUsarLocal.Name = "btnUsarLocal";
            btnUsarRemoto.Name = "btnUsarRemoto"; btnMarcadores.Name = "btnMarcadores";
            btnGuardar.Name = "btnGuardar"; btnCancelar.Name = "btnCancelar";
            btnCerrar.Name = "btnCerrar";
            btnCancelar.Enabled = false; btnGuardar.Enabled = false;
            SuspendLayout();
            layoutPrincipal.SuspendLayout(); panelVersiones.SuspendLayout(); barraAcciones.SuspendLayout();
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(12);
            layoutPrincipal.ColumnCount = 2;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 6;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            lblTitulo.Text = "Resolver conflictos — comparar versiones";
            lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0); layoutPrincipal.SetColumnSpan(lblTitulo, 2);
            lblArchivo.Text = "Archivo en conflicto:"; lblArchivo.TextAlign = ContentAlignment.MiddleLeft;
            lblArchivo.Dock = DockStyle.Fill;
            layoutPrincipal.Controls.Add(lblArchivo, 0, 1);
            cmbArchivos.DropDownStyle = ComboBoxStyle.DropDownList; cmbArchivos.Dock = DockStyle.Fill;
            cmbArchivos.Margin = new Padding(3, 4, 3, 4); cmbArchivos.SelectedIndexChanged += cmbArchivos_SelectedIndexChanged;
            layoutPrincipal.Controls.Add(cmbArchivos, 1, 1);
            panelVersiones.Dock = DockStyle.Fill;
            panelVersiones.ColumnCount = 3;
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            panelVersiones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            panelVersiones.RowCount = 4;
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Percent, 47F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            panelVersiones.RowStyles.Add(new RowStyle(SizeType.Percent, 53F));
            lblBase.Text = "Base (antepasado común)"; lblLocal.Text = "Local (ours)"; lblRemoto.Text = "Otro lado (theirs)";
            foreach (var lbl in new[] { lblBase, lblLocal, lblRemoto, lblResultado })
            { lbl.Dock = DockStyle.Fill; lbl.TextAlign = ContentAlignment.MiddleLeft; lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold); }
            panelVersiones.Controls.Add(lblBase, 0, 0); panelVersiones.Controls.Add(lblLocal, 1, 0);
            panelVersiones.Controls.Add(lblRemoto, 2, 0);
            foreach (var txt in new[] { txtBase, txtLocal, txtRemoto, txtResultado })
            {
                txt.Multiline = true; txt.ScrollBars = ScrollBars.Both; txt.WordWrap = false;
                txt.Font = new Font("Consolas", 9F); txt.Dock = DockStyle.Fill;
            }
            txtBase.ReadOnly = true; txtLocal.ReadOnly = true; txtRemoto.ReadOnly = true;
            panelVersiones.Controls.Add(txtBase, 0, 1); panelVersiones.Controls.Add(txtLocal, 1, 1);
            panelVersiones.Controls.Add(txtRemoto, 2, 1);
            lblResultado.Text = "Resultado editable — revisa antes de guardar";
            panelVersiones.Controls.Add(lblResultado, 0, 2); panelVersiones.SetColumnSpan(lblResultado, 3);
            panelVersiones.Controls.Add(txtResultado, 0, 3); panelVersiones.SetColumnSpan(txtResultado, 3);
            layoutPrincipal.Controls.Add(panelVersiones, 0, 2); layoutPrincipal.SetColumnSpan(panelVersiones, 2);
            barraAcciones.Dock = DockStyle.Fill;
            barraAcciones.FlowDirection = FlowDirection.LeftToRight; barraAcciones.WrapContents = false;
            btnRefrescar.Text = "Actualizar"; btnRefrescar.Width = 92; btnRefrescar.Click += btnRefrescar_Click;
            btnUsarLocal.Text = "Usar local"; btnUsarLocal.Width = 98; btnUsarLocal.Click += btnUsarLocal_Click;
            btnUsarRemoto.Text = "Usar otro lado"; btnUsarRemoto.Width = 120; btnUsarRemoto.Click += btnUsarRemoto_Click;
            btnMarcadores.Text = "Comparar con marcas"; btnMarcadores.Width = 156; btnMarcadores.Click += btnMarcadores_Click;
            btnGuardar.Text = "Guardar y marcar resuelto"; btnGuardar.Width = 188; btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Text = "Cancelar Git"; btnCancelar.Width = 110; btnCancelar.Click += btnCancelar_Click;
            btnCerrar.Text = "Cerrar"; btnCerrar.Width = 85; btnCerrar.Click += btnCerrar_Click;
            barraAcciones.Controls.AddRange(new Control[] { btnRefrescar, btnUsarLocal, btnUsarRemoto, btnMarcadores, btnGuardar, btnCancelar, btnCerrar });
            layoutPrincipal.Controls.Add(barraAcciones, 0, 4); layoutPrincipal.SetColumnSpan(barraAcciones, 2);
            lblEstado.Text = "Lista de conflictos sin cargar.";
            lblEstado.Dock = DockStyle.Fill; lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            layoutPrincipal.Controls.Add(lblEstado, 0, 5); layoutPrincipal.SetColumnSpan(lblEstado, 2);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 720); MinimumSize = new Size(930, 550);
            Name = "FrmResolverConflictos"; Text = "AOUpdate · Resolver conflictos Git";
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(layoutPrincipal);
            FormClosing += FrmResolverConflictos_FormClosing;
            barraAcciones.ResumeLayout(false); panelVersiones.ResumeLayout(false);
            layoutPrincipal.ResumeLayout(false); ResumeLayout(false);
        }
    }
}
