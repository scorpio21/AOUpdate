using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmDetalleRevision
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layout;
        private Label lblTitulo;
        private SplitContainer separador;
        private ListView listaEntradas;
        private ColumnHeader colTipo;
        private ColumnHeader colAutor;
        private ColumnHeader colEstado;
        private ColumnHeader colFecha;
        private TextBox txtComentario;
        private FlowLayoutPanel filaBotones;
        private Button btnActualizar;
        private Button btnPublicar;
        private Button btnCancelar;
        private Button btnCerrar;
        private Label lblEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDetalleRevision));
            layout = new TableLayoutPanel();
            lblTitulo = new Label();
            separador = new SplitContainer();
            // Cambiar la orientación antes de fijar tamaño o Dock: evita una distancia inválida.
            separador.Orientation = Orientation.Horizontal;
            listaEntradas = new ListView();
            colTipo = new ColumnHeader();
            colAutor = new ColumnHeader();
            colEstado = new ColumnHeader();
            colFecha = new ColumnHeader();
            txtComentario = new TextBox();
            filaBotones = new FlowLayoutPanel();
            btnActualizar = new Button(); btnActualizar.Name = "btnActualizar";
            btnPublicar = new Button(); btnPublicar.Name = "btnPublicar";
            btnCancelar = new Button(); btnCancelar.Name = "btnCancelar";
            btnCerrar = new Button(); btnCerrar.Name = "btnCerrar";
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)separador).BeginInit();
            separador.Panel1.SuspendLayout();
            separador.Panel2.SuspendLayout();
            separador.SuspendLayout();
            SuspendLayout();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(14);
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.Controls.Add(lblTitulo, 0, 0);
            layout.Controls.Add(separador, 0, 1);
            layout.Controls.Add(filaBotones, 0, 2);
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Text = "Comentarios y revisiones";
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // Dock se aplica al mostrar el formulario, con dimensiones estables.
            separador.Size = new Size(820, 420);
            separador.Panel1.Controls.Add(listaEntradas);
            separador.Panel2.Controls.Add(txtComentario);
            listaEntradas.Dock = DockStyle.Fill;
            listaEntradas.View = View.Details;
            listaEntradas.FullRowSelect = true;
            listaEntradas.HideSelection = false;
            listaEntradas.MultiSelect = false;
            listaEntradas.Columns.AddRange(new ColumnHeader[] { colTipo, colAutor, colEstado, colFecha });
            colTipo.Text = "Tipo"; colTipo.Width = 100;
            colAutor.Text = "Autor"; colAutor.Width = 190;
            colEstado.Text = "Estado"; colEstado.Width = 165;
            colFecha.Text = "Fecha"; colFecha.Width = 200;
            listaEntradas.SelectedIndexChanged += listaEntradas_SelectedIndexChanged;
            txtComentario.Dock = DockStyle.Fill;
            txtComentario.Multiline = true;
            txtComentario.ScrollBars = ScrollBars.Both;
            txtComentario.ReadOnly = true;
            txtComentario.WordWrap = true;
            filaBotones.Dock = DockStyle.Fill;
            filaBotones.WrapContents = false;
            btnActualizar.Text = "Actualizar"; btnActualizar.Size = new Size(120, 34);
            btnActualizar.Click += btnActualizar_Click;
            btnCancelar.Text = "Cancelar"; btnCancelar.Size = new Size(105, 34);
            btnCancelar.Enabled = false; btnCancelar.Click += btnCancelar_Click;
            btnCerrar.Text = "Cerrar"; btnCerrar.Size = new Size(100, 34);
            btnCerrar.Click += btnCerrar_Click;
            lblEstado.AutoSize = true; lblEstado.Margin = new Padding(12, 10, 0, 0);
            lblEstado.Text = "Solo lectura. No se guarda el token.";
            btnPublicar.Text = "Publicar..."; btnPublicar.Size = new Size(125, 34);
            btnPublicar.Click += btnPublicar_Click;
            filaBotones.Controls.AddRange(new Control[] { btnActualizar, btnPublicar, btnCancelar, btnCerrar, lblEstado });
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 610);
            MinimumSize = new Size(650, 480);
            Controls.Add(layout);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle de revisión — AOUpdate";
            separador.Panel1.ResumeLayout(false);
            separador.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)separador).EndInit();
            separador.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
