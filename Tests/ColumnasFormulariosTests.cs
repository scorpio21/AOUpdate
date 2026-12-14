using System.Text.RegularExpressions;
using Xunit;

namespace AOUpdate.Tests;

public sealed class ColumnasFormulariosTests
{
    private static string Fuente(string nombre) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ColumnFixtures", nombre + ".txt"));

    [Fact]
    public void TodosLosListadosDeDetallesYTablasDelDisenadorTienenAjuste()
    {
        var controles = new Dictionary<string, string[]>
        {
            ["FrmAOgodot"] = new[] { "lvCambios", "lvHistorial" },
            ["FrmAdjuntosJira"] = new[] { "lista" },
            ["FrmAnalizadorCodigo"] = new[] { "listaHallazgos" },
            ["FrmAuditoria"] = new[] { "lista" },
            ["FrmBitbucketPullRequests"] = new[] { "lista" },
            ["FrmBitbucketRepos"] = new[] { "lista" },
            ["FrmDetalleRevision"] = new[] { "listaEntradas" },
            ["FrmDiff"] = new[] { "lstArchivos" },
            ["FrmGestorIconos"] = new[] { "lista" },
            ["FrmGitHubActions"] = new[] { "lstWorkflows", "lstEjecuciones" },
            ["FrmGitHubIssues"] = new[] { "lista" },
            ["FrmGitHubLabels"] = new[] { "lista" },
            ["FrmGitHubReleasesTags"] = new[] { "lista" },
            ["FrmGitLab"] = new[] { "lvProyectos" },
            ["FrmIncidenciasJira"] = new[] { "tabla" },
            ["FrmPlugins"] = new[] { "lvPlugins" },
            ["FrmPrimerCommitProyecto"] = new[] { "lista" },
            ["FrmSolicitudesRevision"] = new[] { "lista" },
            ["FrmStash"] = new[] { "lvStashes" },
            ["FrmTags"] = new[] { "lvTags" }
        };
        var inventario = new List<string>();
        foreach (var archivo in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures"), "*.Designer.txt"))
        {
            string nombre = Path.GetFileName(archivo).Replace(".Designer.txt", "");
            string fuente = File.ReadAllText(archivo);
            foreach (Match m in Regex.Matches(fuente, @"\b(\w+)\s*=\s*new\s+(?:System\.Windows\.Forms\.)?(ListView|DataGridView)\s*\("))
            {
                string control = m.Groups[1].Value;
                if (m.Groups[2].Value == "DataGridView" || Regex.IsMatch(fuente, @"\b" + Regex.Escape(control) + @"\.View\s*=\s*View\.Details\b"))
                    inventario.Add(nombre + ":" + control);
            }
        }
        Assert.Equal(controles.SelectMany(p => p.Value.Select(c => p.Key + ":" + c)).OrderBy(x => x, StringComparer.Ordinal),
            inventario.OrderBy(x => x, StringComparer.Ordinal));
        foreach (var par in controles)
        {
            string fuente = Fuente(par.Key);
            if (par.Key == "FrmAOgodot") fuente += Fuente("FrmAOgodot.PestanasActividad");
            // Los tres listados ya validados tienen medidas y ayudas específicas, que se conservan.
            if (par.Key is "FrmGitHubLabels" or "FrmGitHubReleasesTags" or "FrmTags")
            {
                Assert.Contains("AjustarColumnas();", fuente);
                Assert.Contains("SetToolTipCeldasRecortadas(", fuente);
                Assert.Contains("SizeChanged +=", fuente);
                continue;
            }
            foreach (string control in par.Value)
                Assert.Matches(@"ColumnasAdaptables\.Actualizar\(" + Regex.Escape(control) + @"\s*[,)]", fuente);
        }
    }

    [Fact]
    public void ActionsAjustaAmbasTablasTrasCargarYUsaRejillaTematica()
    {
        var fuente = Fuente("FrmGitHubActions").ReplaceLineEndings("\n");
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(lista, oscuro);", fuente);
        Assert.Contains("finally { lstWorkflows.EndUpdate(); }\n        ColumnasAdaptables.Actualizar(lstWorkflows);", fuente);
        Assert.Contains("finally { lstEjecuciones.EndUpdate(); }\n        ColumnasAdaptables.Actualizar(lstEjecuciones);", fuente);
        Assert.Contains("r?.Workflows?.ToString() ?? \"?\"", fuente);
        Assert.Contains("r?.Ejecuciones?.ToString() ?? \"?\"", fuente);
    }

    [Fact]
    public void AjusteInicialEsperaAlHandleYNoConfundeCambiosNativosConManuales()
    {
        var fuente = Fuente("ColumnasAdaptables");
        Assert.Contains("lista.HandleCreated += (_, _) => MedirAlCrearHandle()", fuente);
        Assert.Contains("lista.BeginInvoke(new Action", fuente);
        Assert.Contains("if (lista.Visible) Medir()", fuente);
        Assert.Contains("PoliticaColumnas.EsCambioManualCabecera(cabecera.Codigo)", fuente);
        Assert.Contains("cabecera.Ventana == SendMessage(Handle, LvmGetHeader", fuente);
        Assert.Contains("gestoCabecera && (Control.MouseButtons & MouseButtons.Left) != 0", fuente);
        Assert.Contains("new ColumnasAdaptables.CambiosManualesCabecera(lista", Fuente("FrmGitHubReleasesTags"));
    }

    [Fact]
    public void AjusteRespetaDisenadorAnchosManualesYActividadIncremental()
    {
        var fuente = Fuente("ColumnasAdaptables");
        Assert.Contains("IconosPersonalizadosVentana.EnDisenador(lista)", fuente);
        Assert.Contains("IconosPersonalizadosVentana.EnDisenador(tabla)", fuente);
        Assert.Contains("manuales.Add(lista.Columns[indice])", fuente);
        Assert.Contains("new CambiosManualesCabecera(lista", fuente);
        Assert.DoesNotContain("lista.ColumnWidthChanged +=", fuente);
        Assert.Contains("!manuales.Contains(c)", fuente);
        Assert.Contains("ayuda.SetToolTipCeldasRecortadas(lista)", fuente);
        Assert.Contains("ayuda.Dispose(); Listas.Remove(lista)", fuente);
        Assert.Contains("tabla.ShowCellToolTips = true", fuente);
        Assert.Contains("ColumnasAdaptables.AnadirFila(lvCambios, item)", Fuente("FrmAOgodot.Logging"));
    }
    [Fact]
    public void AuditoriaUsaLimiteEspecificoYRejillaTematica()
    {
        var fuente = Fuente("FrmAuditoria");
        Assert.Contains("columnaRelleno: colCategoria.Index", fuente);
        Assert.Contains("columnaLimitada: colRepositorio.Index, maximoColumna: 280", fuente);
        Assert.Contains("TemaConfiguracion.Aplicar(this, oscuro)", fuente);
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(lista, oscuro)", fuente);
        Assert.Contains("ayuda.SetToolTip(btnExportar", fuente);
        Assert.Contains("LimiteAutomatico(columna.Index, ColumnaLimitada, MaximoColumna)", Fuente("ColumnasAdaptables"));
    }
    [Fact]
    public void AnalizadorReutilizaTemaYRejillaSinPintoresDuplicados()
    {
        var fuente = Fuente("FrmAnalizadorCodigo");
        Assert.Contains("TemaConfiguracion.Aplicar(this, oscuro)", fuente);
        Assert.Contains("TemaControlesOscuro.AplicarRejilla(listaHallazgos, oscuro)", fuente);
        Assert.Contains("IconosPersonalizadosVentana.Aplicar(this", fuente);
        Assert.Contains("ayuda.SetToolTip(btnRestaurar", fuente);
        Assert.DoesNotContain("listaHallazgos.DrawSubItem +=", fuente);
        Assert.DoesNotContain("botonDeshabilitado_Paint", fuente);
    }

    [Fact]
    public void AnalizadorMantieneProgresoNativoEnClaroYAltoContraste()
    {
        var fuente = Fuente("FrmAnalizadorCodigo");
        Assert.Contains("if (oscuro && !SystemInformation.HighContrast)", fuente);
        Assert.Contains("barraProgreso.Visible = false", fuente);
        Assert.Contains("panelProgreso.Controls.SetChildIndex(progresoOscuro, indice)", fuente);
        Assert.Contains("barraProgreso.Style = activo ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks", fuente);
        Assert.Contains("CambiarProgreso(true);", fuente);
        Assert.Contains("CambiarProgreso(false);", fuente);
        Assert.Contains("AccessibleRole = AccessibleRole.ProgressBar", fuente);
    }

    [Fact]
    public void IndicadorOscuroDetieneYLiberaSuTemporizador()
    {
        var fuente = Fuente("FrmAnalizadorCodigo");
        Assert.Contains("activo && Visible && IsHandleCreated && !IsDisposed && !Disposing", fuente);
        Assert.Contains("protected override void OnHandleDestroyed", fuente);
        Assert.Contains("protected override void OnVisibleChanged", fuente);
        Assert.Contains("if (!temporizadorLiberado) animacion.Stop()", fuente);
        Assert.Contains("animacion.Dispose();", fuente);
        Assert.Contains("ControlStyles.OptimizedDoubleBuffer", fuente);
    }
    [Fact]
    public void PrincipalReutilizaFormaBotonesEnAmbosTemasYActualizaAyudas()
    {
        var apariencia = Fuente("FrmAOgodot.Apariencia");
        var botones = Fuente("FrmAOgodot.IconosBotones");
        Assert.Equal(2, Regex.Matches(apariencia, @"AplicarAcentoPersonalizado\(\);\s*AplicarEstiloBotonesPrincipales\(\);\s*TemaControlesOscuro\.AplicarNativos").Count);
        Assert.Contains("ayudaBotonesPrincipales.ModoOscuro = oscuro", apariencia);
        Assert.Contains("TemaConfiguracion.AplicarFormaBoton(boton,", botones);
        Assert.Contains("EnumerarBotonesPrincipales()", botones);
    }
    [Fact]
    public void GestorIconosReutilizaEstiloAyudasYDistribuyeCatalogo()
    {
        var fuente = Fuente("FrmGestorIconos");
        Assert.Contains("ConfigurarBotonesGestor(oscuro);", fuente);
        Assert.Contains("TemaConfiguracion.AplicarFormaBoton(boton,", fuente);
        Assert.Contains("ayuda.SetToolTip(boton, texto);", fuente);
        Assert.Contains("Disposed += (_, _) => ayuda.Dispose();", fuente);
        Assert.Contains("Load += (_, _) => InicializarDistribucionGestor();", fuente);
        Assert.Contains("SizeChanged += (_, _) => DistribuirBotonesCatalogo();", fuente);
        Assert.Contains("btnNinguno.SetBounds(x + mitad + separacion, y", fuente);
        Assert.Contains("listaCatalogo.SetBounds(x, arriba", fuente);
        Assert.Contains("btnAplicar.SetBounds(btnCerrar.Left", fuente);
        Assert.Contains("IconosPersonalizadosVentana.Aplicar(this, PreferenciasIconos.Cargar(ruta));", fuente);
    }
    [Fact]
    public void GestorIconosOcultaPrincipalYLoRestauraEnFinally()
    {
        var fuente = Fuente("FrmAOgodot.Iconos");
        Assert.Matches(@"Hide\(\);\s*resultado = gestor\.ShowDialog\(this\);\s*}\s*finally", fuente);
        Assert.Contains("if (principalVisible && !IsDisposed && !Disposing)", fuente);
        Assert.Matches(@"Show\(\);\s*Activate\(\);", fuente);
        Assert.Contains("if (resultado == DialogResult.OK)", fuente);
    }
    [Fact]
    public void GestorIconosReservaCatalogoYAccionesEnFranjaInferior()
    {
        var fuente = Fuente("FrmGestorIconos");
        Assert.Contains("int estado = pie - E(54), inferior = estado - gap;", fuente);
        Assert.Contains("listaCatalogo.TileSize = new Size", fuente);
        Assert.Contains("btnCambiar.SetBounds(btnRestaurar.Left", fuente);
        Assert.Contains("btnAplicar.Text = \"Guardar y cerrar\";", fuente);
    }
}
