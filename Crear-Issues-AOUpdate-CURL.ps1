<#
.SYNOPSIS
    Crea en GitHub los issues derivados de la revisión de AOUpdate (SIN gh: API REST usando curl.exe como transporte).

.DESCRIPTION
    - Usa curl.exe (incluido en Windows 10/11) y un token personal (PAT). No necesita 'gh'.
    - Pensado para PCs donde gh.exe/PowerShell no pueden conectar con api.github.com pero curl.exe sí.
    - Crea las etiquetas necesarias si no existen (o las actualiza).
    - Es idempotente: no crea un issue si ya existe uno (abierto o cerrado)
      con el mismo título, o con el mismo marcador oculto en el cuerpo.
    - Usa -DryRun para ver qué haría sin crear nada.

.PARAMETER Token
    PAT fine-grained con acceso al repo: Issues (Read and write) + Metadata (Read).
    Si no se pasa, se toma de $env:GH_TOKEN; si tampoco existe, se pide por consola
    (entrada oculta). No se guarda en disco.

.EXAMPLE
    .\Crear-Issues-AOUpdate-CURL.ps1 -DryRun
    .\Crear-Issues-AOUpdate-CURL.ps1
    .\Crear-Issues-AOUpdate-CURL.ps1 -Solo B1,B2,B3
    .\Crear-Issues-AOUpdate-CURL.ps1 -Omitir D4,R4
#>
[CmdletBinding()]
param(
    [string]$Repo = 'scorpio21/AOUpdate',
    [string]$Token = $env:GH_TOKEN,
    [switch]$DryRun,
    [string[]]$Solo,
    [string[]]$Omitir
)

$ErrorActionPreference = 'Stop'

# UTF-8 en consola y al pasar argumentos a gh (acentos y ñ)
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding           = [System.Text.Encoding]::UTF8

# ---------------------------------------------------------------- prerequisitos / API
try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch {}

if ([string]::IsNullOrWhiteSpace($Token)) {
    $sec = Read-Host 'Pega tu token de GitHub (entrada oculta)' -AsSecureString
    $bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec)
    try { $Token = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr) }
}
$Token = $Token.Trim()
if (-not $Token) { throw 'No se proporcionó token.' }

$script:Api = 'https://api.github.com'

# curl.exe debe existir (Windows 10/11 lo incluye en System32)
$script:Curl = (Get-Command curl.exe -ErrorAction SilentlyContinue).Source
if (-not $script:Curl) { throw "No se encuentra curl.exe. Comprueba: Get-Command curl.exe" }

# Las cabeceras (con el token) van en un fichero temporal para que no aparezcan en la línea de comandos
$script:HeaderFile = [System.IO.Path]::GetTempFileName()
[System.IO.File]::WriteAllText($script:HeaderFile,
    ("Authorization: Bearer $Token`nAccept: application/vnd.github+json`nX-GitHub-Api-Version: 2022-11-28`nUser-Agent: AOUpdate-issues-script`n"),
    (New-Object System.Text.UTF8Encoding($false)))

function Invoke-Gh {
    param([string]$Method, [string]$Path, $Body = $null)

    $outFile  = [System.IO.Path]::GetTempFileName()
    $bodyFile = $null
    try {
        $curlArgs = @('-sS', '-4', '--max-time', '60', '-X', $Method,
                  '-H', "@$script:HeaderFile", '-o', $outFile, '-w', '%{http_code}')
        if ($null -ne $Body) {
            $bodyFile = [System.IO.Path]::GetTempFileName()
            $json = $Body | ConvertTo-Json -Depth 6 -Compress
            [System.IO.File]::WriteAllText($bodyFile, $json, (New-Object System.Text.UTF8Encoding($false)))
            $curlArgs += @('-H', 'Content-Type: application/json; charset=utf-8', '--data-binary', "@$bodyFile")
        }
        $curlArgs += "$script:Api$Path"

        $code = (& $script:Curl @curlArgs) | Select-Object -Last 1
        if ($LASTEXITCODE -ne 0) { throw "curl.exe falló (código $LASTEXITCODE): no se pudo conectar con $script:Api" }

        $txt = [System.IO.File]::ReadAllText($outFile, [System.Text.Encoding]::UTF8)
        if ([int]$code -ge 400) { throw "HTTP $code - $txt" }
        if ($txt) { ConvertFrom-Json -InputObject $txt }
    }
    finally {
        Remove-Item $outFile -ErrorAction SilentlyContinue
        if ($bodyFile) { Remove-Item $bodyFile -ErrorAction SilentlyContinue }
    }
}

