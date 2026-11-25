# AOUpdate — v1.0.5 en desarrollo

**Preferencias del analizador:** combina los filtros de regla y gravedad. Configura el umbral inclusivo de complejidad (2–1000, inicialmente 10) y excluye opcionalmente `.Designer.cs` tanto del análisis básico como del linter C#. Las opciones de análisis se guardan al cerrar en `%LOCALAPPDATA%/AOUpdate/analizador.json`; no se guarda la carpeta ni los hallazgos. El resumen y el CSV incluyen todos los resultados del último análisis válido, independientemente de los filtros visuales. El CSV incluye Gravedad. Cambiar la carpeta o las opciones de análisis invalida los resultados y exige pulsar Analizar de nuevo.

**Diseñador del analizador:** la configuración de ejecución (tema, icono, carpeta y filtros) se aplica al cargar el formulario fuera del diseñador. Los controles y eventos permanecen en `.Designer.cs`. Comprueba que abrir y cerrar el diseñador sin editar no solicite guardar.

**Corrección de código:** selecciona un hallazgo para consultar su gravedad y recomendación. Para `ESPACIOS_FINALES` en C# o JSON válido UTF-8, «Vista previa / corregir» permite revisar una única línea antes de confirmar. Se conserva el BOM y los finales de línea; se crea una copia `.aoupdate-….bak` junto al archivo y se descartan resultados antiguos. Roslyn exige trivia de espacio exterior, árboles sin errores y equivalencia sintáctica sin trivia; rechaza modificaciones dentro de literales, comentarios y directivas. No corrige automáticamente otros lenguajes, errores sintácticos ni complejidad. Guarda los cambios de tu editor y evita editar simultáneamente mientras aplicas una corrección. El análisis se repite automáticamente tras corregir o deshacer. Selecciona hasta 100 hallazgos corregibles del mismo archivo con Ctrl o Mayús para una vista previa conjunta y una única copia. «Abrir línea» abre el visor interno. «Deshacer corrección» restaura únicamente la última corrección de esta ventana si la copia y el archivo no han cambiado, conservando una copia adicional del estado corregido. Ejecuta las pruebas.

**Visor de hallazgos:** doble clic para ver el archivo en solo lectura, con números de línea y la línea del hallazgo resaltada.

**Aplicación profesional de gestión Git para Windows**
Interfaz WinForms (.NET 8.0) diseñada para simplificar operaciones Git con feedback visual claro y actualizaciones sin bloqueo.


**Opciones del analizador:** límite por análisis básico y por cada linter (2000 inicialmente; 0 sin límite de cantidad), barra de actividad y contador, cancelación sin resultados parciales, resumen por regla y exportación de todos los hallazgos a CSV UTF-8 con BOM, separado por punto y coma. Se mantienen los límites de tamaño y tiempo. El botón Cancelar dispone de una fila de progreso ampliada y contraste adaptado al tema oscuro cuando está deshabilitado.

**Análisis C# (fase 7):** casilla opcional «C# (Roslyn)» para detectar errores de sintaxis (`CS_SINTAXIS`) en archivos `.cs`, sin compilar proyectos ni ejecutar código. Límite configurable de archivos de 1 MB, excluyendo `bin`, `obj`, `.git` y otras carpetas generadas. Necesita la dependencia NuGet `Microsoft.CodeAnalysis.CSharp` al compilar AOUpdate; no necesita instalar Roslyn por separado en el equipo de uso. No detecta errores semánticos ni sustituye a `dotnet build`.

**Duplicados C# (Roslyn):** filtro `CS_DUPLICADO` para cuerpos completos de métodos, constructores, funciones locales, accesores, operadores y destructores repetidos en el mismo archivo o entre archivos de la carpeta. Compara huellas de tokens ignorando comentarios y espacios, conservando nombres y literales. Mínimo de cuatro sentencias directas y 30 tokens; omite cuerpos con errores o directivas. No detecta clones parciales ni equivalencia semántica; se conserva `BLOQUE_DUPLICADO` para bloques de seis líneas. Forma parte del análisis básico.

**Análisis de código:** en **Herramientas → Analizar código…** puedes seleccionar una carpeta y filtrar espacios finales, líneas largas, bloques duplicados y `COMPLEJIDAD_ALTA`. La complejidad ciclomática sintáctica C# se calcula con Roslyn (base 1, umbral inclusivo 10), contando decisiones, bucles, operadores condicionales y ramas de switch. Incluye cuerpos de expresión, constructores, accesores y funciones anidadas medidas por separado. Se omiten cuerpos con diagnósticos sintácticos. No realiza análisis semántico ni calcula un grafo de flujo compilado. Esta métrica pertenece al análisis básico y no depende de la casilla opcional de comprobación sintáctica C#. La casilla «Estilo JSON» activa los avisos de formato y duplicación en JSON; por defecto solo se valida su sintaxis.

---

