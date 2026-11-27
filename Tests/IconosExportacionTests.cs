using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class IconosExportacionTests
{
    [Fact]
    public void ConservaNombreOriginalYEvitaRutasInvalidas()
    {
        Assert.Equal("Mi_ícono de prueba", IconosExportacion.NombreSeguro("Mi_ícono de prueba"));
        Assert.Equal(".._icono", IconosExportacion.NombreSeguro("../icono"));
        Assert.Equal("_CON", IconosExportacion.NombreSeguro("CON"));
    }
    [Fact]
    public void RenombrarRespetaArchivosExistentes()
    {
        var nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Icono", "Icono (2)" };
        Assert.Equal("icono (3)", IconosExportacion.NombreDisponible("icono", nombres.Contains));
        Assert.Equal("Otro", IconosExportacion.NombreDisponible("Otro", nombres.Contains));
    }
    [Fact]
    public void ExportacionNoReemplazaSinAutorizacionYEliminaTemporales()
    {
        string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            string archivo = Path.Combine(carpeta, "icono.ico");
            IconosExportacion.Escribir(archivo, new byte[] {1}, false);
            Assert.Throws<IOException>(() => IconosExportacion.Escribir(archivo, new byte[] {2}, false));
            Assert.Equal(new byte[] {1}, File.ReadAllBytes(archivo));
            IconosExportacion.Escribir(archivo, new byte[] {2}, true);
            Assert.Equal(new byte[] {2}, File.ReadAllBytes(archivo));
            Assert.Single(Directory.GetFiles(carpeta));
        }
        finally { Directory.Delete(carpeta, true); }
    }
}
