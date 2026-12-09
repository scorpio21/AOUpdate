using System.Drawing;
using System.Windows.Forms;
namespace AOUpdate;
public partial class FrmGitHubActionsPreview : Form
{
    public FrmGitHubActionsPreview() { InitializeComponent(); }
    public FrmGitHubActionsPreview(string plan, bool oscuro, string accion = null, bool ajustarTexto = false) : this()
    {
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        txtPlan.Text = (plan ?? "").ReplaceLineEndings("\r\n");
        if (ajustarTexto)
        {
            txtPlan.WordWrap = true;
            txtPlan.ScrollBars = ScrollBars.Vertical;
            int ancho = Math.Min(650, Math.Max(400, Screen.FromControl(this).WorkingArea.Width - 100));
            int alto = TextRenderer.MeasureText(txtPlan.Text, txtPlan.Font, new Size(ancho - 64, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            MinimumSize = new Size(420, 180);
            ClientSize = new Size(ancho, Math.Clamp(alto + 108, 180, 400));
        }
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
        AcceptButton = btnCerrar;
        Shown += (_, _) => { txtPlan.Select(0, 0); ActiveControl = btnCerrar; };
    }
}
