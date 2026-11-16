using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class ContextMenuCommandsTests
    {
        [Fact] public void Carpeta_UsaMarcadorUno()
        {
            Assert.Equal("\"C:\\Apps\\AOUpdate.exe\" \"%1\"",
                ContextMenuCommands.CrearComando(@"C:\Apps\AOUpdate.exe", "%1"));
        }
        [Fact] public void Fondo_UsaMarcadorV()
        {
            Assert.Equal("\"C:\\Apps\\AOUpdate.exe\" \"%V\"",
                ContextMenuCommands.CrearComando(@"C:\Apps\AOUpdate.exe", "%V"));
        }
        [Theory]
        [InlineData("%0")]
        [InlineData("%2")]
        [InlineData("")]
        public void NoAceptaMarcadoresDesconocidos(string marcador)
        {
            Assert.Throws<ArgumentException>(() => ContextMenuCommands.CrearComando(@"C:\Apps\AOUpdate.exe", marcador));
        }
        [Fact] public void RechazaRutaRelativa()
        {
            Assert.Throws<ArgumentException>(() => ContextMenuCommands.CrearComando("AOUpdate.exe", "%1"));
        }
        [Fact] public void RechazaComillasInyectadas()
        {
            Assert.Throws<ArgumentException>(() => ContextMenuCommands.CrearComando("C:\\test\"bad\".exe", "%1"));
        }
        [Fact] public void RechazaEjecutableIncorrecto()
        {
            Assert.Throws<ArgumentException>(() => ContextMenuCommands.ValidarEjecutable(@"C:\Apps\Otro.exe"));
        }
    }
}
