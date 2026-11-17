using System;
using System.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;
public class GitRepositoryStatisticsTests
{
    private static string Sha(char c) => new string(c, 40);
    private static string Fila(char sha, string nombre, string correo, string fecha, string padres = "")
        => $"{Sha(sha)}\u001f{nombre}\u001f{correo}\u001f{fecha}\u001f{padres}\u001e";

    [Fact] public void Parse_Vacio() => Assert.Empty(GitRepositoryStatistics.Parse(""));
    [Fact] public void Parse_Null() => Assert.Empty(GitRepositoryStatistics.Parse(null));
    [Fact] public void Parse_CommitValido()
    {
        var datos = GitRepositoryStatistics.Parse(Fila('a', "Ana", "ana@ejemplo.com", "2026-11-16"));
        Assert.Single(datos);
        Assert.Equal("Ana", datos[0].Author);
    }
    [Fact] public void Parse_MergeCuentaDosPadres()
    {
        var datos = GitRepositoryStatistics.Parse(Fila('b', "Ana", "a@e.com", "2026-11-16", Sha('c') + " " + Sha('d')));
        Assert.Equal(2, datos[0].ParentCount);
    }
    [Fact] public void Parse_RootSinPadres()
    {
        Assert.Equal(0, GitRepositoryStatistics.Parse(Fila('a', "Ana", "a@e.com", "2026-11-16"))[0].ParentCount);
    }
    [Fact] public void Parse_DescartaFechasInvalidas()
        => Assert.Empty(GitRepositoryStatistics.Parse(Fila('a', "Ana", "a@e.com", "2026-15-33")));
    [Fact] public void Parse_DescartaShaIncorrecto()
        => Assert.Empty(GitRepositoryStatistics.Parse("bad\u001fAna\u001fa@e.com\u001f2026-11-16\u001f\u001e"));
    [Fact] public void Parse_EliminaDuplicadosPorSha()
        => Assert.Single(GitRepositoryStatistics.Parse(Fila('a', "A", "a@e.com", "2026-11-16") + Fila('a', "A", "a@e.com", "2026-11-16")));
    [Fact] public void Calculate_SinCommits_DoceMeses()
    {
        var r = GitRepositoryStatistics.Calculate(Array.Empty<GitRepositoryStatistics.Commit>(), new DateTime(2026, 11, 17));
        Assert.Equal(0, r.Total); Assert.Equal(12, r.Months.Count); Assert.Equal(0, r.AuthorsCount);
    }
    [Fact] public void Calculate_CombinaAutoresPorCorreo()
    {
        var c = GitRepositoryStatistics.Parse(Fila('a', "Ana", "A@e.com", "2026-11-16") + Fila('b', "Ana Ruiz", "a@e.com", "2026-11-17"));
        Assert.Equal(1, GitRepositoryStatistics.Calculate(c, new DateTime(2026, 11, 17)).AuthorsCount);
    }
    [Fact] public void Calculate_MergeYDiasActivos()
    {
        var c = GitRepositoryStatistics.Parse(Fila('a', "Ana", "a@e.com", "2026-11-16", Sha('b') + " " + Sha('c')) + Fila('b', "B", "b@e.com", "2026-11-16"));
        var r = GitRepositoryStatistics.Calculate(c, new DateTime(2026, 11, 17));
        Assert.Equal(1, r.MergeCount); Assert.Equal(1, r.ActiveDays);
    }
    [Fact] public void Calculate_CuentaMesActualYMesAnterior()
    {
        var c = GitRepositoryStatistics.Parse(Fila('a', "Ana", "a@e.com", "2026-11-16") + Fila('b', "B", "b@e.com", "2026-10-16"));
        var r = GitRepositoryStatistics.Calculate(c, new DateTime(2026, 11, 17));
        Assert.Equal(1, r.Months[11].Count); Assert.Equal(1, r.Months[10].Count);
    }
    [Fact] public void Calculate_IgnoraMesFueraDelPeriodo()
    {
        var c = GitRepositoryStatistics.Parse(Fila('a', "Ana", "a@e.com", "2025-11-16"));
        var r = GitRepositoryStatistics.Calculate(c, new DateTime(2026, 11, 17));
        Assert.Equal(1, r.Total); Assert.All(r.Months, m => Assert.Equal(0, m.Count));
    }
}
