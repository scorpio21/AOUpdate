#nullable enable annotations
using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private bool cambiandoRepositorio;
        private string? repoCreadoPendiente;
        private readonly GitActivityHistory historialActividad = new GitActivityHistory();

        // Guardamos lo que muestra el ListView sin modificar el historial de otros repositorios.
        private void GuardarActividadActual()
        {
            if (string.IsNullOrWhiteSpace(repoPath)) return;
            historialActividad.Guardar(repoPath, lvCambios.Items.Cast<ListViewItem>()
                .Select(item => new GitActivityEntry(item.ImageKey ?? string.Empty, item.Text)));
        }

        private void RestaurarActividad(string ruta)
        {
            lvCambios.BeginUpdate();
            try
            {
                lvCambios.Items.Clear();
                foreach (GitActivityEntry entrada in historialActividad.Obtener(ruta))
                {
                    var item = new ListViewItem(entrada.Texto);
                    if (!string.IsNullOrEmpty(entrada.Icono)) item.ImageKey = entrada.Icono;
                    lvCambios.Items.Add(item);
                }
            }
            finally { lvCambios.EndUpdate(); }
            AjustarAnchoActividad();
            // Restaurar entradas no llama a AddLine: evita duplicar Toast y resultados.
            AutoScrollAlFinal();
        }
        private void AplicarTemaRepositorios(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(40, 40, 40) : Color.White;
            Color texto = oscuro ? Color.White : Color.FromArgb(29, 55, 86);
            separadorRepositorios.BackColor = oscuro ? Color.FromArgb(85, 85, 85) : Color.FromArgb(208, 216, 226);
            panelRepositorios.BackColor = fondo;
            panelRepositorios.ForeColor = texto;
            lblRepositorios.ForeColor = texto;
            listaRepositorios.BackColor = fondo;
            listaRepositorios.ForeColor = texto;
            // Evita el marco 3D claro de la lista nativa en modo oscuro.
            listaRepositorios.BorderStyle = oscuro && !SystemInformation.HighContrast
                ? BorderStyle.None : BorderStyle.Fixed3D;
            tabsRepositorios.BackColor = fondo;
            tabsRepositorios.ForeColor = texto;
            tabsRepositorios.Invalidate();
            foreach (TabPage pagina in tabsRepositorios.TabPages)
            {
                pagina.BackColor = fondo;
                pagina.ForeColor = texto;
                pagina.UseVisualStyleBackColor = false;
            }
            foreach (Button boton in new[] { btnAgregarRepositorio, btnQuitarRepositorio })
            {
                boton.BackColor = oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
                boton.ForeColor = texto;
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(85, 91, 102) : Color.FromArgb(205, 212, 222);
            }
        }

        private void tabsRepositorios_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool oscuro = config?.ModoOscuro ?? true;
            bool activa = e.Index == tabsRepositorios.SelectedIndex;
            Color fondo = oscuro
                ? (activa ? Color.FromArgb(62, 88, 121) : Color.FromArgb(43, 43, 43))
                : (activa ? Color.FromArgb(225, 239, 255) : Color.FromArgb(235, 239, 245));
            int? rgbAcento = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorAcentoPersonalizado);
            int? rgbPanel = AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorPanelPersonalizado);
            if (activa && rgbAcento.HasValue)
                fondo = Color.FromArgb((rgbAcento.Value >> 16) & 255, (rgbAcento.Value >> 8) & 255, rgbAcento.Value & 255);
            else if (rgbPanel.HasValue)
                fondo = Color.FromArgb((rgbPanel.Value >> 16) & 255, (rgbPanel.Value >> 8) & 255, rgbPanel.Value & 255);
            int textoRgb = AOUpdate.Core.ThemePalettePolicy.TextoLegibleOAutomatico(fondo.ToArgb() & 0xFFFFFF,
                (activa && rgbAcento.HasValue) ? null : AOUpdate.Core.ThemePalettePolicy.ColorRgb(config?.ColorTextoPersonalizado));
            Color colorTexto = Color.FromArgb((textoRgb >> 16) & 255, (textoRgb >> 8) & 255, textoRgb & 255);
            using var pincel = new SolidBrush(fondo);
            e.Graphics.FillRectangle(pincel, e.Bounds);
            TextRenderer.DrawText(e.Graphics, tabsRepositorios.TabPages[e.Index].Text,
                tabsRepositorios.Font, e.Bounds, colorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void InicializarRepositorios()
        {
            config.Repositorios = GitRepositoryCatalog.Normalizar(config.Repositorios);
            if (!string.IsNullOrWhiteSpace(repoPath))
                config.Repositorios = GitRepositoryCatalog.Normalizar(config.Repositorios.Append(repoPath));
            RefrescarRepositorios();
        }

        private void RefrescarRepositorios()
        {
            cambiandoRepositorio = true;
            try
            {
                listaRepositorios.Items.Clear();
                tabsRepositorios.TabPages.Clear();
                foreach (string ruta in config.Repositorios)
                    listaRepositorios.Items.Add(GitRepositoryCatalog.Nombre(ruta));
                // Solo usamos las seis paginas creadas en el diseñador; nunca se crean controles en ejecución.
                // La pestaña del repositorio activo se mantiene visible aunque haya mas de seis rutas.
                var paginas = new[] { tabRepositorio1, tabRepositorio2, tabRepositorio3,
                    tabRepositorio4, tabRepositorio5, tabRepositorio6 };
                var visibles = config.Repositorios.Take(5).ToList();
                if (config.Repositorios.Count > 5)
                {
                    if (!visibles.Any(r => string.Equals(r, repoPath, StringComparison.OrdinalIgnoreCase)) &&
                        !string.IsNullOrWhiteSpace(repoPath))
                        visibles.Add(repoPath);
                    else
                        visibles.Add(config.Repositorios[5]);
                }
                for (int i = 0; i < visibles.Count; i++)
                {
                    paginas[i].Text = GitRepositoryCatalog.Nombre(visibles[i]);
                    paginas[i].Tag = visibles[i];
                    paginas[i].ToolTipText = visibles[i];
                    tabsRepositorios.TabPages.Add(paginas[i]);
                }
                int indice = config.Repositorios.FindIndex(r => string.Equals(r, repoPath, StringComparison.OrdinalIgnoreCase));
                if (indice >= 0)
                {
                    listaRepositorios.SelectedIndex = indice;
                    for (int i = 0; i < tabsRepositorios.TabPages.Count; i++)
                        if (string.Equals(tabsRepositorios.TabPages[i].Tag as string, repoPath, StringComparison.OrdinalIgnoreCase))
                            tabsRepositorios.SelectedIndex = i;
                }
                btnQuitarRepositorio.Enabled = indice >= 0;
            }
            finally { cambiandoRepositorio = false; }
        }

        private void RegistrarRepositorio(string ruta, bool activar = true)
        {
            if (operacionGitCts != null)
            {
                FrmDialogoTematico.Mostrar(this, "Espera a que termine la operación Git antes de cambiar de repositorio.", "Git en curso");
                return;
            }
            if (!GitRepositoryCatalog.EsRepositorioLocal(ruta))
            {
                FrmDialogoTematico.Mostrar(this, "Selecciona la raíz de un repositorio Git válido (con carpeta o archivo .git).", "Ruta no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            config.Repositorios = GitRepositoryCatalog.Normalizar(config.Repositorios.Append(ruta));
            if (activar) CambiarRepositorio(ruta, guardar: false);
            config.Guardar();
            RefrescarRepositorios();
            AplicarTemaRepositorios(config.ModoOscuro);
        }

        private void CambiarRepositorio(string ruta, bool guardar = true)
        {
            if (cambiandoRepositorio) return;
            if (operacionGitCts != null)
            {
                FrmDialogoTematico.Mostrar(this, "No se puede cambiar de repositorio durante una operación Git.", "Git en curso");
                RefrescarRepositorios();
                return;
            }
            if (!GitRepositoryCatalog.EsRepositorioLocal(ruta))
            {
                if (GitRepositoryCatalog.CarpetaAusenteEnUnidadDisponible(ruta))
                {
                    QuitarRepositorio(ruta);
                    FrmDialogoTematico.Mostrar(this, "El repositorio ya no existe y se ha quitado de la lista: " + ruta,
                        "Repositorio no disponible", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (FrmDialogoTematico.Mostrar(this, "El repositorio no está disponible o no contiene .git. ¿Quitar de la lista?\n" + ruta,
                    "Repositorio no disponible", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    == DialogResult.Yes) QuitarRepositorio(ruta);
                RefrescarRepositorios();
                return;
            }
            if (string.Equals(repoPath, ruta, StringComparison.OrdinalIgnoreCase)) return;
            GuardarActividadActual();
            GuardarConsolaActual();
            CancelarConsultaHistorial();
            estadoGitCts?.Cancel();
            repoPath = ruta;
            config.RutaRepo = ruta;
            repositorioComprobado = null;
            ultimaComprobacionRemota = null;
            RestaurarActividad(ruta);
            RestaurarConsola(ruta);
            LimpiarHistorialVisible();
            if (tabsActividad.SelectedTab == tabHistorial) _ = CargarHistorialRecienteAsync();
            ActualizarGraficaIntegrada(true);
            if (guardar) config.Guardar();
            ActualizarInfoRepo();
            RefrescarRepositorios();
            AplicarTemaRepositorios(config.ModoOscuro);
        }

        private void listaRepositorios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cambiandoRepositorio || listaRepositorios.SelectedIndex < 0) return;
            CambiarRepositorio(config.Repositorios[listaRepositorios.SelectedIndex]);
        }
        private void tabsRepositorios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cambiandoRepositorio || tabsRepositorios.SelectedIndex < 0) return;
            string? ruta = tabsRepositorios.SelectedTab?.Tag as string;
            if (ruta != null) CambiarRepositorio(ruta);
        }
        private void btnAgregarRepositorio_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) return;
            using var selector = new FolderBrowserDialog
            {
                Description = "Selecciona la raíz del repositorio Git",
                ShowNewFolderButton = false,
                SelectedPath = Directory.Exists(repoPath) ? repoPath : ""
            };
            if (selector.ShowDialog(this) == DialogResult.OK)
                AgregarCarpetaElegida(selector.SelectedPath);
        }

        // Ruta bajo el clic derecho; no cambia la selección para no activar ese repositorio.
        private string? rutaMenuRepositorio;

        private void menuRepositorios_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int indice = listaRepositorios.IndexFromPoint(listaRepositorios.PointToClient(Cursor.Position));
            rutaMenuRepositorio = indice >= 0 && indice < config.Repositorios.Count ? config.Repositorios[indice] : null;
            if (rutaMenuRepositorio == null) { e.Cancel = true; return; }
            bool existe = Directory.Exists(rutaMenuRepositorio);
            menuAbrirCarpetaRepositorio.Enabled = existe;
            menuAbrirCarpetaRepositorio.Text = existe ? "Ir a la carpeta" : "Ir a la carpeta (no existe)";
            menuRepositorios.Renderer = new ToolStripProfessionalRenderer(new TemaMenuColorTable(config.ModoOscuro));
            // El renderizador solo pinta fondos: el texto toma el color que el tema dio al menú Archivo.
            menuRepositorios.ForeColor = menuAbrirCarpetaRepositorio.ForeColor = abrirCarpetaDelRepoToolStripMenuItem.ForeColor;
            menuRepositorios.ImageList = menuStrip1.ImageList;
            menuAbrirCarpetaRepositorio.ImageKey = "folder";
        }

        private void menuAbrirCarpetaRepositorio_Click(object sender, EventArgs e)
        {
            string? ruta = rutaMenuRepositorio;
            if (ruta == null) return;
            if (!Directory.Exists(ruta))
            {
                AddLine("error", "ERROR: La carpeta no existe: " + ruta);
                return;
            }
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = ruta.TrimEnd('\\'), UseShellExecute = true });
                AddLine("folder", " Carpeta abierta: " + ruta);
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
            {
                AddLine("error", "ERROR al abrir la carpeta: " + ex.Message);
            }
        }

        // Carpeta elegida a mano: si aún no tiene Git, ofrece prepararla con el asistente de publicación.
        private void AgregarCarpetaElegida(string ruta)
        {
            if (GitRepositoryCatalog.EsRepositorioLocal(ruta) || !Directory.Exists(ruta) || operacionGitCts != null)
            {
                RegistrarRepositorio(ruta);
                return;
            }
            if (FrmDialogoTematico.Mostrar(this,
                    "La carpeta " + ruta + " todavía no tiene Git.\n\n" +
                    "¿Abrir el asistente Publicar proyecto para inicializarlo, crear el .gitignore y hacer el primer commit?\n" +
                    "Al cerrarlo, la carpeta se añadirá a la lista si ya tiene Git.",
                    "Carpeta sin Git", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            using (var ventana = new FrmPublicarProyecto(ruta, config.ModoOscuro, usarCarpeta: true))
                ReviewNavigation.Mostrar(this, ventana);
            if (GitRepositoryCatalog.EsRepositorioLocal(ruta)) RegistrarRepositorio(ruta);
        }
        private void btnQuitarRepositorio_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null || listaRepositorios.SelectedIndex < 0) return;
            string ruta = config.Repositorios[listaRepositorios.SelectedIndex];
            if (FrmDialogoTematico.Mostrar(this, "¿Quitar de la lista el repositorio " + ruta + "?\nNo se eliminarán sus archivos.",
                    "Quitar repositorio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            QuitarRepositorio(ruta);
        }

        private void QuitarRepositorio(string ruta)
        {
            bool quitandoActual = string.Equals(repoPath, ruta, StringComparison.OrdinalIgnoreCase);
            config.Repositorios.RemoveAll(r => string.Equals(r, ruta, StringComparison.OrdinalIgnoreCase));
            historialActividad.Quitar(ruta);
            if (quitandoActual)
            {
                CancelarConsultaHistorial();
                estadoGitCts?.Cancel();
                repoPath = config.Repositorios.FirstOrDefault(GitRepositoryCatalog.EsRepositorioLocal) ?? string.Empty;
                config.RutaRepo = repoPath;
                repositorioComprobado = null;
                ultimaComprobacionRemota = null;
                RestaurarActividad(repoPath);
                RestaurarConsola(repoPath);
                LimpiarHistorialVisible();
                ActualizarGraficaIntegrada(true);
                ActualizarInfoRepo();
            }
            config.Guardar();
            RefrescarRepositorios();
        }
    }
}
