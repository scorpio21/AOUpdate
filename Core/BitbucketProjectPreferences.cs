#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AOUpdate.Core;

/// <summary>Última clave de proyecto Cloud por cuenta y espacio de trabajo; no contiene tokens.</summary>
public sealed class BitbucketProjectPreferences
{
    private readonly string ruta;
    public BitbucketProjectPreferences(string? rutaArchivo = null) => ruta = rutaArchivo ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "bitbucket_projects.json");

    private static string Id(string cuenta, string grupo) => JsonSerializer.Serialize(new[] { cuenta.Trim().ToUpperInvariant(), grupo.Trim().ToUpperInvariant() });
    private Dictionary<string, string> Leer()
    {
        try { return File.Exists(ruta) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(ruta)) ?? new() : new(); }
        catch (JsonException) { return new(); }
    }
    public string Cargar(string cuenta, string grupo)
    {
        try { return Leer().TryGetValue(Id(cuenta, grupo), out var clave) ? clave ?? "" : ""; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }
    public bool Guardar(string cuenta, string grupo, string clave)
    {
        if (string.IsNullOrWhiteSpace(cuenta) || string.IsNullOrWhiteSpace(grupo)) return false;
        try
        {
            var datos = Leer();
            var id = Id(cuenta, grupo);
            clave = clave.Trim();
            if (clave.Length == 0) datos.Remove(id); else datos[id] = clave;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
            var temporal = ruta + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try { File.WriteAllText(temporal, JsonSerializer.Serialize(datos)); File.Move(temporal, ruta, true); }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }
}