**Visibilidad de tokens (Issue #25).** Los campos de token de Revisiones GitHub/GitLab, Consulta Jira y Commit + Push incluyen un monito para mostrar u ocultar el contenido y un boton para copiarlo. Se mantienen ocultos al abrir las ventanas. Al copiar, el token pasa al portapapeles de Windows, que conviene limpiar despues de usarlo.

**Aviso anticipado de caducidad (Issue #25, fase 3).** Al consultar Pull Requests de GitHub con un token, si GitHub envía la cabecera HTTP `GitHub-Authentication-Token-Expiration` y faltan 14 días o menos, AOUpdate avisa de la fecha. No realiza peticiones adicionales, no guarda esa fecha y no renueva ni revoca el token. Si GitHub no informa la fecha, no se muestra ningún aviso. GitLab y Jira mantienen sus avisos existentes de HTTP 401/403.

**Recuperación manual del token de GitHub Issues (Issue #25, fase 2).** En «Commit + Push», si «Consultar» o «Ver abiertas» recibe HTTP 401/403 al usar un token, AOUpdate ofrece revisar la credencial y selecciona su campo para sustituirla. Un 403 también puede indicar permisos insuficientes o límites de API. No hay renovación automática ni cambios en los tokens guardados por esta operación.

## Integración de incidencias — Issue #29

**GitHub Issues.** En **Commit + Push** puedes buscar, consultar y gestionar incidencias (incluidos comentarios, etiquetas, responsables y estado). Al introducir un número, AOUpdate añade `Refs #N` al mensaje del commit; si activas **Solicitar cierre al hacer push**, añade `Fixes #N`. GitHub puede cerrar la incidencia cuando ese commit llega a la rama predeterminada. El cierre real se verificó con la [Issue #32](https://github.com/scorpio21/AOUpdate/issues/32) y el [commit `09dc3fc`](https://github.com/scorpio21/AOUpdate/commit/09dc3fc607014c4e468fa1cc5b4fc7ba94fc8b75), el 23 de noviembre de 2026. No uses esta opción para una incidencia que quieras mantener abierta.

**Jira Cloud.** AOUpdate permite listar y filtrar incidencias, crear y editar resumen/descripción, gestionar estado, asignado, prioridad y etiquetas, y consultar, publicar, editar o eliminar comentarios según los permisos. Los adjuntos se pueden buscar, ordenar, subir, descargar y eliminar, individualmente o en lotes. Las operaciones de escritura piden confirmación. La conexión puede recordarse opcionalmente en este PC mediante protección DPAPI de Windows.

**Referencia en commits Jira.** Introducir una clave como `AO-2` añade `Refs AO-2` al mensaje. Esto **no cierra ni cambia el estado de Jira**: la relación visible con el commit depende de la integración de desarrollo configurada entre Jira y el repositorio Git.

**Diseño y validación.** Los formularios se mantienen editables en Visual Studio mediante `.Designer.cs`, con iconos propios almacenados en `Properties/Resources.resx` como `byte[]`. Se han comprobado el diseñador y las operaciones principales en Windows; la Issue #29 está cerrada. La Issue #25 continúa en desarrollo; los cambios de la fase 5 superaron 743 pruebas en Windows sin advertencias.

---

## 📸 Captura

> La imagen puede corresponder a una versión anterior; puede no reflejar las mejoras de v1.0.5.

<p align="center">
  <img src="../../img/menu.png" alt="Interfaz principal de AOUpdate" width="450" />
</p>

---

## Jira Cloud: publicar comentarios (Issue #29)

En **Commit + Push → Consultar Jira → Consultar → Comentarios**, se pueden leer comentarios y publicar uno nuevo. Introduce el texto en **Nuevo comentario**, pulsa **Publicar** y confirma. Después de publicar se actualiza el listado. Requiere una cuenta Jira con permisos para añadir comentarios. El token guardado sigue protegido con DPAPI; no se conserva el texto publicado en AOUpdate.

## Novedades de v1.0.5 (en desarrollo)

- **Jira Cloud (#29):** desde «Gestionar Jira» se pueden consultar y actualizar las etiquetas de una incidencia con confirmación. Cambiar etiquetas no modifica el estado ni el responsable.


- **Jira Cloud (#29):** tras consultar una incidencia, el botón «Gestionar» permite seleccionar transiciones disponibles y buscar usuarios asignables, asignar o quitar el responsable. Todos los cambios requieren confirmación y permisos Jira.


- **Comentarios de Jira:** tras consultar una incidencia, los comentarios propios pueden editarse o eliminarse con confirmación. AOUpdate comprueba el identificador Atlassian `accountId` y vuelve a verificar la autoría antes de modificar; no modifica comentarios de otras cuentas.


- **Jira Cloud:** opción «Recordar mis datos en este PC» al consultar incidencias. Los datos se guardan cifrados para el usuario actual de Windows mediante DPAPI y se eliminan al desmarcarla (archivo `%LOCALAPPDATA%\AOUpdate\jira_credentials.dat`). Por seguridad, habilítalo solo en equipos de confianza.


- **Jira (#29):** campo de clave tipo `PROY-123` en Commit + Push; añade una referencia en el mensaje. Requiere conexión Jira–Git para que Jira detecte el commit. La referencia del commit no provoca el cierre automático de Jira.


- **GitHub Issues (#29):** «Ver abiertas» consulta hasta cinco páginas (500 entradas como máximo, incluidos pull requests que se descartan del listado).

- **GitHub Issues (#29):** desde «Commit + Push» se pueden ver comentarios de una Issue consultada y publicar nuevos comentarios con confirmación explícita y token con permiso Issues: Read and write. El listado muestra hasta 100 comentarios.


- **Revisiones (issue #20):** `Git → Pull Requests / Merge Requests...` permite consultar solicitudes abiertas y cerradas de GitHub y GitLab, abrirlas en la web y examinar comentarios y estados de revisión desde **Comentarios**. **Solo lectura**: no publica comentarios ni aprobaciones. Los repositorios privados requieren token con permisos de lectura; el token de este visor no se guarda.
- **Editor de temas (issue #21):** `Apariencia → Editor de temas` ofrece colores, imágenes JPG/PNG y perfiles para guardar, recuperar y eliminar configuraciones. Admite modos claro y oscuro.
- **Disposición (issue #22):** panel lateral redimensionable, consola Git desacoplable y recuperación de posición y tamaño de ventanas.
- **Rendimiento y red (issues #27 y #28):** reintentos limitados para consultas HTTP y caché del estado/historial local con invalidación.

La versión publicada más reciente es **v1.0.4**; estas mejoras pertenecen al desarrollo de **v1.0.5**.

## Recursos gráficos de formularios

El proyecto incluye iconos PNG reutilizables en `img/img_frm/`, expuestos además desde `Properties.Resources` para asignarlos fácilmente a `PictureBox`, botones y cabeceras visuales de los formularios.

Recursos disponibles:

- `IconoAplicacionAO`
- `IconoCommitPush`
- `IconoGestionEtiquetasAsignados`
- `IconoSelectorIssues`
- `IconoComentariosIssue`
- `IconoAuditoriaGit`

Para el icono del `.exe` y de la barra de título es preferible seguir usando `img\aom.ico` o `img\updategit.ico`.

## ✅ Características principales

### 🔔 Notificaciones Toast (issue #5)

AOUpdate muestra avisos emergentes **dentro de la aplicación** al concluir operaciones principales o cuando Git informa de un error. Se cierran automáticamente o con el botón × y respetan los temas claro y oscuro. La barra inferior muestra «Git en curso» durante una operación. No requiere permisos ni servicios de notificación de Windows.

### Gráfico de commits (issue #14)

Desde **Git → Gráfico de commits…** se abre un historial local de hasta 200 commits con líneas de ramas y merges (`git log --all --graph`). Al seleccionar un commit puedes consultar los detalles y copiar su SHA. Es una operación de solo lectura, cancelable y compatible con modo claro y oscuro; no ejecuta `fetch`.

### 🔄 Gestión Git avanzada

- **Git Stash (issue #10)**: guardar, listar, previsualizar, aplicar, recuperar (pop) o eliminar cambios temporales desde `Git → Gestionar Stash...`.

- **Cancelación (fase inicial)**: el botón Cancelar detiene Actualizar y Comprobar mientras están en marcha. Tras cancelar un pull se recomienda revisar el estado con `git status`.

- **Actualización inteligente**: Detecta commits nuevos en remoto y aplica `git pull` con feedback detallado (SHA antes/después, commits aplicados)
- **Comprobación de estado**: Verifica si estás adelantado/atrasado respecto a `origin` y detecta cambios locales
- **Subida de cambios**: Flujo completo `add → commit → push` con mensaje de commit personalizado
- **Gestión de ramas**: Selector visual para cambiar entre ramas locales y remotas
- **Historial de commits**: Visualiza commits nuevos en remoto y commits recientes del historial
- **Descarte de cambios**: Limpia el working directory con `git restore` y `git clean`

### 🌐 Integración GitHub

- **Creación de repositorios**: Inicializa repos en GitHub directamente desde la app
- **Token seguro**: Almacenamiento cifrado de Personal Access Tokens (PAT)
- **Visibilidad configurable**: Creación de repos públicos o privados
- **Commit inicial**: Primer commit y `push` automáticos al crear repos

### ⌨️ Atajos de teclado (issue #4)

| Teclas | Acción |
| --- | --- |
| `Ctrl+P` | Actualizar repositorio (`pull`) |
| `Ctrl+S` | Subir cambios (`commit` + `push`) |
| `Ctrl+B` | Cambiar rama |
| `Ctrl+L` | Ver logs |
| `Ctrl+,` | Configuración avanzada |
| `F5` | Refrescar el estado Git local (sin conexión a Internet) |
| `Ctrl+Mayús+C` | Comprobar cambios (incluye consulta remota) |

Los atajos se muestran en los menús. Las operaciones destructivas y de publicación conservan sus diálogos de confirmación y controles de cancelación.

### 📊 Barra de estado (issue #8)

La barra inferior indica el repositorio, la rama actual, el número de archivos con cambios
(incluidos los no versionados), commits por delante/detrás del *upstream* y el resultado
registrado de la última operación de red Git. El estado se actualiza al abrir un repositorio,
terminar operaciones y periódicamente, sin bloquear la interfaz.

**Importante:** «No verificada» significa que no se ha ejecutado una comprobación de red;
la existencia de `origin` no garantiza conectividad. Las cifras ahead/behind son locales
respecto a las referencias remotas guardadas por el último `fetch` (no una consulta en vivo).

### Pestañas de actividad (mejora issue #31)

La pantalla principal distingue las pestañas **Cambios**, **Historial** (últimos 50 commits locales, sin conexión de red) y **Consola Git** (mensajes de la sesión). Las pestañas superiores siguen sirviendo para cambiar de repositorio. El historial de actividad y la consola se conservan por repositorio durante la sesión. Doble clic sobre un commit copia su SHA.

### 🎨 Experiencia de usuario

- **Actualización sin bloqueo**: Operaciones Git en segundo plano con ProgressBar animado
- **Feedback visual claro**: Indicadores de estado, logs detallados y confirmaciones de éxito/error
- **Temas visuales**: Modo claro/oscuro persistente en los formularios, con iconos modernos opcionales
- **Logs integrados**: Registro completo de operaciones con limpieza automática
- **Configuración persistente**: Preferencias guardadas en JSON

### Visor de diferencias (issue #6)

Desde **Git → Ver diferencias (diff)…** puedes revisar cambios locales, sin modificar archivos. La opción **Ajustar líneas** está activada por defecto para ver líneas largas sin desplazamiento horizontal. Desactívala si prefieres conservar el formato original del diff.

### 🖥️ Interfaz adaptable (issue #31)

- **Formulario principal:** cabecera del repositorio, barra de seis acciones y panel de actividad Git adaptable al tamaño de la ventana.
- **Configuración:** apartados de Repositorio Git, Apariencia, Registro de actividad y Seguridad.
- **Temas:** modos claro y oscuro coherentes en los dos formularios, menús desplegables incluidos.
- **Diseño visual:** todos los controles se mantienen en los archivos `.Designer.cs` y se editan desde el diseñador de Windows Forms de Visual Studio; la lógica de eventos y los colores dinámicos permanecen en `.cs`.
- **Comprobado en Windows:** guardado de configuración, modo oscuro de Configuración y redimensionamiento de la ventana principal.

### 🔐 Seguridad

- **Windows DPAPI** para tokens PAT
- **Migración compatible** desde el cifrado AES anterior
- **Protección por usuario de Windows** mediante DPAPI
- **Almacenamiento local seguro**: `%LOCALAPPDATA%\AOUpdate\configGIT.json` fuera del repositorio

---

## 📋 Requisitos del sistema

- **Sistema operativo**: Windows 10/11 (x64)
- **Runtime**: .NET 8.0 Runtime (incluido en versión portable)
- **Git**: Git para Windows instalado y disponible en PATH
- **GitHub**: Personal Access Token (PAT) con permisos `repo` (solo para creación de repos)

---

## 🚀 Instalación

### Método recomendado: Instalador
1. Descarga `AOUpdate_1.0.4_Setup.exe` desde [Releases](https://github.com/scorpio21/AOUpdate/releases)
2. Ejecuta como administrador
3. Sigue el asistente de instalación

### Método alternativo: Portable
1. Descarga `AOUpdate_1.0.4_Portable.zip`
2. Extrae en la carpeta deseada
3. Ejecuta `AOUpdate.exe`

---

## 🏷️ Gestión de Tags

Desde **Git → Gestionar Tags…** puedes crear etiquetas anotadas, consultar las locales y publicadas en `origin`, publicarlas, ver el commit de una etiqueta (HEAD separado) y eliminarlas con confirmación. El borrado remoto es opcional y requiere activarlo expresamente. El formulario respeta los temas claro y oscuro.

## 🔧 Guía de uso

### Configuración inicial
1. **Seleccionar repositorio**: `Archivo → Elegir ruta del repo`
2. **Verificar conexión**: `Git → Comprobar cambios`

### Operaciones esenciales

| Operación | Menú | Descripción |
|-----------|------|-------------|
| **Actualizar repositorio** | `Git → Actualizar Cambios` | Trae commits nuevos con ProgressBar y SHA tracking |
| **Verificar estado** | `Git → Comprobar cambios` | Compara local vs remoto y detecta cambios locales |
| **Subir cambios** | `Git → Subir Cambios` | Flujo completo add → commit → push |
| **Cambiar rama** | `Git → Cambiar Rama` | Selector visual de ramas |
| **Ver commits nuevos** | `Git → Ver Commits nuevos` | Commits en remoto no presentes localmente |
| **Ver historial** | `Git → Ver Commits Recientes` | Últimos 10 commits del historial |

### Creación de repositorios GitHub

1. `Git → Crear repo en GitHub...`
2. Configurar nombre, visibilidad y token PAT
3. Seleccionar carpeta local a inicializar
4. Confirmar y esperar el proceso completo

### Personalización

- **Tema visual**: `Apariencia → Modo claro/oscuro`
- **Iconos**: `Apariencia → Iconos modernos`
- **Gestión de logs**: `Herramientas → Ver/Limpiar logs`

---

## 🔒 Gestión segura de tokens

### ¿Qué tipo de token necesito?

- **Personal Access Token (PAT)** de GitHub
- **Permisos requeridos**: `repo` (acceso completo a repositorios)

### ¿Cómo se protege el token?

- **Protección DPAPI** asociada al usuario de Windows
- **Almacenamiento local**: `%LOCALAPPDATA%\AOUpdate\configGIT.json` (nunca se sube al repositorio)
- **No portable**: El cifrado es específico de la máquina y usuario actual

---

## 🏗️ Desarrollo y compilación

### Entorno de desarrollo

- **Framework**: .NET 8.0
- **Arquitectura**: WinForms con parciales separados por funcionalidad
- **Lenguaje**: C# 12

### Compilación desde fuente

```powershell
# Clonar repositorio
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate

# Compilar en modo Release
dotnet build -c Release

# Publicar como archivo único
dotnet publish AOUpdate.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o publish/win-x64-singlefile
```

### Generación de instalador

```powershell
# Requiere Inno Setup 6
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" /Sspawn=0 /V=1 /O"$pwd\publish" "$pwd\installer.iss"
```

---

## 📁 Estructura del proyecto

```text
AOUpdate/
├── 📁 Forms/FrmAOgodot/           # Lógica parcial del formulario principal
│   ├── FrmAOgodot.Git.cs          # Operaciones Git (fetch, pull, push, etc.)
│   ├── FrmAOgodot.Menu.cs         # Definición de menús y eventos
│   ├── FrmAOgodot.Logging.cs      # Sistema de logs y ProgressBar
│   ├── FrmAOgodot.Config.cs       # Gestión de configuración
│   ├── FrmAOgodot.FileSystem.cs   # Operaciones de sistema de archivos
│   └── FrmAOgodot.Apariencia.cs   # Temas visuales y personalización
├── 📄 Forms/FrmAOgodot.Designer.cs  # Controles del formulario principal
├── 📄 Forms/FrmConfiguracion.Designer.cs # Controles del formulario de configuración
├── 📁 Core/
│   ├── Configuracion.cs           # Configuración general de la aplicación
│   └── ConfigGit.cs              # Gestión segura de tokens GitHub
├── 📁 img/                        # Recursos visuales e iconos
├── 📁 .github/workflows/          # CI/CD con GitHub Actions
├── 📄 installer.iss               # Script de Inno Setup
├── 📄 CHANGELOG.md                # Historial de cambios
└── 📄 README.md                   # Este archivo
```

---

## 🤝 Contribuir al proyecto

1. **Fork** del repositorio
2. **Crear rama** de funcionalidad: `git checkout -b feature/nueva-funcionalidad`
3. **Commit** descriptivo: `git commit -m 'feat: agregar nueva funcionalidad'`
4. **Push** a la rama: `git push origin feature/nueva-funcionalidad`
5. **Pull Request** con descripción detallada

### Estándares de código

- **C# 12** con convenciones Microsoft
- **Comentarios XML** en métodos públicos
- **Separación de responsabilidades** por archivos parciales
- **Manejo de excepciones** con logging adecuado

---

## 📄 Licencia

Consulta las condiciones de licencia del repositorio. Antes de afirmar una licencia MIT, comprueba que exista el archivo `LICENSE` correspondiente.

---

## 📞 Soporte y comunidad

- **🐛 Reportar issues**: [GitHub Issues](https://github.com/scorpio21/AOUpdate/issues)
- **💬 Discusiones**: [GitHub Discussions](https://github.com/scorpio21/AOUpdate/discussions)
- **📖 Documentación**: [Wiki del proyecto](https://github.com/scorpio21/AOUpdate/wiki)

---

<div align="center">

**AOUpdate v1.0.5 (en desarrollo)** - *Gestión Git profesional para Windows*

🚀 Desarrollado con .NET 8.0 ❤️ WinForms

</div>


### Cancelación de Git (issue #7, fase inicial)
«Actualizar», «Comprobar», «Commit + Push» y «Cambiar rama» admiten cancelación. Tras cancelar un push, comprueba el estado local y remoto antes de repetirlo.

### Cancelación de Git (issue #7, fase 3)

Las acciones Actualizar, Comprobar, Commit + Push, Cambiar rama, Ver commits nuevos, Ver commits recientes y Descartar permiten solicitar cancelación. Antes de descartar cambios se muestra una vista previa de los archivos que se modificarían o borrarían. No hay reversión automática de operaciones destructivas interrumpidas. Crear repositorios GitHub todavía no admite cancelación.

### Cancelar la creación de repositorios GitHub

La creación y publicación puede cancelarse mediante el botón **Cancelar**. Si GitHub ya creó el repositorio, cancelar no lo elimina. Antes de volver a intentar, revisa el repositorio remoto y el estado del commit local.


El diálogo **Subir cambios** respeta el tema claro/oscuro seleccionado.

### Historial de actividad por repositorio (issue #9)

Cada repositorio conserva sus mensajes de «Actividad Git» mientras AOUpdate permanece abierto. Al alternar entre la lista lateral o las pestañas, se recupera el historial del repositorio seleccionado sin repetir notificaciones Toast. Este historial no se guarda entre ejecuciones.

### Menú contextual de Windows (issue #12)

En **Herramientas → Configuración**, sección **Explorador de Windows**, puedes activar o desactivar la entrada «Abrir con AOUpdate» sin permisos de administrador.
Aparece al hacer clic derecho sobre carpetas y sobre el fondo de una carpeta; en Windows 11 puede estar en **Mostrar más opciones**.
La ruta seleccionada se incorpora a la lista de repositorios de AOUpdate solo si es un repositorio Git válido. No ejecuta pull, push ni comandos destructivos.
Si mueves el ejecutable, desactiva y vuelve a activar la opción para actualizar su ruta.


### Gráfico visual de commits (issue #14)

En **Git → Gráfico de commits…**, los commits se muestran como nodos unidos por líneas de color según relaciones padre-hijo; los merges presentan conexiones múltiples. Haz clic en un nodo o fila para ver los detalles y copiar el SHA. El visor consulta hasta 200 commits locales y no modifica el repositorio.

### Resolución visual de conflictos (issue #15)

Desde **Git → Resolver conflictos...**, AOUpdate lista archivos sin fusionar, permite comparar base, local (*ours*) y el otro lado (*theirs*), editar el resultado y guardarlo tras confirmación con `git add`. Comprueba que el archivo no haya cambiado durante la edición. No hace `merge --continue`, `rebase --continue` ni commits automáticos. La función está destinada a conflictos de texto UTF-8; los binarios y algunos conflictos de borrado deben resolverse con Git externamente. En un rebase, *ours* y *theirs* pueden referirse a lados distintos de los esperados.

### GitLab — proyectos (issue #16)

En **Git → GitLab — Proyectos...** se pueden consultar proyectos accesibles con un token personal (ámbito `api`), crear proyectos privados o públicos y copiar la URL HTTPS de clonación. Admite `https://gitlab.com` y servidores HTTPS propios (en la raíz del dominio). El token se usa en la petición y **no se guarda** ni se incluye en URLs ni logs. El botón Crear solicita confirmación.

**Alcance:** la creación mediante la API no publica los archivos locales ni configura `origin` automáticamente. Para trabajar con un repositorio GitLab ya clonado, añádelo al panel lateral de AOUpdate: las operaciones Git existentes funcionan con su remoto configurado. La API devuelve hasta 500 proyectos, en 5 páginas.

### Estadísticas del repositorio (issue #17)

Desde **Git → Estadísticas del repositorio…** consulta hasta 2.000 commits de las ramas locales (sin `fetch`). Muestra los autores principales, una línea de actividad de los últimos 12 meses, total de commits, merges y días activos. La ventana es de solo lectura, admite cancelación y respeta el tema claro/oscuro. No se presentan estas cifras como una calificación de calidad del código.

### Actualizaciones desde GitHub Releases (issue #18)

Al abrir AOUpdate se realiza una comprobación discreta (sin bloquear el inicio) y se muestra un aviso si existe una versión nueva. Desde **Ayuda → Buscar actualizaciones...** se consulta la última Release de `scorpio21/AOUpdate` y se comparan las versiones. Se muestran las notas y el enlace a GitHub. Si GitHub publica un instalador `.exe` con `digest: sha256:...`, se permite descargarlo, verificar la huella digital y ejecutar Inno Setup **solo tras dos confirmaciones expresas**. No se ejecutan ZIP ni instaladores sin digest verificable. Se puede cancelar la consulta/descarga. El instalador se guarda temporalmente fuera del repositorio y el programa se cierra tras lanzarlo.

Para repositorios privados, la consulta utiliza el PAT de GitHub previamente guardado y protegido con DPAPI (si está disponible). **La descarga directa de assets privados puede requerir autenticación adicional**; si falla, abre la Release en GitHub y descarga manualmente. Un lanzamiento exitoso del instalador no garantiza que termine de instalarse: hay que comprobar la versión tras volver a abrir AOUpdate. No se comprueba firma Authenticode, por lo que conviene revisar la procedencia del instalador.

### Disposición del espacio de trabajo (issue #22)
En la zona de actividad, pulsa con el botón derecho sobre las pestañas y elige **Desacoplar Consola Git**. La ventana independiente permite consultar los mensajes mientras trabajas. Pulsa **Acoplar** o cierra esa ventana para devolver la pestaña al programa. La ventana recuerda su tamaño.

### Disposición de ventanas (issue #22, fase 3)
- Se recuerda la posición, tamaño y maximización de la ventana principal.
- Se recuerda la posición y el tamaño de la Consola Git flotante. Si la aplicación se cierra con la consola flotante abierta, volverá a abrirse así.
- Si se desconecta un monitor, ambas ventanas se recolocan dentro de una pantalla disponible.
- Pulsar «Acoplar» o cerrar la consola con X deja la consola integrada para el próximo inicio.

### Personalizar el acento (issue #21, fase 1)
En **Apariencia → Personalizar color de acento…** se puede elegir un color, previsualizarlo, guardarlo o restaurar el predeterminado. Se conserva entre sesiones sin alterar los fondos y textos de los temas claro/oscuro.


### Temas personalizados (issue #21, fase 2)
Desde **Apariencia → Personalizar color de acento...** se puede elegir color de acento, fondo, paneles y texto, además de un fondo JPG/PNG de hasta 8 MB y 16 megapíxeles. Los paneles se mantienen opacos para preservar la legibilidad; un color de texto con contraste insuficiente se sustituye automáticamente. **Restablecer** recupera los valores por defecto. Los perfiles guardados se describen en la fase 3.

### Perfiles de temas (issue #21, fase 3)
En Apariencia → Editor de temas puedes poner nombre a un perfil, guardarlo, cargarlo o eliminarlo. Al cargarlo pulsa **Guardar** en el editor para aplicarlo. Los fondos JPG/PNG se copian a `%LOCALAPPDATA%\AOUpdate\temas\imagenes` para conservarlos aunque se mueva la imagen original. Los perfiles se guardan en `%LOCALAPPDATA%\AOUpdate\temas\perfiles.json`. Al aplicar una imagen desde un perfil, se conserva una copia activa independiente para que eliminar el perfil no quite el fondo aplicado.

### Pull Requests y Merge Requests (issue #20, fase 1)
En **Git → Pull Requests / Merge Requests...** se pueden consultar solicitudes abiertas o cerradas de GitHub y GitLab. El token es opcional para repositorios públicos, se introduce solo durante la consulta y no se guarda. Permite abrir solicitudes en el navegador. La publicación de comentarios y revisiones está disponible en la fase 3.


### Revisiones de código (issue #20, fase 2)
En **Git → Pull Requests / Merge Requests**, selecciona una solicitud y pulsa **Comentarios**.
GitHub muestra comentarios generales y estados de revisión. GitLab muestra notas del Merge Request.
La consulta es de solo lectura; la publicación se realiza por separado en «Publicar…».
Se muestran como máximo 100 entradas por endpoint.

### Publicar comentarios y revisiones (issue #20, fase 3)
En **Git → Pull Requests / Merge Requests → Comentarios → Publicar...** puedes enviar comentarios a GitHub o GitLab, aprobar solicitudes y (solo en GitHub) solicitar cambios. Es necesario introducir un token con permisos de escritura en el visor. Cada envío requiere confirmación; no se reintentan las operaciones POST para evitar duplicados. Si la conexión falla, comprueba en el navegador si se publicó antes de repetir la operación. El token no se guarda.

### Navegación en revisiones y errores de API (v1.0.5)
Al abrir Pull Requests/Merge Requests, **Comentarios** o **Publicar**, la ventana anterior se oculta temporalmente. Al cerrar la siguiente vuelve a mostrarse conservando filtros, selección y texto. Esta navegación se aplica al flujo de revisiones, sin alterar las demás herramientas.
Si GitHub o GitLab rechazan una operación, AOUpdate muestra el código HTTP y, cuando está disponible, un mensaje resumido de la API; no muestra respuestas completas ni tokens.

### Recordar tokens de Pull Requests / Merge Requests (v1.0.5)

En el visor, marca **Recordar token en este PC (DPAPI)** y pulsa **Consultar** para guardar el token cifrado. Al abrir de nuevo la ventana se carga automáticamente. **Eliminar token guardado** borra únicamente la credencial del proveedor o servidor seleccionado. Si desmarcas la casilla, el token actual se utiliza solo durante esta sesión; el token anteriormente guardado permanece hasta eliminarlo expresamente. Para GitLab, cada servidor HTTPS tiene su propia credencial.

Los tokens del visor se guardan en `%LOCALAPPDATA%\AOUpdate\review_tokens.json`, fuera del repositorio Git. El archivo solo contiene datos cifrados con DPAPI de la cuenta actual de Windows. No exportar ese archivo ni registrarlo en logs. Si un token se revoca, debe eliminarse también de AOUpdate.


### Auditoría de operaciones Git (issue #26, fases 1 y 2)

Desde **Herramientas → Auditoría Git…** se pueden consultar las operaciones Git registradas por AOUpdate, filtrarlas por fecha, repositorio, acción y resultado, y exportarlas a CSV. El registro se almacena localmente en `%LOCALAPPDATA%\AOUpdate\auditoria-git.jsonl`. No guarda tokens, argumentos ni salida de comandos. El historial solo incorpora operaciones futuras ejecutadas por el proceso auditado; no reconstruye operaciones anteriores.

### GitHub Issues en commits (Issue #29)

En «Commit + Push» puedes escribir una incidencia GitHub (`29` o `#29`). Sin activar la casilla se añade `Refs #29` al mensaje. Al marcar «Solicitar cierre al hacer push» se añade `Fixes #29`. GitHub interpreta esta palabra clave cuando el commit se integra en la rama predeterminada del repositorio; subir a otras ramas no asegura el cierre. No se consulta ni modifica Jira, y no hay cierre directo vía API en esta fase.

### Selección de archivos al subir cambios

En **Commit + Push** se muestran casillas por archivo (incluye altas, bajas y renombrados). Solo los marcados se añaden al commit. Antes de preparar la selección, AOUpdate desmarca en el índice los cambios previamente preparados (`git reset --mixed -q`), **sin eliminar archivos ni modificaciones del directorio de trabajo**. El estado staged de los elementos excluidos no se conserva. Los archivos ZIP generados deberían mantenerse excluidos mediante `.gitignore`.

### Consulta de Issues GitHub (Issue #29)

En «Commit + Push», escribe el número de issue y pulsa «Consultar» para visualizar su título y estado. AOUpdate consulta el repositorio GitHub configurado como `origin`. Para incidencias públicas puede consultar sin token; para repositorios privados admite un token con acceso al repositorio y permiso de lectura de Issues, introducido temporalmente o recuperado si se guardó previamente con DPAPI. La consulta no modifica la incidencia ni obliga a consultarla antes del commit.

### Consultar GitHub Issues de repositorios privados

En «Commit + Push», escribe la incidencia y pulsa «Consultar». AOUpdate puede cargar el token GitHub que ya se guardó (optativamente) en el visor de revisiones, cifrado con DPAPI para el usuario de Windows. También puedes pegar un token temporal en el nuevo campo (oculto); no se guarda desde esta ventana ni se añade al commit. Para repositorios privados el token debe tener acceso al repositorio y permiso **Issues: Read** (o acceso equivalente). Si no tienes token, las incidencias públicas siguen pudiendo consultarse.

### Seleccionar una Issue abierta (Issue #29)
En **Commit + Push**, pulsa **Ver abiertas** para cargar hasta 500 entradas abiertas del repositorio `origin`. Selecciona una con doble clic o con **Seleccionar**; se rellenará el número. Usa un token con permiso de lectura de Issues para repositorios privados. No se muestran pull requests. La consulta no modifica ni cierra incidencias.

### GitHub Issues: detalles (Issue #29)
Tras consultar una incidencia o elegirla con «Ver abiertas», usa «Detalles» para ver título, estado, autor, etiquetas y descripción. «Abrir GitHub» abre la URL validada en tu navegador; ninguna de estas acciones modifica la incidencia. La consulta privada utiliza el token existente o temporal.

**Compatibilidad de compilación:** Las integraciones con registro de Windows y protección de tokens DPAPI comprueban que se ejecutan en Windows.

### Edición y eliminación de comentarios de Issues
En **Commit + Push → Detalles → Comentarios**, selecciona un comentario para ver su contenido. Si pertenece al usuario autenticado, se habilitan **Editar** y **Eliminar**. Editar carga el texto en el editor; **Guardar edición** solicita confirmación y actualiza el comentario. **Eliminar** pide confirmación y realiza el borrado remoto. Se requiere un token con permisos de escritura de Issues.

### Gestión de etiquetas y asignados — Issue #29
En **Commit + Push → Consultar Issue → Detalles → Gestionar**, se pueden actualizar por separado las etiquetas y los nombres de usuario asignados (separados por comas). Se muestran los valores actuales antes de editar. Pulsar **Guardar etiquetas** o **Guardar asignados** solicita confirmación y envía un PATCH que modifica únicamente el campo elegido. Un campo vacío elimina todos los valores de ese campo: comprueba el diálogo antes de confirmar. Se necesita token GitHub con permiso **Issues: Read and write**. Los nombres de usuario deben existir y tener acceso al repositorio cuando GitHub lo exija. El token nunca se incluye en el mensaje de commit ni en la auditoría.

### Cambiar el estado de una Issue (Issue #29)
Desde **Commit + Push → Consultar → Detalles → Gestionar**, utiliza **Cerrar incidencia** o **Reabrir incidencia**. Se solicita confirmación y un token con permiso de escritura de Issues. El resto de los campos no se modifica.

### Navegación entre ventanas
Las ventanas modales de AOUpdate ocultan temporalmente la anterior y la recuperan al cerrarse. La consola desacoplada sigue siendo una ventana flotante y los selectores del sistema operativo conservan su comportamiento nativo.

### Buscar en «Ver abiertas» (Issue #29)

El selector permite filtrar las incidencias abiertas descargadas por número (por ejemplo `#29`), título, etiqueta o usuario asignado. La búsqueda se realiza en memoria, sin nuevas peticiones a GitHub; se muestra el número de coincidencias y hay que seleccionar una incidencia antes de confirmar.

### Nota de compatibilidad del editor de recursos (.NET 8)

Los recursos gráficos incorporados en `Properties/Resources.resx` se guardan como `System.Byte[]` para ser legibles por el editor de recursos de Visual Studio sin resolver tipos de `System.Drawing`. Se mostrarán como datos binarios en el editor, lo que es normal.

Para usar los iconos de formulario, utiliza `AOUpdate.Core.IconosAplicacion.Principal`, `.CommitPush`, `.SelectorIssues`, `.ComentariosIssue`, `.GestionIssues` o `.AuditoriaGit`. Para mostrar un PNG incrustado en un control: `AOUpdate.Core.IconosAplicacion.CrearImagen(Properties.Resources.IconoCommitPush)` devuelve un `Bitmap`. No se requiere conservar los PNG externos para compilar.

### Jira Cloud — consulta (Issue #29)

Desde **Commit + Push**, escribe una clave como `PROY-123` y pulsa **Consultar Jira**. Introduce la URL HTTPS de tu sitio `https://empresa.atlassian.net`, el correo de tu cuenta Atlassian y un token de API con permiso de lectura de incidencias. Se mostrarán el título y estado de la incidencia.

La consulta utiliza `GET /rest/api/3/issue/{clave}?fields=summary,status` y no modifica la incidencia. **El almacenamiento de credenciales es opcional y, si se activa, se protege con DPAPI en el perfil local de Windows**; AOUpdate no los guarda ni los añade al commit. Para Jira Server/Data Center o dominios personalizados se necesitará una integración posterior.

### Consulta Jira: abrir en el navegador

Tras consultar correctamente una incidencia Jira Cloud, **Abrir en Jira** abre la ficha en el navegador predeterminado. El botón se desactiva cuando cambia el sitio, la clave o las credenciales. La URL se construye únicamente con la dirección Jira Cloud y clave validadas; no se incluyen tokens.

### Jira Cloud — consulta y gestión de comentarios (Issue #29)

Después de consultar correctamente una incidencia Jira, pulsa **Comentarios** para ver hasta 50 comentarios, con autor, fecha y contenido interpretado del formato ADF. Desde la misma ventana puedes **publicar** comentarios y, si eres su autor, **editar o eliminar** los propios, siempre con confirmación y los permisos correspondientes de Jira. AOUpdate verifica la autoría mediante el `accountId` de Atlassian antes de modificar o borrar un comentario. La ventana reutiliza las credenciales de Jira sin incorporarlas a los logs ni al mensaje del commit.

### Iconos de las ventanas de Jira

`FrmConsultaJira`, `FrmGestionJira` y `FrmComentariosJira` usan iconos propios almacenados como `byte[]` en `Properties/Resources.resx`, para evitar errores del editor de recursos de Visual Studio. Sus PNG e ICO originales también se encuentran en `img/img_frm/`. Los iconos de título se obtienen a través de `Core/IconosAplicacion.cs`.

### Listado de incidencias Jira (Issue #29)

Desde **Consultar Jira → Incidencias**, busca incidencias del proyecto con filtros de estado, asignación (todos / yo / sin asignar), etiqueta y texto. La ventana usa la API Jira Cloud `POST /rest/api/3/search/jql`, muestra hasta 50 resultados por página, usa `nextPageToken` para navegar y permite consultar, gestionar, comentar y abrir la incidencia seleccionada. El diseñador visual se encuentra en `Forms/FrmIncidenciasJira.Designer.cs` y dispone de icono propio incrustado como `byte[]` en `Properties/Resources.resx`.

### Navegación directa desde Incidencias Jira

Doble clic o **Consultar** sobre una fila abre los detalles (clave, resumen y estado) sin volver a pedir credenciales. Desde esa ventana se puede actualizar, gestionar, comentar o abrir la incidencia en Jira Cloud. El formulario `FrmDetalleJira` se puede editar en el diseñador de Visual Studio.

## Gestión Jira: datos actuales y búsqueda de usuarios

- `Gestionar Jira` muestra explícitamente estado, responsable y etiquetas actuales.
- El selector de estado contiene transiciones posibles, no todos los estados de Jira.
- La lista de usuarios es una búsqueda bajo demanda; al abrir se indica cómo buscar.
- Las etiquetas se precargan en el campo de edición sin modificar Jira hasta confirmar.


## Crear incidencias en Jira (Issue #29)

Desde **Incidencias Jira → Nueva**, elige proyecto, carga los tipos permitidos, escribe resumen y descripción opcional y confirma. El formulario usa REST API v3, contraseña de aplicación ya facilitada, descripción ADF y contiene `FrmCrearJira.Designer.cs` para el diseñador de Visual Studio. Necesita permiso **Crear incidencias** y puede requerir más campos obligatorios según la configuración de Jira; si Jira rechaza el envío, la interfaz lo comunica y no reintenta automáticamente.

### Edición de incidencias Jira (Issue #29)
Desde **Incidencias Jira → doble clic → Editar** puedes cambiar el resumen y la descripción. AOUpdate carga los valores actuales y pide confirmación antes de enviar los cambios. Los campos no modificados se mantienen intactos. Si la descripción de Jira contiene formato enriquecido, la aplicación bloquea su edición para evitar perder ese formato (el resumen sigue siendo editable). El formulario `FrmEditarJira` está separado en `.cs` y `.Designer.cs`, con icono específico integrado en los recursos.


### Corrección del diseñador WinForms (Issue #29)

- Los formularios de GitHub Issues `FrmIssueGestion` y `FrmIssueComentarios` tienen controles editables en sus respectivos `.Designer.cs` y constructores de diseño sin parámetros.
- Se sustituyeron bucles no compatibles con el diseñador por propiedades individuales en `FrmResolverConflictos`, `FrmGitLab`, `FrmEditorTema` y `FrmCrearJira`.
- En `FrmAuditoria` se reemplazó un controlador lambda del `.Designer.cs` por un método de evento con nombre.
- Se conserva la lógica de GitHub/Jira y los iconos existentes.
- El diseñador de Visual Studio fue comprobado en Windows; ejecuta `dotnet clean`, `dotnet test` y `dotnet build AOUpdate.csproj` para validar cambios nuevos.

## Issue #29 — Prioridades de Jira

En «Gestionar Jira» se muestra la prioridad actual y se pueden seleccionar las prioridades disponibles de Jira Cloud. El cambio requiere confirmación, actualiza únicamente `fields.priority` y refresca los datos. Los controles están en `FrmGestionJira.Designer.cs` para poder editarlos visualmente.

**Adjuntos Jira:** desde Detalle Jira → Adjuntos puedes consultar, descargar y subir archivos (límite preventivo: 25 MB por subida); se requieren los permisos de Jira correspondientes. Los iconos están integrados como recursos binarios y el formulario dispone de `.Designer.cs`.

### Eliminación múltiple de adjuntos Jira (Issue #29)

En **Detalle Jira → Adjuntos**, selecciona varios archivos con Ctrl o Mayús y pulsa **Eliminar varios**. Se muestra una confirmación con sus nombres. El borrado es irreversible y se realiza secuencialmente; si Jira rechaza un archivo, los anteriores ya eliminados no se recuperan. Máximo 20 adjuntos por operación.

### Progreso de adjuntos Jira

Las subidas, descargas y eliminaciones múltiples informan del archivo en curso en el hilo de la interfaz WinForms; si la ventana se cierra, no se intenta modificar controles destruidos.

### Visibilidad de tokens (Issue #25)

En GitHub/GitLab y Jira, el botón del mono alterna entre ojos tapados (token oculto) y descubiertos (token visible). Las imágenes están incrustadas como bytes en `Properties/Resources.resx` y los controles siguen editables mediante el diseñador de Visual Studio. El botón «Copiar» transfiere el token al portapapeles de Windows; evita compartirlo y limpia el portapapeles después de utilizarlo.

### Aviso preventivo de tokens en GitHub Issues (Issue #25)

En **Commit + Push → Consultar Issue** y **Ver abiertas**, AOUpdate avisa cuando GitHub incluye en la respuesta HTTP una fecha de caducidad del token a 14 días o menos. No realiza consultas adicionales, no guarda esa fecha ni modifica el token. No se muestra aviso cuando la fecha no está disponible o la consulta falla. El aviso también está disponible en el visor de Pull Requests. Para renovar un PAT, genera uno nuevo desde GitHub y sustitúyelo manualmente.

### Renovación manual asistida de tokens GitHub (Issue #25, fase 5)

Cuando GitHub indique que quedan 14 días o menos para el vencimiento del token, AOUpdate permite elegir si quieres revisarlo en ese momento. Al aceptar, selecciona el campo del token para introducir uno nuevo, sin repetir la consulta ni enviar o cambiar credenciales automáticamente. El aviso no se repite para la misma fecha en la misma ventana, excepto si cambias el token. La emisión de un token nuevo se realiza desde GitHub. Los tokens PAT de GitHub no tienen un mecanismo universal de renovación automática.


### Análisis de código (en desarrollo)

El motor inicial de análisis local detecta espacios al final de las líneas, líneas largas y bloques de seis líneas idénticas. Excluye carpetas generadas como `bin`, `obj` y `.git`. Desde **Herramientas → Analizar código...** se abre una ventana WinForms con selección de carpeta, análisis en segundo plano, filtro por regla y copia de hallazgos. Todos los controles están en `FrmAnalizadorCodigo.Designer.cs` y admiten edición visual en Visual Studio. No equivale a un linter completo; para C# incluye la métrica sintáctica de complejidad descrita anteriormente.

El analizador valida también la **sintaxis de JSON y XML**: los hallazgos `JSON_INVALIDO` y `XML_INVALIDO` indican una línea aproximada y pueden filtrarse. XML no permite declaraciones DTD ni acceso a recursos externos. No se comprueban esquemas JSON/XML ni se ejecutan herramientas externas; existen comprobaciones sintácticas opcionales de C# (Roslyn), PHP y JavaScript.

En el analizador, un **doble clic sobre un hallazgo** abre un visor de solo lectura en la línea correspondiente, sin requerir editores externos.


### Analizador: comprobación opcional de PHP

En **Herramientas → Analizar código**, marca **PHP -l (opcional)** para comprobar sintaxis con `php.exe` instalado en el PATH del sistema. Se ejecuta `php -n -l` sin shell y sin ejecutar los scripts; hasta 100 archivos PHP, de 1 MB como máximo, con límite de 10 segundos por archivo. Los resultados aparecen bajo la regla `PHP_SINTAXIS`. Si PHP no está instalado, la aplicación informa del motivo y conserva los resultados del análisis interno. No es necesario PHP para utilizar el resto de funciones.


**Analizador de código — JavaScript (opcional):** marca «JS (Node --check)» para comprobar la sintaxis de `.js`, `.mjs` y `.cjs`. Requiere `node.exe` en PATH; no ejecuta scripts. El linter PHP y las validaciones internas siguen disponibles. Se comprueba la cantidad configurable de archivos JavaScript de 1 MB como máximo, con 10 segundos por archivo.

### Diagnóstico de errores de Git

Si falla un push, AOUpdate presenta un diálogo que permanece abierto hasta cerrarlo, con el código de salida, categoría orientativa y ambas salidas de Git. Se puede copiar el detalle; revisa los datos privados antes de compartirlo, incluso tras el ocultamiento de patrones comunes de credenciales. La auditoría y su CSV guardan código y categoría, no la salida libre de Git. Los registros históricos siguen siendo legibles. No se cambia la autenticación ni se reintenta automáticamente el push.
