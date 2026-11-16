using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmMensajeCommit : Form
    {
        public string Mensaje => txtMensaje.Text.Trim();

        public FrmMensajeCommit(string archivos)
        {
            InitializeComponent();
            txtArchivos.Text = archivos;
        }
    }
}
