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
            cabecera = new Panel();
            titulo = new Label();
            filtrosPanel = new Panel();
            filtros = new TableLayoutPanel();
            lblProyecto = new Label();
            txtProyecto = new TextBox();
            lblEstado = new Label();
            txtEstado = new TextBox();
            lblAsignado = new Label();
            cmbAsignado = new ComboBox();
            lblEtiqueta = new Label();
            txtEtiqueta = new TextBox();
            lblTexto = new Label();
            txtTexto = new TextBox();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            tabla = new DataGridView();
            colClave = new DataGridViewTextBoxColumn();
            colResumen = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colAsignado = new DataGridViewTextBoxColumn();
            colPrioridad = new DataGridViewTextBoxColumn();
            colEtiquetas = new DataGridViewTextBoxColumn();
            colActualizado = new DataGridViewTextBoxColumn();
            acciones = new FlowLayoutPanel();
            btnConsultar = new Button();
            btnGestionar = new Button();
            btnComentarios = new Button();
            btnAbrir = new Button();
            btnCrear = new Button();
            btnAnterior = new Button();
            btnSiguiente = new Button();
            btnCerrar = new Button();
            paginacion = new FlowLayoutPanel();
            lblEstadoBusqueda = new Label();
            raiz.SuspendLayout();
            cabecera.SuspendLayout();
            filtrosPanel.SuspendLayout();
            filtros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tabla).BeginInit();
            acciones.SuspendLayout();
            paginacion.SuspendLayout();
            SuspendLayout();
            // 
            // raiz
            // 
            raiz.ColumnCount = 1;
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            raiz.Controls.Add(cabecera, 0, 0);
            raiz.Controls.Add(filtrosPanel, 0, 1);
            raiz.Controls.Add(tabla, 0, 2);
            raiz.Controls.Add(acciones, 0, 3);
            raiz.Controls.Add(paginacion, 0, 4);
            raiz.Dock = DockStyle.Fill;
            raiz.Location = new Point(0, 0);
            raiz.Name = "raiz";
            raiz.Padding = new Padding(14);
            raiz.RowCount = 5;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            raiz.Size = new Size(1100, 690);
            raiz.TabIndex = 0;
            // 
            // cabecera
            // 
            cabecera.Controls.Add(titulo);
            cabecera.Dock = DockStyle.Fill;
            cabecera.Location = new Point(17, 17);
            cabecera.Name = "cabecera";
            cabecera.Padding = new Padding(17, 12, 8, 8);
            cabecera.Size = new Size(1066, 59);
            cabecera.TabIndex = 0;
            cabecera.Tag = "card";
            // 
            // titulo
            // 
            titulo.Dock = DockStyle.Fill;
            titulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titulo.Location = new Point(17, 12);
            titulo.Name = "titulo";
            titulo.Size = new Size(1041, 39);
            titulo.TabIndex = 0;
            titulo.Text = "▤  INCIDENCIAS DE JIRA";
            titulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // filtrosPanel
            // 
            filtrosPanel.Controls.Add(filtros);
            filtrosPanel.Dock = DockStyle.Fill;
            filtrosPanel.Location = new Point(17, 82);
            filtrosPanel.Name = "filtrosPanel";
            filtrosPanel.Padding = new Padding(12, 9, 12, 8);
            filtrosPanel.Size = new Size(1066, 120);
            filtrosPanel.TabIndex = 1;
            filtrosPanel.Tag = "card";
            // 
            // filtros
            // 
            filtros.ColumnCount = 6;
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666679F));
            filtros.Controls.Add(lblProyecto, 0, 0);
            filtros.Controls.Add(txtProyecto, 0, 1);
            filtros.Controls.Add(lblEstado, 1, 0);
            filtros.Controls.Add(txtEstado, 1, 1);
            filtros.Controls.Add(lblAsignado, 2, 0);
            filtros.Controls.Add(cmbAsignado, 2, 1);
            filtros.Controls.Add(lblEtiqueta, 3, 0);
            filtros.Controls.Add(txtEtiqueta, 3, 1);
            filtros.Controls.Add(lblTexto, 4, 0);
            filtros.Controls.Add(txtTexto, 4, 1);
            filtros.Controls.Add(btnBuscar, 5, 1);
            filtros.Controls.Add(btnLimpiar, 5, 2);
            filtros.Dock = DockStyle.Fill;
            filtros.Location = new Point(12, 9);
            filtros.Name = "filtros";
            filtros.RowCount = 3;
            filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            filtros.Size = new Size(1042, 103);
            filtros.TabIndex = 0;
            // 
            // lblProyecto
            // 
            lblProyecto.Dock = DockStyle.Fill;
            lblProyecto.Location = new Point(3, 0);
            lblProyecto.Name = "lblProyecto";
            lblProyecto.Size = new Size(167, 23);
            lblProyecto.TabIndex = 0;
            lblProyecto.Text = "PROYECTO";
            lblProyecto.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtProyecto
            // 
            txtProyecto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProyecto.Location = new Point(3, 25);
            txtProyecto.Margin = new Padding(3, 2, 7, 4);
            txtProyecto.Name = "txtProyecto";
            txtProyecto.PlaceholderText = "AO";
            txtProyecto.Size = new Size(163, 23);
            txtProyecto.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.Location = new Point(176, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(167, 23);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "ESTADO";
            lblEstado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEstado
            // 
            txtEstado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEstado.Location = new Point(176, 25);
            txtEstado.Margin = new Padding(3, 2, 7, 4);
            txtEstado.Name = "txtEstado";
            txtEstado.PlaceholderText = "Todos";
            txtEstado.Size = new Size(163, 23);
            txtEstado.TabIndex = 3;
            // 
            // lblAsignado
            // 
            lblAsignado.Dock = DockStyle.Fill;
            lblAsignado.Location = new Point(349, 0);
            lblAsignado.Name = "lblAsignado";
            lblAsignado.Size = new Size(167, 23);
            lblAsignado.TabIndex = 4;
            lblAsignado.Text = "ASIGNADO";
            lblAsignado.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbAsignado
            // 
            cmbAsignado.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbAsignado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignado.Items.AddRange(new object[] { "Todos", "Yo", "Sin asignar" });
            cmbAsignado.Location = new Point(349, 25);
            cmbAsignado.Margin = new Padding(3, 2, 7, 4);
            cmbAsignado.Name = "cmbAsignado";
            cmbAsignado.Size = new Size(163, 23);
            cmbAsignado.TabIndex = 5;
            // 
            // lblEtiqueta
            // 
            lblEtiqueta.Dock = DockStyle.Fill;
            lblEtiqueta.Location = new Point(522, 0);
            lblEtiqueta.Name = "lblEtiqueta";
            lblEtiqueta.Size = new Size(167, 23);
            lblEtiqueta.TabIndex = 6;
            lblEtiqueta.Text = "ETIQUETA";
            lblEtiqueta.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEtiqueta
            // 
            txtEtiqueta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEtiqueta.Location = new Point(522, 25);
            txtEtiqueta.Margin = new Padding(3, 2, 7, 4);
            txtEtiqueta.Name = "txtEtiqueta";
            txtEtiqueta.PlaceholderText = "Etiqueta";
            txtEtiqueta.Size = new Size(163, 23);
            txtEtiqueta.TabIndex = 7;
            // 
            // lblTexto
            // 
            lblTexto.Dock = DockStyle.Fill;
            lblTexto.Location = new Point(695, 0);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(167, 23);
            lblTexto.TabIndex = 8;
            lblTexto.Text = "TEXTO";
            lblTexto.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtTexto
            // 
            txtTexto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTexto.Location = new Point(695, 25);
            txtTexto.Margin = new Padding(3, 2, 7, 4);
            txtTexto.Name = "txtTexto";
            txtTexto.PlaceholderText = "Buscar descripción o resumen";
            txtTexto.Size = new Size(163, 23);
            txtTexto.TabIndex = 9;
            // 
            // btnBuscar
            // 
            btnBuscar.Dock = DockStyle.Fill;
            btnBuscar.Location = new Point(868, 26);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(171, 28);
            btnBuscar.TabIndex = 10;
            btnBuscar.Text = "⌕  Buscar";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Dock = DockStyle.Right;
            btnLimpiar.Location = new Point(929, 60);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 40);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "↺  Limpiar";
            // 
            // tabla
            // 
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.BackgroundColor = Color.FromArgb(32, 53, 80);
            tabla.BorderStyle = BorderStyle.None;
            tabla.ColumnHeadersHeight = 34;
            tabla.Columns.AddRange(new DataGridViewColumn[] { colClave, colResumen, colEstado, colAsignado, colPrioridad, colEtiquetas, colActualizado });
            tabla.Dock = DockStyle.Fill;
            tabla.EnableHeadersVisualStyles = false;
            tabla.Location = new Point(17, 208);
            tabla.MultiSelect = false;
            tabla.Name = "tabla";
            tabla.ReadOnly = true;
            tabla.RowHeadersVisible = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.Size = new Size(1066, 375);
            tabla.TabIndex = 2;
            // 
            // colClave
            // 
            colClave.FillWeight = 55F;
            colClave.HeaderText = "Clave";
            colClave.Name = "colClave";
            colClave.ReadOnly = true;
            // 
            // colResumen
            // 
            colResumen.FillWeight = 225F;
            colResumen.HeaderText = "Resumen";
            colResumen.Name = "colResumen";
            colResumen.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 80F;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // colAsignado
            // 
            colAsignado.FillWeight = 90F;
            colAsignado.HeaderText = "Asignado";
            colAsignado.Name = "colAsignado";
            colAsignado.ReadOnly = true;
            // 
            // colPrioridad
            // 
            colPrioridad.FillWeight = 65F;
            colPrioridad.HeaderText = "Prioridad";
            colPrioridad.Name = "colPrioridad";
            colPrioridad.ReadOnly = true;
            // 
            // colEtiquetas
            // 
            colEtiquetas.HeaderText = "Etiquetas";
            colEtiquetas.Name = "colEtiquetas";
            colEtiquetas.ReadOnly = true;
            // 
            // colActualizado
            // 
            colActualizado.FillWeight = 105F;
            colActualizado.HeaderText = "Actualizado";
            colActualizado.Name = "colActualizado";
            colActualizado.ReadOnly = true;
            // 
            // acciones
            // 
            acciones.Controls.Add(btnConsultar);
            acciones.Controls.Add(btnGestionar);
            acciones.Controls.Add(btnComentarios);
            acciones.Controls.Add(btnAbrir);
            acciones.Controls.Add(btnCrear);
            acciones.Controls.Add(btnAnterior);
            acciones.Controls.Add(btnSiguiente);
            acciones.Controls.Add(btnCerrar);
            acciones.Dock = DockStyle.Fill;
            acciones.Location = new Point(17, 589);
            acciones.Name = "acciones";
            acciones.Size = new Size(1066, 42);
            acciones.TabIndex = 3;
            acciones.WrapContents = false;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(3, 3);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(120, 23);
            btnConsultar.TabIndex = 0;
            btnConsultar.Text = "Consultar";
            // 
            // btnGestionar
            // 
            btnGestionar.Location = new Point(129, 3);
            btnGestionar.Name = "btnGestionar";
            btnGestionar.Size = new Size(120, 23);
            btnGestionar.TabIndex = 1;
            btnGestionar.Text = "Gestionar";
            // 
            // btnComentarios
            // 
            btnComentarios.Location = new Point(255, 3);
            btnComentarios.Name = "btnComentarios";
            btnComentarios.Size = new Size(130, 23);
            btnComentarios.TabIndex = 2;
            btnComentarios.Text = "Comentarios";
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(391, 3);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(125, 23);
            btnAbrir.TabIndex = 3;
            btnAbrir.Text = "Abrir en Jira";
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(522, 3);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(96, 23);
            btnCrear.TabIndex = 4;
            btnCrear.Text = "+  Nueva";
            // 
            // btnAnterior
            // 
            btnAnterior.Location = new Point(624, 3);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(115, 23);
            btnAnterior.TabIndex = 5;
            btnAnterior.Text = "◀  Anterior";
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(745, 3);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(120, 23);
            btnSiguiente.TabIndex = 6;
            btnSiguiente.Text = "Siguiente  ▶";
            // 
            // btnCerrar
            // 
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(871, 3);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(95, 23);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Cerrar";
            // 
            // paginacion
            // 
            paginacion.Controls.Add(lblEstadoBusqueda);
            paginacion.Dock = DockStyle.Fill;
            paginacion.Location = new Point(17, 637);
            paginacion.Name = "paginacion";
            paginacion.Size = new Size(1066, 36);
            paginacion.TabIndex = 4;
            // 
            // lblEstadoBusqueda
            // 
            lblEstadoBusqueda.AutoSize = true;
            lblEstadoBusqueda.Location = new Point(4, 8);
            lblEstadoBusqueda.Margin = new Padding(4, 8, 0, 0);
            lblEstadoBusqueda.Name = "lblEstadoBusqueda";
            lblEstadoBusqueda.Size = new Size(172, 15);
            lblEstadoBusqueda.TabIndex = 0;
            lblEstadoBusqueda.Text = "Introduce filtros y pulsa Buscar.";
            // 
            // FrmIncidenciasJira
            // 
            AcceptButton = btnBuscar;
            CancelButton = btnCerrar;
            ClientSize = new Size(1100, 690);
            Controls.Add(raiz);
            MinimumSize = new Size(890, 560);
            Name = "FrmIncidenciasJira";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Incidencias Jira";
            raiz.ResumeLayout(false);
            cabecera.ResumeLayout(false);
            filtrosPanel.ResumeLayout(false);
            filtros.ResumeLayout(false);
            filtros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tabla).EndInit();
            acciones.ResumeLayout(false);
            paginacion.ResumeLayout(false);
            paginacion.PerformLayout();
            ResumeLayout(false);
        }
    }
}
