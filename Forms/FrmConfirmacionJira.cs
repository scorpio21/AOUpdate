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

        // Variante GitHub: reutiliza exclusivamente los controles del diseñador existente.
        public FrmConfirmacionJira(string titulo, string pregunta, string accion, bool oscuro)
        {
            InitializeComponent();
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
            Text = titulo;
            lblPregunta.Text = pregunta;
            btnConfirmar.Text = accion;
            Icon = IconosAplicacion.GestionIssues;
            IconosPersonalizadosVentana.Registrar(this);
            btnConfirmar.FlatStyle = btnCancelar.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            IconosBotonesSecundarios.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), nameof(FrmConfirmacionJira));
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnConfirmar, "Autoriza únicamente la operación indicada.", accion);
            ayuda.SetToolTip(btnCancelar, "Cancela sin realizar la operación.", "Cancelar");
            AcceptButton = btnCancelar;
            var medida = TextRenderer.MeasureText(lblPregunta.Text, lblPregunta.Font,
                new Size(System.Math.Max(100, ClientSize.Width - lblPregunta.Padding.Horizontal), 0),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int alto = medida.Height + lblPregunta.Padding.Vertical + pie.Height + 12;
            int limite = System.Math.Max(ClientSize.Height, Screen.FromControl(this).WorkingArea.Height - 100);
            ClientSize = new Size(ClientSize.Width, System.Math.Min(limite, System.Math.Max(ClientSize.Height, alto)));
            Shown += (_, _) => { ActiveControl = btnCancelar; btnCancelar.Focus(); };
        }

        /// <summary>Confirmación temática con propietario explícito y cancelación predeterminada.</summary>
        internal static bool Confirmar(Form propietario, string titulo, string pregunta, string accion, bool oscuro)
        {
            using var dialogo = new FrmConfirmacionJira(titulo, pregunta, accion, oscuro);
            dialogo.StartPosition = FormStartPosition.CenterParent;
            return dialogo.ShowDialog(propietario) == DialogResult.Yes;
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
