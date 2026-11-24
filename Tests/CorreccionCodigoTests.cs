#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text;
using AOUpdate.Core;
using Xunit;

public sealed class CorreccionCodigoTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "AOUpdateCorreccion_" + Guid.NewGuid().ToString("N"));
    public CorreccionCodigoTests() => Directory.CreateDirectory(carpeta);
    public void Dispose() => Directory.Delete(carpeta, true);
    private static AnalizadorCodigoBasico.Hallazgo H(string archivo, int linea = 1, string regla = "ESPACIOS_FINALES") => new(archivo, linea, regla, "Prueba");

    [Theory]
    [InlineData("CS_SINTAXIS", "Error")]
    [InlineData("CS_DUPLICADO", "Advertencia")]
    [InlineData("ESPACIOS_FINALES", "Información")]
    public void ClasificaHallazgos(string regla, string gravedad) => Assert.Equal(gravedad, CorreccionCodigo.Gravedad(regla));

    [Fact]
    public void CorrigeSoloLineaSeleccionadaYConservaBomYCrLf()
    {
        var ruta = Path.Combine(carpeta, "a.json");
        File.WriteAllText(ruta, "{  \r\n  \"a\": 1 \t\r\n}\r\n", new UTF8Encoding(true));
        var original = File.ReadAllBytes(ruta);
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.json", 2));
        Assert.Equal("  \"a\": 1 \t", previa.Antes);
        Assert.Equal("  \"a\": 1", previa.Despues);
        Assert.Equal(original, File.ReadAllBytes(ruta));
        var copia = CorreccionCodigo.Aplicar(previa);
        Assert.Equal(original, File.ReadAllBytes(copia));
        Assert.Equal(new UTF8Encoding(true).GetPreamble(), File.ReadAllBytes(ruta).Take(3).ToArray());
        Assert.Equal("{  \r\n  \"a\": 1\r\n}\r\n", File.ReadAllText(ruta));
    }

    [Fact]
    public void CorrigeEspaciosCSharpFueraDeLiterales()
    {
        var ruta = Path.Combine(carpeta, "a.cs");
        File.WriteAllText(ruta, "class A { }  \n");
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.cs"));
        CorreccionCodigo.Aplicar(previa);
        Assert.Equal("class A { }\n", File.ReadAllText(ruta));
    }

    [Theory]
    [InlineData("class A { } \t", "class A { }")]
    [InlineData("class A { }  \r\n", "class A { }\r\n")]
    [InlineData("  \t\nclass A {}", "\nclass A {}")]
    public void CorrigeTriviaExteriorConDistintosFinales(string original, string esperado)
    {
        var ruta = Path.Combine(carpeta, "a.cs");
        File.WriteAllText(ruta, original);
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.cs"));
        CorreccionCodigo.Aplicar(previa);
        Assert.Equal(esperado, File.ReadAllText(ruta));
    }

    [Theory]
    [InlineData("// comentario  \nclass A {}")]
    [InlineData("#define X  \nclass A {}")]
    [InlineData("/* comentario  \nfin */ class A {}")]
    public void RechazaEspaciosEnComentariosYDirectivas(string original)
    {
        File.WriteAllText(Path.Combine(carpeta, "a.cs"), original);
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Preparar(carpeta, H("a.cs")));
    }

    [Fact]
    public void RechazaEspaciosDentroDeCadenaVerbatim()
    {
        File.WriteAllText(Path.Combine(carpeta, "a.cs"), "class A { string s = @\"texto  \nfin\"; }");
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Preparar(carpeta, H("a.cs")));
    }

    [Fact]
    public void RechazaCambiosPosterioresALaVistaPrevia()
    {
        var ruta = Path.Combine(carpeta, "a.json");
        File.WriteAllText(ruta, "{}  \n");
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.json"));
        File.WriteAllText(ruta, "{\"x\":1}\n");
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Aplicar(previa));
        Assert.Equal("{\"x\":1}\n", File.ReadAllText(ruta));
        Assert.Empty(Directory.GetFiles(carpeta, "*.bak"));
    }

    [Fact]
    public void RechazaRutaExterna() => Assert.Throws<ArgumentException>(() => CorreccionCodigo.Preparar(carpeta, H("../a.cs")));

    [Fact]
    public void RechazaReglaOExtensionNoAdmitida()
    {
        Assert.False(CorreccionCodigo.Admite(H("a.php")));
        Assert.False(CorreccionCodigo.Admite(H("a.cs", 1, "LINEA_LARGA")));
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Preparar(carpeta, H("a.php")));
    }

    [Fact]
    public void RechazaLineaSinEspaciosFinales()
    {
        File.WriteAllText(Path.Combine(carpeta, "a.json"), "{}\n");
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Preparar(carpeta, H("a.json")));
    }

    [Fact]
    public void RechazaUtf8Invalido()
    {
        File.WriteAllBytes(Path.Combine(carpeta, "a.cs"), new byte[] { 0xFF, 0x20 });
        Assert.Throws<DecoderFallbackException>(() => CorreccionCodigo.Preparar(carpeta, H("a.cs")));
    }
    [Fact]
    public void MultipleCorrigeVariasLineasConUnaCopia()
    {
        var ruta = Path.Combine(carpeta, "a.json");
        File.WriteAllText(ruta, "{  \n  \"a\": 1 \t\n}\n");
        var original = File.ReadAllBytes(ruta);
        var previa = CorreccionCodigo.PrepararMultiple(carpeta, new[] { H("a.json", 1), H("a.json", 2), H("a.json", 2) });
        Assert.Equal(original, File.ReadAllBytes(ruta));
        var copia = CorreccionCodigo.Aplicar(previa);
        Assert.Equal(original, File.ReadAllBytes(copia));
        Assert.Equal("{\n  \"a\": 1\n}\n", File.ReadAllText(ruta));
        Assert.Single(Directory.GetFiles(carpeta, "*.bak"));
    }

    [Fact]
    public void MultipleRechazaArchivosDistintos()
    {
        File.WriteAllText(Path.Combine(carpeta, "a.json"), "{}  ");
        File.WriteAllText(Path.Combine(carpeta, "b.json"), "{}  ");
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.PrepararMultiple(carpeta, new[] { H("a.json"), H("b.json") }));
    }

    [Fact]
    public void MultipleNoEscribeSiUnaLineaNoEsCorregible()
    {
        var ruta = Path.Combine(carpeta, "a.cs");
        const string original = "class A {  \n// comentario  \n}\n";
        File.WriteAllText(ruta, original);
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.PrepararMultiple(carpeta, new[] { H("a.cs", 1), H("a.cs", 2) }));
        Assert.Equal(original, File.ReadAllText(ruta));
        Assert.Empty(Directory.GetFiles(carpeta, "*.bak"));
    }

    [Fact]
    public void RestaurarRecuperaOriginalYConservaEstadoCorregido()
    {
        var ruta = Path.Combine(carpeta, "a.json");
        File.WriteAllText(ruta, "{}  \n");
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.json"));
        var copia = CorreccionCodigo.Aplicar(previa);
        var copiaCorregida = CorreccionCodigo.Restaurar(previa, copia);
        Assert.Equal("{}  \n", File.ReadAllText(ruta));
        Assert.Equal("{}\n", File.ReadAllText(copiaCorregida));
        Assert.True(File.Exists(copia));
    }

    [Fact]
    public void RestaurarRechazaCambiosPosteriores()
    {
        var ruta = Path.Combine(carpeta, "a.json");
        File.WriteAllText(ruta, "{}  \n");
        var previa = CorreccionCodigo.Preparar(carpeta, H("a.json"));
        var copia = CorreccionCodigo.Aplicar(previa);
        File.WriteAllText(ruta, "[]\n");
        Assert.Throws<InvalidOperationException>(() => CorreccionCodigo.Restaurar(previa, copia));
        Assert.Equal("[]\n", File.ReadAllText(ruta));
    }
}
