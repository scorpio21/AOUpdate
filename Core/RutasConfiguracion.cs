using System;
using System.IO;

namespace AOUpdate.Core
{
    /// <summary>Directorio de datos de una instalación, independiente del directorio de trabajo.</summary>
    internal static class RutasConfiguracion
    {
        private const string Marca = ".migracion-v1";
        private static readonly string[] Archivos =
        {
            "config.json", "configGIT.json", "bitbucket_credentials.dat", "bitbucket_projects.json",
            "jira_credentials.dat", "review_tokens.json",
            "github_maintenance.dat", "github_habitual_metadata.dat", "github_maintenance_metadata.dat", "analizador.json", "iconos.json",
            "plugins-enabled.json", "publicacion-carpeta.txt", "auditoria-git.jsonl", "logs.txt"
        };
        private static readonly string[] Carpetas = { "temas", "plugins", "iconos-importados", "cache" };
        internal static string Antigua => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate");
        internal static string Portable => Path.Combine(AppContext.BaseDirectory, "Configuracion");
        private static string directorio = Portable;
        internal static string Directorio => directorio;
        internal static string Archivo(string nombre) => Path.Combine(Directorio, nombre);

        // Solo se llama al arrancar, antes de construir los formularios y servicios.
        internal static bool Inicializar()
        {
            bool portable = Preparar(Portable, Antigua, Path.Combine(AppContext.BaseDirectory, "Json"));
            directorio = portable ? Portable : Antigua;
            return portable;
        }

        internal static bool Preparar(string destino, string anterior, string jsonAnterior)
        {
            // Una instalación portable ya existente nunca cambia silenciosamente de ubicación.
            bool existia = Directory.Exists(destino);
            try
            {
                Directory.CreateDirectory(destino);
            }
            catch (Exception ex) when (!existia && (ex is IOException || ex is UnauthorizedAccessException))
            {
                Directory.CreateDirectory(anterior);
                ComprobarEscritura(anterior);
                Migrar(anterior, anterior, jsonAnterior);
                return false;
            }
            ComprobarEscritura(destino);
            Migrar(destino, anterior, jsonAnterior);
            return true;
        }

        private static void ComprobarEscritura(string carpeta)
        {
            string prueba = Path.Combine(carpeta, ".escritura-" + Guid.NewGuid().ToString("N"));
            using (new FileStream(prueba, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose)) { }
        }

        internal static void Migrar(string destino, string anterior, string jsonAnterior)
        {
            Directory.CreateDirectory(destino);
            if (File.Exists(Path.Combine(destino, Marca))) return;
            foreach (string nombre in Archivos)
                CopiarSiFalta(Path.Combine(anterior, nombre), Path.Combine(destino, nombre));
            foreach (string nombre in Carpetas)
                CopiarCarpeta(Path.Combine(anterior, nombre), Path.Combine(destino, nombre));
            // Compatibilidad con instalaciones aún más antiguas.
            foreach (string nombre in new[] { "config.json", "configGIT.json" })
                CopiarSiFalta(Path.Combine(jsonAnterior, nombre), Path.Combine(destino, nombre));
            File.WriteAllText(Path.Combine(destino, Marca), "1");
        }

        private static void CopiarCarpeta(string origen, string destino)
        {
            if (!Directory.Exists(origen) || string.Equals(Path.GetFullPath(origen), Path.GetFullPath(destino), StringComparison.OrdinalIgnoreCase)) return;
            if ((File.GetAttributes(origen) & FileAttributes.ReparsePoint) != 0) return;
            Directory.CreateDirectory(destino);
            foreach (string archivo in Directory.EnumerateFiles(origen))
                CopiarSiFalta(archivo, Path.Combine(destino, Path.GetFileName(archivo)));
            foreach (string carpeta in Directory.EnumerateDirectories(origen))
                CopiarCarpeta(carpeta, Path.Combine(destino, Path.GetFileName(carpeta)));
        }

        private static void CopiarSiFalta(string origen, string destino)
        {
            if (File.Exists(destino) || !File.Exists(origen)) return;
            if ((File.GetAttributes(origen) & FileAttributes.ReparsePoint) != 0) return;
            string temporal = destino + ".migrando-" + Guid.NewGuid().ToString("N");
            try
            {
                File.Copy(origen, temporal, false);
                File.Move(temporal, destino, false);
            }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
        }
    }
}
