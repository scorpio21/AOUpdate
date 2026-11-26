using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    partial class FrmConsolaFlotante
    {
        private System.ComponentModel.IContainer components = null;
        internal TabControl tabsConsolaFlotante;
        private Panel panelSuperior;
        private Label lblTitulo;
        private Button btnAcoplar;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsolaFlotante));
            tabsConsolaFlotante = new TabControl();
            panelSuperior = new Panel();
            lblTitulo = new Label();
            btnAcoplar = new Button();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            //
            // panelSuperior
            //
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Controls.Add(btnAcoplar);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Size = new Size(780, 48);
            panelSuperior.Padding = new Padding(12, 8, 12, 8);
            panelSuperior.Name = "panelSuperior";
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(14, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Consola Git — ventana independiente";
            //
            // btnAcoplar
            //
            btnAcoplar.Dock = DockStyle.Right;
            btnAcoplar.Size = new Size(115, 32);
            btnAcoplar.Name = "btnAcoplar";
            btnAcoplar.Text = "Acoplar";
            btnAcoplar.FlatStyle = FlatStyle.Flat;
            btnAcoplar.UseVisualStyleBackColor = false;
            btnAcoplar.Click += btnAcoplar_Click;
            //
            // tabsConsolaFlotante
            //
            tabsConsolaFlotante.Dock = DockStyle.Fill;
            tabsConsolaFlotante.Name = "tabsConsolaFlotante";
            tabsConsolaFlotante.TabIndex = 1;
            //
            // FrmConsolaFlotante
            //
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 420);
            MinimumSize = new Size(420, 250);
            Controls.Add(tabsConsolaFlotante);
            Controls.Add(panelSuperior);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmConsolaFlotante";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AOUpdate · Consola Git";
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            ResumeLayout(false);
        }
    }
}
