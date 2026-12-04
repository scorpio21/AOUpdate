# Mejoras e issues de AOUpdate

## Issue #41 — Fase 2.1: servicio de etiquetas (4 de diciembre de 2026)

- #42: fase 1.6 validada por el usuario con 1237 pruebas correctas, cero errores y advertencias; commit/push y cierre comunicados por el usuario.
- Nuevo servicio GitHubRepositoryLabels: consulta paginada, creación mediante POST, validación de nombre/color/descripción y diagnóstico seguro; credencial explícita, sin recurrir a otro token. Ocho casos de prueba nuevos (1245 previstos). Sin cambios en formularios ni diseñador. Pendiente compilar y validar en Windows.
- Próximas fases: formulario, edición y eliminación con confirmación, integración con issues, catálogo de repositorios y presencia de Actions, validación funcional. Para escritura de etiquetas usar token autorizado (Issues: lectura/escritura, o permiso compatible de Pull requests); el token separado de mantenimiento no se amplía automáticamente.
- Las cuatro pruebas finales de instalación y actualización automática siguen pendientes tras las siete issues.

Registro técnico histórico de cambios, fases y validaciones. Las notas de cada fase reflejan su estado en el momento de preparación; consultar la validación posterior para el estado actual.

## v1.0.10 — Issue #42, fase 1.6: cierre documental de validación (4 de diciembre de 2026)

**Estado actual:** validación funcional realizada en Windows; pendiente validar este paquete documental, commit/push y cierre efectivo en GitHub. Base: fase 1.4.2b, 1237/1237 pruebas correctas, 0 errores, 0 advertencias, 0 omitidas. Esta fase no modifica código ni pruebas.

- Diseñador: capturas de FrmConfiguracion y FrmCrearRepoGitHub sin asterisco al abrir tras la normalización de geometría de 1.4.2b. Ambos temas confirmados por el usuario en 1.4.2a; el campo de mantenimiento muestra el borde completo en la captura posterior. No se aisló experimentalmente una propiedad causal única.
- Diagnóstico: el HTTP 403 del repositorio privado AOUpdate desapareció tras añadir Actions al PAT fine-grained habitual; lectura de Actions, releases y tags correcta. El carácter privado por sí solo no era la causa demostrada.
- Credenciales: alias habitual y separado conservados tras reinicio; la credencial separada se recuperó y permitió consultar el repositorio de pruebas sin introducirla de nuevo. El listado pasó de 93 a 67 repositorios verificados al usar el PAT limitado; no se interpreta como pérdida de repositorios. El nombre es manual, no acredita permisos.
- DPAPI: PowerShell Unprotect con CurrentUser y entropía nula devolvió OK para github_habitual_metadata.dat (342 bytes), github_maintenance.dat (310 bytes) y github_maintenance_metadata.dat (390 bytes); no se mostró el contenido. No se comprobó directamente el archivo del secreto habitual ni el descifrado por otro usuario.
- Releases y tags en scorpio21/pruebas: release estable v0.0.2 y su tag protegidos; cancelación registrada; prerelease v0.0.4-seguridad eliminada con HTTP 204, tag conservado inicialmente y eliminado después mediante confirmación independiente con HTTP 204 y ausencia confirmada. Tag prueba-seguridad conservado. Auditoría de aceptación, cancelación y rechazos anteriores visible.
- Actions: workflow manual de prueba creado en scorpio21/pruebas (commit 39b5ed87a9a6134a802236d72143f4ecf95c6733). Siete ejecuciones de prueba; vista previa con dos elegibles y cinco recientes protegidas. Borrado de logs: dos aceptados, cero otros/sin procesar; ausencia de logs no verificada independientemente antes de borrar las ejecuciones. Borrado de ejecuciones: dos aceptados, dos ausentes del inventario, cero sin confirmar; quedaron cinco ejecuciones correctas. Historial de ambas operaciones comprobado. Protección de activas declarada en la vista previa, sin prueba real con ejecución activa.
- Permisos mínimos del PAT separado probado: Actions y Contents lectura/escritura, Metadata lectura; limitado a scorpio21/pruebas, caducidad elegida 04/03/2027 (no universal). No ampliar permisos por defecto. Mejora futura propuesta, no implementada: mostrar alias activo en ventanas de mantenimiento.
- Tras validar y subir esta fase, cerrar #42; quedarán #41, #40, #37, #45, #44 y #24 según inventario previo, sujeto a nueva consulta de GitHub. No cerrar #37 automáticamente. Mantener el README breve.

### Hito obligatorio al terminar las siete issues (independiente de la versión alcanzada)

1. Instalar una versión anterior de AOUpdate en otra ubicación del disco duro.
2. Comprobar que detecta y actualiza automáticamente a la última versión disponible.
3. Verificar que conserva configuración y credenciales.
4. Comprobar funcionamiento tras actualizar.

Estas cuatro pruebas siguen pendientes y deben trasladarse a las siguientes conversaciones. No dar por completado el hito sin evidencia real.

## v1.0.10 — Issue #42, fase 1.4.2b: revisión del diseñador

- Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.4.2a

- Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

## v1.0.10 — Issue #42, fase 1.4.2: nombres de credenciales

- Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.4.1: diagnóstico seguro

- Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.3: auditoría y resultados inciertos

- Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.
- Pendiente validar en Windows y con repositorio de pruebas; issue #42 abierta.

## v1.0.10 — Issue #42, fase 1.2: permisos y filtrado de credenciales

- Base exclusiva: ZIP fase 1.1, 1221/1221 pruebas correctas en Windows, cero errores y advertencias comunicados; commit/push confirmado.
- Se centraliza el ocultamiento literal del token activo y de patrones conocidos en mensajes de excepción de Actions/releases/tags, detalles de borrado e informes de mantenimiento. No garantiza detectar secretos desconocidos o transformados ni sanea historiales antiguos.
- Configuración muestra requisitos orientativos fine-grained de lectura (Actions Read / Contents Read) y escritura (Actions Write / Contents Write). Las consultas públicas pueden ser accesibles sin esos permisos; GET no demuestra escritura. Sin nuevos endpoints ni cambios de autorización.
- Cuatro pruebas nuevas, 1225 previstas. Compilación, suite y comprobación visual/remota pendientes. No se modifican Designer.cs ni resx. Issue #42 abierta; siguiente revisión: fallos de auditoría, resultados inciertos y validación real de permisos.
- Se mantienen las cuatro pruebas obligatorias de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.1: selección segura de credenciales

- Base: ZIP Fase 0, compilación Windows y 1218/1218 pruebas confirmadas; commit y push comunicados por el usuario.
- `File.Exists` puede devolver false ante errores de acceso. La lectura DPAPI ahora solo permite alternativa ante FileNotFoundException o DirectoryNotFoundException; errores de acceso, formato o cifrado bloquean la operación. La alternativa habitual se evalúa de forma diferida, únicamente si falta el archivo separado. Se aplica a Actions, releases/tags y diagnóstico de Configuración; no modifica la elección explícita de un token escrito para comprobar ni la combinación de catálogos de solo lectura.
- Tres pruebas de regresión adicionales: ruta ocupada por directorio, ausencia real y token separado válido/corrupto en Windows. Total esperado: 1221; no ejecutado en el entorno de preparación. User-Agent de los clientes de mantenimiento actualizado a 1.0.10.
- Sin cambios en Designer.cs, resx, temas, iconos, ToolTips, confirmaciones, endpoints de borrado o auditoría. Pendiente compilación y comprobación en Windows, revisión de sanitización de mensajes y resultados de red, y validación real de permisos. Issue #42 sigue abierta.
- Hito obligatorio al terminar las siete issues: instalación anterior en otra ruta, actualización a última versión publicada, conservación de configuración y credenciales, funcionamiento posterior. No se considera cumplido.

## v1.0.10 — Fase 0: revisión y planificación (2 de diciembre de 2026)

**Base exclusiva:** `AOUpdate(20261202-193449).zip`. Última validación comunicada por el usuario: 1218 pruebas correctas, cero errores y advertencias en Windows (v1.0.9). **Este paquete aún no se ha compilado ni probado en Windows.** Issue #39 confirmada fuera de la lista de abiertas de GitHub. Abiertas: #42, #41, #40, #37, #45, #44 y #24 (7); #37 es agrupadora, por lo que no representa necesariamente una implementación independiente.

### Auditoría de alcance de la issue #42

- **Ya implementado en la base:** mapa orientativo de permisos de Actions y Contents (`GitHubMaintenancePolicy`); token opcional separado cifrado con DPAPI (`GitHubMaintenanceCredentialStore`); diagnóstico de solo lectura y HTTP sin cuerpos (`GitHubMaintenanceRepositoryCheck`); confirmación explícita, registro de inicio/resultado y huellas SHA-256 (`GitHubMaintenanceGuard`); integraciones de limpieza de Actions, releases y tags; pruebas específicas de estos componentes.
- **Ya validado externamente, con alcance limitado:** según la validación del 2/12/2026, consulta con token de solo lectura y rechazo HTTP 403 de dos borrados en un repositorio de pruebas, con recursos conservados. Esto no demuestra exhaustivamente los permisos de todos los tipos de token ni todos los escenarios de red.
- **Pendiente para dar por cerrada #42:** repasar todos los flujos que crean, presentan y registran errores HTTP para evitar exposición de credenciales; comprobar que no se filtran tokens por mensajes, rutas o excepciones; auditar por separado la selección de credencial cuando falla DPAPI; revisar la clasificación de resultados inciertos (timeouts, cancelación tras petición, 5xx); inspeccionar y ampliar pruebas de permisos, cancelación, fallos de auditoría y no repetición de borrados; validación visual en ambos temas y del diseñador. No confundir comprobaciones GET con autorización de escritura.
- **Condición de cierre:** evidencia de compilación y suite completa en Windows, validación de interfaz y operaciones seguras con credenciales acotadas en repositorio de pruebas, documentación actualizada y commit/push desde AOUpdate; después cerrar #42 en GitHub. Nunca escribir tokens de prueba en documentos ni ZIP.

### Hoja de ruta propuesta

