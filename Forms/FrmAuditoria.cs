using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAuditoria : Form
    {
        private IReadOnlyList<GitAuditTrail.Entry> entradas = Array.Empty<GitAuditTrail.Entry>();
        private IReadOnlyList<GitAuditTrail.Entry> visibles = Array.Empty<GitAuditTrail.Entry>();

        public FrmAuditoria() : this(false) { }

        public FrmAuditoria(bool oscuro)
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            IconosPersonalizadosVentana.Registrar(this);
            Icon = AOUpdate.Core.IconosAplicacion.AuditoriaGit;
            cboOperacion.Items.Add("Todas");
            foreach (var op in new[] { "fetch", "pull", "push", "commit", "checkout", "switch", "merge", "rebase", "reset", "clean", "stash", "branch", "tag", "add", "rm", "mv", "init", "cherry-pick", "revert" })
                cboOperacion.Items.Add(op);
            cboResultado.Items.AddRange(new object[] { "Todos", "correcto", "sin cambios", "error", "cancelado" });
            cboOperacion.SelectedIndex = 0; cboResultado.SelectedIndex = 0;
            fechaDesde.Value = DateTime.Today.AddDays(-30); fechaHasta.Value = DateTime.Today;
            AplicarTema(oscuro);
            Shown += (_, _) => Cargar();
        }

        private void AplicarTema(bool oscuro)
        {
            var fondo = oscuro ? Color.FromArgb(30, 32, 37) : Color.FromArgb(246, 248, 251);
            var panel = oscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var texto = oscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo; ForeColor = texto;
            foreach (Control c in new Control[] { layout, filtros, botones, lblDesde, lblHasta, lblRepo, lblOperacion, lblResultado, lblUsuario, lblEstado, chkFechas, chkOcultarSinUsuario, filaFechas, filaFiltros })
            { c.BackColor = fondo; c.ForeColor = texto; }
            foreach (Control c in new Control[] { txtRepo, txtUsuario, cboOperacion, cboResultado, lista })
            { c.BackColor = panel; c.ForeColor = texto; }
            foreach (Button b in new[] { btnAplicar, btnActualizar, btnExportar, btnCerrar })
            { b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false; b.BackColor = oscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243); b.ForeColor = texto; }
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }
        private void chkFechas_CheckedChanged(object sender, EventArgs e) => fechaDesde.Enabled = fechaHasta.Enabled = chkFechas.Checked;
        private void Cargar()
        {
            try
            {
                entradas = GitAuditTrail.Leer(GitAuditTrail.DefaultFile, 10000);
                Filtrar();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
            { MessageBox.Show(this, "No se pudo leer la auditoría: " + ex.Message, "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void Filtrar()
        {
            try
            {
                visibles = GitAuditReport.Filtrar(entradas, chkFechas.Checked ? fechaDesde.Value : null,
                    chkFechas.Checked ? fechaHasta.Value : null, txtRepo.Text,
                    cboOperacion.SelectedItem?.ToString(), cboResultado.SelectedItem?.ToString(), txtUsuario.Text, !chkOcultarSinUsuario.Checked);
                lista.BeginUpdate();
                try
                {
                    lista.Items.Clear();
                    foreach (var e in visibles)
                    {
                        var fila = new ListViewItem(e.FechaUtc.ToLocalTime().ToString("g"));
                        fila.SubItems.Add(e.Repositorio); fila.SubItems.Add(e.Operacion); fila.SubItems.Add(e.Resultado);
                        fila.SubItems.Add(string.IsNullOrWhiteSpace(e.Usuario) ? "(sin usuario - histórico)" : e.Usuario);
                        fila.SubItems.Add(e.CodigoSalida?.ToString() ?? "");
                        fila.SubItems.Add(e.Categoria ?? "");
                        lista.Items.Add(fila);
                    }
                }
                finally { lista.EndUpdate(); }
                lblEstado.Text = $"{visibles.Count} de {entradas.Count} registros (últimos 10.000).";
                btnExportar.Enabled = visibles.Count > 0;
            }
            catch (ArgumentException ex)
            { MessageBox.Show(this, ex.Message, "Filtro de fechas", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        }
        private void btnAplicar_Click(object sender, EventArgs e) => Filtrar();
        private void btnActualizar_Click(object sender, EventArgs e) => Cargar();
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (visibles.Count == 0) return;
            using var dialogo = new SaveFileDialog { Title = "Exportar auditoría", Filter = "CSV (*.csv)|*.csv", FileName = "auditoria-aoupdate.csv", AddExtension = true, DefaultExt = "csv", OverwritePrompt = true };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try { GitAuditReport.ExportarCsv(dialogo.FileName, visibles); lblEstado.Text = $"Exportados {visibles.Count} registros."; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            { MessageBox.Show(this, ex.Message, "Exportación fallida", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void chkOcultarSinUsuario_CheckedChanged(object sender, System.EventArgs e) => Filtrar();

    }
}
