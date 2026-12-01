# AOUpdate

Issue #38, fase 1.5.7: siguiendo el precedente confirmado de la issue #34 (6438d06), se sustituye DockStyle.Fill por anclaje horizontal en 16 TextBox de una línea y ComboBox alojados en TableLayoutPanel de cinco formularios Jira. Se conservan los campos multilínea, los temas, los iconos y las pruebas. Se corrige la comparación SHA-256 por nombre de archivo. Hipótesis pendiente de validar en Visual Studio; no se confirma aún la causa de los demás formularios. Base de fase 1.5.5: 1155 pruebas correctas.

Issue #38, fase 1.5.6: normalización puntual de la distribución de FrmGestionJira según el diff de Visual Studio, recurso vacío asociado a FrmAdjuntosJira y diagnóstico SHA-256 de los formularios Jira antes/después de guardar. No cambia la lógica de ejecución ni la copia de fixtures de pruebas. No se confirma todavía la causa del asterisco recurrente. Compilación y diseñador pendientes de validar en Windows.

Issue #38, fase 1.5.5: protección de inicialización de ejecución en nueve formularios Jira/Bitbucket y del registro/aplicación de iconos personalizados mediante LicenseManager y Site.DesignMode. Se difiere la creación de almacenes de credenciales de Consulta Jira y Configuración Bitbucket hasta superar la protección. No se modifican Designer.cs, resx, proyectos, pruebas ni mantenimiento GitHub. Base comunicada: 1155 pruebas correctas. Hipótesis pendiente de validar en Visual Studio; compilación y pruebas no ejecutadas en el entorno de preparación.

Issue #38, fase 1.5.4 (diagnóstico del diseñador): las pruebas copian los recursos y fuentes de diseñador durante la compilación, en vez de enlazarlos en el árbol del proyecto de pruebas. Se preservan las rutas de fixtures y el código de las pruebas. No se modifica ningún recurso ni formulario. Hipótesis de conflicto de documentos compartidos en Visual Studio; pendiente de confirmar en Windows.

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

GitHub Actions (#38, fase 1.5.1): servicio interno de solo lectura para workflows y ejecuciones, páginas de hasta 100 entradas, filtros de estado, rama y workflow, fechas y conclusión. Desde Git → GitHub — Actions se abre el formulario de mantenimiento: selecciona el repositorio en el catálogo automático (o escribe propietario/repositorio), pulsa Consultar y usa los controles de página y Filtrar. Utiliza la credencial de mantenimiento si existe; si no, el token habitual recordado. El filtro de antigüedad (Todas, 7, 30, 90, 180 o 365 días) se aplica solo a la página cargada, por fecha de creación UTC; las páginas vacías por filtro no impiden seguir paginando. Selecciona filas con Ctrl o Mayús y pulsa Vista previa de limpieza. La selección no se conserva al cambiar de página o filtro. La vista previa de solo lectura excluye ejecuciones no finalizadas, fechas desconocidas/futuras e identificadores inválidos; no acredita permisos de escritura y no ejecuta borrados. Distingue la eliminación de ejecuciones completas y la de sus logs. Los botones deshabilitados aparecen en gris en ambos temas. Borrar ejecuciones y Borrar logs son acciones separadas e irreversibles: muestran el lote exacto, exigen confirmación explícita, vuelven a consultar cada ejecución antes de borrar y registran inicio y resultado mediante la protección de #42. Se detienen ante rechazo, resultado incierto, fallo de auditoría o cancelación; las ejecuciones que ya no son elegibles se excluyen. El resumen indica resultados y elementos sin procesar. Pulsa Consultar para volver a habilitar las acciones. El token classic requiere repo para borrar logs y para borrar ejecuciones privadas; fine-grained requiere Actions Write. No se garantiza atomicidad entre consulta y borrado. Las búsquedas filtradas de GitHub pueden estar limitadas a 1000 resultados.

El catálogo consulta todos los repositorios accesibles al token mediante paginación; si el repositorio Git activo tiene origen github.com, lo preselecciona. Rojo = privado, verde = público; R = releases, W = workflows, E = ejecuciones, ? = contador no confirmado. Los contadores se cargan de forma cancelable y se reutilizan en la ventana; Cargar repositorios los actualiza. No se consulta el contenido de los logs para contarlos. La limpieza automática (activada por defecto) ignora los filtros de rama, workflow y estado para calcular la retención global y aplica la antigüedad configurada a las candidatas. Conserva como mínimo las cinco ejecuciones más recientes y todas las activas, incluso fuera de la página visible; se puede aumentar la cantidad. Si se desactiva el modo automático, solo las filas seleccionadas que respetan la misma retención serán candidatas. Si hay 15 ejecuciones completadas y válidas y no hay filtros adicionales, las diez más antiguas serán elegibles; si hay cinco o menos no se borra ninguna. La vista previa se recalcula al pulsar un botón de borrado y el inventario se verifica otra vez después de confirmar. Antes de cada DELETE se verifica que aún existan al menos N ejecuciones más recientes. Un inventario incoherente bloquea el borrado. El borrado de logs no elimina las ejecuciones, por lo que su contador no disminuye. No hay garantía atómica ante cambios externos simultáneos.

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
