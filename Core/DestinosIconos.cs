#nullable enable
using System.Collections.Generic;

namespace AOUpdate.Core
{
    internal static partial class DestinosIconos
    {
        internal sealed record Ventana(string Tipo, string Nombre, string? Recurso);
        internal sealed record Boton(string Control, string Nombre, string? IconoPredeterminado = null, string? Ayuda = null);
        internal static string IdVentana(string tipo) => "ventana:" + tipo;
        internal static string IdBoton(string tipo, string control) => "boton:" + tipo + ":" + control;
        internal static IReadOnlyList<Ventana> Ventanas { get; } = new Ventana[]
        {
            new("FrmAOgodot", "Ventana principal", "IconoPrincipalVentana"),
            new("FrmMensajeCommit", "Subir cambios", "IconoCommitPushVentana"),
            new("FrmGitHubIssues", "Gestión de Issues GitHub", "IconoGestionIssuesVentana"),
            new("FrmGitHubReleaseEditor", "Editor de releases GitHub", "IconoRemotoGitHubVentana"),
            new("FrmIssueEditor", "Editor Markdown de GitHub", "IconoGestionIssuesVentana"),
            new("FrmIssueGestion", "Gestión de incidencias GitHub", "IconoGestionIssuesVentana"),
            new("FrmIssueComentarios", "Comentarios de incidencia GitHub", "IconoComentariosIssueVentana"),
            new("FrmAuditoria", "Auditoría Git", "IconoAuditoriaGitVentana"),
            new("FrmConsultaJira", "Consulta Jira", "IconoConsultaJiraVentana"),
            new("FrmDetalleJira", "Detalle Jira", "IconoDetalleJiraVentana"),
            new("FrmEditarJira", "Editar Jira", "IconoEditarJiraVentana"),
            new("FrmCrearJira", "Crear Jira", "IconoCrearJiraVentana"),
            new("FrmIncidenciasJira", "Incidencias Jira", "IconoIncidenciasJiraVentana"),
            new("FrmGestionJira", "Gestión Jira", "IconoGestionJiraVentana"),
            new("FrmAdjuntosJira", "Adjuntos Jira", "IconoAdjuntosJiraVentana"),
            new("FrmComentariosJira", "Comentarios Jira", "IconoComentariosJiraVentana"),
            new("FrmDialogoTematico", "Diálogo común", "IconoConfirmacionJiraVentana"),
            new("FrmConfirmacionJira", "Confirmación Jira", "IconoConfirmacionJiraVentana"),
            new("FrmPublicarProyecto", "Publicar proyecto", "IconoPublicarProyectoVentana"),
            new("FrmPrimerCommitProyecto", "Primer commit", "IconoPrimerCommitProyectoVentana"),
            new("FrmCrearRepoGitHub", "Crear repositorio GitHub", "IconoRemotoGitHubVentana"),
            new("FrmPlugins", "Complementos", "IconoComplementosVentana"),
            new("FrmEditorTema", "Editor de temas", "IconoEditorTemaVentana"),
            new("FrmActualizacion", "Buscar actualizaciones", "IconoActualizacionesVentana"),
            new("FrmDiff", "Ver diferencias", "IconoDiferenciasVentana"),
            new("FrmStash", "Gestión de Stash", "IconoStashVentana"),
            new("FrmTags", "Gestión de Tags", "IconoTagsVentana"),
            new("FrmEstadisticas", "Estadísticas Git", "IconoEstadisticasVentana"),
            new("FrmResolverConflictos", "Resolver conflictos", "IconoConflictosVentana"),
            new("FrmGitHubActionsProgress", "Progreso de mantenimiento", "IconoRemotoGitHubVentana"),
            new("FrmGitHubActionsPreview", "Vista previa de limpieza", "IconoRemotoGitHubVentana"),
            new("FrmGitHubReleasesTags", "GitHub — Releases y tags", "IconoRemotoGitHubVentana"),
            new("FrmGitHubLabels", "GitHub — Etiquetas", "IconoRemotoGitHubVentana"),
            new("FrmGitHubActions", "GitHub Actions", "IconoRemotoGitHubVentana"),
            new("FrmGitLab", "Proyectos GitLab", "IconoGitLabVentana"),
            new("FrmSolicitudesRevision", "Pull Requests / Merge Requests", "IconoSolicitudesRevisionVentana"),
            new("FrmConsolaFlotante", "Consola flotante", "IconoConsolaVentana"),
            new("FrmDetalleRevision", "Detalle de revisión", "IconoDetalleRevisionVentana"),
            new("FrmErrorGit", "Error Git", "IconoErrorGitVentana"),
            new("FrmPublicarRevision", "Publicar revisión", "IconoPublicarRevisionVentana"),
            new("FrmSelectorRama", "Selector de rama", "IconoSelectorRamaVentana"),
            new("FrmVistaPreviaCorreccion", "Vista previa de corrección", "IconoVistaPreviaCorreccionVentana"),
            new("FrmAnalizadorCodigo", "Analizador de código", "IconoAnalizadorCodigoVentana"),
            new("FrmVisorCodigo", "Visor de código", "IconoVisorCodigoVentana"),
            new("FrmGestorIconos", "Gestor de iconos", "IconoGestorIconosVentana"),
            new("FrmBitbucketPullRequests", "Pull Requests Bitbucket", "IconoBitbucketVentana"),
            new("FrmBitbucketRepos", "Repositorios Bitbucket", "IconoBitbucketVentana"),
            new("FrmBitbucketConfiguracion", "Configuración Bitbucket", "IconoBitbucketVentana"),
            new("FrmConfiguracion", "Configuración", "IconoConfiguracionVentana"),
            new("FrmManual", "Manual de usuario", "IconoAcercaDeVentana"),
            new("FrmAcercaDe", "Acerca de", "IconoAcercaDeVentana"),
        };
        internal static IReadOnlyList<Boton> BotonesPrincipales { get; } = new Boton[]
        {
            new("btnActualizar", "Actualizar", "IconoBtnActualizar", "Actualiza el repositorio mediante fetch y pull de la rama actual."),
            new("btnComprobar", "Comprobar", "IconoBtnComprobar", "Comprueba el estado del repositorio y sus cambios locales y remotos."),
            new("btnSubir", "Commit + Push", "IconoBtnCommitPush", "Selecciona cambios y crea un commit; si no hay cambios locales, permite subir commits pendientes o publicar una rama."),
            new("btnAbrirCarpeta", "Abrir carpeta", "IconoBtnCarpeta", "Abre la carpeta del repositorio actual en el Explorador de Windows."),
            new("btnCambiarRama", "Cambiar rama", "IconoBtnCambiarRama", "Abre el selector para cambiar de rama del repositorio."),
            new("btnDescartar", "Descartar cambios", "IconoBtnDescartarCambios", "Descarta cambios locales según la operación y las protecciones de seguridad configuradas. Revisa los cambios antes de continuar."),
            new("btnCancelarOperacion", "Cancelar operación", "IconoBtnCancelar", "Solicita cancelar la operación Git en curso. Comprueba el estado del repositorio después de cancelarla."),
            new("btnAgregarRepositorio", "Añadir repositorio", "IconoBtnAgregarRepositorio", "Selecciona una carpeta para registrar un repositorio local en AOUpdate."),
            new("btnQuitarRepositorio", "Quitar repositorio", "IconoBtnQuitarRepositorio", "Quita el repositorio seleccionado de la lista de AOUpdate. No borra sus archivos ni el remoto."),
        };

