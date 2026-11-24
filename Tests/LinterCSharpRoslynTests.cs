#nullable enable
using System;
using System.IO;
using System.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class LinterCSharpRoslynTests
    {
        [Fact]
        public void SintaxisCorrectaNoProduceHallazgos() =>
            Assert.Empty(LinterCSharpRoslyn.AnalizarTexto("src/A.cs", "class A { int Sumar(int a, int b) => a + b; }"));

        [Fact]
        public void ErrorDeSintaxisDevuelveArchivoLineaYRegla()
        {
            var resultado = LinterCSharpRoslyn.AnalizarTexto("src/A.cs", "class A {\n void M() {\n int n = ;\n }\n}");
            Assert.Contains(resultado, h => h.Archivo == "src/A.cs" && h.Linea == 3 &&
                h.Regla == "CS_SINTAXIS" && h.Descripcion.Contains("CS", StringComparison.Ordinal));
        }

        [Fact]
        public void NoAnalizaArchivosDeOtrosLenguajes() =>
            Assert.Empty(LinterCSharpRoslyn.AnalizarTexto("src/A.js", "int n = ;"));

        [Fact]
        public void IgnoraErroresSemanticosSinCompilar()
        {
            Assert.Empty(LinterCSharpRoslyn.AnalizarTexto("A.cs", "class A { void M() { TipoInexistente x; } }"));
        }

        [Fact]
        public void ExigeArgumentosNoNulos()
        {
            Assert.Throws<ArgumentNullException>(() => LinterCSharpRoslyn.AnalizarTexto(null!, ""));
            Assert.Throws<ArgumentNullException>(() => LinterCSharpRoslyn.AnalizarTexto("A.cs", null!));
        }

        [Fact]
        public void AnalizaCarpetaExcluyendoBinYArchivosNoCSharp()
        {
            var carpeta = Path.Combine(Path.GetTempPath(), "AOUpdateRoslyn_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(Path.Combine(carpeta, "bin"));
                File.WriteAllText(Path.Combine(carpeta, "A.cs"), "class A { int x = ; }");
                File.WriteAllText(Path.Combine(carpeta, "bin", "B.cs"), "class B { int x = ; }");
                File.WriteAllText(Path.Combine(carpeta, "C.txt"), "texto");
                var resultado = LinterCSharpRoslyn.AnalizarDirectorio(carpeta);
                Assert.Equal(1, resultado.ArchivosComprobados);
                Assert.NotEmpty(resultado.Hallazgos);
                Assert.All(resultado.Hallazgos, h => Assert.Equal("A.cs", h.Archivo));
            }
            finally { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
        }

        [Fact]
        public void ComplejidadReconoceMetodoDeExpresion()
        {
            var h = Assert.Single(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { int M(int x) => x > 0 && x < 10 ? 1 : 0; }", 3));
            Assert.Contains("complejidad ciclomática 3", h.Descripcion);
        }

        [Fact]
        public void ComplejidadNoSumaFuncionesLocalesAlMetodoExterior()
        {
            var h = Assert.Single(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { void M() { int Local(int x) => x > 0 ? 1 : 0; } }", 2));
            Assert.StartsWith("Local:", h.Descripcion);
        }

        [Fact]
        public void ComplejidadNoSumaLambdasAlMetodoExterior()
        {
            var h = Assert.Single(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { void M() { System.Func<int,int> f = x => x > 0 ? 1 : 0; } }", 2));
            Assert.StartsWith("función anónima:", h.Descripcion);
        }

        [Fact]
        public void ComplejidadCuentaBuclesYCondiciones()
        {
            var h = Assert.Single(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { void M() { for (;;) { if (true || false) break; } } }", 4));
            Assert.Contains("complejidad ciclomática 4", h.Descripcion);
        }

        [Fact]
        public void ComplejidadIgnoraComentariosYCadenas()
        {
            Assert.Empty(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { string M() { /* if || */ return \"if while &&\"; } }", 2));
        }

        [Fact]
        public void ComplejidadCuentaBrazosSwitchSinComodin()
        {
            var h = Assert.Single(LinterCSharpRoslyn.AnalizarComplejidad("A.cs",
                "class A { int M(int x) => x switch { 1 => 1, 2 => 2, _ => 0 }; }", 3));
            Assert.Contains("complejidad ciclomática 3", h.Descripcion);
        }

        [Fact]
        public void ComplejidadIgnoraOtrosLenguajesYValidaUmbral()
        {
            Assert.Empty(LinterCSharpRoslyn.AnalizarComplejidad("A.js", "if (true) {}", 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => LinterCSharpRoslyn.AnalizarComplejidad("A.cs", "", 1));
        }

        [Fact]
        public void DirectorioInexistenteGeneraError() =>
            Assert.Throws<DirectoryNotFoundException>(() => LinterCSharpRoslyn.AnalizarDirectorio(
                Path.Combine(Path.GetTempPath(), "AOUpdateNoExiste_" + Guid.NewGuid().ToString("N"))));
    }
}
