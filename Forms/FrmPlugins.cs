using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmPlugins : Form
    {
        private readonly bool oscuro;
        private readonly string rutaRepositorio;
        private IReadOnlyList<PluginManifest> plugins = Array.Empty<PluginManifest>();
        private HashSet<string> activos = new(StringComparer.OrdinalIgnoreCase);

        public FrmPlugins(bool modoOscuro, string repoActivo)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            oscuro = modoOscuro;
            rutaRepositorio = repoActivo ?? "";
            AplicarTema();
            TemaControlesOscuro.Aplicar(this, oscuro);
            Recargar();
        }
        private void AplicarTema()
        {
            BackColor = oscuro ? Color.FromArgb(30, 30, 32) : Color.FromArgb(246, 248, 251);
            ForeColor = oscuro ? Color.WhiteSmoke : Color.FromArgb(25, 40, 55);
            foreach (Control c in new Control[] { layoutPrincipal, barraBotones, lblTitulo, lblAyuda, lblEstado })
            { c.BackColor = BackColor; c.ForeColor = ForeColor; }
            lvPlugins.BackColor = oscuro ? Color.FromArgb(44, 44, 48) : Color.White;
            lvPlugins.ForeColor = ForeColor;
            foreach (Button b in new[] { btnActualizar, btnActivar, btnAbrir, btnCarpeta, btnCerrar })
            {
                b.FlatStyle = FlatStyle.Flat; b.UseVisualStyleBackColor = false;
                b.BackColor = oscuro ? Color.FromArgb(62, 64, 72) : Color.FromArgb(229, 235, 243);
                b.ForeColor = ForeColor;
            }
        }
        private PluginManifest Seleccionado => lvPlugins.SelectedItems.Count > 0
            ? lvPlugins.SelectedItems[0].Tag as PluginManifest : null;
        private void Recargar()
        {
            var lista = PluginCatalog.Cargar(out var errores);
            plugins = lista; activos = PluginCatalog.LeerActivos();
            lvPlugins.BeginUpdate();
            try
            {
                lvPlugins.Items.Clear();
                foreach (var p in plugins)
                {
                    var item = new ListViewItem(p.Nombre) { Tag = p };
                    item.SubItems.Add(activos.Contains(p.Id) ? "Activo" : "Inactivo");
                    item.SubItems.Add(p.Descripcion ?? "");
                    lvPlugins.Items.Add(item);
                }
            }
            finally { lvPlugins.EndUpdate(); }
            ColumnasAdaptables.Actualizar(lvPlugins);
            lblEstado.Text = $"{plugins.Count} complementos válidos. {errores.Count} archivos rechazados.";
            if (errores.Count > 0) lblEstado.Text += " " + string.Join(" | ", errores.Take(2));
            ActualizarBotones();
        }
        private void ActualizarBotones()
        {
            var p = Seleccionado;
            btnActivar.Enabled = p != null;
            btnAbrir.Enabled = p != null && activos.Contains(p.Id);
            btnActivar.Text = p != null && activos.Contains(p.Id) ? "Desactivar" : "Activar";
            btnAbrir.Text = p?.Accion == "copiar_texto" || p?.Accion == "copiar_ruta_repo" ? "Copiar" : "Abrir enlace";
        }
        private void lvPlugins_SelectedIndexChanged(object sender, EventArgs e) => ActualizarBotones();
        private void btnActualizar_Click(object sender, EventArgs e) => Recargar();
        private void btnActivar_Click(object sender, EventArgs e)
        {
            var p = Seleccionado; if (p == null) return;
            try
            {
                if (!activos.Add(p.Id)) activos.Remove(p.Id);
                PluginCatalog.GuardarActivos(activos);
                Recargar();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Complementos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnAbrir_Click(object sender, EventArgs e)
        {
            var p = Seleccionado;
            if (p == null || !activos.Contains(p.Id)) return;
            try
            {
                var plan = PluginActionPolicy.Preparar(p, rutaRepositorio);
                if (plan.Tipo == PluginActionKind.AbrirEnlace)
                {
                    if (FrmDialogoTematico.Mostrar(this, $"¿Abrir este enlace externo?\n{plan.Valor}", "Complementos",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                    Process.Start(new ProcessStartInfo(plan.Valor) { UseShellExecute = true });
                }
                else
                {
                    var descripcion = plan.Tipo == PluginActionKind.CopiarTexto ? "el texto del complemento" : "la ruta del repositorio activo";
                    if (FrmDialogoTematico.Mostrar(this, $"¿Copiar {descripcion} al portapapeles?\n\n{plan.Valor}", "Complementos",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                    Clipboard.SetText(plan.Valor);
                    lblEstado.Text = "Copiado al portapapeles.";
                }
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or
                System.ComponentModel.Win32Exception or System.Runtime.InteropServices.ExternalException)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Complementos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnCarpeta_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(PluginCatalog.Carpeta);
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + PluginCatalog.Carpeta + "\"") { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            { FrmDialogoTematico.Mostrar(this, ex.Message, "Complementos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
