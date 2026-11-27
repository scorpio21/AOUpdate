using System.Buffers.Binary;
using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class IconosImportadosTests
{
    private static byte[] Ejemplo() => Convert.FromBase64String(XDocument.Load(Path.Combine(AppContext.BaseDirectory,"IconFixtures","Resources.xml")).Root!.Elements("data").Single(x => (string?)x.Attribute("name") == "IconoBtnImportarIcono").Element("value")!.Value);

    [Fact]
    public void ImportacionPersisteYConservaAsignacion()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var datos = Ejemplo();
            string clave = IconosImportados.Guardar(carpeta,"Mi icono.png",datos);
            Assert.Equal("Mi icono",IconosImportados.Nombre(carpeta,clave));
            Assert.Equal(clave,IconosImportados.Guardar(carpeta,"Mi icono.png",datos));
            Assert.Equal(datos,IconosImportados.Leer(carpeta,clave));
            Assert.Single(IconosImportados.Enumerar(carpeta));
            string ruta = Path.Combine(carpeta,"iconos.json");
            PreferenciasIconos.Guardar(ruta,new() { ["boton:FrmTags:btnCerrar"] = clave });
            Assert.Equal(clave,PreferenciasIconos.Cargar(ruta)["boton:FrmTags:btnCerrar"]);
        }
        finally { if (Directory.Exists(carpeta)) Directory.Delete(carpeta,true); }
    }

    [Fact]
    public void NombreAutomaticoConservaAcentosYGuionesBajos()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            string clave = IconosImportados.Guardar(carpeta,"Mi_ícono de prueba.png",Ejemplo());
            Assert.Equal("Mi_ícono de prueba", IconosImportados.Nombre(carpeta, clave));
            Assert.Equal(clave, IconosImportados.Enumerar(carpeta).Single());
            File.Delete(Path.Combine(carpeta, clave + ".nombre"));
            Assert.Equal(clave.Substring(75).Replace('_', ' '), IconosImportados.Nombre(carpeta, clave));
        }
        finally { if (Directory.Exists(carpeta)) Directory.Delete(carpeta,true); }
    }

    [Fact]
    public void RechazaIcoTruncadoYRutasExternas()
    {
        Assert.Throws<InvalidDataException>(() => IconosImportados.ValidarIco(Ejemplo()[..22]));
        Assert.Null(IconosImportados.Leer(Path.GetTempPath(),"../icono"));
        Assert.False(IconosImportados.EsClave("Importado_../icono"));
    }

    [Fact]
    public void RechazaPngConDimensionesExcesivas()
    {
        byte[] png = new byte[33];
        new byte[] {137,80,78,71,13,10,26,10}.CopyTo(png,0);
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(8),13);
        "IHDR"u8.CopyTo(png.AsSpan(12));
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(16),4097);
        BinaryPrimitives.WriteUInt32BigEndian(png.AsSpan(20),64);
        Assert.Throws<InvalidDataException>(() => IconosImportados.ValidarPng(png));
    }

    [Fact]
    public void RechazaArchivoModificadoSinPerderPreferencias()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            string clave = IconosImportados.Guardar(carpeta,"Icono.ico",Ejemplo());
            string ruta = Path.Combine(carpeta,"iconos.json");
            PreferenciasIconos.Guardar(ruta,new() { ["ventana:FrmTags"] = clave });
            File.WriteAllBytes(Path.Combine(carpeta,clave+".ico"),new byte[] {1,2,3});
            Assert.Null(IconosImportados.Leer(carpeta,clave));
            Assert.Equal(clave,PreferenciasIconos.Cargar(ruta)["ventana:FrmTags"]);
        }
        finally { if (Directory.Exists(carpeta)) Directory.Delete(carpeta,true); }
    }
}