1. **Fase 1 — #42 Seguridad (prioridad alta):** revisión completa, correcciones puntuales y pruebas; no sustituir infraestructura estable.
2. **Fase 2 — #41 Etiquetas y listado GitHub:** lectura, creación y edición/borrado protegidos; estados y paginación.
3. **Fase 3 — #40 Editor Markdown:** edición fuente, vista previa inerte sin HTML activo ni carga remota automática; pruebas.
4. **Fase 4 — #37 Centro GitHub:** verificar criterios globales, integrar lo anterior y cerrar la agrupadora cuando proceda.
5. **Fase 5 — #45 Icono en barra de tareas:** investigar antes de tocar código; si la causa es ocultación deliberada del formulario principal, documentar sin modificar comportamiento.
6. **Fase 6 — #44 LaVolpe:** prototipo aislado únicamente después de resolver licencia y compatibilidad; prioridad muy baja.
7. **Fase 7 — #24 Windows Hello:** estudiar compatibilidad y mecanismo de desbloqueo/confirmación; implementar solo con seguridad y pruebas justificadas.

### Hito transversal obligatorio al terminar las siete issues (cualquier versión)

1. Instalar una versión anterior de AOUpdate en **otra ubicación del disco**; documentar ruta, versión inicial y método de instalación.
2. Verificar detección de la última versión publicada y actualización a ella, comprobando versión final y tratamiento de errores.
3. Comparar antes/después la configuración, iconos, preferencias y credenciales DPAPI **sin mostrar secretos**, teniendo en cuenta ámbito de usuario Windows y permisos de carpeta.
4. Reabrir AOUpdate tras actualizar; probar arranque, Git, integraciones pertinentes, ambos temas, diseñador, registros y pruebas automatizadas. No declarar el hito superado sin ejecución real en Windows.

**Normas por fase:** partir del último ZIP completo; no perder funcionalidades; README corto; `mejoras_issues.md` para detalle; CHANGELOG y memoria técnica al día; mantener diseñador y temas, iconos y ToolTips; cero errores, cero advertencias y suite completa verificada **antes** de hacer commit/push desde La Fragata. Entregar ZIP completo de cada fase.

## Validación más reciente — 2 de diciembre de 2026

- Issue #39, fase 2.2.1: compilación correcta y 1218/1218 pruebas superadas en Windows, sin advertencias notificadas. Validación real en `scorpio21/pruebas`: protección de v0.0.2, borrado de v0.0.1 y v0.0.3-beta, ausencia confirmada e historial legible con HTTP 204.
- Fase 2.1.5: 1206 pruebas correctas; navegación, temas, carga automática de repositorios e historial legible confirmados.
- Issue #39, fase 3: validación real de permisos mínimos en `scorpio21/pruebas`, el 2 de diciembre de 2026. Token fine-grained limitado a ese repositorio, Contents de solo lectura y Metadata obligatorio. Consultas de releases y tags correctas.
- Borrado del tag `prueba-seguridad` y de la prerelease `v0.0.4-seguridad`: ambos rechazados por GitHub con HTTP 403. La consulta posterior confirmó que los recursos permanecían intactos; el historial legible y la auditoría original registraron ambos rechazos. También se confirmó la protección del tag asociado a la prerelease.
- Finalizada la prueba, el usuario confirmó que retiró el token temporal de AOUpdate y lo revocó en GitHub. No se incluyen credenciales en esta documentación.
- Validación funcional prevista de #39 completada; pendiente commit/push y cierre formal de la issue en GitHub. La revisión global de #42 se mantiene separada. No se garantiza atomicidad entre la revalidación y el DELETE ni se extrapolan estas pruebas a todas las políticas de GitHub.

## Historial de mejoras y fases

- Issue #39, fase 2.2.1: borrado individual de tags remotos sin release asociada, inventarios completos y revalidación de nombre/SHA tras confirmación, auditoría de inicio y resultado y verificación independiente de ausencia. Nunca se borran releases ni tags locales. Se reutiliza el botón de borrado según el inventario y el historial existente. No hay atomicidad entre la revalidación y DELETE. Fase 2.1.5 validada con 1206 pruebas, navegación, temas, catálogo e historial legible. Doce casos nuevos previstos (1218); compilación y validación real pendientes en Windows.


- Issue #39, fase 2.1.5: el historial de releases y tags utiliza ReviewNavigation.Mostrar para ocultar el formulario anterior y restaurarlo al cerrar, conservando su estado. Sin cambios en consultas, auditoría, diseñador ni operaciones remotas. Fase 2.1.4 validada en Windows con 1206 pruebas correctas y visualización de dos operaciones históricas HTTP 204. Pendiente validar navegación, selector y nuevos informes en Windows.

- Issue #39, fase 2.1.4: carga automática del selector al abrir, autocompletado, combinación paginada de repositorios accesibles con las credenciales de mantenimiento y habitual (solo GET; sin cambiar el token de borrado), aviso de catálogo parcial y botón Historial con informes legibles nuevos y lectura de la auditoría histórica por huellas. Se mantiene la protección del tema durante consultas. Fase 2.1.3 validada con 1201 pruebas y borrados reales de v0.0.1 y v0.0.3-beta en scorpio21/pruebas, conservando los tres tags y v0.0.2 protegida. Cinco pruebas nuevas previstas (1206); pendiente de compilación y validación Windows. Los nombres de objetivos históricos no son recuperables de sus huellas.