function Get-DetalleError($err) {
    $m = $err.Exception.Message
    if ($err.ErrorDetails -and $err.ErrorDetails.Message) { $m += ' | ' + $err.ErrorDetails.Message }
    $m
}

# Comprobar token y acceso al repo
try {
    $yo = Invoke-Gh GET '/user'
    Write-Host ("Autenticado como: {0}" -f $yo.login) -ForegroundColor Cyan
    $r = Invoke-Gh GET "/repos/$Repo"
    Write-Host ("Repo: {0} (privado: {1})" -f $r.full_name, $r.private) -ForegroundColor Cyan
}
catch {
    throw ("No se pudo validar el token o el acceso a '$Repo'. " + (Get-DetalleError $_) +
           "`nSi es HTTP 401/403/404 revisa el token (repo seleccionado, Issues=Read/Write, Metadata=Read, caducidad).")
}

# ---------------------------------------------------------------- etiquetas
$etiquetas = @(
    @{ n = 'bug';          c = 'd73a4a'; d = 'Algo no funciona como debería' }
    @{ n = 'design';       c = 'a2eeef'; d = 'Diseño de interfaz y UX' }
    @{ n = 'architecture'; c = '5319e7'; d = 'Estructura del código, rendimiento y mantenibilidad' }
    @{ n = 'security';     c = 'b60205'; d = 'Seguridad' }
    @{ n = 'release';      c = 'fbca04'; d = 'Build, instalador, CI/CD y empaquetado' }
    @{ n = 'docs';         c = '0075ca'; d = 'Documentación' }
    @{ n = 'chore';        c = 'cfd3d7'; d = 'Mantenimiento y limpieza' }
    @{ n = 'P1-alta';      c = 'e11d21'; d = 'Prioridad alta' }
    @{ n = 'P2-media';     c = 'ff9f1c'; d = 'Prioridad media' }
    @{ n = 'P3-baja';      c = '0e8a16'; d = 'Prioridad baja' }
)

# ---------------------------------------------------------------- issues
# Cada issue: Id, Titulo, Etiquetas, Cuerpo (here-string simple, sin expansión)
$issues = @()

function Add-Issue([string]$Id, [string]$Titulo, [string]$Etiquetas, [string]$Cuerpo) {
    $script:issues += [pscustomobject]@{
        Id = $Id; Titulo = $Titulo; Etiquetas = $Etiquetas; Cuerpo = $Cuerpo
    }
}

# =============================== BUGS ========================================

Add-Issue 'B1' 'Archivo > Elegir ruta del repo abre la carpeta en lugar de permitir elegirla' 'bug,P1-alta' @'
**Problema**
El menú *Archivo → Elegir ruta del repo* está cableado al handler de "Abrir carpeta", así que nunca muestra el selector. El README indica este paso como primer paso de configuración.

**Dónde**
- `Forms/FrmAOgodot.Designer.cs:267` → `elegirRutaDelRepoToolStripMenuItem.Click += abrirCarpetaDelRepoToolStripMenuItem_Click;`
- `Forms/FrmAOgodot/FrmAOgodot.Menu.cs:55` → existe `elegirRutaDelRepoToolStripMenuItem_Click` (llama a `ElegirRutaRepo()`) pero no se usa.

**Solución**
Cablear el evento al handler correcto y eliminar los handlers duplicados/muertos (`abrirCarpetaToolStripMenuItem_Click`, etc.).

**Criterio de aceptación**
- Al pulsar *Elegir ruta del repo* aparece el `FolderBrowserDialog` y la ruta se guarda y se refleja en la barra de estado.
'@

