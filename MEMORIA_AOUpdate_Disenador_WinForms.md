## v1.0.17 - En desarrollo

### Issue #37 — Centro GitHub: creación de releases

- Nuevo editor WinForms accesible desde Herramientas > GitHub — Releases y tags > Crear release. Tag existente o nuevo, rama/SHA editable, título, descripción Markdown con vista previa local, selección y retirada de adjuntos, borrador/preliminar/estable.
- Usa el token habitual (Contents: Write), sin alternar credenciales; consulta el inventario paginado para evitar duplicados. Crea primero un borrador, confirma los adjuntos mediante estado y tamaño, y publica únicamente si la operación anterior ha terminado correctamente. No marca la release como latest ni altera protecciones de borrado existentes. Si falla, no borra automáticamente el borrador ni reintenta escrituras; consultar GitHub antes de repetir. La comprobación no es atómica ante cambios externos simultáneos.
- Registro local de inicio, ID conocido, adjuntos y resultado; no se registran secretos. Controles definidos en Designer.cs, iconos personalizables, ToolTips, ambos temas y ayuda F1. Catálogos de ramas/tags limitados a 10 páginas cada uno, entrada manual disponible; SHA se introduce manualmente.
- Base v1.0.16 publicada: 1464 pruebas correctas, cero errores y advertencias, CHM recompilado; reapertura automática todavía pendiente de prueba real. Ocho casos de regresión nuevos: objetivo 1472, pendientes de ejecución en Windows. Recompilar CHM y validar diseñador y operaciones en repositorio de pruebas antes del cierre de #37.

## v1.0.16 - En desarrollo

### Reapertura tras actualizar

- Corregida la exclusión de ejecución posterior en instalaciones silenciosas (`skipifsilent`). Una única entrada postinstall abre el ejecutable instalado con el usuario original, conserva la casilla de inicio manual y evita una segunda solicitud de reinicio por Restart Manager.
- No se cambia la descarga autenticada, SHA-256, DPAPI, los formularios ni la configuración. El inicio posterior depende de una instalación satisfactoria sin reinicio de Windows pendiente. Ejecutar AOUpdate sin elevación para conservar el contexto de usuario.
- Tres pruebas de regresión de configuración del instalador; objetivo 1464 pruebas. Pendiente validar Inno Setup, actualización real v1.0.15 a v1.0.16, una sola instancia, cancelación y configuración. Recompilar CHM antes de publicar.

## v1.0.15 - En desarrollo

### Mantenimiento — fase 3

- Revisión estática de integración: los formularios no contienen llamadas directas a MessageBox.Show; permanecen dos avisos nativos en Program.cs antes de inicializar la configuración.
- Diálogo común: escala de diseñador explícita, botones planos temáticos y resultado no afirmativo al cerrar preguntas con X/Escape. Ayuda contextual asociada al capítulo 10.
- Publicación protegida: falla si falta Inno Setup, si el compilador devuelve error o si falta el instalador esperado; los tres artefactos de la versión son obligatorios.
- Fuentes HTML del manual sincronizadas a v1.0.15; script `scripts/CompilarManualChm.ps1` para recompilación aislada en Windows, con comprobación del resultado y cabecera ITSF antes de sustituir el CHM anterior.
- Tres pruebas de regresión adicionales; objetivo 1461 pruebas (pendiente de ejecución). Falta generar el CHM en Windows, validar diseñador, diálogos, pruebas y ejecución real de GitHub Actions. No se modifica la versión publicada.

### Mantenimiento — fase 2

- Diálogo común WinForms editable para 172 llamadas de 44 archivos; conserva resultados de aceptación, negativa y cancelación, y selecciona por defecto una opción no afirmativa. Texto largo desplazable, propietario explícito, tema heredado e iconos personalizables. Se mantienen los dos avisos de arranque anteriores a la configuración.
- Tres casos de regresión adicionales: objetivo acumulado 1458 pruebas, pendientes de ejecución.
- Pendiente validar compilación, ejecución, diseñador, GitHub Actions y recompilar CHM en Windows.

### Mantenimiento — fase 1

- Reutilización del diálogo temático existente para confirmar commit/push, revisión y caducidad de credencial y cambio de estado de Issue. El editor Markdown comparte el mismo ayudante. Propietario explícito, centrado y Cancelar predeterminado; controles del diseñador sin cambios.
- GitHub Actions: checkout v5, setup-dotnet v5 y action-gh-release v3 (Node.js 24); ejecución real pendiente.
- Inventario de llamadas restantes a MessageBox en `docs/AuditoriaDialogos.md`. Migración general, mensajes largos, pruebas Windows y recompilación CHM pendientes.
- Seis casos de regresión nuevos; objetivo 1455 pruebas, sin ejecutar todavía.

## 2026-12-14 — v1.0.14 — Issue #40 (validación funcional completada)

- Validación final en Windows comunicada por el usuario el 14 de diciembre de 2026: 1449/1449 pruebas correctas (17 adicionales respecto a v1.0.13), cero errores y advertencias.
- Lista funcional final confirmada (8/8): diseñador sin asterisco, pegado Markdown con saltos de línea, confirmaciones en ambos temas, creación real, refresco y selección automáticos, edición y recuperación de cambios.
- Validación funcional completada. Pendientes: commit/push, publicación de v1.0.14, cierre administrativo de #40 y recompilación del manual CHM en Windows. Sin cambios de código en esta fase documental.

- Gestión directa desde Herramientas > GitHub — Gestión de Issues: abiertas/cerradas, filtro local, búsqueda por número, creación, edición, gestión y comentarios. Usa el token habitual; límite de cinco páginas API.
- Editor con barra Markdown de dos filas, ajuste de línea, iconos personalizables, ToolTips y vista previa local aproximada (sin HTML activo, navegación ni carga remota de imágenes).
- Confirmaciones temáticas con Cancelar predeterminado; actualización automática y selección de la incidencia creada mediante la respuesta del POST, incluso si la consulta posterior devuelve datos antiguos. Normalización LF/CRLF en el editor y envío LF a GitHub.
- Ajuste de columnas, registro de iconos y corrección de asterisco del diseñador conforme al precedente #34: anclaje horizontal de TextBox de una línea, alturas explícitas y registro de iconos fuera del constructor de diseño.
- Edición limitada a título y descripción, comprobación previa del contenido remoto (no atómica), conservación de cambios locales ante error y confirmación de descarte.

<details>
<summary>Historial de implementación y correcciones (estados históricos)</summary>


- Validación previa comunicada: 1446/1446, cero errores y advertencias; diseñador sin asterisco confirmado por el usuario. La Issue de prueba #2 se creó correctamente con Markdown íntegro, pero solo apareció tras pulsar Consultar. Se conserva la respuesta del POST, se incorpora al listado aun si la consulta devuelve datos antiguos y se selecciona automáticamente; si falla la recarga se conserva la incidencia creada. Se reutiliza TextBoxMensajeCommit para normalizar también el pegado LF a CRLF, y el diálogo editable FrmConfirmacionJira recibe una variante temática para crear, guardar y descartar con Cancelar predeterminado. Tres pruebas adicionales (objetivo 1449); pendiente validar compilación, diseñador, pegado, recarga y ambos temas en Windows.


- Validación comunicada en Windows: 1444/1444 pruebas, cero errores y advertencias; acceso directo y ambos temas visibles. Reaparece el asterisco. Según el precedente #34 (6438d06), se sustituye DockStyle.Fill del TextBox de una línea txtTitulo por anclaje horizontal; se normalizan alturas de campos de FrmGitHubIssues a 23 px y se retira el registro de iconos del constructor de diseño de FrmIssueGestion. Hipótesis pendiente de confirmar en Visual Studio; si persiste, seguir protocolo ComponentChanging y DiagnosticoDisenador.ps1.
- Editar contenido pasa a una fila superior independiente en FrmIssueGestion, con altura suficiente; se conserva el acceso directo desde Herramientas. Se convierten saltos LF/CRLF a CRLF al presentar Markdown en TextBox y a LF al enviar a GitHub, conservando líneas vacías y comparación remota. Dos pruebas nuevas; objetivo 1446. Validación funcional, diseñador y CHM pendientes.

