## v1.0.10 - En desarrollo

## Issue #41 — Fase 2.1: servicio de etiquetas (4 de diciembre de 2026)

- #42: fase 1.6 validada por el usuario con 1237 pruebas correctas, cero errores y advertencias; commit/push y cierre comunicados por el usuario.
- Nuevo servicio GitHubRepositoryLabels: consulta paginada, creación mediante POST, validación de nombre/color/descripción y diagnóstico seguro; credencial explícita, sin recurrir a otro token. Ocho casos de prueba nuevos (1245 previstos). Sin cambios en formularios ni diseñador. Pendiente compilar y validar en Windows.
- Próximas fases: formulario, edición y eliminación con confirmación, integración con issues, catálogo de repositorios y presencia de Actions, validación funcional. Para escritura de etiquetas usar token autorizado (Issues: lectura/escritura, o permiso compatible de Pull requests); el token separado de mantenimiento no se amplía automáticamente.
- Las cuatro pruebas finales de instalación y actualización automática siguen pendientes tras las siete issues.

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


- Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

- Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Issue #42, fase 1.2: filtrado del token activo y patrones conocidos en errores e informes de mantenimiento; requisitos orientativos de lectura y escritura por área. Fase 1.1 validada en Windows con 1221 pruebas y commit/push confirmado. Cuatro casos nuevos (1225 previstos), pendientes de ejecutar en Windows. Sin cambios en Designer ni operaciones de borrado.

- Issue #42, fase 1.1: selección de credencial de mantenimiento sin alternativa silenciosa ante errores de lectura/DPAPI; resolución diferida de la habitual. Tres pruebas nuevas (1221 previstas); base Fase 0 validada con 1218. Compilación y pruebas de esta fase pendientes en Windows. Sin cambios en el diseñador ni borrados.

- Fase 0: apertura de versión y revisión inicial de seguridad #42. Sin cambios en los mecanismos de autorización, borrado o auditoría. Hoja de ruta y pruebas finales en `mejoras_issues.md`; versión de ensamblado, instalador y User-Agent actualizados. Pendiente compilar y ejecutar pruebas en Windows antes del commit/push.

## v1.0.9 - Finalizada

- Validación final del mantenimiento de releases y tags: consultas con credencial de solo lectura correctas, borrados rechazados con HTTP 403, recursos conservados y auditoría verificada en un repositorio de pruebas. 1218 pruebas automatizadas correctas en la última ejecución de Windows. Detalles en `mejoras_issues.md`.

- Documentación: README simplificado y registro técnico trasladado a `mejoras_issues.md`. Sin cambios de código ni de pruebas.

- Issue #39, fase 2.2.1: borrado individual de tags remotos sin release asociada, inventarios completos y revalidación de nombre/SHA tras confirmación, auditoría de inicio y resultado y verificación independiente de ausencia. Nunca se borran releases ni tags locales. Se reutiliza el botón de borrado según el inventario y el historial existente. No hay atomicidad entre la revalidación y DELETE. Fase 2.1.5 validada con 1206 pruebas, navegación, temas, catálogo e historial legible. Doce casos nuevos previstos (1218); compilación y validación real pendientes en Windows.


- Issue #39, fase 2.1.5: el historial de releases y tags utiliza ReviewNavigation.Mostrar para ocultar el formulario anterior y restaurarlo al cerrar, conservando su estado. Sin cambios en consultas, auditoría, diseñador ni operaciones remotas. Fase 2.1.4 validada en Windows con 1206 pruebas correctas y visualización de dos operaciones históricas HTTP 204. Pendiente validar navegación, selector y nuevos informes en Windows.

- Issue #39, fase 2.1.4: carga automática del selector al abrir, autocompletado, combinación paginada de repositorios accesibles con las credenciales de mantenimiento y habitual (solo GET; sin cambiar el token de borrado), aviso de catálogo parcial y botón Historial con informes legibles nuevos y lectura de la auditoría histórica por huellas. Se mantiene la protección del tema durante consultas. Fase 2.1.3 validada con 1201 pruebas y borrados reales de v0.0.1 y v0.0.3-beta en scorpio21/pruebas, conservando los tres tags y v0.0.2 protegida. Cinco pruebas nuevas previstas (1206); pendiente de compilación y validación Windows. Los nombres de objetivos históricos no son recuperables de sus huellas.

- Issue #39, fase 2.1.3: se conserva el fondo de la lista durante consultas y se muestra el repositorio en una etiqueta temática de solo lectura mientras hay una operación activa; las acciones remotas permanecen bloqueadas. Sin cambios en el diseñador ni en la lógica de borrado. Base 2.1.2 validada: 1201 pruebas correctas, cero errores y advertencias. Validación visual y repetición de pruebas pendientes en Windows.

- Issue #39, fase 2.1.2: añadida la sugerencia «Borrar release» con IconoBtnEliminar. Fase 2.1.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas. Validación estática del catálogo completa; compilación y pruebas de esta corrección pendientes.
- Issue #39, fase 2.1.1: registrado btnBorrarRelease en el catálogo de iconos secundarios con IconoBtnEliminar. Fase 2.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas (fallo de catálogo). Pruebas completas y validación visual y remota pendientes tras esta corrección.

- Issue #39, fase 2.1: borrado individual de releases con inventario completo, protección de la última estable (incluida la designada por GitHub), releases inmutables, confirmación explícita, revalidación previa, auditoría local y comprobación posterior independiente. Nunca se envía DELETE de tags. Columnas ajustadas y ayuda emergente. Base validada en Windows: 1191 pruebas; diez nuevas previstas (1201). Compilación, pruebas y validación visual y remota pendientes. Tags, borrado masivo e historial visible quedan para fases posteriores.

- Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Hipótesis pendiente de validar en Visual Studio; sin cambios en operaciones Git ni pruebas.

- Issue #39, fase 1.2: protección frente a MSB3577. Se excluyen de EmbeddedResource los .resx accidentales de Forms/FrmAOgodot/ (carpeta exclusivamente de clases parciales); se conserva Forms/FrmAOgodot.resx. Se incluyen y asocian cuatro recursos vacíos que Visual Studio había generado para formularios reales. Se amplía la memoria técnica y se añaden dos pruebas de regresión de estructura. La eliminación manual del recurso accidental fue validada en Windows con 1189 pruebas correctas; esta protección preventiva queda pendiente de compilación y prueba real (1191 previstas). Sin cambios en la lógica de releases/tags.

- Issue #39, fase 1.1: revisión de todos los Designer.cs de Forms; sustituido DockStyle.Fill por anclaje horizontal en 17 controles de altura fija dentro de TableLayoutPanel de nueve formularios afectados. Se mantienen los controles multilínea, listas, paneles, márgenes y lógica. Se añade diagnóstico SHA-256 generalizado. Base validada: 1189 pruebas; no se modifican pruebas ni lógica de releases/tags. Hipótesis pendiente de validar en Visual Studio, sin compilación local.

- Issue #39, fase 1: inventario de releases (estable, borrador, prerelease) y tags remotos de solo lectura, con selección de repositorio, paginación y cancelación. Reutiliza credencial de mantenimiento DPAPI y diagnóstico de permisos; sin operaciones DELETE. ToolTips, temas e iconos personalizables. Manual actualizado. Base validada: 1181 pruebas; ocho nuevas previstas (1189). Compilación y validación visual pendientes en Windows. Protección y borrado de releases/tags pendientes de fases posteriores.

