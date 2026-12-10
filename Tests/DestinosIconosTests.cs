using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class DestinosIconosTests
{
    [Theory]
    [InlineData("btnActualizar", "IconoBtnActualizar")]
    [InlineData("btnComprobar", "IconoBtnComprobar")]
    [InlineData("btnSubir", "IconoBtnCommitPush")]
    [InlineData("btnAbrirCarpeta", "IconoBtnCarpeta")]
    [InlineData("btnCambiarRama", "IconoBtnCambiarRama")]
    [InlineData("btnDescartar", "IconoBtnDescartarCambios")]
    [InlineData("btnAgregarRepositorio", "IconoBtnAgregarRepositorio")]
    [InlineData("btnQuitarRepositorio", "IconoBtnQuitarRepositorio")]
    [InlineData("btnCancelarOperacion", "IconoBtnCancelar")]
    public void BotonPrincipalTieneIconoPredeterminadoYAyuda(string control, string recurso)
    {
        var destino = Assert.Single(DestinosIconos.BotonesPrincipales, b => b.Control == control);
        Assert.Equal(recurso, destino.IconoPredeterminado);
        Assert.True(DestinosIconos.CatalogoBotones.ContainsKey(recurso));
        Assert.False(string.IsNullOrWhiteSpace(destino.Ayuda));
    }

    [Fact]
    public void VentanasYBotonesTienenIdentificadoresUnicos()
    {
        var ids = DestinosIconos.Ventanas.Select(v => DestinosIconos.IdVentana(v.Tipo))
            .Concat(DestinosIconos.BotonesPrincipales.Select(b => DestinosIconos.IdBoton("FrmAOgodot", b.Control))).ToArray();
        Assert.Equal(ids.Length, ids.Distinct().Count());
        Assert.Contains("ventana:FrmAOgodot", ids);
        Assert.Contains("boton:FrmAOgodot:btnActualizar", ids);
    }

    [Fact]
    public void GraficoIntegradoNoEsUnaVentanaPersonalizable()
        => Assert.DoesNotContain(DestinosIconos.Ventanas, v => v.Tipo == "FrmGraficoCommits");

    [Fact]
    public void RestaurarVentanaNoModificaMenuNiBoton()
    {
        string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "iconos.json");
        try
        {
            string ventana = DestinosIconos.IdVentana("FrmAOgodot");
            string boton = DestinosIconos.IdBoton("FrmAOgodot", "btnActualizar");
            PreferenciasIconos.Guardar(ruta, new() { [ventana] = "IconoTagsVentana", [boton] = "IconoStashVentana", ["archivoToolStripMenuItem"] = "IconoPrincipalVentana" });
            var datos = PreferenciasIconos.Cargar(ruta);
            Assert.True(datos.Remove(ventana));
            PreferenciasIconos.Guardar(ruta, datos);
            var final = PreferenciasIconos.Cargar(ruta);
            Assert.Equal(new[] { "archivoToolStripMenuItem", boton }, final.Keys.OrderBy(k => k, StringComparer.Ordinal));
            Assert.Equal("IconoStashVentana", final[boton]);
            Assert.Equal("IconoPrincipalVentana", final["archivoToolStripMenuItem"]);
        }
        finally { if (Directory.Exists(Path.GetDirectoryName(ruta))) Directory.Delete(Path.GetDirectoryName(ruta)!, true); }
    }
}
