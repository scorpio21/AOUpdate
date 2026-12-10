using System.Buffers.Binary;
using System.Xml.Linq;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests;

public class IconosAccionesTests
{
    [Fact]
    public void TodosLosBotonesSecundariosTienenSugerenciaValida()
    {
        foreach (var boton in DestinosIconos.BotonesSecundarios)
        {
            Assert.True(DestinosIconos.IconosSugeridosPorAccion.TryGetValue(boton.Nombre, out var clave), boton.Nombre);
            Assert.Contains(clave!, DestinosIconos.CatalogoBotones.Keys);
        }
    }

    [Theory]
    [InlineData("btnImportar", "IconoBtnImportarIcono")]
    [InlineData("btnExportar", "IconoBtnExportar")]
    [InlineData("btnTodos", "IconoBtnSeleccionar")]
    [InlineData("btnNinguno", "IconoBtnQuitar")]
    [InlineData("btnCambiar", "IconoBtnEditar")]
    [InlineData("btnRestaurar", "IconoBtnDeshacer")]
    [InlineData("btnRestablecer", "IconoBtnDeshacer")]
    [InlineData("btnAplicar", "IconoBtnAceptar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    public void GestorIconosTieneIconosPredeterminados(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmGestorIconos" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Equal(clave, DestinosIconos.IconosSugeridosPorAccion[destino.Nombre]);
        Assert.Contains(clave, DestinosIconos.CatalogoBotones.Keys);
    }

    [Theory]
    [InlineData("btnAplicarSeleccionIssue", "Aplicar selección de Issue", "IconoBtnAceptar")]
    [InlineData("btnCancelarSeleccionIssue", "Cancelar selección de Issue", "IconoBtnCancelar")]
    [InlineData("btnSeleccionarEtiquetas", "Seleccionar etiquetas", "IconoBtnTag")]
    [InlineData("btnSeleccionarAsignados", "Seleccionar asignados", "IconoBtnAsignar")]
    public void SelectoresIssueTienenIconosPersonalizables(string control, string accion, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmIssueGestion" && b.Control == control);
        Assert.Equal(accion, destino.Nombre);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Equal(clave, DestinosIconos.IconosSugeridosPorAccion[accion]);
    }

    [Theory]
    [InlineData("FrmMensajeCommit", "btnConsultarIssue", "IconoBtnBuscar")]
    [InlineData("FrmMensajeCommit", "btnListarIssues", "IconoBtnResumen")]
    [InlineData("FrmMensajeCommit", "btnDetallesIssue", "IconoBtnResumen")]
    [InlineData("FrmMensajeCommit", "btnAbrirIssue", "IconoBtnVerEnGitHub")]
    [InlineData("FrmMensajeCommit", "btnCopiarTokenIssue", "IconoBtnCopiar")]
    [InlineData("FrmMensajeCommit", "btnConsultarJira", "IconoBtnBuscar")]
    [InlineData("FrmMensajeCommit", "btnSubir", "IconoBtnPublicar")]
    [InlineData("FrmMensajeCommit", "btnCancelar", "IconoBtnCancelar")]
    [InlineData("FrmMensajeCommit", "btnElegirIssue", "IconoBtnAceptar")]
    [InlineData("FrmMensajeCommit", "btnCancelarElegirIssue", "IconoBtnCancelar")]
    [InlineData("FrmMensajeCommit", "btnComentariosDetalleIssue", "IconoBtnComentarios")]
    [InlineData("FrmMensajeCommit", "btnAbrirDetalleIssue", "IconoBtnVerEnGitHub")]
    [InlineData("FrmMensajeCommit", "btnGestionarDetalleIssue", "IconoBtnGestionar")]
    [InlineData("FrmMensajeCommit", "btnCerrarDetalleIssue", "IconoBtnCerrar")]
    [InlineData("FrmIssueComentarios", "actualizar", "IconoBtnActualizar")]
    [InlineData("FrmIssueComentarios", "publicar", "IconoBtnPublicar")]
    [InlineData("FrmIssueComentarios", "editar", "IconoBtnEditar")]
    [InlineData("FrmIssueComentarios", "eliminar", "IconoBtnEliminar")]
    [InlineData("FrmIssueComentarios", "cancelarEdicion", "IconoBtnCancelar")]
    [InlineData("FrmIssueComentarios", "cerrar", "IconoBtnCerrar")]
    public void BotonesCommitEDetallesYComentariosTienenIconosPredeterminados(string tipo, string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == tipo && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Equal(clave, DestinosIconos.IconosSugeridosPorAccion[destino.Nombre]);
    }

    [Theory]
    [InlineData("btnCargarRepos", "IconoBtnActualizar")]
    [InlineData("btnCopiarToken", "IconoBtnCopiar")]
    [InlineData("btnOlvidarToken", "IconoBtnEliminar")]
    [InlineData("btnConsultar", "IconoBtnBuscar")]
    [InlineData("btnAbrir", "IconoBtnEnlace")]
    [InlineData("btnDetalles", "IconoBtnComentarios")]
    [InlineData("btnCancelar", "IconoBtnCancelar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    public void BotonesRevisionTienenIconosPredeterminados(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmSolicitudesRevision" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.True(DestinosIconos.CatalogoBotones.ContainsKey(clave));
    }

    [Theory]
    [InlineData("btnConfirmarPublicarRama", "IconoBtnAceptar")]
    [InlineData("btnCancelarPublicarRama", "IconoBtnCancelar")]
    public void ConfirmacionPublicacionTieneIconos(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmAOgodot" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
    }

    [Theory]
    [InlineData("btnCopiar", "IconoBtnCopiar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    public void DialogoErrorGitTieneIconosPredeterminados(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmErrorGit" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
    }

    [Theory]
    [InlineData("FrmDetalleRevision", "btnActualizar", "IconoBtnActualizar")]
    [InlineData("FrmDetalleRevision", "btnPublicar", "IconoBtnPublicar")]
    [InlineData("FrmDetalleRevision", "btnCancelar", "IconoBtnCancelar")]
    [InlineData("FrmDetalleRevision", "btnCerrar", "IconoBtnCerrar")]
    [InlineData("FrmPublicarRevision", "btnPublicar", "IconoBtnPublicar")]
    [InlineData("FrmPublicarRevision", "btnCancelar", "IconoBtnCancelar")]
    [InlineData("FrmPublicarRevision", "btnConfirmarPublicarRevision", "IconoBtnPublicar")]
    [InlineData("FrmPublicarRevision", "btnNoPublicarRevision", "IconoBtnCancelar")]
    public void DetalleYPublicacionRevisionTienenIconos(string tipo, string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == tipo && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.True(DestinosIconos.CatalogoBotones.ContainsKey(clave));
    }

    [Fact]
    public void AccionesEquivalentesReutilizanRecursos()
    {
        var sugerencias = DestinosIconos.IconosSugeridosPorAccion;
        Assert.Equal(sugerencias["Actualizar"], sugerencias["Recargar"]);
        Assert.Equal(sugerencias["Guardar"], sugerencias["Guardar cambios"]);
        Assert.NotEqual(sugerencias["Cerrar"], sugerencias["Eliminar"]);
    }

    [Fact]
    public void CatalogoTieneRecursosMultirresolucion()
    {
        var recursos = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "IconFixtures", "Resources.xml"));
        Assert.Equal(57, DestinosIconos.CatalogoBotones.Count);
        foreach (var par in DestinosIconos.CatalogoBotones)
        {
            var recurso = recursos.Root!.Elements("data").Single(x => (string?)x.Attribute("name") == par.Key);
            var datos = Convert.FromBase64String(recurso.Element("value")!.Value);
            Assert.Equal(1, BinaryPrimitives.ReadUInt16LittleEndian(datos.AsSpan(2, 2)));
            int total = BinaryPrimitives.ReadUInt16LittleEndian(datos.AsSpan(4, 2));
            var medidas = Enumerable.Range(0, total).Select(i => datos[6 + i * 16] == 0 ? 256 : (int)datos[6 + i * 16]).ToArray();
            foreach (int medida in new[] { 16, 24, 32, 48, 64, 256 }) Assert.Contains(medida, medidas);
        }
    }

    [Theory]
    [InlineData("Comprobar", "IconoBtnComprobar")]
    [InlineData("Guardar token de mantenimiento", "IconoBtnGuardar")]
    [InlineData("Comprobar token de mantenimiento", "IconoBtnComprobar")]
    [InlineData("Quitar token de mantenimiento", "IconoBtnEliminar")]
    [InlineData("Importar icono", "IconoBtnImportarIcono")]
    [InlineData("Vista previa / corregir", "IconoBtnCorregirCodigo")]
    public void SugiereNuevosIconosDeAccion(string accion, string clave)
    {
        Assert.Equal(clave, DestinosIconos.IconosSugeridosPorAccion[accion]);
        Assert.Contains(clave, DestinosIconos.CatalogoBotones.Keys);
    }

    [Theory]
    [InlineData("btnGuardarMantenimiento", "IconoBtnGuardar")]
    [InlineData("btnComprobarMantenimiento", "IconoBtnComprobar")]
    [InlineData("btnQuitarMantenimiento", "IconoBtnEliminar")]
    public void BotonesMantenimientoTienenIconoPredeterminado(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmConfiguracion" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Contains(clave, DestinosIconos.CatalogoBotones.Keys);
    }

    [Theory]
    [InlineData("btnConsultar", "IconoBtnBuscar")]
    [InlineData("btnCancelar", "IconoBtnCancelar")]
    [InlineData("btnCargarRepos", "IconoBtnActualizar")]
    [InlineData("btnWorkflowAnterior", "IconoBtnAnterior")]
    [InlineData("btnWorkflowSiguiente", "IconoBtnContinuar")]
    [InlineData("btnFiltrar", "IconoBtnFiltrar")]
    [InlineData("btnAnterior", "IconoBtnAnterior")]
    [InlineData("btnSiguiente", "IconoBtnContinuar")]
    [InlineData("btnCerrar", "IconoBtnCerrar")]
    [InlineData("btnVistaPrevia", "IconoBtnBuscar")]
    [InlineData("btnBorrarEjecuciones", "IconoBtnEliminar")]
    [InlineData("btnBorrarLogs", "IconoBtnEliminar")]
    public void BotonesActionsTienenIconoPredeterminado(string control, string clave)
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmGitHubActions" && b.Control == control);
        Assert.Equal(clave, destino.IconoPredeterminado);
        Assert.Contains(clave, DestinosIconos.CatalogoBotones.Keys);
    }

