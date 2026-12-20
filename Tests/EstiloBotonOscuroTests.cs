using System.Drawing;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

// Issue #56: en las ventanas con tema propio (Jira...) un botón desactivado conservaba su color
// de acento (verde, azul o rojo) con texto gris claro encima y se leía mal.
public class EstiloBotonOscuroTests
{
    public static TheoryData<string> Tipos => new() { "primary", "success", "danger", "secondary", "" };

    [Theory]
    [InlineData("primary")]
    [InlineData("success")]
    [InlineData("danger")]
    public void ActivoConservaSuColorDeAcento(string tipo)
        => Assert.NotEqual(EstiloBotonOscuro.Campo, EstiloBotonOscuro.FondoBoton(tipo, true));

    [Fact]
    public void ActivoMantieneLosColoresHabituales()
    {
        Assert.Equal(EstiloBotonOscuro.Azul, EstiloBotonOscuro.FondoBoton("primary", true));
        Assert.Equal(EstiloBotonOscuro.Verde, EstiloBotonOscuro.FondoBoton("success", true));
        Assert.Equal(EstiloBotonOscuro.Rojo, EstiloBotonOscuro.FondoBoton("danger", true));
        Assert.Equal(EstiloBotonOscuro.Campo, EstiloBotonOscuro.FondoBoton("secondary", true));
        Assert.Equal(EstiloBotonOscuro.Campo, EstiloBotonOscuro.FondoBoton("", true));
    }

    [Theory]
    [MemberData(nameof(Tipos))]
    public void DesactivadoUsaElFondoNeutro(string tipo)
        => Assert.Equal(EstiloBotonOscuro.Campo, EstiloBotonOscuro.FondoBoton(tipo, false));

    [Theory]
    [MemberData(nameof(Tipos))]
    public void TextoDesactivadoSeLeeSobreElFondoDesactivado(string tipo)
        => Assert.True(EstiloBotonOscuro.Contraste(EstiloBotonOscuro.TextoDeshabilitado, EstiloBotonOscuro.FondoBoton(tipo, false)) >= 4.5);

    [Theory]
    [InlineData("primary")]
    [InlineData("success")]
    public void ConservarElAcentoDesactivadoNoLlegaAlContrasteMinimo(string tipo)
        => Assert.True(EstiloBotonOscuro.Contraste(EstiloBotonOscuro.TextoDeshabilitado, EstiloBotonOscuro.FondoBoton(tipo, true)) < 4.5);

    [Fact]
    public void ContrasteCoincideConLosValoresDeReferenciaWcag()
    {
        Assert.Equal(21.0, EstiloBotonOscuro.Contraste(Color.Black, Color.White), 3);
        Assert.Equal(1.0, EstiloBotonOscuro.Contraste(Color.Gray, Color.Gray), 3);
        Assert.Equal(EstiloBotonOscuro.Contraste(Color.White, Color.Black), EstiloBotonOscuro.Contraste(Color.Black, Color.White), 6);
    }
}