- Issue #39, fase 2.1.3: se conserva el fondo de la lista durante consultas y se muestra el repositorio en una etiqueta temática de solo lectura mientras hay una operación activa; las acciones remotas permanecen bloqueadas. Sin cambios en el diseñador ni en la lógica de borrado. Base 2.1.2 validada: 1201 pruebas correctas, cero errores y advertencias. Validación visual y repetición de pruebas pendientes en Windows.

- Issue #39, fase 2.1.2: añadida la sugerencia «Borrar release» con IconoBtnEliminar. Fase 2.1.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas. Validación estática del catálogo completa; compilación y pruebas de esta corrección pendientes.
- Issue #39, fase 2.1.1: registrado btnBorrarRelease en el catálogo de iconos secundarios con IconoBtnEliminar. Fase 2.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas (fallo de catálogo). Pruebas completas y validación visual y remota pendientes tras esta corrección.

- Issue #39, fase 2.1: borrado individual de releases con inventario completo, protección de la última estable (incluida la designada por GitHub), releases inmutables, confirmación explícita, revalidación previa, auditoría local y comprobación posterior independiente. Nunca se envía DELETE de tags. Columnas ajustadas y ayuda emergente. Base validada en Windows: 1191 pruebas; diez nuevas previstas (1201). Compilación, pruebas y validación visual y remota pendientes. Tags, borrado masivo e historial visible quedan para fases posteriores.

Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Hipótesis pendiente de validar en Visual Studio; sin cambios en operaciones Git ni pruebas.

- Issue #39, fase 1.2: protección frente a MSB3577. Se excluyen de EmbeddedResource los .resx accidentales de Forms/FrmAOgodot/ (carpeta exclusivamente de clases parciales); se conserva Forms/FrmAOgodot.resx. Se incluyen y asocian cuatro recursos vacíos que Visual Studio había generado para formularios reales. Se amplía la memoria técnica y se añaden dos pruebas de regresión de estructura. La eliminación manual del recurso accidental fue validada en Windows con 1189 pruebas correctas; esta protección preventiva queda pendiente de compilación y prueba real (1191 previstas). Sin cambios en la lógica de releases/tags.

- Issue #39, fase 1.1: revisión de todos los Designer.cs de Forms; sustituido DockStyle.Fill por anclaje horizontal en 17 controles de altura fija dentro de TableLayoutPanel de nueve formularios afectados. Se mantienen los controles multilínea, listas, paneles, márgenes y lógica. Se añade diagnóstico SHA-256 generalizado. Base validada: 1189 pruebas; no se modifican pruebas ni lógica de releases/tags. Hipótesis pendiente de validar en Visual Studio, sin compilación local.

- Issue #39, fase 1: inventario de releases (estable, borrador, prerelease) y tags remotos de solo lectura, con selección de repositorio, paginación y cancelación. Reutiliza credencial de mantenimiento DPAPI y diagnóstico de permisos; sin operaciones DELETE. ToolTips, temas e iconos personalizables. Manual actualizado. Base validada: 1181 pruebas; ocho nuevas previstas (1189). Compilación y validación visual pendientes en Windows. Protección y borrado de releases/tags pendientes de fases posteriores.

- Issue #43, fase 1: mensaje de commit multilínea con Enter, normalización CRLF al pegar y LF al enviar a Git; Ctrl+Enter o Subir solicitan confirmación explícita (No por defecto). Se mantiene la selección de archivos y las referencias GitHub/Jira. Manual actualizado. Base validada: 1175 pruebas; seis casos nuevos (1181 previstos). Compilación, pegado, diseñador y commit real pendientes de validar en Windows. La cancelación de mantenimiento de #38 fue validada por el usuario.

- Fase 1.6.8: acceso directo de configuración mediante engranaje personalizable en la barra superior derecha; orden visual engranaje, selector de tema, separador y Ayuda. Se mantiene Apariencia y el atajo Ctrl+, así como el identificador de icono y el evento existentes. Se elimina el acceso duplicado de Herramientas, se añade ayuda emergente profesional para el engranaje y se actualiza el manual. Base validada: 1173 pruebas; dos pruebas nuevas acumuladas desde 1.6.7 (1175 previstas). Compilación y comportamiento visual pendientes en Windows; cancelación de mantenimiento pendiente.

- Fase 1.6.7: GitHub Actions pasa de Git a Herramientas; se conserva el evento y el identificador del menú. Manual actualizado. Historial persistente validado con 122 eliminaciones confirmadas; cancelación manual pendiente. Base: 1173 pruebas correctas; una prueba nueva prevista (1174). Validación de esta fase pendiente en Windows.

**Manual de usuario:** Ayuda → Manual abre la [guía rápida en español](docs/Manual.txt), integrada en el ejecutable y disponible sin conexión. Incluye las funciones actuales y las precauciones de mantenimiento de GitHub Actions. Ventana con texto de solo lectura, ambos temas, iconos personalizables y ayuda emergente. Base validada en Windows: 1170 pruebas correctas, sin errores ni advertencias; 3 pruebas nuevas previstas (1173). Compilación y revisión visual de esta incorporación pendientes.

