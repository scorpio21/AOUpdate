using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate
{
    partial class FrmPlugins
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private Label lblTitulo, lblEstado, lblAyuda;
        private ListView lvPlugins;
        private ColumnHeader colNombre, colEstado, colDescripcion;
        private FlowLayoutPanel barraBotones;
        private Button btnActualizar, btnActivar, btnAbrir, btnCarpeta, btnCerrar;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPlugins));
            components = new System.ComponentModel.Container();
            layoutPrincipal = new TableLayoutPanel();
            lblTitulo = new Label(); lblEstado = new Label(); lblAyuda = new Label();
            lvPlugins = new ListView();
            colNombre = new ColumnHeader(); colEstado = new ColumnHeader(); colDescripcion = new ColumnHeader();
            barraBotones = new FlowLayoutPanel();
            btnActualizar = new Button(); btnActivar = new Button(); btnAbrir = new Button();
            btnCarpeta = new Button(); btnCerrar = new Button();
            layoutPrincipal.SuspendLayout(); barraBotones.SuspendLayout(); SuspendLayout();
            layoutPrincipal.Name = "layoutPrincipal"; layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(16); layoutPrincipal.ColumnCount = 1; layoutPrincipal.RowCount = 5;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
            lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Complementos de AOUpdate";
            lblTitulo.Dock = DockStyle.Fill; lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lvPlugins.Name = "lvPlugins"; lvPlugins.Dock = DockStyle.Fill;
            lvPlugins.View = View.Details; lvPlugins.FullRowSelect = true; lvPlugins.MultiSelect = false;
            lvPlugins.HideSelection = false;
            lvPlugins.Columns.AddRange(new ColumnHeader[] { colNombre, colEstado, colDescripcion });
            colNombre.Text = "Nombre"; colNombre.Width = 185;
            colEstado.Text = "Estado"; colEstado.Width = 110;
            colDescripcion.Text = "Descripción"; colDescripcion.Width = 410;
            lvPlugins.SelectedIndexChanged += lvPlugins_SelectedIndexChanged;
            lblAyuda.Name = "lblAyuda"; lblAyuda.Text = "Acciones permitidas: abrir HTTPS, copiar texto y copiar ruta Git. Nunca se ejecutan scripts ni DLL.";
            lblAyuda.Dock = DockStyle.Fill; lblAyuda.TextAlign = ContentAlignment.MiddleLeft;
            barraBotones.Name = "barraBotones"; barraBotones.Dock = DockStyle.Fill;
            barraBotones.FlowDirection = FlowDirection.LeftToRight; barraBotones.WrapContents = false;
            btnActualizar.Name = "btnActualizar"; btnActualizar.Text = "Recargar"; btnActualizar.Size = new Size(92, 32);
            btnActualizar.Click += btnActualizar_Click;
            btnActivar.Name = "btnActivar"; btnActivar.Text = "Activar"; btnActivar.Size = new Size(110, 32);
            btnActivar.Click += btnActivar_Click;
            btnAbrir.Name = "btnAbrir"; btnAbrir.Text = "Abrir enlace"; btnAbrir.Size = new Size(113, 32);
            btnAbrir.Click += btnAbrir_Click;
            btnCarpeta.Name = "btnCarpeta"; btnCarpeta.Text = "Carpeta plugins"; btnCarpeta.Size = new Size(135, 32);
            btnCarpeta.Click += btnCarpeta_Click;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(90, 32);
            btnCerrar.Click += btnCerrar_Click;
            barraBotones.Controls.AddRange(new Control[] { btnActualizar, btnActivar, btnAbrir, btnCarpeta, btnCerrar });
            lblEstado.Name = "lblEstado"; lblEstado.Dock = DockStyle.Fill;
            lblEstado.Text = "No se han cargado complementos.";
            layoutPrincipal.Controls.Add(lblTitulo, 0, 0);
            layoutPrincipal.Controls.Add(lvPlugins, 0, 1);
            layoutPrincipal.Controls.Add(lblAyuda, 0, 2);
            layoutPrincipal.Controls.Add(barraBotones, 0, 3);
            layoutPrincipal.Controls.Add(lblEstado, 0, 4);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 520); MinimumSize = new Size(690, 420);
            Name = "FrmPlugins"; Text = "AOUpdate · Complementos";
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(layoutPrincipal);
            barraBotones.ResumeLayout(false); layoutPrincipal.ResumeLayout(false); 
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
