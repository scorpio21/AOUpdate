## v1.0.5 - En desarrollo

### Issue #25 — Fase 5: aviso de renovación manual sin repeticiones (23-11-2026)

- El aviso preventivo de GitHub (14 días o menos) pregunta si se desea revisar el token y selecciona su campo al aceptar, tanto en Pull Requests como en GitHub Issues.
- El aviso no se repite para la misma fecha dentro de una ventana, salvo que se cambie manualmente el token. No se guarda la fecha ni se cambia ninguna credencial sin confirmación.
- Se conservan los botones con monitos y los archivos `.Designer.cs`.
- Cinco pruebas automatizadas nuevas para el control de avisos duplicados, restablecimiento y fechas equivalentes.
- No se renuevan automáticamente tokens PAT; su sustitución sigue siendo manual y explícita.

### Issue #25 — Fase 4: avisos de caducidad en GitHub Issues (23-11-2026)

- «Commit + Push → Consultar Issue» y «Ver abiertas» muestran el aviso preventivo cuando GitHub comunica que el token vence en 14 días o menos.
- Se utiliza la cabecera HTTP de la respuesta existente, sin peticiones adicionales, sin almacenar fechas ni modificar credenciales.
- Los avisos no se muestran en consultas anónimas ni en respuestas HTTP fallidas; la lista paginada conserva la fecha de vencimiento más próxima.
- Se añaden seis pruebas para consulta y listado, con token válido, consulta anónima y errores HTTP simulados.
- No se cambian los archivos `.Designer.cs` ni el comportamiento de los monitos.

### Issue #25 — Fase 3: aviso preventivo de vencimiento GitHub (23-11-2026)

- La consulta de Pull Requests de GitHub interpreta la cabecera HTTP `GitHub-Authentication-Token-Expiration` únicamente en respuestas correctas con token.
- Avisa si GitHub comunica que quedan 14 días o menos para el vencimiento, sin nuevas peticiones ni almacenamiento de fechas o credenciales.
- El aviso no renueva tokens: el usuario debe generar uno nuevo y sustituirlo manualmente. Sin cabecera no se supone fecha de caducidad.
- No cambia GitLab, Jira ni los formularios `.Designer.cs`. Pruebas nuevas para fechas válidas/invalidas y umbrales.
- Compilación y pruebas verificadas posteriormente en Windows.

### Issue #25 — Fase 2: recuperación de credenciales en GitHub Issues (23-11-2026)

- «Commit + Push» ahora ofrece revisar el token cuando la consulta o el listado de incidencias recibe HTTP 401/403 con credencial introducida.
- El aviso selecciona el campo del token para sustituirlo manualmente; no reintenta automáticamente operaciones ni modifica los tokens guardados.
- GitHubIssueLookup adjunta el código HTTP a sus excepciones de autenticación sin cambiar el tipo de excepción público ya utilizado.
- El diagnóstico utiliza exclusivamente el código HTTP de la excepción; no interpreta textos ni confunde HTTP 429/404 con caducidad.
- Añadidas pruebas del diagnóstico y de la consulta; se mantienen los monitos, los iconos y todos los archivos `.Designer.cs` anteriores.

### Issue #25 — Ajuste visual de botones de token (23-11-2026)

- Los iconos del monito se ajustan a 26 × 26 para evitar recortes en los botones de GitHub/GitLab y Jira.
- Se centra verticalmente el campo de token en los formularios de revisión y consulta Jira.
- El diálogo «Commit + Push» incorpora monito para mostrar/ocultar y botón «Copiar» en el token de GitHub Issues.
- Los controles siguen definidos en los archivos `.Designer.cs`; no cambia el almacenamiento ni el cifrado de tokens.

### Issue #25 — Iconos de mono para mostrar y ocultar tokens

- Sustituido el símbolo de ojo por dos imágenes de mono (ojos tapados/descubiertos) en GitHub/GitLab y Jira.
- Integradas como `byte[]` en `Properties/Resources.resx`, sin depender de rutas externas en ejecución.
- Se mantiene el diseñador WinForms y la gestión actual de credenciales sin cambios.

### Issue #25 — Mostrar y copiar tokens en GitHub/GitLab y Jira (fase 1)

