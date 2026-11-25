#nullable enable
using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

public class PreferenciasAnalizadorTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "AOUpdate-analizador-" + Guid.NewGuid().ToString("N"));
    public PreferenciasAnalizadorTests() => Directory.CreateDirectory(carpeta);
    public void Dispose() => Directory.Delete(carpeta, true);

    [Fact]
    public void ConservaPreferencias()
    {
        var ruta = Path.Combine(carpeta, "preferencias.json");
        var p = new PreferenciasAnalizador(0, 25, true, false, true, false, true);
        PreferenciasAnalizador.Guardar(ruta, p);
        Assert.Equal(p, PreferenciasAnalizador.Cargar(ruta));
    }

    [Fact]
    public void UsaValoresPredeterminadosSiNoExiste()
    {
        Assert.Equal(new PreferenciasAnalizador(), PreferenciasAnalizador.Cargar(Path.Combine(carpeta, "ausente.json")));
    }

    [Fact]
    public void ToleraJsonInvalido()
    {
        var ruta = Path.Combine(carpeta, "preferencias.json");
        File.WriteAllText(ruta, "{]");
        Assert.Equal(new PreferenciasAnalizador(), PreferenciasAnalizador.Cargar(ruta));
    }

    [Fact]
    public void AjustaLimitesInvalidos()
    {
        var ruta = Path.Combine(carpeta, "preferencias.json");
        PreferenciasAnalizador.Guardar(ruta, new PreferenciasAnalizador(-1, 1001));
        var p = PreferenciasAnalizador.Cargar(ruta);
        Assert.Equal(0, p.Limite);
        Assert.Equal(1000, p.Umbral);
    }

    [Fact]
    public void ExcluyeDisenadoresEnAmbosMotores()
    {
        File.WriteAllText(Path.Combine(carpeta, "A.Designer.cs"), "class A { }");
        File.WriteAllText(Path.Combine(carpeta, "B.cs"), "class B { }");
        Assert.Equal(2, AnalizadorCodigoBasico.AnalizarDirectorio(carpeta).ArchivosAnalizados);
        Assert.Equal(1, AnalizadorCodigoBasico.AnalizarDirectorio(carpeta, excluirDesigner: true).ArchivosAnalizados);
        Assert.Equal(2, LinterCSharpRoslyn.AnalizarDirectorio(carpeta).ArchivosComprobados);
        Assert.Equal(1, LinterCSharpRoslyn.AnalizarDirectorio(carpeta, excluirDesigner: true).ArchivosComprobados);
    }

    [Fact]
    public void RespetaUmbralConfigurable()
    {
        const string codigo = "class A { int M(bool x) { if (x) return 1; return 0; } }";
        Assert.Contains(AnalizadorCodigoBasico.AnalizarTexto("A.cs", codigo, umbralComplejidad: 2), h => h.Regla == "COMPLEJIDAD_ALTA");
        Assert.DoesNotContain(AnalizadorCodigoBasico.AnalizarTexto("A.cs", codigo, umbralComplejidad: 3), h => h.Regla == "COMPLEJIDAD_ALTA");
    }
}
