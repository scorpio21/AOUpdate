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

        public FrmAOgodot()
        {
            InitializeComponent();
            CargarConfig();
            InicializarIconos();
            AplicarConfiguracion();
        }
    }
}
