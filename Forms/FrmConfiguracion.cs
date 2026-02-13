using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmConfiguracion : Form
    {
        private Configuracion config;
        private TextBox txtRutaRepo;
        private ComboBox cmbRamaPorDefecto;
        private CheckBox chkModoOscuro;
        private CheckBox chkIconosModernos;
        private CheckBox chkLogsEnTiempoReal;
        private CheckBox chkAutoScroll;
        private CheckBox chkConfirmarDestructivos;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnExaminar;
        private Label lblRuta;
        private Label lblRama;

        public FrmConfiguracion(Configuracion configActual)
        {
            config = new Configuracion();
            config.RutaRepo = configActual.RutaRepo;
            config.RamaPorDefecto = configActual.RamaPorDefecto;
            config.ModoOscuro = configActual.ModoOscuro;
            config.IconosModernos = configActual.IconosModernos;
            config.LogsEnTiempoReal = configActual.LogsEnTiempoReal;
            config.AutoScroll = configActual.AutoScroll;
            config.ConfirmarDestructivos = configActual.ConfirmarDestructivos;
            config.Tema = configActual.Tema;

            InitializeComponent();
            CargarValores();
        }

        public Configuracion ObtenerConfiguracion() => config;

        private void CargarValores()
        {
            txtRutaRepo.Text = config.RutaRepo ?? "";
            cmbRamaPorDefecto.SelectedItem = config.RamaPorDefecto ?? "main";
            chkModoOscuro.Checked = config.ModoOscuro;
            chkIconosModernos.Checked = config.IconosModernos;
            chkLogsEnTiempoReal.Checked = config.LogsEnTiempoReal;
            chkAutoScroll.Checked = config.AutoScroll;
            chkConfirmarDestructivos.Checked = config.ConfirmarDestructivos;
        }

        private void BtnExaminar_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Selecciona la carpeta del repositorio Git";
                fbd.ShowNewFolderButton = false;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtRutaRepo.Text = fbd.SelectedPath;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                config.RutaRepo = txtRutaRepo.Text;
                config.RamaPorDefecto = cmbRamaPorDefecto.SelectedItem?.ToString() ?? "main";
                config.ModoOscuro = chkModoOscuro.Checked;
                config.IconosModernos = chkIconosModernos.Checked;
                config.LogsEnTiempoReal = chkLogsEnTiempoReal.Checked;
                config.AutoScroll = chkAutoScroll.Checked;
                config.ConfirmarDestructivos = chkConfirmarDestructivos.Checked;
                config.Tema = chkModoOscuro.Checked ? "oscuro" : "claro";
            }
            base.OnFormClosing(e);
        }
    }
}
