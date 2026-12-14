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
            if (IconosPersonalizadosVentana.EnDisenador(this)) return;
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
            foreach (Button b in new[] { btnAplicar, btnActualizar, btnExportar, btnCerrar })
                b.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.Aplicar(this, oscuro);
            lista.BackColor = SystemInformation.HighContrast ? SystemColors.Window : oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
            lista.ForeColor = ForeColor;
            TemaControlesOscuro.AplicarRejilla(lista, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            Disposed += (_, _) => ayuda.Dispose();
            ayuda.SetToolTip(btnAplicar, "Aplica los filtros al historial de auditoría local.");
            ayuda.SetToolTip(btnActualizar, "Vuelve a leer el historial de operaciones Git.");
            ayuda.SetToolTip(btnExportar, "Exporta los registros filtrados a un archivo CSV.");
            ayuda.SetToolTip(btnCerrar, "Cierra la auditoría de operaciones Git.");
            // DateTimePicker conserva su comportamiento nativo; Windows puede ignorar estos colores.
            foreach (var fecha in new[] { fechaDesde, fechaHasta })
            {
                fecha.CalendarMonthBackground = lista.BackColor;
                fecha.CalendarForeColor = ForeColor;
                fecha.CalendarTitleBackColor = lista.BackColor;
                fecha.CalendarTitleForeColor = ForeColor;
            }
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
            { FrmDialogoTematico.Mostrar(this, "No se pudo leer la auditoría: " + ex.Message, "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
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
                ColumnasAdaptables.Actualizar(lista, columnaRelleno: colCategoria.Index,
                    columnaLimitada: colRepositorio.Index, maximoColumna: 280);
                lblEstado.Text = $"{visibles.Count} de {entradas.Count} registros (últimos 10.000).";
                btnExportar.Enabled = visibles.Count > 0;
            }
            catch (ArgumentException ex)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Filtro de fechas", MessageBoxButtons.OK, MessageBoxIcon.Information); }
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
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Exportación fallida", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void chkOcultarSinUsuario_CheckedChanged(object sender, System.EventArgs e) => Filtrar();

    }
}
