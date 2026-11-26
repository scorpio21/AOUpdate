using System;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmErrorGit : Form
    {
        public FrmErrorGit()
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
        }

        public FrmErrorGit(string titulo, string detalle, bool oscuro) : this()
        {
            Text = titulo;
            txtDetalle.Text = detalle;
            BackColor = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            txtDetalle.BackColor = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            txtDetalle.ForeColor = ForeColor;
            foreach (var boton in new[] { btnCopiar, btnCerrar })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                boton.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
                boton.ForeColor = ForeColor;
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            try { Clipboard.SetText(txtDetalle.Text); lblAviso.Text = "Copiado. Revisa si contiene datos privados antes de compartirlo."; }
            catch (System.Runtime.InteropServices.ExternalException) { lblAviso.Text = "No se pudo acceder al portapapeles. Inténtalo de nuevo."; }
        }
    }
}
