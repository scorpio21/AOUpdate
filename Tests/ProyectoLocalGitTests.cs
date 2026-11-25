using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class ProyectoLocalGitTests : IDisposable
{
    private readonly string carpeta = Directory.CreateTempSubdirectory("aoupdate-publicar-").FullName;
    public void Dispose() => Directory.Delete(carpeta, true);

    [Fact]
    public void RechazaRutaRelativa() => Assert.Throws<ArgumentException>(() => ProyectoLocalGit.ValidarCarpeta("proyecto"));

    [Fact]
    public void RechazaCarpetaInexistente() => Assert.Throws<DirectoryNotFoundException>(() => ProyectoLocalGit.ValidarCarpeta(Path.Combine(carpeta, "no-existe")));

    [Fact]
    public void RechazaDirectorioGit()
    {
        var git = Directory.CreateDirectory(Path.Combine(carpeta, ".git")).FullName;
        Assert.Throws<ArgumentException>(() => ProyectoLocalGit.ValidarCarpeta(git));
    }

    [Fact]
    public async Task DetectaCarpetaSinGit()
    {
        var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, CancellationToken.None,
            (_, _, _) => Task.FromResult((128, "", "fatal: not a git repository")));
        Assert.Equal(ProyectoLocalGit.Estado.SinGit, r.Tipo);
        Assert.Empty(Directory.GetFileSystemEntries(carpeta));
    }

    [Fact]
    public async Task NoConfundeGitDanadoConCarpetaSinGit()
    {
        File.WriteAllText(Path.Combine(carpeta, ".git"), "gitdir: inexistente");
        var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, CancellationToken.None,
            (_, _, _) => Task.FromResult((128, "", "fatal: not a git repository")));
        Assert.Equal(ProyectoLocalGit.Estado.NoVerificado, r.Tipo);
    }

    [Fact]
    public async Task DetectaRepositorioBare()
    {
        var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, CancellationToken.None,
            (_, _, _) => Task.FromResult((0, "true\n", "")));
        Assert.Equal(ProyectoLocalGit.Estado.RepositorioBare, r.Tipo);
    }

    [Fact]
    public async Task DetectaSubcarpetaDeRepositorio()
    {
        var sub = Directory.CreateDirectory(Path.Combine(carpeta, "src")).FullName;
        var r = await ProyectoLocalGit.InspeccionarAsync(sub, CancellationToken.None,
            (_, _, args) => Task.FromResult((0, args[1] == "--show-toplevel" ? carpeta : "false", "")));
        Assert.Equal(ProyectoLocalGit.Estado.CarpetaInterior, r.Tipo);
        Assert.Equal(carpeta, r.Raiz);
    }

    [Theory]
    [InlineData(0, "main", "main")]
    [InlineData(1, "", "HEAD separado")]
    public async Task DetectaRamaYRemotos(int codigo, string rama, string esperado)
    {
        var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, CancellationToken.None, (_, _, args) => Task.FromResult(args[0] switch
        {
            "symbolic-ref" => (codigo, rama, ""),
            "remote" => (0, "origin\nupstream\n", ""),
            "rev-parse" when args[1] == "--show-toplevel" => (0, carpeta, ""),
            _ => (0, "false", "")
        }));
        Assert.Equal(ProyectoLocalGit.Estado.Repositorio, r.Tipo);
        Assert.Equal(esperado, r.Rama);
        Assert.Equal("origin\nupstream", r.Remotos);
    }

    [Fact]
    public async Task ErrorNoSeConfundeConAusenciaDeGit()
    {
        var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, CancellationToken.None,
            (_, _, _) => Task.FromResult((128, "", "fatal: detected dubious ownership")));
        Assert.Equal(ProyectoLocalGit.Estado.NoVerificado, r.Tipo);
    }

    [Fact]
    public async Task RespetaCancelacionPrevia()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ProyectoLocalGit.InspeccionarAsync(carpeta, cts.Token,
            (_, _, _) => throw new InvalidOperationException("No debe ejecutar Git")));
    }
}
