using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class RepositoryLayoutPolicyTests
    {
        [Theory]
        [InlineData(187, 1040, 187)]
        [InlineData(250, 1040, 250)]
        [InlineData(-20, 1040, 170)]
        [InlineData(900, 1040, 400)]
        [InlineData(400, 900, 372)]
        [InlineData(9999, 900, 372)]
        [InlineData(187, 500, 170)]
        public void RespetaLimites(int ancho, int ventana, int esperado) =>
            Assert.Equal(esperado, RepositoryLayoutPolicy.ClampSidebarWidth(ancho, ventana));

        [Fact]
        public void Contenido_Ocupa_Espacio_Restante()
        {
            Assert.Equal(212, RepositoryLayoutPolicy.ContentLeft(187));
            Assert.Equal(805, RepositoryLayoutPolicy.ContentWidth(1040, 187));
        }

        [Fact]
        public void Restaurar_Default() =>
            Assert.Equal(187, RepositoryLayoutPolicy.DefaultSidebarWidth);

        [Fact]
        public void Ventana_Pequena_No_Devuelve_Ancho_Negativo() =>
            Assert.True(RepositoryLayoutPolicy.ContentWidth(200, 170) > 0);
    }
}
