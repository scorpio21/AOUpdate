using System;
using System.Drawing;
using System.Buffers.Binary;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using AOUpdate.Core;

namespace AOUpdate
{
    internal static class ConversionIconosImportados
    {
        internal static byte[] Convertir(string archivo)
        {
            var datos = IconosImportados.LeerLimitado(archivo);
            using var memoria = new MemoryStream(datos, false);
            if (Path.GetExtension(archivo).Equals(".ico", StringComparison.OrdinalIgnoreCase))
            {
                IconosImportados.ValidarIco(datos);
                // Validar cada imagen por separado, incluso cuando hay varias con igual resolución.
                int n = BinaryPrimitives.ReadUInt16LittleEndian(datos.AsSpan(4));
                for (int i = 0; i < n; i++)
                {
                    var entrada = datos.AsSpan(6 + i * 16, 16);
                    int longitud = (int)BinaryPrimitives.ReadUInt32LittleEndian(entrada.Slice(8));
                    int offset = (int)BinaryPrimitives.ReadUInt32LittleEndian(entrada.Slice(12));
                    var unico = new byte[22 + longitud];
                    unico[2] = 1; unico[4] = 1;
                    entrada.CopyTo(unico.AsSpan(6));
                    BinaryPrimitives.WriteUInt32LittleEndian(unico.AsSpan(18), 22);
                    datos.AsSpan(offset, longitud).CopyTo(unico.AsSpan(22));
                    using var flujo = new MemoryStream(unico, false);
                    using var icono = new Icon(flujo);
                    using var bitmap = icono.ToBitmap();
                }
                return datos;
            }
            if (!Path.GetExtension(archivo).Equals(".png", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Solo se admiten archivos PNG e ICO.");
            IconosImportados.ValidarPng(datos);
            using var origen = Image.FromStream(memoria, false, true);
            if (origen.RawFormat.Guid != ImageFormat.Png.Guid) throw new InvalidDataException("El archivo no es un PNG válido.");
            int[] medidas = {16,24,32,48,64,128,256};
            var cuadros = new byte[medidas.Length][];
            for (int i = 0; i < medidas.Length; i++)
            {
                int m = medidas[i];
                using var bmp = new Bitmap(m,m,PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    float escala = Math.Min((float)m/origen.Width,(float)m/origen.Height);
                    int w = Math.Max(1,(int)Math.Round(origen.Width*escala)), h = Math.Max(1,(int)Math.Round(origen.Height*escala));
                    g.DrawImage(origen,new Rectangle((m-w)/2,(m-h)/2,w,h));
                }
                using var png = new MemoryStream();
                bmp.Save(png, ImageFormat.Png);
                cuadros[i] = png.ToArray();
            }
            using var salida = new MemoryStream();
            using var bw = new BinaryWriter(salida);
            bw.Write((ushort)0); bw.Write((ushort)1); bw.Write((ushort)medidas.Length);
            int pos = 6 + medidas.Length*16;
            for (int i=0;i<medidas.Length;i++)
            {
                bw.Write((byte)(medidas[i] == 256 ? 0 : medidas[i])); bw.Write((byte)(medidas[i] == 256 ? 0 : medidas[i]));
                bw.Write((byte)0); bw.Write((byte)0); bw.Write((ushort)1); bw.Write((ushort)32);
                bw.Write(cuadros[i].Length); bw.Write(pos); pos += cuadros[i].Length;
            }
            foreach (var cuadro in cuadros) bw.Write(cuadro);
            bw.Flush();
            var ico = salida.ToArray();
            IconosImportados.ValidarIco(ico);
            using var flujoVerificacion = new MemoryStream(ico, false);
            using var verificacion = new Icon(flujoVerificacion);
            using var imagenVerificacion = verificacion.ToBitmap();
            return ico;
        }
    }
}
