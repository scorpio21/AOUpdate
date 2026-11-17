using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class ConsoleDockPolicyTests
    {
        [Theory]
        [InlineData(780, 1920, 780)]
        [InlineData(300, 1920, 420)]
        [InlineData(5000, 1920, 1920)]
        [InlineData(780, 300, 300)]
        public void Ancho_Respetado(int solicitada, int disponible, int esperado) =>
            Assert.Equal(esperado, ConsoleDockPolicy.WindowWidth(solicitada, disponible));

        [Theory]
        [InlineData(420, 1080, 420)]
        [InlineData(100, 1080, 250)]
        [InlineData(3000, 1080, 1080)]
        [InlineData(420, 180, 180)]
        public void Alto_Respetado(int solicitada, int disponible, int esperado) =>
            Assert.Equal(esperado, ConsoleDockPolicy.WindowHeight(solicitada, disponible));
    }
}
