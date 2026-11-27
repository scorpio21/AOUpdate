#nullable enable
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AOUpdate.Core
{
    internal static class IconosImportados
    {
        internal const int Limite = 8 * 1024 * 1024;
        internal static string Carpeta => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "iconos-importados");
        internal static bool EsClave(string clave) => clave != null && Regex.IsMatch(clave, @"\AImportado_[a-f0-9]{64}_[a-zA-Z0-9_-]{1,48}\z");
        internal static string Nombre(string clave) => Nombre(Carpeta, clave);
        internal static string Nombre(string carpeta, string clave)
        {
            if (!EsClave(clave)) return clave;
            try
            {
                string ruta = Path.Combine(carpeta, clave + ".nombre");
                if (File.Exists(ruta) && new FileInfo(ruta).Length <= 4096)
                {
                    string nombre = File.ReadAllText(ruta);
                    if (!string.IsNullOrWhiteSpace(nombre) && !nombre.Any(char.IsControl)) return nombre;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            return clave.Substring(75).Replace('_', ' ');
        }
        internal static byte[] LeerLimitado(string archivo)
        {
            using var stream = File.OpenRead(archivo);
            if (stream.Length < 1 || stream.Length > Limite) throw new InvalidDataException("El archivo debe ocupar entre 1 byte y 8 MB.");
            var datos = new byte[(int)stream.Length];
            stream.ReadExactly(datos);
            return datos;
        }
        internal static void ValidarPng(byte[] datos)
        {
            if (datos.Length < 33 || !datos.AsSpan(0, 8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}) ||
                BinaryPrimitives.ReadUInt32BigEndian(datos.AsSpan(8,4)) != 13 || !datos.AsSpan(12,4).SequenceEqual("IHDR"u8))
                throw new InvalidDataException("Cabecera PNG inválida.");
            uint w = BinaryPrimitives.ReadUInt32BigEndian(datos.AsSpan(16,4));
            uint h = BinaryPrimitives.ReadUInt32BigEndian(datos.AsSpan(20,4));
            if (w == 0 || h == 0 || w > 4096 || h > 4096) throw new InvalidDataException("Dimensiones PNG inválidas (máximo 4096 × 4096).");
        }
        internal static void ValidarIco(byte[] datos)
        {
            if (datos.Length < 22 || datos.Length > Limite || BinaryPrimitives.ReadUInt32LittleEndian(datos) != 65536)
                throw new InvalidDataException("Cabecera ICO inválida.");
            int n = BinaryPrimitives.ReadUInt16LittleEndian(datos.AsSpan(4));
            int fin = 6 + n * 16;
            if (n < 1 || n > 64 || fin > datos.Length) throw new InvalidDataException("Directorio ICO inválido.");
            for (int i = 0; i < n; i++)
            {
                var e = datos.AsSpan(6 + i * 16,16);
                uint len = BinaryPrimitives.ReadUInt32LittleEndian(e.Slice(8));
                uint pos = BinaryPrimitives.ReadUInt32LittleEndian(e.Slice(12));
                if (len < 12 || pos < fin || (ulong)pos + len > (ulong)datos.Length) throw new InvalidDataException("Imagen ICO fuera de límites.");
                var frame = datos.AsSpan((int)pos,(int)len);
                int w = e[0] == 0 ? 256 : e[0], h = e[1] == 0 ? 256 : e[1];
                if (frame[0] == 137)
                {
                    ValidarPng(frame.ToArray());
                    if (BinaryPrimitives.ReadUInt32BigEndian(frame.Slice(16)) != w || BinaryPrimitives.ReadUInt32BigEndian(frame.Slice(20)) != h) throw new InvalidDataException("Dimensiones ICO incoherentes.");
                }
                else
                {
                    uint header = BinaryPrimitives.ReadUInt32LittleEndian(frame);
                    if (header == 12)
                    {
                        if (BinaryPrimitives.ReadUInt16LittleEndian(frame.Slice(4)) != w || BinaryPrimitives.ReadUInt16LittleEndian(frame.Slice(6)) != h * 2) throw new InvalidDataException("Dimensiones ICO incoherentes.");
                    }
                    else if (header < 40 || header > len || BinaryPrimitives.ReadInt32LittleEndian(frame.Slice(4)) != w || BinaryPrimitives.ReadInt32LittleEndian(frame.Slice(8)) != h * 2)
                        throw new InvalidDataException("Mapa de bits ICO inválido.");
                }
            }
        }
        internal static string Guardar(string carpeta, string nombre, byte[] datos)
        {
            ValidarIco(datos);
            string original = Path.GetFileNameWithoutExtension(nombre);
            string limpio = Regex.Replace(original, "[^a-zA-Z0-9_-]", "_").Trim('_');
            if (limpio.Length == 0) limpio = "Icono";
            if (limpio.Length > 48) limpio = limpio.Substring(0,48);
            string clave = "Importado_" + Convert.ToHexString(SHA256.HashData(datos)).ToLowerInvariant() + "_" + limpio;
            Directory.CreateDirectory(carpeta);
            string destino = Path.Combine(carpeta, clave + ".ico");
            string temporal = destino + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try { File.WriteAllBytes(temporal, datos); File.Move(temporal, destino, true); }
            finally { if (File.Exists(temporal)) File.Delete(temporal); }
            // El nombre visible conserva el original; la clave y el ICO no cambian.
            string rutaNombre = Path.Combine(carpeta, clave + ".nombre");
            string temporalNombre = rutaNombre + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try { File.WriteAllText(temporalNombre, original); File.Move(temporalNombre, rutaNombre, true); }
            finally { if (File.Exists(temporalNombre)) File.Delete(temporalNombre); }
            return clave;
        }
        internal static byte[]? Leer(string carpeta, string clave)
        {
            if (!EsClave(clave)) return null;
            try
            {
                var datos = LeerLimitado(Path.Combine(carpeta, clave + ".ico"));
                ValidarIco(datos);
                return Convert.ToHexString(SHA256.HashData(datos)).Equals(clave.Substring(10,64), StringComparison.OrdinalIgnoreCase) ? datos : null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { return null; }
        }
        internal static IEnumerable<string> Enumerar(string carpeta)
        {
            try { return Directory.GetFiles(carpeta, "Importado_*.ico").Select(Path.GetFileNameWithoutExtension).OfType<string>().Where(EsClave).OrderBy(clave => Nombre(carpeta, clave)).ToArray(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return Array.Empty<string>(); }
        }
    }
}
