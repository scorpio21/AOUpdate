using System.Net;
using System.Net.Http;
using System.Text.Json;
using AOUpdate.Core;
using Xunit;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;

public class GitHubActionsRetentionTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);
    private static Run Crear(int i, string estado = "completed") => new(i, "build", "main", estado, "success", Ahora.AddDays(-i), Ahora);
    [Theory]
    [InlineData(3, 5, 0)]
    [InlineData(5, 5, 0)]
    [InlineData(6, 5, 1)]
    [InlineData(15, 5, 10)]
    [InlineData(15, 10, 5)]
    [InlineData(35, 5, 30)]
    [InlineData(35, 10, 25)]
    public void ConservaLasMasRecientes(int total, int conservar, int borrar)
    {
        var plan = GitHubActionsRetention.Plan(Enumerable.Range(1, total).Reverse().Select(i => Crear(i)), conservar, 0, Ahora);
        Assert.Equal(borrar, plan.Count);
        Assert.All(plan, r => Assert.True(r.Id > conservar));
    }
    [Fact]
    public void ProtegeActivasYAntiguedad()
    {
        var datos = Enumerable.Range(1, 15).Select(i => Crear(i, i == 12 ? "in_progress" : "completed"));
        var plan = GitHubActionsRetention.Plan(datos, 5, 10, Ahora);
        Assert.Equal(new long[] { 10, 11, 13, 14, 15 }, plan.Select(r => r.Id));
    }
    [Fact]
    public void RechazaInventarioIncoherente()
    {
        Assert.Throws<InvalidOperationException>(() => GitHubActionsRetention.Plan(new[] { Crear(1), Crear(1) }, 5, 0, Ahora));
        Assert.Throws<InvalidOperationException>(() => GitHubActionsRetention.Plan(new[] { Crear(1) with { Creada = null } }, 5, 0, Ahora));
        Assert.Throws<ArgumentOutOfRangeException>(() => GitHubActionsRetention.Plan(new[] { Crear(1) }, 4, 0, Ahora));
    }
    [Fact]
    public async Task InventarioCompletoEntrePaginas()
    {
        using var cliente = new HttpClient(new Handler(15, 8));
        var inventario = await GitHubActionsRetention.InventarioAsync(new GitHubActionsReader(cliente), "owner/repo", "token", default);
        Assert.Equal(15, inventario.Count);
        Assert.Equal(10, GitHubActionsRetention.Plan(inventario, 5, 0, Ahora).Count);
    }
    [Fact]
    public async Task InventarioIncompletoImpideBorrado()
    {
        using var cliente = new HttpClient(new Handler(15, 8, incompleto: true));
        await Assert.ThrowsAsync<InvalidOperationException>(() => GitHubActionsRetention.InventarioAsync(new GitHubActionsReader(cliente), "owner/repo", "token", default));
    }
    [Fact]
    public async Task RevalidaRetencionAntesDeBorrar()
    {
        using var cliente = new HttpClient(new Handler(15, 3));
        var api = new GitHubActionsReader(cliente);
        Assert.True(await GitHubActionsRetention.VerificarNuevasAsync(api, "owner/repo", "token", Crear(15), 5, default));
        Assert.False(await GitHubActionsRetention.VerificarNuevasAsync(api, "owner/repo", "token", Crear(5), 5, default));
    }
    private sealed class Handler(int total, int porPagina, bool incompleto = false) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Get, req.Method);
            string query = req.RequestUri!.Query;
            int pagina = int.Parse(query.Split("&page=")[1]);
            var runs = Enumerable.Range(1, total).Skip((pagina - 1) * porPagina).Take(porPagina).Select(i => new
            {
                id = i, name = "build", head_branch = "main", status = "completed", conclusion = "success", created_at = Ahora.AddDays(-i)
            });
            var resp = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(new { total_count = total, workflow_runs = runs })) };
            if (!incompleto && pagina * porPagina < total) resp.Headers.TryAddWithoutValidation("Link", "<https://api.github.com/example>; rel=\"next\"");
            return Task.FromResult(resp);
        }
    }
}