Issue #38, fase 1.6.5: la verificación posterior de ejecuciones reintenta inventarios temporalmente incoherentes hasta cinco consultas de solo lectura, sin repetir DELETE ni modificar las protecciones previas. Los informes distinguen confirmación completa, pendientes e inventario no verificable. Se mantienen ProgressBar y ToolTips. Tres pruebas adicionales (1170 previstas); compilación y validación real pendientes en Windows. Historial persistente pendiente de comprobación manual.

Issue #38, fase 1.6.4: ayuda emergente reutilizable con ToolTip.OwnerDraw en las tres ventanas de GitHub Actions, icono actual del botón o alternativo, título en negrita, descripción ajustada, borde y colores claro/oscuro y alto contraste. Escalado según DPI; posición y ajuste a pantalla delegados a Windows, demora de 500 ms. Solo inicialización de ejecución; sin cambios en Designer.cs, resx, pruebas ni lógica de mantenimiento. Base confirmada: 1167 pruebas correctas, cero errores y advertencias. Validación visual, compilación y repetición de pruebas pendientes en Windows; borrado final y cancelación pendientes de validar.

Issue #38, fase 1.6.3: verificación posterior de ejecuciones aceptadas mediante inventario completo (hasta cinco lecturas separadas por dos segundos, sin repetir DELETE); informe distingue aceptadas, ausentes, pendientes y no procesadas. Historial local en Configuracion/historial-actions.txt, accesible desde Historial, con repositorio e identificadores pero sin tokens. ToolTips en las tres ventanas de Actions; quedan pendientes los demás formularios. Se mantienen detención ante fallo, retención y auditoría. Base validada: 1163 pruebas; cuatro nuevas previstas (1167). Borrado de logs: 30 aceptados y 35 ejecuciones conservadas; borrado de ejecuciones quedó en 10 de 35, causa exacta no confirmada sin informe anterior. Validación Windows pendiente.

Issue #38, fase 1.6.2.1: registradas las sugerencias de iconos Cerrar / cancelar y Confirmar borrado, reutilizando los recursos existentes. Base 1.6.2: compilación correcta, 1162/1163 pruebas superadas; repetir las 1163 tras la corrección. Sin cambios en la lógica de borrado.

Issue #38, fase 1.6.2: ambas acciones de borrado abarcan todo el repositorio sin selección de filas ni filtros de rama/workflow/estado; se mantiene antigüedad adicional, mínimo de cinco recientes y protección de activas. La vista previa del borrado integra confirmación explícita Borrar/Cancelar, sin segundo aviso; la simulación independiente sigue siendo de solo lectura. Se conservan progreso, auditoría, revalidación y detención ante fallo. Contadores R/W/E del seleccionado, cola de hasta cinco consultas de repositorios simultáneas, prioridad al seleccionado en la siguiente plaza libre, reutilización en memoria de contadores confirmados hasta recargar y respuestas W/E de un elemento usando total_count. Ante HTTP 401/403/429 se detiene la carga de contadores por prudencia; ? indica desconocido. Base 1.6.1 validada: 1158 pruebas, cero errores y advertencias, vista previa correcta. Cinco casos nuevos (1163 previstos); compilación, pruebas, velocidad, validación visual y borrado real pendientes en Windows.

Issue #38, fase 1.6.1: vista previa con saltos CRLF y formulario principal oculto temporalmente; progreso real por elemento para ejecuciones y logs, contadores de aceptadas/otras/pendientes, cancelación entre operaciones sin cancelar deliberadamente el DELETE en curso, resumen y actualización del listado manteniendo filtros. Se conservan la confirmación, auditoría y verificaciones de retención. Nuevo formulario editable con iconos personalizables. Simulación comprobada por el usuario: 35 ejecuciones, 30 elegibles, cinco protegidas. Se añaden tres pruebas de progreso y cancelación; compilación, 1158 pruebas previstas y validación visual y borrado real pendientes en Windows.

Issue #38, fase 1.5.7: siguiendo el precedente confirmado de la issue #34 (6438d06), se sustituye DockStyle.Fill por anclaje horizontal en 16 TextBox de una línea y ComboBox alojados en TableLayoutPanel de cinco formularios Jira. Se conservan los campos multilínea, los temas, los iconos y las pruebas. Se corrige la comparación SHA-256 por nombre de archivo. Hipótesis pendiente de validar en Visual Studio; no se confirma aún la causa de los demás formularios. Base de fase 1.5.5: 1155 pruebas correctas.

Issue #38, fase 1.5.6: normalización puntual de la distribución de FrmGestionJira según el diff de Visual Studio, recurso vacío asociado a FrmAdjuntosJira y diagnóstico SHA-256 de los formularios Jira antes/después de guardar. No cambia la lógica de ejecución ni la copia de fixtures de pruebas. No se confirma todavía la causa del asterisco recurrente. Compilación y diseñador pendientes de validar en Windows.

