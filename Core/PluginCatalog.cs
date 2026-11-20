#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    // API de extensiones v1: metadatos declarativos. No se ejecutan DLL, scripts ni comandos.
    public sealed class PluginManifest
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Url { get; set; } = "";
        public string Accion { get; set; } = "abrir_enlace";
        public string Texto { get; set; } = "";
    }

    public static class PluginCatalog
    {
        public const int MaxArchivoBytes = 16 * 1024;
        public static string Carpeta => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "plugins");
        public static string Configuracion => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "plugins-enabled.json");

        public static PluginManifest Leer(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json.Length > MaxArchivoBytes)
                throw new ArgumentException("Manifiesto vacío o demasiado grande.");
            PluginManifest? p;
            try { p = JsonSerializer.Deserialize<PluginManifest>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }); }
            catch (JsonException e) { throw new ArgumentException("El JSON del plugin no es válido.", e); }
            if (p == null || !Regex.IsMatch(p.Id ?? "", @"^[a-zA-Z][a-zA-Z0-9._-]{2,63}$"))
                throw new ArgumentException("El identificador del plugin no es válido.");
            if (string.IsNullOrWhiteSpace(p.Nombre) || p.Nombre.Length > 90 ||
                (p.Descripcion ?? "").Length > 500)
                throw new ArgumentException("Nombre o descripción del plugin no válido.");
            p.Accion = (p.Accion ?? "").Trim().ToLowerInvariant();
            if (p.Accion != "abrir_enlace" && p.Accion != "copiar_texto" && p.Accion != "copiar_ruta_repo")
                throw new ArgumentException("Acción no permitida. Use abrir_enlace, copiar_texto o copiar_ruta_repo.");
            if (p.Accion == "abrir_enlace")
            {
                if (!Uri.TryCreate(p.Url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
                    string.IsNullOrEmpty(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo) ||
                    uri.IsLoopback || !string.IsNullOrEmpty(uri.Fragment))
                    throw new ArgumentException("Solo se permiten enlaces HTTPS sin credenciales ni fragmentos.");
                if (!string.IsNullOrEmpty(p.Texto)) throw new ArgumentException("El enlace no puede incluir texto para copiar.");
            }
            else if (p.Accion == "copiar_texto")
            {
                if (!string.IsNullOrEmpty(p.Url) || string.IsNullOrWhiteSpace(p.Texto) ||
                    p.Texto.Length > 1200 || p.Texto.Any(c => char.IsControl(c) && c != '\n' && c != '\r' && c != '\t'))
                    throw new ArgumentException("El texto debe tener entre 1 y 1200 caracteres y no contener controles especiales.");
            }
            else if (!string.IsNullOrEmpty(p.Url) || !string.IsNullOrEmpty(p.Texto))
                throw new ArgumentException("Copiar ruta no admite URL ni texto personalizado.");
            return p;
        }

        public static IReadOnlyList<PluginManifest> Cargar(out List<string> errores)
        {
            errores = new List<string>();
            var items = new List<PluginManifest>();
            if (!Directory.Exists(Carpeta)) return items;
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] archivos;
            try { archivos = Directory.GetFiles(Carpeta, "*.json", SearchOption.TopDirectoryOnly); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                errores.Add("No se puede leer la carpeta de plugins: " + e.Message);
                return items;
            }
            foreach (var file in archivos.Take(100))
            {
                try
                {
                    var info = new FileInfo(file);
                    if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > MaxArchivoBytes)
                        throw new ArgumentException("Archivo enlazado o demasiado grande.");
                    var p = Leer(File.ReadAllText(file));
                    if (!ids.Add(p.Id)) throw new ArgumentException("Identificador duplicado.");
                    items.Add(p);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
                { errores.Add(Path.GetFileName(file) + ": " + e.Message); }
            }
            return items.OrderBy(p => p.Nombre, StringComparer.CurrentCultureIgnoreCase).ToArray();
        }

        public static HashSet<string> LeerActivos()
        {
            try
            {
                if (!File.Exists(Configuracion)) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var contenido = File.ReadAllText(Configuracion);
                if (contenido.Length > MaxArchivoBytes) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var ids = JsonSerializer.Deserialize<string[]>(contenido) ?? Array.Empty<string>();
                return new HashSet<string>(ids.Where(id => id != null && Regex.IsMatch(id, @"^[a-zA-Z][a-zA-Z0-9._-]{2,63}$")), StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
            { return new HashSet<string>(StringComparer.OrdinalIgnoreCase); }
        }

        public static void GuardarActivos(IEnumerable<string> ids)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Configuracion)!);
            var lista = ids.Where(id => Regex.IsMatch(id ?? "", @"^[a-zA-Z][a-zA-Z0-9._-]{2,63}$"))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(id => id).ToArray();
            File.WriteAllText(Configuracion, JsonSerializer.Serialize(lista));
        }
    }
}