- Botones «👁» y «Copiar» junto al campo de token en el visor de solicitudes GitHub/GitLab y en Consultar Jira.
- El token permanece oculto por defecto; mostrarlo no lo guarda ni lo modifica.
- La copia utiliza el portapapeles de Windows y avisa de su carácter sensible; no se registra en logs.
- Controles integrados en los respectivos `.Designer.cs` para edición visual en Visual Studio.

### Issue #25 — Diagnóstico y sustitución manual de tokens (fase 1)

- Clasificación compartida de HTTP 401 y 403 por código real, sin inferir expiración a partir de mensajes o de HTTP 404/429.
- Avisos para revisar credenciales en el visor de solicitudes GitHub/GitLab y en la consulta de Jira Cloud, con foco en el campo de token tras la confirmación.
- Los tokens GitHub/GitLab recordados en ese visor se guardan mediante DPAPI solamente después de una consulta correcta, para no sobrescribir una credencial válida por otra rechazada.
- Jira Cloud conserva el almacenamiento opcional tras una consulta correcta; el error HTTP de Jira incluye ahora su código en la excepción.
- Pruebas unitarias del diagnóstico HTTP. Sin renovar tokens ni cambiar el cifrado existente; otras pantallas quedan para fases posteriores.

### Documentación — aclaraciones de GitHub Issues y comentarios Jira (23-11-2026)

- Aclarado que la consulta de GitHub Issues admite repositorios públicos sin token y privados con autenticación autorizada.
- Actualizada la guía de comentarios Jira: lectura, publicación, edición y eliminación de comentarios propios con comprobación de autoría y confirmación.
- Se conserva el historial de fases anteriores en CHANGELOG; estas aclaraciones describen las capacidades actuales.

### Revisión final de integración de incidencias — Issue #29 (23-11-2026)

- Comprobado en GitHub el cierre automático de la Issue #32 al publicar en `main` el commit `09dc3fc` con `Fixes #32`.
- Confirmado que `Refs #N` vincula el commit sin solicitar el cierre; `Refs AO-N` en Jira solo referencia la clave y no modifica el estado de Jira automáticamente.
- Documentación reorganizada: resumen funcional de GitHub Issues y Jira, advertencia sobre el cierre automático y corrección de notas antiguas que seguían diciendo «pendiente de validar».
- Se mantiene la Issue #29 abierta hasta ejecutar la comprobación final de la versión actual y confirmar el cierre.
- No se modifica la versión del ejecutable: `v1.0.5` sigue en desarrollo y `AOUpdate.csproj` conserva `1.0.4`.

### Corrección — progreso seguro de adjuntos Jira (Issue #29)

- Las operaciones de subida, descarga y eliminación por lotes actualizan el progreso en el hilo de interfaz mediante `Control.Invoke`.
- Evita `InvalidOperationException` por acceso a `lblEstado` desde subprocesos ajenos a WinForms.
- Ignora de forma segura las actualizaciones pendientes si el formulario está cerrándose; sin cambios en el diseñador.

### Issue #29 — Eliminación múltiple de adjuntos Jira

- Selección múltiple de adjuntos y botón contextual «Eliminar varios».
- Confirmación con el listado exacto de nombres y aviso de irreversibilidad.
- Validación previa de identificadores duplicados, nombres vacíos y límite de 20 adjuntos.
- Eliminación secuencial con progreso, cancelación y errores parciales (número eliminado antes del fallo).
- Recarga del listado tras completar o interrumpir el lote cuando sigue abierta la ventana.
- Nueve pruebas nuevas. Se conservan el diseñador WinForms, el icono y el resto de operaciones.

### Issue #29 — Descarga múltiple de adjuntos Jira

- Selección múltiple en la lista y botón contextual «Descargar varios».
- Selección de carpeta; validación previa de nombres de archivo y colisiones, sin sobrescribir archivos existentes.
- Descarga secuencial con progreso, cancelación y mensajes para errores parciales.
- Se mantiene la descarga individual, subida múltiple, búsqueda, ordenación y eliminación individual.
- Nuevas pruebas de prevalidación, seguridad de rutas, progreso, descarga y cancelación.
- Interfaz editable desde el diseñador y mismo icono en Resources.resx.

### Issue #29 — Subida múltiple de adjuntos Jira

