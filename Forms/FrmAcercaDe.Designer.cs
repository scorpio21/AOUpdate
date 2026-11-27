using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmAcercaDe
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel layoutPrincipal;
        private TableLayoutPanel cabecera;
        private PictureBox picLogo;
        private TableLayoutPanel textosCabecera;
        private Label lblNombre;
        private Label lblSubtitulo;
        private Label lblVersion;
        private Panel linea;
        private TableLayoutPanel contenido;
        private Label lblSeccion;
        private Label lblDescripcion;
        private Label lblAutor;
        private Label lblTecnologia;
        private FlowLayoutPanel barraBotones;
        private Button btnGitHub;
        private Button btnReleases;
        private Button btnCerrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAcercaDe));
            layoutPrincipal = new TableLayoutPanel();
            cabecera = new TableLayoutPanel();
            picLogo = new PictureBox();
            textosCabecera = new TableLayoutPanel();
            lblNombre = new Label();
            lblSubtitulo = new Label();
            lblVersion = new Label();
            linea = new Panel();
            contenido = new TableLayoutPanel();
            lblSeccion = new Label();
            lblDescripcion = new Label();
            lblAutor = new Label();
            lblTecnologia = new Label();
            barraBotones = new FlowLayoutPanel();
            btnGitHub = new Button();
            btnReleases = new Button();
            btnCerrar = new Button();
            layoutPrincipal.SuspendLayout();
            cabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            textosCabecera.SuspendLayout();
            contenido.SuspendLayout();
            barraBotones.SuspendLayout();
            SuspendLayout();
            // Contenedor principal: todos los controles son editables en el diseñador.
            layoutPrincipal.Name = "layoutPrincipal";
            layoutPrincipal.Dock = DockStyle.Fill;
            layoutPrincipal.Padding = new Padding(24, 22, 24, 18);
            layoutPrincipal.ColumnCount = 1;
            layoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowCount = 4;
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 2F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutPrincipal.Controls.Add(cabecera, 0, 0);
            layoutPrincipal.Controls.Add(linea, 0, 1);
            layoutPrincipal.Controls.Add(contenido, 0, 2);
            layoutPrincipal.Controls.Add(barraBotones, 0, 3);
            // Cabecera
            cabecera.Name = "cabecera";
            cabecera.Dock = DockStyle.Fill;
            cabecera.ColumnCount = 2;
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cabecera.RowCount = 1;
            cabecera.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cabecera.Controls.Add(picLogo, 0, 0);
            cabecera.Controls.Add(textosCabecera, 1, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(80, 80);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.Anchor = AnchorStyles.Left;
            picLogo.Margin = new Padding(0, 6, 16, 6);
            textosCabecera.Name = "textosCabecera";
            textosCabecera.Dock = DockStyle.Fill;
            textosCabecera.RowCount = 3;
            textosCabecera.ColumnCount = 1;
            textosCabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            textosCabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            textosCabecera.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            textosCabecera.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            textosCabecera.Controls.Add(lblNombre, 0, 0);
            textosCabecera.Controls.Add(lblSubtitulo, 0, 1);
            textosCabecera.Controls.Add(lblVersion, 0, 2);
            lblNombre.Name = "lblNombre";
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblNombre.Text = "AOUpdate";
            lblNombre.TextAlign = ContentAlignment.BottomLeft;
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Dock = DockStyle.Fill;
            lblSubtitulo.Font = new Font("Segoe UI", 11F);
            lblSubtitulo.Text = "Gestor visual de Git para Windows";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblVersion.Name = "lblVersion";
            lblVersion.Dock = DockStyle.Fill;
            lblVersion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVersion.Text = "Versión 1.0.7";
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;
            linea.Name = "linea";
            linea.Dock = DockStyle.Fill;
            linea.Margin = new Padding(0);
            // Información
            contenido.Name = "contenido";
            contenido.Dock = DockStyle.Fill;
            contenido.Padding = new Padding(0, 13, 0, 7);
            contenido.ColumnCount = 1;
            contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contenido.RowCount = 4;
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            contenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            contenido.Controls.Add(lblSeccion, 0, 0);
            contenido.Controls.Add(lblDescripcion, 0, 1);
            contenido.Controls.Add(lblAutor, 0, 2);
            contenido.Controls.Add(lblTecnologia, 0, 3);
            lblSeccion.Name = "lblSeccion";
            lblSeccion.Dock = DockStyle.Fill;
            lblSeccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccion.Text = "Una forma sencilla de gestionar Git";
            lblSeccion.TextAlign = ContentAlignment.MiddleLeft;
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Dock = DockStyle.Fill;
            lblDescripcion.Font = new Font("Segoe UI", 10F);
            lblDescripcion.Text = "Gestiona repositorios, ramas, commits, etiquetas, stash y conflictos, con herramientas de historial, estadísticas, plugins y actualizaciones.";
            lblDescripcion.TextAlign = ContentAlignment.TopLeft;
            lblAutor.Name = "lblAutor";
            lblAutor.Dock = DockStyle.Fill;
            lblAutor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAutor.Text = "Desarrollado por scorpio21";
            lblAutor.TextAlign = ContentAlignment.MiddleLeft;
            lblTecnologia.Name = "lblTecnologia";
            lblTecnologia.Dock = DockStyle.Fill;
            lblTecnologia.Font = new Font("Segoe UI", 9F);
            lblTecnologia.Text = "C# · .NET 10 · Windows Forms";
            lblTecnologia.TextAlign = ContentAlignment.MiddleLeft;
            // Botones
            barraBotones.Name = "barraBotones";
            barraBotones.Dock = DockStyle.Fill;
            barraBotones.FlowDirection = FlowDirection.LeftToRight;
            barraBotones.WrapContents = false;
            barraBotones.Padding = new Padding(0, 8, 0, 0);
            barraBotones.Controls.Add(btnGitHub);
            barraBotones.Controls.Add(btnReleases);
            barraBotones.Controls.Add(btnCerrar);
            btnGitHub.Name = "btnGitHub";
            btnGitHub.Text = "Ver en GitHub";
            btnGitHub.Size = new Size(138, 34);
            btnGitHub.Click += btnGitHub_Click;
            btnReleases.Name = "btnReleases";
            btnReleases.Text = "Versiones";
            btnReleases.Size = new Size(120, 34);
            btnReleases.Click += btnReleases_Click;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.Size = new Size(112, 34);
            btnCerrar.Click += btnCerrar_Click;
            // Formulario
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(690, 425);
            MinimumSize = new Size(610, 400);
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = true;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Text = "Acerca de AOUpdate";
            Name = "FrmAcercaDe";
            AcceptButton = btnCerrar;
            CancelButton = btnCerrar;
            Controls.Add(layoutPrincipal);
            barraBotones.ResumeLayout(false);
            contenido.ResumeLayout(false);
            textosCabecera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            cabecera.ResumeLayout(false);
            layoutPrincipal.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
