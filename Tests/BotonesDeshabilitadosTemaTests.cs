using Xunit;

namespace AOUpdate.Tests;

// Durante una operación Git la barra principal se desactiva. Sus botones llevan icono y Windows
// pintaba su texto desactivado en gris oscuro, ilegible en tema oscuro.
public sealed class BotonesDeshabilitadosTemaTests
{
    private static string Fuente() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "TemaConfiguracion.txt"));

    [Fact]
    public void RepintaTambienLosBotonesConIcono()
    {
        var fuente = Fuente();
        Assert.DoesNotContain("boton.Enabled || boton.Image != null", fuente);
        Assert.Contains("boton.Image != null && boton.TextImageRelation != TextImageRelation.ImageBeforeText", fuente);
        Assert.Contains("Matrix33 = 0.5f", fuente);
    }

    [Fact]
    public void TextoDesactivadoSeDerivaDelColorDelTema()
    {
        var fuente = Fuente();
        Assert.Contains("Color texto = ColorDeshabilitado(boton.ForeColor, boton.BackColor);", fuente);
        Assert.Contains("internal static Color ColorDeshabilitado(Color texto, Color fondo)", fuente);
    }
}
