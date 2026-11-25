using AOUpdate.Core;
using Xunit;

public class PrimerCommitProyectoTests
{
    [Theory]
    [InlineData("src/.env", true)]
    [InlineData("src/bin/a.dll", true)]
    [InlineData("cert.PFX", true)]
    [InlineData("src/main.cs", false)]
    [InlineData("README.md", false)]
    public void ClasificaRutas(string ruta, bool esperado) => Assert.Equal(esperado, PrimerCommitProyecto.RutaSensible(ruta));

    [Theory]
    [InlineData("-----BEGIN PRIVATE KEY-----", true)]
    [InlineData("token = \"123456789abcdef\"", true)]
    [InlineData("var count = 42;", false)]
    public void ClasificaContenido(string texto, bool esperado) => Assert.Equal(esperado, PrimerCommitProyecto.PosibleSecreto(texto));
}
