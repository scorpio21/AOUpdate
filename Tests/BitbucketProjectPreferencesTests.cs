using AOUpdate.Core;
using Xunit;

public sealed class BitbucketProjectPreferencesTests : IDisposable
{
    private readonly string carpeta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private string Ruta => Path.Combine(carpeta, "projects.json");
    private BitbucketProjectPreferences Store => new(Ruta);

    [Fact]
    public void RecuperaClaveManualEnNuevaInstancia()
    {
        Assert.True(Store.Guardar("a@example.com", "workspace", " PROJ "));
        Assert.Equal("PROJ", Store.Cargar("A@example.com", "WORKSPACE"));
    }
    [Fact]
    public void SeparaEspaciosYCuentas()
    {
        Assert.True(Store.Guardar("a@example.com", "uno", "A"));
        Assert.True(Store.Guardar("a@example.com", "dos", "B"));
        Assert.True(Store.Guardar("b@example.com", "uno", "C"));
        Assert.Equal("A", Store.Cargar("a@example.com", "uno"));
        Assert.Equal("B", Store.Cargar("a@example.com", "dos"));
        Assert.Equal("C", Store.Cargar("b@example.com", "uno"));
    }
    [Fact]
    public void ActualizaYEliminaClave()
    {
        Assert.True(Store.Guardar("a", "w", "OLD"));
        Assert.True(Store.Guardar("a", "w", "NEW"));
        Assert.Equal("NEW", Store.Cargar("a", "w"));
        Assert.True(Store.Guardar("a", "w", " "));
        Assert.Equal("", Store.Cargar("a", "w"));
    }
    [Fact]
    public void RecuperaArchivoJsonDañado()
    {
        Directory.CreateDirectory(carpeta);
        File.WriteAllText(Ruta, "{");
        Assert.Equal("", Store.Cargar("a", "w"));
        Assert.True(Store.Guardar("a", "w", "KEY"));
        Assert.Equal("KEY", Store.Cargar("a", "w"));
    }
    [Fact]
    public void InformaFalloDeEscritura()
    {
        Directory.CreateDirectory(Ruta);
        Assert.False(Store.Guardar("a", "w", "KEY"));
    }
    public void Dispose() { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
}
