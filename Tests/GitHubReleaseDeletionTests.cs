using System.Net;
using AOUpdate.Core;
using Xunit;
using Release = AOUpdate.Core.GitHubReleasesTagsReader.Release;

public sealed class GitHubReleaseDeletionTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "AOUpdate-ReleaseTests-" + Guid.NewGuid().ToString("N"));
    private static readonly Release Antigua = new(1, "v1", "Anterior", false, false, DateTimeOffset.Parse("2026-01-01T00:00:00Z"), 0);
    private static readonly Release Ultima = new(2, "v2", "Actual", false, false, DateTimeOffset.Parse("2026-02-01T00:00:00Z"), 0);
    private GitHubReleaseDeletion Servicio(HttpClient c) => new(c, new GitHubMaintenanceGuard(Path.Combine(carpeta, "auditoria.jsonl")));
    [Fact]
    public async Task UltimaEstableNoSeBorra()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Ultima, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task ReleaseInmutableNoSeBorra()
    {
        using var h = new Handler { Inmutable = true }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Antigua with { Inmutable = true }, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task LatestDesignadaAnteriorTambienProtegida()
    {
        using var h = new Handler { LatestAnterior = true }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task ProteccionPorFechaAunqueLaVersionSeaMenor()
    {
        using var h = new Handler { VersionesInvertidas = true, LatestAnterior = true }; using var c = new HttpClient(h);
        var reciente = Ultima with { Tag = "v0.0.1" };
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", reciente, _ => true));
        Assert.Contains("fecha de publicación", ex.Message);
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task RechazarConfirmacionNoBorra()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => false);
        Assert.Equal(GitHubMaintenanceGuard.Estado.Cancelada, r.Auditoria.EstadoOperacion);
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task BorradoSoloReleaseYVerificacionIndependiente()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true);
        Assert.True(r.AusenciaConfirmada);
        Assert.True(r.Auditoria.AuditoriaCompleta);
        Assert.Equal("/repos/owner/repo/releases/1", Assert.Single(h.Escrituras));
        Assert.Equal(3, h.Inventarios);
    }
    [Fact]
    public async Task AceptadaNoImplicaAusencia()
    {
        using var h = new Handler { Conservar = true }; using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true);
        Assert.Equal(204, r.Auditoria.Http);
        Assert.False(r.AusenciaConfirmada);
        Assert.Single(h.Escrituras);
    }
    [Fact]
    public async Task CambioTrasConfirmacionImpideBorrado()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => { h.Cambiar = true; return true; });
        Assert.Empty(h.Escrituras);
        Assert.False(r.AusenciaConfirmada);
    }
    [Fact]
    public async Task ErrorAlConsultarLatestImpideBorrado()
    {
        using var h = new Handler { Latest = HttpStatusCode.Forbidden }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task PermisoDenegadoNoSeReintenta()
    {
        using var h = new Handler { DeleteStatus = HttpStatusCode.Forbidden }; using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true);
        Assert.Equal(GitHubMaintenanceGuard.Estado.Rechazada, r.Auditoria.EstadoOperacion);
        Assert.False(r.AusenciaConfirmada);
        Assert.Single(h.Escrituras);
    }
    [Fact]
    public async Task CancelacionPreviaNoEnviaDelete()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Antigua, _ => true, new CancellationToken(true)));
        Assert.Empty(h.Escrituras);
    }
    public void Dispose() { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
    private sealed class Handler : HttpMessageHandler
    {
        public List<string> Escrituras { get; } = new();
        public int Inventarios { get; private set; }
        public bool Conservar { get; init; }
        public bool Inmutable { get; init; }
        public bool LatestAnterior { get; init; }
        public bool VersionesInvertidas { get; init; }
        public bool Cambiar { get; set; }
        public HttpStatusCode Latest { get; init; } = HttpStatusCode.OK;
        public HttpStatusCode DeleteStatus { get; init; } = HttpStatusCode.NoContent;
        private bool eliminado;
        private const string A = """{"id":1,"tag_name":"v1","name":"Anterior","draft":false,"prerelease":false,"published_at":"2026-01-01T00:00:00Z","assets":[]}""";
        private const string B = """{"id":2,"tag_name":"v2","name":"Actual","draft":false,"prerelease":false,"published_at":"2026-02-01T00:00:00Z","assets":[]}""";
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            Assert.Equal("api.github.com", req.RequestUri!.Host);
            Assert.Equal("token", req.Headers.Authorization?.Parameter);
            string ruta = req.RequestUri.AbsolutePath;
            if (req.Method == HttpMethod.Delete)
            {
                Escrituras.Add(ruta);
                eliminado = DeleteStatus == HttpStatusCode.NoContent && !Conservar;
                return Task.FromResult(new HttpResponseMessage(DeleteStatus));
            }
            Assert.Equal(HttpMethod.Get, req.Method);
            string a = VersionesInvertidas ? A.Replace("\"v1\"", "\"v0.0.2\"") : A;
            string b = VersionesInvertidas ? B.Replace("\"v2\"", "\"v0.0.1\"") : B;
            if (ruta.EndsWith("/latest", StringComparison.Ordinal))
                return Task.FromResult(new HttpResponseMessage(Latest) { Content = new StringContent(LatestAnterior ? a : b) });
            Inventarios++;
            string anterior = Cambiar ? a.Replace("Anterior", "Modificada") : a;
            if (Inmutable) anterior = anterior.Replace("\"assets\":[]", "\"immutable\":true,\"assets\":[]");
            string json = eliminado ? $"[{b}]" : $"[{anterior},{b}]";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
        }
    }
}
