using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate;
partial class FrmGitHubActionsPreview
{
    private TextBox txtPlan;
    private Button btnCerrar;
    private Button btnConfirmar;
    private void InitializeComponent()
    {
        SuspendLayout();
        txtPlan = new TextBox();
        txtPlan.Name = "txtPlan";
        txtPlan.Location = new Point(16, 16);
        txtPlan.Size = new Size(730, 320);
        txtPlan.Multiline = true;
        txtPlan.ReadOnly = true;
        txtPlan.ScrollBars = ScrollBars.Both;
        txtPlan.WordWrap = false;
        txtPlan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        Controls.Add(txtPlan);
        btnCerrar = new Button();
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Text = "Cerrar";
        btnCerrar.Location = new Point(616, 350);
        btnCerrar.Size = new Size(130, 34);
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        Controls.Add(btnCerrar);
        btnConfirmar = new Button();
        btnConfirmar.Name = "btnConfirmar";
        btnConfirmar.Text = "Borrar";
        btnConfirmar.Location = new Point(414, 350);
        btnConfirmar.Size = new Size(190, 34);
        btnConfirmar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnConfirmar.Visible = false;
        Controls.Add(btnConfirmar);
        ClientSize = new Size(762, 400);
        MinimumSize = new Size(500, 280);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vista previa de limpieza — Solo lectura";
        ResumeLayout(false);
        PerformLayout();
    }
}
