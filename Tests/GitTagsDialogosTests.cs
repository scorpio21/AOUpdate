using Xunit;
using AOUpdate.Core;

namespace AOUpdate.Tests;

public class GitTagsDialogosTests
{
    private static string Fuente() => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "FrmTags.txt"));

    [Fact]
    public void ListadoConservaTemaDuranteGitYBloqueaAcciones()
    {
        var fuente = Fuente();
        Assert.DoesNotContain("lvTags.Enabled = false", fuente);
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(lvTags, oscuro)", fuente);
    }

    [Fact]
    public void DialogosTematicosConCancelacionPredeterminada()
    {
        var fuente = Fuente();
        Assert.DoesNotContain("MessageBox.Show", fuente);
        Assert.Contains("ventana.AcceptButton = cerrar; ventana.CancelButton = cerrar;", fuente);
        Assert.Contains("ReviewNavigation.Mostrar(this, ventana) == DialogResult.Yes", fuente);
        Assert.Contains("if (!MostrarDialogo(\"Publicar Git Tag\"", fuente);
        Assert.Contains("if (!MostrarDialogo(\"Eliminar Git Tag\"", fuente);
        Assert.Contains("if (!MostrarDialogo(\"Git Checkout\"", fuente);
    }

    [Fact]
    public void ColumnasYAyudasSeConfiguranEnEjecucion()
    {
        var fuente = Fuente();
        Assert.Contains("AjustarColumnas();", fuente);
        Assert.Contains("ayuda.SetToolTipCeldasRecortadas(lvTags)", fuente);
        Assert.Contains("EnDisenador(this)", fuente);
        Assert.Contains("Disposed += (_, _) => ayuda.Dispose();", fuente);
    }

    [Fact]
    public void ColumnaCommitUtilizaShaYCompletaAncho()
    {
        var fuente = Fuente();
        Assert.Contains("GitTagParser.LeerTagsConCommit(local.Output)", fuente);
        Assert.Contains("^{commit}", fuente);
        Assert.Contains("lvTags.SizeChanged += (_, _) => AjustarColumnaCommit()", fuente);
        Assert.Contains("PoliticaColumnas.Relleno(AnchoContenido(colCommit)", fuente);
        Assert.DoesNotContain("item.SubItems.Add(\"—\");", fuente);
    }

    [Fact]
    public void SinOperacionYSinSeleccionSoloSePuedeCrearYActualizar()
    {
        var e = GitTagsAcciones.Calcular(false, false, false);
        Assert.True(e.Crear && e.Actualizar);
        Assert.False(e.Publicar || e.Checkout || e.Eliminar);
    }

    [Fact]
    public void TagLocalSeleccionadoPermiteTodasLasAcciones()
    {
        var e = GitTagsAcciones.Calcular(false, true, false);
        Assert.True(e.Crear && e.Actualizar && e.Publicar && e.Checkout && e.Eliminar);
    }

    [Fact]
    public void TagYaPublicadoNoSePuedePublicarDeNuevo()
    {
        var e = GitTagsAcciones.Calcular(false, true, true);
        Assert.False(e.Publicar);
        Assert.True(e.Checkout && e.Eliminar);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OperacionGitEnCursoBloqueaTodasLasAcciones(bool publicado)
        => Assert.Equal(default, GitTagsAcciones.Calcular(true, true, publicado));

    [Theory]
    [InlineData("btnCrear", "IconoBtnCrear")]
    [InlineData("btnPublicar", "IconoBtnPublicar")]
    [InlineData("btnCheckout", "IconoBtnTag")]
    [InlineData("btnEliminar", "IconoBtnEliminar")]
    [InlineData("btnActualizar", "IconoBtnActualizar")]
    [InlineData("btnCancelarGit", "IconoBtnCancelar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    [InlineData("btnConfirmarDialogoTag", "IconoBtnAceptar")]
    [InlineData("btnCerrarDialogoTag", "IconoBtnCancelar")]
    public void IconosPredeterminados(string control, string recurso)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmTags" && b.Control == control);
        Assert.Equal(recurso, destino.IconoPredeterminado);
    }
}
