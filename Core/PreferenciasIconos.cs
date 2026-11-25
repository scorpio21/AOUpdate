using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AOUpdate.Core
{
    internal static class PreferenciasIconos
    {
        internal static Dictionary<string,string> Cargar(string ruta)
        {
            try
            {
                if (!File.Exists(ruta) || new FileInfo(ruta).Length > 262144) return new();
                return JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(ruta)) ?? new();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return new(); }
        }
        internal static void Guardar(string ruta, Dictionary<string,string> valores)
        {
            var directorio = Path.GetDirectoryName(Path.GetFullPath(ruta));
            if (!string.IsNullOrEmpty(directorio)) Directory.CreateDirectory(directorio);
            string temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try { File.WriteAllText(temporal, JsonSerializer.Serialize(valores)); File.Move(temporal, ruta, true); }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
        }
    }
}
