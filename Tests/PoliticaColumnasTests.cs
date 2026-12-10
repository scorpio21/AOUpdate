using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public sealed class PoliticaColumnasTests
{
    [Theory]
    [InlineData(-307, true)]
    [InlineData(-327, true)]
    [InlineData(-305, true)]
    [InlineData(-325, true)]
    [InlineData(-300, false)]
    [InlineData(-301, false)]
    [InlineData(-320, false)]
    [InlineData(-321, false)]
    public void SoloGestosDeCabeceraMarcanAnchoManual(int codigo, bool esperado)
    {
        Assert.Equal(esperado, PoliticaColumnas.EsCambioManualCabecera(codigo));
    }

    [Fact]
    public void ContenidoIncluyeMargen()
    {
        Assert.Equal(224, PoliticaColumnas.Contenido(200, 24, 1400));
    }

    [Fact]
    public void ContenidoMuyLargoSeLimitaSinDesbordar()
    {
        Assert.Equal(1400, PoliticaColumnas.Contenido(int.MaxValue, 24, 1400));
    }

    [Fact]
    public void UltimaColumnaCompletaEspacioRestante()
    {
        Assert.Equal(620, PoliticaColumnas.Relleno(200, 1000, 380));
    }

    [Fact]
    public void ActionsConservaAnchurasDeDatosAunqueNoQuepanEnLaVentana()
    {
        // Valores de medición representativos de ID, workflow, estado y ruta.
        int[] anchos = { 110, 245, 90, 370 };
        long ocupado = anchos.Take(3).Sum();
        Assert.Equal(370, PoliticaColumnas.Relleno(anchos[3], 700, ocupado));
        Assert.Equal(555, PoliticaColumnas.Relleno(anchos[3], 1000, ocupado));
    }

    [Fact]
    public void NoSeReduceContenidoCuandoNoCabe()
    {
        Assert.Equal(200, PoliticaColumnas.Relleno(200, 500, 450));
    }
    [Fact]
    public void AuditoriaLimitaRutaSinReducirOtrasColumnas()
    {
        Assert.Equal(280, PoliticaColumnas.LimiteAutomatico(1, 1, 280));
        Assert.Equal(1400, PoliticaColumnas.LimiteAutomatico(6, 1, 280));
        Assert.Equal(1400, PoliticaColumnas.LimiteAutomatico(1, -1, 1400));
        Assert.Equal(280, PoliticaColumnas.Contenido(555, 24, PoliticaColumnas.LimiteAutomatico(1, 1, 280)));
    }

    [Fact]
    public void AuditoriaDejaEspacioParaDiagnosticoYPermiteScroll()
    {
        long ocupado = 120 + 280 + 86 + 94 + 70 + 90;
        Assert.Equal(308, PoliticaColumnas.Relleno(130, 1048, ocupado));
        Assert.Equal(130, PoliticaColumnas.Relleno(130, 700, ocupado));
    }
}
