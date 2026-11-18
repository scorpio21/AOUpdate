using System;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class ThemePalettePolicyTests
    {
        [Fact] public void ColorOpcionalVacio() => Assert.Equal("", ThemePalettePolicy.ValidarColorOpcional(""));
        [Fact] public void ColorNormaliza() => Assert.Equal("#AABBCC", ThemePalettePolicy.ValidarColorOpcional("#aabbcc"));
        [Theory]
        [InlineData("red")]
        [InlineData("#FF000000")]
        [InlineData("#ZZZZZZ")]
        public void ColorInvalidoNoAdmitido(string s) => Assert.Throws<ArgumentException>(() => ThemePalettePolicy.ValidarColorOpcional(s));
        [Fact] public void ColoresOpcionalesInvalidosSeIgnoran() => Assert.Null(ThemePalettePolicy.ColorRgb("invalid"));
        [Fact] public void BlancoNegroLegible() => Assert.True(ThemePalettePolicy.TextoLegible(0xFFFFFF, 0));
        [Fact] public void BlancoBlancoNoLegible() => Assert.False(ThemePalettePolicy.TextoLegible(0xFFFFFF, 0xFFFFFF));
        [Fact] public void CorrigeTextoIlegible() => Assert.Equal(0, ThemePalettePolicy.TextoLegibleOAutomatico(0xFFFFFF, 0xFFFFFF));
        [Fact] public void RespetaTextoLegible() => Assert.Equal(0xFFFFFF, ThemePalettePolicy.TextoLegibleOAutomatico(0, 0xFFFFFF));
        [Fact] public void ContrasteSimetrico() => Assert.Equal(ThemePalettePolicy.RelacionContraste(0, 0xFFFFFF), ThemePalettePolicy.RelacionContraste(0xFFFFFF, 0), 8);
        [Theory]
        [InlineData("fondo.png")]
        [InlineData("fondo.jpg")]
        [InlineData("fondo.JPEG")]
        public void AdmiteImagenes(string s) => Assert.True(ThemePalettePolicy.ImagenAdmitida(s));
        [Theory]
        [InlineData("fondo.exe")]
        [InlineData("fondo.svg")]
        [InlineData("")]
        public void RechazaOtrasImagenes(string s) => Assert.False(ThemePalettePolicy.ImagenAdmitida(s));
    }
}
