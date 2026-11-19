using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmMensajeCommit
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMensaje;
        private TextBox txtMensaje;
        private Label lblArchivos;
        private CheckedListBox listaArchivos;
        private Label lblIncidencia;
        private TextBox txtIncidencia;
        private CheckBox chkCerrarIncidencia;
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
            txtMensaje = new TextBox();
            lblArchivos = new Label();
            listaArchivos = new CheckedListBox();
            lblIncidencia = new Label();
            txtIncidencia = new TextBox();
            chkCerrarIncidencia = new CheckBox();
            lblNotaIncidencia = new Label();
            panelIncidencia = new FlowLayoutPanel();
            btnSubir = new Button();
            btnCancelar = new Button();
            tabla = new TableLayoutPanel();
            botones = new FlowLayoutPanel();
            tabla.SuspendLayout();
            botones.SuspendLayout();
            SuspendLayout();
            //
            // lblMensaje
            //
            lblMensaje.AutoSize = true;
            lblMensaje.Text = "Mensaje del commit:";
            lblMensaje.Anchor = AnchorStyles.Left;
            //
            // txtMensaje
            //
            txtMensaje.Multiline = true;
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
            lblNotaIncidencia.AutoSize = true;
            lblNotaIncidencia.Text = "GitHub cierra la issue al integrar el commit en la rama predeterminada.";
            lblNotaIncidencia.Anchor = AnchorStyles.Left;
            panelIncidencia.Dock = DockStyle.Fill;
            panelIncidencia.Controls.Add(lblIncidencia);
            panelIncidencia.Controls.Add(txtIncidencia);
            panelIncidencia.Controls.Add(chkCerrarIncidencia);
            //
            // btnSubir
            //
            btnSubir.Text = "Subir";
            btnSubir.Name = "btnSubir";
            btnSubir.DialogResult = DialogResult.OK;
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
            tabla.RowCount = 7;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tabla.Controls.Add(lblMensaje, 0, 0);
            tabla.Controls.Add(txtMensaje, 0, 1);
            tabla.Controls.Add(lblArchivos, 0, 2);
            tabla.Controls.Add(listaArchivos, 0, 3);
            tabla.Controls.Add(panelIncidencia, 0, 4);
            tabla.Controls.Add(lblNotaIncidencia, 0, 5);
            tabla.Controls.Add(botones, 0, 6);
            //
            // FrmMensajeCommit
            //
            AcceptButton = btnSubir;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 490);
            Controls.Add(tabla);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMensajeCommit";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Subir cambios";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            botones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
