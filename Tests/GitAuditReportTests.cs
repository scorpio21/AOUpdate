using AOUpdate.Core;
using System;
using System.IO;
using System.Linq;
using Xunit;

public sealed class GitAuditReportTests
{
    private static readonly GitAuditTrail.Entry[] Datos =
    {
        new(new DateTimeOffset(2026, 11, 18, 12, 0, 0, TimeSpan.Zero), @"K:\Repo1", "push", "correcto"),
        new(new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero), @"K:\Repo2", "pull", "error"),
        new(new DateTimeOffset(2026, 11, 19, 13, 0, 0, TimeSpan.Zero), @"K:\Repo1", "commit", "correcto")
    };

    [Fact] public void SinFiltrosDevuelveTodo() => Assert.Equal(3, GitAuditReport.Filtrar(Datos, null, null, null, "Todas", "Todos").Count);
    [Fact] public void FiltraRepositorioSinDistinguirMayusculas() => Assert.Equal(2, GitAuditReport.Filtrar(Datos, null, null, "repo1", null, null).Count);
    [Fact] public void FiltraOperacion() => Assert.Single(GitAuditReport.Filtrar(Datos, null, null, null, "pull", null));
    [Fact] public void FiltraResultado() => Assert.Single(GitAuditReport.Filtrar(Datos, null, null, null, null, "error"));
    [Fact] public void OrdenMasRecientePrimero() => Assert.Equal("commit", GitAuditReport.Filtrar(Datos, null, null, null, null, null)[0].Operacion);
    [Fact] public void FechasInvertidasRechazadas() => Assert.Throws<ArgumentException>(() => GitAuditReport.Filtrar(Datos, new DateTime(2026,11,20), new DateTime(2026,11,18), null, null, null));
    [Fact] public void CsvTieneCabeceraYRegistros() { var s = GitAuditReport.CrearCsv(Datos); Assert.Contains("Fecha local;Repositorio", s); Assert.Equal(4, s.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length); }
    [Fact] public void CsvProtegeFormulaYComillas()
    {
        var s = GitAuditReport.CrearCsv(new[] { new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "=cmd;\"mal\"", "push", "correcto") });
        Assert.Contains("'=" , s);
        Assert.Contains("\"\"mal\"\"", s);
    }
    [Fact] public void CsvNoExportaArgumentosNiTokens()
    {
        var s = GitAuditReport.CrearCsv(Datos);
        Assert.DoesNotContain("--password", s);
        Assert.DoesNotContain("Authorization", s);
    }
    [Fact] public void ExportaUtf8()
    {
        var ruta = Path.Combine(Path.GetTempPath(), "audit-" + Guid.NewGuid().ToString("N") + ".csv");
        try { GitAuditReport.ExportarCsv(ruta, Datos); Assert.Contains("Operación", File.ReadAllText(ruta)); Assert.Equal(0xEF, File.ReadAllBytes(ruta)[0]); }
        finally { if (File.Exists(ruta)) File.Delete(ruta); }
    }
}
