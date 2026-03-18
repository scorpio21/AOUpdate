using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        
        private string repoPath;
        private ImageList iconosModernos;
        private Configuracion config;
        private int animStep = 0;
        private static string Version =>
            string.IsNullOrWhiteSpace(Application.ProductVersion)
                ? "1.0.0"
                : Application.ProductVersion.Split('+')[0];
        public FrmAOgodot()
        {
            InitializeComponent();
            this.Text += $" - v{Version}";
            CargarConfig();
            InicializarIconos();
            AplicarConfiguracion();
        }
    }
}
