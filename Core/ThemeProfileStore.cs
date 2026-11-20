#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AOUpdate.Core
{
    public sealed class ThemeProfile
    {
        public string Nombre { get; set; } = "";
        public string Acento { get; set; } = "";
        public string Fondo { get; set; } = "";
        public string Panel { get; set; } = "";
        public string Texto { get; set; } = "";
        public string Imagen { get; set; } = "";
    }

    // Perfiles de tema privados del usuario; no se ejecuta contenido de perfiles.
    public sealed class ThemeProfileStore
    {
        private readonly string carpeta;
        private string Archivo => Path.Combine(carpeta, "perfiles.json");
        private string CarpetaImagenes => Path.Combine(carpeta, "imagenes");
        private static readonly JsonSerializerOptions Opciones = new JsonSerializerOptions { WriteIndented = true };
        public ThemeProfileStore(string carpetaBase)
        {
            if (string.IsNullOrWhiteSpace(carpetaBase)) throw new ArgumentException("Carpeta inválida.");
            carpeta = Path.GetFullPath(carpetaBase);
        }
        public static ThemeProfileStore UsuarioActual() => new ThemeProfileStore(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "temas"));

        public IReadOnlyList<ThemeProfile> Listar()
        {
            if (!File.Exists(Archivo)) return Array.Empty<ThemeProfile>();
            if (new FileInfo(Archivo).Length > 256 * 1024) throw new InvalidDataException("Archivo de temas demasiado grande.");
            try
            {
                var lista = JsonSerializer.Deserialize<List<ThemeProfile>>(File.ReadAllText(Archivo)) ?? new List<ThemeProfile>();
                if (lista.Count > 100) throw new InvalidDataException("Demasiados perfiles.");
                return lista.Where(p => p != null && NombreValido(p.Nombre))
                    .OrderBy(p => p.Nombre, StringComparer.CurrentCultureIgnoreCase).ToList();
            }
            catch (JsonException e) { throw new InvalidDataException("Los perfiles guardados no contienen JSON válido.", e); }
        }
        public static bool NombreValido(string nombre) => !string.IsNullOrWhiteSpace(nombre) &&
            nombre.Trim().Length <= 48 && nombre.Trim().Length >= 2 &&
            !nombre.Any(char.IsControl) && nombre.IndexOfAny(new[] {'/', '\\', ':', '*', '?', '"', '<', '>', '|'}) < 0;
        public ThemeProfile Obtener(string nombre)
        {
            var p = Listar().FirstOrDefault(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
            if (p == null) throw new FileNotFoundException("El tema seleccionado ya no existe.");
            return new ThemeProfile { Nombre = p.Nombre, Acento = Normalizar(p.Acento), Fondo = Normalizar(p.Fondo),
                Panel = Normalizar(p.Panel), Texto = Normalizar(p.Texto), Imagen = RutaImagen(p.Imagen) };
        }
        private static string Normalizar(string color) => ThemePalettePolicy.ValidarColorOpcional(color ?? "");
        private string RutaImagen(string? archivo)
        {
            if (string.IsNullOrWhiteSpace(archivo)) return "";
            // Solo nombres generados por la aplicación; nunca rutas arbitrarias del JSON.
            if (!Guid.TryParseExact(Path.GetFileNameWithoutExtension(archivo), "N", out _) ||
                !(archivo.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || archivo.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)) ||
                Path.GetFileName(archivo) != archivo) return "";
            string ruta = Path.Combine(CarpetaImagenes, archivo);
            return File.Exists(ruta) ? ruta : "";
        }
        public void Guardar(ThemeProfile perfil)
        {
            if (perfil == null || !NombreValido(perfil.Nombre))
                throw new ArgumentException("El nombre debe tener entre 2 y 48 caracteres y no contener símbolos de ruta.");
            string nombre = perfil.Nombre.Trim();
            var lista = Listar().ToList();
            var anterior = lista.FirstOrDefault(p => string.Equals(p.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
            if (anterior == null && lista.Count >= 30) throw new InvalidOperationException("Máximo 30 temas guardados.");
            string imagen = "";
            if (!string.IsNullOrEmpty(perfil.Imagen))
            {
                if (!ThemePalettePolicy.ImagenAdmitida(perfil.Imagen) || !File.Exists(perfil.Imagen) ||
                    new FileInfo(perfil.Imagen).Length > 8 * 1024 * 1024)
                    throw new ArgumentException("La imagen no existe o supera 8 MB.");
                Directory.CreateDirectory(CarpetaImagenes);
                string extension = Path.GetExtension(perfil.Imagen).Equals(".png", StringComparison.OrdinalIgnoreCase) ? ".png" : ".jpg";
                imagen = Guid.NewGuid().ToString("N") + extension;
                File.Copy(perfil.Imagen, Path.Combine(CarpetaImagenes, imagen));
            }
            var nuevo = new ThemeProfile { Nombre = nombre, Acento = Normalizar(perfil.Acento),
                Fondo = Normalizar(perfil.Fondo), Panel = Normalizar(perfil.Panel), Texto = Normalizar(perfil.Texto), Imagen = imagen };
            if (anterior != null) lista.Remove(anterior);
            lista.Add(nuevo);
            try { GuardarLista(lista); }
            catch { if (imagen.Length > 0) File.Delete(Path.Combine(CarpetaImagenes, imagen)); throw; }
            BorrarImagenAdministrada(anterior?.Imagen);
        }
        public void Eliminar(string nombre)
        {
            var lista = Listar().ToList();
            var anterior = lista.FirstOrDefault(p => string.Equals(p.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
            if (anterior == null) return;
            lista.Remove(anterior);
            GuardarLista(lista);
            BorrarImagenAdministrada(anterior.Imagen);
        }
        private void BorrarImagenAdministrada(string? archivo)
        {
            string ruta = RutaImagen(archivo);
            if (ruta.Length > 0) File.Delete(ruta);
        }
        private void GuardarLista(List<ThemeProfile> lista)
        {
            Directory.CreateDirectory(carpeta);
            string tmp = Path.Combine(carpeta, "perfiles-" + Guid.NewGuid().ToString("N") + ".tmp");
            try { File.WriteAllText(tmp, JsonSerializer.Serialize(lista, Opciones)); File.Move(tmp, Archivo, true); }
            finally { if (File.Exists(tmp)) File.Delete(tmp); }
        }
    }
}