- Issue #43, fase 1: mensaje de commit multilínea con Enter, normalización CRLF al pegar y LF al enviar a Git; Ctrl+Enter o Subir solicitan confirmación explícita (No por defecto). Se mantiene la selección de archivos y las referencias GitHub/Jira. Manual actualizado. Base validada: 1175 pruebas; seis casos nuevos (1181 previstos). Compilación, pegado, diseñador y commit real pendientes de validar en Windows. La cancelación de mantenimiento de #38 fue validada por el usuario.

- Fase 1.6.8: acceso directo de configuración mediante engranaje personalizable en la barra superior derecha; orden visual engranaje, selector de tema, separador y Ayuda. Se mantiene Apariencia y el atajo Ctrl+, así como el identificador de icono y el evento existentes. Se elimina el acceso duplicado de Herramientas, se añade ayuda emergente profesional para el engranaje y se actualiza el manual. Base validada: 1173 pruebas; dos pruebas nuevas acumuladas desde 1.6.7 (1175 previstas). Compilación y comportamiento visual pendientes en Windows; cancelación de mantenimiento pendiente.

- Fase 1.6.7: GitHub Actions pasa de Git a Herramientas; se conserva el evento y el identificador del menú. Manual actualizado. Historial persistente validado con 122 eliminaciones confirmadas; cancelación manual pendiente. Base: 1173 pruebas correctas; una prueba nueva prevista (1174). Validación de esta fase pendiente en Windows.

- Fase 1.6.6: nuevo menú Ayuda → Manual y guía rápida de diez secciones en español, integrada como recurso del ejecutable para uso sin conexión. Formulario editable desde el diseñador, texto de solo lectura, títulos destacados, temas claro/oscuro, iconos personalizables y ToolTip de cierre. Tres pruebas adicionales (1173 previstas). Base 1.6.5 validada: 1170 pruebas correctas, cero errores y advertencias, borrado real de 122 ejecuciones en un repositorio de 127, conservando las cinco recientes; historial persistente y cancelación aún pendientes de validación manual. No se modifica la lógica de mantenimiento.

- Issue #38, fase 1.6.5: la verificación posterior de ejecuciones reintenta inventarios temporalmente incoherentes hasta cinco consultas de solo lectura, sin repetir DELETE ni modificar las protecciones previas. Los informes distinguen confirmación completa, pendientes e inventario no verificable. Se mantienen ProgressBar y ToolTips. Tres pruebas adicionales (1170 previstas); compilación y validación real pendientes en Windows. Historial persistente pendiente de comprobación manual.

- Issue #38, fase 1.6.4: ayuda emergente reutilizable con ToolTip.OwnerDraw en las tres ventanas de GitHub Actions, icono actual del botón o alternativo, título en negrita, descripción ajustada, borde y colores claro/oscuro y alto contraste. Escalado según DPI; posición y ajuste a pantalla delegados a Windows, demora de 500 ms. Solo inicialización de ejecución; sin cambios en Designer.cs, resx, pruebas ni lógica de mantenimiento. Base confirmada: 1167 pruebas correctas, cero errores y advertencias. Validación visual, compilación y repetición de pruebas pendientes en Windows; borrado final y cancelación pendientes de validar.

- Issue #38, fase 1.6.3: verificación posterior de ejecuciones aceptadas mediante inventario completo (hasta cinco lecturas separadas por dos segundos, sin repetir DELETE); informe distingue aceptadas, ausentes, pendientes y no procesadas. Historial local en Configuracion/historial-actions.txt, accesible desde Historial, con repositorio e identificadores pero sin tokens. ToolTips en las tres ventanas de Actions; quedan pendientes los demás formularios. Se mantienen detención ante fallo, retención y auditoría. Base validada: 1163 pruebas; cuatro nuevas previstas (1167). Borrado de logs: 30 aceptados y 35 ejecuciones conservadas; borrado de ejecuciones quedó en 10 de 35, causa exacta no confirmada sin informe anterior. Validación Windows pendiente.

- Issue #38, fase 1.6.2.1: registradas las sugerencias de iconos Cerrar / cancelar y Confirmar borrado, reutilizando los recursos existentes. Base 1.6.2: compilación correcta, 1162/1163 pruebas superadas; repetir las 1163 tras la corrección. Sin cambios en la lógica de borrado.

- Issue #38, fase 1.6.2: ambas acciones de borrado abarcan todo el repositorio sin selección de filas ni filtros de rama/workflow/estado; se mantiene antigüedad adicional, mínimo de cinco recientes y protección de activas. La vista previa del borrado integra confirmación explícita Borrar/Cancelar, sin segundo aviso; la simulación independiente sigue siendo de solo lectura. Se conservan progreso, auditoría, revalidación y detención ante fallo. Contadores R/W/E del seleccionado, cola de hasta cinco consultas de repositorios simultáneas, prioridad al seleccionado en la siguiente plaza libre, reutilización en memoria de contadores confirmados hasta recargar y respuestas W/E de un elemento usando total_count. Ante HTTP 401/403/429 se detiene la carga de contadores por prudencia; ? indica desconocido. Base 1.6.1 validada: 1158 pruebas, cero errores y advertencias, vista previa correcta. Cinco casos nuevos (1163 previstos); compilación, pruebas, velocidad, validación visual y borrado real pendientes en Windows.

- Issue #38, fase 1.6.1: vista previa con saltos CRLF y formulario principal oculto temporalmente; progreso real por elemento para ejecuciones y logs, contadores de aceptadas/otras/pendientes, cancelación entre operaciones sin cancelar deliberadamente el DELETE en curso, resumen y actualización del listado manteniendo filtros. Se conservan la confirmación, auditoría y verificaciones de retención. Nuevo formulario editable con iconos personalizables. Simulación comprobada por el usuario: 35 ejecuciones, 30 elegibles, cinco protegidas. Se añaden tres pruebas de progreso y cancelación; compilación, 1158 pruebas previstas y validación visual y borrado real pendientes en Windows.

- Issue #38, fase 1.5.7: siguiendo el precedente confirmado de la issue #34 (6438d06), se sustituye DockStyle.Fill por anclaje horizontal en 16 TextBox de una línea y ComboBox alojados en TableLayoutPanel de cinco formularios Jira. Se conservan los campos multilínea, los temas, los iconos y las pruebas. Se corrige la comparación SHA-256 por nombre de archivo. Hipótesis pendiente de validar en Visual Studio; no se confirma aún la causa de los demás formularios. Base de fase 1.5.5: 1155 pruebas correctas.

- Issue #38, fase 1.5.6: normalización puntual de la distribución de FrmGestionJira según el diff de Visual Studio, recurso vacío asociado a FrmAdjuntosJira y diagnóstico SHA-256 de los formularios Jira antes/después de guardar. No cambia la lógica de ejecución ni la copia de fixtures de pruebas. No se confirma todavía la causa del asterisco recurrente. Compilación y diseñador pendientes de validar en Windows.

- Issue #38, fase 1.5.5: protección de inicialización de ejecución en nueve formularios Jira/Bitbucket y del registro/aplicación de iconos personalizados mediante LicenseManager y Site.DesignMode. Se difiere la creación de almacenes de credenciales de Consulta Jira y Configuración Bitbucket hasta superar la protección. No se modifican Designer.cs, resx, proyectos, pruebas ni mantenimiento GitHub. Base comunicada: 1155 pruebas correctas. Hipótesis pendiente de validar en Visual Studio; compilación y pruebas no ejecutadas en el entorno de preparación.

