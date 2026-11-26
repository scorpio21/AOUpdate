using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmSelectorRama
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tabla;
        private FlowLayoutPanel barraBotones;
        private Label lblTitulo;
        private Label lblDetalle;
        private ComboBox cmbRamas;
        private Button btnAceptar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSelectorRama));
            tabla = new TableLayoutPanel();
            barraBotones = new FlowLayoutPanel();
            lblTitulo = new Label();
            lblDetalle = new Label();
            cmbRamas = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            tabla.SuspendLayout();
            barraBotones.SuspendLayout();
            SuspendLayout();
            // tabla
            tabla.ColumnCount = 1;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.RowCount = 4;
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabla.Dock = DockStyle.Fill;
            tabla.Padding = new Padding(14);
            tabla.Controls.Add(lblTitulo, 0, 0);
            tabla.Controls.Add(cmbRamas, 0, 1);
            tabla.Controls.Add(lblDetalle, 0, 2);
            tabla.Controls.Add(barraBotones, 0, 3);
            // lblTitulo
            lblTitulo.Text = "Rama de destino:";
            lblTitulo.AutoSize = true;
            lblTitulo.Anchor = AnchorStyles.Left;
            // cmbRamas
            cmbRamas.Name = "cmbRamas";
            cmbRamas.Dock = DockStyle.Top;
            cmbRamas.DropDownStyle = ComboBoxStyle.DropDown;
            cmbRamas.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbRamas.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbRamas.TabIndex = 0;
            // lblDetalle
            lblDetalle.Name = "lblDetalle";
            lblDetalle.AutoSize = false;
            lblDetalle.Dock = DockStyle.Fill;
            lblDetalle.Text = "Escribe el nombre de una rama o selecciónala de la lista.";
            // barraBotones
            barraBotones.Dock = DockStyle.Fill;
            barraBotones.FlowDirection = FlowDirection.RightToLeft;
            barraBotones.WrapContents = false;
            barraBotones.Controls.Add(btnCancelar);
            barraBotones.Controls.Add(btnAceptar);
            // btnAceptar
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(105, 32);
            btnAceptar.Text = "Continuar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // btnCancelar
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(105, 32);
            btnCancelar.Text = "Cancelar";
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.UseVisualStyleBackColor = true;
            // FrmSelectorRama
            AcceptButton = btnAceptar;
            CancelButton = btnCancelar;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(485, 205);
            Controls.Add(tabla);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSelectorRama";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cambiar o crear rama";
            tabla.ResumeLayout(false);
            tabla.PerformLayout();
            barraBotones.ResumeLayout(false);
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
