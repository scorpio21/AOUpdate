using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class RutaHallazgoCodigoTests
    {
        [Fact]
        public void AceptaArchivoEnCarpetaYSubcarpeta()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "aoupdate-rutas");
            var esperado = Path.GetFullPath(Path.Combine(raiz, "App", "MainForm.cs"));
            Assert.Equal(esperado, RutaHallazgoCodigo.Resolver(raiz, Path.Combine("App", "MainForm.cs")));
        }

        [Fact]
        public void RechazaRutaFueraDeLaCarpeta()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "aoupdate-rutas");
            Assert.Throws<ArgumentException>(() => RutaHallazgoCodigo.Resolver(raiz, Path.Combine("..", "otro.cs")));
        }

        [Fact]
        public void RechazaRutaAbsoluta()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "aoupdate-rutas");
            var absoluta = Path.GetFullPath(Path.Combine(raiz, "App", "MainForm.cs"));
            Assert.Throws<ArgumentException>(() => RutaHallazgoCodigo.Resolver(raiz, absoluta));
        }

        [Fact]
        public void RechazaRutaDePrefijoParecido()
        {
            var raiz = Path.Combine(Path.GetTempPath(), "aoupdate-rutas");
            Assert.Throws<ArgumentException>(() => RutaHallazgoCodigo.Resolver(raiz, Path.Combine("..", "aoupdate-rutas-otro", "archivo.cs")));
        }

        [Fact]
        public void RechazaRutaVacia()
        {
            Assert.Throws<ArgumentException>(() => RutaHallazgoCodigo.Resolver(Path.GetTempPath(), ""));
        }
    }
}
