#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace AOUpdate.Core;

internal static class IconosExportacion
{
    internal static string NombreSeguro(string nombre)
    {
        string limpio = new string(nombre.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '_' : c).ToArray()).Trim().TrimEnd('.');
        if (string.IsNullOrWhiteSpace(limpio)) limpio = "Icono";
        if (Regex.IsMatch(limpio, @"\A(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])(?:\.|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)) limpio = "_" + limpio;
        return limpio;
    }

    internal static string NombreDisponible(string nombre, Func<string, bool> existe)
    {
        if (!existe(nombre)) return nombre;
        for (int i = 2; i < int.MaxValue; i++)
        {
            string candidato = $"{nombre} ({i})";
            if (!existe(candidato)) return candidato;
        }
        throw new IOException("No se encontró un nombre disponible.");
    }

    internal static void Escribir(string archivo, byte[] datos, bool reemplazar)
    {
        string temporal = archivo + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temporal, datos);
            File.Move(temporal, archivo, reemplazar);
        }
        finally { if (File.Exists(temporal)) File.Delete(temporal); }
    }
}
