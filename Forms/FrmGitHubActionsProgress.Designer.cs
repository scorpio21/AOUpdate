using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate;
partial class FrmGitHubActionsProgress
{
    private Label lblRepo, lblEstadoProgreso, lblContadores, lblPorcentaje;
    private ProgressBar barraProgreso;
    private Button btnCancelar;
    private void InitializeComponent()
    {
        SuspendLayout();
        lblRepo = new Label();
        lblRepo.Name = "lblRepo";
        lblRepo.Location = new Point(16, 16);
        lblRepo.Size = new Size(528, 25);
        lblRepo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblRepo.Text = "Repositorio";
        lblRepo.AutoEllipsis = true;
        lblEstadoProgreso = new Label();
        lblEstadoProgreso.Name = "lblEstadoProgreso";
        lblEstadoProgreso.Location = new Point(16, 52);
        lblEstadoProgreso.Size = new Size(528, 40);
        lblEstadoProgreso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblEstadoProgreso.Text = "Preparando…";
        barraProgreso = new ProgressBar();
        barraProgreso.Name = "barraProgreso";
        barraProgreso.Location = new Point(16, 100);
        barraProgreso.Size = new Size(462, 24);
        barraProgreso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPorcentaje = new Label();
        lblPorcentaje.Name = "lblPorcentaje";
        lblPorcentaje.Location = new Point(484, 100);
        lblPorcentaje.Size = new Size(60, 24);
        lblPorcentaje.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPorcentaje.TextAlign = ContentAlignment.MiddleRight;
        lblPorcentaje.Text = "0 %";
        lblContadores = new Label();
        lblContadores.Name = "lblContadores";
        lblContadores.Location = new Point(16, 140);
        lblContadores.Size = new Size(528, 26);
        lblContadores.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblContadores.Text = "Aceptadas: 0 | Otras: 0 | Pendientes: 0";
        btnCancelar = new Button();
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Location = new Point(414, 180);
        btnCancelar.Size = new Size(130, 34);
        btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancelar.Text = "Cancelar";
        Controls.Add(lblRepo);
        Controls.Add(lblEstadoProgreso);
        Controls.Add(barraProgreso);
        Controls.Add(lblPorcentaje);
        Controls.Add(lblContadores);
        Controls.Add(btnCancelar);
        ClientSize = new Size(560, 230);
        MinimumSize = new Size(480, 269);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        Text = "Mantenimiento de GitHub Actions";
        ResumeLayout(false);
    }
}
