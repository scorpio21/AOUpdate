using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate;
public partial class FrmGitHubActionsPreview : Form
{
    public FrmGitHubActionsPreview() { InitializeComponent(); }
    public FrmGitHubActionsPreview(string plan, bool oscuro, string accion = null) : this()
    {
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        txtPlan.Text = (plan ?? "").ReplaceLineEndings("\r\n");
        txtPlan.Select(0, 0);
        if (!string.IsNullOrEmpty(accion))
        {
            Text = "Confirmar mantenimiento — Acción irreversible";
            btnConfirmar.Text = accion;
            btnConfirmar.Visible = true;
            btnConfirmar.Click += (_, _) => { DialogResult = DialogResult.Yes; Close(); };
            btnCerrar.Text = "Cancelar";
        }
        var ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnCerrar, "Cierra la vista sin iniciar ningún borrado.");
        ayuda.SetToolTip(btnConfirmar, "Autoriza únicamente los objetivos mostrados; la acción es irreversible.");
        ActiveControl = btnCerrar;
        btnCerrar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        CancelButton = btnCerrar;
    }
}
