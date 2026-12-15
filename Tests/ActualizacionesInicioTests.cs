using Xunit;
using System.Text.Json;

namespace AOUpdate.Tests;

public sealed class ActualizacionesInicioTests
{
    private static string Fuente(string carpeta, string nombre) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, carpeta, nombre + ".txt"));

    [Fact]
    public void InicioRespetaPreferenciaYEvitaAvisosDuplicados()
    {
        var fuente = Fuente("ColumnFixtures", "FrmAOgodot.Actualizaciones");
        Assert.Contains("if (actualizacionesInicioComprobadas) return;", fuente);
        Assert.Contains("if (!config.BuscarActualizacionesAlIniciar) return;", fuente);
        Assert.Contains("if (!GitHubReleaseUpdate.EsPosterior(Version, ultima.Version)) return;", fuente);
        Assert.Contains("new FrmActualizacion(Version, config.ModoOscuro, ultima)", fuente);
    }

    [Fact]
    public void InicioEsperaOperacionGitYNoInterrumpeOtroDialogo()
    {
        var fuente = Fuente("ColumnFixtures", "FrmAOgodot.Actualizaciones");
        Assert.Contains("Form.ActiveForm == this && operacionGitCts == null", fuente);
        Assert.Contains("await Task.Delay(1000, cancelacion.Token)", fuente);
        Assert.Contains("consultaActualizacionInicio?.Cancel();", fuente);
    }

    [Fact]
    public void ConfirmacionesSonTematicasYCancelarEsPredeterminado()
    {
        var fuente = Fuente("ColumnFixtures", "FrmActualizacion");
        Assert.DoesNotContain("MessageBox.Show", fuente);
        Assert.Contains("TemaConfiguracion.Aplicar(ventana, oscuro)", fuente);
        Assert.Contains("ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;", fuente);
        Assert.Contains("ConfirmarInstalacion(\"Instalar actualización\"", fuente);
        Assert.Contains("ConfirmarInstalacion(\"Confirmar instalación\"", fuente);
    }

    [Fact]
    public void CredencialCaducadaSeNotificaEnConsultaDescargaEInicio()
    {
        var formulario = Fuente("ColumnFixtures", "FrmActualizacion");
        var inicio = Fuente("ColumnFixtures", "FrmAOgodot.Actualizaciones");
        Assert.Contains("GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(token, operacion.Token)", formulario);
        Assert.Contains("GitHubReleaseClient.EnviarConRespaldoAnonimoAsync(http,", formulario);
        Assert.Contains("GitHubReleaseClient.AvisoCredencialRechazada", formulario);
        Assert.Contains("credencialRechazada = false;", formulario);
        Assert.Contains("GitHubReleaseClient.ObtenerUltimaConDiagnosticoAsync(token, cancelacion.Token)", inicio);
        Assert.Contains("if (consulta.CredencialRechazada) ventana.MostrarAvisoCredencialRechazada();", inicio);
    }

    [Fact]
    public void PreferenciaSeCargaGuardaYEstaActivadaPorDefecto()
    {
        var modelo = Fuente("ButtonFixtures", "Configuracion");
        var formulario = Fuente("ButtonFixtures", "FrmConfiguracion");
        Assert.Contains("BuscarActualizacionesAlIniciar { get; set; } = true;", modelo);
        Assert.Contains("chkBuscarActualizacionesAlIniciar.Checked = config.BuscarActualizacionesAlIniciar;", formulario);
        Assert.Contains("config.BuscarActualizacionesAlIniciar = chkBuscarActualizacionesAlIniciar.Checked;", formulario);
        Assert.Contains("configActual.CopiaParaEdicion()", formulario);
    }
    [Fact]
    public void OmitirVersionSoloAfectaAlAvisoAutomatico()
    {
        var inicio = Fuente("ColumnFixtures", "FrmAOgodot.Actualizaciones");
        var formulario = Fuente("ColumnFixtures", "FrmActualizacion");
        var disenador = Fuente("ButtonFixtures", "FrmActualizacion.Designer");
        // El aviso de inicio descarta la versión omitida y la guarda al pulsar el botón.
        Assert.Contains("if (GitHubReleaseUpdate.EsVersionOmitida(ultima.Version, config.VersionOmitida)) return;", inicio);
        Assert.Contains("config.VersionOmitida = ventana.VersionOmitidaSolicitada;", inicio);
        Assert.Contains("VersionOmitidaSolicitada = ultima?.Version", formulario);
        // La búsqueda manual no consulta la versión omitida.
        int manual = inicio.IndexOf("buscarActualizacionesToolStripMenuItem_Click", StringComparison.Ordinal);
        Assert.DoesNotContain("VersionOmitida", inicio[manual..]);
        // Botón definido en el diseñador, oculto salvo en el aviso automático y durante descargas.
        Assert.Contains("btnOmitir.Visible = false;", disenador);
        Assert.Contains("btnOmitir.Visible = modoAviso && !busy;", formulario);
    }

    [Fact]
    public void VersionOmitidaVaciaEnConfiguracionAnteriorYSobreviveCopia()
    {
        var anterior = JsonSerializer.Deserialize<Configuracion>("{\"ModoOscuro\":false}");
        Assert.NotNull(anterior);
        Assert.Equal("", anterior.VersionOmitida);
        var config = new Configuracion { VersionOmitida = "1.0.18" };
        Assert.Equal("1.0.18", config.CopiaParaEdicion().VersionOmitida);
        Assert.Equal("1.0.18", JsonSerializer.Deserialize<Configuracion>(JsonSerializer.Serialize(config))!.VersionOmitida);
    }

    [Fact]
    public void ConfiguracionAnteriorActivaLaBusquedaPorDefecto()
    {
        var config = JsonSerializer.Deserialize<Configuracion>("{\"ModoOscuro\":false}");
        Assert.NotNull(config);
        Assert.True(config.BuscarActualizacionesAlIniciar);
        Assert.False(config.ModoOscuro);
    }

    [Fact]
    public void PreferenciaDesactivadaSobreviveSerializacion()
    {
        var config = new Configuracion { BuscarActualizacionesAlIniciar = false };
        var restaurada = JsonSerializer.Deserialize<Configuracion>(JsonSerializer.Serialize(config));
        Assert.NotNull(restaurada);
        Assert.False(restaurada.BuscarActualizacionesAlIniciar);
    }

    [Fact]
    public void CopiaDeEdicionConservaPreferenciasYNoModificaOriginal()
    {
        var original = new Configuracion { BuscarActualizacionesAlIniciar = false,
            ColorAcentoPersonalizado = "#123456", VentanaPrincipalAncho = 1260,
            Repositorios = new() { "repo" } };
        var copia = original.CopiaParaEdicion();
        Assert.False(copia.BuscarActualizacionesAlIniciar);
        Assert.Equal(original.ColorAcentoPersonalizado, copia.ColorAcentoPersonalizado);
        Assert.Equal(original.VentanaPrincipalAncho, copia.VentanaPrincipalAncho);
        copia.Repositorios.Clear();
        copia.BuscarActualizacionesAlIniciar = true;
        Assert.Single(original.Repositorios);
        Assert.False(original.BuscarActualizacionesAlIniciar);
    }
}
