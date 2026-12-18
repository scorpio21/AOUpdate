using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

// Issue #48: todos los botones de «Buscar actualizaciones» llevan icono por defecto,
// no solo el que se haya elegido a mano en el Gestor de iconos.
public sealed class IconosActualizacionTests
{
    [Theory]
    [InlineData("btnBuscar", "IconoBtnBuscar")]
    [InlineData("btnInstalar", "IconoBtnDescargar")]
    [InlineData("btnVerRelease", "IconoBtnVerEnGitHub")]
    [InlineData("btnCancelar", "IconoBtnCancelar")]
    [InlineData("btnOmitir", "IconoBtnQuitar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    public void BotonTieneIconoPredeterminado(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmActualizacion" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Equal(clave, DestinosIconos.IconosSugeridosPorAccion[destino.Nombre]);
        Assert.Contains(clave, DestinosIconos.CatalogoBotones.Keys);
    }

    [Fact]
    public void BotonesCortosTienenSitioParaElIcono()
    {
        var disenador = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmActualizacion.Designer.txt"));
        // «Más tarde» (btnCerrar en el aviso) y «Cancelar» no caben con icono en 90 px.
        Assert.Contains("btnCerrar.Size = new Size(100, 32);", disenador);
        Assert.Contains("btnCancelar.Size = new Size(100, 32);", disenador);
    }
}
