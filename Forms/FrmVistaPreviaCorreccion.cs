using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmVistaPreviaCorreccion : Form
    {
        public FrmVistaPreviaCorreccion() { InitializeComponent(); IconosPersonalizadosVentana.Registrar(this); }
        public FrmVistaPreviaCorreccion(string archivo, int linea, CorreccionCodigo.VistaPrevia previa, bool oscuro) : this()
        {
            lblArchivo.Text = linea > 0 ? $"{archivo} · Línea {linea}" : $"{archivo} · Varias líneas";
            txtAntes.Text = RepresentarEspacios(previa.Antes);
            txtDespues.Text = RepresentarEspacios(previa.Despues);
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.WhiteSmoke;
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (var control in new Control[] { layout, lblArchivo, lblAntes, lblDespues, lblAviso, panelBotones })
            { control.BackColor = fondo; control.ForeColor = texto; }
            foreach (var control in new Control[] { txtAntes, txtDespues })
            { control.BackColor = panel; control.ForeColor = texto; }
            foreach (var boton in new[] { btnAplicar, btnCancelar })
            { boton.FlatStyle = FlatStyle.Flat; boton.UseVisualStyleBackColor = false; boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243); boton.ForeColor = texto; }
            TemaControlesOscuro.AplicarBarraTitulo(this, oscuro);
        }
        private static string RepresentarEspacios(string texto) => texto.Replace(" ", "·").Replace("\t", "→") + " [fin de línea]";
    }
}
