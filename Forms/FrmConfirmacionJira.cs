using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    /// <summary>Confirmación Jira con controles editables en el diseñador de Visual Studio.</summary>
    public partial class FrmConfirmacionJira : Form
    {
        public FrmConfirmacionJira()
        {
            InitializeComponent();
            Icon = IconosAplicacion.ConfirmacionJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnCancelar);
            JiraModernUI.EstilizarBoton(btnConfirmar, "success");
        }

        public FrmConfirmacionJira(string titulo, string pregunta, bool peligro) : this()
        {
            Text = titulo;
            lblPregunta.Text = pregunta;
            JiraModernUI.EstilizarBoton(btnConfirmar, peligro ? "danger" : "success");
        }
    }
}
