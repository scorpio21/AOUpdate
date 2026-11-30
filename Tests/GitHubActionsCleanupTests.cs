using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;

public sealed class GitHubActionsCleanupTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private static Run Ejecucion(long id = 7, string estado = "completed") => new(id,"Build","main",estado,"success",DateTimeOffset.UtcNow.AddDays(-40),null);
    private GitHubMaintenanceGuard Guard() => new(Path.Combine(carpeta,"audit.jsonl"));
    [Theory]
    [InlineData(Op.BorrarEjecucion, "/repos/owner/repo/actions/runs/7")]
    [InlineData(Op.BorrarLogs, "/repos/owner/repo/actions/runs/7/logs")]
    public async Task RutasSeparadas(Op op, string ruta)
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = Assert.Single(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",op,new[]{Ejecucion()},30,_=>true));
        Assert.Equal("Aceptada",r.Estado); Assert.True(r.AuditoriaCompleta);
        Assert.Equal(new[]{"GET /repos/owner/repo/actions/runs/7", "DELETE " + ruta},h.Peticiones);
        Assert.Equal(2,File.ReadAllLines(Path.Combine(carpeta,"audit.jsonl")).Length);
    }
    [Fact]
    public async Task EstadoActualActivoImpideBorrar()
    {
        using var h = new Handler { Estado = "in_progress" }; using var c = new HttpClient(h);
        var r = Assert.Single(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",Op.BorrarLogs,new[]{Ejecucion()},0,_=>true));
        Assert.StartsWith("Excluida",r.Estado); Assert.Single(h.Peticiones);
    }
    [Fact]
    public async Task SeleccionActivaNoEnviaPeticion()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        Assert.Empty(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",Op.BorrarEjecucion,new[]{Ejecucion(7,"queued")},0,_=>true));
        Assert.Empty(h.Peticiones);
    }
    [Fact]
    public async Task ConfirmacionDenegadaImpideBorrar()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = Assert.Single(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",Op.BorrarLogs,new[]{Ejecucion()},0,_=>false));
        Assert.Equal("Cancelada",r.Estado); Assert.Single(h.Peticiones);
    }
    [Theory]
    [InlineData(HttpStatusCode.Forbidden,"Rechazada")]
    [InlineData(HttpStatusCode.InternalServerError,"NoConfirmada")]
    public async Task FalloDetieneLoteSinReintentar(HttpStatusCode status,string esperado)
    {
        using var h = new Handler { Status = status }; using var c = new HttpClient(h);
        var r = Assert.Single(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",Op.BorrarLogs,new[]{Ejecucion(),Ejecucion(8)},0,_=>true));
        Assert.StartsWith(esperado,r.Estado); Assert.Equal(2,h.Peticiones.Count); Assert.DoesNotContain("secreto",r.Estado);
    }
    [Fact]
    public async Task CancelacionInicialNoEnviaPeticion()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        Assert.Empty(await new GitHubActionsCleanup(c,Guard()).EjecutarAsync("owner/repo","token",Op.BorrarLogs,new[]{Ejecucion()},0,_=>true,new CancellationToken(true)));
        Assert.Empty(h.Peticiones);
    }
    [Fact]
    public async Task AuditoriaInaccesibleImpideBorrar()
    {
        Directory.CreateDirectory(carpeta);
        var ruta = Path.Combine(carpeta,"archivo"); File.WriteAllText(ruta,"x");
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = Assert.Single(await new GitHubActionsCleanup(c,new GitHubMaintenanceGuard(Path.Combine(ruta,"audit.jsonl"))).EjecutarAsync("owner/repo","token",Op.BorrarLogs,new[]{Ejecucion()},0,_=>true));
        Assert.False(r.AuditoriaCompleta); Assert.Single(h.Peticiones);
    }
    public void Dispose() { if (Directory.Exists(carpeta)) Directory.Delete(carpeta,true); }
    private sealed class Handler : HttpMessageHandler
    {
        public List<string> Peticiones { get; } = new();
        public string Estado { get; init; } = "completed";
        public HttpStatusCode Status { get; init; } = HttpStatusCode.NoContent;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Assert.Equal("api.github.com",request.RequestUri!.Host);
            Assert.Equal("token",request.Headers.Authorization!.Parameter);
            Peticiones.Add(request.Method + " " + request.RequestUri.AbsolutePath);
            if (request.Method == HttpMethod.Get)
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(new { id=7,status=Estado,created_at=DateTimeOffset.UtcNow.AddDays(-40) })) });
            return Task.FromResult(new HttpResponseMessage(Status) { Content = new StringContent("secreto") });
        }
    }
}