- Validación anterior comunicada: 1438/1438 pruebas, cero errores y advertencias. Nuevo acceso directo Herramientas > GitHub — Gestión de Issues: listado de abiertas/cerradas, filtro local, búsqueda por número, creación Markdown, edición, gestión y comentarios. Usa exclusivamente la credencial habitual; no inicia un commit. Listado limitado a cinco páginas API, consulta por número disponible.
- Editor con ajuste de línea, barra de formato en cuadrícula de 2 × 5 sin desplazamiento, geometría explícita en Designer.cs y registro de iconos únicamente en el constructor de ejecución. Pendiente comprobar si desaparece el asterisco involuntario en Visual Studio.
- Seis pruebas adicionales de acceso, listado, creación y diseño (objetivo 1444). Pendientes compilación, ejecución de pruebas, comprobaciones funcionales de ambos formularios y recompilación CHM en Windows.

- Editor de título y descripción desde Gestionar Issue > Editar contenido. Formulario independiente con Designer.cs y resx, barra de formato, texto fuente y vista previa local.
- Markdown básico: negrita, cursiva, encabezados, código, listas, tareas, enlaces e imágenes mediante referencias. Vista previa aproximada, no motor GFM completo: no ejecuta HTML, no navega ni descarga imágenes.
- PATCH limitado a título y descripción, confirmación explícita, comprobación previa del contenido remoto (no atómica), conservación de cambios locales ante error, confirmación al descartar. Usa el token habitual de la consulta.
- Temas y catálogo de iconos existentes, ToolTips y seis pruebas nuevas. Compilación, pruebas completas, diseñador, validación de escritura real y recompilación CHM pendientes. No publicar ni cerrar #40 hasta validar.

</details>

## 2026-12-12 — Issue #46, fase 2.6 (v1.0.13)

- Release v1.0.13 publicada el 12 de diciembre de 2026; instalador, portable y singlefile con digest SHA-256 disponible en GitHub.
- Validación en Windows comunicada por el usuario: 1432/1432 pruebas correctas, cero errores y advertencias; actualización real v1.0.10 → v1.0.11 → v1.0.12 → v1.0.13 en instalación independiente.
- Aviso automático al iniciar, Más tarde (permite continuar y vuelve a avisar al reiniciar), uso sin Internet, descarga autenticada sin HTTP 404, verificación SHA-256, confirmaciones en modo claro y oscuro e instalación silenciosa confirmados.
- Conservación de ambas credenciales GitHub, repositorios, preferencias, temas e iconos personalizados y reinicio sin aviso de versión superior confirmados. Configuración centralizada Debug/Release y diseñador de Visual Studio validados en fases anteriores.
- Validación funcional completada; cierre administrativo de Issue #46 pendiente de commit/push y cierre en GitHub. Sin cambios de código ni de versión en esta fase documental.
- Seguimiento no bloqueante: revisar centrado del diálogo de descarga y recompilar/validar el manual CHM en Windows. Las notas de la release publicada conservan el texto previo a la validación; no se modifica la release en esta fase.

## 2026-12-11 — Issue #46, fase 2.5.3 (v1.0.12)

- Validación Windows (11 de diciembre de 2026): 1432/1432 pruebas correctas, cero errores y advertencias; opción de búsqueda al iniciar revisada en modo claro y oscuro, activación/desactivación y persistencia al reiniciar confirmadas. Búsqueda manual operativa aun con la opción automática desactivada; informa de que no hay una versión superior.
- Pendiente: comprobar diseñador de Visual Studio, aviso automático ante una versión superior, Más tarde, ausencia de red, confirmaciones temáticas de descarga e instalación y actualización real v1.0.11 → v1.0.12 con conservación de preferencias y credenciales. Issue #46 abierta.
- Actualización exclusivamente documental; sin cambios de código ni de pruebas.

## 2026-12-11 — Issue #46, fase 2.5.1 (v1.0.12)

- Base v1.0.11 validada en instalación independiente; actualización v1.0.10 → v1.0.11, SHA-256, tema, repositorios y credenciales GitHub operativos.
- Aviso de actualización al iniciar configurable, sin bloquear la consulta; se reutiliza FrmActualizacion con la release ya consultada. Se aplaza el diálogo si hay operación Git u otra ventana activa y se cancela la consulta al abrir la búsqueda manual o cerrar el principal.
- Dos confirmaciones temáticas con cancelación predeterminada. Se conserva DPAPI, instalación portable y verificación SHA-256. La configuración avanzada conserva propiedades no editadas.
- Pendiente build/test (1432 previstas), revisión del diseñador y pruebas reales claro/oscuro, sin red, sin novedades, opción desactivada, Más tarde y actualización v1.0.11 → v1.0.12. No cerrar Issue #46.

# Memoria técnica — AOUpdate: asterisco espontáneo del diseñador WinForms

## Issue #46 — Fase 2.4.2.2: corrección CS8603

- Validación Windows de la fase 2.4.2.1: compilación principal sin advertencias, 1425/1425 pruebas correctas y una advertencia CS8603 en el proyecto de pruebas. Se habilitan localmente las anotaciones nullable en `Core/RutasConfiguracion.cs` y se declara explícitamente el retorno nullable de `RaizDesarrollo`. No se modifica la lógica, DPAPI ni la configuración portable. Pendiente repetir build y test en Windows y validar Debug/Release y actualización real. Issue #46 abierta.


## Issue #46 — Fase 2.4.2 (10 de diciembre de 2026): configuración centralizada en desarrollo

- Base aportada: v1.0.10 publicada y 1421 pruebas correctas (según validación del usuario). En esta fase se prepara el código de v1.0.11 y el instalador.
- `Core/RutasConfiguracion.cs`: las salidas directas `bin/Debug/net10.0-windows` y `bin/Release/net10.0-windows` del proyecto comparten ahora `<raíz del proyecto>/Configuracion`. Primera ejecución: copia sin sobrescribir los datos existentes del modo actual y después los del otro; se marca la migración para no recuperar credenciales eliminadas posteriormente.
- DPAPI `CurrentUser` permanece intacto: los ficheros cifrados se copian byte a byte; requieren el mismo usuario de Windows. Los ejecutables publicados fuera del árbol de compilación siguen utilizando `<carpeta del ejecutable>/Configuracion`, con respaldo previo en AppData cuando no sea escribible. El instalador sigue excluyendo `Configuracion`.
- Pruebas nuevas: detección Debug/Release, aislamiento de publicación, prioridad del destino y conservación de bytes de credenciales. Pendiente ejecutar `dotnet build` y `dotnet test` en Windows y probar Debug/Release bajo la misma cuenta.
- **No cerrar Issue #46**: pendientes instalación real v1.0.10 en otra ruta, actualización a v1.0.11, comprobación de configuración, credenciales y funcionamiento real, y validación visual. No publicar release ni modificar tokens desde este ZIP.


## Issue #46 — Fase 2.4.1 (10 de diciembre de 2026): descarga autenticada

- Base validada por el usuario: 1412 pruebas correctas; Issue #41 cerrada. La Release v1.0.10 privada contiene instalador y digest SHA-256 en la API.
- Descarga por identificador del asset en la API de GitHub con el token habitual, Accept application/octet-stream y sin Authorization predeterminada; HttpClientHandler elimina la cabecera de autorización al redirigir. Se mantiene la comprobación SHA-256 antes de ejecutar el instalador.
- Diagnósticos HTTP 401/403/404, rechazo de respuestas JSON/HTML, límite de tiempo para la descarga y cierre del archivo antes de lanzar el instalador. Nueve casos adicionales; 1421 pruebas previstas, pendientes de ejecución.
- Pendiente: validación real en Windows, prueba de instalación en otra ruta, conservación de configuración, revisión visual del actualizador y recompilación del CHM desde sus fuentes. La v1.0.9 publicada necesita actualización manual inicial; no se modifica ninguna Release ni token.


