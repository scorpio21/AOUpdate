using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmGestorIconos
    {
        private System.ComponentModel.IContainer components;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblGrupos;
        private ListBox lstGrupos;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblElementos;
        private ListView lista;
        private ColumnHeader colElemento;
        private ColumnHeader colIcono;
        private ImageList imagenes;
        private Label lblVista;
        private PictureBox vista;
        private Label lblDestino;
        private Label lblVistaAyuda;
        private Button muestraMenu;
        private Button muestraBoton;
        private Panel panelVentana;
        private PictureBox vistaVentana;
        private Label lblVentana;
        private Label lblCatalogo;
        private ListView listaCatalogo;
        private ImageList imagenesCatalogo;
        private Button btnCambiar;
        private Button btnImportar;
        private Button btnExportar;
        private Button btnTodos;
        private Button btnNinguno;
        private Button btnRestaurar;
        private Button btnRestablecer;
        private Button btnAplicar;
        private Button btnCerrar;
        private Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestorIconos));
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblGrupos = new Label();
            lstGrupos = new ListBox();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblElementos = new Label();
            lista = new ListView();
            colElemento = new ColumnHeader();
            colIcono = new ColumnHeader();
            imagenes = new ImageList(components);
            lblVista = new Label();
            vista = new PictureBox();
            lblDestino = new Label();
            lblVistaAyuda = new Label();
            muestraMenu = new Button();
            muestraBoton = new Button();
            panelVentana = new Panel();
            vistaVentana = new PictureBox();
            lblVentana = new Label();
            lblCatalogo = new Label();
            listaCatalogo = new ListView();
            imagenesCatalogo = new ImageList(components);
            btnCambiar = new Button();
            btnImportar = new Button();
            btnExportar = new Button();
            btnTodos = new Button();
            btnNinguno = new Button();
            btnRestaurar = new Button();
            btnRestablecer = new Button();
            btnAplicar = new Button();
            btnCerrar = new Button();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)vista).BeginInit();
            panelVentana.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vistaVentana).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 18);
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(500, 36);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestor de iconos";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubtitulo.Location = new Point(22, 58);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(800, 24);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Personaliza los iconos de menús, acciones y ventanas de AOUpdate desde un catálogo visual.";
            // 
            // lblGrupos
            // 
            lblGrupos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrupos.Location = new Point(22, 98);
            lblGrupos.Name = "lblGrupos";
            lblGrupos.Size = new Size(170, 23);
            lblGrupos.TabIndex = 2;
            lblGrupos.Text = "Ubicaciones";
            // 
            // lstGrupos
            // 
            lstGrupos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstGrupos.FormattingEnabled = true;
            lstGrupos.IntegralHeight = false;
            lstGrupos.ItemHeight = 20;
            lstGrupos.Location = new Point(22, 126);
            lstGrupos.Name = "lstGrupos";
            lstGrupos.Size = new Size(185, 470);
            lstGrupos.TabIndex = 3;
            lstGrupos.SelectedIndexChanged += Filtrar;
            // 
            // lblBuscar
            // 
            lblBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuscar.Location = new Point(223, 98);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(180, 23);
            lblBuscar.TabIndex = 4;
            lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBuscar.Location = new Point(223, 124);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.AccessibleName = "Buscar en las ubicaciones";
            txtBuscar.Size = new Size(492, 27);
            txtBuscar.TabIndex = 5;
            txtBuscar.TextChanged += Filtrar;
            // 
            // lblElementos
            // 
            lblElementos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblElementos.Location = new Point(223, 160);
            lblElementos.Name = "lblElementos";
            lblElementos.Size = new Size(260, 23);
            lblElementos.TabIndex = 6;
            lblElementos.Text = "Elementos personalizables";
            // 
            // lista
            // 
            lista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lista.Columns.AddRange(new ColumnHeader[] { colElemento, colIcono });
            lista.FullRowSelect = true;
            lista.HideSelection = false;
            lista.Location = new Point(223, 188);
            lista.MultiSelect = false;
            lista.Name = "lista";
            lista.Size = new Size(492, 408);
            lista.SmallImageList = imagenes;
            lista.TabIndex = 7;
            lista.UseCompatibleStateImageBehavior = false;
            lista.View = View.Details;
            lista.SelectedIndexChanged += Seleccionar;
            lista.SizeChanged += AjustarColumnas;
            // 
            // colElemento
            // 
            colElemento.Text = "Elemento / ubicación";
            colElemento.Width = 300;
            // 
            // colIcono
            // 
            colIcono.Text = "Icono actual";
            colIcono.Width = 165;
            // 
            // imagenes
            // 
            imagenes.ColorDepth = ColorDepth.Depth32Bit;
            imagenes.ImageSize = new Size(20, 20);
            imagenes.TransparentColor = Color.Transparent;
            // 
            // lblVista
            // 
            lblVista.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVista.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVista.Location = new Point(735, 98);
            lblVista.Name = "lblVista";
            lblVista.Size = new Size(220, 23);
            lblVista.TabIndex = 8;
            lblVista.Text = "Vista previa";
            // 
            // vista
            // 
            vista.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            vista.BorderStyle = BorderStyle.FixedSingle;
            vista.Location = new Point(925, 125);
            vista.Name = "vista";
            vista.Size = new Size(94, 94);
            vista.SizeMode = PictureBoxSizeMode.Zoom;
            vista.TabIndex = 9;
            vista.TabStop = false;
            // 
            // lblDestino
            // 
            lblDestino.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDestino.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDestino.Location = new Point(735, 125);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(180, 44);
            lblDestino.AutoEllipsis = true;
            lblDestino.TabIndex = 10;
            lblDestino.Text = "Selecciona un elemento";
            // 
            // lblVistaAyuda
            // 
            lblVistaAyuda.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVistaAyuda.Location = new Point(735, 169);
            lblVistaAyuda.Name = "lblVistaAyuda";
            lblVistaAyuda.Size = new Size(180, 50);
            lblVistaAyuda.TabIndex = 11;
            lblVistaAyuda.Text = "Vista previa antes de aplicar el cambio.";
            // 
            // muestraMenu
            // 
            muestraMenu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            muestraMenu.Location = new Point(735, 230);
            muestraMenu.Name = "muestraMenu";
            muestraMenu.Size = new Size(284, 40);
            muestraMenu.TabIndex = 12;
            muestraMenu.TabStop = false;
            muestraMenu.Text = "Elemento de menú";
            muestraMenu.TextImageRelation = TextImageRelation.ImageBeforeText;
            muestraMenu.UseVisualStyleBackColor = true;
            // 
            // muestraBoton
            // 
            muestraBoton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            muestraBoton.Location = new Point(735, 274);
            muestraBoton.Name = "muestraBoton";
            muestraBoton.Size = new Size(284, 40);
            muestraBoton.TabIndex = 13;
            muestraBoton.TabStop = false;
            muestraBoton.Text = "Botón / acción";
            muestraBoton.TextImageRelation = TextImageRelation.ImageBeforeText;
            muestraBoton.UseVisualStyleBackColor = true;
            // 
            // panelVentana
            // 
            panelVentana.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelVentana.BorderStyle = BorderStyle.FixedSingle;
            panelVentana.Controls.Add(vistaVentana);
            panelVentana.Controls.Add(lblVentana);
            panelVentana.Location = new Point(735, 318);
            panelVentana.Name = "panelVentana";
            panelVentana.Size = new Size(284, 64);
            panelVentana.TabIndex = 14;
            // 
            // vistaVentana
            // 
            vistaVentana.Location = new Point(14, 14);
            vistaVentana.Name = "vistaVentana";
            vistaVentana.Size = new Size(32, 32);
            vistaVentana.SizeMode = PictureBoxSizeMode.Zoom;
            vistaVentana.TabIndex = 0;
            vistaVentana.TabStop = false;
            // 
            // lblVentana
            // 
            lblVentana.Location = new Point(56, 11);
            lblVentana.Name = "lblVentana";
            lblVentana.Size = new Size(209, 39);
            lblVentana.TabIndex = 1;
            lblVentana.Text = "Ventana de ejemplo";
            lblVentana.AutoEllipsis = true;
            lblVentana.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCatalogo
            // 
            lblCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCatalogo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCatalogo.Location = new Point(735, 395);
            lblCatalogo.Name = "lblCatalogo";
            lblCatalogo.Size = new Size(284, 23);
            lblCatalogo.TabIndex = 15;
            lblCatalogo.Text = "Catálogo (Ctrl / Mayús para varios)";
            // 
            // btnImportar
            //
            btnImportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnImportar.Location = new Point(735, 420);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(70, 30);
            btnImportar.TabIndex = 23;
            btnImportar.Text = "Importar";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += ImportarIcono;
            //
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.Location = new Point(807, 420);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(68, 30);
            btnExportar.TabIndex = 24;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += ExportarIconos;
            btnTodos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTodos.Location = new Point(879, 420);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(68, 30);
            btnTodos.TabIndex = 25;
            btnTodos.Text = "Todos";
            btnTodos.UseVisualStyleBackColor = true;
            btnTodos.Click += SeleccionarTodos;
            btnNinguno.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNinguno.Location = new Point(951, 420);
            btnNinguno.Name = "btnNinguno";
            btnNinguno.Size = new Size(68, 30);
            btnNinguno.TabIndex = 26;
            btnNinguno.Text = "Ninguno";
            btnNinguno.UseVisualStyleBackColor = true;
            btnNinguno.Click += DeseleccionarTodos;
            // listaCatalogo
            // 
            listaCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            listaCatalogo.HideSelection = false;
            listaCatalogo.LargeImageList = imagenesCatalogo;
            listaCatalogo.Location = new Point(735, 454);
            listaCatalogo.MultiSelect = true;
            listaCatalogo.Name = "listaCatalogo";
            listaCatalogo.Size = new Size(284, 142);
            listaCatalogo.TabIndex = 16;
            listaCatalogo.UseCompatibleStateImageBehavior = false;
            listaCatalogo.View = View.Tile;
            listaCatalogo.TileSize = new Size(220, 34);
            listaCatalogo.SelectedIndexChanged += Previsualizar;
            listaCatalogo.DoubleClick += Cambiar;
            // 
            // imagenesCatalogo
            // 
            imagenesCatalogo.ColorDepth = ColorDepth.Depth32Bit;
            imagenesCatalogo.ImageSize = new Size(24, 24);
            imagenesCatalogo.TransparentColor = Color.Transparent;
            // 
            // btnCambiar
            // 
            btnCambiar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCambiar.Location = new Point(735, 607);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(135, 38);
            btnCambiar.TabIndex = 17;
            btnCambiar.Text = "Cambiar icono";
            btnCambiar.UseVisualStyleBackColor = true;
            btnCambiar.Click += Cambiar;
            // 
            // btnRestaurar
            // 
            btnRestaurar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRestaurar.Location = new Point(884, 607);
            btnRestaurar.Name = "btnRestaurar";
            btnRestaurar.Size = new Size(135, 38);
            btnRestaurar.TabIndex = 18;
            btnRestaurar.Text = "Restaurar";
            btnRestaurar.UseVisualStyleBackColor = true;
            btnRestaurar.Click += Restaurar;
            // 
            // btnRestablecer
            // 
            btnRestablecer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRestablecer.Location = new Point(22, 607);
            btnRestablecer.Name = "btnRestablecer";
            btnRestablecer.Size = new Size(185, 38);
            btnRestablecer.TabIndex = 19;
            btnRestablecer.Text = "Restablecer todo";
            btnRestablecer.UseVisualStyleBackColor = true;
            btnRestablecer.Click += Restablecer;
            // 
            // btnAplicar
            // 
            btnAplicar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAplicar.Location = new Point(781, 655);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(112, 40);
            btnAplicar.TabIndex = 20;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += Aplicar;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Location = new Point(907, 655);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(112, 40);
            btnCerrar.TabIndex = 21;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEstado.Location = new Point(223, 617);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(492, 69);
            lblEstado.AutoEllipsis = true;
            lblEstado.TabIndex = 22;
            lblEstado.Text = "Selecciona un elemento del menú y luego un icono del catálogo.";
            // 
            // FrmGestorIconos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCerrar;
            ClientSize = new Size(1045, 715);
            Controls.Add(lblEstado);
            Controls.Add(btnCerrar);
            Controls.Add(btnAplicar);
            Controls.Add(btnRestablecer);
            Controls.Add(btnRestaurar);
            Controls.Add(btnCambiar);
            Controls.Add(btnImportar);
            Controls.Add(btnExportar);
            Controls.Add(btnTodos);
            Controls.Add(btnNinguno);
            Controls.Add(listaCatalogo);
            Controls.Add(lblCatalogo);
            Controls.Add(panelVentana);
            Controls.Add(muestraBoton);
            Controls.Add(muestraMenu);
            Controls.Add(lblVistaAyuda);
            Controls.Add(lblDestino);
            Controls.Add(vista);
            Controls.Add(lblVista);
            Controls.Add(lista);
            Controls.Add(lblElementos);
            Controls.Add(txtBuscar);
            Controls.Add(lblBuscar);
            Controls.Add(lstGrupos);
            Controls.Add(lblGrupos);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1063, 762);
            Name = "FrmGestorIconos";
            StartPosition = FormStartPosition.CenterParent;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Text = "AOUpdate — Gestor de iconos";
            ((System.ComponentModel.ISupportInitialize)vista).EndInit();
            panelVentana.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)vistaVentana).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