- El botón «Subir archivos» permite seleccionar hasta 20 archivos en una operación.
- Validación anticipada de archivos inexistentes, vacíos, repetidos o de más de 25 MB por archivo.
- Confirmación única y subida secuencial con progreso por archivo; si falla uno, se informa cuántos se subieron y se detiene el lote.
- Actualización del listado al terminar y soporte para cancelar al cerrar la ventana.
- Se conservan búsqueda, ordenación, descarga, eliminación y diseño WinForms editable.
- Nueve pruebas nuevas para validación, envío secuencial, progreso, errores y cancelación.

### Issue #29 — Búsqueda y ordenación de adjuntos Jira

- Campo de búsqueda por nombre de archivo o autor, sin distinguir mayúsculas.
- Ordenación por nombre ascendente/descendente y tamaño ascendente/descendente.
- Resumen del número visible y total de adjuntos y su tamaño; filtros locales sin llamadas extra a Jira.
- Controles editables en `FrmAdjuntosJira.Designer.cs`; se conserva el icono existente y las funciones de subida, descarga y eliminación.
- Once pruebas de filtrado, ordenación, totales y validación de entrada.

### Corrección — cancelación al eliminar adjuntos Jira (Issue #29)

- `EliminarAsync` comprueba el `CancellationToken` antes de construir o enviar la petición DELETE.
- Corrige el fallo de `Eliminar_RespetaCancelacion` con tokens previamente cancelados.

### Jira Cloud — eliminar archivos adjuntos (Issue #29)

- Botón **Eliminar** en `FrmAdjuntosJira`, habilitado solo al seleccionar un archivo.
- Confirmación explícita antes de borrar; actualización del listado tras la eliminación.
- API `DELETE /rest/api/3/attachment/{id}` con autenticación existente y tratamiento de errores/permisos.
- Requiere permisos de Jira para eliminar adjuntos propios o todos los del proyecto.
- Interfaz editable en `FrmAdjuntosJira.Designer.cs`, reutiliza el icono existente.
- Diez nuevos casos de prueba, incluidos HTTP 401, 403, 404, 429 y cancelación.


### Corrección del diseñador WinForms (Issue #29)

- Los formularios de GitHub Issues `FrmIssueGestion` y `FrmIssueComentarios` tienen controles editables en sus respectivos `.Designer.cs` y constructores de diseño sin parámetros.
- Se sustituyeron bucles no compatibles con el diseñador por propiedades individuales en `FrmResolverConflictos`, `FrmGitLab`, `FrmEditorTema` y `FrmCrearJira`.
- En `FrmAuditoria` se reemplazó un controlador lambda del `.Designer.cs` por un método de evento con nombre.
- Se conserva la lógica de GitHub/Jira y los iconos existentes.
- Formularios comprobados en el diseñador de Visual Studio; repetir compilación y pruebas con cada cambio.

### Jira Cloud — detalle y actualización del listado (Issue #29)

- «Detalle Jira» muestra la descripción en modo lectura además del resumen y el estado.
- Para ADF enriquecido se indica que ciertos elementos podrían no mostrarse.
- Al volver de «Consultar» o «Gestionar», «Incidencias Jira» refresca la página con los filtros existentes y recupera la selección cuando la clave sigue visible.
- Diseño conservado en los archivos `.Designer.cs` para Visual Studio.
- Se añaden dos pruebas de interpretación de descripciones ADF; compilación y funcionamiento validados posteriormente en Windows.

### Issue #29 — Crear incidencias Jira Cloud (validado en Windows)

- Nuevo botón «Nueva» en «Incidencias Jira» y formulario de creación editable en Visual Studio (`FrmCrearJira.Designer.cs`).
- Carga de tipos de incidencia desde los metadatos reales del proyecto; excluye subtareas que requieren incidencia padre.
- Creación previa confirmación mediante REST API v3, descripción en formato ADF; respuesta muestra la clave creada.
- Icono multirresolución `jira_crear.ico` incrustado como `byte[]` en `Resources.resx`.
- Nuevas pruebas unitarias de validación, ADF, endpoints, permisos y HTTP.
- La creación puede requerir campos adicionales según la configuración de cada proyecto Jira.

### Issue #29 — Listado y búsqueda de incidencias Jira
- Nuevo formulario WinForms editable en diseñador, con icono específico y estilo Jira oscuro.
- Filtros JQL seguros y paginación moderna por `nextPageToken`.
- Atajos a consulta, gestión, comentarios y navegador.
- Pruebas automatizadas adicionales para búsquedas, autenticación y formato de respuesta.

