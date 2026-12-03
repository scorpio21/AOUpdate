using AOUpdate.Core;
using Xunit;

public class GitHubCredentialMetadataStoreTests
{
    [Fact]
    public void NormalizaNombreYRechazaSecretos()
    {
        Assert.Equal("Mi token-1", GitHubCredentialMetadataStore.ValidarNombre(" Mi token-1 ", "secreto"));
        Assert.Throws<ArgumentException>(() => GitHubCredentialMetadataStore.ValidarNombre("github_pat_prueba", "otro"));
        Assert.Throws<ArgumentException>(() => GitHubCredentialMetadataStore.ValidarNombre("ghp_prueba", "otro"));
        Assert.Throws<ArgumentException>(() => GitHubCredentialMetadataStore.ValidarNombre("mi secreto", "secreto"));
        Assert.Throws<ArgumentException>(() => GitHubCredentialMetadataStore.ValidarNombre("a\nb", "otro"));
        Assert.Throws<ArgumentException>(() => GitHubCredentialMetadataStore.ValidarNombre(new string('a', 81), "otro"));
    }
    [Fact]
    public void IdentidadSinMetadatosNoInventaFechaNiExponeToken()
    {
        var identidad = GitHubCredentialMetadataStore.Identidad("Token habitual", "github_pat_prueba", null);
        Assert.Contains("Sin nombre asignado", identidad);
        Assert.Contains("fecha desconocida", identidad);
        Assert.Contains("Fine-grained", identidad);
        Assert.DoesNotContain("github_pat_prueba", identidad);
    }
    [Fact]
    public void MetadatosCifradosVinculadosAlTokenEnWindows()
    {
        if (!OperatingSystem.IsWindows()) return;
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "meta.dat");
            var almacen = new GitHubCredentialMetadataStore(ruta);
            var fecha = new DateTimeOffset(2026, 12, 3, 0, 0, 0, TimeSpan.Zero);
            almacen.Guardar("github_pat_prueba", "Nombre de prueba", fecha);
            Assert.Equal(new GitHubCredentialMetadata("Nombre de prueba", fecha), almacen.Cargar("github_pat_prueba"));
            Assert.Null(almacen.Cargar("github_pat_otro"));
            Assert.DoesNotContain("Nombre de prueba", System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(ruta)));
            almacen.Guardar("github_pat_prueba", "Nombre nuevo", almacen.Cargar("github_pat_prueba")?.GuardadoUtc);
            Assert.Equal(new GitHubCredentialMetadata("Nombre nuevo", fecha), almacen.Cargar("github_pat_prueba"));
            File.WriteAllBytes(ruta, new byte[] { 1, 2, 3 });
            Assert.Null(almacen.Cargar("github_pat_prueba"));
            almacen.Eliminar();
            Assert.Null(almacen.Cargar("github_pat_prueba"));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    [Fact]
    public void CambiarNombreNoReescribeCredencialSeparadaEnWindows()
    {
        if (!OperatingSystem.IsWindows()) return;
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var ruta = Path.Combine(dir, "cred.dat");
            var credencial = new GitHubMaintenanceCredentialStore(ruta);
            var meta = new GitHubCredentialMetadataStore(Path.Combine(dir, "meta.dat"));
            credencial.Guardar("github_pat_prueba");
            byte[] antes = File.ReadAllBytes(ruta);
            meta.Guardar(credencial.Cargar()!, "Alias", null);
            Assert.Equal(antes, File.ReadAllBytes(ruta));
            Assert.Equal("github_pat_prueba", credencial.Resolver("habitual"));
            Assert.Null(meta.Cargar("github_pat_prueba")!.GuardadoUtc);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
}
