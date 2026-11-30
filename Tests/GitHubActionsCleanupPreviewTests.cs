using AOUpdate.Core;
using Xunit;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;

public class GitHubActionsCleanupPreviewTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);
    private static Run Crear(long id, string estado, DateTimeOffset? fecha) => new(id, "Build", "main", estado, "success", fecha, fecha);

    [Theory]
    [InlineData("completed", true)]
    [InlineData("in_progress", false)]
    [InlineData("queued", false)]
    [InlineData("unknown", false)]
    public void SoloFinalizadas(string estado, bool esperado) =>
        Assert.Equal(esperado, GitHubActionsCleanupPreview.Elegible(Crear(1, estado, Ahora.AddDays(-30)), 30, Ahora));

    [Fact]
    public void AntiguedadInclusivaYFechasDesconocidas()
    {
        Assert.True(GitHubActionsCleanupPreview.CumpleAntiguedad(Crear(1, "completed", Ahora.AddDays(-7)), 7, Ahora));
        Assert.False(GitHubActionsCleanupPreview.CumpleAntiguedad(Crear(1, "completed", Ahora.AddDays(-7).AddSeconds(1)), 7, Ahora));
        Assert.False(GitHubActionsCleanupPreview.CumpleAntiguedad(Crear(1, "completed", null), 7, Ahora));
        Assert.True(GitHubActionsCleanupPreview.CumpleAntiguedad(Crear(1, "completed", null), 0, Ahora));
    }

    [Fact]
    public void ExcluyeFechasInvalidasEIdentificadoresInvalidos()
    {
        Assert.False(GitHubActionsCleanupPreview.Elegible(Crear(1, "completed", null), 0, Ahora));
        Assert.False(GitHubActionsCleanupPreview.Elegible(Crear(1, "completed", Ahora.AddDays(1)), 0, Ahora));
        Assert.False(GitHubActionsCleanupPreview.Elegible(Crear(0, "completed", Ahora), 0, Ahora));
    }

    [Fact]
    public void PlanSinDuplicadosNiActivas()
    {
        var r = Crear(7, "completed", Ahora.AddDays(-31));
        var plan = GitHubActionsCleanupPreview.Preparar(new[] { r, r, Crear(8, "queued", Ahora.AddDays(-40)), Crear(9, "completed", Ahora) }, 30, Ahora);
        Assert.Equal(7L, Assert.Single(plan).Id);
    }

    [Fact]
    public void RechazaAntiguedadNegativa() => Assert.Throws<ArgumentOutOfRangeException>(() =>
        GitHubActionsCleanupPreview.CumpleAntiguedad(Crear(1, "completed", Ahora), -1, Ahora));
}