## Issue #41 — Fase 2.3.6 (10 de diciembre de 2026): integración del manual CHM

- CHM de fase 2.3.5.3 aportado por el usuario, con título, icono, menú y buscador comprobados en Windows. Compilación CHM anterior sin errores ni advertencias.
- Ayuda → Manual y F1 contextual por formulario mediante API nativa de Windows, sin PowerShell; el manual de texto se conserva como respaldo si falta el CHM o no se abre.
- Recursos CHM, ICO y BMP incluidos en build/publish (externos al ejecutable single-file); Inno Setup instala la tira BMP externa con nombre versionado en Windows. La edición portable no escribe en el sistema y puede mostrar iconos genéricos si falta la tira externa.
- Fuentes editables en `docs/ManualCHM`; se añaden tres pruebas de rutas y cabeceras. Base anterior validada: 1409 pruebas; total previsto 1412. Pendiente compilar y validar F1, título, icono, respaldo, publicación portable e instalador en Windows. Issue #41 permanece abierta.

## Issue #41 — Fase 2.3.4 (9 de diciembre de 2026): documentación

- Base: fase 2.3.3.6 compilada en Windows con 1409/1409 pruebas correctas, cero errores y advertencias. Capturas del gestor confirman el nuevo diseño en claro y oscuro, ayudas y ventana principal oculta; no acreditan por sí solas guardado, restauración del principal, DPI o alto contraste.
- Manual integrado actualizado a v1.0.10 en desarrollo: etiquetas, recarga de inventario, SHA, subida pendiente, revisión de GitHub, Actions, auditoría, columnas, indicador de análisis y nuevo flujo Guardar y cerrar. Conserva las diez secciones y el recurso de texto sin conexión.
- README, revisión de columnas y memoria técnica actualizados; guía visual separada con capturas reales del gestor. Se conserva el historial anterior.
- Issue #41 sigue abierta: queda validar los demás listados y comportamientos pendientes del gestor, así como el manual recompilado. Issue #37: creación manual de releases acordada y documentada localmente, no implementada ni registrada remotamente en esta fase. Mantener las pruebas finales de instalación de versión anterior en otra ubicación y actualización a la última versión cuando terminen las issues.
- Solo documentación; sin cambios de código, pruebas, diseñador, credenciales ni repositorios remotos. Total esperado: 1409 pruebas; pendiente nueva ejecución en Windows.

## Issue #41 — Fase 2.3.3.6 (9 de diciembre de 2026)

- Base: fase 2.3.3.5 validada con 1407 pruebas correctas, cero errores y advertencias. El gestor tenía un catálogo pequeño, acciones dispersas y el principal quedaba visible.
- Gestor: distribución adaptable en ejecución con ubicaciones, buscador y destinos, muestras compactas y catálogo ampliado. Acciones de catálogo neutras y guardado destacado; pie común de acciones y estado. Se mantienen los nueve destinos de iconos, ayudas y selección múltiple. Se conservan los controles y eventos del diseñador, la lógica de guardado y los diálogos existentes.
- Principal: se oculta durante el diálogo modal del gestor y se restaura en finally al salir, incluso al cancelar. No se cierra ni se recrea; las preferencias se aplican solo al resultado OK. Se solicita mostrar el gestor en la barra de tareas y centrarlo en pantalla; comprobar este comportamiento en Windows.
- Dos pruebas estáticas adicionales (1409 previstas); se actualiza la comprobación previa del layout para la nueva distribución. Pendientes compilación y ejecución Windows, comprobación visual en ambos temas, DPI, alto contraste, redimensionamiento, nombres largos, ayudas, importación/exportación, cierre con cambios pendientes y restauración del principal. No se han modificado Designer.cs ni resx ni se han realizado operaciones remotas. Mantener las pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.5 (9 de diciembre de 2026)

- Base: fase 2.3.3.4, validada con 1397 pruebas correctas, cero errores y advertencias; botones principales confirmados en oscuro. Gestor de iconos mostraba botones rectangulares sin iconos y textos recortados en la barra del catálogo.
- Gestor: nueve acciones con recursos predeterminados existentes y personalizables, ayudas profesionales, forma compartida y paleta propia conservada. Las dos muestras también reutilizan la forma, sin sustituir sus imágenes dinámicas. Se reorganizan Importar, Exportar, Todos y Ninguno en dos filas en ejecución tras el escalado; el catálogo conserva su vista Tile. No se modifica la lógica de importación, exportación, asignación ni guardado. Los diálogos nativos existentes se mantienen.
- Diez casos adicionales (1407 previstos): nueve asociaciones de iconos y una comprobación estática de integración. Pendientes compilación y suite Windows, validación visual en ambos temas, DPI, alto contraste, ayudas, previsualización, importación/exportación y restauración. Sin cambios en Designer.cs, resx ni repositorios remotos. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.4 (9 de diciembre de 2026)

- Base: fase 2.3.3.3, validada en Windows con 1393 pruebas correctas, cero errores y advertencias; la captura confirma el analizador en oscuro. El formulario principal conserva botones rectangulares.
- Principal: los seis botones de acciones y los dos de repositorios reutilizan la forma, borde y estados del estilo compartido, junto con Cancelar operación cuando sea visible. La paleta existente y los acentos personalizados se aplican antes del estilo; no se cambia la disposición ni las acciones Git. El estilo se aplica al arrancar y al cambiar de tema; alto contraste conserva el borde rectangular.
- Se completan los tres iconos predeterminados y ayudas de Añadir, Quitar y Cancelar operación con recursos existentes y se actualiza la ayuda de Commit + Push para describir la subida pendiente. La ayuda cambia de tema también mediante el menú rápido. Sin cambios en Designer.cs, resx ni credenciales.
- Cuatro casos adicionales (1397 previstos): tres asociaciones de iconos/ayudas y una comprobación estática de integración. Pendientes compilación, ejecución en Windows y validación visual de ambos temas, cambio rápido, acento personalizado, estados deshabilitados, cancelación, cambio de repositorio, ayudas, DPI y diseñador. No se han ejecutado operaciones Git ni HTTP remotas. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.3 (9 de diciembre de 2026)

- Base: fase 2.3.3.2, validada en Windows con 1390 pruebas correctas, cero errores y advertencias; Auditoría muestra Diagnóstico y rejilla en oscuro. El analizador mostraba separadores discontinuos, botones antiguos y progreso blanco.
- Analizador: se eliminan pintores locales redundantes de cabecera, celdas, combos y botones; se reutilizan TemaConfiguracion, TemaControlesOscuro, rejilla e iconos existentes, con ayudas de las acciones y conservación del ajuste común tras cargar los hallazgos. No se modifica la lógica de análisis, filtrado ni correcciones.
- En ejecución y únicamente al abrir en oscuro sin alto contraste se oculta la barra nativa y se inserta en su posición un indicador indeterminado temático con doble búfer y temporizador de WinForms; se detiene al terminar/cancelar, ocultar o destruir el control y se libera al disponer. Claro y alto contraste conservan la barra nativa. No representa un porcentaje real. No se cambia el diseñador ni los recursos.
- Tres comprobaciones estáticas nuevas (1393 previstas); pendientes compilación y ejecución en Windows y validación visual de ambos temas, análisis activo, cancelación, cierre, alto contraste, ayudas, selección y ajuste manual. No se han ejecutado análisis ni operaciones remotas aquí. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.2 (9 de diciembre de 2026)

