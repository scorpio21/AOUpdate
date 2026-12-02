using System.Net;
using AOUpdate.Core;
using Xunit;
using Tag = AOUpdate.Core.GitHubReleasesTagsReader.Tag;

public sealed class GitHubTagDeletionTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), "AOUpdate-TagTests-" + Guid.NewGuid().ToString("N"));
    private const string Sha = "0123456789012345678901234567890123456789";
    private static readonly Tag Seleccion = new("prueba/v1", Sha);
    private GitHubTagDeletion Servicio(HttpClient c) => new(c, new GitHubMaintenanceGuard(Path.Combine(carpeta, "auditoria.jsonl")));
    [Fact]
    public async Task TagConReleaseProtegido()
    {
        using var h = new Handler { Asociado = true }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task TagModificadoProtegido()
    {
        using var h = new Handler { Cambiado = true }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task ConfirmacionRechazadaNoBorra()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => false);
        Assert.Equal(GitHubMaintenanceGuard.Estado.Cancelada, r.Auditoria.EstadoOperacion);
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task BorradoSoloTagYVerificacion()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true);
        Assert.True(r.AusenciaConfirmada);
        Assert.True(r.Auditoria.AuditoriaCompleta);
        Assert.Equal("/repos/owner/repo/git/refs/tags/prueba/v1", Assert.Single(h.Escrituras));
        Assert.Equal(3, h.ConsultasTags);
    }
    [Fact]
    public async Task AsociacionTrasConfirmarBloqueaBorrado()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => { h.Asociado = true; return true; });
        Assert.False(r.AusenciaConfirmada);
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task AceptadaNoImplicaAusencia()
    {
        using var h = new Handler { Conservar = true }; using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true);
        Assert.Equal(204, r.Auditoria.Http);
        Assert.False(r.AusenciaConfirmada);
        Assert.Single(h.Escrituras);
    }
    [Fact]
    public async Task PermisoDenegadoNoReintenta()
    {
        using var h = new Handler { DeleteStatus = HttpStatusCode.Forbidden }; using var c = new HttpClient(h);
        var r = await Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true);
        Assert.Equal(GitHubMaintenanceGuard.Estado.Rechazada, r.Auditoria.EstadoOperacion);
        Assert.False(r.AusenciaConfirmada);
        Assert.Single(h.Escrituras);
    }
    [Fact]
    public async Task InventarioReleasesInaccesibleBloquea()
    {
        using var h = new Handler { ReleasesStatus = HttpStatusCode.Forbidden }; using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true));
        Assert.Empty(h.Escrituras);
    }
    [Fact]
    public async Task CancelacionPreviaNoBorra()
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Servicio(c).BorrarAsync("owner/repo", "token", Seleccion, _ => true, new CancellationToken(true)));
        Assert.Empty(h.Escrituras);
    }
    [Theory]
    [InlineData("../v1")]
    [InlineData("v1?otro")]
    [InlineData("refs//v1")]
    public async Task NombreInvalidoNoBorra(string nombre)
    {
        using var h = new Handler(); using var c = new HttpClient(h);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Servicio(c).BorrarAsync("owner/repo", "token", new Tag(nombre, Sha), _ => true));
        Assert.Empty(h.Escrituras);
        Assert.Equal(0, h.ConsultasTags);
    }
    public void Dispose() { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
    private sealed class Handler : HttpMessageHandler
    {
        public List<string> Escrituras { get; } = new();
        public int ConsultasTags { get; private set; }
        public bool Asociado { get; set; }
        public bool Cambiado { get; init; }
        public bool Conservar { get; init; }
        public HttpStatusCode DeleteStatus { get; init; } = HttpStatusCode.NoContent;
        public HttpStatusCode ReleasesStatus { get; init; } = HttpStatusCode.OK;
        private bool eliminado;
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
            if (ruta.EndsWith("/tags", StringComparison.Ordinal))
            {
                ConsultasTags++;
                string sha = Cambiado ? new string('a', 40) : Sha;
                string json = eliminado ? "[]" : System.Text.Json.JsonSerializer.Serialize(new[] { new { name = Seleccion.Nombre, commit = new { sha } } });
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json) });
            }
            Assert.EndsWith("/releases", ruta);
            string releases = Asociado ? "[{\"id\":1,\"tag_name\":\"prueba/v1\",\"name\":\"Prueba\",\"draft\":false,\"prerelease\":false,\"published_at\":\"2026-01-01T00:00:00Z\",\"assets\":[]}]" : "[]";
            return Task.FromResult(new HttpResponseMessage(ReleasesStatus) { Content = new StringContent(releases) });
        }
    }
}
