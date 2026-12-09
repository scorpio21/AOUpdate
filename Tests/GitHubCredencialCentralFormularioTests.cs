using Xunit;

namespace AOUpdate.Tests;

public class GitHubCredencialCentralFormularioTests
{
    private static string Fuente(string nombre) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", nombre + ".txt"));

    [Fact]
    public void EtiquetasDesactivaAyudaNativaDeAmbosRotulos()
    {
        var fuente = Fuente("FrmGitHubLabels");
        Assert.Contains("lblEstado.AutoEllipsis = false;", fuente);
        Assert.Contains("lblCredencial.AutoEllipsis = false;", fuente);
        Assert.Contains("ayuda.SetToolTipAnclado(lblEstado", fuente);
        Assert.Contains("ayuda.SetToolTipAnclado(lblCredencial", fuente);
    }

    [Fact]
    public void ConfiguracionPermiteSustituirPatSinMostrarElAnterior()
    {
        var fuente = Fuente("FrmConfiguracion");
        Assert.Contains("UseSystemPasswordChar = true", fuente);
        Assert.Contains("ConfigGit.GuardarTokenHabitual(token, nombre.Text)", fuente);
        Assert.Contains("ConfigGit.CargarTokenHabitual()", fuente);
        Assert.Contains("btnGuardarNombreHabitual.Enabled = true;", fuente);
        var config = Fuente("ConfigGit");
        Assert.Contains("File.Move(temporal, ruta, true)", config);
        Assert.Contains("cfg.TokenCifrado = Cifrar(token, cfg.Salt)", config);
    }

    [Fact]
    public void ConsumidoresCompartenPatPrincipalSinAlternativaAutomatica()
    {
        var etiquetas = Fuente("FrmGitHubLabels");
        Assert.Contains("cfg.ObtenerTokenHabitual()", etiquetas);
        Assert.DoesNotContain("ResolverConAlternativa", etiquetas);
        foreach (var nombre in new[] { "FrmGitHubActions", "FrmGitHubReleasesTags", "FrmMensajeCommit", "FrmSolicitudesRevision" })
        {
            var fuente = Fuente(nombre);
            Assert.Contains("ConfigGit.CargarTokenHabitual()", fuente);
            Assert.DoesNotContain("ResolverConAlternativa", fuente);
        }
    }
    [Fact]
    public void CatalogoReleasesUsaLaMismaCredencialQueLasOperaciones()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        Assert.Contains("ReposAsync(token, ct)", fuente);
        Assert.DoesNotContain("ReposCombinadosAsync", fuente);
    }

    [Fact]
    public void RevisionesGitHubNoEscribenNiLeenAlmacenAntiguo()
    {
        var fuente = Fuente("FrmSolicitudesRevision");
        Assert.Contains("if (!gitlab)", fuente);
        Assert.Contains("if (gitlab && cboProveedor.SelectedIndex == 1", fuente);
        Assert.Contains("tokenStore.Guardar(true, servidorConsultado, tokenConsultado)", fuente);
        Assert.Contains("tokenStore.Cargar(true, txtServidor.Text)", fuente);
        Assert.Contains("tokenStore.Eliminar(true, txtServidor.Text)", fuente);
        Assert.DoesNotContain("ReviewTokenStore().Cargar(false", Fuente("FrmMensajeCommit"));
    }

    [Fact]
    public void RespaldoSoloSeCompruebaDeFormaExplicita()
    {
        var fuente = Fuente("FrmConfiguracion");
        Assert.Contains("token = mantenimiento.Cargar();", fuente);
        Assert.DoesNotContain("ResolverConAlternativa", fuente);
        Assert.Contains("ConsultarAsync(cliente, token, repo)", fuente);
        Assert.Contains("Respaldo (opcional", fuente, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DialogosCredencialesOcultanPropietarioYRestauranOpacidad()
    {
        var fuente = Fuente("FrmConfiguracion");
        Assert.Contains("MostrarModalCredencial(dialogo, this)", fuente);
        Assert.Contains("return MostrarModalCredencial(ventana, propietario)", fuente);
        Assert.Contains("propietario.Opacity = 0", fuente);
        Assert.Contains("if (!propietario.IsDisposed) propietario.Opacity = opacidad", fuente);
    }

    [Fact]
    public void ResultadoAjustaAlturaYEvitaSeleccionYEscrituraAccidental()
    {
        var fuente = Fuente("FrmConfiguracion");
        Assert.Contains("Math.Clamp(alturaTexto + 28, 72, 254)", fuente);
        Assert.Contains("detalle.Select(0, 0)", fuente);
        Assert.Contains("foco = cancelar", fuente);
        Assert.Contains("ventana.AcceptButton = foco", fuente);
    }
    [Fact]
    public void EstadoRevisionesOcupaFilaPropiaEnEjecucion()
    {
        var fuente = Fuente("FrmSolicitudesRevision");
        Assert.Contains("filaBotones.Controls.Remove(lblEstado);", fuente);
        Assert.Contains("filaBotones.WrapContents = true;", fuente);
        Assert.Contains("layout.Controls.Add(lblEstado, 0, 4);", fuente);
        Assert.Contains("lblEstado.TextChanged += (_, _) => AjustarAlturaEstado();", fuente);
        Assert.Contains("TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix", fuente);
    }
    [Fact]
    public void CatalogoRevisionUsaElPatActualYSoloGitHub()
    {
        var fuente = Fuente("FrmSolicitudesRevision");
        Assert.Contains("if (operacion != null || cboProveedor.SelectedIndex != 0) return;", fuente);
        Assert.Contains("new GitHubRepositoryCatalog(http).ReposAsync(token, operacion.Token)", fuente);
        Assert.Contains("cboProveedor.SelectedIndex == 1 ? txtProyecto.Text : cboRepositorios.Text", fuente);
        Assert.Contains("cboRepositorios.TextChanged += (_, _) => InvalidarSolicitudes();", fuente);
        Assert.Contains("BloquearFiltros(true);", fuente);
    }
}
