#nullable enable
using System;
using System.IO;
using System.Text.Json;

namespace AOUpdate.Core
{
    public sealed record PreferenciasAnalizador(int Limite = 2000, int Umbral = 10, bool ExcluirDesigner = false,
        bool CSharp = true, bool Php = true, bool Js = true, bool EstiloJson = false)
    {
        public static PreferenciasAnalizador Cargar(string ruta)
        {
            try
            {
                if (!File.Exists(ruta) || new FileInfo(ruta).Length > 16384) return new();
                var p = JsonSerializer.Deserialize<PreferenciasAnalizador>(File.ReadAllText(ruta));
                return p is null ? new() : p with { Limite = Math.Clamp(p.Limite, 0, 1000000), Umbral = Math.Clamp(p.Umbral, 2, 1000) };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return new(); }
        }

        public static void Guardar(string ruta, PreferenciasAnalizador preferencias)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
                File.WriteAllText(ruta, JsonSerializer.Serialize(preferencias));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