### Corrección de solapamientos en formularios Jira (Issue #29)

- `FrmGestionJira`: la cabecera dispone de altura suficiente para mostrar estado y asignado sin tapar la tarjeta de transiciones.
- `FrmComentariosJira`: botones y texto informativo se distribuyen en filas separadas para que el mensaje de edición nunca quede debajo de los botones.
- Ajustes realizados en `.Designer.cs`, conservando los controles editables en Visual Studio y sin cambiar la lógica de Jira.
- Compilación y pruebas validadas posteriormente en Windows.

### Formularios Jira editables con el diseñador de Visual Studio (Issue #29)

- Los formularios `FrmConsultaJira`, `FrmGestionJira` y `FrmComentariosJira` ahora son clases `partial` y exponen sus controles en archivos `.Designer.cs` independientes.
- Nuevo formulario `FrmConfirmacionJira` con diseñador propio, reutilizado en las confirmaciones de Jira.
- Constructores sin argumentos para permitir «Ver diseñador» en Visual Studio 2022 sin eliminar los constructores originales de la aplicación.
- Recursos del nuevo icono de confirmación incrustados en `Resources.resx` como `byte[]`, además de `.ico` y `.png` en `img/img_frm`.
- Se mantiene la lógica de consulta, transiciones, asignaciones, etiquetas y comentarios sin modificar las operaciones HTTP.
- Diseñador y compilación verificados posteriormente en Windows; el número de pruebas ha aumentado desde entonces.

### Interfaz Jira moderna (Issue #29)

- Rediseño real en Windows Forms de Gestionar Jira, Consultar incidencia Jira y Comentarios Jira.
- Tema oscuro azul/cian, cabeceras, tarjetas de gestión, botones de acción diferenciados y campos coherentes.
- Confirmaciones modales personalizadas para transiciones, asignaciones, etiquetas y operaciones con comentarios.
- Se mantienen las operaciones y los iconos existentes en Resources.resx; no se añade una pantalla JQL de incidencias en esta fase.
- Diseño y pruebas verificados posteriormente en Windows.

### Iconos propios para formularios de Jira (Issue #29)
- Nuevos iconos para `FrmConsultaJira`, `FrmGestionJira` y `FrmComentariosJira`.
- Se integraron como bytes incrustados en `Properties/Resources.resx` con propiedades en `Resources.Designer.cs` (compatible con el editor de Visual Studio).
- Se asignan a la propiedad `Icon` mediante `IconosAplicacion` y se incluyen PNG/ICO multirresolución en `img/img_frm/`.
- El icono principal del ejecutable `aoupdate.ico` permanece sin cambios.

### Issue #29 — Gestión de etiquetas en Jira Cloud (21-11-2026)
- «Gestionar Jira» muestra las etiquetas de la incidencia y permite reemplazarlas tras confirmación.
- Se utiliza `PUT /rest/api/3/issue/{clave}` actualizando exclusivamente `fields.labels`, sin cambiar el estado ni el usuario asignado.
- Se validan etiquetas, se eliminan duplicados y el campo vacío permite quitarlas todas.
- Añadidas siete pruebas para validación, formato JSON, consulta y guardado con HTTP simulado.

### Issue #29 — Gestión de estados y responsables en Jira Cloud (21-11-2026)
- Nuevo botón «Gestionar» tras consultar una incidencia Jira.
- Muestra el estado actual y el usuario asignado; consulta las transiciones permitidas por Jira, sin asumir estados universales.
- Permite aplicar una transición mediante su ID con confirmación explícita.
- Búsqueda de usuarios asignables y asignación por `accountId`; opción de quitar asignación confirmada.
- No guarda el token en registros; conserva credenciales DPAPI y navegación modal de AOUpdate.
- Pruebas HTTP simuladas para endpoints, autenticación, validación y errores.

### Issue #29 — Editar y eliminar comentarios propios de Jira Cloud
- Identificación del usuario mediante `GET /rest/api/3/myself` y comprobación de `accountId` del autor de cada comentario.
- El formulario de comentarios habilita «Editar» y «Eliminar» solo para comentarios propios; edición en dos pasos, cancelación y confirmación previa.
- Antes de cada modificación se consulta el comentario en Jira para verificar de nuevo su autoría. Se usan `PUT` y `DELETE` sobre el identificador validado.
- Pruebas HTTP simuladas de identidad, lectura de IDs, autoría, edición ADF, eliminación, errores y validación de URLs.