    [Fact]
    public void VistaPreviaActionsTieneIconoDeCerrar()
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmGitHubActionsPreview" && b.Control == "btnCerrar");
        Assert.Equal("IconoBtnCerrar", destino.IconoPredeterminado);
    }

    [Fact]
    public void ConfirmacionActionsTieneIconoDeEliminar()
    {
        var destino = Assert.Single(DestinosIconos.BotonesSecundarios, b => b.Tipo == "FrmGitHubActionsPreview" && b.Control == "btnConfirmar");
        Assert.Equal("IconoBtnEliminar", destino.IconoPredeterminado);
    }

    [Fact]
    public void DetectaCambiosPendientesYRestauracion()
    {
        var id = DestinosIconos.IdBoton("FrmAcercaDe", "btnCerrar");
        var original = new Dictionary<string, string>();
        var actual = new Dictionary<string, string> { [id] = "IconoBtnCerrar" };
        Assert.True(PreferenciasIconos.HayCambios(original, actual));
        Assert.False(PreferenciasIconos.HayCambios(actual, new(actual)));
        Assert.True(PreferenciasIconos.HayCambios(actual, original));
        Assert.True(PreferenciasIconos.HayCambios(actual, new() { [id] = "IconoBtnActualizar" }));
    }

    [Fact]
    public void ConservaIconoSecundarioNuevoAlRecargar()
    {
        string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "iconos.json");
        try
        {
            string id = DestinosIconos.IdBoton("FrmAcercaDe", "btnGitHub");
            var opciones = new Dictionary<string, string> { [id] = "IconoBtnVerEnGitHub", ["menu"] = "IconoPrincipalVentana" };
            PreferenciasIconos.Guardar(ruta, opciones);
            var recargadas = PreferenciasIconos.Cargar(ruta);
            Assert.False(PreferenciasIconos.HayCambios(opciones, recargadas));
            Assert.Equal("IconoBtnVerEnGitHub", recargadas[id]);
            recargadas.Remove(id);
            PreferenciasIconos.Guardar(ruta, recargadas);
            Assert.Single(PreferenciasIconos.Cargar(ruta));
        }
        finally { if (Directory.Exists(Path.GetDirectoryName(ruta))) Directory.Delete(Path.GetDirectoryName(ruta)!, true); }
    }
}
