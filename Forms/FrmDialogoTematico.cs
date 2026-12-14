using System;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    /// <summary>Diálogo común. La interfaz reside íntegramente en el diseñador.</summary>
    public partial class FrmDialogoTematico : Form
    {
        public FrmDialogoTematico() { InitializeComponent(); }

        internal static DialogResult Mostrar(Form propietario, string mensaje, string titulo = "AOUpdate",
            MessageBoxButtons botones = MessageBoxButtons.OK, MessageBoxIcon icono = MessageBoxIcon.None,
            MessageBoxDefaultButton botonPredeterminado = MessageBoxDefaultButton.Button1)
        {
            // Se conserva el parámetro por compatibilidad con las llamadas migradas.
            // La opción segura prevalece siempre sobre el valor predeterminado antiguo.
            _ = botonPredeterminado;
            using var dialogo = new FrmDialogoTematico();
            // En ejecución los formularios propietarios ya tienen aplicada la paleta activa.
            bool oscuro = !SystemInformation.HighContrast && propietario.BackColor.GetBrightness() < 0.5f;
            dialogo.Configurar(mensaje, titulo, botones, icono, oscuro);
            return dialogo.ShowDialog(propietario);
        }

        private void Configurar(string mensaje, string titulo, MessageBoxButtons botones, MessageBoxIcon icono, bool oscuro)
        {
            Text = titulo;
            var iconoVentana = IconosAplicacion.ConfirmacionJira;
            Icon = iconoVentana;
            Disposed += (_, _) => iconoVentana.Dispose();
            txtMensaje.Text = (mensaje ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
            lblTipo.Text = icono switch
            {
                MessageBoxIcon.Error => "Error",
                MessageBoxIcon.Warning => "Advertencia",
                MessageBoxIcon.Question => "Confirmación",
                _ => "Información"
            };
            btnConfirmar.Text = botones == MessageBoxButtons.OK ? "Aceptar" : "Sí";
            btnConfirmar.DialogResult = botones == MessageBoxButtons.OK ? DialogResult.OK : DialogResult.Yes;
            btnNo.Visible = botones != MessageBoxButtons.OK;
            btnCancelar.Visible = botones == MessageBoxButtons.YesNoCancel;
            // Nunca confirmar una operación por defecto. Escape y X son no afirmativos.
            Button seguro = botones == MessageBoxButtons.OK ? btnConfirmar :
                botones == MessageBoxButtons.YesNo ? btnNo : btnCancelar;
            AcceptButton = seguro;
            CancelButton = seguro;
            FormClosing += (_, _) =>
            {
                if (DialogResult is DialogResult.None or DialogResult.Cancel)
                    DialogResult = botones == MessageBoxButtons.OK ? DialogResult.OK :
                        botones == MessageBoxButtons.YesNo ? DialogResult.No : DialogResult.Cancel;
            };
            IconosPersonalizadosVentana.Registrar(this);
            TemaConfiguracion.Aplicar(this, oscuro);
            TemaControlesOscuro.Aplicar(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            ayuda.SetToolTip(btnConfirmar, "Acepta el mensaje o confirma la operación indicada.", btnConfirmar.Text);
            ayuda.SetToolTip(btnNo, "Responde negativamente a la pregunta.", "No");
            ayuda.SetToolTip(btnCancelar, "Cancela sin confirmar la operación.", "Cancelar");
            Disposed += (_, _) => ayuda.Dispose();
            Shown += (_, _) => { txtMensaje.SelectionStart = 0; txtMensaje.SelectionLength = 0; ActiveControl = seguro; seguro.Focus(); };
        }
    }
}