Add-Issue 'B2' 'Comprobar cambios / Ver commits nuevos fallan cuando hay novedades (stderr tratado como error)' 'bug,P1-alta' @'
**Problema**
`git fetch --prune` escribe `From <url> ... main -> origin/main` en **stderr** cuando trae algo. El código hace `if (!string.IsNullOrWhiteSpace(fetch.Error)) { AddLine("error", ...); return; }`, por lo que el comando falla precisamente cuando hay commits nuevos.

**Dónde**
- `FrmAOgodot.Git.cs` → `VerCommits()` (~línea 446) y `btnComprobar_Click` (~línea 547); también `VerCommitsRecientes`.

**Solución**
Decidir éxito/fallo por `ExitCode`, no por el contenido de stderr. Mostrar stderr como información/aviso si procede.

**Criterio de aceptación**
- Con commits nuevos en `origin`, *Comprobar cambios* y *Ver commits nuevos* muestran el resultado correcto y no un error.
'@

Add-Issue 'B3' 'Cambiar rama muestra ERROR aunque el checkout haya funcionado' 'bug,P1-alta' @'
**Problema**
`git checkout <rama>` escribe "Switched to branch '...'" en stderr. `CambiarRama()` considera cualquier stderr como error.

**Dónde**
`FrmAOgodot.Git.cs` → `CambiarRama()` (~línea 423).

**Solución**
Usar `ExitCode`. Aprovechar para validar que el repo/rama existen antes de ejecutar (ver issue del selector de ramas).
'@

Add-Issue 'B4' 'La app falla/pierde configuración si se instala en Program Files (logs y config junto al exe)' 'bug,P1-alta' @'
**Problema**
El instalador instala en `{commonpf64}` (Program Files) y la app escribe `logs.txt` (ruta relativa, depende del directorio de trabajo) y `Json/config.json` / `Json/configGIT.json` junto al ejecutable. Sin permisos de administrador:
- `Log()` hace `File.AppendAllText` sin try/catch → excepción no controlada.
- `Configuracion.Guardar()` y `ConfigGit.Guardar()` tragan la excepción: la configuración y el token no se guardan y no se avisa.

**Solución**
- Guardar config, token y logs en `%APPDATA%\AOUpdate` (y logs en `%LOCALAPPDATA%\AOUpdate\logs`).
- Ruta absoluta; try/catch con aviso visible si falla la escritura.
- Revisar `PrivilegesRequired` del instalador.
'@

Add-Issue 'B5' 'El mensaje de commit por defecto está fijo y los saltos de línea se escriben como "\n" literal' 'bug,P2-media' @'
**Problema**
En `SubirCambios()` el cuadro de mensaje viene precargado con un texto fijo ("feat: agregar opción Ver Commits Recientes en menú Git ..."), y al construir el comando se hace `Replace("\n", "\\n")`, de modo que el commit contiene la secuencia literal `\n` en vez de saltos de línea.

**Solución**
- Mensaje inicial vacío (o plantilla configurable).
- Pasar el mensaje por stdin (`git commit -F -`) o con `ProcessStartInfo.ArgumentList`, sin `cmd.exe`.
- No hacer `git add .` a ciegas: mostrar los archivos a incluir.
'@

Add-Issue 'B6' 'Modo claro/oscuro: no revierte el menú ni los botones y no se persiste' 'bug,P2-media' @'
**Problema**
- `SetModoClaro()` solo cambia fondo del form/lista/statusbar/botones; el `MenuStrip` y el `ForeColor` del form se quedan del modo oscuro (texto blanco sobre blanco).
- Las opciones *Apariencia → Modo claro/oscuro* no actualizan `config.ModoOscuro` ni guardan.
- `SetModoOscuro()` no toca el `StatusStrip` y solo recolorea un nivel de menú.
- Los diálogos (configuración, commit, repo, rama) no se tematizan.

**Solución**
Ver issue de tema unificado. Mientras tanto, resetear todos los colores en `SetModoClaro` y persistir la elección.
'@

