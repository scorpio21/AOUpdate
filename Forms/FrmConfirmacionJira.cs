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
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            IconosPersonalizadosVentana.Registrar(this);
            Icon = IconosAplicacion.ConfirmacionJira;
            JiraModernUI.Aplicar(this);
            JiraModernUI.EstilizarBoton(btnCancelar);
            JiraModernUI.EstilizarBoton(btnConfirmar, "success");
        }

        public FrmConfirmacionJira(string titulo, string pregunta, bool peligro) : this()
        {
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            Text = titulo;
            lblPregunta.Text = pregunta;
            // Mostrar las listas de archivos completas antes de una acción irreversible.
            // Los controles siguen definidos y editables en el archivo Designer.cs.
            int lineas = pregunta.Split('\n').Length;
            if (lineas > 5)
                ClientSize = new Size(ClientSize.Width, System.Math.Min(680, System.Math.Max(185, 84 + lineas * 18)));
            JiraModernUI.EstilizarBoton(btnConfirmar, peligro ? "danger" : "success");
        }
    }
}
