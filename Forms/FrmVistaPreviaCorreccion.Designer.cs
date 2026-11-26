using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmVistaPreviaCorreccion
    {
        private TableLayoutPanel layout;
        private Label lblArchivo, lblAntes, lblDespues, lblAviso;
        private TextBox txtAntes, txtDespues;
        private FlowLayoutPanel panelBotones;
        private Button btnAplicar, btnCancelar;
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVistaPreviaCorreccion));
            layout = new TableLayoutPanel();
            lblArchivo = new Label(); lblAntes = new Label(); lblDespues = new Label(); lblAviso = new Label();
            txtAntes = new TextBox(); txtDespues = new TextBox();
            panelBotones = new FlowLayoutPanel(); btnAplicar = new Button(); btnAplicar.Name = "btnAplicar"; btnCancelar = new Button(); btnCancelar.Name = "btnCancelar";
            SuspendLayout();
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.ColumnCount = 1; layout.RowCount = 7;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            lblArchivo.Dock = DockStyle.Fill; lblArchivo.AutoEllipsis = true;
            lblAntes.Text = "Antes"; lblAntes.Dock = DockStyle.Fill;
            lblDespues.Text = "Después"; lblDespues.Dock = DockStyle.Fill;
            txtAntes.Multiline = true; txtAntes.ReadOnly = true; txtAntes.WordWrap = false; txtAntes.ScrollBars = ScrollBars.Both; txtAntes.Dock = DockStyle.Fill; txtAntes.Font = new Font("Consolas", 10F);
            txtDespues.Multiline = true; txtDespues.ReadOnly = true; txtDespues.WordWrap = false; txtDespues.ScrollBars = ScrollBars.Both; txtDespues.Dock = DockStyle.Fill; txtDespues.Font = new Font("Consolas", 10F);
            lblAviso.Dock = DockStyle.Fill;
            lblAviso.Text = "· = espacio, → = tabulador. Solo se modifican las líneas de la vista previa. Se crea una copia .bak junto al archivo. Revisa el resultado y ejecuta las pruebas del proyecto.";
            panelBotones.Dock = DockStyle.Fill; panelBotones.FlowDirection = FlowDirection.RightToLeft;
            btnCancelar.Text = "Cancelar"; btnCancelar.Size = new Size(105, 32); btnCancelar.DialogResult = DialogResult.Cancel;
            btnAplicar.Text = "Aplicar y guardar copia"; btnAplicar.Size = new Size(190, 32); btnAplicar.DialogResult = DialogResult.OK;
            panelBotones.Controls.Add(btnCancelar); panelBotones.Controls.Add(btnAplicar);
            layout.Controls.Add(lblArchivo, 0, 0); layout.Controls.Add(lblAntes, 0, 1); layout.Controls.Add(txtAntes, 0, 2);
            layout.Controls.Add(lblDespues, 0, 3); layout.Controls.Add(txtDespues, 0, 4); layout.Controls.Add(lblAviso, 0, 5); layout.Controls.Add(panelBotones, 0, 6);
            Controls.Add(layout); CancelButton = btnCancelar; AcceptButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(760, 430); MinimumSize = new Size(620, 360);
            StartPosition = FormStartPosition.CenterParent; Text = "Vista previa de corrección — AOUpdate";
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
