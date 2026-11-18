using System;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class ThemeAccentPolicyTests
    {
        [Fact] public void Vacio_Es_Predeterminado() => Assert.Equal("", ThemeAccentPolicy.Normalizar(""));
        [Fact] public void Espacios_Son_Predeterminado() => Assert.Equal("", ThemeAccentPolicy.Normalizar("   "));
        [Fact] public void Mayusculas_Normalizadas() => Assert.Equal("#12A4EF", ThemeAccentPolicy.Normalizar("#12a4ef"));
        [Theory]
        [InlineData("blue")]
        [InlineData("#FFF")]
        [InlineData("#12345678")]
        [InlineData("#G12345")]
        [InlineData("123456")]
        [InlineData("#12345 ")]
        public void Rechaza_Valores_Invalidos(string value) => Assert.Throws<ArgumentException>(() => ThemeAccentPolicy.Normalizar(value));
        [Fact] public void Reconoce_Blanco() => Assert.True(ThemeAccentPolicy.TryParse("#FFFFFF", out _));
        [Fact] public void Reconoce_Negro() => Assert.True(ThemeAccentPolicy.TryParse("#000000", out _));
        [Fact] public void Texto_Blanco_Sobre_Negro() => Assert.Equal(0xFFFFFF, ThemeAccentPolicy.TextoContraste(0));
        [Fact] public void Texto_Negro_Sobre_Blanco() => Assert.Equal(0, ThemeAccentPolicy.TextoContraste(0xFFFFFF));
        [Fact] public void Texto_Blanco_Sobre_Azul() => Assert.Equal(0xFFFFFF, ThemeAccentPolicy.TextoContraste(0x0050A0));
        [Fact] public void Texto_Negro_Sobre_Amarillo() => Assert.Equal(0, ThemeAccentPolicy.TextoContraste(0xFFFF00));
    }
}