### Issue #29 — Publicación manual de comentarios Jira Cloud
- Nuevo cuadro para redactar comentarios en la ventana de comentarios de Jira, con confirmación explícita y recarga tras publicar.
- Envío POST usando Atlassian Document Format (ADF) y las credenciales Jira existentes, sin guardar el contenido del comentario ni registrar el token.
- Validación de comentarios vacíos, longitud máxima y caracteres de control, tratamiento de respuestas 400, 401, 403, 404 y 429.
- 8 pruebas HTTP/ADF nuevas para publicación y casos de error.

### Issue #29 — Consulta de comentarios Jira Cloud (solo lectura)
- Nuevo botón «Comentarios» en «Consultar incidencia Jira», disponible después de una consulta correcta.
- Ventana modal de solo lectura con lista de hasta 50 comentarios, autor, fecha y texto del formato Atlassian Document Format (ADF).
- Navegación que oculta/restaura la ventana anterior; token solo en memoria y peticiones autenticadas GET sin cambios en Jira.
- Nueve pruebas nuevas para formato ADF, seguridad, autenticación y respuestas HTTP.

### Issue #29 — Abrir incidencias Jira en el navegador
- «Consultar Jira» añade «Abrir en Jira» tras una consulta correcta, sin nuevas solicitudes ni modificar la incidencia.
- Se desactiva automáticamente al cambiar sitio, clave o credenciales, evitando abrir referencias antiguas.
- Validación de URL HTTPS y clave antes de construir el enlace; pruebas de enlaces válidos y entradas inseguras.

### Issue #29 — Recordar conexión de Jira Cloud (opcional)
- Casilla «Recordar mis datos en este PC» en Consultar Jira.
- Tras una consulta correcta, guarda sitio, correo, token y última clave mediante DPAPI CurrentUser en `%LOCALAPPDATA%\AOUpdate\jira_credentials.dat`.
- Recuperación automática al abrir la ventana; desmarcar borra el fichero cifrado.
- Sin cambios en el flujo de GitHub ni en el mensaje del commit; no se registran credenciales en logs.
- Pruebas de validación, almacenamiento cifrado y borrado.

### Issue #29 — Consulta de incidencias Jira Cloud (fase de solo lectura)
- Nuevo botón «Consultar Jira» en Commit + Push, con ventana para sitio HTTPS, correo Atlassian y token temporal.
- Consulta REST API v3: clave, título y estado; validación estricta del dominio `.atlassian.net` y de la clave.
- Autenticación Basic por solicitud, sin guardar credenciales ni incluirlas en mensajes de error o commits.
- Pruebas unitarias con HTTP simulado, validación de dominio y manejo de errores.

### Issue #29 — Referencias a incidencias Jira (fase inicial)
- Campo opcional de clave Jira en «Commit + Push» (ejemplo `PROY-123`).
- Añade `Refs PROY-123` si la referencia no existe ya, sin cambiar las referencias GitHub `Refs #N` / `Fixes #N`.
- No consulta la API Jira ni cierra incidencias Jira; la vinculación visible requiere una integración entre Jira y el repositorio Git.
- Validación de claves y pruebas automatizadas, sin guardar credenciales.

### Recursos gráficos — Compatibilidad del editor `.resx` en .NET 8
- Se corrigieron las doce entradas de imagen e icono de `Properties/Resources.resx`: ahora se almacenan como datos binarios `System.Byte[]`, evitando la resolución de tipos `System.Drawing.Bitmap, System.Drawing` y `System.Drawing.Icon, System.Drawing` en el editor de Visual Studio.
- Los seis PNG y seis ICO siguen incrustados, sin referencias a los archivos originales para compilar.
- `Core/IconosAplicacion.cs` reconstruye iconos al usarlos en los formularios y permite obtener `Bitmap` desde los bytes para controles visuales.
- Se mantienen los iconos específicos y el ICO del ejecutable.

### Recursos visuales AOUpdate — iconos integrados
- Se incrustaron los 6 PNG en `Properties/Resources.resx` y se retiraron los PNG externos.
- Iconos `.ico` integrados en recursos tipados y asignados a las ventanas principales, auditoría y GitHub Issues.
- El ejecutable y el instalador utilizan `img/img_frm/aoupdate.ico` en lugar de `updategit.ico`.

