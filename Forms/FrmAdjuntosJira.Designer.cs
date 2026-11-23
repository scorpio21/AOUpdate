using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAdjuntosJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel raiz;
        private Panel cabecera;
        private Label lblTitulo, lblEstado;
        private FlowLayoutPanel filtros;
        private Label lblBuscar, lblOrden;
        private TextBox txtBuscar;
        private ComboBox cmbOrden;
        private ListView lista;
        private ColumnHeader colNombre, colTamano, colAutor;
        private FlowLayoutPanel acciones;
        private Button btnActualizar, btnDescargar, btnSubir, btnEliminar, btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            raiz = new TableLayoutPanel(); cabecera = new Panel(); lblTitulo = new Label(); lblEstado = new Label();
            filtros = new FlowLayoutPanel(); lblBuscar = new Label(); lblOrden = new Label();
            txtBuscar = new TextBox(); cmbOrden = new ComboBox();
            lista = new ListView(); colNombre = new ColumnHeader(); colTamano = new ColumnHeader(); colAutor = new ColumnHeader();
            acciones = new FlowLayoutPanel(); btnActualizar = new Button(); btnDescargar = new Button();
            btnSubir = new Button(); btnEliminar = new Button(); btnCerrar = new Button();
            SuspendLayout();
            Name = "FrmAdjuntosJira"; Text = "Adjuntos Jira";
            StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
            ClientSize = new Size(800, 540); MinimumSize = new Size(680, 460);
            raiz.Name = "raiz"; raiz.Dock = DockStyle.Fill; raiz.Padding = new Padding(14);
            raiz.ColumnCount = 1; raiz.RowCount = 5;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 49));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 51));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            cabecera.Name = "cabecera"; cabecera.Dock = DockStyle.Fill; cabecera.Tag = "card";
            lblTitulo.Name = "lblTitulo"; lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Text = "ADJUNTOS JIRA"; lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(18, 0, 0, 0); lblTitulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            cabecera.Controls.Add(lblTitulo); raiz.Controls.Add(cabecera, 0, 0);
            filtros.Name = "filtros"; filtros.Dock = DockStyle.Fill;
            filtros.FlowDirection = FlowDirection.LeftToRight; filtros.WrapContents = false;
            filtros.Padding = new Padding(4, 6, 0, 0);
            lblBuscar.Name = "lblBuscar"; lblBuscar.Text = "Buscar:"; lblBuscar.Width = 62;
            lblBuscar.Height = 29; lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
            txtBuscar.Name = "txtBuscar"; txtBuscar.Width = 235;
            lblOrden.Name = "lblOrden"; lblOrden.Text = "Ordenar:"; lblOrden.Width = 70;
            lblOrden.Height = 29; lblOrden.TextAlign = ContentAlignment.MiddleLeft;
            cmbOrden.Name = "cmbOrden"; cmbOrden.Width = 205;
            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.Items.AddRange(new object[] { "Nombre (A-Z)", "Nombre (Z-A)", "Tamaño (menor primero)", "Tamaño (mayor primero)" });
            filtros.Controls.AddRange(new Control[] { lblBuscar, txtBuscar, lblOrden, cmbOrden });
            raiz.Controls.Add(filtros, 0, 1);
            lista.Name = "lista"; lista.Dock = DockStyle.Fill; lista.View = View.Details; lista.FullRowSelect = true;
            lista.MultiSelect = false; lista.HideSelection = false; lista.GridLines = true;
            lista.BackColor = Color.FromArgb(32, 53, 80); lista.ForeColor = Color.White;
            colNombre.Text = "Archivo"; colNombre.Width = 380;
            colTamano.Text = "Tamaño"; colTamano.Width = 120;
            colAutor.Text = "Autor"; colAutor.Width = 230;
            lista.Columns.AddRange(new ColumnHeader[] { colNombre, colTamano, colAutor });
            raiz.Controls.Add(lista, 0, 2);
            acciones.Name = "acciones"; acciones.Dock = DockStyle.Fill;
            acciones.FlowDirection = FlowDirection.LeftToRight; acciones.WrapContents = false;
            btnActualizar.Name = "btnActualizar"; btnActualizar.Text = "Actualizar"; btnActualizar.Width = 115;
            btnDescargar.Name = "btnDescargar"; btnDescargar.Text = "Descargar"; btnDescargar.Width = 120;
            btnDescargar.Enabled = false;
            btnSubir.Name = "btnSubir"; btnSubir.Text = "Subir archivos"; btnSubir.Width = 130;
            btnEliminar.Name = "btnEliminar"; btnEliminar.Text = "Eliminar"; btnEliminar.Width = 110;
            btnEliminar.Enabled = false;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Width = 100;
            btnCerrar.DialogResult = DialogResult.Cancel;
            acciones.Controls.AddRange(new Control[] { btnActualizar, btnDescargar, btnSubir, btnEliminar, btnCerrar });
            raiz.Controls.Add(acciones, 0, 3);
            lblEstado.Name = "lblEstado"; lblEstado.Text = "Selecciona una incidencia para consultar sus adjuntos.";
            lblEstado.Dock = DockStyle.Fill; lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Padding = new Padding(8, 0, 0, 0); lblEstado.Tag = "muted";
            raiz.Controls.Add(lblEstado, 0, 4);
            Controls.Add(raiz); CancelButton = btnCerrar;
            ResumeLayout(false);
        }
    }
}
