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
    public void ValidaArgumentos()
    {
        Assert.Throws<ArgumentException>(() => AnalizadorCodigoBasico.AnalizarDirectorio(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => AnalizadorCodigoBasico.AnalizarTexto("a", "x", 0));
    }
}
