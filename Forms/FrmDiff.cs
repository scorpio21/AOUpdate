using AOUpdate.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmDiff : Form
    {
        private readonly string _repo;
        private readonly bool _oscuro;

        public FrmDiff(string repo, bool oscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            _repo = repo;
            _oscuro = oscuro;
            AplicarTema();
            TemaControlesOscuro.Aplicar(this, _oscuro);
            Shown += async (_, _) => await RecargarAsync();
        }

        private void AplicarTema()
        {
            var fondo = _oscuro ? Color.FromArgb(32, 32, 32) : Color.WhiteSmoke;
            var texto = _oscuro ? Color.WhiteSmoke : Color.FromArgb(35, 35, 35);
            var panel = _oscuro ? Color.FromArgb(42, 42, 42) : Color.White;
            BackColor = layoutCabecera.BackColor = panelInformacion.BackColor = panelHerramientas.BackColor = fondo;
            ForeColor = lblTitulo.ForeColor = lblEstado.ForeColor = texto;
            lstArchivos.BackColor = txtDiff.BackColor = panel;
            lstArchivos.ForeColor = txtDiff.ForeColor = texto;
            btnRecargar.BackColor = btnCerrar.BackColor = panel;
            btnRecargar.ForeColor = btnCerrar.ForeColor = texto;
            chkAjustarLineas.ForeColor = texto;
        }

        private async Task RecargarAsync()
        {
            btnRecargar.Enabled = false;
            lstArchivos.Items.Clear();
            txtDiff.Clear();
            lblEstado.Text = "Buscando archivos modificados...";
            try
            {
                var files = await GitDiffService.GetChangedFilesAsync(_repo);
                foreach (var f in files)
                {
                    var item = new ListViewItem(f.Status);
                    item.SubItems.Add(f.Path);
                    item.Tag = f;
                    lstArchivos.Items.Add(item);
                }
                ColumnasAdaptables.Actualizar(lstArchivos);
                lblEstado.Text = files.Count == 0 ? "No hay cambios locales." : $"{files.Count} archivo(s) con cambios.";
                if (files.Count > 0) lstArchivos.Items[0].Selected = true;
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error al obtener cambios.";
                txtDiff.Text = ex.Message;
            }
            finally { btnRecargar.Enabled = true; }
        }

        private void chkAjustarLineas_CheckedChanged(object sender, EventArgs e)
        {
            // Cambiar solo la presentación; el contenido del diff permanece intacto.
            txtDiff.WordWrap = chkAjustarLineas.Checked;
        }

        private async void btnRecargar_Click(object sender, EventArgs e) => await RecargarAsync();

        private async void lstArchivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstArchivos.SelectedItems.Count == 0) return;
            if (lstArchivos.SelectedItems[0].Tag is not GitChangedFile selected) return;
            txtDiff.Text = "Cargando diferencias...";
            try
            {
                var diff = await GitDiffService.GetDiffAsync(_repo, selected);
                // No escribir el resultado si el usuario cambió de archivo mientras se calculaba.
                if (lstArchivos.SelectedItems.Count == 0 || !ReferenceEquals(lstArchivos.SelectedItems[0].Tag, selected)) return;
                txtDiff.Text = diff;
                PintarDiff();
            }
            catch (Exception ex) { txtDiff.Text = "Error al mostrar diferencias: " + ex.Message; }
        }

        private void PintarDiff()
        {
            var text = txtDiff.Text;
            int offset = 0;
            foreach (var line in text.Split('\n'))
            {
                Color? color = line.StartsWith("+++") || line.StartsWith("---") ? null :
                    line.StartsWith('+') ? (_oscuro ? Color.LightGreen : Color.DarkGreen) :
                    line.StartsWith('-') ? (_oscuro ? Color.Salmon : Color.DarkRed) : null;
                if (color.HasValue)
                {
                    txtDiff.Select(offset, line.Length);
                    txtDiff.SelectionColor = color.Value;
                }
                offset += line.Length + 1;
            }
            txtDiff.Select(0, 0);
        }
    }
}
