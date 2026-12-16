using AOUpdate.Core;
using Xunit;
using Item = AOUpdate.Core.GitCommitFileSelection.Item;

namespace AOUpdate.Tests;

public sealed class GitCommitMessageGeneratorTests
{
    [Fact]
    public void NumstatIgnoraBinariosYLineasVacias()
    {
        var r = GitCommitMessageGenerator.ParsearNumstat("5\t2\tForms/A.cs\r\n-\t-\tManual/AOUpdate.chm\n\n12\t0\tdocs/x.md\n");
        Assert.Equal(new GitCommitMessageGenerator.Lineas(5, 2), r["Forms/A.cs"]);
        Assert.Equal(new GitCommitMessageGenerator.Lineas(12, 0), r["docs/x.md"]);
        Assert.False(r.ContainsKey("Manual/AOUpdate.chm"));
    }

    [Theory]
    [InlineData("docs", "docs/Manual.txt", "CHANGELOG.md")]
    [InlineData("test", "Tests/ATests.cs", "Tests/BTests.cs")]
    [InlineData("chore", ".github/workflows/build.yml", "AOUpdate.csproj")]
    [InlineData("chore", "CHANGELOG.md", "installer.iss")]
    [InlineData("fix", "Forms/A.cs", "CHANGELOG.md")]
    public void TipoSegunLosArchivos(string esperado, string a, string b)
    {
        var tipo = GitCommitMessageGenerator.Tipo(new[] { new Item(" M", a), new Item(" M", b) });
        Assert.Equal(esperado, tipo);
    }

    [Fact]
    public void CodigoNuevoEsFeat()
    {
        Assert.Equal("feat", GitCommitMessageGenerator.Tipo(new[] { new Item(" M", "Forms/A.cs"), new Item("??", "Core/Nuevo.cs") }));
        // Una prueba nueva sola no convierte el cambio en feat.
        Assert.Equal("fix", GitCommitMessageGenerator.Tipo(new[] { new Item(" M", "Forms/A.cs"), new Item("??", "Tests/NuevoTests.cs") }));
    }

    [Fact]
    public void TituloPrefiereCodigoConMasLineas()
    {
        var archivos = new[]
        {
            new Item(" M", "CHANGELOG.md"),
            new Item(" M", "Forms/Pequeno.cs"),
            new Item(" M", "Forms/Grande.cs"),
            new Item(" M", "Core/Medio.cs"),
        };
        var lineas = new Dictionary<string, GitCommitMessageGenerator.Lineas>
        {
            ["CHANGELOG.md"] = new(500, 0),
            ["Forms/Pequeno.cs"] = new(1, 0),
            ["Forms/Grande.cs"] = new(40, 10),
            ["Core/Medio.cs"] = new(10, 2),
        };
        Assert.Equal("actualizar Grande, Medio y 1 más", GitCommitMessageGenerator.Titulo(archivos, lineas));
    }

    [Fact]
    public void MensajeAgrupaPorEstadoConRecuentos()
    {
        var archivos = new[]
        {
            new Item(" M", "Forms/A.cs"),
            new Item("??", "Tests/ATests.cs"),
            new Item("R ", "Core/Nuevo.cs", "Core/Viejo.cs"),
            new Item(" D", "Core/Borrado.cs"),
        };
        var lineas = new Dictionary<string, GitCommitMessageGenerator.Lineas> { ["Forms/A.cs"] = new(3, 1) };
        var mensaje = GitCommitMessageGenerator.Generar(archivos, lineas);
        var filas = mensaje.Split("\r\n");
        Assert.StartsWith("fix: actualizar ", filas[0]);
        Assert.Equal("", filas[1]);
        Assert.Contains("Nuevos:\r\n- Tests/ATests.cs", mensaje);
        Assert.Contains("Modificados:\r\n- Forms/A.cs (+3 -1)", mensaje);
        Assert.Contains("Renombrados:\r\n- Core/Viejo.cs → Core/Nuevo.cs", mensaje);
        Assert.Contains("Eliminados:\r\n- Core/Borrado.cs", mensaje);
        Assert.False(mensaje.EndsWith("\n"));
    }

    [Fact]
    public void ListasLargasSeRecortan()
    {
        var archivos = Enumerable.Range(1, 25).Select(i => new Item(" M", $"docs/p{i}.md")).ToArray();
        var mensaje = GitCommitMessageGenerator.Generar(archivos);
        Assert.Contains("- … y 5 más", mensaje);
        Assert.DoesNotContain("docs/p21.md", mensaje);
    }

    [Fact]
    public void FormularioYDesignerCuentanComoUnoSumandoLineas()
    {
        var archivos = new[]
        {
            new Item(" M", "Forms/FrmA.cs"),
            new Item(" M", "Forms/FrmA.Designer.cs"),
            new Item(" M", "Core/B.cs"),
        };
        var lineas = new Dictionary<string, GitCommitMessageGenerator.Lineas>
        {
            ["Forms/FrmA.cs"] = new(10, 0),
            ["Forms/FrmA.Designer.cs"] = new(10, 0),
            ["Core/B.cs"] = new(15, 0),
        };
        Assert.Equal("actualizar FrmA y B", GitCommitMessageGenerator.Titulo(archivos, lineas));
    }

    [Fact]
    public void ArchivosNuevosCuentanSusLineasDelDisco()
    {
        var carpeta = Path.Combine(Path.GetTempPath(), "AOUpdate-gen-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(carpeta, "Core"));
        try
        {
            File.WriteAllText(Path.Combine(carpeta, "Core", "Nuevo.cs"), "a\nb\nc");
            File.WriteAllBytes(Path.Combine(carpeta, "Core", "bin.dat"), new byte[] { 1, 0, 2 });
            var archivos = new[]
            {
                new Item("??", "Core/Nuevo.cs"),
                new Item("??", "Core/bin.dat"),
                new Item(" M", "Core/Viejo.cs"),
            };
            var r = GitCommitMessageGenerator.ContarLineasNuevas(carpeta, archivos);
            Assert.Equal(new GitCommitMessageGenerator.Lineas(3, 0), r["Core/Nuevo.cs"]);
            Assert.False(r.ContainsKey("Core/bin.dat"));
            Assert.False(r.ContainsKey("Core/Viejo.cs"));
        }
        finally { Directory.Delete(carpeta, true); }
    }

    [Fact]
    public void SinArchivosDevuelveVacio() => Assert.Equal("", GitCommitMessageGenerator.Generar(Array.Empty<Item>()));
}
