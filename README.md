# AOUpdate â€” v1.0.5 en desarrollo

**AplicaciÃ³n profesional de gestiÃ³n Git para Windows**
Interfaz WinForms (.NET 8.0) diseÃ±ada para simplificar operaciones Git con feedback visual claro y actualizaciones sin bloqueo.

---

**Visibilidad de tokens (Issue #25).** Los campos de token de Revisiones GitHub/GitLab, Consulta Jira y Commit + Push incluyen un monito para mostrar u ocultar el contenido y un boton para copiarlo. Se mantienen ocultos al abrir las ventanas. Al copiar, el token pasa al portapapeles de Windows, que conviene limpiar despues de usarlo.

**Aviso anticipado de caducidad (Issue #25, fase 3).** Al consultar Pull Requests de GitHub con un token, si GitHub envía la cabecera HTTP `GitHub-Authentication-Token-Expiration` y faltan 14 días o menos, AOUpdate avisa de la fecha. No realiza peticiones adicionales, no guarda esa fecha y no renueva ni revoca el token. Si GitHub no informa la fecha, no se muestra ningún aviso. GitLab y Jira mantienen sus avisos existentes de HTTP 401/403.

**Recuperación manual del token de GitHub Issues (Issue #25, fase 2).** En «Commit + Push», si «Consultar» o «Ver abiertas» recibe HTTP 401/403 al usar un token, AOUpdate ofrece revisar la credencial y selecciona su campo para sustituirla. Un 403 también puede indicar permisos insuficientes o límites de API. No hay renovación automática ni cambios en los tokens guardados por esta operación.

## IntegraciÃ³n de incidencias â€” Issue #29

**GitHub Issues.** En **Commit + Push** puedes buscar, consultar y gestionar incidencias (incluidos comentarios, etiquetas, responsables y estado). Al introducir un nÃºmero, AOUpdate aÃ±ade `Refs #N` al mensaje del commit; si activas **Solicitar cierre al hacer push**, aÃ±ade `Fixes #N`. GitHub puede cerrar la incidencia cuando ese commit llega a la rama predeterminada. El cierre real se verificÃ³ con la [Issue #32](https://github.com/scorpio21/AOUpdate/issues/32) y el [commit `09dc3fc`](https://github.com/scorpio21/AOUpdate/commit/09dc3fc607014c4e468fa1cc5b4fc7ba94fc8b75), el 23 de noviembre de 2026. No uses esta opciÃ³n para una incidencia que quieras mantener abierta.

**Jira Cloud.** AOUpdate permite listar y filtrar incidencias, crear y editar resumen/descripciÃ³n, gestionar estado, asignado, prioridad y etiquetas, y consultar, publicar, editar o eliminar comentarios segÃºn los permisos. Los adjuntos se pueden buscar, ordenar, subir, descargar y eliminar, individualmente o en lotes. Las operaciones de escritura piden confirmaciÃ³n. La conexiÃ³n puede recordarse opcionalmente en este PC mediante protecciÃ³n DPAPI de Windows.

**Referencia en commits Jira.** Introducir una clave como `AO-2` aÃ±ade `Refs AO-2` al mensaje. Esto **no cierra ni cambia el estado de Jira**: la relaciÃ³n visible con el commit depende de la integraciÃ³n de desarrollo configurada entre Jira y el repositorio Git.

**DiseÃ±o y validaciÃ³n.** Los formularios se mantienen editables en Visual Studio mediante `.Designer.cs`, con iconos propios almacenados en `Properties/Resources.resx` como `byte[]`. Se han comprobado el diseÃ±ador y las operaciones principales en Windows; la Ãºltima compilaciÃ³n y baterÃ­a completa de pruebas deben repetirse con el cÃ³digo actualizado antes de cerrar la Issue #29.

---

## ðŸ“¸ Captura

> La imagen puede corresponder a una versiÃ³n anterior; puede no reflejar las mejoras de v1.0.5.

<p align="center">
  <img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="450" />
</p>

---

## Jira Cloud: publicar comentarios (Issue #29)

En **Commit + Push â†’ Consultar Jira â†’ Consultar â†’ Comentarios**, se pueden leer comentarios y publicar uno nuevo. Introduce el texto en **Nuevo comentario**, pulsa **Publicar** y confirma. DespuÃ©s de publicar se actualiza el listado. Requiere una cuenta Jira con permisos para aÃ±adir comentarios. El token guardado sigue protegido con DPAPI; no se conserva el texto publicado en AOUpdate.

## Novedades de v1.0.5 (en desarrollo)

- **Jira Cloud (#29):** desde Â«Gestionar JiraÂ» se pueden consultar y actualizar las etiquetas de una incidencia con confirmaciÃ³n. Cambiar etiquetas no modifica el estado ni el responsable.


- **Jira Cloud (#29):** tras consultar una incidencia, el botÃ³n Â«GestionarÂ» permite seleccionar transiciones disponibles y buscar usuarios asignables, asignar o quitar el responsable. Todos los cambios requieren confirmaciÃ³n y permisos Jira.


- **Comentarios de Jira:** tras consultar una incidencia, los comentarios propios pueden editarse o eliminarse con confirmaciÃ³n. AOUpdate comprueba el identificador Atlassian `accountId` y vuelve a verificar la autorÃ­a antes de modificar; no modifica comentarios de otras cuentas.


- **Jira Cloud:** opciÃ³n Â«Recordar mis datos en este PCÂ» al consultar incidencias. Los datos se guardan cifrados para el usuario actual de Windows mediante DPAPI y se eliminan al desmarcarla (archivo `%LOCALAPPDATA%\AOUpdate\jira_credentials.dat`). Por seguridad, habilÃ­talo solo en equipos de confianza.


- **Jira (#29):** campo de clave tipo `PROY-123` en Commit + Push; aÃ±ade una referencia en el mensaje. Requiere conexiÃ³n Jiraâ€“Git para que Jira detecte el commit. La referencia del commit no provoca el cierre automÃ¡tico de Jira.


- **GitHub Issues (#29):** Â«Ver abiertasÂ» consulta hasta cinco pÃ¡ginas (500 entradas como mÃ¡ximo, incluidos pull requests que se descartan del listado).

- **GitHub Issues (#29):** desde Â«Commit + PushÂ» se pueden ver comentarios de una Issue consultada y publicar nuevos comentarios con confirmaciÃ³n explÃ­cita y token con permiso Issues: Read and write. El listado muestra hasta 100 comentarios.


- **Revisiones (issue #20):** `Git â†’ Pull Requests / Merge Requests...` permite consultar solicitudes abiertas y cerradas de GitHub y GitLab, abrirlas en la web y examinar comentarios y estados de revisiÃ³n desde **Comentarios**. **Solo lectura**: no publica comentarios ni aprobaciones. Los repositorios privados requieren token con permisos de lectura; el token de este visor no se guarda.
- **Editor de temas (issue #21):** `Apariencia â†’ Editor de temas` ofrece colores, imÃ¡genes JPG/PNG y perfiles para guardar, recuperar y eliminar configuraciones. Admite modos claro y oscuro.
- **DisposiciÃ³n (issue #22):** panel lateral redimensionable, consola Git desacoplable y recuperaciÃ³n de posiciÃ³n y tamaÃ±o de ventanas.
- **Rendimiento y red (issues #27 y #28):** reintentos limitados para consultas HTTP y cachÃ© del estado/historial local con invalidaciÃ³n.

La versiÃ³n publicada mÃ¡s reciente es **v1.0.4**; estas mejoras pertenecen al desarrollo de **v1.0.5**.

## Recursos grÃ¡ficos de formularios

El proyecto incluye iconos PNG reutilizables en `img/img_frm/`, expuestos ademÃ¡s desde `Properties.Resources` para asignarlos fÃ¡cilmente a `PictureBox`, botones y cabeceras visuales de los formularios.

Recursos disponibles:

- `IconoAplicacionAO`
- `IconoCommitPush`
- `IconoGestionEtiquetasAsignados`
- `IconoSelectorIssues`
- `IconoComentariosIssue`
- `IconoAuditoriaGit`

Para el icono del `.exe` y de la barra de tÃ­tulo es preferible seguir usando `img\aom.ico` o `img\updategit.ico`.

## âœ… CaracterÃ­sticas principales

### ðŸ”” Notificaciones Toast (issue #5)

AOUpdate muestra avisos emergentes **dentro de la aplicaciÃ³n** al concluir operaciones principales o cuando Git informa de un error. Se cierran automÃ¡ticamente o con el botÃ³n Ã— y respetan los temas claro y oscuro. La barra inferior muestra Â«Git en cursoÂ» durante una operaciÃ³n. No requiere permisos ni servicios de notificaciÃ³n de Windows.

### GrÃ¡fico de commits (issue #14)

Desde **Git â†’ GrÃ¡fico de commitsâ€¦** se abre un historial local de hasta 200 commits con lÃ­neas de ramas y merges (`git log --all --graph`). Al seleccionar un commit puedes consultar los detalles y copiar su SHA. Es una operaciÃ³n de solo lectura, cancelable y compatible con modo claro y oscuro; no ejecuta `fetch`.

### ðŸ”„ GestiÃ³n Git avanzada

- **Git Stash (issue #10)**: guardar, listar, previsualizar, aplicar, recuperar (pop) o eliminar cambios temporales desde `Git â†’ Gestionar Stash...`.

- **CancelaciÃ³n (fase inicial)**: el botÃ³n Cancelar detiene Actualizar y Comprobar mientras estÃ¡n en marcha. Tras cancelar un pull se recomienda revisar el estado con `git status`.

- **ActualizaciÃ³n inteligente**: Detecta commits nuevos en remoto y aplica `git pull` con feedback detallado (SHA antes/despuÃ©s, commits aplicados)
- **ComprobaciÃ³n de estado**: Verifica si estÃ¡s adelantado/atrasado respecto a `origin` y detecta cambios locales
- **Subida de cambios**: Flujo completo `add â†’ commit â†’ push` con mensaje de commit personalizado
- **GestiÃ³n de ramas**: Selector visual para cambiar entre ramas locales y remotas
- **Historial de commits**: Visualiza commits nuevos en remoto y commits recientes del historial
- **Descarte de cambios**: Limpia el working directory con `git restore` y `git clean`

### ðŸŒ IntegraciÃ³n GitHub

- **CreaciÃ³n de repositorios**: Inicializa repos en GitHub directamente desde la app
- **Token seguro**: Almacenamiento cifrado de Personal Access Tokens (PAT)
- **Visibilidad configurable**: CreaciÃ³n de repos pÃºblicos o privados
- **Commit inicial**: Primer commit y `push` automÃ¡ticos al crear repos

### âŒ¨ï¸ Atajos de teclado (issue #4)

| Teclas | AcciÃ³n |
| --- | --- |
| `Ctrl+P` | Actualizar repositorio (`pull`) |
| `Ctrl+S` | Subir cambios (`commit` + `push`) |
| `Ctrl+B` | Cambiar rama |
| `Ctrl+L` | Ver logs |
| `Ctrl+,` | ConfiguraciÃ³n avanzada |
| `F5` | Refrescar el estado Git local (sin conexiÃ³n a Internet) |
| `Ctrl+MayÃºs+C` | Comprobar cambios (incluye consulta remota) |

Los atajos se muestran en los menÃºs. Las operaciones destructivas y de publicaciÃ³n conservan sus diÃ¡logos de confirmaciÃ³n y controles de cancelaciÃ³n.

### ðŸ“Š Barra de estado (issue #8)

La barra inferior indica el repositorio, la rama actual, el nÃºmero de archivos con cambios
(incluidos los no versionados), commits por delante/detrÃ¡s del *upstream* y el resultado
registrado de la Ãºltima operaciÃ³n de red Git. El estado se actualiza al abrir un repositorio,
terminar operaciones y periÃ³dicamente, sin bloquear la interfaz.

**Importante:** Â«No verificadaÂ» significa que no se ha ejecutado una comprobaciÃ³n de red;
la existencia de `origin` no garantiza conectividad. Las cifras ahead/behind son locales
respecto a las referencias remotas guardadas por el Ãºltimo `fetch` (no una consulta en vivo).

### PestaÃ±as de actividad (mejora issue #31)

La pantalla principal distingue las pestaÃ±as **Cambios**, **Historial** (Ãºltimos 50 commits locales, sin conexiÃ³n de red) y **Consola Git** (mensajes de la sesiÃ³n). Las pestaÃ±as superiores siguen sirviendo para cambiar de repositorio. El historial de actividad y la consola se conservan por repositorio durante la sesiÃ³n. Doble clic sobre un commit copia su SHA.

### ðŸŽ¨ Experiencia de usuario

- **ActualizaciÃ³n sin bloqueo**: Operaciones Git en segundo plano con ProgressBar animado
- **Feedback visual claro**: Indicadores de estado, logs detallados y confirmaciones de Ã©xito/error
- **Temas visuales**: Modo claro/oscuro persistente en los formularios, con iconos modernos opcionales
- **Logs integrados**: Registro completo de operaciones con limpieza automÃ¡tica
- **ConfiguraciÃ³n persistente**: Preferencias guardadas en JSON

### Visor de diferencias (issue #6)

Desde **Git â†’ Ver diferencias (diff)â€¦** puedes revisar cambios locales, sin modificar archivos. La opciÃ³n **Ajustar lÃ­neas** estÃ¡ activada por defecto para ver lÃ­neas largas sin desplazamiento horizontal. DesactÃ­vala si prefieres conservar el formato original del diff.

### ðŸ–¥ï¸ Interfaz adaptable (issue #31)

- **Formulario principal:** cabecera del repositorio, barra de seis acciones y panel de actividad Git adaptable al tamaÃ±o de la ventana.
- **ConfiguraciÃ³n:** apartados de Repositorio Git, Apariencia, Registro de actividad y Seguridad.
- **Temas:** modos claro y oscuro coherentes en los dos formularios, menÃºs desplegables incluidos.
- **DiseÃ±o visual:** todos los controles se mantienen en los archivos `.Designer.cs` y se editan desde el diseÃ±ador de Windows Forms de Visual Studio; la lÃ³gica de eventos y los colores dinÃ¡micos permanecen en `.cs`.
- **Comprobado en Windows:** guardado de configuraciÃ³n, modo oscuro de ConfiguraciÃ³n y redimensionamiento de la ventana principal.

### ðŸ” Seguridad

- **Windows DPAPI** para tokens PAT
- **MigraciÃ³n compatible** desde el cifrado AES anterior
- **ProtecciÃ³n por usuario de Windows** mediante DPAPI
- **Almacenamiento local seguro**: `%LOCALAPPDATA%\AOUpdate\configGIT.json` fuera del repositorio

---

## ðŸ“‹ Requisitos del sistema

- **Sistema operativo**: Windows 10/11 (x64)
- **Runtime**: .NET 8.0 Runtime (incluido en versiÃ³n portable)
- **Git**: Git para Windows instalado y disponible en PATH
- **GitHub**: Personal Access Token (PAT) con permisos `repo` (solo para creaciÃ³n de repos)

---

## ðŸš€ InstalaciÃ³n

### MÃ©todo recomendado: Instalador
1. Descarga `AOUpdate_1.0.4_Setup.exe` desde [Releases](https://github.com/scorpio21/AOUpdate/releases)
2. Ejecuta como administrador
3. Sigue el asistente de instalaciÃ³n

### MÃ©todo alternativo: Portable
1. Descarga `AOUpdate_1.0.4_Portable.zip`
2. Extrae en la carpeta deseada
3. Ejecuta `AOUpdate.exe`

---

## ðŸ·ï¸ GestiÃ³n de Tags

Desde **Git â†’ Gestionar Tagsâ€¦** puedes crear etiquetas anotadas, consultar las locales y publicadas en `origin`, publicarlas, ver el commit de una etiqueta (HEAD separado) y eliminarlas con confirmaciÃ³n. El borrado remoto es opcional y requiere activarlo expresamente. El formulario respeta los temas claro y oscuro.

## ðŸ”§ GuÃ­a de uso

### ConfiguraciÃ³n inicial
1. **Seleccionar repositorio**: `Archivo â†’ Elegir ruta del repo`
2. **Verificar conexiÃ³n**: `Git â†’ Comprobar cambios`

### Operaciones esenciales

| OperaciÃ³n | MenÃº | DescripciÃ³n |
|-----------|------|-------------|
| **Actualizar repositorio** | `Git â†’ Actualizar Cambios` | Trae commits nuevos con ProgressBar y SHA tracking |
| **Verificar estado** | `Git â†’ Comprobar cambios` | Compara local vs remoto y detecta cambios locales |
| **Subir cambios** | `Git â†’ Subir Cambios` | Flujo completo add â†’ commit â†’ push |
| **Cambiar rama** | `Git â†’ Cambiar Rama` | Selector visual de ramas |
| **Ver commits nuevos** | `Git â†’ Ver Commits nuevos` | Commits en remoto no presentes localmente |
| **Ver historial** | `Git â†’ Ver Commits Recientes` | Ãšltimos 10 commits del historial |

### CreaciÃ³n de repositorios GitHub

1. `Git â†’ Crear repo en GitHub...`
2. Configurar nombre, visibilidad y token PAT
3. Seleccionar carpeta local a inicializar
4. Confirmar y esperar el proceso completo

### PersonalizaciÃ³n

- **Tema visual**: `Apariencia â†’ Modo claro/oscuro`
- **Iconos**: `Apariencia â†’ Iconos modernos`
- **GestiÃ³n de logs**: `Herramientas â†’ Ver/Limpiar logs`

---

## ðŸ”’ GestiÃ³n segura de tokens

### Â¿QuÃ© tipo de token necesito?

- **Personal Access Token (PAT)** de GitHub
- **Permisos requeridos**: `repo` (acceso completo a repositorios)

### Â¿CÃ³mo se protege el token?

- **ProtecciÃ³n DPAPI** asociada al usuario de Windows
- **Almacenamiento local**: `%LOCALAPPDATA%\AOUpdate\configGIT.json` (nunca se sube al repositorio)
- **No portable**: El cifrado es especÃ­fico de la mÃ¡quina y usuario actual

---

## ðŸ—ï¸ Desarrollo y compilaciÃ³n

### Entorno de desarrollo

- **Framework**: .NET 8.0
- **Arquitectura**: WinForms con parciales separados por funcionalidad
- **Lenguaje**: C# 12

### CompilaciÃ³n desde fuente

```powershell
# Clonar repositorio
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate

# Compilar en modo Release
dotnet build -c Release

# Publicar como archivo Ãºnico
dotnet publish AOUpdate.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o publish/win-x64-singlefile
```

### GeneraciÃ³n de instalador

```powershell
# Requiere Inno Setup 6
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" /Sspawn=0 /V=1 /O"$pwd\publish" "$pwd\installer.iss"
```

---

## ðŸ“ Estructura del proyecto

```text
AOUpdate/
â”œâ”€â”€ ðŸ“ Forms/FrmAOgodot/           # LÃ³gica parcial del formulario principal
â”‚   â”œâ”€â”€ FrmAOgodot.Git.cs          # Operaciones Git (fetch, pull, push, etc.)
â”‚   â”œâ”€â”€ FrmAOgodot.Menu.cs         # DefiniciÃ³n de menÃºs y eventos
â”‚   â”œâ”€â”€ FrmAOgodot.Logging.cs      # Sistema de logs y ProgressBar
â”‚   â”œâ”€â”€ FrmAOgodot.Config.cs       # GestiÃ³n de configuraciÃ³n
â”‚   â”œâ”€â”€ FrmAOgodot.FileSystem.cs   # Operaciones de sistema de archivos
â”‚   â””â”€â”€ FrmAOgodot.Apariencia.cs   # Temas visuales y personalizaciÃ³n
â”œâ”€â”€ ðŸ“„ Forms/FrmAOgodot.Designer.cs  # Controles del formulario principal
â”œâ”€â”€ ðŸ“„ Forms/FrmConfiguracion.Designer.cs # Controles del formulario de configuraciÃ³n
â”œâ”€â”€ ðŸ“ Core/
â”‚   â”œâ”€â”€ Configuracion.cs           # ConfiguraciÃ³n general de la aplicaciÃ³n
â”‚   â””â”€â”€ ConfigGit.cs              # GestiÃ³n segura de tokens GitHub
â”œâ”€â”€ ðŸ“ img/                        # Recursos visuales e iconos
â”œâ”€â”€ ðŸ“ .github/workflows/          # CI/CD con GitHub Actions
â”œâ”€â”€ ðŸ“„ installer.iss               # Script de Inno Setup
â”œâ”€â”€ ðŸ“„ CHANGELOG.md                # Historial de cambios
â””â”€â”€ ðŸ“„ README.md                   # Este archivo
```

---

## ðŸ¤ Contribuir al proyecto

1. **Fork** del repositorio
2. **Crear rama** de funcionalidad: `git checkout -b feature/nueva-funcionalidad`
3. **Commit** descriptivo: `git commit -m 'feat: agregar nueva funcionalidad'`
4. **Push** a la rama: `git push origin feature/nueva-funcionalidad`
5. **Pull Request** con descripciÃ³n detallada

### EstÃ¡ndares de cÃ³digo

- **C# 12** con convenciones Microsoft
- **Comentarios XML** en mÃ©todos pÃºblicos
- **SeparaciÃ³n de responsabilidades** por archivos parciales
- **Manejo de excepciones** con logging adecuado

---

## ðŸ“„ Licencia

Consulta las condiciones de licencia del repositorio. Antes de afirmar una licencia MIT, comprueba que exista el archivo `LICENSE` correspondiente.

---

## ðŸ“ž Soporte y comunidad

- **ðŸ› Reportar issues**: [GitHub Issues](https://github.com/scorpio21/AOUpdate/issues)
- **ðŸ’¬ Discusiones**: [GitHub Discussions](https://github.com/scorpio21/AOUpdate/discussions)
- **ðŸ“– DocumentaciÃ³n**: [Wiki del proyecto](https://github.com/scorpio21/AOUpdate/wiki)

---

<div align="center">

**AOUpdate v1.0.5 (en desarrollo)** - *GestiÃ³n Git profesional para Windows*

ðŸš€ Desarrollado con .NET 8.0 â¤ï¸ WinForms

</div>


### CancelaciÃ³n de Git (issue #7, fase inicial)
Â«ActualizarÂ», Â«ComprobarÂ», Â«Commit + PushÂ» y Â«Cambiar ramaÂ» admiten cancelaciÃ³n. Tras cancelar un push, comprueba el estado local y remoto antes de repetirlo.

### CancelaciÃ³n de Git (issue #7, fase 3)

Las acciones Actualizar, Comprobar, Commit + Push, Cambiar rama, Ver commits nuevos, Ver commits recientes y Descartar permiten solicitar cancelaciÃ³n. Antes de descartar cambios se muestra una vista previa de los archivos que se modificarÃ­an o borrarÃ­an. No hay reversiÃ³n automÃ¡tica de operaciones destructivas interrumpidas. Crear repositorios GitHub todavÃ­a no admite cancelaciÃ³n.

### Cancelar la creaciÃ³n de repositorios GitHub

La creaciÃ³n y publicaciÃ³n puede cancelarse mediante el botÃ³n **Cancelar**. Si GitHub ya creÃ³ el repositorio, cancelar no lo elimina. Antes de volver a intentar, revisa el repositorio remoto y el estado del commit local.


El diÃ¡logo **Subir cambios** respeta el tema claro/oscuro seleccionado.

### Historial de actividad por repositorio (issue #9)

Cada repositorio conserva sus mensajes de Â«Actividad GitÂ» mientras AOUpdate permanece abierto. Al alternar entre la lista lateral o las pestaÃ±as, se recupera el historial del repositorio seleccionado sin repetir notificaciones Toast. Este historial no se guarda entre ejecuciones.

### MenÃº contextual de Windows (issue #12)

En **Herramientas â†’ ConfiguraciÃ³n**, secciÃ³n **Explorador de Windows**, puedes activar o desactivar la entrada Â«Abrir con AOUpdateÂ» sin permisos de administrador.
Aparece al hacer clic derecho sobre carpetas y sobre el fondo de una carpeta; en Windows 11 puede estar en **Mostrar mÃ¡s opciones**.
La ruta seleccionada se incorpora a la lista de repositorios de AOUpdate solo si es un repositorio Git vÃ¡lido. No ejecuta pull, push ni comandos destructivos.
Si mueves el ejecutable, desactiva y vuelve a activar la opciÃ³n para actualizar su ruta.


### GrÃ¡fico visual de commits (issue #14)

En **Git â†’ GrÃ¡fico de commitsâ€¦**, los commits se muestran como nodos unidos por lÃ­neas de color segÃºn relaciones padre-hijo; los merges presentan conexiones mÃºltiples. Haz clic en un nodo o fila para ver los detalles y copiar el SHA. El visor consulta hasta 200 commits locales y no modifica el repositorio.

### ResoluciÃ³n visual de conflictos (issue #15)

Desde **Git â†’ Resolver conflictos...**, AOUpdate lista archivos sin fusionar, permite comparar base, local (*ours*) y el otro lado (*theirs*), editar el resultado y guardarlo tras confirmaciÃ³n con `git add`. Comprueba que el archivo no haya cambiado durante la ediciÃ³n. No hace `merge --continue`, `rebase --continue` ni commits automÃ¡ticos. La funciÃ³n estÃ¡ destinada a conflictos de texto UTF-8; los binarios y algunos conflictos de borrado deben resolverse con Git externamente. En un rebase, *ours* y *theirs* pueden referirse a lados distintos de los esperados.

### GitLab â€” proyectos (issue #16)

En **Git â†’ GitLab â€” Proyectos...** se pueden consultar proyectos accesibles con un token personal (Ã¡mbito `api`), crear proyectos privados o pÃºblicos y copiar la URL HTTPS de clonaciÃ³n. Admite `https://gitlab.com` y servidores HTTPS propios (en la raÃ­z del dominio). El token se usa en la peticiÃ³n y **no se guarda** ni se incluye en URLs ni logs. El botÃ³n Crear solicita confirmaciÃ³n.

**Alcance:** la creaciÃ³n mediante la API no publica los archivos locales ni configura `origin` automÃ¡ticamente. Para trabajar con un repositorio GitLab ya clonado, aÃ±Ã¡delo al panel lateral de AOUpdate: las operaciones Git existentes funcionan con su remoto configurado. La API devuelve hasta 500 proyectos, en 5 pÃ¡ginas.

### EstadÃ­sticas del repositorio (issue #17)

Desde **Git â†’ EstadÃ­sticas del repositorioâ€¦** consulta hasta 2.000 commits de las ramas locales (sin `fetch`). Muestra los autores principales, una lÃ­nea de actividad de los Ãºltimos 12 meses, total de commits, merges y dÃ­as activos. La ventana es de solo lectura, admite cancelaciÃ³n y respeta el tema claro/oscuro. No se presentan estas cifras como una calificaciÃ³n de calidad del cÃ³digo.

### Actualizaciones desde GitHub Releases (issue #18)

Al abrir AOUpdate se realiza una comprobaciÃ³n discreta (sin bloquear el inicio) y se muestra un aviso si existe una versiÃ³n nueva. Desde **Ayuda â†’ Buscar actualizaciones...** se consulta la Ãºltima Release de `scorpio21/AOUpdate` y se comparan las versiones. Se muestran las notas y el enlace a GitHub. Si GitHub publica un instalador `.exe` con `digest: sha256:...`, se permite descargarlo, verificar la huella digital y ejecutar Inno Setup **solo tras dos confirmaciones expresas**. No se ejecutan ZIP ni instaladores sin digest verificable. Se puede cancelar la consulta/descarga. El instalador se guarda temporalmente fuera del repositorio y el programa se cierra tras lanzarlo.

Para repositorios privados, la consulta utiliza el PAT de GitHub previamente guardado y protegido con DPAPI (si estÃ¡ disponible). **La descarga directa de assets privados puede requerir autenticaciÃ³n adicional**; si falla, abre la Release en GitHub y descarga manualmente. Un lanzamiento exitoso del instalador no garantiza que termine de instalarse: hay que comprobar la versiÃ³n tras volver a abrir AOUpdate. No se comprueba firma Authenticode, por lo que conviene revisar la procedencia del instalador.

### DisposiciÃ³n del espacio de trabajo (issue #22)
En la zona de actividad, pulsa con el botÃ³n derecho sobre las pestaÃ±as y elige **Desacoplar Consola Git**. La ventana independiente permite consultar los mensajes mientras trabajas. Pulsa **Acoplar** o cierra esa ventana para devolver la pestaÃ±a al programa. La ventana recuerda su tamaÃ±o.

### DisposiciÃ³n de ventanas (issue #22, fase 3)
- Se recuerda la posiciÃ³n, tamaÃ±o y maximizaciÃ³n de la ventana principal.
- Se recuerda la posiciÃ³n y el tamaÃ±o de la Consola Git flotante. Si la aplicaciÃ³n se cierra con la consola flotante abierta, volverÃ¡ a abrirse asÃ­.
- Si se desconecta un monitor, ambas ventanas se recolocan dentro de una pantalla disponible.
- Pulsar Â«AcoplarÂ» o cerrar la consola con X deja la consola integrada para el prÃ³ximo inicio.

### Personalizar el acento (issue #21, fase 1)
En **Apariencia â†’ Personalizar color de acentoâ€¦** se puede elegir un color, previsualizarlo, guardarlo o restaurar el predeterminado. Se conserva entre sesiones sin alterar los fondos y textos de los temas claro/oscuro.


### Temas personalizados (issue #21, fase 2)
Desde **Apariencia â†’ Personalizar color de acento...** se puede elegir color de acento, fondo, paneles y texto, ademÃ¡s de un fondo JPG/PNG de hasta 8 MB y 16 megapÃ­xeles. Los paneles se mantienen opacos para preservar la legibilidad; un color de texto con contraste insuficiente se sustituye automÃ¡ticamente. **Restablecer** recupera los valores por defecto. Los perfiles guardados se describen en la fase 3.

### Perfiles de temas (issue #21, fase 3)
En Apariencia â†’ Editor de temas puedes poner nombre a un perfil, guardarlo, cargarlo o eliminarlo. Al cargarlo pulsa **Guardar** en el editor para aplicarlo. Los fondos JPG/PNG se copian a `%LOCALAPPDATA%\AOUpdate\temas\imagenes` para conservarlos aunque se mueva la imagen original. Los perfiles se guardan en `%LOCALAPPDATA%\AOUpdate\temas\perfiles.json`. Al aplicar una imagen desde un perfil, se conserva una copia activa independiente para que eliminar el perfil no quite el fondo aplicado.

### Pull Requests y Merge Requests (issue #20, fase 1)
En **Git â†’ Pull Requests / Merge Requests...** se pueden consultar solicitudes abiertas o cerradas de GitHub y GitLab. El token es opcional para repositorios pÃºblicos, se introduce solo durante la consulta y no se guarda. Permite abrir solicitudes en el navegador. La publicaciÃ³n de comentarios y revisiones estÃ¡ disponible en la fase 3.


### Revisiones de cÃ³digo (issue #20, fase 2)
En **Git â†’ Pull Requests / Merge Requests**, selecciona una solicitud y pulsa **Comentarios**.
GitHub muestra comentarios generales y estados de revisiÃ³n. GitLab muestra notas del Merge Request.
La consulta es de solo lectura; la publicaciÃ³n se realiza por separado en Â«Publicarâ€¦Â».
Se muestran como mÃ¡ximo 100 entradas por endpoint.

### Publicar comentarios y revisiones (issue #20, fase 3)
En **Git â†’ Pull Requests / Merge Requests â†’ Comentarios â†’ Publicar...** puedes enviar comentarios a GitHub o GitLab, aprobar solicitudes y (solo en GitHub) solicitar cambios. Es necesario introducir un token con permisos de escritura en el visor. Cada envÃ­o requiere confirmaciÃ³n; no se reintentan las operaciones POST para evitar duplicados. Si la conexiÃ³n falla, comprueba en el navegador si se publicÃ³ antes de repetir la operaciÃ³n. El token no se guarda.

### NavegaciÃ³n en revisiones y errores de API (v1.0.5)
Al abrir Pull Requests/Merge Requests, **Comentarios** o **Publicar**, la ventana anterior se oculta temporalmente. Al cerrar la siguiente vuelve a mostrarse conservando filtros, selecciÃ³n y texto. Esta navegaciÃ³n se aplica al flujo de revisiones, sin alterar las demÃ¡s herramientas.
Si GitHub o GitLab rechazan una operaciÃ³n, AOUpdate muestra el cÃ³digo HTTP y, cuando estÃ¡ disponible, un mensaje resumido de la API; no muestra respuestas completas ni tokens.

### Recordar tokens de Pull Requests / Merge Requests (v1.0.5)

En el visor, marca **Recordar token en este PC (DPAPI)** y pulsa **Consultar** para guardar el token cifrado. Al abrir de nuevo la ventana se carga automÃ¡ticamente. **Eliminar token guardado** borra Ãºnicamente la credencial del proveedor o servidor seleccionado. Si desmarcas la casilla, el token actual se utiliza solo durante esta sesiÃ³n; el token anteriormente guardado permanece hasta eliminarlo expresamente. Para GitLab, cada servidor HTTPS tiene su propia credencial.

Los tokens del visor se guardan en `%LOCALAPPDATA%\AOUpdate\review_tokens.json`, fuera del repositorio Git. El archivo solo contiene datos cifrados con DPAPI de la cuenta actual de Windows. No exportar ese archivo ni registrarlo en logs. Si un token se revoca, debe eliminarse tambiÃ©n de AOUpdate.


### AuditorÃ­a de operaciones Git (issue #26, fases 1 y 2)

Desde **Herramientas â†’ AuditorÃ­a Gitâ€¦** se pueden consultar las operaciones Git registradas por AOUpdate, filtrarlas por fecha, repositorio, acciÃ³n y resultado, y exportarlas a CSV. El registro se almacena localmente en `%LOCALAPPDATA%\AOUpdate\auditoria-git.jsonl`. No guarda tokens, argumentos ni salida de comandos. El historial solo incorpora operaciones futuras ejecutadas por el proceso auditado; no reconstruye operaciones anteriores.

### GitHub Issues en commits (Issue #29)

En Â«Commit + PushÂ» puedes escribir una incidencia GitHub (`29` o `#29`). Sin activar la casilla se aÃ±ade `Refs #29` al mensaje. Al marcar Â«Solicitar cierre al hacer pushÂ» se aÃ±ade `Fixes #29`. GitHub interpreta esta palabra clave cuando el commit se integra en la rama predeterminada del repositorio; subir a otras ramas no asegura el cierre. No se consulta ni modifica Jira, y no hay cierre directo vÃ­a API en esta fase.

### SelecciÃ³n de archivos al subir cambios

En **Commit + Push** se muestran casillas por archivo (incluye altas, bajas y renombrados). Solo los marcados se aÃ±aden al commit. Antes de preparar la selecciÃ³n, AOUpdate desmarca en el Ã­ndice los cambios previamente preparados (`git reset --mixed -q`), **sin eliminar archivos ni modificaciones del directorio de trabajo**. El estado staged de los elementos excluidos no se conserva. Los archivos ZIP generados deberÃ­an mantenerse excluidos mediante `.gitignore`.

### Consulta de Issues GitHub (Issue #29)

En Â«Commit + PushÂ», escribe el nÃºmero de issue y pulsa Â«ConsultarÂ» para visualizar su tÃ­tulo y estado. AOUpdate consulta el repositorio GitHub configurado como `origin`. Para incidencias pÃºblicas puede consultar sin token; para repositorios privados admite un token con acceso al repositorio y permiso de lectura de Issues, introducido temporalmente o recuperado si se guardÃ³ previamente con DPAPI. La consulta no modifica la incidencia ni obliga a consultarla antes del commit.

### Consultar GitHub Issues de repositorios privados

En Â«Commit + PushÂ», escribe la incidencia y pulsa Â«ConsultarÂ». AOUpdate puede cargar el token GitHub que ya se guardÃ³ (optativamente) en el visor de revisiones, cifrado con DPAPI para el usuario de Windows. TambiÃ©n puedes pegar un token temporal en el nuevo campo (oculto); no se guarda desde esta ventana ni se aÃ±ade al commit. Para repositorios privados el token debe tener acceso al repositorio y permiso **Issues: Read** (o acceso equivalente). Si no tienes token, las incidencias pÃºblicas siguen pudiendo consultarse.

### Seleccionar una Issue abierta (Issue #29)
En **Commit + Push**, pulsa **Ver abiertas** para cargar hasta 500 entradas abiertas del repositorio `origin`. Selecciona una con doble clic o con **Seleccionar**; se rellenarÃ¡ el nÃºmero. Usa un token con permiso de lectura de Issues para repositorios privados. No se muestran pull requests. La consulta no modifica ni cierra incidencias.

### GitHub Issues: detalles (Issue #29)
Tras consultar una incidencia o elegirla con Â«Ver abiertasÂ», usa Â«DetallesÂ» para ver tÃ­tulo, estado, autor, etiquetas y descripciÃ³n. Â«Abrir GitHubÂ» abre la URL validada en tu navegador; ninguna de estas acciones modifica la incidencia. La consulta privada utiliza el token existente o temporal.

**Compatibilidad de compilaciÃ³n:** Las integraciones con registro de Windows y protecciÃ³n de tokens DPAPI comprueban que se ejecutan en Windows.

### EdiciÃ³n y eliminaciÃ³n de comentarios de Issues
En **Commit + Push â†’ Detalles â†’ Comentarios**, selecciona un comentario para ver su contenido. Si pertenece al usuario autenticado, se habilitan **Editar** y **Eliminar**. Editar carga el texto en el editor; **Guardar ediciÃ³n** solicita confirmaciÃ³n y actualiza el comentario. **Eliminar** pide confirmaciÃ³n y realiza el borrado remoto. Se requiere un token con permisos de escritura de Issues.

### GestiÃ³n de etiquetas y asignados â€” Issue #29
En **Commit + Push â†’ Consultar Issue â†’ Detalles â†’ Gestionar**, se pueden actualizar por separado las etiquetas y los nombres de usuario asignados (separados por comas). Se muestran los valores actuales antes de editar. Pulsar **Guardar etiquetas** o **Guardar asignados** solicita confirmaciÃ³n y envÃ­a un PATCH que modifica Ãºnicamente el campo elegido. Un campo vacÃ­o elimina todos los valores de ese campo: comprueba el diÃ¡logo antes de confirmar. Se necesita token GitHub con permiso **Issues: Read and write**. Los nombres de usuario deben existir y tener acceso al repositorio cuando GitHub lo exija. El token nunca se incluye en el mensaje de commit ni en la auditorÃ­a.

### Cambiar el estado de una Issue (Issue #29)
Desde **Commit + Push â†’ Consultar â†’ Detalles â†’ Gestionar**, utiliza **Cerrar incidencia** o **Reabrir incidencia**. Se solicita confirmaciÃ³n y un token con permiso de escritura de Issues. El resto de los campos no se modifica.

### NavegaciÃ³n entre ventanas
Las ventanas modales de AOUpdate ocultan temporalmente la anterior y la recuperan al cerrarse. La consola desacoplada sigue siendo una ventana flotante y los selectores del sistema operativo conservan su comportamiento nativo.

### Buscar en Â«Ver abiertasÂ» (Issue #29)

El selector permite filtrar las incidencias abiertas descargadas por nÃºmero (por ejemplo `#29`), tÃ­tulo, etiqueta o usuario asignado. La bÃºsqueda se realiza en memoria, sin nuevas peticiones a GitHub; se muestra el nÃºmero de coincidencias y hay que seleccionar una incidencia antes de confirmar.

### Nota de compatibilidad del editor de recursos (.NET 8)

Los recursos grÃ¡ficos incorporados en `Properties/Resources.resx` se guardan como `System.Byte[]` para ser legibles por el editor de recursos de Visual Studio sin resolver tipos de `System.Drawing`. Se mostrarÃ¡n como datos binarios en el editor, lo que es normal.

Para usar los iconos de formulario, utiliza `AOUpdate.Core.IconosAplicacion.Principal`, `.CommitPush`, `.SelectorIssues`, `.ComentariosIssue`, `.GestionIssues` o `.AuditoriaGit`. Para mostrar un PNG incrustado en un control: `AOUpdate.Core.IconosAplicacion.CrearImagen(Properties.Resources.IconoCommitPush)` devuelve un `Bitmap`. No se requiere conservar los PNG externos para compilar.

### Jira Cloud â€” consulta (Issue #29)

Desde **Commit + Push**, escribe una clave como `PROY-123` y pulsa **Consultar Jira**. Introduce la URL HTTPS de tu sitio `https://empresa.atlassian.net`, el correo de tu cuenta Atlassian y un token de API con permiso de lectura de incidencias. Se mostrarÃ¡n el tÃ­tulo y estado de la incidencia.

La consulta utiliza `GET /rest/api/3/issue/{clave}?fields=summary,status` y no modifica la incidencia. **El almacenamiento de credenciales es opcional y, si se activa, se protege con DPAPI en el perfil local de Windows**; AOUpdate no los guarda ni los aÃ±ade al commit. Para Jira Server/Data Center o dominios personalizados se necesitarÃ¡ una integraciÃ³n posterior.

### Consulta Jira: abrir en el navegador

Tras consultar correctamente una incidencia Jira Cloud, **Abrir en Jira** abre la ficha en el navegador predeterminado. El botÃ³n se desactiva cuando cambia el sitio, la clave o las credenciales. La URL se construye Ãºnicamente con la direcciÃ³n Jira Cloud y clave validadas; no se incluyen tokens.

### Jira Cloud â€” consulta y gestiÃ³n de comentarios (Issue #29)

DespuÃ©s de consultar correctamente una incidencia Jira, pulsa **Comentarios** para ver hasta 50 comentarios, con autor, fecha y contenido interpretado del formato ADF. Desde la misma ventana puedes **publicar** comentarios y, si eres su autor, **editar o eliminar** los propios, siempre con confirmaciÃ³n y los permisos correspondientes de Jira. AOUpdate verifica la autorÃ­a mediante el `accountId` de Atlassian antes de modificar o borrar un comentario. La ventana reutiliza las credenciales de Jira sin incorporarlas a los logs ni al mensaje del commit.

### Iconos de las ventanas de Jira

`FrmConsultaJira`, `FrmGestionJira` y `FrmComentariosJira` usan iconos propios almacenados como `byte[]` en `Properties/Resources.resx`, para evitar errores del editor de recursos de Visual Studio. Sus PNG e ICO originales tambiÃ©n se encuentran en `img/img_frm/`. Los iconos de tÃ­tulo se obtienen a travÃ©s de `Core/IconosAplicacion.cs`.

### Listado de incidencias Jira (Issue #29)

Desde **Consultar Jira â†’ Incidencias**, busca incidencias del proyecto con filtros de estado, asignaciÃ³n (todos / yo / sin asignar), etiqueta y texto. La ventana usa la API Jira Cloud `POST /rest/api/3/search/jql`, muestra hasta 50 resultados por pÃ¡gina, usa `nextPageToken` para navegar y permite consultar, gestionar, comentar y abrir la incidencia seleccionada. El diseÃ±ador visual se encuentra en `Forms/FrmIncidenciasJira.Designer.cs` y dispone de icono propio incrustado como `byte[]` en `Properties/Resources.resx`.

### NavegaciÃ³n directa desde Incidencias Jira

Doble clic o **Consultar** sobre una fila abre los detalles (clave, resumen y estado) sin volver a pedir credenciales. Desde esa ventana se puede actualizar, gestionar, comentar o abrir la incidencia en Jira Cloud. El formulario `FrmDetalleJira` se puede editar en el diseÃ±ador de Visual Studio.

## GestiÃ³n Jira: datos actuales y bÃºsqueda de usuarios

- `Gestionar Jira` muestra explÃ­citamente estado, responsable y etiquetas actuales.
- El selector de estado contiene transiciones posibles, no todos los estados de Jira.
- La lista de usuarios es una bÃºsqueda bajo demanda; al abrir se indica cÃ³mo buscar.
- Las etiquetas se precargan en el campo de ediciÃ³n sin modificar Jira hasta confirmar.


## Crear incidencias en Jira (Issue #29)

Desde **Incidencias Jira â†’ Nueva**, elige proyecto, carga los tipos permitidos, escribe resumen y descripciÃ³n opcional y confirma. El formulario usa REST API v3, contraseÃ±a de aplicaciÃ³n ya facilitada, descripciÃ³n ADF y contiene `FrmCrearJira.Designer.cs` para el diseÃ±ador de Visual Studio. Necesita permiso **Crear incidencias** y puede requerir mÃ¡s campos obligatorios segÃºn la configuraciÃ³n de Jira; si Jira rechaza el envÃ­o, la interfaz lo comunica y no reintenta automÃ¡ticamente.

### EdiciÃ³n de incidencias Jira (Issue #29)
Desde **Incidencias Jira â†’ doble clic â†’ Editar** puedes cambiar el resumen y la descripciÃ³n. AOUpdate carga los valores actuales y pide confirmaciÃ³n antes de enviar los cambios. Los campos no modificados se mantienen intactos. Si la descripciÃ³n de Jira contiene formato enriquecido, la aplicaciÃ³n bloquea su ediciÃ³n para evitar perder ese formato (el resumen sigue siendo editable). El formulario `FrmEditarJira` estÃ¡ separado en `.cs` y `.Designer.cs`, con icono especÃ­fico integrado en los recursos.


### CorrecciÃ³n del diseÃ±ador WinForms (Issue #29)

- Los formularios de GitHub Issues `FrmIssueGestion` y `FrmIssueComentarios` tienen controles editables en sus respectivos `.Designer.cs` y constructores de diseÃ±o sin parÃ¡metros.
- Se sustituyeron bucles no compatibles con el diseÃ±ador por propiedades individuales en `FrmResolverConflictos`, `FrmGitLab`, `FrmEditorTema` y `FrmCrearJira`.
- En `FrmAuditoria` se reemplazÃ³ un controlador lambda del `.Designer.cs` por un mÃ©todo de evento con nombre.
- Se conserva la lÃ³gica de GitHub/Jira y los iconos existentes.
- El diseÃ±ador de Visual Studio fue comprobado en Windows; ejecuta `dotnet clean`, `dotnet test` y `dotnet build AOUpdate.csproj` para validar cambios nuevos.

## Issue #29 â€” Prioridades de Jira

En Â«Gestionar JiraÂ» se muestra la prioridad actual y se pueden seleccionar las prioridades disponibles de Jira Cloud. El cambio requiere confirmaciÃ³n, actualiza Ãºnicamente `fields.priority` y refresca los datos. Los controles estÃ¡n en `FrmGestionJira.Designer.cs` para poder editarlos visualmente.

**Adjuntos Jira:** desde Detalle Jira â†’ Adjuntos puedes consultar, descargar y subir archivos (lÃ­mite preventivo: 25 MB por subida); se requieren los permisos de Jira correspondientes. Los iconos estÃ¡n integrados como recursos binarios y el formulario dispone de `.Designer.cs`.

### EliminaciÃ³n mÃºltiple de adjuntos Jira (Issue #29)

En **Detalle Jira â†’ Adjuntos**, selecciona varios archivos con Ctrl o MayÃºs y pulsa **Eliminar varios**. Se muestra una confirmaciÃ³n con sus nombres. El borrado es irreversible y se realiza secuencialmente; si Jira rechaza un archivo, los anteriores ya eliminados no se recuperan. MÃ¡ximo 20 adjuntos por operaciÃ³n.

### Progreso de adjuntos Jira

Las subidas, descargas y eliminaciones mÃºltiples informan del archivo en curso en el hilo de la interfaz WinForms; si la ventana se cierra, no se intenta modificar controles destruidos.

### Visibilidad de tokens (Issue #25)

En GitHub/GitLab y Jira, el botón del mono alterna entre ojos tapados (token oculto) y descubiertos (token visible). Las imágenes están incrustadas como bytes en `Properties/Resources.resx` y los controles siguen editables mediante el diseñador de Visual Studio. El botón «Copiar» transfiere el token al portapapeles de Windows; evita compartirlo y limpia el portapapeles después de utilizarlo.

### Aviso preventivo de tokens en GitHub Issues (Issue #25)

En **Commit + Push → Consultar Issue** y **Ver abiertas**, AOUpdate avisa cuando GitHub incluye en la respuesta HTTP una fecha de caducidad del token a 14 días o menos. No realiza consultas adicionales, no guarda esa fecha ni modifica el token. No se muestra aviso cuando la fecha no está disponible o la consulta falla. El aviso también está disponible en el visor de Pull Requests. Para renovar un PAT, genera uno nuevo desde GitHub y sustitúyelo manualmente.

### Renovación manual asistida de tokens GitHub (Issue #25, fase 5)

Cuando GitHub indique que quedan 14 días o menos para el vencimiento del token, AOUpdate permite elegir si quieres revisarlo en ese momento. Al aceptar, selecciona el campo del token para introducir uno nuevo, sin repetir la consulta ni enviar o cambiar credenciales automáticamente. El aviso no se repite para la misma fecha en la misma ventana, excepto si cambias el token. La emisión de un token nuevo se realiza desde GitHub. Los tokens PAT de GitHub no tienen un mecanismo universal de renovación automática.
