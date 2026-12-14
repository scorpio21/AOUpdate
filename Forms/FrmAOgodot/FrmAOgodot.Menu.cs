using System;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private void VerLogs()
        {
            if (!File.Exists(RutaLogs))
            {
                AddLine("info", "No hay logs.");
                return;
            }

            lvCambios.Items.Clear();
            AddLine("info", "Logs:");
            AddSeparator();

            foreach (var linea in File.ReadAllLines(RutaLogs))
                AddLine("file", linea);
        }

        private void LimpiarLogs()
        {
            File.WriteAllText(RutaLogs, "");
            AddLine("success", "Logs limpiados.");
        }

        private void manualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MostrarManual(this);
        }

        internal void MostrarManual(Form origen)
        {
            if (ManualChmViewer.Abrir(origen.GetType().Name)) return;
            using var ventana = new FrmManual(config.ModoOscuro);
            ReviewNavigation.Mostrar(origen, ventana);
        }

        private void MostrarAcercaDe()
        {
            using var ventana = new FrmAcercaDe(Version, config.ModoOscuro);
            ReviewNavigation.Mostrar(this, ventana);
        }

        private void AbrirGitHub()
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = "https://github.com/scorpio21/AOUpdate",
                UseShellExecute = true
            });
        }

        private void abrirCarpetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAbrirCarpeta_Click(sender, e);
        }

        private void abrirCarpetaDelRepoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAbrirCarpeta_Click(sender, e);
        }

        private void elegirRutaDelRepoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ElegirRutaRepo();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // F5: consulta el estado local sin hacer fetch, pull ni modificar archivos.
        private void refrescarEstadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActualizarInfoRepo();
        }

        private void verLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerLogs();
        }

        private void limpiarLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LimpiarLogs();
        }

        private void configuracionAvanzadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmConfiguracion(config))
            {
                var resultado = ReviewNavigation.Mostrar(this, frm);
                if (resultado == DialogResult.OK)
                {
                    config = frm.ObtenerConfiguracion();
                    config.Guardar();
                    if (!string.IsNullOrWhiteSpace(config.RutaRepo) &&
                        AOUpdate.Core.GitRepositoryCatalog.EsRepositorioLocal(config.RutaRepo))
                    {
                        RegistrarRepositorio(config.RutaRepo);
                    }
                    else
                    {
                        config.RutaRepo = repoPath;
                        config.Guardar();
                    }
                    AplicarConfiguracion();
                    ActualizarInfoRepo();
                    AddLine("success", "Configuración guardada correctamente.");
                }
            }
        }

        private void cambiarTemaRapidoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (config == null) return;
            config.ModoOscuro = !config.ModoOscuro;
            config.Guardar();
            if (config.ModoOscuro) SetModoOscuro();
            else SetModoClaro();
        }

        private void editarColorAcentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var editor = new FrmEditorTema(config.ColorAcentoPersonalizado, config.ColorFondoPersonalizado,
                config.ColorPanelPersonalizado, config.ColorTextoPersonalizado, config.ImagenFondoTema, config.ModoOscuro);
            if (ReviewNavigation.Mostrar(this, editor) != DialogResult.OK) return;
            config.ColorAcentoPersonalizado = editor.ColorSeleccionado;
            config.ColorFondoPersonalizado = editor.ColorFondo;
            config.ColorPanelPersonalizado = editor.ColorPanel;
            config.ColorTextoPersonalizado = editor.ColorTexto;
            // La imagen activa se independiza del perfil para que al borrar un perfil
            // no desaparezca el fondo que ya se aplicó en AOUpdate.
            string imagenElegida = editor.RutaImagen;
            if (!string.IsNullOrEmpty(imagenElegida) && File.Exists(imagenElegida))
            {
                string carpetaTemas = AOUpdate.Core.RutasConfiguracion.Archivo("temas");
                string carpetaPerfiles = Path.Combine(carpetaTemas, "imagenes") + Path.DirectorySeparatorChar;
                if (Path.GetFullPath(imagenElegida).StartsWith(carpetaPerfiles, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        string carpetaActiva = Path.Combine(carpetaTemas, "activos");
                        Directory.CreateDirectory(carpetaActiva);
                        string destino = Path.Combine(carpetaActiva,
                            "fondo-" + Guid.NewGuid().ToString("N") + Path.GetExtension(imagenElegida));
                        File.Copy(imagenElegida, destino);
                        imagenElegida = destino;
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        FrmDialogoTematico.Mostrar(this, "No se pudo conservar el fondo: " + ex.Message,
                            "Editor de temas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            config.ImagenFondoTema = imagenElegida;
            config.Guardar();
            // Restaurar primero el tema base (también al quitar el acento).
            AplicarConfiguracion();
        }

        private void iconosModernosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirGestorIconos();
        }

        private void verCommitsRecientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerCommitsRecientes();
        }

        private void subirCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SubirCambios();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MostrarAcercaDe();
        }

        private void abrirGitHubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirGitHub();
        }
    }
}
