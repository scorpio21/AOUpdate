# AOUpdate

**Cliente gráfico de Git para Windows**, desarrollado en C# con .NET 10 y WinForms. Permite gestionar repositorios locales y remotos, revisar cambios y trabajar con GitHub, GitLab y Jira desde una misma aplicación.

Versión: **v1.0.9 (en desarrollo)** · [Descargas oficiales](https://github.com/scorpio21/AOUpdate/releases).

<p align="center"><img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

## Funciones principales

- **Git:** estado, fetch, pull, commit y push con selección de archivos (incluidas selecciones masivas); ramas, tags, stash, historial, gráfica de commits en pestaña, diferencias y resolución de conflictos.
- **GitHub y GitLab:** gestión de repositorios (asistente numerado para publicar proyectos locales en GitHub, con selección de archivos, `.gitignore`, recuperación de la última carpeta, pasos completados, indicador de actividad e iconos propios), consulta y revisión de Pull Requests y Merge Requests; gestión de incidencias GitHub.
- **Jira Cloud:** búsqueda, creación y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** sintaxis C#, JSON y XML; PHP y JavaScript opcionales; complejidad, duplicados, filtros, CSV y corrección segura de espacios finales en C# y JSON con vista previa y respaldo.
- **Interfaz y seguridad:** temas claro y oscuro, gestor de iconos de menús, ventanas, botones principales y botones secundarios (57 iconos de acciones, importación y exportación múltiple de PNG e ICO con nombres originales, sugerencias para botones principales y secundarios y confirmación de guardado al cerrar), auditoría Git, cancelación de operaciones compatibles y almacenamiento opcional de tokens mediante Windows DPAPI.


En el catálogo de iconos, usa Ctrl o Mayús para seleccionar varios, o Todos/Ninguno. Importar conserva los nombres y permite renombrar u omitir coincidencias; Exportar conserva el nombre del catálogo y permite reemplazar, renombrar u omitir archivos existentes. La exportación PNG se obtiene del ICO almacenado, no del PNG original.

Mantenimiento GitHub (#42): en Configuración → Seguridad puedes introducir un token separado opcional, guardarlo cifrado con DPAPI, comprobarlo mediante una consulta de solo lectura o quitarlo localmente (no se revoca en GitHub). Los tres botones muestran de forma predeterminada los iconos de guardar, comprobar y eliminar y admiten personalización; al restaurar se recupera el icono predeterminado. Estas acciones guardan inmediatamente, de forma independiente del botón Guardar general. Si no hay token separado se podrá usar el habitual; si existe y no se puede leer, debe sustituirse o quitarse explícitamente. Comprobar sin repositorio solo valida la credencial. Introduce opcionalmente propietario/repositorio y pulsa Comprobar para consultar Actions, Releases y Tags mediante GET (una entrada por consulta). El informe diferencia lectura correcta y errores HTTP; los permisos de escritura permanecen sin verificar y no se realiza ningún borrado. Un GET correcto en un repositorio público no prueba permisos de escritura. Las operaciones destructivas aún no están habilitadas. Fase 1.2.3: corrección del analizador xUnit en la prueba de iconos, sin cambios funcionales.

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
