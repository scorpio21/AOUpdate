## v1.0.6 - En desarrollo

### Mejoras

- Iconos propios para el asistente de publicación, primer commit y creación/conexión de repositorios GitHub. Tres ICO multirresolución (16–256 px) incrustados como recursos byte[], sin dependencia de archivos externos. Validación visual y compilación pendientes en Windows.

- Asistente de publicación: pasos completados en verde, botones inactivos diferenciados en ambos temas, indicador de actividad indeterminado durante inspección, preparación local, conexión remota y push, y mensaje final de publicación verificada.

- Asistente de publicación con pasos numerados, acciones habilitadas según el estado real de Git, recuperación local de la última carpeta e inspección al abrir o seleccionar. Primer push explícito del commit confirmado y su historial alcanzable a un origin HTTPS de GitHub; verificación de referencias vacías, sin fuerza ni tags automáticos, comprobación del commit remoto y configuración de seguimiento. Utiliza las credenciales de Git para Windows. No guarda tokens en la preferencia de carpeta.

- Publicación local: creación de repositorios GitHub públicos o privados y conexión de repositorios vacíos de la cuenta autenticada. Verificación de permisos, referencias y ausencia de remotos locales; confirmaciones separadas de creación y conexión. No realiza push.

- Publicación local: selección explícita de archivos no ignorados por Git para el primer commit, avisos de tamaño y posibles secretos, bloqueo de rutas sensibles y confirmación local. Solo repositorios sin historial e índice inicialmente vacío; no realiza push.

- Publicación local: inicialización Git con rama configurable, plantillas .gitignore editables para C#, Visual Basic, PHP, Godot y genérica. Confirmaciones independientes y protección contra sobrescritura de .gitignore existente. Sin commit ni push.

- Publicación de proyectos locales: ventana de preparación en el menú Git, selección de carpeta e inspección de solo lectura de raíz, rama y nombres de remotos. Distingue carpetas interiores, repositorios bare y errores de verificación. Todavía no inicializa ni publica repositorios.

- README simplificado: descripción, funciones principales, instalación y desarrollo. Se conserva la guía anterior como documentación histórica.

### Correcciones

- Verificada la inclusión explícita de RemotoProyectoGitHub.cs en el proyecto de pruebas y actualizado el paquete para evitar conservar un proyecto de pruebas anterior durante la extracción. Limpieza de espacios de separadores del diseñador, sin cambios funcionales.

- Diagnóstico temporal del diseñador: los dos selectores del analizador usan ComboBox estándar. Se conserva intacto ComboBoxTemaAnalizador.cs para restaurarlo tras la prueba. Pendiente de validar en Visual Studio.

- Analizador: dibujo personalizado, selección visible y ajuste de columnas reservados a la inicialización de ejecución; propiedad de tema del selector no serializable. Ensayo de aislamiento del diseñador, pendiente de comprobar el asterisco y las notificaciones ComponentChanging en Visual Studio.

- Sincronizada la versión 1.0.6 del proyecto, instalador y textos visibles de versión.
- Cerrado el historial de v1.0.5 con la fecha de publicación y la validación final confirmada.

### Pruebas

- 910 pruebas confirmadas en Windows, cero errores y advertencias de compilación. Primer push y recuperación del proyecto verificados con un repositorio privado de prueba. Cambios visuales finales pendientes de validar en Windows.

- 896 pruebas confirmadas en Windows tras la fase de conexión remota. Catorce casos nuevos de estado del asistente, validación de destino, referencias y argumentos del push: 910 previstos, pendientes de ejecución en Windows.

- Base de publicación local validada con 886 pruebas en Windows. Diez casos nuevos de autenticación, creación, verificación remota y cancelación; total previsto: 896, pendiente de ejecutar.

- 886 pruebas confirmadas en Windows, cero errores y advertencias. Pendiente validación visual del primer commit y repetición de pruebas tras el aislamiento del diseñador.

- 869 pruebas confirmadas en Windows. Nueve casos nuevos para plantillas, argumentos y cancelación; total previsto: 878, pendiente de ejecutar.

- Base v1.0.6 validada en Windows: 858 pruebas correctas, cero errores y advertencias. Once casos nuevos de preparación local y cancelación; total previsto: 869, pendiente de ejecución.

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
