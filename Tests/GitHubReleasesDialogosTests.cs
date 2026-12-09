using Xunit;

namespace AOUpdate.Tests;

public sealed class GitHubReleasesDialogosTests
{
    private static string Fuente(string nombre) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", nombre + ".txt"));

    [Fact]
    public void ConfirmacionesYResultadosUsanDialogosTematicosEnHiloUi()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        Assert.DoesNotContain("MessageBox.Show", fuente);
        Assert.Contains("if (InvokeRequired)", fuente);
        Assert.Contains("Invoke(new Func<bool>(() => ConfirmarBorrado", fuente);
        Assert.Contains("ConfirmarBorrado(\"Confirmar borrado de release\"", fuente);
        Assert.Contains("ConfirmarBorrado(\"Confirmar borrado de tag\"", fuente);
        Assert.Contains("ReviewNavigation.Mostrar(this, vista)", fuente);
    }

    [Fact]
    public void CancelarConservaElInventarioDeReleasesYTags()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        Assert.Contains("bool cancelado = resultado.Auditoria.EstadoOperacion == GitHubMaintenanceGuard.Estado.Cancelada;", fuente);
        Assert.Contains("if (cancelado)", fuente);
        Assert.DoesNotContain("if (!cancelado) Invalidar();", fuente);
        Assert.Contains("Se conserva el inventario consultado.", fuente);
    }

    [Fact]
    public void ColumnasMidenEncabezadosYCeldasYOfrecenAyudaCompleta()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        Assert.Contains("AjustarColumnas();", fuente);
        Assert.Contains("TextRenderer.MeasureText(columna.Text", fuente);
        Assert.Contains("TextRenderer.MeasureText(fila.SubItems[columna.Index].Text", fuente);
        Assert.Contains("ayuda.SetToolTipCeldasRecortadas(lista);", fuente);
        Assert.Contains("ayuda.SetToolTipAnclado(lblEstado", fuente);
    }

    [Fact]
    public void VistaPreviaAjustaLineasYCancelarEsLaAccionPredeterminada()
    {
        var fuente = Fuente("FrmGitHubActionsPreview");
        Assert.Contains("txtPlan.WordWrap = true;", fuente);
        Assert.Contains("txtPlan.ScrollBars = ScrollBars.Vertical;", fuente);
        Assert.Contains("AcceptButton = btnCerrar;", fuente);
        Assert.Contains("CancelButton = btnCerrar;", fuente);
        Assert.Contains("txtPlan.Select(0, 0);", fuente);
        Assert.Contains("TemaControlesOscuro.Aplicar(this, oscuro);", fuente);
    }
    [Fact]
    public void RejillaDeReleasesSeConservaEnDibujoTematico()
    {
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(lista, oscuro);", Fuente("FrmGitHubReleasesTags"));
        var tema = Fuente("TemaControlesOscuro");
        Assert.Contains("lista.GridLines || Rejillas.TryGetValue(lista, out _)", tema);
        Assert.Contains("e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom - 1", tema);
    }

    [Fact]
    public void AyudasSeOcultanAlDesactivarCerrarYOcultarVentana()
    {
        var fuente = Fuente("AyudaEmergente");
        Assert.Contains("formulario.Deactivate += Ocultar;", fuente);
        Assert.Contains("formulario.FormClosing += Cerrar;", fuente);
        Assert.Contains("formulario.VisibleChanged += EstadoFormulario;", fuente);
        Assert.Contains("formulario.Deactivate -= Ocultar;", fuente);
        Assert.Contains("control.MouseDown += Pulsar;", fuente);
        Assert.Contains("foreach (var liberar in liberarCiclo.Values) liberar();", fuente);
    }

    [Fact]
    public void AyudasCancelanEsperasYNoAparecenEnVentanasInactivas()
    {
        var fuente = Fuente("AyudaEmergente");
        Assert.Contains("cancelarEsperas.TryGetValue(control, out var cancelar)", fuente);
        Assert.Contains("cancelarEsperas[control] = espera.Stop;", fuente);
        Assert.Contains("cancelarEsperas[lista] = () => { espera.Stop(); celdaAnterior = null; };", fuente);
        Assert.Contains("cancelarEsperas[barra] = espera.Stop;", fuente);
        Assert.Contains("Form.ActiveForm == formulario || formulario.ContainsFocus", fuente);
        Assert.Contains("if (control == null || !PuedeMostrar(control)) { e.Cancel = true; return; }", fuente);
    }
    [Fact]
    public void RecargaDespuesDeBorrarReutilizaLaConsultaSinAnidarOperacion()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        Assert.Equal(2, fuente.Split("await ActualizarTrasBorrado(repo, token, ct, cancelado);").Length - 1);
        Assert.Contains("await CargarInventario(repo, token, paginaAnterior, ct, retrocederSiVacia: true);", fuente);
        Assert.Contains("retrocederSiVacia && numero > 1 && datos.Elementos.Count == 0", fuente);
        Assert.Contains("Inventario actualizado: página", fuente);
        Assert.DoesNotContain("if (!cancelado) Invalidar();", fuente);
    }

    [Fact]
    public void RecargaFallidaDesautorizaInventarioObsoletoSinVaciarCabeceras()
    {
        var fuente = Fuente("FrmGitHubReleasesTags");
        int inicio = fuente.IndexOf("private async Task ActualizarTrasBorrado(", StringComparison.Ordinal);
        int fin = fuente.IndexOf("private void MostrarResultadoBorrado(", inicio, StringComparison.Ordinal);
        var metodo = fuente[inicio..fin];
        Assert.Contains("repoConsultado = null;", metodo);
        Assert.Contains("haySiguiente = false;", metodo);
        Assert.Contains("Los datos visibles pueden estar obsoletos.", metodo);
        Assert.DoesNotContain("lista.Columns.Clear()", metodo);
        Assert.Contains("btnBorrarRelease.Enabled = libre && repoConsultado != null", fuente);
    }

    [Fact]
    public void RejillaOscuraNoUsaLineasBlancasNativasYRespetaAltoContraste()
    {
        var fuente = Fuente("TemaControlesOscuro");
        Assert.Contains("oscuro && !SystemInformation.HighContrast && lista.OwnerDraw", fuente);
        Assert.Contains("lista.GridLines = !personalizada;", fuente);
        Assert.Contains("private static readonly Color Rejilla = Color.FromArgb(65, 75, 88);", fuente);
        Assert.Contains("inicio = Math.Max(inicio, ultima.Bottom);", fuente);
        Assert.Contains("MapWindowPoints(cabecera, Handle, ref columna, 2);", fuente);
        Assert.Contains("lista.HandleDestroyed -= Desconectar;", fuente);
    }
}
