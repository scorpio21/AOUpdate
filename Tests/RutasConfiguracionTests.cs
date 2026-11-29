using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public sealed class RutasConfiguracionTests : IDisposable
{
    private readonly string raiz = Path.Combine(Path.GetTempPath(), "AOUpdate-portable-" + Guid.NewGuid().ToString("N"));
    private string Antigua => Path.Combine(raiz, "antigua");
    private string Destino => Path.Combine(raiz, "Configuracion");
    private string Json => Path.Combine(raiz, "Json");
    private static void Escribir(string carpeta, string nombre, string contenido)
    {
        string ruta = Path.Combine(carpeta, nombre);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        File.WriteAllText(ruta, contenido);
    }
    private void Migrar() => RutasConfiguracion.Migrar(Destino, Antigua, Json);

    [Fact]
    public void PrimeraEjecucionCreaCarpetaPortable()
    {
        Assert.True(RutasConfiguracion.Preparar(Destino, Antigua, Json));
        Assert.True(Directory.Exists(Destino));
    }
    [Fact]
    public void CopiaCredencialesSinModificarOrigen()
    {
        Escribir(Antigua, "bitbucket_credentials.dat", "cifrado de ejemplo");
        Migrar();
        Assert.Equal(File.ReadAllBytes(Path.Combine(Antigua, "bitbucket_credentials.dat")), File.ReadAllBytes(Path.Combine(Destino, "bitbucket_credentials.dat")));
    }
    [Fact]
    public void ConservaConfiguracionPortableExistente()
    {
        Escribir(Antigua, "config.json", "anterior");
        Escribir(Destino, "config.json", "portable");
        Migrar();
        Assert.Equal("portable", File.ReadAllText(Path.Combine(Destino, "config.json")));
    }
    [Fact]
    public void NoResucitaCredencialesEliminadasDespuesDeMigrar()
    {
        Escribir(Antigua, "jira_credentials.dat", "cifrado");
        Migrar();
        File.Delete(Path.Combine(Destino, "jira_credentials.dat"));
        Migrar();
        Assert.False(File.Exists(Path.Combine(Destino, "jira_credentials.dat")));
    }
    [Fact]
    public void MigraSubcarpetasYRespetaArchivosExistentes()
    {
        Escribir(Antigua, "temas/imagenes/fondo.png", "imagen");
        Escribir(Antigua, "iconos-importados/icono.ico", "anterior");
        Escribir(Destino, "iconos-importados/icono.ico", "nuevo");
        Migrar();
        Assert.Equal("imagen", File.ReadAllText(Path.Combine(Destino, "temas/imagenes/fondo.png")));
        Assert.Equal("nuevo", File.ReadAllText(Path.Combine(Destino, "iconos-importados/icono.ico")));
    }
    [Fact]
    public void PriorizaAppDataSobreJsonHistorico()
    {
        Escribir(Antigua, "config.json", "actual");
        Escribir(Json, "config.json", "historico");
        Escribir(Json, "configGIT.json", "historico git");
        Migrar();
        Assert.Equal("actual", File.ReadAllText(Path.Combine(Destino, "config.json")));
        Assert.Equal("historico git", File.ReadAllText(Path.Combine(Destino, "configGIT.json")));
    }
    [Fact]
    public void UsaAppDataSiNoSePuedeCrearCarpetaPortable()
    {
        Escribir(raiz, "Configuracion", "archivo bloqueante");
        Escribir(Json, "config.json", "historico");
        Assert.False(RutasConfiguracion.Preparar(Destino, Antigua, Json));
        Assert.Equal("historico", File.ReadAllText(Path.Combine(Antigua, "config.json")));
    }
    public void Dispose() { if (Directory.Exists(raiz)) Directory.Delete(raiz, true); }
}
