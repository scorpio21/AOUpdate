using System;
using System.IO;

namespace AOUpdate.Core
{
    public enum PluginActionKind { AbrirEnlace, CopiarTexto, CopiarRutaRepo }

    public sealed class PluginActionPlan
    {
        public PluginActionKind Tipo { get; init; }
        public string Valor { get; init; } = "";
    }

    // Devuelve únicamente datos para una acción explícita del usuario.
    // No ejecuta comandos, scripts, procesos ni operaciones Git.
    public static class PluginActionPolicy
    {
        public static PluginActionPlan Preparar(PluginManifest plugin, string rutaRepositorio)
        {
            if (plugin == null) throw new ArgumentNullException(nameof(plugin));
            // Revalidar también en el momento de uso, no confiar en el objeto de la lista.
            var p = PluginCatalog.Leer(System.Text.Json.JsonSerializer.Serialize(plugin));
            return p.Accion switch
            {
                "abrir_enlace" => new PluginActionPlan { Tipo = PluginActionKind.AbrirEnlace, Valor = p.Url },
                "copiar_texto" => new PluginActionPlan { Tipo = PluginActionKind.CopiarTexto, Valor = p.Texto },
                "copiar_ruta_repo" => new PluginActionPlan { Tipo = PluginActionKind.CopiarRutaRepo,
                    Valor = ValidarRuta(rutaRepositorio) },
                _ => throw new ArgumentException("Acción desconocida.")
            };
        }

        private static string ValidarRuta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !Path.IsPathFullyQualified(ruta) || !Directory.Exists(ruta))
                throw new ArgumentException("Selecciona primero un repositorio local válido.");
            var absoluta = Path.GetFullPath(ruta);
            if (!Directory.Exists(Path.Combine(absoluta, ".git")) && !File.Exists(Path.Combine(absoluta, ".git")))
                throw new ArgumentException("La carpeta seleccionada no contiene un repositorio Git.");
            return absoluta;
        }
    }
}
