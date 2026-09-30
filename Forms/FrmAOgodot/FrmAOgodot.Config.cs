using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private void CargarConfig()
        {
            config = Configuracion.Cargar();
            repoPath = config.RutaRepo ?? @"K:\AO_Jonathan\";
        }

        private void GuardarConfig()
        {
            config.Guardar();
        }

        private void ElegirRutaRepo()
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Selecciona la carpeta del repositorio Git";
                fbd.ShowNewFolderButton = false;
                if (Directory.Exists(repoPath))
                    fbd.SelectedPath = repoPath;

                var resultado = fbd.ShowDialog(this);
                if (resultado != DialogResult.OK || string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    AddLine("info", "Operación cancelada.");
                    return;
                }

                repoPath = fbd.SelectedPath;
                config.RutaRepo = repoPath;
                config.Guardar();
                ActualizarInfoRepo();
                AddLine("success", "Ruta del repositorio actualizada.");
                AddLine("info", repoPath);
            }
        }
    }
}
