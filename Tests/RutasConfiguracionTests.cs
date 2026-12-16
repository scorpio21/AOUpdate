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
    [Theory]
    [InlineData("Debug")]
    [InlineData("Release")]
    public void DetectaLasDosSalidasDelProyecto(string modo)
    {
        Escribir(raiz, "AOUpdate.csproj", "<Project/>");
        Escribir(raiz, "AOUpdate.sln", "solucion");
        var salida = Path.Combine(raiz, "bin", modo, "net10.0-windows");
        Assert.Equal(raiz, RutasConfiguracion.RaizDesarrollo(salida));
    }
    [Fact]
    public void NoCentralizaInstalacionesPublicadas()
    {
        Escribir(raiz, "AOUpdate.csproj", "<Project/>");
        Escribir(raiz, "AOUpdate.sln", "solucion");
        Assert.Null(RutasConfiguracion.RaizDesarrollo(Path.Combine(raiz, "Instalado")));
        Assert.Null(RutasConfiguracion.RaizDesarrollo(Path.Combine(raiz, "publish")));
    }
    [Fact]
    public void UnificaSinSobrescribirNiModificarBytesDpapi()
    {
        string debug = Path.Combine(raiz, "bin", "Debug", "net10.0-windows");
        string release = Path.Combine(raiz, "bin", "Release", "net10.0-windows");
        var secreto = new byte[] { 0, 1, 200, 255, 17 };
        string compartida = Path.Combine(raiz, "Configuracion");
        Escribir(compartida, "config.json", "preferencia central");
        Escribir(Path.Combine(debug, "Configuracion"), "config.json", "debug");
        Escribir(Path.Combine(release, "Configuracion"), "config.json", "release");
        Directory.CreateDirectory(Path.Combine(debug, "Configuracion"));
        File.WriteAllBytes(Path.Combine(debug, "Configuracion", "github_maintenance.dat"), secreto);
        Escribir(Path.Combine(release, "Configuracion"), "configGIT.json", "release git");
        RutasConfiguracion.UnificarDesarrollo(compartida, raiz, debug);
        Assert.Equal("preferencia central", File.ReadAllText(Path.Combine(compartida, "config.json")));
        Assert.Equal("release git", File.ReadAllText(Path.Combine(compartida, "configGIT.json")));
        Assert.Equal(secreto, File.ReadAllBytes(Path.Combine(compartida, "github_maintenance.dat")));
        File.Delete(Path.Combine(compartida, "github_maintenance.dat"));
        RutasConfiguracion.UnificarDesarrollo(compartida, raiz, release);
        Assert.False(File.Exists(Path.Combine(compartida, "github_maintenance.dat")));
    }
    // Simula la carpeta que dejó una ejecución como administrador en Program Files:
    // existe y se puede leer, pero el usuario normal no puede escribir en ella.
    private static void DenegarEscritura(string carpeta, bool denegar)
    {
        var icacls = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("icacls",
            // Solo derechos de escritura: (W) incluiría SYNCHRONIZE e impediría también leer.
            denegar ? $"\"{carpeta}\" /deny *S-1-1-0:(WD,AD,WEA,WA)" : $"\"{carpeta}\" /remove:d *S-1-1-0")
            { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true })!;
        icacls.StandardOutput.ReadToEnd();
        icacls.WaitForExit();
        Assert.Equal(0, icacls.ExitCode);
    }

    [Fact]
    public void ComoAdministradorNoCreaCarpetaPortableNueva()
    {
        Escribir(Antigua, "config.json", "appdata");
        Assert.False(RutasConfiguracion.Preparar(Destino, Antigua, Json, elevado: true));
        Assert.False(Directory.Exists(Destino));
        Assert.Equal("appdata", File.ReadAllText(Path.Combine(Antigua, "config.json")));
        // El siguiente arranque normal crea la carpeta portable con los datos de AppData.
        Assert.True(RutasConfiguracion.Preparar(Destino, Antigua, Json));
        Assert.Equal("appdata", File.ReadAllText(Path.Combine(Destino, "config.json")));
    }

    [Fact]
    public void ComoAdministradorUsaCarpetaPortableExistente()
    {
        Escribir(Destino, "config.json", "portable");
        Assert.True(RutasConfiguracion.Preparar(Destino, Antigua, Json, elevado: true));
    }

    [Fact]
    public void CarpetaSinEscrituraTrasUsarAppDataVuelveAAppDataYRecupera()
    {
        // AppData ya era el almacén alternativo (tiene la marca de migración).
        Escribir(Antigua, "config.json", "appdata");
        RutasConfiguracion.Migrar(Antigua, Antigua, Json);
        // La sesión elevada dejó en la carpeta portable un archivo nuevo y otro modificado.
        Escribir(Destino, "config.json", "elevada");
        Escribir(Destino, "temas/nuevo.json", "tema elevado");
        DenegarEscritura(Destino, true);
        try
        {
            Assert.False(RutasConfiguracion.Preparar(Destino, Antigua, Json));
        }
        finally { DenegarEscritura(Destino, false); }
        Assert.Equal("appdata", File.ReadAllText(Path.Combine(Antigua, "config.json")));
        Assert.Equal("tema elevado", File.ReadAllText(Path.Combine(Antigua, "temas/nuevo.json")));
    }

    [Fact]
    public void PortableSinEscrituraYSinAppDataPreviaDetieneArranque()
    {
        Escribir(Destino, "config.json", "portable");
        DenegarEscritura(Destino, true);
        try
        {
            Assert.ThrowsAny<UnauthorizedAccessException>(() => RutasConfiguracion.Preparar(Destino, Antigua, Json));
        }
        finally { DenegarEscritura(Destino, false); }
        Assert.False(File.Exists(Path.Combine(Antigua, "config.json")));
    }

    [Fact]
    public void AvisoDeAppDataSoloLaPrimeraVez()
    {
        Directory.CreateDirectory(Antigua);
        Assert.True(RutasConfiguracion.RegistrarAvisoAppData(Antigua));
        Assert.False(RutasConfiguracion.RegistrarAvisoAppData(Antigua));
    }

    [Fact]
    public void ArranqueMuestraAvisoDeAppDataSoloSiEsNuevo()
    {
        var programa = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "Program.txt"));
        Assert.Contains("RutasConfiguracion.RegistrarAvisoAppData(AOUpdate.Core.RutasConfiguracion.Directorio)", programa);
    }

    public void Dispose() { if (Directory.Exists(raiz)) Directory.Delete(raiz, true); }
}