- Base: fase 2.3.3.1, validada en Windows con 1387 pruebas correctas, cero errores y advertencias; Actions muestra ID, workflow, estado y fechas completos. Auditoría mostraba una ruta de repositorio demasiado ancha y ocultaba Diagnóstico; cabeceras y desplegables claros en tema oscuro.
- Auditoría: límite automático de Repositorio de 280 unidades lógicas (96 DPI), sin limitar el ajuste manual. Diagnóstico recibe el espacio sobrante; si no cabe se conserva el desplazamiento horizontal. La rutina compartida conserva por defecto sus límites anteriores en los demás formularios. Rutas completas accesibles mediante ayudas de celdas recortadas; no se alteran registros ni exportación CSV.
- Se reutilizan TemaConfiguracion, TemaControlesOscuro y su rejilla; botones con iconos existentes y ayudas. Se conservan los DateTimePicker nativos: sus colores pueden depender de Windows, incluso con colores de calendario configurados. Sin cambios en Designer.cs, resx ni credenciales.
- Tres pruebas adicionales (1390 previstas): límite optativo, espacio de Diagnóstico y conexiones del formulario. Pendientes compilación y suite en Windows, comprobar los 608 registros, ambos temas, fechas, rutas largas, redimensionamiento manual, filtros, exportación y diseñador. No cerrar la issue hasta terminar la validación. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.1 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.3_ColumnasGlobales.zip`, validada en Windows con 1377 pruebas correctas, cero errores y advertencias. El usuario detecta ID, workflow, estado y fechas recortados en Actions pese a la rejilla y ayudas correctas.
- La rutina ya medía tras EndUpdate, pero clasificaba cualquier ColumnWidthChanged externo como ajuste manual, incluidas notificaciones nativas de inicialización. Se elimina esa clasificación indiscriminada: los ListView registran únicamente fin de arrastre y doble clic del separador de su propia cabecera, mediante WM_NOTIFY y estructura NMHDR compatible con x86/x64. Se mide al quedar visible y tras crear/recrear el handle; las anchuras programáticas no se bloquean como manuales. Jira registra cambios durante el gesto de ratón en cabecera. Releases y Tags remotos reutiliza la detección para su columna final; Etiquetas y Git Tags mantienen sus rutinas específicas.
- Se conserva el margen, el límite de textos excepcionales, el desplazamiento horizontal y el ajuste manual. No se modifican Designer.cs, resx, credenciales, operaciones Git ni HTTP. Diez casos adicionales (1387 previstos), incluidos ocho códigos de notificación, un caso de anchuras y una comprobación estática. Sin SDK .NET/WinForms disponible aquí: pendientes compilación, ejecución y confirmación de la causa mediante prueba visual Windows; comprobar Actions, arrastre/doble clic, cambio de tema, filtros, paginación, redimensionamiento y otros listados. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.2_ColumnasEtiquetas.zip` (1366/1366 pruebas, cero errores y advertencias); validación de etiquetas en ambos temas y desaparición del ToolTip confirmadas. GitHub Actions: consulta de `scorpio21/pruebas` con 1 workflow y 5 ejecuciones y de `scorpio21/HobitPc` con 0 workflows y 0 ejecuciones confirmadas.
- Revisión completa de listados WinForms con columnas: 19 formularios, 20 ListView en modo Details y 1 DataGridView. Se incorporan medidas por encabezado y contenido en 18 listados de 16 formularios; ajuste del espacio libre en la columna más útil, scroll si no cabe, anchuras manuales durante la sesión, ayudas para celdas recortadas y adaptación a fuente, DPI y tamaño. Se evita medir todo el listado de actividad por cada línea nueva. Se mantienen los ajustes específicos de Etiquetas y Git Tags y se adapta la última columna de Releases/Tags remotos al redimensionar. No se convierte la galería de iconos (View.Tile) en una tabla.
- GitHub Actions: ambos listados utilizan la rejilla temática existente y se ajustan tras consultar, paginar o filtrar. Se conservan las protecciones de borrado y la distinción de contador 0 frente a desconocido (`?`); cuatro casos HTTP simulados prueban totales de workflows/ejecuciones vacíos (200) y denegados (403). No se necesitan credenciales nuevas ni consultas remotas reales. La tabla Jira conserva su estilo propio y la ayuda nativa de celdas.
- Once pruebas nuevas (1377 previstas): cuatro de política de anchuras, cuatro de HTTP simulado y tres comprobaciones estáticas de formularios. Copia de fuentes de prueba en compilación normal, sin enlazar el diseñador. Ver `docs/RevisionColumnas.md` para el inventario y protocolo de validación. Pendientes compilación, suite y validación visual/funcional en Windows, apertura del diseñador sin asterisco y prueba de redimensionamiento. No cerrar la Issue #41 hasta confirmar resultados; mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.2 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.1_IconosEtiquetas.zip`, validada en Windows con 1364 pruebas correctas, cero errores y advertencias. Edición y eliminación de etiquetas verificadas por el usuario; recarga de 13 a 12 etiquetas confirmada.
- Etiquetas: rejilla temática existente, anchuras por contenido y encabezado incluyendo muestra de color, descripción ocupa el espacio restante con scroll horizontal si no cabe. Ajuste tras consultar, crear, editar o eliminar y al redimensionar. Ayuda temática para celdas recortadas; el cálculo común incluye el espacio de imágenes en la primera columna.
- Dos comprobaciones estáticas nuevas (1366 previstas). Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas. Pendientes compilación y suite Windows, validación visual en ambos temas, DPI, scroll, ayudas y diseñador; comprobar distinción de ausencia de Actions y errores de permisos antes del cierre. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.1 (9 de diciembre de 2026)

- Fase 2.3: compilación correcta sin advertencias; 1362 de 1364 pruebas correctas. Faltaban cuatro sugerencias de iconos y cinco destinos de botones dinámicos en la comprobación de catálogo.
- Se completan las sugerencias con recursos existentes y se verifica cada botón dinámico contra la fuente real de FrmGitHubLabels, conservando la igualdad exacta del catálogo y todas las pruebas. Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas. Total previsto: 1364; pendiente ejecutar en Windows y validar edición y borrado de etiquetas.


Fecha: 1 de diciembre de 2026. Versión: v1.0.9, issue #38, fase 1.5.7.

## Síntomas
Al abrir formularios en el diseñador de Visual Studio aparece un asterisco sin editar nada. Al cerrar solicita guardar .cs, .Designer.cs y .resx. Los hashes SHA-256 pueden permanecer idénticos antes y después de guardar. Las marcas de Git son independientes del asterisco del diseñador.

## Causa y solución
En la issue #34 se identificaron mediante IComponentChangeService.ComponentChanging notificaciones de cambio de txtCarpeta.Size provocadas por TableLayoutPanel. El control de altura fija usaba DockStyle.Fill. La corrección consistió en sustituirlo por anclaje horizontal:

```csharp
// Antes
 txtCarpeta.Dock = DockStyle.Fill;
// Después
 txtCarpeta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
```

Ajustar Location, Size y Margin cuando corresponda para conservar el diseño. No reemplazar indiscriminadamente DockStyle.Fill en paneles, listas o controles que deban llenar toda la celda. Mantener el dibujo personalizado y la inicialización de ejecución fuera del diseño cuando proceda.

## Aplicación a Jira
La fase 1.5.7 aplicó esta estrategia a 16 controles: FrmGestionJira (4), FrmIncidenciasJira (5), FrmConsultaJira (3), FrmCrearJira (3) y FrmEditarJira (1). El usuario confirmó el resultado con «perfecto». No se aportó todavía una salida nueva de compilación o pruebas de esta fase en esta conversación; la última salida confirmada fue de 1155 pruebas correctas, cero errores y advertencias, en fase 1.5.5.

Paquete: AOUpdate_v1.0.9_Issue38_Fase1.5.7_AnclajesJira.zip.

