using System;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class LinterJavaScriptExternoTests
    {
        [Fact]
        public void SalidaCorrectaNoGeneraHallazgo() =>
            Assert.Null(LinterJavaScriptExterno.InterpretarSalida("a.js", "", 0));

        [Fact]
        public void ErrorSintaxisConLinea()
        {
            var resultado = LinterJavaScriptExterno.InterpretarSalida("src/app.js", "C:\\src\\app.js:42\nSyntaxError: Unexpected token '}'", 1);
            Assert.NotNull(resultado);
            Assert.Equal("JS_SINTAXIS", resultado.Regla);
            Assert.Equal(42, resultado.Linea);
            Assert.Equal("src/app.js", resultado.Archivo);
        }

        [Fact]
        public void ErrorSinLineaUtilizaUno()
        {
            var resultado = LinterJavaScriptExterno.InterpretarSalida("a.mjs", "SyntaxError: Unexpected token", 1);
            Assert.Equal(1, resultado!.Linea);
        }

        [Fact]
        public void LineaCeroNoSeAcepta()
        {
            var resultado = LinterJavaScriptExterno.InterpretarSalida("a.cjs", "a.cjs:0\nSyntaxError: Error", 1);
            Assert.Equal(1, resultado!.Linea);
        }

        [Fact]
        public void MensajeLargoSeRecorta()
        {
            var resultado = LinterJavaScriptExterno.InterpretarSalida("a.js", "SyntaxError: " + new string('x', 500), 1);
            Assert.True(resultado!.Descripcion.Length <= 351);
        }

        [Fact]
        public void NoPermiteValoresNulos()
        {
            Assert.Throws<ArgumentNullException>(() => LinterJavaScriptExterno.InterpretarSalida(null!, "", 1));
            Assert.Throws<ArgumentNullException>(() => LinterJavaScriptExterno.InterpretarSalida("a.js", null!, 1));
        }

        [Fact]
        public void ErrorDesconocidoGeneraHallazgo()
        {
            var resultado = LinterJavaScriptExterno.InterpretarSalida("a.js", "error general", 1);
            Assert.Contains("Node.js informó", resultado!.Descripcion);
        }
    }
}
