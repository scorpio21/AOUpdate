using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmMensajeCommit
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMensaje;
        private Button btnGenerarMensaje;
        private Panel panelMensaje;
        private TextBoxMensajeCommit txtMensaje;
        private Label lblArchivos;
        private CheckedListBox listaArchivos;
        private Label lblIncidencia;
        private TextBox txtIncidencia;
        private CheckBox chkCerrarIncidencia;
        private Button btnConsultarIssue;
        private Button btnListarIssues;
        private Button btnDetallesIssue;
        private Button btnAbrirIssue;
        private Label lblEstadoIssue;
        private Label lblTokenIssue;
        private TextBox txtTokenIssue;
        private Button btnVerTokenIssue;
        private Button btnCopiarTokenIssue;
        private FlowLayoutPanel panelTokenIssue;
        private Label lblJira;
        private TextBox txtJira;
        private Button btnConsultarJira;
        private FlowLayoutPanel panelJira;
        private Label lblNotaIncidencia;
        private FlowLayoutPanel panelIncidencia;
        private Button btnSubir;
        private Button btnCancelar;
        private TableLayoutPanel tabla;
        private FlowLayoutPanel botones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMensaje = new Label();
            btnGenerarMensaje = new Button();
            panelMensaje = new Panel();
            txtMensaje = new TextBoxMensajeCommit();
            lblArchivos = new Label();
            listaArchivos = new CheckedListBox();
            lblIncidencia = new Label();
            txtIncidencia = new TextBox();
            chkCerrarIncidencia = new CheckBox();
            btnConsultarIssue = new Button(); btnConsultarIssue.Name = "btnConsultarIssue";
            btnListarIssues = new Button(); btnListarIssues.Name = "btnListarIssues";
            btnDetallesIssue = new Button();
            btnAbrirIssue = new Button();
            lblEstadoIssue = new Label();
            lblTokenIssue = new Label();
            txtTokenIssue = new TextBox();
            btnVerTokenIssue = new Button();
            btnCopiarTokenIssue = new Button();
            panelTokenIssue = new FlowLayoutPanel();
            lblJira = new Label();
            txtJira = new TextBox();
            btnConsultarJira = new Button();
            panelJira = new FlowLayoutPanel();
            lblNotaIncidencia = new Label();
            panelIncidencia = new FlowLayoutPanel();
            btnSubir = new Button();
            btnCancelar = new Button();
            tabla = new TableLayoutPanel();
            botones = new FlowLayoutPanel();
            panelMensaje.SuspendLayout();
            tabla.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            //
            // lblMensaje
            //
            lblMensaje.AutoSize = false;
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Text = "Mensaje del commit (Enter: nueva línea; Ctrl+Enter: confirmar subida):";
            lblMensaje.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnGenerarMensaje: borrador sin IA a partir de los archivos marcados y git diff
            //
            btnGenerarMensaje.Dock = DockStyle.Right;
            btnGenerarMensaje.Name = "btnGenerarMensaje";
            btnGenerarMensaje.Size = new Size(100, 28);
            btnGenerarMensaje.Text = "Generar";
            btnGenerarMensaje.Click += btnGenerarMensaje_Click;
            //
            // panelMensaje
            //
            panelMensaje.Dock = DockStyle.Fill;
            panelMensaje.Margin = new Padding(0);
            panelMensaje.Name = "panelMensaje";
            panelMensaje.Controls.Add(lblMensaje);
            panelMensaje.Controls.Add(btnGenerarMensaje);
            //
            // txtMensaje
            //
            txtMensaje.Multiline = true;
            txtMensaje.AcceptsReturn = true;
            txtMensaje.ScrollBars = ScrollBars.Vertical;
            txtMensaje.Dock = DockStyle.Fill;
            txtMensaje.Name = "txtMensaje";
            //
            // lblArchivos
            //
            lblArchivos.AutoSize = true;
            lblArchivos.Text = "Marca los archivos del commit (se desprepararán los demás):";
            lblArchivos.Anchor = AnchorStyles.Left;
            //
            // listaArchivos
            //
            listaArchivos.CheckOnClick = true;
            listaArchivos.HorizontalScrollbar = true;
            listaArchivos.Dock = DockStyle.Fill;
            listaArchivos.Name = "listaArchivos";
            listaArchivos.IntegralHeight = false;
            //
            // Incidencia de GitHub (opcional)
            //
            lblIncidencia.Text = "Issue GitHub (opcional):";
            lblIncidencia.AutoSize = true;
            lblIncidencia.Margin = new Padding(0, 6, 6, 0);
            txtIncidencia.Width = 78;
            txtIncidencia.PlaceholderText = "#29";
            chkCerrarIncidencia.Text = "Solicitar cierre al hacer push";
            chkCerrarIncidencia.AutoSize = true;
            chkCerrarIncidencia.Margin = new Padding(12, 4, 0, 0);
            lblEstadoIssue.AutoSize = false;
            lblEstadoIssue.Dock = DockStyle.Fill;
            lblEstadoIssue.AutoEllipsis = true;
            lblEstadoIssue.Text = "Introduce una issue y pulsa Consultar.";
            lblTokenIssue.Text = "Token GitHub (opcional):";
            lblTokenIssue.AutoSize = true;
            lblTokenIssue.Margin = new Padding(0, 6, 6, 0);
            txtTokenIssue.Width = 205;
            txtTokenIssue.Margin = new Padding(3, 4, 2, 0);
            txtTokenIssue.Name = "txtTokenIssue";
            txtTokenIssue.UseSystemPasswordChar = true;
            txtTokenIssue.PlaceholderText = "Temporal o cargado de Revisiones (DPAPI)";
            panelTokenIssue.Dock = DockStyle.Fill;
            panelTokenIssue.WrapContents = false;
            panelTokenIssue.AutoScroll = false;
            panelTokenIssue.Controls.Add(lblTokenIssue);
            panelTokenIssue.Controls.Add(txtTokenIssue);
            // Mostrar/ocultar y copiar token: controles editables en diseñador
            btnVerTokenIssue.Name = "btnVerTokenIssue";
            btnVerTokenIssue.Size = new Size(34, 28);
            btnVerTokenIssue.Margin = new Padding(1, 2, 2, 0);
            btnVerTokenIssue.Text = "";
            btnVerTokenIssue.ImageAlign = ContentAlignment.MiddleCenter;
            btnVerTokenIssue.AccessibleName = "Mostrar token";
            btnVerTokenIssue.Click += btnVerTokenIssue_Click;
            panelTokenIssue.Controls.Add(btnVerTokenIssue);
            btnCopiarTokenIssue.Name = "btnCopiarTokenIssue";
            btnCopiarTokenIssue.Text = "Copiar";
            btnCopiarTokenIssue.Size = new Size(53, 28);
            btnCopiarTokenIssue.Margin = new Padding(1, 2, 2, 0);
            btnCopiarTokenIssue.Click += btnCopiarTokenIssue_Click;
            panelTokenIssue.Controls.Add(btnCopiarTokenIssue);
            btnDetallesIssue.Name = "btnDetallesIssue";
            btnDetallesIssue.Text = "Detalles";
            btnDetallesIssue.Size = new Size(80, 26);
            btnDetallesIssue.Margin = new Padding(8, 1, 0, 0);
            btnDetallesIssue.Enabled = false;
            btnAbrirIssue.Name = "btnAbrirIssue";
            btnAbrirIssue.Text = "Abrir GitHub";
            btnAbrirIssue.Size = new Size(105, 26);
            btnAbrirIssue.Margin = new Padding(6, 1, 0, 0);
            btnAbrirIssue.Enabled = false;
            panelTokenIssue.Controls.Add(btnDetallesIssue);
            panelTokenIssue.Controls.Add(btnAbrirIssue);
            lblEstadoIssue.TextAlign = ContentAlignment.MiddleLeft;
            btnConsultarIssue.Text = "Consultar";
            btnConsultarIssue.Size = new Size(82, 26);
            btnConsultarIssue.Margin = new Padding(8, 1, 0, 0);
            btnListarIssues.Text = "Ver abiertas";
            btnListarIssues.Size = new Size(97, 26);
            btnListarIssues.Margin = new Padding(5, 1, 0, 0);
            // Jira: vinculación por clave, sin API ni cierre automático.
            lblJira.Text = "Jira (opcional):";
            lblJira.AutoSize = true;
            lblJira.Margin = new Padding(0, 6, 8, 0);
            txtJira.Width = 135;
            txtJira.Name = "txtJira";
            txtJira.PlaceholderText = "PROY-123";
            txtJira.MaxLength = 32;
            panelJira.Dock = DockStyle.Fill;
            panelJira.Controls.Add(lblJira);
            panelJira.Controls.Add(txtJira);
            btnConsultarJira.Name = "btnConsultarJira";
            btnConsultarJira.Text = "Consultar Jira";
            btnConsultarJira.Size = new Size(104, 26);
            btnConsultarJira.Margin = new Padding(8, 1, 0, 0);
            panelJira.Controls.Add(btnConsultarJira);
            lblNotaIncidencia.AutoSize = true;
            lblNotaIncidencia.Text = "GitHub cierra la issue al integrar el commit en la rama predeterminada.";
            lblNotaIncidencia.Anchor = AnchorStyles.Left;
            panelIncidencia.Dock = DockStyle.Fill;
            panelIncidencia.Controls.Add(lblIncidencia);
            panelIncidencia.Controls.Add(txtIncidencia);
            panelIncidencia.Controls.Add(btnConsultarIssue);
            panelIncidencia.Controls.Add(btnListarIssues);
            panelIncidencia.Controls.Add(chkCerrarIncidencia);
            //
            // btnSubir
            //
            btnSubir.Text = "Subir";
            btnSubir.Name = "btnSubir";
            btnSubir.DialogResult = DialogResult.None;
            btnSubir.Size = new Size(88, 31);
            //
            // btnCancelar
            //
            btnCancelar.Text = "Cancelar";
            btnCancelar.Name = "btnCancelar";
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Size = new Size(88, 31);
            //
            // botones
            //
            botones.AutoSize = true;
            botones.Dock = DockStyle.Fill;
            botones.FlowDirection = FlowDirection.RightToLeft;
            botones.Controls.Add(btnCancelar);
            botones.Controls.Add(btnSubir);
            //
            // tabla
            //
            tabla.ColumnCount = 1;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.Dock = DockStyle.Fill;
            tabla.Padding = new Padding(12);
            tabla.RowCount = 10;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tabla.Controls.Add(panelMensaje, 0, 0);
            tabla.Controls.Add(txtMensaje, 0, 1);
            tabla.Controls.Add(lblArchivos, 0, 2);
            tabla.Controls.Add(listaArchivos, 0, 3);
            tabla.Controls.Add(panelIncidencia, 0, 4);
            tabla.Controls.Add(panelTokenIssue, 0, 5);
            tabla.Controls.Add(lblEstadoIssue, 0, 6);
            tabla.Controls.Add(panelJira, 0, 7);
            tabla.Controls.Add(lblNotaIncidencia, 0, 8);
            tabla.Controls.Add(botones, 0, 9);
            //
            // FrmMensajeCommit
            //
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 596);
            Controls.Add(tabla);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMensajeCommit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Subir cambios";
            panelMensaje.ResumeLayout(false);
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