- Issue #38, fase 1.5.4 (diagnóstico del diseñador): las pruebas copian los recursos y fuentes de diseñador durante la compilación, en vez de enlazarlos en el árbol del proyecto de pruebas. Se preservan las rutas de fixtures y el código de las pruebas. No se modifica ningún recurso ni formulario. Hipótesis de conflicto de documentos compartidos en Visual Studio; pendiente de confirmar en Windows.

- Issue #38, fase 1.5.3: eliminado el cambio de tema duplicado del menú Apariencia; se conserva el botón rápido. Asociaciones explícitas de formularios, diseñadores y recursos existentes en el proyecto; parciales de FrmAOgodot clasificados como código. No se distribuye el archivo local .csproj.user. Diagnóstico de HRESULT E_FAIL pendiente de validar en Visual Studio. Compilación y 1155 pruebas pendientes de repetir. No se modifica la lógica de mantenimiento.

- Issue #38, fase 1.5.2: acceso directo de tema en la barra superior, indicador exclusivo del tema activo y ajuste de listas de lectura y casillas deshabilitadas en Actions. Constructores sin argumentos para ventana principal y auditoría; protección de inicialización de ejecución en diseñador de estas ventanas, Crear Jira y Repositorios Bitbucket. Base validada: 1155 pruebas, sin errores ni advertencias; nueva compilación y apertura del diseñador pendientes en Windows. No se ha modificado la retención ni el borrado.

- Issue #38, fase 1.5.1: corregida la declaracion de serializacion del disenador WinForms (WFO1000) en RepositorioInicial, propiedad de uso en tiempo de ejecucion. 1155 pruebas de fase 1.5 superadas en Windows; compilacion de la aplicacion pendiente de revalidar. Sin cambios en borrados ni retencion.


- Issue #38, fase 1.5 (adelanto #41): selector de repositorios paginado con token existente, autocompletado, selección del origen GitHub activo, colores rojo/verde para privados/públicos y leyenda de releases, workflows y ejecuciones. Contadores en segundo plano, cancelables; desconocidos si no se confirman. Limpieza automática con retención mínima de cinco ejecuciones recientes (configurable al alza), protección de activas, inventario completo sin filtros remotos, antigüedad adicional, vista previa, confirmación y revalidación antes de cada DELETE; selección manual también protegida. Los logs se eliminan por separado y no reducen el número de ejecuciones. Fase 1.4 validada con 1141 pruebas sin errores ni advertencias; 14 casos adicionales (1155 previstos). Pendiente compilación y validación visual y remota en Windows. No se realizaron borrados reales durante el desarrollo. La API no ofrece atomicidad entre comprobaciones y borrado.

- Issue #38, fase 1.4: borrado explícito de ejecuciones y logs por separado, vista previa del lote, confirmación obligatoria, revalidación GET individual de estado y antigüedad, auditoría #42, cancelación, resultados parciales y nueva consulta obligatoria. Once casos adicionales (1141 previstos); fase 1.3 validada con 1130 pruebas sin errores ni advertencias. Pendiente compilación y validación visual. Sin borrados reales durante el desarrollo.

- Issue #38, fase 1.3: selección múltiple por página, filtro local por antigüedad de creación UTC, contadores de filas visibles y total API, vista previa de limpieza sin escritura (solo finalizadas y fechas válidas), botones deshabilitados en gris y nuevos destinos de iconos. Diez casos adicionales (1130 previstos). Fase 1.2 validada con 1120 pruebas sin errores ni advertencias, ambos temas y filtro por workflow; filtros de rama y estado pendientes de comprobación real. Compilación y validación de fase 1.3 pendientes.

- Issue #38, fase 1.2: formulario de solo lectura accesible desde Git → GitHub — Actions, listas de workflows y ejecuciones con paginación independiente, filtros por workflow seleccionado, rama y estado, cancelación y credencial de mantenimiento opcional. Temas y catálogo de iconos integrados. Ocho casos adicionales de iconos (1120 previstos). Fase 1.1 validada en Windows con 1112 pruebas, cero errores y advertencias. Pendiente compilación y validación visual. Sin operaciones destructivas.

- Issue #38, fase 1.1: servicio de lectura de workflows y ejecuciones de GitHub Actions, paginación explícita por cabecera Link, filtros de workflow, estado y rama, fechas y conclusión, cancelación y diagnóstico sin cuerpos de error. Cinco pruebas simuladas nuevas (1112 previstas); base #42 fase 1.4 validada en Windows con 1107 pruebas, cero errores y advertencias. Sin interfaz todavía ni operaciones de escritura. Las búsquedas filtradas de GitHub pueden estar limitadas a 1000 resultados.

- Issue #42, fase 1.4: infraestructura de vista previa, confirmación obligatoria y auditoría de mantenimiento en `auditoria-mantenimiento.jsonl`. Se exige registrar el inicio antes de ejecutar; no hay reintentos automáticos y los resultados inciertos se distinguen de los rechazos. Identificadores de repositorio y objetivo registrados como huellas SHA-256, sin cuerpos ni excepciones libres. Sin endpoints de borrado ni integración visual todavía. 16 casos nuevos (1107 previstos); fase 1.3 validada por el usuario con 1091 pruebas, sin errores ni advertencias y lectura real de Actions, Releases y Tags. Pendiente compilación de fase 1.4.

- Issue #42, fase 1.3: diagnóstico opcional por propietario/repositorio desde Seguridad, consultas GET de Actions, Releases y Tags, sin redirecciones ni escrituras, errores HTTP sin cuerpo y permisos de escritura expresamente no verificados. Ocho casos nuevos (1091 previstos). Base 1.2.3 validada: 1083 pruebas, cero errores y advertencias. Pendiente compilación y comprobación real de fase 1.3.

- Issue #42, fase 1.2.3: corregida la advertencia xUnit2031 usando Assert.Single con predicado directo, sin cambiar las comprobaciones ni el número de pruebas. Fase 1.2.2: 1083 pruebas superadas, cero errores y una advertencia; token guardado, aceptado y persistente, iconos visibles en modo oscuro. Pendiente validar compilación sin advertencias y modo claro.

- Issue #42, fase 1.2.2: los tres botones de mantenimiento muestran sus iconos predeterminados sin preferencias guardadas; se mantienen las personalizaciones y se recupera el icono predeterminado al restaurar o si el recurso personalizado no está disponible. Base validada en Windows: 1080 pruebas, cero errores y advertencias. Tres casos adicionales (1083 previstos); pendiente compilación y comprobación visual.

- Issue #42, fase 1.2.1: sugerencias de iconos para guardar, comprobar y quitar el token de mantenimiento, reutilizando recursos existentes. Fase 1.2 compilada sin advertencias; 1076/1077 pruebas superadas antes de la corrección. Tres casos específicos añadidos (1080 previstos); pendiente repetir pruebas en Windows.

- Issue #42, fase 1.2: credencial opcional de mantenimiento GitHub en Configuración → Seguridad, cifrada con DPAPI en `github_maintenance.dat`; guardar y quitar localmente con acciones independientes, comprobar mediante GET /user sin escritura. La aceptación de la credencial no acredita permisos de repositorio. Si falta el token separado se permite usar el habitual; si existe pero no se puede descifrar, no se recurre al habitual. Diez casos nuevos (1077 previstos); compilación y revisión visual pendientes. Sin operaciones destructivas habilitadas.