### Recursos gráficos — iconos para formularios
- Los PNG ubicados en `img/img_frm/` se añadieron a `Properties/Resources.resx` para poder usarlos desde WinForms como recursos tipados.
- Nuevos accesores en `Properties.Resources`: `IconoAplicacionAO`, `IconoCommitPush`, `IconoGestionEtiquetasAsignados`, `IconoSelectorIssues`, `IconoComentariosIssue` e `IconoAuditoriaGit`.
- Se añadió `docs/ICONOS_FORMULARIOS.md` con ejemplos de uso y recomendación para seguir usando `.ico` en la ventana principal y en el ejecutable.

### Issue #29 — Búsqueda local de incidencias abiertas
- El selector «Ver abiertas» incorpora un filtro por número, título, etiqueta y usuario asignado.
- Búsqueda local sin nuevas solicitudes a GitHub, contador de coincidencias y selección deshabilitada sin una incidencia marcada.
- Dos pruebas automatizadas nuevas para el filtrado.

### Issue #29 — Selector de incidencias paginado

- «Ver abiertas» consulta hasta cinco páginas (máximo 500 entradas de la API), excluye pull requests y evita números repetidos.
- Se mantiene el acceso autenticado a repositorios privados y se detiene la consulta cuando la última página tiene menos de 100 entradas.

- Navegación modal unificada: oculta la ventana anterior y la restaura al cerrar la siguiente, incluyendo selector, detalles, comentarios y gestión de GitHub Issues.
- Se conservan los diálogos nativos de Windows y la consola Git desacoplada como ventanas independientes.
### Issue #29 — Gestión de estado de GitHub Issues
- Permite cerrar y reabrir incidencias desde «Gestionar» con confirmación previa.
- Actualiza únicamente el estado, sin tocar etiquetas ni asignados, y añade pruebas de API.

### Issue #29 — Gestión de etiquetas y usuarios asignados (20-11-2026)
- La vista Detalles muestra los usuarios asignados de cada Issue.
- Nuevo botón «Gestionar» para reemplazar por separado etiquetas o asignados, con confirmación explícita y token de escritura.
- Solicitudes PATCH limitadas al campo editado; errores 401, 403, 404 y 422 sin exponer el token.
- Actualización de los datos desde GitHub tras guardar y pruebas con HTTP simulado.

### Issue #29 — Editar y eliminar comentarios propios (20-11-2026)
- Consulta del usuario autenticado mediante `GET /user`; solo habilita la edición/eliminación de comentarios propios.
- Lista seleccionable de comentarios con lectura de contenido, edición (`PATCH`) y eliminación (`DELETE`) confirmadas.
- Validación del texto y de las rutas de GitHub, sin almacenar tokens ni contenido de respuestas en auditoría.
- Pruebas HTTP simuladas de autenticación, edición, eliminación y rechazo de operaciones sin token.

### Issue #29 — Comentarios de GitHub Issues (20-11-2026)
- Ventana de comentarios desde los detalles de una incidencia: lectura de hasta 100 comentarios y publicación manual confirmada.
- Autenticación con token temporal, permisos de escritura separados y errores sin datos sensibles.
- Pruebas HTTP simuladas de lectura, publicación, validación y permisos.

### Issue #29 — Detalles de incidencias y enlace a GitHub (19-11-2026)
- Corrección de advertencias de compilación: contexto de anotaciones nullable en los archivos que ya utilizan tipos anulables, comprobación de repositorios nulos, retorno nullable de la selección de releases, comprobación de acceso exclusivo a Windows y validación de datos deserializados.
- Pruebas adicionales de repositorios GitHub inválidos para consultas de incidencias.
- Botones «Detalles» y «Abrir GitHub» en la ventana de Commit + Push, habilitados después de consultar o elegir una incidencia.
- Detalles de solo lectura con descripción, autor, etiquetas, estado y enlace; manejo de campos opcionales.
- Limpieza de la selección anterior cuando se modifica el número o inicia una nueva consulta.
- Dos pruebas de interpretación de metadatos de Issues.

### Issue #29 — Selector de incidencias abiertas (19-11-2026)
- Botón «Ver abiertas» en Commit + Push para seleccionar una Issue de GitHub sin recordar su número.
- Soporte para repositorios privados mediante token; listado de hasta 100 issues y exclusión de pull requests.
- Cinco pruebas nuevas para listado, autenticación y errores.