Issue #38, fase 1.5.5: protección de inicialización de ejecución en nueve formularios Jira/Bitbucket y del registro/aplicación de iconos personalizados mediante LicenseManager y Site.DesignMode. Se difiere la creación de almacenes de credenciales de Consulta Jira y Configuración Bitbucket hasta superar la protección. No se modifican Designer.cs, resx, proyectos, pruebas ni mantenimiento GitHub. Base comunicada: 1155 pruebas correctas. Hipótesis pendiente de validar en Visual Studio; compilación y pruebas no ejecutadas en el entorno de preparación.

Issue #38, fase 1.5.4 (diagnóstico del diseñador): las pruebas copian los recursos y fuentes de diseñador durante la compilación, en vez de enlazarlos en el árbol del proyecto de pruebas. Se preservan las rutas de fixtures y el código de las pruebas. No se modifica ningún recurso ni formulario. Hipótesis de conflicto de documentos compartidos en Visual Studio; pendiente de confirmar en Windows.

## Referencia técnica del README anterior

**Cliente gráfico de Git para Windows**, desarrollado en C# con .NET 10 y WinForms. Permite gestionar repositorios locales y remotos, revisar cambios y trabajar con GitHub, GitLab y Jira desde una misma aplicación.

Versión: **v1.0.9 (en desarrollo)** · [Descargas oficiales](https://github.com/scorpio21/AOUpdate/releases).

<p align="center"><img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

El botón de tema situado a la derecha de la barra de menús alterna entre claro y oscuro y conserva la preferencia. El menú Apariencia conserva el gestor de iconos y el editor de color, sin duplicar el cambio de tema.

## Funciones principales

- **Git:** estado, fetch, pull, commit y push con selección de archivos (incluidas selecciones masivas); ramas, tags, stash, historial, gráfica de commits en pestaña, diferencias y resolución de conflictos.
- **GitHub y GitLab:** gestión de repositorios (asistente numerado para publicar proyectos locales en GitHub, con selección de archivos, `.gitignore`, recuperación de la última carpeta, pasos completados, indicador de actividad e iconos propios), consulta y revisión de Pull Requests y Merge Requests; gestión de incidencias GitHub.
- **Jira Cloud:** búsqueda, creación y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** sintaxis C#, JSON y XML; PHP y JavaScript opcionales; complejidad, duplicados, filtros, CSV y corrección segura de espacios finales en C# y JSON con vista previa y respaldo.
- **Interfaz y seguridad:** temas claro y oscuro, gestor de iconos de menús, ventanas, botones principales y botones secundarios (57 iconos de acciones, importación y exportación múltiple de PNG e ICO con nombres originales, sugerencias para botones principales y secundarios y confirmación de guardado al cerrar), auditoría Git, cancelación de operaciones compatibles y almacenamiento opcional de tokens mediante Windows DPAPI.


En el catálogo de iconos, usa Ctrl o Mayús para seleccionar varios, o Todos/Ninguno. Importar conserva los nombres y permite renombrar u omitir coincidencias; Exportar conserva el nombre del catálogo y permite reemplazar, renombrar u omitir archivos existentes. La exportación PNG se obtiene del ICO almacenado, no del PNG original.

Mantenimiento GitHub (#42): en Configuración → Seguridad puedes introducir un token separado opcional, guardarlo cifrado con DPAPI, comprobarlo mediante una consulta de solo lectura o quitarlo localmente (no se revoca en GitHub). Los tres botones muestran de forma predeterminada los iconos de guardar, comprobar y eliminar y admiten personalización; al restaurar se recupera el icono predeterminado. Estas acciones guardan inmediatamente, de forma independiente del botón Guardar general. Si no hay token separado se podrá usar el habitual; si existe y no se puede leer, debe sustituirse o quitarse explícitamente. Comprobar sin repositorio solo valida la credencial. Introduce opcionalmente propietario/repositorio y pulsa Comprobar para consultar Actions, Releases y Tags mediante GET (una entrada por consulta). El informe diferencia lectura correcta y errores HTTP; los permisos de escritura permanecen sin verificar y no se realiza ningún borrado. Un GET correcto en un repositorio público no prueba permisos de escritura. Las operaciones destructivas de Actions se confirman y auditan desde su formulario; el diagnóstico de Seguridad sigue siendo de solo lectura. Fase 1.2.3: corrección del analizador xUnit en la prueba de iconos, sin cambios funcionales.

GitHub Actions (#38, fase 1.5.1): servicio interno de solo lectura para workflows y ejecuciones, páginas de hasta 100 entradas, filtros de estado, rama y workflow, fechas y conclusión. Desde Herramientas → GitHub — Actions se abre el formulario de mantenimiento: selecciona el repositorio en el catálogo automático (o escribe propietario/repositorio), pulsa Consultar y usa los controles de página y Filtrar. Utiliza la credencial de mantenimiento si existe; si no, el token habitual recordado. El filtro de antigüedad (Todas, 7, 30, 90, 180 o 365 días) se aplica solo a la página cargada, por fecha de creación UTC; las páginas vacías por filtro no impiden seguir paginando. Selecciona filas con Ctrl o Mayús y pulsa Vista previa de limpieza. La selección no se conserva al cambiar de página o filtro. La vista previa de solo lectura excluye ejecuciones no finalizadas, fechas desconocidas/futuras e identificadores inválidos; no acredita permisos de escritura y no ejecuta borrados. Distingue la eliminación de ejecuciones completas y la de sus logs. Los botones deshabilitados aparecen en gris en ambos temas. Borrar ejecuciones y Borrar logs son acciones separadas e irreversibles: muestran el lote exacto, exigen confirmación explícita, vuelven a consultar cada ejecución antes de borrar y registran inicio y resultado mediante la protección de #42. Se detienen ante rechazo, resultado incierto, fallo de auditoría o cancelación; las ejecuciones que ya no son elegibles se excluyen. El resumen indica resultados y elementos sin procesar. Pulsa Consultar para volver a habilitar las acciones. El token classic requiere repo para borrar logs y para borrar ejecuciones privadas; fine-grained requiere Actions Write. No se garantiza atomicidad entre consulta y borrado. Las búsquedas filtradas de GitHub pueden estar limitadas a 1000 resultados.

El catálogo consulta todos los repositorios accesibles al token mediante paginación; si el repositorio Git activo tiene origen github.com, lo preselecciona. Rojo = privado, verde = público; R = releases, W = workflows, E = ejecuciones, ? = contador no confirmado. Los contadores se cargan de forma cancelable y se reutilizan en la ventana; Cargar repositorios los actualiza. No se consulta el contenido de los logs para contarlos. La limpieza de logs y ejecuciones siempre abarca todo el repositorio e ignora los filtros de rama, workflow y estado para calcular la retención global y aplica la antigüedad configurada a las candidatas. Conserva como mínimo las cinco ejecuciones más recientes y todas las activas, incluso fuera de la página visible; se puede aumentar la cantidad. No es necesario seleccionar filas. Si hay 15 ejecuciones completadas y válidas y no hay filtros adicionales, las diez más antiguas serán elegibles; si hay cinco o menos no se borra ninguna. La vista previa se recalcula al pulsar un botón de borrado, permite Borrar o Cancelar, y el inventario se verifica otra vez después de confirmar. Antes de cada DELETE se verifica que aún existan al menos N ejecuciones más recientes. Un inventario incoherente bloquea el borrado. El borrado de logs no elimina las ejecuciones, por lo que su contador no disminuye. No hay garantía atómica ante cambios externos simultáneos.

Configuración utiliza un diseño piloto Fluent con Krypton Toolkit en los desplegables; requiere restaurar el paquete NuGet durante la compilación.

Bitbucket (en desarrollo): Configuración → Configurar Bitbucket permite guardar y eliminar las credenciales locales cifradas. Cloud utiliza correo Atlassian y token API; Server / Data Center utiliza URL HTTPS y token personal. Pulsa Comprobar para consultar la cuenta Cloud o la API de proyectos Server sin guardar credenciales ni modificar repositorios. En Server con acceso anónimo, una respuesta correcta no demuestra que el token sea válido. Menú Git → Bitbucket — Repositorios: consultar espacios/proyectos, filtrar, crear previa confirmación, copiar URL HTTPS y abrir en navegador. Para crear repositorios Cloud se requiere admin:repository:bitbucket además de los permisos de consulta; conserva el token de lectura si no necesitas crear. La clave Cloud introducida o seleccionada se recuerda por cuenta y espacio de trabajo en las preferencias locales, sin guardar tokens en ese archivo. Consulta de Pull Requests disponible desde el repositorio seleccionado (Cloud: 50 por página y navegación que oculta la ventana anterior hasta cerrar); Cloud permite crear PR entre ramas del mismo repositorio (selectores de ramas Cloud paginados), fusionar y rechazar con confirmación y sin solicitar borrar la rama de origen. Requiere read:pullrequest:bitbucket y write:pullrequest:bitbucket, además de permisos del repositorio. Si falla una operación, se conserva la lista y selección y se exige consultar antes de repetir; los errores habituales se explican en español y las acciones sobre PR cerradas se deshabilitan. Los botones deshabilitados de Pull Requests tienen un fondo gris diferenciado en ambos temas. El destino predeterminado es main si existe y se conservan las selecciones válidas. Una respuesta HTTP 2xx indica aceptación de la solicitud, no confirma por sí sola el estado final; la consulta posterior actualiza la lista. Si no se confirma la operación o falla la actualización, consulta antes de repetirla. Server/Data Center incorpora consulta paginada de ramas y creación de PR en el mismo repositorio, fusión y rechazo mediante la versión de PR consultada; si falta la versión se bloquean estas dos acciones. Los conflictos HTTP 409 requieren actualizar el estado. No se reintentan escrituras automáticamente. Requiere token personal con permisos de repositorio adecuados; validación contra servidor real no realizada. Bitbucket Cloud se ha validado con operaciones reales de Pull Requests; la fase 4.3.1 superó 1044 pruebas automatizadas en Windows .NET 10 sin errores ni advertencias. La compatibilidad real de Server/Data Center no está confirmada.

Si se selecciona un repositorio local cuya carpeta ya no existe en una unidad accesible, AOUpdate retira su registro de la lista sin borrar archivos. Para otras rutas no disponibles solicita confirmación.

## Instalación y uso

1. Instala [Git para Windows](https://git-scm.com/download/win) y asegúrate de que esté disponible en PATH.
2. Descarga el instalador o la versión portable desde [GitHub Releases](https://github.com/scorpio21/AOUpdate/releases).
3. Abre AOUpdate y selecciona un repositorio local. Configura las credenciales únicamente para los servicios que utilices.

Requisitos: Windows 10/11 x64. Las distribuciones autónomas incluyen .NET 10. PHP y Node.js solo son necesarios para sus linters opcionales. Las integraciones remotas requieren credenciales y permisos adecuados.

### Configuración portable

Al iniciar, AOUpdate crea `Configuracion` junto a `AOUpdate.exe` (en depuración, bajo `bin/Debug/net10.0-windows`). Migra una sola vez los datos conocidos de `%LOCALAPPDATA%/AOUpdate` y los dos JSON históricos, sin sobrescribir datos portables ni borrar el origen. Incluye credenciales cifradas, preferencias, repositorios, temas, iconos, plugins, caché y auditoría. El marcador `.migracion-v1` evita recuperar datos eliminados posteriormente. Si no puede crear la carpeta junto al ejecutable (por ejemplo, Program Files), avisa y mantiene AppData; si una carpeta portable existente no admite escritura o falla la migración, detiene el arranque. No ejecutar como administrador para evitar estas restricciones. Copia la carpeta con el ejecutable al actualizar una distribución portable; no la publiques ni la subas a Git. DPAPI conserva el ámbito del usuario Windows: en otro equipo o usuario puede ser necesario volver a introducir credenciales. Los archivos que referencian rutas externas pueden requerir ajustar esas rutas al mover el programa. No borres la copia antigua hasta verificar la migración; contiene datos privados históricos.

### Mantenimiento GitHub (issue #42)

Fase 1.4: base reutilizable `GitHubMaintenanceGuard` para presentar repositorio, operación, objetivo y consecuencia antes de confirmar. Registra inicio y resultado en `Configuracion/auditoria-mantenimiento.jsonl` (o directorio efectivo de configuración), con huellas de repositorio y objetivo, sin guardar tokens, URLs, cuerpos HTTP ni excepciones. Si no se puede registrar el inicio, bloquea la acción; si falla el registro final, devuelve esa limitación. Un resultado aceptado HTTP no equivale a estado remoto verificado. Las futuras pantallas deben integrar esta base y las protecciones específicas de cada tipo de recurso. No se incluyen endpoints de escritura ni botones de borrado en esta fase. Las pruebas emplean ejecutores simulados.

Fase 1.1: base de permisos mínimos para tokens fine-grained: Actions Read para consultar, Actions Write para borrar ejecuciones o logs; Contents Read para consultar releases y tags, Contents Write para eliminarlos. GitHub determina el acceso efectivo según repositorio, políticas y permisos. HTTP 403 no prueba caducidad; HTTP 404 puede ocultar recursos privados. No se habilitan todavía operaciones destructivas ni credencial separada. La base de diagnóstico usa solo el estado HTTP y la revisión de PR oculta el token conocido antes de truncar el mensaje.

## Desarrollo

Requiere Visual Studio 2026 (18.0 o superior) con desarrollo de escritorio .NET y SDK .NET 10.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet restore
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj
```

Los formularios se editan desde el diseñador WinForms. Los workflows `build-and-test` y `build-and-release` son manuales.

## Documentación y soporte

- [Historial de versiones](CHANGELOG.md)
- [Guía detallada de v1.0.5 (archivo histórico)](docs/historico/README-v1.0.5.md)
- [Incidencias y sugerencias](https://github.com/scorpio21/AOUpdate/issues)

### Iconos personalizados
En Apariencia > Gestor de iconos, pulsa **Importar icono**, selecciona un PNG o ICO (hasta 8 MB), elige una ubicación, pulsa **Cambiar icono** y **Aplicar**. Se utiliza automáticamente el nombre original sin extensión como nombre del catálogo; no hay diálogo adicional de guardado. Los PNG se convierten a ICO multirresolución; las copias se guardan en `%LOCALAPPDATA%/AOUpdate/iconos-importados`, sin depender del archivo original. Restaurar un icono elimina su asignación, no la copia importada.

Configuración: navegación por secciones; Bitbucket se encuentra en Integraciones. Las credenciales se guardan de forma independiente, con comprobación de conexión disponible.

Bitbucket Cloud: para listar proyectos se requiere `read:project:bitbucket`; alternativamente introduce la clave del proyecto manualmente. La creación requiere `admin:repository:bitbucket`.

### Diagnóstico del diseñador WinForms

La fase 1.5.3 explicita las asociaciones de formularios, Designer.cs y recursos .resx existentes y clasifica los parciales de FrmAOgodot como código. No distribuye AOUpdate.csproj.user. Si el diseñador devuelve HRESULT E_FAIL al cargar recursos, cerrar Visual Studio, renombrar el archivo AOUpdate.csproj.user local (si existe), limpiar .vs y probar desde una copia local en C: sin copiar Configuracion. No se ha confirmado la causa del error COM ni la apertura del diseñador en Windows.