- Issue #42, fase 1.1: base de permisos mínimos para mantenimiento GitHub y clasificación de errores HTTP sin cuerpo ni credenciales. Corrección de ocultación del token antes del truncado en ReviewHttpError. 16 casos nuevos (1067 superados en Windows sin errores ni advertencias). Sin operaciones destructivas habilitadas ni cambios de almacenamiento de tokens.

## v1.0.8 - En desarrollo

- Configuración portable: rutas centralizadas en `Configuracion` junto al ejecutable, migración única sin sobrescritura desde AppData y JSON histórico, preservación de DPAPI, protección de datos en Git y exclusión del instalador. Aviso y alternativa AppData si no puede crearse la carpeta; fallo explícito ante errores de migración. Siete nuevas pruebas (1051 acumuladas), compilación y validación portable confirmadas en Windows por el usuario.

- Cierre documental de la issue #23: compilación Windows .NET 10 sin errores ni advertencias; 1044 pruebas correctas, ninguna omitida. Bitbucket Cloud validado con operaciones reales de creación, fusión, rechazo, filtros y conflicto; Server/Data Center implementado y cubierto por pruebas automatizadas, sin validación contra un servidor real. No se ha instalado un servidor para esta validación. La compatibilidad real Server/Data Center queda sin confirmar.

- Issue #23, fase 4.3.1: operaciones PR Server/Data Center (creación, fusión y rechazo), consulta paginada de ramas y control de versión de PR para escrituras. HTTP 409 con diagnóstico y sin reintentos. Base Cloud 4.2.4 validada: 1037 pruebas. Ocho casos sustituyen un caso obsoleto de solo lectura (1044 superadas en Windows, sin errores ni advertencias). Validación contra servidor real no realizada.

- Issue #23, fase 4.2.4: destino main por defecto si existe, conservando elecciones válidas; las escrituras PR Cloud reconocen respuestas HTTP 2xx sin depender del cuerpo y distinguen aceptación de actualización fallida; mensajes de cancelación y conexión sin reintento automático. Base 4.2.3 validada en Windows: 1026 pruebas y ambos temas. Once casos nuevos (1037 previstos); pendiente compilación y validación real.

- Issue #23, fase 4.2.3: contraste visual de botones deshabilitados en Pull Requests Bitbucket para ambos temas, restaurando sus colores originales al habilitarse y respetando alto contraste. Base validada: 1026 pruebas; comprobación visual y compilación pendientes.

- Issue #23, fase 4.2.2: selectores de ramas Cloud paginados, conservación de lista y selección tras errores, bloqueo de escritura hasta actualizar el estado, mensajes habituales en español y acciones de fusión/rechazo solo sobre PR abiertas. Base validada en Windows y Bitbucket Cloud: 1017 pruebas y operaciones reales de creación, fusión y rechazo. Nueve casos nuevos (1026 previstas); pendiente compilación y revisión visual Windows.

- Issue #23, fase 4.2.1: creación de Pull Requests Cloud entre ramas del mismo repositorio, fusión y rechazo con confirmación, actualización de filtros y botones personalizables. No solicita borrar la rama origen. Server/Data Center conserva lectura. Base validada: 1011 pruebas; seis casos nuevos (1017 previstas). Compilación y API real pendientes.

- Corrección adicional: al seleccionar un repositorio local cuya carpeta ha desaparecido de una unidad accesible, se retira su registro y pestaña, se guarda la configuración y se conserva el resto de repositorios. Para rutas no disponibles o sin .git se ofrece retirada manual. Tres pruebas nuevas previstas (1011 acumuladas); pendiente validación Windows.

- Issue #23, fase 4.1.3: persistencia local de la clave del proyecto Cloud por cuenta y espacio de trabajo, incluso sin permiso de listado de proyectos. Guardado al consultar, cambiar de espacio, crear, abrir Pull Requests o cerrar; recuperación por clave o texto manual. Base comunicada: 1003 pruebas correctas; cinco nuevas previstas (1008). Pendiente compilación y validación Windows.

- Issue #23, fase 4.1.2: corregida la consulta Cloud de Pull Requests (pagelen=50 en lugar de 100), manteniendo la paginación y los límites de los demás endpoints. Navegación con ReviewNavigation: oculta Repositorios mientras se consulta PR y lo restaura al cerrar. Base validada: 1000 pruebas; tres casos de regresión nuevos (1003 previstas). Pendiente validación Windows y API real.

- Issue #23, fase 4.1.1: corregida la sugerencia de icono del botón Pull Requests con IconoBtnResumen. Compilación de fase 4.1 correcta en Windows; 999 de 1000 pruebas superadas antes de esta corrección. Pendiente repetir las 1000 pruebas y validar la consulta real.

- Issue #23, fase 4.1: consulta de Pull Requests Cloud y Server/Data Center desde el repositorio seleccionado, filtros por estado, ramas, autor y descripción, paginación y cancelación. Nuevo formulario editable y personalizable. Base validada en Windows: 992 pruebas; ocho nuevas previstas (1000). Pendiente compilación y prueba real. Creación y acciones de escritura pendientes.

- Issue #23, fase 3.2: selector de proyectos Cloud con clave editable, envío explícito del proyecto al crear repositorios, diagnóstico JSON de errores sin token y tres pruebas nuevas (992 previstas). Validada en Windows: 992 pruebas y creación privada Cloud correcta.

- Issue #23, fase 3.1: migración de la consulta Cloud a GET /2.0/user/workspaces tras la retirada de /2.0/workspaces. Lectura del objeto workspace anidado, nombre alternativo mediante slug y pruebas de paginación ajustadas al contrato actual. Diagnóstico HTTP con método y ruta sin credenciales. Base: 989 pruebas correctas; pendiente validación real de la corrección.

- Issue #23, fase 3: gestión de repositorios Bitbucket desde menú Git, espacios Cloud y proyectos Server paginados, filtro local, creación con confirmación y visibilidad privada por defecto, copia de URL HTTPS sin credenciales, apertura web y cancelación. Nuevo formulario con Krypton y botones personalizables. Base validada: 980 pruebas; nueve casos nuevos previstos (989). Pendiente compilación y validación real; Server puede aplicar restricciones propias de visibilidad.

- Issue #23, fase 2: adaptador API Bitbucket Cloud (Basic) y Server/Data Center (Bearer), comprobación de solo lectura, HTTPS sin redirecciones, cancelación y diagnóstico sin secretos. Botón Comprobar editable y personalizable. Base validada en Windows: 969 pruebas; 11 nuevos casos previstos (980 en total). Compilación y conexión real pendientes.

- Issue #23, fase 1.2.5: mostrar y ocultar el token Bitbucket con los iconos existentes del monito, copiar al portapapeles bajo petición y mantener la confirmación de eliminación. Botón Copiar incluido en el catálogo; el monito conserva su función visual. Base validada en Windows: 969 pruebas; nueva compilación pendiente.

- Issue #23, fase 1.2.4: corregidos ocho errores CS1061 al eliminar las propiedades Color2 y ColorStyle no disponibles en PaletteInputControlBackStates de Krypton. Se conserva Color1 y el resto del diseño. Las 969 pruebas pasaron en Windows en la fase 1.2.3; compilación y revisión visual de esta corrección pendientes.

- Issue #23, fase 1.2.3: colores explícitos de los estados de Krypton para los desplegables de rama y Bitbucket, sin superponer el pintor nativo compartido; contorno redondeado completo en botones secundarios. Base validada: 969 pruebas. Compilación y revisión visual de esta corrección pendientes en Windows.

