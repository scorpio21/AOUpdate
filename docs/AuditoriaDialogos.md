# Auditoría de diálogos — v1.0.15, fase 2

Migradas 172 llamadas en 44 archivos de formularios al diálogo común `FrmDialogoTematico.Mostrar`.

- Aceptar, Sí/No y Sí/No/Cancelar conservan sus resultados; la respuesta predeterminada es no afirmativa en preguntas, incluso si antes era Sí.
- Texto seleccionable, desplazable y con saltos Windows; propietario explícito y tema inferido del fondo del propietario.
- Se conservan las confirmaciones especializadas ya existentes.
- Dos avisos nativos de Program.cs se mantienen antes de inicializar la configuración: no hay propietario ni tema fiable y la lectura de configuración podría fallar.
- Diálogos nativos de archivos y del sistema no se sustituyen.
- Validación de ejecución, DPI, temas, diseñador, CHM y GitHub Actions pendiente.

| Archivo | Llamadas migradas |
|---|---:|
| `Forms/FrmAOgodot/FrmAOgodot.Actualizaciones.cs` | 1 |
| `Forms/FrmAOgodot/FrmAOgodot.Cancelacion.cs` | 1 |
| `Forms/FrmAOgodot/FrmAOgodot.Conflictos.cs` | 2 |
| `Forms/FrmAOgodot/FrmAOgodot.Diff.cs` | 1 |
| `Forms/FrmAOgodot/FrmAOgodot.Estadisticas.cs` | 2 |
| `Forms/FrmAOgodot/FrmAOgodot.Git.cs` | 4 |
| `Forms/FrmAOgodot/FrmAOgodot.GitLab.cs` | 6 |
| `Forms/FrmAOgodot/FrmAOgodot.Menu.cs` | 1 |
| `Forms/FrmAOgodot/FrmAOgodot.Repositorios.cs` | 6 |
| `Forms/FrmAOgodot/FrmAOgodot.Stash.cs` | 2 |
| `Forms/FrmAOgodot/FrmAOgodot.Tags.cs` | 2 |
| `Forms/FrmAcercaDe.cs` | 1 |
| `Forms/FrmAdjuntosJira.cs` | 9 |
| `Forms/FrmAnalizadorCodigo.cs` | 13 |
| `Forms/FrmAuditoria.cs` | 3 |
| `Forms/FrmBitbucketConfiguracion.cs` | 2 |
| `Forms/FrmBitbucketPullRequests.cs` | 2 |
| `Forms/FrmBitbucketRepos.cs` | 2 |
| `Forms/FrmComentariosJira.cs` | 5 |
| `Forms/FrmConfiguracion.cs` | 9 |
| `Forms/FrmConsultaJira.cs` | 4 |
| `Forms/FrmCrearJira.cs` | 1 |
| `Forms/FrmCrearRepoGitHub.cs` | 4 |
| `Forms/FrmDetalleJira.cs` | 1 |
| `Forms/FrmDetalleRevision.cs` | 2 |
| `Forms/FrmEditorTema.cs` | 7 |
| `Forms/FrmEstadisticas.cs` | 1 |
| `Forms/FrmGestionJira.cs` | 6 |
| `Forms/FrmGestorIconos.cs` | 8 |
| `Forms/FrmGitLab.cs` | 5 |
| `Forms/FrmGraficoCommits.cs` | 1 |
| `Forms/FrmIncidenciasJira.cs` | 1 |
| `Forms/FrmIssueComentarios.cs` | 3 |
| `Forms/FrmIssueEditor.cs` | 1 |
| `Forms/FrmIssueGestion.cs` | 4 |
| `Forms/FrmMensajeCommit.cs` | 6 |
| `Forms/FrmPlugins.cs` | 5 |
| `Forms/FrmPrimerCommitProyecto.cs` | 2 |
| `Forms/FrmPublicarProyecto.cs` | 13 |
| `Forms/FrmPublicarRevision.cs` | 2 |
| `Forms/FrmResolverConflictos.cs` | 8 |
| `Forms/FrmSelectorRama.cs` | 1 |
| `Forms/FrmSolicitudesRevision.cs` | 8 |
| `Forms/FrmStash.cs` | 4 |

## Fase 3: cierre técnico pendiente de validación

- Revisión estática de integración: los formularios no contienen llamadas directas a MessageBox.Show; permanecen dos avisos nativos en Program.cs antes de inicializar la configuración.
- Diálogo común: escala de diseñador explícita, botones planos temáticos y resultado no afirmativo al cerrar preguntas con X/Escape. Ayuda contextual asociada al capítulo 10.
- Publicación protegida: falla si falta Inno Setup, si el compilador devuelve error o si falta el instalador esperado; los tres artefactos de la versión son obligatorios.
- Fuentes HTML del manual sincronizadas a v1.0.15; script `scripts/CompilarManualChm.ps1` para recompilación aislada en Windows, con comprobación del resultado y cabecera ITSF antes de sustituir el CHM anterior.
- Tres pruebas de regresión adicionales; objetivo 1461 pruebas (pendiente de ejecución). Falta generar el CHM en Windows, validar diseñador, diálogos, pruebas y ejecución real de GitHub Actions. No se modifica la versión publicada.