## Protocolo si reaparece
1. Revisar controles de altura fija dentro de TableLayoutPanel, especialmente TextBox y ComboBox de una línea con DockStyle.Fill.
2. Si no está clara la causa, registrar temporalmente ComponentChanging para identificar componente y propiedad; retirar el diagnóstico después.
3. Comparar hashes antes y después de abrir y guardar; git diff compara contra el commit, no necesariamente contra el estado inmediatamente anterior.
4. Verificar apertura y cierre sin asterisco ni solicitud de guardar, F5, redimensionamiento y temas claro/oscuro.
5. Ejecutar dotnet clean, dotnet restore AOUpdate.sln, dotnet build AOUpdate.csproj y dotnet test Tests/AOUpdate.Tests.csproj --framework net10.0. Conservar todas las pruebas y exigir cero errores y advertencias antes de commit/push.
6. Conservar la reparación anterior de recursos de pruebas: copias durante compilación en lugar de enlaces en el árbol del proyecto de pruebas.

## Referencias históricas
- Issue #34: https://github.com/scorpio21/AOUpdate/issues/34#issuecomment-7171542204
- Commit de solución: https://github.com/scorpio21/AOUpdate/commit/6438d0608c207f0c04db8e690d0a13885fbb3871
- Issue #38: https://github.com/scorpio21/AOUpdate/issues/38

## MSB3577: recursos duplicados de FrmAOgodot (issue #39, fase 1.2)

Visual Studio creó `Forms/FrmAOgodot/FrmAOgodot.Estadisticas.resx`, sin entradas `data` ni `metadata`. Al asociarlo a la misma clase parcial que el recurso principal, MSBuild generó dos salidas `AOUpdate.FrmAOgodot.resources`. El archivo accidental no estaba versionado. Su eliminación manual restauró la compilación, con 1189 pruebas correctas y cero errores y advertencias (2 de diciembre de 2026).

Protección preventiva: en AOUpdate.csproj se aplica `<EmbeddedResource Remove="Forms\FrmAOgodot\**\*.resx" />`. La carpeta contiene exclusivamente clases parciales del formulario principal y no recursos legítimos. Se conserva la asociación `SubType=Code` de esas clases y el recurso auténtico `Forms/FrmAOgodot.resx`. Si alguna vez se necesita un recurso legítimo en esa carpeta, habrá que revisar expresamente la exclusión. No eliminar otros .resx ni ignorarlos globalmente.

Para reproducir la protección, con Visual Studio cerrado, copiar temporalmente el recurso vacío de FrmGitHubReleasesTags al nombre accidental anterior (solo si no existe), compilar y retirar la copia de prueba. Abrir únicamente el archivo principal FrmAOgodot.cs como diseñador, no sus clases parciales. Comprobar los nueve formularios de fase 1.1, y ejecutar las 1191 pruebas previstas. Las dos pruebas nuevas verifican la estructura del proyecto y los recursos de formularios reales; la compilación con un recurso accidental y la validación visual requieren Windows.


## FrmStash (fase 1.2.1)

Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Validado por el usuario en Visual Studio: ya no aparece el asterisco. Compilación correcta y 1191/1191 pruebas superadas, sin errores ni advertencias. Sin cambios en operaciones Git ni pruebas.


## MSB3577: reincidencia y diagnóstico confirmado (2 de diciembre de 2026)

Tras la fase 1.2.1, Visual Studio generó otro recurso vacío: `Forms/FrmAOgodot/FrmAOgodot.GitLab.resx`. La exclusión `EmbeddedResource Remove` no bastó. Se añadió además, en el primer PropertyGroup, la siguiente propiedad, conservando las exclusiones existentes:

```xml
<DefaultItemExcludes>$(DefaultItemExcludes);Forms/FrmAOgodot/**/*.resx</DefaultItemExcludes>
```

El error persistió porque Visual Studio había añadido una inclusión explícita posterior en AOUpdate.csproj:

```xml
<EmbeddedResource Include="Forms\FrmAOgodot\FrmAOgodot.GitLab.resx" />
```

### Diagnóstico y reparación verificados

1. Cerrar Visual Studio y listar los recursos con `Get-ChildItem Forms -Recurse -Filter "FrmAOgodot*.resx"`.
2. Ejecutar `dotnet msbuild AOUpdate.csproj -getItem:EmbeddedResource > recursos.txt` y `dotnet msbuild AOUpdate.csproj -getProperty:DefaultItemExcludes`. El JSON confirmó que el recurso principal procedía del SDK y el accidental del propio AOUpdate.csproj (`DefiningProjectFullPath`).
3. Retirar únicamente la inclusión explícita accidental del .csproj. Mantener ambas exclusiones y el recurso auténtico `Forms/FrmAOgodot.resx`. Conservar también `docs/Manual.txt`.
4. Compilar manteniendo temporalmente el archivo accidental en disco: compilación correcta y 1191/1191 pruebas.
5. Tras la comprobación posterior del diseñador, la compilación volvió a ser correcta y `Select-String -Path AOUpdate.csproj -Pattern 'EmbeddedResource Include'` mostró únicamente la inclusión legítima del manual.
6. Confirmar que el .resx accidental carece de entradas reales `data` y `metadata`; eliminar únicamente ese archivo. Ejecutar clean, build y test: compilación correcta, 1191/1191 pruebas, cero errores y advertencias. Revisar git diff y retirar recursos.txt del árbol de trabajo antes del commit.

### Limitación pendiente

Las exclusiones protegen frente a recursos incorporados automáticamente, pero no garantizan impedir una inclusión explícita posterior creada por Visual Studio. No se ha demostrado que el diseñador no vuelva a generar el problema. No abrir las clases parciales como formularios; utilizar el diseñador del archivo principal. Si reaparece MSB3577, repetir el diagnóstico anterior antes de modificar o eliminar archivos. No confundir las pruebas independientes correctas con una compilación correcta de AOUpdate.csproj.

Estado: reparación comprobada; issue #39 permanece abierta para la fase 2 (borrado seguro de releases y tags).

## Regla de continuidad — v1.0.10

Conservar el protocolo de anclajes y recursos descrito arriba al trabajar en las siete issues abiertas. La fase 0 solo modifica metadatos de versión y documentación, además del User-Agent de comprobación del token; no altera archivos Designer.cs o resx. Es obligatoria la comprobación real del diseñador en Windows antes de validar la fase. Tras terminar las siete issues, realizar las cuatro pruebas de instalación y actualización enumeradas en `mejoras_issues.md`, aunque el número de versión sea distinto.

## Continuidad — Issue #42, fase 1.1

Fase 0: 1218 pruebas correctas y commit/push confirmados por el usuario. La fase 1.1 cambia únicamente lógica de credenciales, User-Agent, pruebas y documentación; ningún Designer.cs ni resx. Mantener el protocolo de comprobación visual y las cuatro pruebas finales de instalación y actualización.

## Continuidad — Issue #42, fase 1.2

Fase 1.1 validada: 1221 pruebas, commit/push confirmado. Fase 1.2 solo cambia lógica de presentación de permisos, ocultamiento de credenciales, pruebas y documentación. Sin modificaciones de Designer.cs ni resx. Validación Windows pendiente (1225 pruebas previstas). Mantener las cuatro pruebas finales de instalación y actualización.

## Continuidad — Issue #42, fase 1.3

Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.


## v1.0.10 — Issue #42, fase 1.4.1

Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.


## v1.0.10 — Fase 1.4.2

Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues. Los nuevos cuadros de nombre del formulario de creación usan anclaje horizontal; no se agregan controles de interfaz dinámicamente. Revisar asteriscos espontáneos al abrir y cerrar ambos diseñadores. Los archivos .resx se mantienen intactos.


## Fase 1.4.2a — Catálogo de iconos

Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

## FrmConfiguracion (issue #42, fase 1.4.2b)

Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

## Confirmación posterior — FrmConfiguracion y FrmCrearRepoGitHub (4 de diciembre de 2026)

