using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate;
public partial class FrmGitHubActionsPreview : Form
{
    public FrmGitHubActionsPreview() { InitializeComponent(); }
    public FrmGitHubActionsPreview(string plan, bool oscuro) : this()
    {
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        txtPlan.Text = plan;
        btnCerrar.Click += (_, _) => Close();
        CancelButton = btnCerrar;
    }
}
