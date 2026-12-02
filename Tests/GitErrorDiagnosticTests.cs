using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

public sealed class GitErrorDiagnosticTests
{
    [Theory]
    [InlineData("fatal: could not read Username: terminal prompts disabled", "autenticación")]
    [InlineData("rejected (non-fast-forward)", "rama desactualizada")]
    [InlineData("fatal: no upstream branch", "sin rama de seguimiento")]
    [InlineData("HTTP 403", "posibles permisos")]
    [InlineData("Could not resolve host", "conexión")]
    [InlineData("SSL certificate problem", "certificado TLS")]
    [InlineData("remote rejected", "rechazo remoto")]
    [InlineData("private arbitrary output", "sin clasificar")]
    public void ClasificaSinCopiarSalida(string texto, string esperado) => Assert.Equal(esperado, GitErrorDiagnostic.Clasificar(texto));

    [Fact]
    public void ConservaDetalleMultilineaSinTruncar()
    {
        var largo = new string('x', 500);
        var detalle = GitErrorDiagnostic.Formatear(128, "stdout", "fatal\n" + largo);
        Assert.Contains("128", detalle);
        Assert.Contains("fatal\n" + largo, detalle);
        Assert.Contains("stdout", detalle);
    }

    [Fact]
    public void OcultaPatronesComunes()
    {
        var texto = GitErrorDiagnostic.OcultarCredenciales("https://user:secret@github.com/a/b?token=secret2\nAuthorization: Basic secret3\nghp_secret4\nglpat-secret5");
        foreach (var secreto in new[] { "user:secret", "secret2", "secret3", "secret4", "secret5" }) Assert.DoesNotContain(secreto, texto);
        Assert.Contains("github.com/a/b", texto);
    }

    [Fact]
    public void OcultaTokenConocidoSinPrefijoEnTodoElInforme()
    {
        const string token = "secretoSinPrefijo123";
        var seguro = GitErrorDiagnostic.OcultarCredenciales($"Repositorio: owner/{token}\nError: {token}", token);
        Assert.DoesNotContain(token, seguro);
        Assert.Equal("Repositorio: owner/[token oculto]\nError: [token oculto]", seguro);
    }

    [Fact]
    public void OcultaTokenConocidoYPatronesDeOtrasCredenciales()
    {
        var seguro = GitErrorDiagnostic.OcultarCredenciales("ghp_otroToken y secreto123", " secreto123 ");
        Assert.Equal("[token oculto] y [token oculto]", seguro);
    }

    [Fact]
    public void SinTokenConocidoMantieneProteccionPorPatrones()
    {
        Assert.Equal("HTTP 403: [token oculto]", GitErrorDiagnostic.OcultarCredenciales("HTTP 403: ghp_prueba", ""));
    }

    [Fact]
    public void InformaSiGitNoDevuelveTexto() => Assert.Contains("no proporcionó detalles", GitErrorDiagnostic.Formatear(1, "", ""));

    [Fact]
    public void AuditoriaConservaCodigoYCategoriaEnLecturaYExportacion()
    {
        var dir = Path.Combine(Path.GetTempPath(), "AOUpdateAudit-" + Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "audit.jsonl");
            var categoria = GitErrorDiagnostic.Clasificar("fatal: Authentication failed for https://user:secret@github.com/repo");
            GitAuditTrail.Registrar(ruta, new GitAuditTrail.Entry(DateTimeOffset.UtcNow, "repo", "push", "error", "usuario", 128, categoria));
            var entrada = Assert.Single(GitAuditTrail.Leer(ruta));
            Assert.Equal(128, entrada.CodigoSalida);
            Assert.Equal("autenticación", entrada.Categoria);
            Assert.DoesNotContain("secret", File.ReadAllText(ruta));
            var csv = GitAuditReport.CrearCsv(new[] { entrada });
            Assert.Contains("autenticación", csv);
            Assert.Contains("128", csv);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