La fase 1.4.2b fue compilada y probada en Windows: 1237/1237, cero errores y advertencias. Las capturas posteriores muestran ambos diseñadores abiertos sin asterisco involuntario. La corrección localizada de alturas de TextBox (27 a 23 px) y etiqueta (25 a 21 px) en FrmConfiguracion queda validada para el síntoma observado; no se aisló una causa única mediante ComponentChanging. En paneles de posición fija, comprobar alturas nativas y solapamientos antes de aplicar cambios de anclaje propios de TableLayoutPanel. No se confirmó expresamente el cierre sin solicitud de guardado; si reaparece, seguir el protocolo de diagnóstico previo. Ambos temas fueron confirmados por el usuario antes de esta corrección; el borde del token aparece completo en la prueba posterior. Push de 1.4.2b confirmado por el usuario.


Issue #41, fase 2.1: solo servicio y pruebas; no se modifican Designer ni resx. Mantener el protocolo de comprobación al incorporar el formulario en fase 2.2.

## Issue #41 — Fase 2.2

Nuevo FrmGitHubLabels: controles declarados en Designer.cs, recursos .resx y asociaciones explícitas; cuadros de texto de 23 px, anclajes y sin TableLayoutPanel. Inicialización de servicios, temas e iconos exclusivamente en constructor de ejecución. Pendiente comprobar apertura y cierre sin asterisco en Visual Studio y ambos temas.

## Issue #41 — Fase 2.2.1

Diagnóstico HTTP 403 limitado al servicio de etiquetas, pruebas y documentación. Sin modificaciones de Designer.cs ni resx; se reutiliza el ToolTip del estado. Pendiente comprobar apertura/cierre del diseñador y ambos temas en Windows, así como las 1250 pruebas previstas.


## Issue #41 — Fase 2.2.2 (6 de diciembre de 2026)

- Base: fase 2.2.1, 1250/1250 pruebas correctas confirmadas en Windows; persiste HTTP 403 después de guardar permisos de AuPrueba. ToolTip aparece lejos del formulario.
- Diagnóstico tras rechazo de creación: GET /user y GET /repos/{owner}/{repo} con el mismo PAT del POST; cuenta, estado HTTP y permisos de repositorio orientativos, no equivalentes al permiso Issues del PAT. Huella SHA-256 truncada a 16 caracteres hexadecimales; no se muestra el secreto. No se repite el POST ni se cambian credenciales.
- ToolTips de estado y credencial anclados al puntero y al área de trabajo de su monitor, con escala DPI; otros ToolTips conservan su comportamiento. Sin cambios en Designer.cs ni resx. Comprobar ambos temas, varios monitores y apertura/cierre del diseñador.
- Centralización: se conserva ConfigGit como origen habitual y se indica Configuración > Seguridad para el nombre. La edición central del secreto y migración de consumidores quedan pendientes; no se elimina la credencial separada ni se alteran protecciones de mantenimiento.
- Tres casos de prueba nuevos (1253 previstos). Compilación, suite y prueba funcional pendientes en Windows; no se ha resuelto aún el 403. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41, fase 2.2.3 — ayuda duplicada y credenciales

Los rótulos de estado y credencial de FrmGitHubLabels desactivan AutoEllipsis únicamente en ejecución para evitar su ToolTip nativo. Se conserva la ayuda anclada profesional. El diálogo modal de edición del PAT se crea en ejecución desde el botón existente de Seguridad; no se cambia la geometría ni los recursos de los formularios del diseñador. Pendiente comprobar apertura/cierre sin asterisco, ambos temas, escala DPI y monitores en Windows.

## Issue #41 — Fase 2.2.4

Prueba de escritura y diálogos de resultado construidos en ejecución; no se modifican Designer.cs ni resx. Verificar apertura y cierre del diseñador, ambos temas y escala DPI en Windows.

## Issue #41 — Fase 2.2.5 (6 de diciembre de 2026)

- Base: 1260 pruebas correctas y compilación sin errores ni advertencias confirmadas. PowerShell reprodujo el 403 con el PAT anterior y creó una etiqueta con AOUpdate_Principal; el usuario confirmó también creación desde AOUpdate. No se conoce el motivo exacto de la autorización anterior.
- Diálogos de credenciales: propietario visualmente oculto mediante opacidad durante el modal y restaurado en finally; centrado respecto al propietario, altura según texto con límite y desplazamiento, foco inicial en Aceptar o Cancelar (confirmaciones), sin selección inicial. No se pierde configuración pendiente ni se modifican Designer.cs o resx.
- Token único: ampliar en GitHub solo los repositorios y permisos necesarios: Issues, Contents, Actions, Pull requests (escritura según funciones); Administration escritura solo si se requiere crear/administrar repositorios; Workflows solo si se modifican archivos de workflow. Mantener Metadata lectura. Validar funciones antes de quitar explícitamente el PAT separado local; no revocar credenciales ni cambiar su prioridad automáticamente. Git CLI y otros proveedores conservan su autenticación.
- Dos pruebas estáticas adicionales (1262 previstas). Pendientes compilación y suite Windows, centrado/DPI, ambos temas, diseñador, ToolTip y validación de mantenimiento con el nuevo PAT. Eliminar manualmente la etiqueta temporal de PowerShell en pruebas. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.6 (6 de diciembre de 2026)

- Base: fase 2.2.5 validada con 1262 pruebas correctas, sin errores ni advertencias. El usuario amplió los permisos del PAT principal y confirmó creación/eliminación de etiqueta temporal (HTTP 201/204); el PAT separado devolvió 403. No se conoce el motivo exacto del rechazo del PAT antiguo.
- GitHub Actions y Releases/Tags pasan a usar el PAT principal de ConfigGit para lectura y escritura; el catálogo de Releases/Tags usa la misma credencial que la operación. Etiquetas mantiene el mismo origen. Las protecciones, confirmaciones, cancelación y auditoría existentes no se modifican. No hay alternativa automática en caso de ausencia o fallo del PAT principal.
- Pull Requests de GitHub y consulta de Issues en el commit cargan el PAT principal; las ediciones manuales en estos dos formularios son temporales. GitLab conserva su almacén por servidor. Se conserva el almacén antiguo de GitHub para revisiones y el PAT separado de mantenimiento sin borrarlos ni revocarlos. Crear/conectar repositorio conserva su opción explícita de guardar el PAT principal. Git CLI, Jira y Bitbucket no cambian su autenticación.
- Seguridad identifica el PAT separado como respaldo de diagnóstico: comprobarlo no usa el principal ni modifica la selección operativa. Gestionar token > Comprobar añade lecturas de Actions, Releases y Tags para el repositorio indicado; no acredita escritura. Probar ambos conserva la prueba explícita limitada a scorpio21/pruebas. Los cambios de textos y ayudas son de ejecución; Designer.cs y resx intactos.
- Tres pruebas de integración estática adicionales (1265 previstas); se actualiza la prueba de selección de credencial para el nuevo comportamiento. Pendientes compilación y suite Windows, temas, ToolTips, diálogos, diseñador y comprobación funcional del principal en Actions, Releases, Tags, Issues, Pull Requests y creación de repositorios. No retirar credenciales anteriores hasta confirmar esas funciones. Mantener las cuatro pruebas finales de instalación y actualización tras todas las issues.



## Issue #41 — fase 2.2.7

Base validada: 1265 pruebas. Los selectores y el ajuste visual se crean solo en el constructor de ejecución con parámetros; no se modifican Designer.cs ni resx. Conservar anclajes originales y verificar diseñador sin asteriscos en Windows. Tres nuevas pruebas previstas (1268); compilación y validación visual pendientes.

## Issue #41 — fase 2.2.8

Base validada: 1268 pruebas. Los dos selectores reciben nombres estables en ejecución y destinos de iconos independientes. Se amplía la copia de fixtures de prueba durante compilación, sin enlaces de diseñador. Designer.cs y resx intactos. Pendiente verificar 1270 pruebas y diseñador en Windows.

