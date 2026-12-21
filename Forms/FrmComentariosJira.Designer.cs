using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmComentariosJira
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer panel;
        private ListBox lista;
        private TextBox detalle;
        private GroupBoxTema escribir;
        private TextBox nuevoComentario;
        private FlowLayoutPanel pie;
        private TableLayoutPanel barraInferior;
        private Button cerrar;
        private Button actualizar;
        private Button publicar;
        private Button editar;
        private Button eliminar;
        private Button cancelarEdicion;
        private Label estado;
        private Panel cabecera;
        private Label lblTitulo;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel = new SplitContainer();
            lista = new ListBox();
            detalle = new TextBox();
            escribir = new GroupBoxTema();
            nuevoComentario = new TextBox();
            pie = new FlowLayoutPanel();
            barraInferior = new TableLayoutPanel();
            cerrar = new Button();
            actualizar = new Button();
            publicar = new Button();
            editar = new Button();
            eliminar = new Button();
            cancelarEdicion = new Button();
            estado = new Label();
            cabecera = new Panel();
            lblTitulo = new Label();

            SuspendLayout();
            Name = "FrmComentariosJira";
            Text = "Comentarios Jira";
            Size = new Size(850, 650);
            MinimumSize = new Size(680, 510);
            StartPosition = FormStartPosition.CenterScreen;
            panel.Name = "panel";
            panel.Dock = DockStyle.Fill;
            panel.Orientation = Orientation.Horizontal;
            panel.SplitterDistance = 170;
            panel.Padding = new Padding(16, 14, 16, 8);
            lista.Name = "lista"; lista.Dock = DockStyle.Fill; lista.IntegralHeight = false;
            detalle.Name = "detalle"; detalle.Dock = DockStyle.Fill;
            detalle.Multiline = true; detalle.ReadOnly = true;
            detalle.ScrollBars = ScrollBars.Vertical;
            panel.Panel1.Controls.Add(lista);
            panel.Panel2.Controls.Add(detalle);
            escribir.Name = "escribir";
            escribir.Text = "Nuevo comentario";
            escribir.Dock = DockStyle.Bottom;
            escribir.Height = 105;
            escribir.Padding = new Padding(16, 4, 16, 10);
            nuevoComentario.Name = "nuevoComentario";
            nuevoComentario.Dock = DockStyle.Fill;
            nuevoComentario.Multiline = true;
            nuevoComentario.ScrollBars = ScrollBars.Vertical;
            nuevoComentario.MaxLength = 10000;
            escribir.Controls.Add(nuevoComentario);
            pie.Name = "pie";
            pie.Dock = DockStyle.Fill;
            pie.Padding = new Padding(10, 5, 10, 2);
            pie.FlowDirection = FlowDirection.RightToLeft;
            pie.WrapContents = false;
            pie.AutoScroll = true;
            cerrar.Name = "cerrar"; cerrar.Text = "Cerrar";
            cerrar.AutoSize = true; cerrar.DialogResult = DialogResult.Cancel;
            actualizar.Name = "actualizar"; actualizar.Text = "Actualizar"; actualizar.AutoSize = true;
            publicar.Name = "publicar"; publicar.Text = "Publicar"; publicar.AutoSize = true;
            editar.Name = "editar"; editar.Text = "Editar"; editar.AutoSize = true; editar.Enabled = false;
            eliminar.Name = "eliminar"; eliminar.Text = "Eliminar"; eliminar.AutoSize = true; eliminar.Enabled = false;
            cancelarEdicion.Name = "cancelarEdicion"; cancelarEdicion.Text = "Cancelar edición";
            cancelarEdicion.AutoSize = true; cancelarEdicion.Visible = false;
            estado.Name = "estado"; estado.Text = "Sin consultar";
            estado.AutoSize = false;
            estado.Dock = DockStyle.Fill;
            estado.TextAlign = ContentAlignment.MiddleLeft;
            estado.AutoEllipsis = true;
            estado.Padding = new Padding(12, 0, 12, 0);
            pie.Controls.Add(cerrar); pie.Controls.Add(eliminar); pie.Controls.Add(editar);
            pie.Controls.Add(cancelarEdicion); pie.Controls.Add(publicar); pie.Controls.Add(actualizar);
            barraInferior.Name = "barraInferior";
            barraInferior.Dock = DockStyle.Bottom;
            barraInferior.Height = 88;
            barraInferior.ColumnCount = 1;
            barraInferior.RowCount = 2;
            barraInferior.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            barraInferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            barraInferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            barraInferior.Controls.Add(pie, 0, 0);
            barraInferior.Controls.Add(estado, 0, 1);
            Controls.Add(panel); Controls.Add(escribir); Controls.Add(barraInferior);
            cabecera.Name = "cabecera";
            cabecera.Dock = DockStyle.Top;
            cabecera.Height = 60;
            cabecera.Padding = new Padding(18, 8, 18, 8);
            cabecera.Tag = "card";
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "💬  COMENTARIOS DE JIRA";
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            cabecera.Controls.Add(lblTitulo);
            Controls.Add(cabecera);
            CancelButton = cerrar;
            ResumeLayout(false);

        }
    }
}
