using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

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
            config.Repositorios = new System.Collections.Generic.List<string>(configActual.Repositorios ?? new());
            config.RamaPorDefecto = configActual.RamaPorDefecto;
            config.ModoOscuro = configActual.ModoOscuro;
            config.IconosModernos = configActual.IconosModernos;
            config.LogsEnTiempoReal = configActual.LogsEnTiempoReal;
            config.AutoScroll = configActual.AutoScroll;
            config.ConfirmarDestructivos = configActual.ConfirmarDestructivos;
            config.Tema = configActual.Tema;

            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            CargarValores();
            AplicarTema(chkModoOscuro.Checked);
            chkModoOscuro.CheckedChanged += ChkModoOscuro_CheckedChanged;
            RefrescarEstadoContexto();
        }

        // Estilos en tiempo de ejecución; todos los controles y su disposición
        // permanecen definidos por el diseñador en FrmConfiguracion.Designer.cs.
        private void ChkModoOscuro_CheckedChanged(object sender, EventArgs e)
        {
            AplicarTema(chkModoOscuro.Checked);
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 30) : Color.FromArgb(246, 248, 251);
            Color panel = oscuro ? Color.FromArgb(40, 40, 40) : Color.White;
            Color texto = oscuro ? Color.FromArgb(242, 245, 249) : Color.FromArgb(29, 55, 86);
            Color secundario = oscuro ? Color.FromArgb(171, 182, 197) : Color.FromArgb(94, 105, 120);
            Color borde = oscuro ? Color.FromArgb(85, 90, 100) : Color.FromArgb(208, 216, 226);

            BackColor = fondo;
            ForeColor = texto;
            lblIntro.BackColor = fondo;
            lblIntro.ForeColor = secundario;

            foreach (GroupBox grupo in new[] { grpRepositorio, grpApariencia, grpRegistro, grpSeguridad, grpExplorador })
            {
                grupo.BackColor = fondo;
                grupo.ForeColor = texto;
            }

            foreach (Label etiqueta in new[] { lblRuta, lblRama })
            {
                etiqueta.BackColor = fondo;
                etiqueta.ForeColor = texto;
            }
            lblExplorador.BackColor = fondo;
            lblExplorador.ForeColor = secundario;
            foreach (Button b in new[] { btnActivarContexto, btnDesactivarContexto })
            {
                b.UseVisualStyleBackColor = false;
                b.BackColor = panel;
                b.ForeColor = texto;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = borde;
            }
            lblNotaSeguridad.BackColor = fondo;
            lblNotaSeguridad.ForeColor = secundario;

            foreach (CheckBox opcion in new[] { chkModoOscuro, chkIconosModernos,
                                                  chkLogsEnTiempoReal, chkAutoScroll,
                                                  chkConfirmarDestructivos })
            {
                opcion.BackColor = fondo;
                opcion.ForeColor = texto;
            }

            txtRutaRepo.BackColor = panel;
            txtRutaRepo.ForeColor = texto;
            cmbRamaPorDefecto.BackColor = panel;
            cmbRamaPorDefecto.ForeColor = texto;

            btnExaminar.UseVisualStyleBackColor = false;
            btnExaminar.BackColor = panel;
            btnExaminar.ForeColor = texto;
            btnExaminar.FlatStyle = FlatStyle.Flat;
            btnExaminar.FlatAppearance.BorderColor = borde;

            panelFooter.BackColor = oscuro ? Color.FromArgb(36, 36, 36) : Color.FromArgb(237, 241, 246);
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.BackColor = oscuro ? Color.FromArgb(41, 100, 169) : Color.FromArgb(48, 116, 189);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderColor = btnGuardar.BackColor;

            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.BackColor = panel;
            btnCancelar.ForeColor = texto;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderColor = borde;
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }

        private void RefrescarEstadoContexto()
        {
            try
            {
                bool activo = WindowsContextMenuService.EstaActivado();
                lblExplorador.Text = activo ? "Menú contextual: activado para este usuario" :
                    "Menú contextual: desactivado";
                btnActivarContexto.Enabled = !activo;
                btnDesactivarContexto.Enabled = activo;
            }
            catch (Exception ex)
            {
                lblExplorador.Text = "No se pudo consultar el menú contextual";
                btnActivarContexto.Enabled = btnDesactivarContexto.Enabled = false;
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void BtnActivarContexto_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this,
                "Añadir 'Abrir con AOUpdate' al menú contextual de las carpetas de Windows para este usuario?",
                "Integración con Windows", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                WindowsContextMenuService.Activar(Application.ExecutablePath);
                MessageBox.Show(this, "Integración activada. En Windows 11 puede aparecer en 'Mostrar más opciones'.",
                    "AOUpdate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo activar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefrescarEstadoContexto();
        }

        private void BtnDesactivarContexto_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "¿Quitar 'Abrir con AOUpdate' del menú contextual de Windows?",
                "Integración con Windows", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try { WindowsContextMenuService.Desactivar(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo desactivar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefrescarEstadoContexto();
        }

        public Configuracion ObtenerConfiguracion() => config;

        private void CargarValores()
        {
            txtRutaRepo.Text = config.RutaRepo ?? "";
            cmbRamaPorDefecto.Text = config.RamaPorDefecto ?? "main";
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
                config.RamaPorDefecto = cmbRamaPorDefecto.Text ?? "main";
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
