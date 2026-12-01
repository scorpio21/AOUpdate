using AOUpdate.Core;
using Xunit;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;

public class GitHubActionsVerificationTests
{
    private static IReadOnlyList<Run> Runs(params long[] ids) => ids.Select(i => new Run(i,"CI","main","completed","success",DateTimeOffset.UtcNow,null)).ToArray();
    [Fact]
    public async Task EsperaInventarioActualizadoSinRepetirBorrado()
    {
        int llamadas = 0;
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8}, _ => Task.FromResult(++llamadas == 1 ? Runs(1,8) : Runs(1)), default, 3, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(2,0,true,2), r);
    }
    [Fact]
    public async Task NoConfundeAceptadaConAusente()
    {
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8}, _ => Task.FromResult(Runs(1,8)), default, 2, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(1,1,true,2), r);
    }
    [Fact]
    public async Task InventarioIncoherenteNoConfirmaAusencias()
    {
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8}, _ => Task.FromResult(Runs(1,1)), default, 3, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(0,2,false,3), r);
    }
    [Fact]
    public async Task CancelacionNoConsulta()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => GitHubActionsVerification.VerificarAsync(new long[]{7}, _ => throw new Exception("No consultar"), new CancellationToken(true)));
    }
    [Fact]
    public async Task ReintentaInventarioTemporalmenteIncompleto()
    {
        int llamadas = 0;
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8}, _ =>
        {
            if (++llamadas == 1) throw new InvalidOperationException("Inventario incompleto");
            return Task.FromResult(Runs(1));
        }, default, 5, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(2,0,true,2), r);
    }
    [Fact]
    public async Task InventarioNoDisponibleAgotaIntentosSinConfirmar()
    {
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8},
            _ => throw new InvalidOperationException("Inventario incompleto"), default, 5, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(0,2,false,5), r);
    }
    [Fact]
    public async Task InventarioIncoherentePosteriorNoConfirmaAusenciasAnteriores()
    {
        int llamadas = 0;
        var r = await GitHubActionsVerification.VerificarAsync(new long[]{7,8}, _ =>
            Task.FromResult(++llamadas == 1 ? Runs(1,8) : Runs(1,1)), default, 3, TimeSpan.Zero);
        Assert.Equal(new GitHubActionsVerification.Resultado(0,2,false,3), r);
    }
}
