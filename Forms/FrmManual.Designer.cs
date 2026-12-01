using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate;

partial class FrmManual
{
    private RichTextBox txtManual;
    private Button btnCerrar;

    private void InitializeComponent()
    {
        var recursos = new System.ComponentModel.ComponentResourceManager(typeof(FrmManual));
        txtManual = new RichTextBox();
        btnCerrar = new Button();
        SuspendLayout();
        //
        // txtManual
        //
        txtManual.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtManual.DetectUrls = false;
        txtManual.Font = new Font("Segoe UI", 11F);
        txtManual.Location = new Point(20, 20);
        txtManual.Name = "txtManual";
        txtManual.ReadOnly = true;
        txtManual.ScrollBars = RichTextBoxScrollBars.Vertical;
        txtManual.Size = new Size(800, 570);
        txtManual.TabIndex = 0;
        txtManual.WordWrap = true;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(690, 606);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(130, 34);
        btnCerrar.TabIndex = 1;
        btnCerrar.Text = "Cerrar";
        //
        // FrmManual
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(840, 660);
        Controls.Add(txtManual);
        Controls.Add(btnCerrar);
        Icon = (Icon)recursos.GetObject("$this.Icon");
        MinimumSize = new Size(540, 380);
        Name = "FrmManual";
        StartPosition = FormStartPosition.CenterParent;
        Text = "AOUpdate · Manual de usuario";
        ResumeLayout(false);
    }
}
