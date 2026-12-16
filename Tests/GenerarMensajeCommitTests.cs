using Xunit;

namespace AOUpdate.Tests;

// Botón «Generar» de Subir cambios: definido en el diseñador y sin pisar un mensaje escrito.
public sealed class GenerarMensajeCommitTests
{
    private static string Fuente(string carpeta, string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, carpeta, nombre + ".txt"));

    [Fact]
    public void BotonEnElDisenadorJuntoAlMensaje()
    {
        var disenador = Fuente("ButtonFixtures", "FrmMensajeCommit.Designer");
        Assert.Contains("btnGenerarMensaje.Text = \"Generar\";", disenador);
        Assert.Contains("btnGenerarMensaje.Click += btnGenerarMensaje_Click;", disenador);
        Assert.Contains("panelMensaje.Controls.Add(btnGenerarMensaje);", disenador);
        Assert.Contains("tabla.Controls.Add(panelMensaje, 0, 0);", disenador);
    }

    [Fact]
    public void PideConfirmacionYUsaGitDiffDelRepositorio()
    {
        var fuente = Fuente("ColumnFixtures", "FrmMensajeCommit");
        Assert.Contains("¿Reemplazar el mensaje escrito por uno generado?", fuente);
        Assert.Contains("\"diff\", \"--numstat\", \"--no-renames\", \"HEAD\", \"--\"", fuente);
        Assert.Contains("GitCommitMessageGenerator.Generar(marcados, lineas)", fuente);
        Assert.Contains("ayuda.SetToolTip(btnGenerarMensaje,", fuente);
        Assert.Contains("remoto.Output.Trim() : \"\", repoPath))", Fuente("ColumnFixtures", "FrmAOgodot.Git"));
    }
}
