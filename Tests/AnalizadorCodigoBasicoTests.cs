#nullable enable
using System;
using System.IO;
using System.Linq;
using AOUpdate.Core;
using Xunit;

public class AnalizadorCodigoBasicoTests
{
    [Fact]
    public void DetectaEspaciosFinalesYLineaLarga()
    {
        var h = AnalizadorCodigoBasico.AnalizarTexto("a.cs", "uno  \n123456789\n", 5);
        Assert.Contains(h, x => x.Regla == "ESPACIOS_FINALES" && x.Linea == 1);
        Assert.Contains(h, x => x.Regla == "LINEA_LARGA" && x.Linea == 2);
    }

    [Fact]
    public void AceptaTextoSinIncidencias()
    {
        Assert.Empty(AnalizadorCodigoBasico.AnalizarTexto("a.cs", "uno\ndos\ntres"));
    }

    [Fact]
    public void DetectaBloqueDuplicadoSinSolapamientos()
    {
        var bloque = "A\nB\nC\nD\nE\nF";
        var h = AnalizadorCodigoBasico.AnalizarTexto("a.cs", bloque + "\n" + bloque);
        var duplicado = Assert.Single(h, x => x.Regla == "BLOQUE_DUPLICADO");
        Assert.Equal(7, duplicado.Linea);
    }

    [Fact]
    public void IgnoraBloquesConLineasEnBlanco()
    {
        var h = AnalizadorCodigoBasico.AnalizarTexto("a.cs", "a\nb\n\nc\nd\ne\na\nb\n\nc\nd\ne");
        Assert.DoesNotContain(h, x => x.Regla == "BLOQUE_DUPLICADO");
    }

    [Fact]
    public void RespetaFinDeLineaWindows()
    {
        var h = AnalizadorCodigoBasico.AnalizarTexto("a.cs", "uno  \r\ndos");
        Assert.Single(h);
        Assert.Equal(1, h[0].Linea);
    }

    [Fact]
    public void ExcluyeCarpetasGeneradasYExtensionesDesconocidas()
    {
        var raiz = Path.Combine(Path.GetTempPath(), "aoupdate_analisis_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(raiz, "obj"));
            File.WriteAllText(Path.Combine(raiz, "obj", "ignorar.cs"), "x  ");
            File.WriteAllText(Path.Combine(raiz, "archivo.exe"), "x  ");
            File.WriteAllText(Path.Combine(raiz, "codigo.cs"), "x  ");
            var resultado = AnalizadorCodigoBasico.AnalizarDirectorio(raiz);
            Assert.Equal(1, resultado.ArchivosAnalizados);
            Assert.Single(resultado.Hallazgos);
            Assert.Equal("codigo.cs", resultado.Hallazgos[0].Archivo);
        }
        finally { if (Directory.Exists(raiz)) Directory.Delete(raiz, true); }
    }

    [Fact]
    public void JsonValidoNoGeneraAvisosDeEstiloPorDefecto()
    {
        var texto = "{\"dato\":\"" + new string('x', 150) + "\"}  ";
        Assert.Empty(AnalizadorCodigoBasico.AnalizarTexto("datos.json", texto));
        var hallazgos = AnalizadorCodigoBasico.AnalizarTexto("datos.json", texto, estiloJson: true);
        Assert.Contains(hallazgos, h => h.Regla == "LINEA_LARGA");
        Assert.Contains(hallazgos, h => h.Regla == "ESPACIOS_FINALES");
    }

    [Fact]
    public void JsonInvalidoSeValidaConAmbasOpciones()
    {
        Assert.Contains(AnalizadorCodigoBasico.AnalizarTexto("datos.JSON", "{]"), h => h.Regla == "JSON_INVALIDO");
        Assert.Contains(AnalizadorCodigoBasico.AnalizarTexto("datos.JSON", "{]", estiloJson: true), h => h.Regla == "JSON_INVALIDO");
    }

    [Fact]
    public void ValidaArgumentos()
    {
        Assert.Throws<ArgumentException>(() => AnalizadorCodigoBasico.AnalizarDirectorio(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => AnalizadorCodigoBasico.AnalizarTexto("a", "x", 0));
    }
    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 1)]
    public void LimiteConfigurable(int limite, int esperado)
    {
        var carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(carpeta);
        try
        {
            for (int i = 0; i < 3; i++) File.WriteAllText(Path.Combine(carpeta, i + ".cs"), "class C {}");
            Assert.Equal(esperado, AnalizadorCodigoBasico.AnalizarDirectorio(carpeta, maxArchivos: limite).ArchivosAnalizados);
            Assert.Equal(esperado, LinterCSharpRoslyn.AnalizarDirectorio(carpeta, maxArchivos: limite).ArchivosComprobados);
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public void CancelacionBasica()
    {
        using var fuente = new System.Threading.CancellationTokenSource();
        fuente.Cancel();
        Assert.Throws<OperationCanceledException>(() => AnalizadorCodigoBasico.AnalizarDirectorio(Path.GetTempPath(), cancelacion: fuente.Token));
    }

    [Fact]
    public void ResumenAgrupaReglas()
    {
        var h = new AnalizadorCodigoBasico.Hallazgo("a", 1, "R", "d");
        Assert.Equal("R: 2", AnalizadorCodigoBasico.ResumirHallazgos(new[] { h, h }));
    }

    [Fact]
    public void CsvProtegeFormulasYComillas()
    {
        var h = new AnalizadorCodigoBasico.Hallazgo("=a", 1, "R", "a;\"b");
        var csv = AnalizadorCodigoBasico.ExportarCsv(new[] { h });
        Assert.Contains("\"'=a\";1;\"R\";\"Información\";\"a;\"\"b\"", csv);
    }
    [Theory]
    [InlineData("CS_SINTAXIS", "Error")]
    [InlineData("COMPLEJIDAD_ALTA", "Advertencia")]
    [InlineData("ESPACIOS_FINALES", "Información")]
    public void CsvIncluyeGravedad(string regla, string gravedad)
    {
        var csv = AnalizadorCodigoBasico.ExportarCsv(new[] { new AnalizadorCodigoBasico.Hallazgo("a.cs", 2, regla, "d") });
        Assert.StartsWith("Archivo;Linea;Regla;Gravedad;Descripcion\r\n", csv);
        Assert.Contains($"\"a.cs\";2;\"{regla}\";\"{gravedad}\";\"d\"", csv);
    }
}
