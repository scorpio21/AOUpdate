using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmIssueComentarios
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer panelHistorial;
        private FlowLayoutPanel pie;
        private GroupBox panelNuevo;
        private ListBox historial;
        private TextBox detalle, nuevo;
        private Label estado;
        private Button actualizar, publicar, editar, eliminar, cancelarEdicion, cerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHistorial = new SplitContainer(); pie = new FlowLayoutPanel(); panelNuevo = new GroupBox();
            historial = new ListBox(); detalle = new TextBox(); nuevo = new TextBox(); estado = new Label();
            actualizar = new Button(); publicar = new Button(); editar = new Button(); eliminar = new Button();
            cancelarEdicion = new Button(); cerrar = new Button();
            SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)panelHistorial).BeginInit();
            panelHistorial.Panel1.SuspendLayout(); panelHistorial.Panel2.SuspendLayout(); panelHistorial.SuspendLayout();
            pie.SuspendLayout(); panelNuevo.SuspendLayout();
            panelHistorial.Name = "panelHistorial"; panelHistorial.Dock = DockStyle.Fill;
            panelHistorial.Orientation = Orientation.Horizontal; panelHistorial.SplitterDistance = 225;
            historial.Name = "historial"; historial.Dock = DockStyle.Fill; historial.IntegralHeight = false;
            detalle.Name = "detalle"; detalle.Dock = DockStyle.Fill; detalle.Multiline = true;
            detalle.ReadOnly = true; detalle.ScrollBars = ScrollBars.Vertical;
            nuevo.Name = "nuevo"; nuevo.Dock = DockStyle.Fill; nuevo.Multiline = true;
            nuevo.ScrollBars = ScrollBars.Vertical; nuevo.MaxLength = 60000;
            panelHistorial.Panel1.Controls.Add(historial);
            panelHistorial.Panel2.Controls.Add(detalle);
            panelNuevo.Name = "panelNuevo"; panelNuevo.Text = "Nuevo comentario";
            panelNuevo.Dock = DockStyle.Bottom; panelNuevo.Height = 160;
            panelNuevo.Controls.Add(nuevo);
            pie.Name = "pie"; pie.Dock = DockStyle.Bottom; pie.Height = 43;
            pie.FlowDirection = FlowDirection.RightToLeft; pie.WrapContents = false; pie.AutoScroll = true;
            cerrar.Name = "cerrar"; cerrar.Text = "Cerrar"; cerrar.AutoSize = true; cerrar.DialogResult = DialogResult.Cancel;
            actualizar.Name = "actualizar"; actualizar.Text = "Actualizar"; actualizar.AutoSize = true;
            publicar.Name = "publicar"; publicar.Text = "Publicar"; publicar.AutoSize = true;
            editar.Name = "editar"; editar.Text = "Editar"; editar.AutoSize = true;
            eliminar.Name = "eliminar"; eliminar.Text = "Eliminar"; eliminar.AutoSize = true;
            cancelarEdicion.Name = "cancelarEdicion"; cancelarEdicion.Text = "Cancelar edición"; cancelarEdicion.AutoSize = true;
            estado.Name = "estado"; estado.AutoSize = true; estado.Text = "Sin consultar";
            pie.Controls.Add(cerrar); pie.Controls.Add(publicar); pie.Controls.Add(cancelarEdicion);
            pie.Controls.Add(eliminar); pie.Controls.Add(editar); pie.Controls.Add(actualizar); pie.Controls.Add(estado);
            ClientSize = new Size(760, 600); MinimumSize = new Size(520, 430);
            Name = "FrmIssueComentarios"; Text = "Comentarios de GitHub";
            Controls.Add(panelHistorial); Controls.Add(panelNuevo); Controls.Add(pie);
            CancelButton = cerrar;
            panelNuevo.ResumeLayout(false); pie.ResumeLayout(false);
            panelHistorial.Panel1.ResumeLayout(false); panelHistorial.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)panelHistorial).EndInit(); panelHistorial.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
