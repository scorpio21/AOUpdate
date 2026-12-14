using Xunit;

namespace AOUpdate.Tests;

public sealed class InstaladorReaperturaTests
{
    private static string[] Lineas() => File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "InstallerFixture.iss"));

    private static string EntradaRun()
    {
        var lineas = Lineas();
        int inicio = Array.IndexOf(lineas, "[Run]");
        Assert.True(inicio >= 0);
        return Assert.Single(lineas.Skip(inicio + 1).TakeWhile(l => !l.StartsWith("[")), l => l.TrimStart().StartsWith("Filename:"));
    }

    [Fact]
    public void ReaperturaDisponibleEnInstalacionSilenciosaYManual()
    {
        var entrada = EntradaRun();
        Assert.DoesNotContain("skipifsilent", entrada);
        Assert.DoesNotContain("skipifnotsilent", entrada);
        Assert.DoesNotContain("unchecked", entrada);
        Assert.Contains("postinstall", entrada);
        Assert.Contains("nowait", entrada);
    }

    [Fact]
    public void ReaperturaUsaEjecutableInstaladoYUsuarioOriginal()
    {
        var entrada = EntradaRun();
        Assert.Contains(@"Filename: ""{app}\\{#MyAppExeName}""", entrada);
        Assert.Contains(@"WorkingDir: ""{app}""", entrada);
        Assert.Contains("runasoriginaluser", entrada);
        Assert.DoesNotContain("runascurrentuser", entrada);
    }

    [Fact]
    public void NoSeSolicitaUnSegundoInicioAlGestorDeReinicio()
    {
        Assert.Contains("RestartApplications=no", Lineas());
        Assert.Contains("postinstall", EntradaRun());
    }
}
