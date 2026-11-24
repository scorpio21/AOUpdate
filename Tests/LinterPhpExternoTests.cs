using System;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class LinterPhpExternoTests
    {
        [Fact]
        public void SinErrorNoGeneraHallazgo()
        {
            Assert.Null(LinterPhpExterno.InterpretarSalida("a.php", "No syntax errors detected", 0));
        }

        [Fact]
        public void ErrorIndicaLinea()
        {
            var hallazgo = LinterPhpExterno.InterpretarSalida("src/a.php", "PHP Parse error: syntax error, unexpected token in src/a.php on line 42", 255);
            Assert.NotNull(hallazgo);
            Assert.Equal("PHP_SINTAXIS", hallazgo.Regla);
            Assert.Equal(42, hallazgo.Linea);
            Assert.Equal("src/a.php", hallazgo.Archivo);
        }

        [Fact]
        public void LineaInvalidaUsaPrimera()
        {
            var hallazgo = LinterPhpExterno.InterpretarSalida("a.php", "Parse error: syntax error on line 0", 255);
            Assert.Equal(1, hallazgo!.Linea);
        }

        [Fact]
        public void ErrorSinTextoMantieneRegla()
        {
            var hallazgo = LinterPhpExterno.InterpretarSalida("a.php", "Errores desconocidos", 1);
            Assert.Equal("PHP_SINTAXIS", hallazgo!.Regla);
            Assert.Contains("PHP informó", hallazgo.Descripcion);
        }

        [Fact]
        public void SoportaSalidaConRetornosDeCarro()
        {
            var hallazgo = LinterPhpExterno.InterpretarSalida("a.php", "Aviso\rParse error: token inesperado on line 9\rErrors parsing", 255);
            Assert.Equal(9, hallazgo!.Linea);
        }

        [Fact]
        public void NoAceptaArgumentosNulos()
        {
            Assert.Throws<ArgumentNullException>(() => LinterPhpExterno.InterpretarSalida(null!, "", 1));
            Assert.Throws<ArgumentNullException>(() => LinterPhpExterno.InterpretarSalida("a.php", null!, 1));
        }

        [Fact]
        public void LimitaElMensaje()
        {
            var hallazgo = LinterPhpExterno.InterpretarSalida("a.php", "Parse error: " + new string('x', 500), 1);
            Assert.True(hallazgo!.Descripcion.Length <= 351);
        }
    }
}
