using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitToastPolicyTests
{
    [Theory]
    [InlineData("success", "Cambios subidos correctamente.", true)]
    [InlineData("success", "Repositorio actualizado.", true)]
    [InlineData("success", "No hay cambios locales. Todo limpio.", false)]
    [InlineData("info", "Agregando cambios...", false)]
    [InlineData("warning", "Cambios locales detectados", false)]
    [InlineData("error", "Error al hacer push: permiso denegado", true)]
    [InlineData("error", "", false)]
    public void MostrarSoloResultadosYErrores(string tipo, string mensaje, bool esperado)
        => Assert.Equal(esperado, GitToastPolicy.DebeMostrar(tipo, mensaje));

    [Fact] public void ResumenEliminaSaltosDeLinea()
        => Assert.Equal("fallo codigo 128", GitToastPolicy.Resumir(" fallo\ncodigo 128 "));

    [Fact] public void ResumenLimitaLongitud()
        => Assert.True(GitToastPolicy.Resumir(new string('x', 250)).Length <= 145);
}
