using Xunit;

namespace AOUpdate.Tests;

// Añadir una carpeta sin Git ofrece abrir el asistente de publicación con esa carpeta.
public sealed class CarpetaSinGitTests
{
    private static string Fuente(string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ColumnFixtures", nombre + ".txt"));

    [Fact]
    public void SelectoresUsanLaRutaQueOfreceElAsistente()
    {
        Assert.Contains("AgregarCarpetaElegida(selector.SelectedPath);", Fuente("FrmAOgodot.Repositorios"));
        Assert.Contains("AgregarCarpetaElegida(fbd.SelectedPath)", Fuente("FrmAOgodot.Config"));
    }

    [Fact]
    public void CarpetaSinGitPreguntaConNoPredeterminadoYAbreElAsistente()
    {
        var fuente = Fuente("FrmAOgodot.Repositorios");
        Assert.Contains("if (GitRepositoryCatalog.EsRepositorioLocal(ruta))", fuente);
        Assert.Contains("MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes", fuente);
        Assert.Contains("new FrmPublicarProyecto(ruta, config.ModoOscuro, usarCarpeta: true)", fuente);
        // Al volver, solo se añade si el asistente dejó la carpeta con Git.
        Assert.Contains("if (GitRepositoryCatalog.EsRepositorioLocal(ruta)) RegistrarRepositorio(ruta);", fuente);
    }

    [Fact]
    public void AsistenteRespetaLaCarpetaRecibida()
    {
        var fuente = Fuente("FrmPublicarProyecto");
        Assert.Contains("txtCarpeta.Text = usarCarpeta && Directory.Exists(carpeta) ? carpeta : PublicacionProyectoGit.RecuperarCarpeta(carpeta);", fuente);
    }
}
