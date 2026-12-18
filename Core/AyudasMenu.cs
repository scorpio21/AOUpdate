#nullable enable
using System.Collections.Generic;

namespace AOUpdate.Core
{
    /// <summary>
    /// Issue #58: ayuda (título y texto) de cada opción del menú principal, con el mismo aspecto
    /// que la de los botones. Las claves son los nombres del diseñador de FrmAOgodot.
    /// </summary>
    internal static class AyudasMenu
    {
        internal static IReadOnlyDictionary<string, (string Titulo, string Texto)> Opciones { get; } =
            new Dictionary<string, (string Titulo, string Texto)>
        {
            // Archivo
            ["abrirCarpetaDelRepoToolStripMenuItem"] = ("Abrir carpeta del repo", "Abre la carpeta del repositorio actual en el Explorador de Windows."),
            ["elegirRutaDelRepoToolStripMenuItem"] = ("Elegir ruta del repo", "Selecciona otra carpeta como repositorio activo."),
            ["salirToolStripMenuItem"] = ("Salir", "Cierra AOUpdate."),
            // Git
            ["comprobarCambiosToolStripMenuItem"] = ("Comprobar cambios", "Comprueba el estado del repositorio y sus cambios locales y remotos."),
            ["actualizarAOToolStripMenuItem"] = ("Actualizar cambios", "Actualiza el repositorio mediante fetch y pull de la rama actual."),
            ["refrescarEstadoToolStripMenuItem"] = ("Refrescar estado local", "Vuelve a leer la rama y los cambios locales sin conectar con el remoto."),
            ["descartarCambiosLocalesToolStripMenuItem"] = ("Descartar cambios locales", "Descarta cambios locales según la operación y las protecciones de seguridad configuradas. Revisa los cambios antes de continuar."),
            ["cambiarRamaToolStripMenuItem"] = ("Cambiar rama", "Abre el selector para cambiar de rama del repositorio."),
            ["verCommitsNuevosToolStripMenuItem"] = ("Ver commits nuevos", "Consulta el remoto y muestra los commits que aún no tienes en la rama local."),
            ["verCommitsRecientesToolStripMenuItem"] = ("Ver commits recientes", "Muestra los diez últimos commits de la rama actual."),
            ["verDiffToolStripMenuItem"] = ("Ver diferencias", "Muestra las diferencias de los archivos modificados."),
            ["gestionarStashToolStripMenuItem"] = ("Gestionar Stash", "Guarda, aplica, recupera y elimina cambios guardados temporalmente."),
            ["gestionarTagsToolStripMenuItem"] = ("Gestionar Tags", "Crea, publica, revisa y elimina tags del repositorio."),
            ["estadisticasRepositorioToolStripMenuItem"] = ("Estadísticas del repositorio", "Muestra la actividad del repositorio por autor y por fecha."),
            ["resolverConflictosToolStripMenuItem"] = ("Resolver conflictos", "Revisa los archivos en conflicto y elige qué versión conservar."),
            ["gestionarGitLabToolStripMenuItem"] = ("GitLab — Proyectos", "Consulta y crea proyectos de GitLab y copia su URL Git."),
            ["gestionarBitbucketToolStripMenuItem"] = ("Bitbucket — Repositorios", "Consulta y crea repositorios de Bitbucket y sus pull requests."),
            ["solicitudesRevisionToolStripMenuItem"] = ("Pull Requests / Merge Requests", "Consulta y revisa las solicitudes de revisión de GitHub y GitLab."),
            ["crearRepoEnGitHubToolStripMenuItem"] = ("Crear repo en GitHub", "Crea un repositorio en GitHub para el proyecto actual."),
            ["publicarProyectoToolStripMenuItem"] = ("Publicar proyecto en GitHub", "Asistente para empezar a usar Git en una carpeta y publicarla en GitHub paso a paso."),
            ["subirCambiosToolStripMenuItem"] = ("Subir cambios", "Selecciona cambios y crea un commit; si no hay cambios locales, permite subir commits pendientes o publicar una rama."),
            // Herramientas
            ["gestionarPluginsToolStripMenuItem"] = ("Gestionar complementos", "Activa y usa complementos seguros: abrir enlaces HTTPS y copiar texto o rutas."),
            ["verLogsToolStripMenuItem"] = ("Ver logs", "Muestra el registro de operaciones de AOUpdate."),
            ["auditoriaGitToolStripMenuItem"] = ("Auditoría Git", "Consulta, filtra y exporta el historial de operaciones Git realizadas."),
            ["analizarCodigoToolStripMenuItem"] = ("Analizar código", "Busca problemas en el código del proyecto y propone correcciones."),
            ["limpiarLogsToolStripMenuItem"] = ("Limpiar logs", "Vacía el registro de operaciones de AOUpdate."),
            ["gestionarActionsToolStripMenuItem"] = ("GitHub — Actions", "Consulta los workflows y ejecuciones de GitHub Actions y limpia las antiguas."),
            ["gestionarReleasesToolStripMenuItem"] = ("GitHub — Releases y tags", "Consulta, crea y borra releases y tags de GitHub."),
            ["gestionarLabelsToolStripMenuItem"] = ("GitHub — Etiquetas", "Consulta, crea, edita y borra las etiquetas de incidencias de GitHub."),
            ["gestionarIssuesToolStripMenuItem"] = ("GitHub — Gestión de Issues", "Consulta, crea y edita incidencias sin iniciar un commit."),
            // Apariencia
            ["iconosModernosToolStripMenuItem"] = ("Gestor de iconos", "Asigna iconos a menús, ventanas y botones, o restaura los predeterminados."),
            ["editarColorAcentoToolStripMenuItem"] = ("Personalizar color de acento", "Cambia el acento, el fondo, los paneles, el texto y la imagen de fondo, y guarda perfiles de tema."),
            ["cambiarTemaRapidoToolStripMenuItem"] = ("Cambiar tema", "Alterna entre el tema claro y el oscuro con un clic."),
            // Ayuda
            ["manualToolStripMenuItem"] = ("Manual", "Abre el manual de usuario de AOUpdate."),
            ["buscarActualizacionesToolStripMenuItem"] = ("Buscar actualizaciones", "Comprueba si hay una versión nueva de AOUpdate y permite instalarla."),
            ["abrirGitHubDelProyectoToolStripMenuItem"] = ("Abrir GitHub del proyecto", "Abre en el navegador la página de AOUpdate en GitHub."),
            ["acercaDeToolStripMenuItem"] = ("Acerca de", "Muestra la versión de AOUpdate y sus enlaces."),
        };
    }
}