- Fix Issue #29: evitar ObjectDisposedException al cancelar/cerrar el formulario tras consultar GitHub Issues.
### Issue #29 — Consulta de incidencias privadas (fase 2.1)

- Reutiliza el token GitHub guardado cifrado por el visor de revisiones y admite token temporal en «Subir cambios».
- Consulta autenticada mediante Bearer sobre api.github.com para repositorios públicos y privados.
- Distingue errores 401, 403 y 404, sin mostrar ni registrar credenciales. Pruebas HTTP simuladas.

### Issue #29 — Consulta de incidencias GitHub (fase 2)

- Botón Consultar en la ventana de commit: muestra título y estado de incidencias públicas del remoto origin.
- Consulta de solo lectura, con manejo de errores y pruebas sin conexión.
- No se envían tokens ni se modifica el comportamiento de Commit + Push.

### En desarrollo — Selección de archivos para Commit + Push

- Ventana de commit con casillas para incluir/excluir archivos individualmente.
- Preparación selectiva de cambios y protección contra inclusión accidental de archivos ya staged.
- Soporte para archivos nuevos, borrados y renombrados usando Git porcelain `-z`.
- Pruebas para análisis de rutas y selección.

### Issue #29 — Vinculación de commits con GitHub Issues (fase 1)

- El diálogo «Commit + Push» permite añadir un número de issue GitHub opcional.
- Se añade `Refs #N` al mensaje para vincularlo, o `Fixes #N` si el usuario marca explícitamente solicitar su cierre.
- El cierre lo gestiona GitHub cuando el commit llega a su rama predeterminada; AOUpdate no modifica issues mediante API.
- Validación del número y pruebas del generador de mensajes, sin alterar el flujo existente de Git.

### Auditoría Git: distinguir `pull` sin cambios (Issue #26)
- Cuando Git devuelve `Already up to date.`, el `pull` se registra como `sin cambios` en lugar de `correcto`.
- Se puede filtrar y exportar `sin cambios` desde la ventana de auditoría.
- Las operaciones `fetch` siguen auditándose como ejecuciones reales; no se borran ni fusionan registros anteriores.
- Añadidas pruebas de clasificación de resultados y filtrado.

### Issue #26 — Auditoría Git (fases 1 y 2)
- Registro local de operaciones Git ejecutadas desde GitProcessRunner con fecha, repositorio, operación y resultado, sin argumentos ni salida.
- Visor de auditoría con filtros por fecha, repositorio, operación y resultado y exportación CSV segura.
- Menú Herramientas → Auditoría Git, compatible con temas claro y oscuro.

### Credenciales locales del visor de revisiones
- Casilla opt-in para recordar tokens del visor con Windows DPAPI CurrentUser, por proveedor y servidor GitLab.
- Carga automática del token guardado y botón para eliminarlo; archivo privado en `%LOCALAPPDATA%\AOUpdate`.
- La opción temporal no crea un archivo ni envía credenciales al repositorio; nuevas pruebas de almacenamiento y validación de servidor.

### Navegación de revisiones y mensajes HTTP
- Ventanas de solicitudes, detalle y publicación en navegación secuencial: la anterior se oculta y se recupera al cerrar sin perder filtros.
- Los errores HTTP de GitHub/GitLab muestran el motivo enviado por la API cuando es seguro, sin imprimir la respuesta completa ni tokens.
- Pruebas unitarias de mensajes HTTP y protección de credenciales.

### Issue #20 (fase 3) — Publicar comentarios y revisiones
- Publicar comentarios y aprobaciones desde GitHub y GitLab; solicitar cambios en GitHub. Requiere token de escritura y confirmación expresa.
- Sin reintentos en POST para evitar duplicados; las respuestas ambiguas requieren comprobación en la web.
- Ventana de redacción propia con modo claro/oscuro y controles en .Designer.cs.

### Issue #20 (fase 2) — Comentarios y revisiones
- Visor de comentarios y estados de revisión en Pull Requests de GitHub y notas de Merge Requests de GitLab, de solo lectura.
- El token se mantiene solo en memoria durante la ventana; cancelación, errores de autenticación y temas claro/oscuro.
- Consulta limitada a 100 registros por endpoint para evitar peticiones excesivas.

