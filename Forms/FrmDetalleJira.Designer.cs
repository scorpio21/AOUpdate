using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmDetalleJira
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel raiz;
        private Panel cabecera, tarjeta;
        private Label lblTitulo, lblClaveTitulo, lblClave, lblResumenTitulo, lblDescripcionTitulo, lblEstadoTitulo, lblEstadoValor, lblEstadoConsulta;
        private TextBox txtResumen, txtDescripcion;
        private FlowLayoutPanel acciones;
        private Button btnActualizar, btnEditar, btnGestionar, btnComentarios, btnAdjuntos, btnAbrir, btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            raiz = new TableLayoutPanel();
            cabecera = new Panel(); tarjeta = new Panel();
            lblTitulo = new Label(); lblClaveTitulo = new Label(); lblClave = new Label();
            lblResumenTitulo = new Label(); lblDescripcionTitulo = new Label(); lblEstadoTitulo = new Label(); lblEstadoValor = new Label();
            lblEstadoConsulta = new Label(); txtResumen = new TextBox(); txtDescripcion = new TextBox(); acciones = new FlowLayoutPanel();
            btnActualizar = new Button(); btnEditar = new Button(); btnGestionar = new Button(); btnComentarios = new Button();
            btnAdjuntos = new Button(); btnAbrir = new Button(); btnCerrar = new Button();
            SuspendLayout();
            Name = "FrmDetalleJira";
            Text = "Detalle Jira";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1000, 650);
            MinimumSize = new Size(990, 610);
            ShowInTaskbar = false;
            raiz.Name = "raiz"; raiz.Dock = DockStyle.Fill;
            raiz.Padding = new Padding(14);
            raiz.RowCount = 4; raiz.ColumnCount = 1;
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            cabecera.Name = "cabecera"; cabecera.Dock = DockStyle.Fill; cabecera.Tag = "card";
            lblTitulo.Name = "lblTitulo"; lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Text = "▤  DETALLES DE JIRA";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(18, 0, 0, 0);
            lblTitulo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            cabecera.Controls.Add(lblTitulo);
            raiz.Controls.Add(cabecera, 0, 0);

            tarjeta.Name = "tarjeta"; tarjeta.Dock = DockStyle.Fill; tarjeta.Tag = "card";
            tarjeta.Padding = new Padding(20, 14, 20, 14);
            // Tamaño real de la tarjeta: los controles anclados a la derecha toman de aquí su margen.
            tarjeta.Size = new Size(972, 472);
            lblClaveTitulo.Name = "lblClaveTitulo"; lblClaveTitulo.Text = "INCIDENCIA";
            lblClaveTitulo.Location = new Point(22, 17); lblClaveTitulo.Size = new Size(140, 23);
            lblClave.Name = "lblClave"; lblClave.Text = "AO-1"; lblClave.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblClave.Location = new Point(22, 43); lblClave.Size = new Size(280, 27);
            lblResumenTitulo.Name = "lblResumenTitulo"; lblResumenTitulo.Text = "RESUMEN";
            lblResumenTitulo.Location = new Point(22, 83); lblResumenTitulo.Size = new Size(140, 22);
            txtResumen.Name = "txtResumen"; txtResumen.Location = new Point(22, 109);
            txtResumen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtResumen.Size = new Size(928, 55); txtResumen.Multiline = true; txtResumen.ReadOnly = true;
            txtResumen.ScrollBars = ScrollBars.Vertical;
            lblDescripcionTitulo.Name = "lblDescripcionTitulo"; lblDescripcionTitulo.Text = "DESCRIPCIÓN";
            lblDescripcionTitulo.Location = new Point(22, 178); lblDescripcionTitulo.Size = new Size(180, 22);
            txtDescripcion.Name = "txtDescripcion"; txtDescripcion.Location = new Point(22, 204);
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Size = new Size(928, 137); txtDescripcion.Multiline = true;
            txtDescripcion.ReadOnly = true; txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Text = "Cargando descripción...";
            lblEstadoTitulo.Name = "lblEstadoTitulo"; lblEstadoTitulo.Text = "ESTADO";
            lblEstadoTitulo.Location = new Point(22, 358); lblEstadoTitulo.Size = new Size(140, 22);
            lblEstadoValor.Name = "lblEstadoValor"; lblEstadoValor.Text = "Sin consultar";
            lblEstadoValor.Location = new Point(22, 383); lblEstadoValor.Size = new Size(300, 27);
            tarjeta.Controls.AddRange(new Control[] { lblClaveTitulo, lblClave, lblResumenTitulo,
                txtResumen, lblDescripcionTitulo, txtDescripcion, lblEstadoTitulo, lblEstadoValor });
            raiz.Controls.Add(tarjeta, 0, 1);

            acciones.Name = "acciones"; acciones.Dock = DockStyle.Fill;
            acciones.FlowDirection = FlowDirection.LeftToRight;
            acciones.WrapContents = false;
            btnActualizar.Name = "btnActualizar"; btnActualizar.Text = "Actualizar"; btnActualizar.Width = 120;
            btnEditar.Name = "btnEditar"; btnEditar.Text = "Editar"; btnEditar.Width = 110;
            btnEditar.Enabled = false;
            btnGestionar.Name = "btnGestionar"; btnGestionar.Text = "Gestionar"; btnGestionar.Width = 120;
            btnGestionar.Enabled = false;
            btnComentarios.Name = "btnComentarios"; btnComentarios.Text = "Comentarios"; btnComentarios.Width = 125;
            btnComentarios.Enabled = false;
            btnAdjuntos.Name = "btnAdjuntos"; btnAdjuntos.Text = "Adjuntos"; btnAdjuntos.Width = 110;
            btnAdjuntos.Enabled = false;
            btnAbrir.Name = "btnAbrir"; btnAbrir.Text = "Abrir en Jira"; btnAbrir.Width = 125;
            btnAbrir.Enabled = false;
            btnCerrar.Name = "btnCerrar"; btnCerrar.Text = "Cerrar"; btnCerrar.Width = 100;
            btnCerrar.DialogResult = DialogResult.Cancel;
            acciones.Controls.AddRange(new Control[] { btnActualizar, btnEditar, btnGestionar, btnComentarios,
                btnAdjuntos, btnAbrir, btnCerrar });
            raiz.Controls.Add(acciones, 0, 2);
            lblEstadoConsulta.Name = "lblEstadoConsulta"; lblEstadoConsulta.Text = "Preparado para consultar.";
            lblEstadoConsulta.Dock = DockStyle.Fill; lblEstadoConsulta.Padding = new Padding(6, 0, 0, 0);
            lblEstadoConsulta.TextAlign = ContentAlignment.MiddleLeft;
            lblEstadoConsulta.Tag = "muted";
            raiz.Controls.Add(lblEstadoConsulta, 0, 3);
            Controls.Add(raiz);
            CancelButton = btnCerrar;
            ResumeLayout(false);
        }
    }
}
