using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;
using Estado = AOUpdate.Core.GitHubMaintenanceGuard.Estado;

public sealed class GitHubMaintenanceGuardTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "ao-guard-" + Guid.NewGuid().ToString("N"));
    private string Ruta => Path.Combine(carpeta, "audit.jsonl");
    private GitHubMaintenanceGuard Guard => new(Ruta);
    public void Dispose() { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }

    [Theory]
    [InlineData(Op.BorrarEjecucion, "42", "ejecución completa")]
    [InlineData(Op.BorrarLogs, "42", "solo los logs")]
    [InlineData(Op.BorrarRelease, "42", "no se elimina su tag")]
    [InlineData(Op.BorrarTag, "v1.0", "no se elimina la release")]
    public void VistaPreviaDistingueConsecuencias(Op op, string objetivo, string texto)
    {
        var plan = GitHubMaintenanceGuard.Preparar("owner/repo", op, objetivo);
        Assert.Equal("owner/repo", plan.Repositorio);
        Assert.Equal(objetivo, plan.Objetivo);
        Assert.Contains(texto, plan.Consecuencia);
    }

    [Theory]
    [InlineData(Op.ConsultarActions, "42")]
    [InlineData(Op.BorrarRelease, "0")]
    [InlineData(Op.BorrarLogs, "abc")]
    [InlineData(Op.BorrarTag, "")]
    public void RechazaPlanesInvalidos(Op op, string objetivo) =>
        Assert.Throws<ArgumentException>(() => GitHubMaintenanceGuard.Preparar("owner/repo", op, objetivo));

    [Fact]
    public async Task SinConfirmacionNoEjecuta()
    {
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => false,
            (_, _) => throw new InvalidOperationException("No debe ejecutarse"));
        Assert.Equal(Estado.Cancelada, r.EstadoOperacion);
        Assert.True(r.AuditoriaCompleta);
        Assert.Single(File.ReadAllLines(Ruta));
    }

    [Fact]
    public async Task AuditoriaInaccesibleImpideEjecutar()
    {
        Directory.CreateDirectory(Ruta);
        bool ejecutado = false;
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) => { ejecutado = true; return Task.FromResult(HttpStatusCode.NoContent); });
        Assert.False(ejecutado);
        Assert.False(r.AuditoriaCompleta);
        Assert.Equal(Estado.Cancelada, r.EstadoOperacion);
    }

    [Theory]
    [InlineData(204, Estado.Aceptada)]
    [InlineData(403, Estado.Rechazada)]
    [InlineData(408, Estado.NoConfirmada)]
    [InlineData(500, Estado.NoConfirmada)]
    public async Task ResultadoYAuditoria(int codigo, Estado estado)
    {
        GitHubMaintenanceGuard.VistaPrevia? visto = null;
        int llamadas = 0;
        GitHubMaintenanceGuard.VistaPrevia? ejecutado = null;
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarTag, "v1.0", p => { visto = p; return true; },
            (p, _) => { ejecutado = p; llamadas++; return Task.FromResult((HttpStatusCode)codigo); });
        Assert.Same(visto, ejecutado);
        Assert.Equal(1, llamadas);
        Assert.Equal(estado, r.EstadoOperacion);
        Assert.True(r.AuditoriaCompleta);
        Assert.Equal(2, File.ReadAllLines(Ruta).Length);
    }

    [Fact]
    public async Task ExcepcionNoExponeDatosNiReintenta()
    {
        int llamadas = 0;
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarTag, "ghp_secreto", _ => true,
            (_, _) => { llamadas++; throw new InvalidOperationException("ghp_otro_secreto"); });
        Assert.Equal(1, llamadas);
        Assert.Equal(Estado.NoConfirmada, r.EstadoOperacion);
        string log = File.ReadAllText(Ruta);
        Assert.DoesNotContain("ghp_", log);
        Assert.DoesNotContain("owner/repo", log);
    }

    [Fact]
    public async Task HistorialAgrupaOperacionesYResuelveRepositorioConocido()
    {
        await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) => Task.FromResult(HttpStatusCode.NoContent));
        await Guard.EjecutarAsync("owner/repo", Op.BorrarLogs, "43", _ => true,
            (_, _) => Task.FromResult(HttpStatusCode.NoContent));
        string historial = Guard.HistorialReleases(new[] { "owner/repo" });
        Assert.Contains("owner/repo", historial);
        Assert.Contains("BorrarRelease", historial);
        Assert.Contains("Aceptada", historial);
        Assert.Contains("204", historial);
        Assert.DoesNotContain("Iniciada", historial);
        Assert.DoesNotContain("BorrarLogs", historial);
        Assert.DoesNotContain("owner/repo", File.ReadAllText(Ruta));
    }
    [Fact]
    public async Task HistorialConservaRegistrosValidosSiHayUnaLineaDanada()
    {
        await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => false,
            (_, _) => throw new InvalidOperationException());
        File.AppendAllText(Ruta, "{incompleto\n");
        string historial = Guard.HistorialReleases(Array.Empty<string>());
        Assert.Contains("Cancelada", historial);
        Assert.Contains("SHA-256", historial);
        Assert.Contains("1 registros ilegibles", historial);
    }

    [Fact]
    public async Task CancelacionPreviaNoEjecuta()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) => throw new InvalidOperationException(), cts.Token);
        Assert.Equal(Estado.Cancelada, r.EstadoOperacion);
    }
    [Fact]
    public async Task HistorialAdvierteResultadoIncierto()
    {
        await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) => throw new OperationCanceledException());
        string historial = Guard.HistorialReleases(new[] { "owner/repo" });
        Assert.Contains("NoConfirmada", historial);
        Assert.Contains("no repetir sin consultar", historial);
    }

    [Fact]
    public async Task HistorialRechazaHuellasManipuladasSinMostrarSuContenido()
    {
        await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) => Task.FromResult(HttpStatusCode.NoContent));
        string linea = File.ReadAllLines(Ruta)[^1];
        using var doc = System.Text.Json.JsonDocument.Parse(linea);
        string huella = doc.RootElement.GetProperty("ObjetivoHash").GetString()!;
        File.AppendAllText(Ruta, linea.Replace(huella, "ghp_dato_inyectado") + "\n");
        string historial = Guard.HistorialReleases(new[] { "owner/repo" });
        Assert.Contains("Aceptada", historial);
        Assert.Contains("1 registros ilegibles", historial);
        Assert.DoesNotContain("ghp_dato_inyectado", historial);
    }

    [Fact]
    public async Task FalloDeAuditoriaFinalNoRepiteOperacion()
    {
        int llamadas = 0;
        var r = await Guard.EjecutarAsync("owner/repo", Op.BorrarRelease, "42", _ => true,
            (_, _) =>
            {
                llamadas++;
                File.Move(Ruta, Ruta + ".inicio");
                Directory.CreateDirectory(Ruta);
                return Task.FromResult(HttpStatusCode.NoContent);
            });
        Assert.Equal(1, llamadas);
        Assert.Equal(Estado.Aceptada, r.EstadoOperacion);
        Assert.False(r.AuditoriaCompleta);
        Assert.Single(File.ReadAllLines(Ruta + ".inicio"));
    }
}
