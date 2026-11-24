#nullable enable
using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class DuplicadosCSharpRoslynTests
{
    private const string Cuerpo = "{ int total = 0; total += 10; total *= 2; total -= 3; total += 4; System.Console.WriteLine(total); }";
    private static string Clase(string cuerpo1, string cuerpo2) =>
        "class C { void A() " + cuerpo1 + "\nvoid B() " + cuerpo2 + " }";

    [Fact]
    public void DetectaCuerposIgualesEnMismoArchivo()
    {
        var h = Assert.Single(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(Cuerpo, Cuerpo)), x => x.Regla == "CS_DUPLICADO");
        Assert.Equal(2, h.Linea);
        Assert.Contains("A.cs:1", h.Descripcion);
    }

    [Fact]
    public void IgnoraComentariosYFormato()
    {
        var otro = Cuerpo.Replace("total += 10;", "// comentario\n total+=10;\n");
        Assert.Single(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(Cuerpo, otro)), x => x.Regla == "CS_DUPLICADO");
    }

    [Fact]
    public void ConservaDiferenciasDeLiterales() =>
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(Cuerpo, Cuerpo.Replace("10", "11"))), x => x.Regla == "CS_DUPLICADO");

    [Fact]
    public void ConservaDiferenciasDeIdentificadores() =>
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(Cuerpo, Cuerpo.Replace("total", "saldo"))), x => x.Regla == "CS_DUPLICADO");

    [Fact]
    public void IgnoraCuerposPequenos() =>
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase("{ int x = 0; }", "{ int x = 0; }")), x => x.Regla == "CS_DUPLICADO");

    [Fact]
    public void IgnoraCuerposConErrores() =>
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(Cuerpo.Replace("10;", ";"), Cuerpo.Replace("10;", ";"))), x => x.Regla == "CS_DUPLICADO");

    [Fact]
    public void IgnoraDirectivasCondicionales()
    {
        var otro = Cuerpo.Replace("int total", "\n#if true\n int total").Replace("total +=", "\n#endif\n total +=");
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", Clase(otro, otro)), x => x.Regla == "CS_DUPLICADO");
    }

    [Fact]
    public void NoAfectaOtrosLenguajes() =>
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.js", Clase(Cuerpo, Cuerpo)), x => x.Regla == "CS_DUPLICADO");

    [Fact]
    public void DetectaDuplicadosEntreArchivosYSinMezclarEjecuciones()
    {
        var ruta = Path.Combine(Path.GetTempPath(), "aoupdate_dup_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(ruta);
            File.WriteAllText(Path.Combine(ruta, "A.cs"), "class A { void M() " + Cuerpo + " }");
            File.WriteAllText(Path.Combine(ruta, "B.cs"), "class B { void N() " + Cuerpo + " }");
            for (int i = 0; i < 2; i++)
            {
                var h = Assert.Single(AnalizadorCodigoBasico.AnalizarDirectorio(ruta).Hallazgos, x => x.Regla == "CS_DUPLICADO");
                Assert.Equal("B.cs", h.Archivo);
                Assert.Contains("A.cs:1", h.Descripcion);
            }
        }
        finally { Directory.Delete(ruta, true); }
    }

    [Fact]
    public void MantieneReglaAnteriorDeBloques() =>
        Assert.Contains(AnalizadorCodigoBasico.AnalizarTexto("A.php", "a\nb\nc\nd\ne\nf\na\nb\nc\nd\ne\nf"), x => x.Regla == "BLOQUE_DUPLICADO");
}