- Issue #23, fase 1.2.2: pulido Fluent de Configuración y Bitbucket; colores del ComboBox nativo alojado en Krypton, campos con borde discreto y foco, botones redondeados e interruptores que conservan la semántica CheckBox. Base validada: 969 pruebas; nueva revisión Windows pendiente.

- Issue #23, fase 1.2.1: corregida la sugerencia del botón «Examinar» de Configuración, reutilizando IconoBtnCarpeta y conservando la variante «Examinar...». Compilación del piloto confirmada en Windows; pendiente repetir las 969 pruebas tras esta corrección y validar visualmente.

- Issue #23, piloto Fluent/Krypton: dependencia Krypton.Toolkit 105.26.7.201, desplegables Krypton en Configuración y Bitbucket, tarjetas de 8 px adaptadas a DPI, iconografía Segoe Fluent Icons con alternativa MDL2 y navegación lateral con indicador de selección. Se conservan los botones WinForms y su personalización. Compilación y validación visual pendientes.

- Issue #23, fase 1.1: centro de configuración con navegación lateral, tarjetas, estado de cambios y sección de integraciones; configuración Bitbucket rediseñada con campos según tipo, icono propio y tema claro/oscuro. Prueba adicional de recurso ICO. Validación visual Windows pendiente.

- Issue #23, fase 1: configuración local Bitbucket Cloud y Server / Data Center, validación HTTPS, credenciales cifradas con DPAPI y diálogo editable desde el diseñador. Conexión API y pruebas Windows pendientes.

## v1.0.7 - 2026-11-27

### Mejoras

- Issue #35, fase 4.2: importación múltiple PNG/ICO, exportación de selección o catálogo completo a ICO original o PNG, nombres originales, gestión de colisiones y resumen por lote. Botones de colores y tres pruebas nuevas de exportación. Validación Windows pendiente.

- Issue #35, fase 4.1: nombre original automático en el catálogo de iconos importados, sin sufijo ni extensión; se conservan las claves existentes. Una prueba adicional de nombres y compatibilidad. Validación Windows pendiente.

- Issue #35, fase 4: importación local de PNG e ICO con validación de tamaño, formato y dimensiones; conversión PNG a ICO multirresolución, vista previa, claves estables y almacenamiento local. Nuevo botón editable en el diseñador. Cuatro pruebas de almacenamiento y validación; compilación y pruebas visuales Windows pendientes.

- Issue #35: iconos de comprobar cambios, importar icono y corregir código incorporados al catálogo y recursos ICO multirresolución. Sugerencias actualizadas y tres casos de prueba adicionales. La importación sigue pendiente de la fase 4.

- Issue #35: diez iconos nuevos incrustados (cinco ventanas y cinco acciones principales), con nombres estables, ICO multirresolución y sugerencias para botones principales. Cinco casos de prueba adicionales; validación Windows pendiente.

- Issue #35, fase 3.2.2: 39 nuevos iconos de acciones (49 en total), con sugerencias para los 189 botones secundarios sin modificar asignaciones existentes. Dos pruebas adicionales; validación Windows pendiente.

- Issue #35, fase 3.2.1: diez iconos de acciones con nombres estables, PNG originales e ICO multirresolución; catálogo integrado y muestras de botones a 16 px.

- Issue #35, fase 3.2: 189 botones secundarios del diseñador (incluida la gráfica de commits), catálogo con nombre de formulario y acción, preferencias independientes y restauración. Se conservan los iconos funcionales de visibilidad de tokens y las muestras del gestor. Tres pruebas nuevas; validación WinForms pendiente.

- Issue #35, fase 3.1: personalización de iconos de ventanas y nueve botones principales mediante el catálogo integrado; claves separadas, restauración individual y persistencia. Tres pruebas nuevas de catálogo e independencia de preferencias. Validada en Windows. Importación pendiente.

- Issue #35: iconos ICO multirresolución para 17 formularios sin icono propio, asignados mediante recursos del diseñador e incorporados al catálogo integrado. La selección personalizada de iconos de ventanas y botones sigue pendiente.

- Gráfica de commits integrada en la ventana principal, con actualización al seleccionar repositorio o finalizar operaciones Git. Acceso exclusivo desde la pestaña para evitar duplicidades en el menú Git.

- Migración a .NET 10 LTS (WinForms y pruebas), System.Management 10.0.0 y ProtectedData 10.0.0 en el proyecto de pruebas, workflows manuales actualizados.

- Issue #35, fase 1: gestor de iconos de menús con búsqueda, filtro, catálogo integrado, vista previa, asignación individual, restauración y persistencia local. La personalización de ventanas, botones e importación queda para fases siguientes.

### Correcciones

- Issue #35: confirmación al cerrar el gestor con cambios pendientes y reaplicación de preferencias al mostrar formularios; pruebas de recursos y detección de cambios. Validación Windows pendiente.

- Issue #36: Commit + Push prepara las rutas seleccionadas mediante un archivo temporal UTF-8 delimitado por NUL, con rutas literales, sin superar el límite de argumentos de Windows. Conserva la cancelación y elimina el temporal en finally. Cuatro pruebas nuevas de regresión; validada en Windows con subida masiva real.

- Ventana principal: las bandas de pestañas oscuras utilizan el fondo de la página activa en lugar del color nativo de TabControl; se repasan sus bordes y se evita el marco 3D claro de la lista de repositorios. Validación visual pendiente.

- Tema oscuro: tratamiento compartido del espacio sobrante en cabeceras de listas, bandas de pestañas, flechas de desplegables y solicitud de barras de título y desplazamiento oscuras. Aplicado también a la ventana principal y gráfica integrada, con restauración del tema nativo al cambiar a claro. Validación visual en Windows pendiente.

- Tema oscuro: rutina compartida para cabeceras y filas de listas, desplegables de selección, texto de botones deshabilitados y solicitud del tema nativo para barras de desplazamiento en los diez formularios revisados. Validación visual en Windows pendiente.

- Issue #35, fase 2.1: asignación explícita del índice de imagen de cada fila y dibujo administrado del icono en modo oscuro. Pendiente de validación visual en Windows.

- Issue #35, fase 2.1: dibujo explícito de las celdas en modo oscuro para conservar el contraste del texto, incluidos los elementos seleccionados; ajuste del ancho al área cliente de la lista. Pendiente de validación visual en Windows.

- Issue #35, fase 2.1: corregida la excepción al ajustar columnas durante la carga de la lista; protección contra reentrada y elementos incompletos. Pendiente de comprobación en Windows.

- Issue #35, fase 2.1: cabecera oscura, ajuste automático de columnas, contraste de acciones deshabilitadas, vista previa compacta y catálogo ampliado. Tema nativo oscuro solicitado para las listas (dependiente de Windows). Validación visual pendiente.

- Eliminada la referencia redundante a ProtectedData del proyecto WinForms para corregir NU1510; conservada en las pruebas net10.0. Validación pendiente en Windows tras eliminar bin/obj anteriores.

- Derivación PBKDF2 mediante API estática, conservando los parámetros y la compatibilidad con tokens antiguos.
- Corregida advertencia CS8604 en preferencias de iconos.

### Pruebas

- 937 pruebas correctas en Windows antes de la fase 3.2, sin errores ni advertencias. Total previsto tras esta fase: 940.