## Issue #41 — Fase 2.2.9 (7 de diciembre de 2026)

- Base: 1270 pruebas correctas, ambos temas y guardado de etiquetas y asignados de la Issue #41 confirmados por el usuario.
- Selectores con búsqueda local por nombre, contador de visibles y seleccionados, conservación de marcas ocultas por el filtro y altura ajustada al catálogo con límite y desplazamiento. Aplicar sigue modificando únicamente el campo local; Cancelar no lo cambia.
- Iconos personalizables para Aplicar selección y Cancelar, reutilizados en ambos selectores; ayudas profesionales para búsqueda y acciones. Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas.
- Dos casos adicionales de catálogo de iconos (1272 pruebas previstas). Pendientes compilación, suite y comprobación visual en Windows, especialmente filtrado con marcas ocultas, DPI y catálogos grandes. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.10 (7 de diciembre de 2026)

- Base validada por el usuario: 1272 pruebas correctas, ambos temas, filtrado de etiquetas y persistencia de marcas. ToolTips visibles y bien posicionados.
- Iconos predeterminados y personalizables para Subir cambios (8), selector de Issue (2), Detalles (4) y Comentarios (6). Los iconos de visibilidad del PAT mantienen su comportamiento independiente. Se agregan ayudas profesionales y estilo de Configuración en ejecución; se ajustan anchos de botones sin cambiar el diseñador.
- 20 casos de catálogo adicionales (1292 pruebas previstas); se amplía la comprobación de destinos dinámicos. Sin cambios en Designer.cs, resx, credenciales ni operaciones GitHub. Pendiente compilación y validación visual en Windows, especialmente DPI, anchos y botones deshabilitados. Mantener las cuatro pruebas finales de instalación y actualización tras todas las issues.


## Issue #41 — Fase 2.2.11 (7 de diciembre de 2026)

- Base: 1292 pruebas correctas y compilación sin errores ni advertencias; usuario confirmó visualmente Subir cambios, selector, detalles y comentarios de Issues.
- Los seis botones principales reciben iconos predeterminados de recursos existentes, ayudas profesionales y vista previa del icono original en el Gestor de iconos. Las preferencias existentes conservan prioridad; si faltan o no se pueden cargar se utiliza el predeterminado. Actualizar deja de duplicar el símbolo de recarga al mostrar imagen. Se mantienen los otros tres destinos principales sin cambios de icono predeterminado.
- Seis casos de catálogo adicionales (1298 pruebas previstas). Sin cambios en Designer.cs, resx, credenciales ni operaciones Git. Pendiente compilación y suite en Windows, validación de ambos temas, DPI, ayudas, personalización/restauración y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.12 (7 de diciembre de 2026)

- Base 2.2.11.1: 1298 pruebas correctas, cero errores y advertencias; usuario valida ToolTips de ventana principal. La API devolvió cero PR en AOUpdate y pruebas.
- Revisión de cambios: siete destinos existentes reciben iconos predeterminados personalizables (incluido eliminar token GitLab). Estilo común de Configuración y ayudas profesionales. El control de mostrar/ocultar token conserva su imagen funcional. GitHub muestra una etiqueta legible en vez de un CheckBox deshabilitado; GitLab mantiene su CheckBox y DPAPI independiente. Sin cambios en lógica API, Designer.cs, resx ni credenciales.
- Siete casos de catálogo adicionales: 1305 pruebas previstas. Pendiente compilación y validación visual en Windows, cambio de proveedor, DPI, personalización, diseñador y consulta de una PR real. No se crea ninguna PR automáticamente. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.12.1 (7 de diciembre de 2026)

- Base: 1305 pruebas correctas, cero errores y advertencias; usuario confirma iconos y legibilidad del PAT en ambos temas, pero el estado inferior se corta.
- FrmSolicitudesRevision separa el estado de la fila de botones en ejecución, con ancho completo, altura según texto y fuente y ajuste al redimensionar. Los botones pueden saltar de línea. No se modifica Designer.cs, resx, API ni credenciales.
- Una prueba estática adicional (1306 previstas). Pendientes compilación y suite Windows, validación visual en ambos temas, tamaño mínimo y DPI, diseñador y consulta de una PR real. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.13 (7 de diciembre de 2026)

- Base 2.2.12.1: 1306 pruebas correctas, cero errores y advertencias, corrección visual confirmada. La prueba de una rama nueva mostró error 128 por ausencia de upstream después de crear el commit local.
- Commit + Push ofrece publicar en origin una rama local sin seguimiento y con commit, previa confirmación (No por defecto). Usa referencias completas, sin force, sin tags adicionales ni push recursivo de submódulos. No reemplaza un upstream configurado. Si no hay cambios locales, permite publicar una rama pendiente sin crear otro commit. Las ramas con seguimiento conservan el flujo habitual.
- FrmErrorGit aplica tema común y nativo, ajuste de línea, foco inicial en Cerrar, iconos personalizables y ayudas en ambos botones. Designer.cs y resx intactos. Sin cambios de credenciales.
- Seis casos de prueba nuevos (1312 previstas): integración Git local, argumentos y catálogo. Pendiente compilación y suite Windows, publicación real en pruebas, cancelación, validación visual y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.14 (7 de diciembre de 2026)

- Base 2.2.13 validada con 1312 pruebas, cero errores y advertencias; rama de prueba publicada y PR #1 consultada en AOUpdate. Sin cambios remotos en esta fase.
- Revisión de cambios carga el catálogo GitHub paginado al abrir, permite recargar, autocompletar y seleccionar repositorios públicos (verde) y privados (rojo), y preselecciona el origen GitHub del repositorio local activo. Conserva entrada manual y credencial independiente para GitLab. Se usa el PAT de la consulta sin recurrir al respaldo, se cancela la carga y se invalidan resultados al cambiar filtros o credencial.
- Confirmación de publicación de rama con tema, iconos personalizables y ayudas; Cancelar es el foco y acción predeterminada. Se mantiene la publicación sin force push. Los controles nuevos se construyen en ejecución, sin modificar Designer.cs ni resx.
- Cuatro casos de prueba nuevos (1316 previstas). Pendientes compilación y suite Windows, ambos temas, catálogo y cambio de proveedor, cancelación, personalización y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.15 (7 de diciembre de 2026)

- Base 2.2.14 validada: 1316 pruebas, cero errores y advertencias; PR #1 de pruebas y publicación de comentario confirmadas por el usuario.
- Detalle y editor de revisión usan los temas común y nativo, ocho destinos de iconos (seis existentes y dos de confirmación), ayudas y mensajes inferiores en fila adaptable. El estado ya no indica solo lectura cuando hay PAT; disponer de PAT no acredita permiso de escritura.
- Confirmación propia antes de publicar, aprobar o solicitar cambios; Cancelar por defecto, sin POST al cancelar y sin reintentos automáticos. GitHub y GitLab conservan la lógica y credenciales anteriores. Los avisos nativos de error/validación se conservan.
- Once casos de prueba nuevos (1327 previstas). Pendientes compilación y suite Windows, validación de ambos temas, DPI, diseñador, cancelación, publicación y personalización. Sin modificaciones remotas en esta fase. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.16 (8 de diciembre de 2026)

