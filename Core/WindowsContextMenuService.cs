#nullable enable
using System;
using System.IO;
using Microsoft.Win32;

namespace AOUpdate.Core
{
    /// <summary>Integración optativa por usuario, sin privilegios de administrador.</summary>
    public static class WindowsContextMenuService
    {
        internal const string FolderKey = @"Software\Classes\Directory\shell\AOUpdate.Open";
        internal const string BackgroundKey = @"Software\Classes\Directory\Background\shell\AOUpdate.Open";
        private const string Marker = "AOUpdate";

        public static bool EstaActivado()
        {
            if (!OperatingSystem.IsWindows()) return false;
            using var carpeta = Registry.CurrentUser.OpenSubKey(FolderKey);
            using var fondo = Registry.CurrentUser.OpenSubKey(BackgroundKey);
            return EsNuestraEntrada(carpeta) && EsNuestraEntrada(fondo);
        }

        private static bool EsNuestraEntrada(RegistryKey? key)
        {
            if (!OperatingSystem.IsWindows() || key is null) return false;
            return string.Equals(key.GetValue("AOUpdateOwner") as string, Marker, StringComparison.Ordinal);
        }

        public static void Activar(string rutaEjecutable)
        {
            // Nunca registrar dotnet.exe ni una ruta no absoluta: el acceso directo debe apuntar a AOUpdate.exe.
            string exe = ContextMenuCommands.ValidarEjecutable(rutaEjecutable);
            Registrar(FolderKey, exe, "%1");
            Registrar(BackgroundKey, exe, "%V");
        }

        private static void Registrar(string rutaClave, string exe, string argumento)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("El menú contextual requiere Windows.");
            using var clave = Registry.CurrentUser.CreateSubKey(rutaClave, writable: true)
                ?? throw new InvalidOperationException("No se pudo crear la entrada del menú contextual.");
            if (clave.GetValue("AOUpdateOwner") is string owner && owner != Marker)
                throw new InvalidOperationException("Ya existe una entrada de otro programa en esa ruta.");
            clave.SetValue("", "Abrir con AOUpdate", RegistryValueKind.String);
            clave.SetValue("Icon", exe, RegistryValueKind.String);
            clave.SetValue("AOUpdateOwner", Marker, RegistryValueKind.String);
            using var comando = clave.CreateSubKey("command", writable: true)
                ?? throw new InvalidOperationException("No se pudo crear el comando del menú contextual.");
            comando.SetValue("", ContextMenuCommands.CrearComando(exe, argumento), RegistryValueKind.String);
        }

        public static void Desactivar()
        {
            EliminarSiNuestro(FolderKey);
            EliminarSiNuestro(BackgroundKey);
        }

        private static void EliminarSiNuestro(string rutaClave)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("El menú contextual requiere Windows.");
            using (var clave = Registry.CurrentUser.OpenSubKey(rutaClave))
            {
                if (clave == null) return;
                if (!EsNuestraEntrada(clave))
                    throw new InvalidOperationException("No se puede borrar una entrada que no pertenece a AOUpdate.");
            }
            Registry.CurrentUser.DeleteSubKeyTree(rutaClave, throwOnMissingSubKey: false);
        }
    }

    /// <summary>Construcción comprobable del comando; sin dependencia del registro de Windows.</summary>
    public static class ContextMenuCommands
    {
        public static string ValidarEjecutable(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Path.IsPathFullyQualified(ruta) ||
                !string.Equals(Path.GetFileName(ruta), "AOUpdate.exe", StringComparison.OrdinalIgnoreCase) ||
                ruta.Contains('"'))
                throw new ArgumentException("Selecciona el ejecutable AOUpdate.exe instalado o compilado.", nameof(ruta));
            if (!File.Exists(ruta))
                throw new FileNotFoundException("No existe el ejecutable AOUpdate.exe.", ruta);
            return Path.GetFullPath(ruta);
        }

        public static string CrearComando(string ejecutable, string marcador)
        {
            if (string.IsNullOrWhiteSpace(ejecutable) || ejecutable.Contains('"') ||
                !Path.IsPathFullyQualified(ejecutable))
                throw new ArgumentException("Ruta del ejecutable incorrecta.", nameof(ejecutable));
            if (marcador != "%1" && marcador != "%V")
                throw new ArgumentException("Marcador del Explorador no permitido.", nameof(marcador));
            return "\"" + ejecutable + "\" \"" + marcador + "\"";
        }
    }
}
