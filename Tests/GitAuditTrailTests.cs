using System;
using System.IO;
using System.Linq;
using AOUpdate.Core;
using Xunit;

public class GitAuditTrailTests
{
    [Theory]
    [InlineData("push", "push")]
    [InlineData("commit", "commit")]
    [InlineData("pull", "pull")]
    [InlineData("status", null)]
    [InlineData("log", null)]
    [InlineData("fetch", "fetch")]
    public void Clasificacion(string verbo, string? esperado) =>
        Assert.Equal(esperado, GitAuditTrail.Clasificar(new[] { verbo }));

    [Theory]
    [InlineData("pull", 0, "Already up to date.\n", "sin cambios")]
    [InlineData("pull", 0, "Already up-to-date.\n", "sin cambios")]
    [InlineData("pull", 0, "Updating abc..def\nFast-forward\n", "correcto")]
    [InlineData("pull", 1, "Already up to date.\n", "error")]
    [InlineData("fetch", 0, "", "correcto")]
    [InlineData("fetch", 0, "Already up to date.\n", "correcto")]
    [InlineData("push", 0, "Everything up-to-date\n", "correcto")]
    public void ClasificaResultadoSinConfundirComprobacionesConCambios(
        string operacion, int codigo, string salida, string esperado) =>
        Assert.Equal(esperado, GitAuditTrail.ClasificarResultado(operacion, codigo, salida));

    [Fact] public void NoGuardaArgumentos()
    {
        Assert.Equal("push", GitAuditTrail.Clasificar(new[] { "push", "https://token@github.com/a/b" }));
    }
    [Fact] public void StashConsultaNoAudita() => Assert.Null(GitAuditTrail.Clasificar(new[] { "stash", "list" }));
    [Fact] public void RamaConsultaNoAudita() => Assert.Null(GitAuditTrail.Clasificar(new[] { "branch", "--show-current" }));
    [Fact] public void RamaCambioAudita() => Assert.Equal("branch", GitAuditTrail.Clasificar(new[] { "branch", "-M", "main" }));
    [Fact] public void GuardaYLeeLocal()
    {
        var dir = Path.Combine(Path.GetTempPath(), "AOUpdateAudit-" + Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "audit.jsonl");
            var entry = new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "C:\\repo", "commit", "correcto");
            GitAuditTrail.Registrar(ruta, entry);
            var actual = Assert.Single(GitAuditTrail.Leer(ruta));
            Assert.Equal("commit", actual.Operacion);
            Assert.Equal("C:\\repo", actual.Repositorio);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    [Fact] public void RegistroAntiguoSinUsuarioSigueLeyendose()
    {
        var dir = Path.Combine(Path.GetTempPath(), "AOUpdateAudit-" + Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "audit.jsonl");
            Directory.CreateDirectory(dir);
            File.WriteAllText(ruta, "{\"FechaUtc\":\"2026-11-19T10:00:00+00:00\",\"Repositorio\":\"repo\",\"Operacion\":\"push\",\"Resultado\":\"correcto\"}\n");
            var entry = Assert.Single(GitAuditTrail.Leer(ruta));
            Assert.True(string.IsNullOrEmpty(entry.Usuario));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    [Fact] public void LimitaResultados()
    {
        var dir = Path.Combine(Path.GetTempPath(), "AOUpdateAudit-" + Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "audit.jsonl");
            for (int i=0;i<3;i++) GitAuditTrail.Registrar(ruta, new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "push", i.ToString()));
            Assert.Equal(new[] { "1", "2" }, GitAuditTrail.Leer(ruta,2).Select(x=>x.Resultado));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
