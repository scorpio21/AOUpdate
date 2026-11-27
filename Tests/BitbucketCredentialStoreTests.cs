using AOUpdate.Core;
using Xunit;

public class BitbucketCredentialStoreTests
{
    [Fact]
    public void CloudUsaServidorFijo()
    {
        var datos = BitbucketCredentialStore.Validar(new(true, "https://otro.example", " usuario@example.com ", " token "));
        Assert.Equal("https://api.bitbucket.org", datos.Sitio);
        Assert.Equal("usuario@example.com", datos.Correo);
        Assert.Equal("token", datos.Token);
    }
    [Fact]
    public void ServerConservaRutaBase()
    {
        var datos = BitbucketCredentialStore.Validar(new(false, "https://git.example.com/bitbucket/", "", "token"));
        Assert.Equal("https://git.example.com/bitbucket", datos.Sitio);
    }
    [Theory]
    [InlineData("http://git.example.com")]
    [InlineData("https://usuario:clave@git.example.com")]
    [InlineData("https://git.example.com/?x=1")]
    public void RechazaServidorInseguro(string url) => Assert.Throws<ArgumentException>(() => BitbucketCredentialStore.Validar(new(false, url, "", "token")));
    [Fact]
    public void RechazaTokenConSalto() => Assert.Throws<ArgumentException>(() => BitbucketCredentialStore.Validar(new(true, "", "a@b.com", "abc\ndef")));
    [Fact]
    public void GuardaYEliminaEnWindows()
    {
        if (!OperatingSystem.IsWindows()) return;
        string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string ruta = Path.Combine(dir, "cred.dat");
        try
        {
            var store = new BitbucketCredentialStore(ruta);
            var datos = new BitbucketCredentialStore.Datos(true, "https://api.bitbucket.org", "a@b.com", "token-prueba");
            store.Guardar(datos);
            Assert.Equal(datos, store.Cargar());
            Assert.DoesNotContain("token-prueba", System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(ruta)));
            store.Eliminar();
            Assert.Null(store.Cargar());
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
