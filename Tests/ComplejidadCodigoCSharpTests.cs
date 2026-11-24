#nullable enable
using System;
using System.Linq;
using AOUpdate.Core;
using Xunit;

public class ComplejidadCodigoCSharpTests
{
    [Fact]
    public void DetectaMetodoConMuchasDecisiones()
    {
        const string codigo = "class A {\n public int Calcular(int x) {\n" +
            "if(x>0) x++;\nif(x>1) x++;\nif(x>2) x++;\nif(x>3) x++;\n" +
            "if(x>4) x++;\nif(x>5) x++;\nif(x>6) x++;\nif(x>7) x++;\n" +
            "if(x>8) x++;\nreturn x;\n}\n}";
        var hallazgo = Assert.Single(ComplejidadCodigoCSharp.Analizar("A.cs", codigo));
        Assert.Equal("COMPLEJIDAD_ALTA", hallazgo.Regla);
        Assert.Equal(2, hallazgo.Linea);
        Assert.Contains("Calcular", hallazgo.Descripcion);
        Assert.Contains("10", hallazgo.Descripcion);
    }

    [Fact]
    public void IgnoraComentariosYCadenasConPalabrasDeControl()
    {
        const string codigo = "class A {\n public void F() {\n" +
            "// if if if if if if if\n" +
            "string texto = \"if while catch for for for\";\n" +
            "/* if if if if */\n if (true) { }\n }\n}";
        Assert.Empty(ComplejidadCodigoCSharp.Analizar("A.cs", codigo));
    }

    [Fact]
    public void IgnoraOtrosLenguajesYMetodosSimples()
    {
        const string codigo = "class A { public int Sumar(int a, int b) { return a + b; } }";
        Assert.Empty(ComplejidadCodigoCSharp.Analizar("A.cs", codigo));
        Assert.Empty(ComplejidadCodigoCSharp.Analizar("A.php", codigo));
    }

    [Fact]
    public void PermitePersonalizarElUmbral()
    {
        const string codigo = "class A {\n int F(int n) { if(n>0) n++; if(n>1) n++; return n; }\n}";
        Assert.Single(ComplejidadCodigoCSharp.Analizar("A.cs", codigo, 3));
        Assert.Empty(ComplejidadCodigoCSharp.Analizar("A.cs", codigo, 4));
    }

    [Fact]
    public void SeIntegraConElAnalizadorGeneral()
    {
        const string codigo = "class A {\n int F(int n) {\n" +
            "if(n>0)n++;\nif(n>1)n++;\nif(n>2)n++;\nif(n>3)n++;\n" +
            "if(n>4)n++;\nif(n>5)n++;\nif(n>6)n++;\nif(n>7)n++;\nif(n>8)n++;\nreturn n;\n}\n}";
        Assert.Contains(AnalizadorCodigoBasico.AnalizarTexto("A.cs", codigo),
            h => h.Regla == "COMPLEJIDAD_ALTA");
    }

    [Fact]
    public void ValidaArgumentos()
    {
        Assert.Throws<ArgumentNullException>(() => ComplejidadCodigoCSharp.Analizar(null!, ""));
        Assert.Throws<ArgumentNullException>(() => ComplejidadCodigoCSharp.Analizar("A.cs", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => ComplejidadCodigoCSharp.Analizar("A.cs", "", 1));
    }
}