        /// <summary>
        /// Issue #57: icono por defecto de cada opción de los menús desplegables de la ventana principal.
        /// Las acciones repiten el icono de su botón principal y las que abren una ventana usan el de esa ventana.
        /// Los títulos de la barra, el tema rápido y Configurar AOUpdate quedan fuera: tienen su propia presentación.
        /// </summary>
        internal static IReadOnlyDictionary<string, string> IconosMenu { get; } = new Dictionary<string, string>
        {
            ["abrirCarpetaDelRepoToolStripMenuItem"] = "IconoBtnCarpeta",
            ["elegirRutaDelRepoToolStripMenuItem"] = "IconoBtnAgregarRepositorio",
            ["salirToolStripMenuItem"] = "IconoBtnCerrar",
            ["comprobarCambiosToolStripMenuItem"] = "IconoBtnComprobar",
            ["actualizarAOToolStripMenuItem"] = "IconoBtnActualizar",
            ["refrescarEstadoToolStripMenuItem"] = "IconoBtnLocal",
            ["descartarCambiosLocalesToolStripMenuItem"] = "IconoBtnDescartarCambios",
            ["cambiarRamaToolStripMenuItem"] = "IconoBtnCambiarRama",
            ["verCommitsNuevosToolStripMenuItem"] = "IconoBtnRemoto",
            ["verCommitsRecientesToolStripMenuItem"] = "IconoGraficoCommitsVentana",
            ["verDiffToolStripMenuItem"] = "IconoDiferenciasVentana",
            ["gestionarStashToolStripMenuItem"] = "IconoStashVentana",
            ["gestionarTagsToolStripMenuItem"] = "IconoTagsVentana",
            ["estadisticasRepositorioToolStripMenuItem"] = "IconoEstadisticasVentana",
            ["resolverConflictosToolStripMenuItem"] = "IconoConflictosVentana",
            ["gestionarGitLabToolStripMenuItem"] = "IconoGitLabVentana",
            ["gestionarBitbucketToolStripMenuItem"] = "IconoBitbucketVentana",
            ["solicitudesRevisionToolStripMenuItem"] = "IconoSolicitudesRevisionVentana",
            ["crearRepoEnGitHubToolStripMenuItem"] = "IconoRemotoGitHubVentana",
            ["publicarProyectoToolStripMenuItem"] = "IconoPublicarProyectoVentana",
            ["subirCambiosToolStripMenuItem"] = "IconoBtnCommitPush",
            ["gestionarPluginsToolStripMenuItem"] = "IconoComplementosVentana",
            ["verLogsToolStripMenuItem"] = "IconoConsolaVentana",
            ["auditoriaGitToolStripMenuItem"] = "IconoAuditoriaGitVentana",
            ["analizarCodigoToolStripMenuItem"] = "IconoAnalizadorCodigoVentana",
            ["limpiarLogsToolStripMenuItem"] = "IconoBtnLimpiar",
            ["gestionarActionsToolStripMenuItem"] = "IconoRemotoGitHubVentana",
            ["gestionarReleasesToolStripMenuItem"] = "IconoBtnPublicar",
            ["gestionarLabelsToolStripMenuItem"] = "IconoGestionEtiquetasAsignados",
            ["gestionarIssuesToolStripMenuItem"] = "IconoGestionIssuesVentana",
            ["iconosModernosToolStripMenuItem"] = "IconoGestorIconosVentana",
            ["editarColorAcentoToolStripMenuItem"] = "IconoEditorTemaVentana",
            ["manualToolStripMenuItem"] = "IconoAcercaDeVentana",
            ["buscarActualizacionesToolStripMenuItem"] = "IconoActualizacionesVentana",
            ["abrirGitHubDelProyectoToolStripMenuItem"] = "IconoBtnVerEnGitHub",
            ["acercaDeToolStripMenuItem"] = "IconoAplicacionAO",
        };
    }
}
