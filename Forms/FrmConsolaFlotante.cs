using System;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    // Sólo alberga controles existentes: la pestaña vuelve a FrmAOgodot al cerrarla.
    public partial class FrmConsolaFlotante : Form
    {
        public FrmConsolaFlotante(bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            BackColor = modoOscuro ? Color.FromArgb(32, 36, 43) : SystemColors.Control;
            ForeColor = modoOscuro ? Color.WhiteSmoke : SystemColors.ControlText;

            // Aplicar los colores también a los controles hijos: el botón no
            // hereda correctamente el contraste del formulario con estilos visuales.
            panelSuperior.BackColor = modoOscuro ? Color.FromArgb(32, 36, 43) : Color.FromArgb(245, 246, 248);
            lblTitulo.ForeColor = modoOscuro ? Color.WhiteSmoke : Color.FromArgb(30, 35, 45);
            btnAcoplar.UseVisualStyleBackColor = false;
            btnAcoplar.BackColor = modoOscuro ? Color.FromArgb(48, 100, 154) : Color.FromArgb(215, 232, 249);
            btnAcoplar.ForeColor = modoOscuro ? Color.White : Color.FromArgb(24, 50, 78);
            btnAcoplar.FlatAppearance.BorderColor = modoOscuro ? Color.FromArgb(97, 151, 205) : Color.FromArgb(139, 174, 209);
            TemaControlesOscuro.AplicarBarraTitulo(this, modoOscuro);
        }

        private void btnAcoplar_Click(object sender, EventArgs e) => Close();
    }
}