- Base exclusiva: `AOUpdate_v1.0.10_Issue41_Fase2.2.15_DialogosRevision.zip`, validada en Windows con 1327 pruebas, cero errores y advertencias. PR abierta y cerrada, comentario, Actions (tres ejecuciones antiguas eliminadas y cinco conservadas), y protección de releases/tags comprobadas por el usuario. La aceptación del borrado de logs no acredita su ausencia independiente.
- Releases y tags: anchuras automáticas por encabezado y contenido de cada página, redimensionamiento manual, desplazamiento horizontal cuando no caben todas las columnas y ayuda temática para celdas recortadas. El estado inferior dispone de ayuda anclada. El resto de listados queda para una fase independiente.
- Confirmaciones y resultados reutilizan la vista temática de mantenimiento con ajuste de texto, iconos personalizables existentes, ayudas y Cancelar por defecto. La confirmación se lleva al hilo UI; al cancelar se conserva inventario, página y selección. Tras una operación no cancelada se exige actualizar el inventario antes de repetir. No se altera Designer.cs ni resx.
- Se mantiene el criterio original: release latest de GitHub, estable más reciente por fecha de publicación e inmutables protegidas; tags asociados a cualquier release protegidos. Los mensajes distinguen latest y fecha. No se añade orden semántico de versiones ni se debilita ninguna protección; la comprobación completa se repite antes de DELETE.
- Cinco casos nuevos (1332 pruebas previstas): una regresión de protección por fecha con numeración invertida y cuatro comprobaciones estáticas del código de formularios. Pendientes compilación y ejecución en Windows, validación de diálogos, DPI, celdas recortadas, cancelación, borrado real de la prerelease de prueba y su tag, personalización y diseñador. No se modifican credenciales ni repositorios remotos. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.16.1 (8 de diciembre de 2026)

- Base: ZIP adjunto `AOUpdate(20261208-130501).zip`, con fase 2.2.16 validada en Windows: 1332 pruebas correctas, cero errores y advertencias. El usuario confirma los diálogos temáticos y la conservación del inventario al cancelar; detecta discontinuidad de separadores y ayudas que permanecen al ocultar/cerrar ventanas.
- `AyudaEmergente`: oculta ayudas y detiene esperas propias al desactivar, ocultar o cerrar el formulario, deshabilitar/ocultar el control, pulsarlo o destruir su handle. Se valida visibilidad, estado y foco antes de mostrar; se desvinculan eventos y liberan temporizadores al disponer la ayuda. Se conserva el tiempo de lectura de 9000 ms, no es necesario acortarlo para cerrar una ayuda huérfana.
- Releases y Tags: se activa la rejilla nativa durante la ejecución; el pintado oscuro de listas con rejilla repone separadores verticales y horizontales en las celdas dibujadas. El tema claro conserva el dibujo nativo. No se altera la política de protección, paginación, anchuras, credenciales ni operaciones remotas. La rejilla no se activa indiscriminadamente en otros listados.
- Tres comprobaciones estáticas nuevas (1335 pruebas previstas). Fixtures de fuentes copiadas al compilar, sin enlazar recursos ni diseñadores en el IDE. Pendientes compilación y suite Windows, validación visual de rejilla/selección/scroll/DPI, ayudas al cerrar y cambiar de ventana, comprobación del diseñador y borrado de la prerelease de prueba y su tag. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.2 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.1_RejillaToolTips.zip`, validada en Windows con 1335 pruebas correctas, cero errores y advertencias. El usuario confirma borrado independiente de prerelease y tag remoto, y detecta inventario vacío tras ambos borrados y rejilla excesivamente clara.
- Releases y Tags: recarga automática con la misma credencial y bloqueo de operación, sin reintentar escrituras. Si una página queda vacía se retrocede hasta una página válida. Cancelar conserva inventario; si la recarga falla, se identifican los datos como obsoletos y se deshabilitan nuevas eliminaciones y paginación hasta consultar. Se conserva el resultado y la auditoría del borrado.
- Rejilla oscura: se desactiva la rejilla nativa blanca únicamente en los listados que optan por el nuevo pintor; se utiliza gris RGB(65,75,88) tanto en celdas como en el área vacía. Tema claro y alto contraste conservan rejilla nativa. Sin cambios en Designer.cs, resx, credenciales o protección de releases/tags.
- Tres comprobaciones estáticas nuevas: 1338 pruebas previstas, pendientes de compilación y ejecución en Windows. Validar visualmente scroll, selección, DPI, recarga y fallo de red; mantener las pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.16.3 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.2_RecargaRejilla.zip`, validada en Windows con 1338 pruebas correctas, cero errores y advertencias. El usuario observa fondo blanco durante operaciones Git Tags, separadores discontinuos y diálogos nativos.
- Gestión de Git Tags: temas comunes, rejilla temática, anchuras por contenido y ayudas de celdas recortadas. El ListView permanece habilitado durante Git para evitar el fondo nativo de control deshabilitado; los botones de operación y sus manejadores bloquean nuevas acciones mientras existe una operación. Se conservan las confirmaciones y comandos Git originales.
- Siete botones existentes con icono predeterminado y dos destinos independientes para los diálogos temáticos de aviso y confirmación; Cancelar por defecto, texto ajustado y sin selección inicial. ToolTips profesionales. No se modifican Designer.cs ni resx.
- Doce casos nuevos de comprobación estática y catálogo (1350 pruebas previstas). Pendientes compilación y suite Windows, validación de ambos temas durante operaciones, confirmaciones, DPI, personalización y diseñador. Comprobar publicación del tag temporal antes de borrarlo desde mantenimiento remoto y verificar recarga automática. No se modifica ningún repositorio ni credencial. Mantener pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.4 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.3_GitTags.zip`, validada en Windows con 1350 pruebas correctas, cero errores y advertencias. El usuario confirma los iconos y observa SHA vacíos y espacio sobrante a la derecha del listado de Git Tags.
- `FrmTags`: consulta local mediante `git for-each-ref` con tipo y SHA del objeto directo y del destino de tags anotados; resuelve tags anidados mediante `rev-parse --verify refs/tags/<nombre>^{commit}`. No presenta el SHA de un objeto tag/blob/tree como si fuera un commit. Conserva el estado de publicación y las operaciones Git existentes. El guion se reserva para referencias sin commit resoluble.
- Las tres columnas se conservan: Tag y Publicado en origin ajustadas al contenido; Commit ocupa el espacio restante y mantiene ancho suficiente para el SHA, con desplazamiento horizontal cuando no cabe. Ajuste en ejecución al redimensionar, ayudas de celdas existentes y rejilla temática intacta. Sin cambios en Designer.cs ni resx.
- Cuatro pruebas nuevas (1354 previstas): tres de análisis de referencias y una comprobación estática del formulario. Comprobada la salida de Git con tags ligeros y anotados en repositorio temporal local; pendientes compilación y suite Windows, validación visual en ambos temas, DPI, scroll y diseñador. Pendiente comprobar recarga automática al borrar el tag remoto temporal. Sin cambios remotos ni de credenciales. Mantener pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.17 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.4_SHA_Tags.zip`, validada en Windows con 1354 pruebas correctas, cero errores y advertencias. En Gasolina, rama main con seguimiento, un commit adelantado y árbol limpio, Commit + Push no ofrecía subirlo.
- La ruta sin cambios ahora consulta el upstream real y la divergencia local, ofrece subir los commits existentes sin crear otro commit, y reutiliza la confirmación temática con iconos y Cancelar por defecto. Se comprueba de nuevo el plan después de confirmar. Push explícito del SHA a la rama remota de seguimiento, sin force, sin tags adicionales ni submódulos; conserva auditoría y no modifica upstream existente. Si está atrasada/divergente, no ofrece la subida; si no hay seguimiento válido, informa, manteniendo el flujo anterior de publicación inicial en origin. El conteo usa referencias locales y Git rechazará un remoto no fast-forward.
- Cuatro pruebas de integración nuevas (1358 previstas). Comprobados los comandos Git de consulta y push explícito en un remoto local temporal; compilación y suite .NET/WinForms pendientes de Windows. Sin cambios en Designer.cs, resx ni credenciales. Pendientes validación de Gasolina y prueba de recarga remota del tag temporal; conservar pruebas finales de instalación y actualización.


## Gestión de etiquetas (Issue #41, fase 2.3)

Los nuevos botones y el editor se crean solo en el constructor de ejecución tras EnDisenador; se conservan Designer.cs y resx. Pendiente comprobar apertura y cierre sin asterisco en Visual Studio.
