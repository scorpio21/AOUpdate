using System;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmMensajeCommit : Form
    {
        public string Mensaje => txtMensaje.Text.Trim();

        public FrmMensajeCommit(string archivos, bool modoOscuro)
        {
            InitializeComponent();
            txtArchivos.Text = archivos;
            AplicarTema(modoOscuro);
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            Color campo = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
            Color textoCampo = oscuro ? Color.WhiteSmoke : SystemColors.WindowText;

            BackColor = fondo;
            ForeColor = texto;
            tabla.BackColor = fondo;
            botones.BackColor = fondo;
            lblMensaje.BackColor = fondo;
            lblMensaje.ForeColor = texto;
            lblArchivos.BackColor = fondo;
            lblArchivos.ForeColor = texto;

            txtMensaje.BackColor = campo;
            txtMensaje.ForeColor = textoCampo;
            txtArchivos.BackColor = campo;
            txtArchivos.ForeColor = textoCampo;

            foreach (Button boton in new[] { btnSubir, btnCancelar })
            {
                boton.UseVisualStyleBackColor = false;
                boton.FlatStyle = FlatStyle.Flat;
                boton.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
                boton.ForeColor = oscuro ? Color.WhiteSmoke : Color.Black;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(105, 105, 110) : Color.FromArgb(180, 180, 180);
            }
        }
    }
}
