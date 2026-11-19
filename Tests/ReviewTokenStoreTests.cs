using AOUpdate.Core;
using System;
using System.IO;
using Xunit;

public class ReviewTokenStoreTests
{
    [Fact] public void ClaveGitHubFija() => Assert.Equal("github.com", ReviewTokenStore.Clave(false, ""));
    [Fact] public void ClaveGitLabAislada() => Assert.NotEqual(
        ReviewTokenStore.Clave(true, "https://gitlab.com"),
        ReviewTokenStore.Clave(true, "https://gitlab.ejemplo.com"));
    [Theory]
    [InlineData("http://gitlab.com")]
    [InlineData("https://usuario:pass@gitlab.com")]
    [InlineData("https://gitlab.com/api/v4")]
    public void RechazaServidorInseguro(string url) => Assert.Throws<ArgumentException>(() =>
        ReviewTokenStore.Clave(true, url));
    [Fact] public void TokenVacioRechazado()
    {
        var store = new ReviewTokenStore(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"));
        Assert.Throws<ArgumentException>(() => store.Guardar(false, "", " "));
    }
    [Fact] public void GuardaCifradoRecuperaYElimina()
    {
        if (!OperatingSystem.IsWindows()) return;
        var ruta = Path.Combine(Path.GetTempPath(), "aoupdate-token-test-" + Guid.NewGuid() + ".json");
        try
        {
            var store = new ReviewTokenStore(ruta);
            store.Guardar(false, "", "github_pat_PRUEBA_NO_REAL");
            Assert.True(store.Existe(false, ""));
            Assert.DoesNotContain("github_pat_PRUEBA_NO_REAL", File.ReadAllText(ruta));
            Assert.Equal("github_pat_PRUEBA_NO_REAL", store.Cargar(false, ""));
            store.Eliminar(false, "");
            Assert.False(store.Existe(false, ""));
            Assert.Equal("", store.Cargar(false, ""));
        }
        finally { if (File.Exists(ruta)) File.Delete(ruta); }
    }
}
