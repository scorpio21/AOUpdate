#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AOUpdate.Core
{
    // Catalogo de rutas, separado de WinForms para poder probar las reglas.
    public static class GitRepositoryCatalog
    {
        public static List<string> Normalizar(IEnumerable<string>? rutas)
        {
            var resultado = new List<string>();
            if (rutas == null) return resultado;
            foreach (string? ruta in rutas)
            {
                if (string.IsNullOrWhiteSpace(ruta)) continue;
                try
                {
                    string completa = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta.Trim()));
                    if (!resultado.Any(r => string.Equals(r, completa, StringComparison.OrdinalIgnoreCase)))
                        resultado.Add(completa);
                }
                catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
                { /* Ruta invalida de configuraciones anteriores. */ }
            }
            return resultado;
        }

        public static bool EsRepositorioLocal(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Directory.Exists(ruta)) return false;
            // Git worktrees y submodulos pueden tener .git como archivo.
            string git = Path.Combine(ruta, ".git");
            return Directory.Exists(git) || File.Exists(git);
        }

        public static string Nombre(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return "Sin repositorio";
            return Path.GetFileName(Path.TrimEndingDirectorySeparator(ruta));
        }
    }
}
