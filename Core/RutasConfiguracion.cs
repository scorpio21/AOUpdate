#nullable enable annotations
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
            string? raizDesarrollo = RaizDesarrollo(AppContext.BaseDirectory);
            string destino = raizDesarrollo is null ? Portable : Path.Combine(raizDesarrollo, "Configuracion");
            // En desarrollo, Debug y Release comparten el mismo almacén. En una instalación
            // publicada se conserva exclusivamente la carpeta portable del ejecutable.
            if (raizDesarrollo is not null)
            {
                try
                {
                    UnificarDesarrollo(destino, raizDesarrollo, AppContext.BaseDirectory);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Un proyecto de solo lectura mantiene el respaldo anterior en AppData.
                    Directory.CreateDirectory(Antigua);
                    ComprobarEscritura(Antigua);
                    Migrar(Antigua, Antigua, Path.Combine(AppContext.BaseDirectory, "Json"));
                    directorio = Antigua;
                    return false;
                }
            }
            bool portable = Preparar(destino, Antigua, Path.Combine(AppContext.BaseDirectory, "Json"),
                Environment.IsPrivilegedProcess);
            directorio = portable ? destino : Antigua;
            return portable;
        }

        /// <summary>
        /// Identifica SOLO las salidas directas del proyecto (bin/Debug|Release/TFM).
        /// Nunca redirige una instalación publicada aunque se compile en Release.
        /// </summary>
        internal static string? RaizDesarrollo(string directorioEjecutable)
        {
            var tfm = new DirectoryInfo(Path.GetFullPath(directorioEjecutable)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
            var configuracion = tfm.Parent;
            var bin = configuracion?.Parent;
            var proyecto = bin?.Parent;
            if (proyecto is null || bin is null || configuracion is null ||
                !tfm.Name.Equals("net10.0-windows", StringComparison.OrdinalIgnoreCase) ||
                !(configuracion.Name.Equals("Debug", StringComparison.OrdinalIgnoreCase) ||
                  configuracion.Name.Equals("Release", StringComparison.OrdinalIgnoreCase)) ||
                !bin.Name.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                !File.Exists(Path.Combine(proyecto.FullName, "AOUpdate.csproj")) ||
                !File.Exists(Path.Combine(proyecto.FullName, "AOUpdate.sln")))
                return null;
            return proyecto.FullName;
        }

        /// <summary>
        /// Migración inicial: prioriza la configuración de la compilación en uso,
        /// completa solo archivos ausentes desde la otra compilación y no sobrescribe
        /// datos ya centralizados. No descifra ni modifica secretos DPAPI.
        /// </summary>
        internal static void UnificarDesarrollo(string destino, string raiz, string ejecutable)
        {
            if (File.Exists(Path.Combine(destino, ".migracion-desarrollo-v1"))) return;
            Directory.CreateDirectory(destino);
            string actual = Path.Combine(ejecutable, "Configuracion");
            string debug = Path.Combine(raiz, "bin", "Debug", "net10.0-windows", "Configuracion");
            string release = Path.Combine(raiz, "bin", "Release", "net10.0-windows", "Configuracion");
            CopiarCarpeta(actual, destino);
            CopiarCarpeta(debug, destino);
            CopiarCarpeta(release, destino);
            // No volver a importar credenciales borradas deliberadamente.
            File.WriteAllText(Path.Combine(destino, ".migracion-desarrollo-v1"), "1");
        }

        internal static bool Preparar(string destino, string anterior, string jsonAnterior, bool elevado = false)
        {
            // Una instalación portable ya existente nunca cambia silenciosamente de ubicación.
            bool existia = Directory.Exists(destino);
            if (!existia && elevado)
            {
                // Como administrador se podría crear la carpeta en Program Files, pero los
                // arranques normales no podrían escribir en ella: se usa AppData. Una instalación
                // portable real la crea en el siguiente arranque normal, migrando desde AppData.
                UsarAnterior(anterior, jsonAnterior);
                return false;
            }
            try
            {
                Directory.CreateDirectory(destino);
            }
            catch (Exception ex) when (!existia && (ex is IOException || ex is UnauthorizedAccessException))
            {
                UsarAnterior(anterior, jsonAnterior);
                return false;
            }
            try
            {
                ComprobarEscritura(destino);
            }
            catch (Exception ex) when (existia && (ex is IOException || ex is UnauthorizedAccessException) &&
                                       File.Exists(Path.Combine(anterior, Marca)))
            {
                // Carpeta creada por una ejecución elevada cuando AppData ya era el almacén: se vuelve
                // a AppData y se recuperan solo los archivos que falten, sin sobrescribir ninguno.
                ComprobarEscritura(anterior);
                CopiarCarpeta(destino, anterior);
                return false;
            }
            Migrar(destino, anterior, jsonAnterior);
            return true;
        }

        /// <summary>
        /// Devuelve true solo la primera vez que se usa AppData por no poder escribir junto al
        /// ejecutable (instalación en Program Files): el aviso no se repite en cada arranque.
        /// </summary>
        internal static bool RegistrarAvisoAppData(string carpeta)
        {
            string marca = Path.Combine(carpeta, ".aviso-appdata-v1");
            if (File.Exists(marca)) return false;
            try { File.WriteAllText(marca, "1"); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
            return true;
        }

        private static void UsarAnterior(string anterior, string jsonAnterior)
        {
            Directory.CreateDirectory(anterior);
            ComprobarEscritura(anterior);
            Migrar(anterior, anterior, jsonAnterior);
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