- 930 pruebas correctas y compilación sin errores ni advertencias en .NET 10 antes del ajuste final de las pestañas; pendiente repetir tras dicho ajuste.

- 913 pruebas correctas en .NET 10 según la validación de la fase 2; pendiente repetir compilación y pruebas tras la fase 2.1.

## v1.0.6 - 2026-11-25

### Mejoras

- Issue #33: asistente guiado para publicar proyectos locales en GitHub. Inspección del repositorio, inicialización Git, rama configurable y plantillas `.gitignore` editables para C#, Visual Basic, PHP, Godot y genérica.
- Selección explícita de archivos para el primer commit, avisos de tamaño y posibles secretos, y confirmaciones independientes para commit, creación o conexión de remoto y push.
- Creación de repositorios públicos o privados y conexión de repositorios vacíos de la cuenta autenticada. Primer push verificado sin fuerza ni tags automáticos, con configuración de seguimiento y protección del historial existente.
- Asistente con pasos numerados, recuperación de la última carpeta, indicador de actividad, estados visuales en ambos temas y tres iconos multirresolución incrustados.
- README simplificado; guía anterior conservada como documentación histórica.

### Correcciones

- Issue #34: corregidas las modificaciones involuntarias del diseñador de `FrmAnalizadorCodigo`. Anclaje horizontal de `txtCarpeta` en lugar de `DockStyle.Fill` y conservación de los ajustes de diseño necesarios. Retirado el diagnóstico temporal.
- Eliminados archivos gráficos redundantes tras comprobar la compilación con los recursos incrustados. Conservados los archivos gráficos necesarios.
- Sincronizada la versión 1.0.6 del proyecto, instalador y textos visibles.

### Pruebas

- 910 pruebas correctas en Windows, sin errores ni advertencias de compilación. `git diff --check` correcto tras la limpieza de recursos.
- Publicación real en un repositorio privado de prueba, verificación del primer push y recuperación del estado al reabrir el asistente.
- Temas claro y oscuro e iconos nuevos comprobados visualmente.
- Diseñador de `FrmAnalizadorCodigo` validado sin asterisco, sin solicitud de guardar al cerrar y con F5 sin errores.

## v1.0.5 - 2026-11-25

### Mejoras

- Analizador: filtro combinado por regla y gravedad, umbral inclusivo de complejidad configurable (2–1000), exclusión opcional de `.Designer.cs` en análisis básico y sintaxis C#, y persistencia local de las opciones de análisis. El resumen y CSV conservan todos los hallazgos.

- Analizador: apertura explícita del visor de línea, corrección múltiple de hasta 100 hallazgos del mismo archivo con vista previa y una copia, restauración de la última corrección de la sesión con comprobación de ambos archivos y reanálisis automático.

- Analizador: clasificación orientativa por gravedad, recomendaciones por regla y vista previa de la corrección individual de espacios y tabuladores finales en C# y JSON UTF-8. Confirmación explícita y copia de seguridad junto al archivo; se conservan BOM y finales de línea. El visor de línea existente se mantiene.

- Diagnóstico de Git: código de salida y categoría orientativa en auditoría y CSV, compatible con registros anteriores. Diálogo de error de push con salida estándar y de error, desplazamiento y copia, ocultando patrones comunes de credenciales. No se guarda la salida libre en auditoría.

- Analizador: límite configurable por análisis básico y por linter (0 sin límite de cantidad), progreso indeterminado con contador de archivos, cancelación cooperativa, resumen por regla y exportación CSV completa con protección de fórmulas. Se conservan los límites de tamaño y tiempo.

- Detección de cuerpos C# duplicados mediante Roslyn, dentro de un archivo y entre archivos, con filtro `CS_DUPLICADO`, origen y número de tokens. Ignora comentarios y formato, conserva identificadores y literales; mínimo de cuatro sentencias directas y 30 tokens. Se mantiene la detección de bloques de seis líneas.

- Complejidad ciclomática sintáctica C# mediante Roslyn: umbral inclusivo de 10, métodos de expresión, constructores, accesores y funciones anidadas evaluadas por separado. Se conserva el filtro `COMPLEJIDAD_ALTA`.
- Opción «Estilo JSON» para recuperar avisos de formato y duplicación; por defecto se conserva únicamente la validación sintáctica JSON.

- **Análisis de código (fase 7):** comprobación sintáctica opcional de C# con Roslyn (`CS_SINTAXIS`), limitada a 100 archivos de 1 MB, sin compilación ni ejecución de código. Casilla y filtro propios, con opciones distribuidas en filas independientes. Siete pruebas unitarias añadidas; pendientes de ejecutar en Windows.

- Analizador de código: validación opcional de sintaxis JavaScript (`node --check`) para `.js`, `.mjs` y `.cjs`, sin ejecutar el código, con filtros, límites y aviso si falta Node.js.

- **Análisis de código (fase 5):** linter externo opcional para PHP mediante `php -n -l`, sin ejecutar los scripts. Casilla en la ventana, filtro `PHP_SINTAXIS`, límites de archivos y tiempo, aviso si falta PHP y siete pruebas unitarias nuevas. Se conserva el análisis interno para proyectos sin PHP instalado.

