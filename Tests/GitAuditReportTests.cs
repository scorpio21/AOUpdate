using AOUpdate.Core;
using System;
using System.IO;
using System.Linq;
using Xunit;

public sealed class GitAuditReportTests
{
    private static readonly GitAuditTrail.Entry[] Datos =
    {
        new(new DateTimeOffset(2026, 11, 18, 12, 0, 0, TimeSpan.Zero), @"K:\Repo1", "push", "correcto", "Carmelo"),
        new(new DateTimeOffset(2026, 11, 19, 12, 0, 0, TimeSpan.Zero), @"K:\Repo2", "pull", "error", "Maria"),
        new(new DateTimeOffset(2026, 11, 19, 13, 0, 0, TimeSpan.Zero), @"K:\Repo1", "commit", "correcto", "Carmelo")
    };

    [Fact] public void SinFiltrosDevuelveTodo() => Assert.Equal(3, GitAuditReport.Filtrar(Datos, null, null, null, "Todas", "Todos").Count);
    [Fact] public void FiltraRepositorioSinDistinguirMayusculas() => Assert.Equal(2, GitAuditReport.Filtrar(Datos, null, null, "repo1", null, null).Count);
    [Fact] public void FiltraOperacion() => Assert.Single(GitAuditReport.Filtrar(Datos, null, null, null, "pull", null));
    [Fact] public void FiltraResultado() => Assert.Single(GitAuditReport.Filtrar(Datos, null, null, null, null, "error"));
    [Fact] public void FiltraOperacionesSinCambios()
    {
        var datos = new[]
        {
            new GitAuditTrail.Entry(DateTimeOffset.UtcNow.AddMinutes(-1), "repo", "fetch", "correcto", "sonsc"),
            new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "pull", "sin cambios", "sonsc")
        };
        var filtrados = GitAuditReport.Filtrar(datos, null, null, null, null, "sin cambios");
        Assert.Equal("pull", Assert.Single(filtrados).Operacion);
        Assert.Contains("sin cambios", GitAuditReport.CrearCsv(filtrados));
    }

    [Fact] public void OrdenMasRecientePrimero() => Assert.Equal("commit", GitAuditReport.Filtrar(Datos, null, null, null, null, null)[0].Operacion);
    [Fact] public void FechasInvertidasRechazadas() => Assert.Throws<ArgumentException>(() => GitAuditReport.Filtrar(Datos, new DateTime(2026,11,20), new DateTime(2026,11,18), null, null, null));
    [Fact] public void FiltraUsuarioSinDistinguirMayusculas() => Assert.Equal(2, GitAuditReport.Filtrar(Datos, null, null, null, null, null, "cARMe").Count);
    [Fact] public void OcultarHistoricosSinUsuarioNoBorraNiModificaRegistros()
    {
        var historico = new GitAuditTrail.Entry(DateTimeOffset.UtcNow.AddHours(-1), "repo", "fetch", "correcto");
        var actual = new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "fetch", "correcto", "sonsc");
        var origen = new[] { historico, actual };
        var visibles = GitAuditReport.Filtrar(origen, null, null, null, null, null, null, incluirSinUsuario: false);
        Assert.Single(visibles);
        Assert.Equal("sonsc", visibles[0].Usuario);
        Assert.Equal(2, origen.Length);
        Assert.Equal("", origen[0].Usuario);
    }
    [Fact] public void PorDefectoMuestraHistoricosSinUsuario()
    {
        var historico = new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "pull", "correcto");
        Assert.Single(GitAuditReport.Filtrar(new[] { historico }, null, null, null, null, null));
    }
    [Fact] public void FiltraUsuarioNoExistente() => Assert.Empty(GitAuditReport.Filtrar(Datos, null, null, null, null, null, "nadie"));
    [Fact] public void UsuarioVacioNoFiltra() => Assert.Equal(3, GitAuditReport.Filtrar(Datos, null, null, null, null, null, "  ").Count);
    [Fact] public void CsvIncluyeUsuario() { var s = GitAuditReport.CrearCsv(Datos); Assert.Contains("Resultado;Usuario", s); Assert.Contains("\"Carmelo\"", s); }
    [Fact] public void CsvProtegeFormulaEnUsuario()
    {
        var s = GitAuditReport.CrearCsv(new[] { new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "push", "correcto", "=cmd") });
        Assert.Contains("\"'=cmd\"", s);
    }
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
