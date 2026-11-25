using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class PreparacionProyectoGitTests : IDisposable
{
    private readonly string carpeta = Directory.CreateTempSubdirectory("aoupdate-init-").FullName;
    public void Dispose() => Directory.Delete(carpeta, true);

    [Theory]
    [InlineData("C#", "TestResults/")]
    [InlineData("Visual Basic", "*.vbw")]
    [InlineData("PHP", "vendor/")]
    [InlineData("Godot", ".godot/")]
    [InlineData("Genérica", "*.key")]
    public void PlantillasIncluyenProteccion(string lenguaje, string patron)
    {
        var texto = PreparacionProyectoGit.Plantilla(lenguaje);
        Assert.Contains(patron, texto);
        Assert.Contains(".env\n", texto);
        Assert.Contains("bin/\n", texto);
    }

    [Fact]
    public void RechazaPlantillaDesconocida() => Assert.Throws<ArgumentException>(() => PreparacionProyectoGit.Plantilla("otro"));

    [Fact]
    public async Task RechazaRamaComoOpcion()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => PreparacionProyectoGit.InicializarAsync(carpeta, "--bare", CancellationToken.None));
        Assert.False(Directory.Exists(Path.Combine(carpeta, ".git")));
    }

    [Fact]
    public async Task RespetaCancelacionAntesDeInicializar()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => PreparacionProyectoGit.InicializarAsync(carpeta, "main", new CancellationToken(true)));
        Assert.Empty(Directory.GetFileSystemEntries(carpeta));
    }

    [Fact]
    public async Task RechazaPlantillaVacia()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => PreparacionProyectoGit.CrearGitignoreAsync(carpeta, " ", CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(carpeta, ".gitignore")));
    }
}