- **Análisis de código (fase 4):** validadores locales de sintaxis JSON y XML, con reglas `JSON_INVALIDO` y `XML_INVALIDO`, línea del error y filtros en WinForms. XML bloquea DTD y recursos externos por seguridad; nueve pruebas unitarias nuevas. No requiere instalar herramientas. Queda pendiente integrar linters externos (C#, PHP, JS/TS).

- **Visor de hallazgos:** números de línea en un margen fijo, sincronizados con el desplazamiento vertical y con resaltado del número de línea seleccionado.

- **Analizador de código:** doble clic sobre un hallazgo para abrir un visor interno de solo lectura, situado en la línea correspondiente. Se comprueba que la ruta permanezca dentro de la carpeta analizada; cinco pruebas nuevas de validación.

- **Análisis de código (fase 3):** detección heurística de métodos C# con complejidad elevada (umbral aproximado de 10 por decisiones y operadores lógicos), disponible en el filtro `COMPLEJIDAD_ALTA`. No se analizan métodos de expresión ni equivale al cálculo de Roslyn; seis pruebas nuevas.

- **Análisis de código (fase 2):** nueva ventana en Herramientas para elegir carpeta, ejecutar el análisis sin bloquear la interfaz, filtrar hallazgos por regla y copiar las entradas seleccionadas. Controles editables desde el diseñador WinForms, con modo claro y oscuro.

- **Análisis de código (Issue #30, fase 1):** motor local para detectar espacios finales, líneas demasiado largas y bloques idénticos de seis líneas, con exclusión de carpetas generadas, límites de lectura y pruebas. La integración con linters queda pendiente.

- **GitHub Issues:** vinculación de commits mediante `Refs #N` y solicitud de cierre con `Fixes #N` al integrar cambios en la rama predeterminada. Cierre automático comprobado con una incidencia de prueba.
- Consulta de incidencias públicas y privadas con autenticación; selector paginado de abiertas, búsqueda local, detalles y enlaces al navegador.
- Gestión de GitHub Issues: publicación, edición y eliminación de comentarios propios; etiquetas, responsables y cierre o reapertura con confirmación.
- **Jira Cloud:** consulta y búsqueda de incidencias mediante filtros y paginación; creación y edición de resumen y descripción, respetando las limitaciones del formato ADF.
- Gestión de estado, responsable, prioridad y etiquetas en Jira; lectura, publicación, edición y eliminación de comentarios propios según permisos.
- Consulta de descripciones y navegación directa entre listado, detalle, edición, gestión y comentarios, conservando filtros y selección cuando es posible.
- Adjuntos Jira: búsqueda por nombre o autor, ordenación por nombre y tamaño, subida, descarga y eliminación individual o múltiple, con validación previa, confirmación y progreso.
- Referencias de incidencias Jira en mensajes de commit mediante `Refs PROY-123`. La referencia no cambia por sí sola el estado de Jira; su vinculación visible depende de la integración Jira–Git.
- **Credenciales:** opción de recordar tokens de GitHub/GitLab y Jira cifrados con Windows DPAPI para el usuario actual.
- Avisos de errores HTTP 401 y 403 que permiten revisar el token manualmente, sin confundir falta de permisos con caducidad confirmada ni sobrescribir tokens válidos tras una consulta fallida.
- Aviso preventivo cuando GitHub comunica que el token caduca en 14 días o menos, tanto en Pull Requests como en GitHub Issues; permite seleccionar el campo para sustituirlo y evita avisos repetidos en la misma ventana.
- Botones para mostrar, ocultar y copiar tokens, con imágenes de monitos e iconos incrustados en los recursos de la aplicación. El token permanece oculto por defecto.
- **Revisiones:** consulta de Pull Requests de GitHub y Merge Requests de GitLab; lectura y publicación confirmada de comentarios y revisiones con los permisos correspondientes.
- Navegación entre ventanas de revisión que restaura el contexto anterior, y mensajes HTTP resumidos sin exponer credenciales.
- **Interfaz:** editor de temas con paletas, imágenes y perfiles; panel lateral redimensionable, consola Git desacoplable y restauración de posición y tamaño de las ventanas.
- **Rendimiento:** caché por repositorio para estado e historial; reintentos limitados de operaciones HTTP GET ante fallos transitorios, respetando cancelación y `Retry-After`.
- **Auditoría Git:** registro local y visor de operaciones con filtros, exportación CSV y diferenciación de las actualizaciones sin cambios.
- **Commit + Push:** selección individual de archivos, incluidos nuevos, borrados y renombrados, antes de preparar el commit.
- Formularios WinForms editables en el diseñador de Visual Studio e iconos integrados en `Properties/Resources.resx` como `byte[]`.

### Correcciones

- Analizador: invalida los resultados al cambiar carpeta u opciones de análisis para impedir exportaciones obsoletas; añade Gravedad al CSV. Se reorganizan las propiedades de los nuevos controles en el diseñador y se reserva la inicialización de ejecución al constructor con argumentos. Eliminados espacios reintroducidos en Apariencia. Validación del diseñador pendiente en Windows.

- Analizador: se separa la configuración de ejecución del constructor y se aplaza hasta OnLoad, con protección en modo diseño y en eventos de selección/tamaño. Se conserva la estructura serializada por Visual Studio y la selección visible de hallazgos. Pendiente de verificar que el diseñador no marque cambios al abrirlo.

- Corrector C#: comparación sintáctica mediante `SyntaxFactory.AreEquivalent` sin trivia, validación de ambos árboles y comprobación de espacios exteriores sin descender en trivia estructurada. Renombrado el método de representación de espacios para evitar CS0108.

- El visor y el corrector utilizan la carpeta del último análisis, no una ruta editada posteriormente. Se invalidan los resultados al aplicar una corrección. Se recupera el recurso del analizador que faltaba en el ZIP, idéntico al registrado en Git.

- Los errores de push ya no dependen únicamente de avisos temporales truncados. La ventana de detalles espera al cierre explícito. La causa del fallo original sigue sin confirmarse.

- Ampliada la fila de progreso del analizador y ajustados los márgenes de Cancelar para evitar recortes; texto deshabilitado con contraste en modo oscuro. Validación visual en Windows pendiente.

- Ajustes del tema oscuro en el analizador: relleno de la última columna, flecha del selector de reglas y contraste del botón de copia deshabilitado; pendientes de validación visual en Windows.

- Dibujo personalizado de las cabeceras de resultados y elementos del selector de reglas para respetar el tema oscuro, conservando el tema claro.

- Separadas las casillas de C#, PHP y JavaScript del selector de filtros para evitar solapamientos incluso al reducir el formulario.

- Corregida la distribución inferior del analizador de código: opciones en una primera fila y botones/resumen en una segunda, sin solapamientos ni desplazamiento horizontal.

- Normalizados los finales de línea según `.gitattributes` para evitar avisos de conversión LF/CRLF al ejecutar comandos Git en Windows.
- Corregida la referencia a `IconosAplicacion` en el visor de hallazgos y el enlace de `RutaHallazgoCodigo` al proyecto de pruebas.
- Sincronizada la versión `1.0.5` del ejecutable, los textos del diseñador y el instalador; GitHub Actions obtiene la versión del archivo de proyecto y rechaza publicaciones con versiones discordantes.
- Corrección de acceso al hilo de interfaz durante las operaciones múltiples de adjuntos Jira y tratamiento de cancelaciones y errores parciales.
- Corrección de solapamientos y alineación de controles en formularios Jira y campos de token; ajuste de las imágenes de los monitos para evitar recortes.
- Mejoras de compatibilidad con el diseñador de Visual Studio mediante formularios parciales, constructores de diseño y controladores de eventos con nombre.
- Protección contra modificaciones indebidas en operaciones Git y contra consultas duplicadas o referencias anteriores al cambiar los datos de una incidencia.
- Clasificación más precisa de errores de autenticación y permisos, sin suponer caducidad ante errores HTTP 403, 404 o 429.
- Mejoras del tratamiento de credenciales y recursos gráficos, evitando mostrar tokens en los mensajes y problemas al editar archivos `.resx`.
- Corrección de caracteres mal codificados en `README.md` y actualización de las referencias de versión de la aplicación a 1.0.5.

### Pruebas

- Validación final en Windows: **858 pruebas superadas**, cero errores y advertencias de compilación, `git diff --check` limpio antes de publicar. La incidencia del asterisco del diseñador sigue abierta por separado. Los resultados inferiores son registros históricos de validaciones intermedias.

- 849 pruebas confirmadas en Windows y diseñador validado sin cambios involuntarios. Seis pruebas nuevas de preferencias, exclusión y umbral; total previsto: 855, pendiente de ejecución.

- Fase de corrección múltiple: 849 pruebas superadas en Windows antes del ajuste del diseñador. Repetición de compilación, pruebas y apertura/cierre del diseñador pendiente.

- Cinco pruebas nuevas para corrección múltiple, rechazo de selecciones inseguras y restauración. Total previsto: 849; pendiente de ejecución en Windows.

- Primera validación del corrector en Windows: 837 de 838 pruebas correctas y una advertencia CS0108. Corregidas ambas incidencias y añadidos seis casos de regresión; 844 pruebas previstas, pendientes de validar.

- 815 pruebas confirmadas en Windows tras la corrección del botón Cancelar; 12 casos nuevos de diagnóstico y auditoría pendientes de ejecución (827 previstos).

- 810 pruebas validadas en Windows, sin errores ni advertencias; cinco casos adicionales de límite, cancelación, resumen y CSV validados posteriormente (815).

- Diez pruebas de duplicación C# incluidas en las 810 validadas.

- Fase 7 validada en Windows: 791 pruebas correctas, cero errores y advertencias, `git diff --check` limpio.
- Fase 8 validada en Windows: 800 pruebas correctas, cero errores y advertencias, `git diff --check` limpio.

- Añadidas siete pruebas para el analizador Roslyn. Requieren ejecutar `dotnet test` en Windows; no se atribuyen como superadas sin ejecución.

- **743 pruebas automatizadas superadas** en Windows, sin errores ni advertencias de compilación, en la validación de esta versión en desarrollo.
- Cobertura de consultas y operaciones HTTP simuladas, autenticación, permisos, protección de tokens, fechas de caducidad, cancelación y tratamiento de errores.
- Pruebas de selección de archivos, incidencias, comentarios, adjuntos, filtrado, ordenación y operaciones Git.
- Comprobación del cierre automático de una incidencia GitHub mediante un commit con `Fixes #N`.
- `dotnet clean`, `dotnet test`, `dotnet build AOUpdate.csproj` y `git diff --check` ejecutados correctamente tras los últimos cambios comunicados.

## v1.0.4 - 2026-11-17

### Mejoras
- Sistema de complementos declarativos: enlaces HTTPS, copiar texto y copiar ruta del repositorio.
- Ventana «Acerca de» rediseñada con versión, créditos y enlaces.
- Notas de GitHub Releases con formato de títulos, listas y código en ambos temas.

## v1.0.3 - 2026-11-16

### Mejoras
- Comprobación de actualizaciones desde GitHub Releases, descarga de instalador con validación SHA-256 y ejecución únicamente tras confirmación (issue #18).
- Interfaz principal con pestañas Cambios, Historial y Consola Git, con historial local y consola por repositorio.
- Estadísticas de commits por autor, actividad mensual y métricas objetivas del historial local (issue #17).
- GitLab: consulta y creación de proyectos mediante la API REST, con token temporal y URL de clonación sin credenciales (issue #16, en pruebas).
- Visor de conflictos Git con comparador de tres versiones y editor de resolución confirmada (issue #15).
- Gráfico visual de commits con nodos y conexiones de ramas/merges dibujados en GDI+ (issue #14).
- Gráfico local de commits con ramas, merges, detalles de SHA y lectura cancelable (issue #14).
- Integración opcional con el menú contextual de Windows (issue #12), activación y eliminación por usuario desde Configuración.
- Gestión de varios repositorios con panel lateral y pestañas, rutas persistentes y cambio seguro entre proyectos.
- Historial independiente de actividad Git por repositorio durante la sesión, recuperado al cambiar de pestaña.
- Notificaciones de operaciones Git, indicador de actividad y estado de sincronización en la barra inferior.
- Gestión de etiquetas Git, stashes, diferencias de archivos, cancelación y atajos de teclado.
- Mejoras en el diseño de formularios WinForms, redimensionado y temas claro y oscuro.

### Correcciones
- Protección ante cambios locales al cambiar de rama o consultar una etiqueta.
- Temas coherentes en las ventanas de operaciones y configuración.
- Pruebas automatizadas de las funciones Git y de gestión de repositorios.

## v1.0.2 - 2026-11-14

### Correcciones
- Ejecución directa de Git sin `cmd.exe` para reducir el riesgo de inyección de comandos.
- Argumentos de rama, URL y mensajes de commit separados de los comandos.
- Tokens protegidos con Windows DPAPI; migración automática desde el cifrado antiguo cuando se pueda descifrar.
- Configuración y logs en `%LOCALAPPDATA%\AOUpdate` con migración desde `Json/` junto al ejecutable.
- GitHub Actions preparado para `main` y versión 1.0.2.
- Eliminación de `App.config` obsoleto de .NET Framework.

## v1.0.1 - 2026-09-30

### Added

- **StatusBar con información en tiempo real**:
  - Fecha y hora actual (se actualiza cada segundo)
  - Nombre del repositorio configurado
  - Versión de la aplicación (se lee automáticamente del archivo de proyecto)
- **Timer para actualización automática**: La fecha/hora se actualiza cada segundo en el StatusBar
- **Forzado de versión explícita**: Agregado `<Version>` y `<Deterministic>` al .csproj para evitar versiones automáticas incorrectas

### Changed

- **Configuración de rama por defecto**: Ahora permite escribir manualmente el nombre de la rama en lugar de limitarse a las opciones predefinidas ("main" y "aolibre")
- El ComboBox de "Rama por defecto" ahora es editable (modo DropDown)
- La información del StatusBar se actualiza automáticamente cuando se cambia la ruta del repositorio
- StatusBar visible en modo claro y oscuro
- Versión actualizada de 1.0.0 a 1.0.1
- Ancho del formulario aumentado de 889px a 950px para acomodar el StatusBar

### Technical Details

- StatusBar con LayoutStyle `HorizontalStackWithOverflow`
- Orden de labels: Versión (derecha, 150px) → Repo (centro, 180px) → Fecha (izquierda, Spring)
- RenderMode del StatusBar configurado a `System` para visibilidad en modo claro
- AssemblyVersion, FileVersion y AssemblyInformationalVersion forzados a 1.0.1

## v1.0 - 2026-02-13

### Added

- **Interfaz gráfica completa** para gestionar repositorios Git desde Windows
- **Operaciones Git principales**:
  - Actualizar repositorio (`git pull`)
  - Comprobar estado y cambios locales (`git status --porcelain`)
  - Ver si estás adelantado/atrasado respecto a `origin`
  - Cambiar de rama (`git checkout`)
  - Ver commits locales respecto a `origin/main`
  - Descartar cambios locales (`git restore .` y `git clean -fd`)
- **Gestión de logs**:
  - Ver logs en la aplicación
  - Limpiar archivo `logs.txt`
- **Sistema de configuración**:
  - Configurar ruta del repositorio
  - Guardar preferencias en `config.json`
- **Personalización visual**:
  - Modo claro/oscuro
  - Iconos modernos opcionales
- **Creación de repositorios GitHub**:
  - Crear repositorio en tu usuario de GitHub desde la app
  - Inicializar Git en una carpeta local
  - Hacer commit inicial y push a GitHub
  - Soporte para repositorios públicos y privados
- **Seguridad mejorada**:
  - Token PAT cifrado con AES-256 + PBKDF2
  - Salt aleatorio por fichero
  - Clave derivada del SID de Windows (no portable entre máquinas/usuarios)
  - Opción "Recordar token" con almacenamiento cifrado local (`configGIT.json`)
- **Integración con el sistema**:
  - Abrir carpetas directamente desde la app
  - Acceso rápido a GitHub en el navegador
- **Build y distribución**:
  - Scripts de compilación e instalador (Inno Setup)
  - GitHub Actions para releases automáticas
  - Soporte para ejecutable single-file y portable

### Technical Details

- **Framework**: .NET 8.0-windows (WinForms)
- **Plataforma**: Windows x64
- **Dependencias**: Git (debe estar instalado y en PATH)
- **Cifrado**: AES-256-CBC con PBKDF2 (100k iteraciones, SHA-256)
- **Configuración**: JSON local (`config.json`, `configGIT.json`)

### Security Notes

- Los tokens se cifran localmente y no se suben al repositorio
- `configGIT.json` está excluido en `.gitignore`
- El cifrado depende del SID de Windows, por lo que no es portable entre máquinas

### Documentation

- Guía de compilación e instalador incluida
- README.md actualizado con todas las funcionalidades
- Scripts para generación de releases automáticas
