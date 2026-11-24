#nullable enable
using System;
using System.IO;

namespace AOUpdate.Core
{
    /// <summary>Resuelve un hallazgo dentro de la carpeta analizada sin permitir rutas externas.</summary>
    public static class RutaHallazgoCodigo
    {
        public static string Resolver(string carpeta, string rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(carpeta)) throw new ArgumentException("La carpeta analizada no es válida.", nameof(carpeta));
            if (string.IsNullOrWhiteSpace(rutaRelativa) || Path.IsPathRooted(rutaRelativa))
                throw new ArgumentException("El hallazgo no contiene una ruta relativa válida.", nameof(rutaRelativa));
            var raiz = Path.GetFullPath(carpeta);
            var ruta = Path.GetFullPath(Path.Combine(raiz, rutaRelativa));
            var prefijo = Path.TrimEndingDirectorySeparator(raiz) + Path.DirectorySeparatorChar;
            if (!ruta.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("El archivo está fuera de la carpeta analizada.", nameof(rutaRelativa));
            // Rechaza directorios enlazados, aunque el archivo no sea en sí un enlace.
            for (var directorio = Path.GetDirectoryName(ruta); directorio is not null &&
                 directorio.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase);
                 directorio = Path.GetDirectoryName(directorio))
            {
                if (Directory.Exists(directorio) && (File.GetAttributes(directorio) & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidOperationException("No se permite abrir archivos a través de carpetas enlazadas.");
            }
            return ruta;
        }
    }
}
