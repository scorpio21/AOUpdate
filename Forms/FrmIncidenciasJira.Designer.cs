using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmIncidenciasJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel raiz;
        private Label titulo, lblProyecto, lblEstado, lblAsignado, lblEtiqueta, lblTexto, lblEstadoBusqueda;
        private Panel cabecera, filtrosPanel;
        private TableLayoutPanel filtros;
        private TextBox txtProyecto, txtEstado, txtEtiqueta, txtTexto;
        private ComboBox cmbAsignado;
        private Button btnBuscar, btnLimpiar, btnConsultar, btnGestionar, btnComentarios, btnAbrir, btnCrear, btnAnterior, btnSiguiente, btnCerrar;
        private DataGridView tabla;
        private DataGridViewTextBoxColumn colClave, colResumen, colEstado, colAsignado, colPrioridad, colEtiquetas, colActualizado;
        private FlowLayoutPanel acciones, paginacion;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            raiz = new TableLayoutPanel();
            cabecera = new Panel(); titulo = new Label(); filtrosPanel = new Panel(); filtros = new TableLayoutPanel();
            lblProyecto = new Label(); lblEstado = new Label(); lblAsignado = new Label(); lblEtiqueta = new Label(); lblTexto = new Label();
            txtProyecto = new TextBox(); txtEstado = new TextBox(); txtEtiqueta = new TextBox(); txtTexto = new TextBox();
            cmbAsignado = new ComboBox(); btnBuscar = new Button(); btnLimpiar = new Button();
            tabla = new DataGridView();
            colClave = new DataGridViewTextBoxColumn(); colResumen = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn(); colAsignado = new DataGridViewTextBoxColumn();
            colPrioridad = new DataGridViewTextBoxColumn(); colEtiquetas = new DataGridViewTextBoxColumn();
            colActualizado = new DataGridViewTextBoxColumn(); acciones = new FlowLayoutPanel(); paginacion = new FlowLayoutPanel();
            btnConsultar = new Button(); btnGestionar = new Button(); btnComentarios = new Button(); btnAbrir = new Button();
            btnCrear = new Button(); btnAnterior = new Button(); btnSiguiente = new Button(); btnCerrar = new Button(); lblEstadoBusqueda = new Label();
            SuspendLayout();
            Name = "FrmIncidenciasJira"; Text = "Incidencias Jira"; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1100, 690); MinimumSize = new Size(890, 560); ShowInTaskbar = false;
            raiz.Name = "raiz"; raiz.Dock = DockStyle.Fill; raiz.Padding = new Padding(14); raiz.ColumnCount = 1; raiz.RowCount = 5;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            cabecera.Name = "cabecera"; cabecera.Dock = DockStyle.Fill; cabecera.Tag = "card"; cabecera.Padding = new Padding(17, 12, 8, 8);
            titulo.Name = "titulo"; titulo.Text = "▤  INCIDENCIAS DE JIRA"; titulo.Dock = DockStyle.Fill;
            titulo.TextAlign = ContentAlignment.MiddleLeft; titulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            cabecera.Controls.Add(titulo); raiz.Controls.Add(cabecera, 0, 0);
            filtrosPanel.Name = "filtrosPanel"; filtrosPanel.Dock = DockStyle.Fill; filtrosPanel.Tag = "card"; filtrosPanel.Padding = new Padding(12, 9, 12, 8);
            filtros.Name = "filtros"; filtros.Dock = DockStyle.Fill; filtros.ColumnCount = 6; filtros.RowCount = 3;
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666667F));
            filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 23)); filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            lblProyecto.Name = "lblProyecto"; lblProyecto.Text = "PROYECTO";
            lblEstado.Name = "lblEstado"; lblEstado.Text = "ESTADO";
            lblAsignado.Name = "lblAsignado"; lblAsignado.Text = "ASIGNADO";
            lblEtiqueta.Name = "lblEtiqueta"; lblEtiqueta.Text = "ETIQUETA";
            lblTexto.Name = "lblTexto"; lblTexto.Text = "TEXTO";
            txtProyecto.Name = "txtProyecto"; txtProyecto.PlaceholderText = "AO";
            txtEstado.Name = "txtEstado"; txtEstado.PlaceholderText = "Todos";
            txtEtiqueta.Name = "txtEtiqueta"; txtEtiqueta.PlaceholderText = "Etiqueta";
            txtTexto.Name = "txtTexto"; txtTexto.PlaceholderText = "Buscar descripción o resumen";
            cmbAsignado.Name = "cmbAsignado"; cmbAsignado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignado.Items.AddRange(new object[] { "Todos", "Yo", "Sin asignar" }); cmbAsignado.SelectedIndex = 0;
            btnBuscar.Name = "btnBuscar"; btnBuscar.Text = "⌕  Buscar";
            btnLimpiar.Name = "btnLimpiar"; btnLimpiar.Text = "↺  Limpiar";
            lblProyecto.Dock = DockStyle.Fill; lblProyecto.TextAlign = ContentAlignment.BottomLeft;
            lblEstado.Dock = DockStyle.Fill; lblEstado.TextAlign = ContentAlignment.BottomLeft;
            lblAsignado.Dock = DockStyle.Fill; lblAsignado.TextAlign = ContentAlignment.BottomLeft;
            lblEtiqueta.Dock = DockStyle.Fill; lblEtiqueta.TextAlign = ContentAlignment.BottomLeft;
            lblTexto.Dock = DockStyle.Fill; lblTexto.TextAlign = ContentAlignment.BottomLeft;
            txtProyecto.Dock = DockStyle.Fill; txtProyecto.Margin = new Padding(3, 2, 7, 4);
            txtEstado.Dock = DockStyle.Fill; txtEstado.Margin = new Padding(3, 2, 7, 4);
            cmbAsignado.Dock = DockStyle.Fill; cmbAsignado.Margin = new Padding(3, 2, 7, 4);
            txtEtiqueta.Dock = DockStyle.Fill; txtEtiqueta.Margin = new Padding(3, 2, 7, 4);
            txtTexto.Dock = DockStyle.Fill; txtTexto.Margin = new Padding(3, 2, 7, 4);
            filtros.Controls.Add(lblProyecto, 0, 0); filtros.Controls.Add(txtProyecto, 0, 1);
            filtros.Controls.Add(lblEstado, 1, 0); filtros.Controls.Add(txtEstado, 1, 1);
            filtros.Controls.Add(lblAsignado, 2, 0); filtros.Controls.Add(cmbAsignado, 2, 1);
            filtros.Controls.Add(lblEtiqueta, 3, 0); filtros.Controls.Add(txtEtiqueta, 3, 1);
            filtros.Controls.Add(lblTexto, 4, 0); filtros.Controls.Add(txtTexto, 4, 1);
            btnBuscar.Dock = DockStyle.Fill; filtros.Controls.Add(btnBuscar, 5, 1);
            btnLimpiar.Dock = DockStyle.Right; btnLimpiar.Width = 110; filtros.Controls.Add(btnLimpiar, 5, 2);
            filtrosPanel.Controls.Add(filtros); raiz.Controls.Add(filtrosPanel, 0, 1);
            tabla.Name = "tabla"; tabla.Dock = DockStyle.Fill; tabla.ReadOnly = true; tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.RowHeadersVisible = false; tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.BackgroundColor = Color.FromArgb(32, 53, 80); tabla.BorderStyle = BorderStyle.None;
            tabla.EnableHeadersVisualStyles = false; tabla.ColumnHeadersHeight = 34;
            colClave.Name = "Clave"; colClave.HeaderText = "Clave"; colClave.FillWeight = 55;
            colResumen.Name = "Resumen"; colResumen.HeaderText = "Resumen"; colResumen.FillWeight = 225;
            colEstado.Name = "Estado"; colEstado.HeaderText = "Estado"; colEstado.FillWeight = 80;
            colAsignado.Name = "Asignado"; colAsignado.HeaderText = "Asignado"; colAsignado.FillWeight = 90;
            colPrioridad.Name = "Prioridad"; colPrioridad.HeaderText = "Prioridad"; colPrioridad.FillWeight = 65;
            colEtiquetas.Name = "Etiquetas"; colEtiquetas.HeaderText = "Etiquetas"; colEtiquetas.FillWeight = 100;
            colActualizado.Name = "Actualizado"; colActualizado.HeaderText = "Actualizado"; colActualizado.FillWeight = 105;
            tabla.Columns.AddRange(new DataGridViewColumn[] { colClave, colResumen, colEstado, colAsignado,
                colPrioridad, colEtiquetas, colActualizado });
            raiz.Controls.Add(tabla, 0, 2);
            acciones.Name = "acciones"; acciones.Dock = DockStyle.Fill; acciones.FlowDirection = FlowDirection.LeftToRight; acciones.WrapContents = false;
            btnConsultar.Name = "btnConsultar"; btnConsultar.Text = "Consultar"; btnConsultar.Width = 120;
            btnGestionar.Name = "btnGestionar"; btnGestionar.Text = "Gestionar"; btnGestionar.Width = 120;
            btnComentarios.Name = "btnComentarios"; btnComentarios.Text = "Comentarios"; btnComentarios.Width = 130;
            btnAbrir.Name = "btnAbrir"; btnAbrir.Text = "Abrir en Jira"; btnAbrir.Width = 125;
            btnCrear.Name = "btnCrear"; btnCrear.Text = "+  Nueva"; btnCrear.Width = 96;
            btnAnterior.Name = "btnAnterior"; btnAnterior.Text = "◀  Anterior"; btnAnterior.Width = 115;
            btnSiguiente.Name = "btnSiguiente"; btnSiguiente.Text = "Siguiente  ▶"; btnSiguiente.Width = 120;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Width = 95; btnCerrar.DialogResult = DialogResult.Cancel;
            acciones.Controls.Add(btnConsultar); acciones.Controls.Add(btnGestionar); acciones.Controls.Add(btnComentarios);
            acciones.Controls.Add(btnAbrir); acciones.Controls.Add(btnCrear); acciones.Controls.Add(btnAnterior); acciones.Controls.Add(btnSiguiente);
            acciones.Controls.Add(btnCerrar); raiz.Controls.Add(acciones, 0, 3);
            paginacion.Name = "paginacion"; paginacion.Dock = DockStyle.Fill;
            lblEstadoBusqueda.Name = "lblEstadoBusqueda"; lblEstadoBusqueda.Text = "Introduce filtros y pulsa Buscar.";
            lblEstadoBusqueda.AutoSize = true; lblEstadoBusqueda.Margin = new Padding(4, 8, 0, 0);
            paginacion.Controls.Add(lblEstadoBusqueda); raiz.Controls.Add(paginacion, 0, 4);
            Controls.Add(raiz); AcceptButton = btnBuscar; CancelButton = btnCerrar;
            ResumeLayout(false);
        }
    }
}