Add-Issue 'B7' 'Crear repo en GitHub: owner hardcodeado y el push puede colgarse esperando credenciales' 'bug,P2-media' @'
**Problema**
- `CrearRepoGitHubYPublicar("scorpio21", ...)` fija el owner; con otro usuario la URL del remote es incorrecta.
- El PAT solo se usa para la API; el `git push` depende de credenciales externas. Al ejecutarse sin consola, Git puede quedarse esperando una entrada que nunca llega y la app se congela.
- Se ignoran los resultados de `git add` y `git commit`.
- El nombre de repo no se valida antes de usarlo en URL y línea de comandos.

**Solución**
- Obtener el login con `GET /user` (o usar el `full_name` devuelto por la API).
- Definir `GIT_TERMINAL_PROMPT=0` y autenticar el push de forma explícita, o delegar en Git Credential Manager.
- Validar nombre (`^[A-Za-z0-9._-]+$`) y comprobar `ExitCode` de cada paso.
- Ejecutar en segundo plano (ver issue de async).
'@

Add-Issue 'B8' 'Sin manejo global de excepciones; repo vacío o inválido cierra la app' 'bug,P2-media' @'
**Problema**
No hay `try/catch` en la mayoría de handlers ni `Application.ThreadException` / `AppDomain.UnhandledException`. Con `repoPath` vacío (valor por defecto de `RutaRepo`), `Process.Start` con `WorkingDirectory` inválido lanza excepción y la app se cierra. Además `CargarConfig` usa como fallback una ruta personal (`K:\AO_Jonathan\`) que nunca se aplica porque `RutaRepo` no es null.

**Solución**
- Handler global que registre y muestre un diálogo de error.
- Validar que `repoPath` existe y contiene `.git` antes de cada operación; si no, guiar al usuario a elegir ruta.
- Eliminar rutas personales hardcodeadas.
'@

Add-Issue 'B9' 'Opciones de configuración guardadas que nunca se leen' 'bug,P3-baja' @'
**Problema**
`RamaPorDefecto`, `AutoScroll`, `LogsEnTiempoReal`, `ConfirmarDestructivos` y `Tema` se muestran/guardan pero ningún código las usa (solo `ModoOscuro` e `IconosModernos`). `Tema` además duplica a `ModoOscuro`. `System.Management` está referenciado y no se usa.

**Solución**
Implementarlas o eliminarlas de la UI y del modelo. Quitar la dependencia no usada. Nota: la confirmación de descartar cambios debe seguir siendo siempre obligatoria.
'@

# ============================ ARQUITECTURA ===================================

Add-Issue 'A1' 'Las operaciones Git bloquean la interfaz (solo Actualizar es async)' 'architecture,P1-alta' @'
**Problema**
Solo `btnActualizar_Click` usa `Task.Run`. Comprobar, Subir, Descartar, Cambiar rama, Ver commits y Crear repo ejecutan git en el hilo de la UI (y `CrearRepoGitHubYPublicar` usa `.GetAwaiter().GetResult()`). La barra de progreso nunca se anima (de ahí el `Refresh()` forzado) y el README anuncia "operaciones en segundo plano". Tampoco se deshabilitan las acciones mientras hay una en curso.

**Solución**
- `async/await` en todas las operaciones.
- Deshabilitar acciones y mostrar progreso/estado mientras se ejecuta una operación; permitir cancelar.

**Criterio de aceptación**
- La ventana sigue respondiendo (mover, redimensionar) durante un `fetch`/`pull` largo.
- No se pueden lanzar dos operaciones a la vez.
'@

Add-Issue 'A2' 'Extraer un GitService: sin cmd.exe, con ArgumentList, ExitCode y lectura asíncrona de streams' 'architecture,security,P1-alta' @'
**Problema**
- Se usa `cmd.exe /C chcp 65001 > nul && ...` con concatenación de strings: nombres de repo/rama y mensajes llegan sin sanear (`%`, `&`, comillas) → fallos de escape e inyección de comandos.
- `ReadToEnd()` de stdout y luego de stderr puede producir interbloqueo si se llena el buffer de stderr.
- Hay ~6 bloques `ProcessStartInfo` duplicados aunque existe `EjecutarCmd`.
- La UI, la lógica Git y el I/O viven en el mismo form.

**Propuesta**
Clase `GitService` (async) que ejecute `git` directamente con `ProcessStartInfo.ArgumentList`, lea stdout/stderr de forma asíncrona y devuelva `{ ExitCode, Stdout, Stderr }`. Métodos tipados: `GetStatus()` (`status --porcelain=v2 -b`), `Fetch()`, `Pull()`, `Checkout()`, `GetBranches()`, `Commit()`, `Push()`.

Este issue es base de B2, B3, B5, B7 y A1.
'@

Add-Issue 'A3' 'Descartar cambios: mostrar vista previa de lo que se va a borrar (git clean -nd)' 'architecture,P2-media' @'
**Problema**
`git restore .` + `git clean -fd` borra archivos y carpetas no versionados. La confirmación es un texto genérico: no se sabe qué se perderá. En un repositorio con assets sin versionar es la acción más peligrosa de la app.

**Solución**
Ejecutar antes `git clean -nd` y `git status --porcelain`, mostrar la lista en el diálogo de confirmación, y pedir confirmación explícita.
'@

Add-Issue 'A4' 'Separar el log de archivo del panel de salida y añadir rotación' 'architecture,P2-media' @'
**Problema**
`Log()` escribe en `logs.txt` y además pinta cada mensaje en el panel, incluidos mensajes de depuración ("DEBUG: btnComprobar_Click llamado.", "ProgressBar activado (marquee)."). Se registra "Carpeta abierta correctamente." antes de abrirla. El log no tiene límite de tamaño.

**Solución**
- `Logger` independiente (niveles Debug/Info/Warn/Error), rotación por tamaño/fecha, ruta en `%LOCALAPPDATA%`.
- El panel solo muestra mensajes para el usuario; el nivel Debug solo va a archivo.
'@

Add-Issue 'A5' 'Activar Nullable, añadir tests de parseo de Git y limpiar código muerto' 'architecture,chore,P3-baja' @'
- `<Nullable>enable</Nullable>` y corregir avisos.
- Proyecto de tests (xUnit) para el parseo de `ahead/behind`, `status --porcelain` y manejo de errores.
- Eliminar handlers duplicados/no usados, la línea "color temporal para que lo veas" en `MostrarProgreso`, y `Config.resx.bak`.
- Opcional: usar `ApplicationConfiguration.Initialize()` y un `Program.cs` limpio.
'@

# ================================ DISEÑO =====================================

Add-Issue 'D1' 'Pantalla principal: cabecera de estado y barra de acciones visible' 'design,P1-alta' @'
**Problema**
Los botones Actualizar/Comprobar/Descartar/Abrir carpeta están con `Visible = false`. Al abrir la app solo se ve un cuadro vacío y un menú: no hay acciones visibles ni estado del repositorio.

**Propuesta**
- Cabecera con: ruta del repo, rama actual y estado (al día / N detrás / M por delante / cambios locales).
- Barra de acciones: Comprobar, **Actualizar** (primario destacado), Subir y Descartar (estilo destructivo y separado).
- Atajos de teclado y tooltips.
'@

Add-Issue 'D2' 'Panel de salida: sustituir el ListView por un visor con colores, copiar y buscar' 'design,P2-media' @'
**Problema**
El `ListView` (sin cabecera, columna fija de 600 px) corta el texto largo, todas las líneas tienen el mismo color, no se puede copiar/seleccionar cómodamente y los errores multilínea quedan en una sola fila.

**Propuesta**
`RichTextBox` de solo lectura (o ListView virtual con columna ajustable), fuente monoespaciada, color por nivel (OK/aviso/error/info), botones Copiar y Limpiar, auto-scroll controlado por la opción existente.
'@

Add-Issue 'D3' 'Sistema de tema unificado (claro/oscuro) para ventana, menú, statusbar y diálogos' 'design,P2-media' @'
**Problema**
El tema se aplica a mano y solo a medias (ver B6). El resaltado del menú usa el renderer por defecto: en modo oscuro el elemento seleccionado queda claro con texto ilegible (se ve en `img/menu.png`). Los diálogos creados en código y `FrmConfiguracion` no se tematizan.

**Propuesta**
- Clase `Tema` con paleta (fondo, superficie, borde, texto, acento, éxito/aviso/error).
- `ToolStripProfessionalRenderer` + `ProfessionalColorTable` propios.
- Aplicación recursiva a todos los controles y a cada diálogo al crearlo.
- Un único control de tema (claro/oscuro/sistema) persistido.
'@

Add-Issue 'D4' 'Iconos coherentes y nítidos (el ImageList está en 8 bits)' 'design,P3-baja' @'
**Problema**
- `imageList1.ColorDepth = Depth8Bit` (256 colores) → iconos pixelados.
- Subir y Actualizar usan el mismo check; Cambiar rama es un cuadrado rojo degradado; Comprobar usa un icono que no comunica nada; Crear repo usa "file" en código pero "folder" en el menú.
- *Iconos modernos* está invertido: los "modernos" son los bitmaps antiguos y los círculos de colores son el otro modo.

**Propuesta**
Un único set coherente (PNG/SVG de 16/20/24 px en 32 bits o Segoe Fluent Icons), significado distinto por acción, y eliminar el toggle *Iconos modernos*.
'@

Add-Issue 'D5' 'Selector de ramas real (git branch -a) en lugar de botones fijos MAIN / AOLIBRE' 'design,P2-media' @'
**Problema**
`ElegirRama()` ofrece solo dos botones fijos (`main`, `aolibre`). El README promete selector de ramas locales y remotas. `RamaPorDefecto` de la configuración no se usa.

**Propuesta**
`ComboBox`/lista con las ramas obtenidas de `git branch -a` (marcar la actual), validación y aviso si hay cambios locales sin guardar antes de cambiar.
'@

Add-Issue 'D6' 'Layout responsivo y High DPI (Anchor/Dock, MinimumSize, DpiMode)' 'design,P2-media' @'
**Problema**
El form principal no usa `Anchor` ni `Dock` ni `MinimumSize`: al maximizar, el contenido no crece. Los diálogos se construyen con `SetBounds` en píxeles. El diseñador guarda `AutoScaleDimensions 10x25` y no se configura High DPI.

**Propuesta**
`TableLayoutPanel`/`Dock` en el form y en los diálogos, `MinimumSize`, `ApplicationHighDpiMode = PerMonitorV2` en el csproj, probar a 100/150/200 %.
'@

Add-Issue 'D7' 'Textos y naming: "Comfiguraciòn", capitalización y nombre del producto inconsistente' 'design,docs,P3-baja' @'
- Menú: "Comfiguraciòn Avanzada..." → "Configuración avanzada…".
- Capitalización inconsistente ("Ver Commits nuevos" / "Ver Commits Recientes").
- Cuatro nombres para el mismo producto: *AOUpdate*, "Actualizar Repositorio" (título), "Argentum Godot Updater" (Acerca de), `FrmAOgodot` (clase). Unificar.
- "Acerca de" mostrar versión, enlace y licencia.
'@

Add-Issue 'D8' 'Barra de estado: mostrar rama y ahead/behind en lugar de un reloj con segundos' 'design,P3-baja' @'
La barra de estado muestra fecha y hora con segundos (un timer de 1 s) y la versión. Sustituir por rama actual, ahead/behind, estado (limpio/sucio) y hora de la última comprobación. Mantener la versión a la derecha.
'@

Add-Issue 'D9' 'Estado vacío guiado cuando no hay repositorio configurado' 'design,P2-media' @'
Cuando `RutaRepo` está vacío o no es un repo Git, mostrar en el panel principal un mensaje claro con un botón "Seleccionar repositorio…" (y, si Git no está en PATH, indicarlo con un enlace de instalación). Hoy no hay ningún onboarding.
'@

# =============================== SEGURIDAD ===================================

Add-Issue 'S1' 'Token PAT: sustituir el cifrado casero por DPAPI o por Git Credential Manager' 'security,P2-media' @'
**Problema**
`ConfigGit` cifra el token con AES-CBC y una clave derivada de `"AOUpdate2025Scorpio21-" + SID`. La cadena fija está en el binario y el SID no es secreto: cualquier proceso del mismo usuario puede descifrarlo. AES-CBC sin HMAC no autentica el dato. El README presenta esto como seguridad fuerte ("AES-256 + PBKDF2").

**Opciones**
1. `ProtectedData.Protect(..., DataProtectionScope.CurrentUser)` (DPAPI): menos código y gestionado por el sistema.
2. No guardar el token y delegar en Git Credential Manager (recomendado). Se elimina `ConfigGit.cs`.

Actualizar README para no prometer más de lo que ofrece.
'@

# ============================== RELEASE / REPO ===============================

Add-Issue 'R1' 'Limpiar el repositorio: obj/, .user, logs, .bak, config.json personal y App.config' 'release,chore,P2-media' @'
Comprobar que **no** estén versionados (y añadirlos a `.gitignore`):
- `obj/`, `bin/`, `*.csproj.user`
- `log.txt` (log de diagnóstico de MSBuild, ~8 MB, UTF-16) y `logs.txt` (el `.gitignore` solo cubre `logs.txt`)
- `config.json` de la raíz (contiene ruta personal `K:\...`; la app lee `Json/config.json`)
- `Forms/FrmAOgodot/FrmAOgodot.Config.resx.bak`

Además:
- Eliminar `App.config` (apunta a .NET Framework 4.7.2, sin efecto en net8).
- Si alguno ya estaba en el historial, valorar reescribirlo (no contenía el token, pero sí rutas locales).
'@

Add-Issue 'R2' 'Añadir LICENSE y corregir enlaces del README y de Ayuda > GitHub' 'docs,release,P3-baja' @'
- El README enlaza `LICENSE` pero no existe en el repo.
- Se enlazan Wiki y Discussions que pueden no estar habilitadas.
- *Ayuda → Abrir GitHub del proyecto* apunta a `scorpio21/ArgentumOnlineGodot`, no a este repositorio.
- README indica v1.0 y características que aún no se cumplen (p. ej. "operaciones en segundo plano", selector de ramas locales y remotas).
'@

Add-Issue 'R3' 'Workflow: publicar release en tags, propagar la versión a dotnet publish y arreglar el changelog' 'release,P2-media' @'
**Problemas en `.github/workflows/build-and-release.yml`**
- Se dispara con tags `v*`, pero el release solo se crea con `workflow_dispatch`.
- La versión (por defecto `1.0`) solo llega a Inno Setup; `dotnet publish` no recibe `/p:Version`, así que el exe dice 1.0.1 y el instalador otra cosa.
- `Select-String "## v1.0" -SimpleMatch` también coincide con `## v1.0.1` y toma la primera ocurrencia: las notas pueden salir de la versión equivocada.
- Los zips "singlefile" y "Portable" tienen el mismo contenido.

**Propuesta**
Una única fuente de versión (tag), `/p:Version=$version` en publish, extracción del changelog con coincidencia exacta del encabezado, y release automático en tags.
'@

Add-Issue 'R4' 'Instalador: AppId propio, PrivilegesRequired, evitar copiar img dos veces y reducir tamaño' 'release,P3-baja' @'
- `AppId={{A0B2C3D4-E5F6-7890-ABCD-EF1234567890}}` es un GUID de relleno; generar uno propio y no cambiarlo.
- Definir `PrivilegesRequired` explícito (relacionado con B4: si se instala en Program Files, config y logs deben ir a `%APPDATA%`).
- `img\*` se copia dos veces (desde `publish` y desde la raíz).
- Añadir `UninstallDisplayIcon`.
- Single-file self-contained sin compresión: probar `EnableCompressionInSingleFile` e `IncludeNativeLibrariesForSelfExtract`.
'@

# ---------------------------------------------------------------- ejecución
function Normalizar([string]$s) { ($s.ToLowerInvariant() -replace '\s+', ' ').Trim() }

if ($DryRun) { Write-Host "*** MODO DRY-RUN: no se creará nada ***" -ForegroundColor Yellow }

# Issues existentes (abiertos y cerrados), paginando; se excluyen las pull requests
$existentes = @()
$pagina = 1
while ($true) {
    $lote = @(Invoke-Gh GET "/repos/$Repo/issues?state=all&per_page=100&page=$pagina")
    if ($lote.Count -eq 0) { break }
    $existentes += $lote | Where-Object { -not $_.pull_request }
    if ($lote.Count -lt 100) { break }
    $pagina++
}
Write-Host ("Issues existentes: {0}" -f $existentes.Count) -ForegroundColor Cyan
foreach ($e in $existentes) {
    Write-Host ("   #{0} [{1}] {2}" -f $e.number, $e.state, $e.title) -ForegroundColor DarkGray
}
Write-Host ""

# Etiquetas (crear; si ya existe, actualizar)
if (-not $DryRun) {
    foreach ($l in $etiquetas) {
        $body = @{ name = $l.n; color = $l.c; description = $l.d }
        try { Invoke-Gh POST "/repos/$Repo/labels" $body | Out-Null }
        catch {
            try {
                $n = [uri]::EscapeDataString($l.n)
                Invoke-Gh PATCH "/repos/$Repo/labels/$n" @{ color = $l.c; description = $l.d } | Out-Null
            }
            catch { Write-Host ("Etiqueta '{0}': {1}" -f $l.n, (Get-DetalleError $_)) -ForegroundColor Red }
        }
    }
    Write-Host "Etiquetas listas." -ForegroundColor Green
}

$creados = 0; $omitidos = 0; $errores = 0
foreach ($i in $issues) {
    if ($Solo   -and ($Solo   -notcontains $i.Id)) { continue }
    if ($Omitir -and ($Omitir -contains    $i.Id)) { Write-Host "[$($i.Id)] omitido por -Omitir"; $omitidos++; continue }

    $marcador = "<!-- aoupdate-review:$($i.Id) -->"
    $titNorm  = Normalizar $i.Titulo
    $dup = $existentes | Where-Object {
        (Normalizar $_.title) -eq $titNorm -or ($_.body -and $_.body.Contains($marcador))
    } | Select-Object -First 1

    if ($dup) {
        Write-Host ("[{0}] YA EXISTE (#{1}) -> {2}" -f $i.Id, $dup.number, $i.Titulo) -ForegroundColor DarkYellow
        $omitidos++
        continue
    }

    if ($DryRun) {
        Write-Host ("[{0}] CREARÍA  ({1}) -> {2}" -f $i.Id, $i.Etiquetas, $i.Titulo) -ForegroundColor Green
        $creados++
        continue
    }

    $cuerpo = $i.Cuerpo.Trim() + "`n`n---`n_Origen: revisión de código y diseño (ID $($i.Id))._`n" + $marcador
    $payload = @{
        title  = $i.Titulo
        body   = $cuerpo
        labels = @($i.Etiquetas -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
    }
    try {
        $nuevo = Invoke-Gh POST "/repos/$Repo/issues" $payload
        Write-Host ("[{0}] creado -> {1}" -f $i.Id, $nuevo.html_url) -ForegroundColor Green
        $creados++
    }
    catch {
        Write-Host ("[{0}] ERROR: {1}" -f $i.Id, (Get-DetalleError $_)) -ForegroundColor Red
        $errores++
    }

    Start-Sleep -Seconds 2   # evitar el límite secundario de creación de contenido
}

Write-Host ""
Write-Host ("Resumen: {0} {1}, {2} omitidos/existentes, {3} errores." -f $creados, $(if ($DryRun) { 'se crearían' } else { 'creados' }), $omitidos, $errores) -ForegroundColor Cyan

Remove-Item $script:HeaderFile -ErrorAction SilentlyContinue   # borra el fichero temporal con el token