### Issue #20 (fase 1) — Revisiones
- Mensajes diferenciados para errores 401, 403 y 404 en GitHub/GitLab; el error 404 no se interpreta como prueba de que el proyecto sea privado.
- Consulta de Pull Requests de GitHub y Merge Requests de GitLab (abiertas/cerradas) con visor de solo lectura, cancelación y apertura segura en el navegador.
- Token opcional solo durante la sesión; no se guarda en configuración.


### Mejoras
- Issue #21 (fase 3): perfiles de temas con nombre, guardar/cargar/eliminar, copia privada de imágenes y pruebas de persistencia.
- Issue #21 (fase 2): personalización de paleta de fondo, paneles, texto y acento; selección de imagen JPG/PNG de fondo con límites de seguridad y contraste automático.
- Issue #21 (fase 1): editor de color de acento con vista previa, guardado, restauración del color predeterminado y contraste automático en ambos temas.
- Issue #22 (fase 3): ubicación, tamaño y maximización de la ventana principal; posición y estado desacoplado de la consola Git restaurados al reiniciar, con ajuste a monitores disponibles.
- Issue #22 (fase 1): separador arrastrable para repositorios, tamaño guardado y doble clic para restablecer.
- Issue #22 (fase 2): consola Git desacoplable con menú contextual, ventana flotante, botón Acoplar y tamaño persistente.
- Las pestañas se adaptan al espacio disponible, conservando los temas y los controles del diseñador.
- Issue #28: caché aislada por repositorio para estado local (2 segundos) e historial reciente persistido, validado con HEAD y caducidad.
- Invalidación al terminar operaciones Git, control de tamaño y tolerancia a archivos de caché dañados.
- Issue #27: reintentos HTTP GET con backoff exponencial y cancelación en GitHub Releases, descarga de actualizaciones y consulta de proyectos GitLab.
- Máximo tres intentos ante errores transitorios (408, 429, 500, 502, 503, 504), fallos de conexión o timeout; se respeta Retry-After con límite de 10 segundos.
- Sin reintentos en POST ni respuestas permanentes (400, 401, 403, 404, etc.).
- Pruebas unitarias de la política de reintentos y cancelación.

### Detalle directo desde Incidencias Jira (Issue #29)

- Doble clic o Consultar abre directamente `FrmDetalleJira`, sin volver al formulario de credenciales.
- El detalle obtiene título y estado desde Jira con las credenciales ya cargadas y permite Actualizar, Gestionar, Comentarios y Abrir en Jira.
- Gestionar y Comentarios siguen abriendo la incidencia seleccionada.
- Nuevo formulario WinForms compatible con el diseñador y nuevo icono multirresolución embebido como `byte[]` en `Resources.resx`.
- Pendiente de compilar y probar en Windows.

### Issue #29 — Claridad de datos en Gestionar Jira

- Mostrar de forma diferenciada el estado, asignado y etiquetas actuales.
- Indicar que la lista de usuarios requiere búsqueda y mostrar resultados vacíos.
- Deshabilitar asignación cuando se selecciona un mensaje informativo.
- Conserva los formularios editables en el diseñador de Visual Studio.

### Issue #29 — Editar resumen y descripción de Jira Cloud
- Nuevo formulario `FrmEditarJira` con diseñador de Visual Studio e icono propio incrustado como `byte[]` en `Resources.resx`.
- Botón **Editar** en el detalle de cada incidencia; carga los valores desde Jira y solicita confirmación antes de guardar.
- Actualización selectiva mediante API v3: no se envían campos sin cambios. La descripción utiliza ADF.
- Protegidas las descripciones enriquecidas para evitar perder su formato; se permite editar el resumen.
- 13 pruebas nuevas para validación, lectura, payload y errores HTTP.

### Issue #29 — Gestión de prioridad en Jira Cloud

- Consulta de prioridad actual y catálogo de prioridades de Jira Cloud.
- Cambio de prioridad con confirmación y actualización selectiva por ID.
- Nuevo bloque visual en `FrmGestionJira.Designer.cs` (compatible con el diseñador).
- Pruebas de validación, serialización y llamadas HTTP con respuestas simuladas.

- Issue #29: listado, descarga y subida confirmada de adjuntos Jira Cloud desde el detalle de la incidencia. Formulario con diseñador WinForms e icono en Resources.resx.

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
