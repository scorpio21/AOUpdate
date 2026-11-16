## v1.0.3 — Issue #5: notificaciones Toast (pendiente de validar)

- Avisos no modales de éxito al actualizar, publicar, cambiar rama o descartar cambios, y avisos de errores Git.
- Toast superpuesto que desaparece a los 4,5 segundos o se puede cerrar manualmente.
- Indicador «● Git en curso» visible durante las operaciones Git, sin confundirlo con la comprobación remota.
- Controles y temporizador definidos en `FrmAOgodot.Designer.cs`; comportamiento en `FrmAOgodot.Notificaciones.cs`.
- Temas claro y oscuro; el registro de actividad se mantiene íntegro.
- Nueve casos adicionales de prueba de la política de notificaciones (ejecutar en Windows).

## v1.0.3 — Issue #4: atajos de teclado (pendiente de validar)

- Corregido el modo oscuro del diálogo Subir cambios (FrmMensajeCommit).

- Atajos en los menús WinForms: Ctrl+P (Actualizar/pull), Ctrl+S (Commit + Push), Ctrl+B (Cambiar rama), Ctrl+L (Ver logs), Ctrl+, (Configuración), F5 (refrescar estado Git local) y Ctrl+Mayús+C (Comprobar cambios).
- Los menús muestran la combinación asignada mediante `ShortcutKeys`, configurada exclusivamente en `FrmAOgodot.Designer.cs`.
- F5 no realiza operaciones remotas; las operaciones con cambios siguen usando sus confirmaciones y mecanismos de cancelación anteriores.
- Sin nuevas dependencias ni modificaciones en los proyectos de pruebas; 55 pruebas previas pendientes de volver a ejecutar en Windows.

### Issue #8 — Corrección de sincronización de tema claro/oscuro
- Al cambiar el tema desde Apariencia, se actualiza y guarda `config.ModoOscuro`.
- Los formularios Git (incluido Gestión de Stash) usan el tema activo, sin quedarse con el valor anterior.
- Sin cambios en controles `.Designer.cs` ni comandos Git.

## v1.0.3 — Issue #8: barra de estado Git (pendiente de validar en Windows)

- Rama actual, número de archivos modificados y estado ahead/behind respecto al upstream.
- Diferencia explícita entre remoto configurado y último fetch/push/pull correcto o fallido.
- Consultas Git locales asíncronas cada 30 segundos, al abrir y tras las operaciones, sin realizar fetch periódico.
- Barra y etiquetas nuevas definidas en `FrmAOgodot.Designer.cs`, editables desde Visual Studio.
- Pruebas unitarias del parser de estado Git. El issue sigue abierto hasta validar en Visual Studio.

### Issue #10 — Avisos claros al aplicar o recuperar stashes
- Si existen cambios locales, mostrar los archivos detectados y recomendar guardarlos en otro stash antes de continuar.
- La confirmación de Aplicar/Recuperar selecciona **No** por defecto para evitar acciones involuntarias.
- Cuando Git impide recuperar un stash para proteger cambios locales, mostrar instrucciones claras en vez de la salida técnica de Git.
- No se cambian los comandos Git ni los archivos `.Designer.cs`.

## v1.0.3 — Issue #10: gestión de Git Stash (en validación)

- Nueva ventana «Git → Gestionar Stash...» con lista y previsualización del diff.
- Guardar cambios con mensaje opcional e inclusión opcional de archivos no seguidos.
- Aplicar sin borrar, recuperar con `pop`, y eliminar tras confirmación.
- Comprobación del SHA antes de aplicar/recuperar/eliminar para evitar actuar sobre un índice cambiado.
- Ejecución asíncrona con botón de cancelación. Diálogo y controles definidos en `FrmStash.Designer.cs`.
- Pruebas unitarias del parser de stashes; requiere validación con Git en Windows.

<!-- Issue #7: aviso de cancelación — actualización de revisión -->
- Mensajes de cancelación de creación en GitHub separados y legibles en el panel Git.
- Si GitHub confirmó la creación: URL, publicación sin confirmar y aviso de no eliminación.
- Si se canceló la solicitud HTTP sin respuesta: estado de creación desconocido, sin suponer éxito o fracaso.

### Issue #7 — Fase 4: crear repositorio GitHub cancelable
- Crear repositorio GitHub usa HTTP asíncrono cancelable y comandos Git cancelables.
- El nombre y la URL del repositorio provienen de la respuesta de GitHub; se elimina el propietario fijo.
- No se sobrescribe un remote `origin` existente; se comprueban los resultados de cada comando Git.
- Nuevo formulario `FrmCrearRepoGitHub` editable mediante el diseñador de Visual Studio.
- Cancelar después de crear el remoto no lo borra; se informa de las posibles operaciones parciales.

## v1.0.3 — Issue #7, fase 3 (pendiente de validar)

- Consultas «Ver commits nuevos» y «Ver commits recientes» asíncronas y cancelables.
- «Descartar cambios» usa `git status --short` y `git clean -nd` para previsualizar los archivos afectados y requiere confirmación; `restore` y `clean` pasan a ser cancelables.
- Sin cambios en los controles `.Designer.cs` ni en la creación de repositorios GitHub (todavía síncrona).
- Cancelar un descarte iniciado no recupera archivos; comprobar siempre `git status`.

## v1.0.3 — Corrección de contraste del selector de ramas

- Aplicados colores explícitos a los botones Continuar/Cancelar y al ComboBox editable en modo claro y oscuro.
- El tema se aplica también al contenedor de botones. Sin cambios en `FrmSelectorRama.Designer.cs` ni en los comandos Git.

# Historial de cambios — AOUpdate

Los cambios relevantes de cada versión se registran aquí.

### Issue #6 — Visor de diferencias (ajuste de líneas)
- Nueva opción «Ajustar líneas» en el encabezado de FrmDiff; activada por defecto.
- Permite alternar entre texto ajustado al ancho y desplazamiento horizontal, sin modificar el diff.
- Checkbox declarado en `FrmDiff.Designer.cs` y editable desde Visual Studio.

## v1.0.3 - 2026-11-14

### Rediseño de la interfaz — Issue #31 (cerrado)

- Reorganización de `FrmAOgodot`: cabecera con el repositorio, área de actividad y barra de seis acciones (Actualizar, Comprobar, Commit + Push, Abrir carpeta, Cambiar rama y Descartar).
- Barra de botones mediante `TableLayoutPanel`, editable desde el diseñador visual de Visual Studio.
- Panel `ListView` de actividad con columna adaptable al ancho de la ventana y mejor comportamiento al redimensionar.
- `FrmConfiguracion` reorganizado en grupos de Repositorio Git, Apariencia, Registro de actividad y Seguridad.
- Controles y disposición de los formularios definidos en sus archivos `.Designer.cs`; la lógica y aplicación de temas permanece en los archivos `.cs`.
- Restauración y conexión de opciones del menú Git: **Subir Cambios**, **Ver Commits Recientes** y **Actualizar Cambios**.

### Correcciones visuales y de funcionamiento

- Corregidos los colores de los submenús de Archivo, Git, Herramientas, Apariencia y Ayuda al volver al modo claro.
- `FrmConfiguracion` aplica el tema claro u oscuro al abrirse y permite previsualizar el cambio.
- **Guardar** conserva la configuración; **Cancelar** descarta los cambios sin guardar.
- Mejorado el contraste de botones y barra de estado en modo oscuro.
- Resueltos conflictos de nombres y eventos de controles que impedían abrir el diseñador de WinForms.

### Validación

- Confirmado por el usuario: guardado de Configuración, tema oscuro de Configuración y redimensionamiento de la ventana principal.
- Issue #31 cerrado como completado. Las pruebas automatizadas siguen pendientes (issue #13).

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

### Corrección de visualización del visor diff (issue #6)
- Cabecera y visor separados mediante TableLayoutPanel para impedir que los controles de acción queden ocultos durante la ejecución.

- Selector de rama editable: lista ramas locales y rama configurada; permite crear una rama inexistente tras confirmación.

### Issue #10 — Vista previa de Stash
- El panel del diff ocupa aproximadamente el 62 % del ancho inicial y puede ajustarse moviendo el separador.
- Casilla «Ajustar líneas del diff» para mostrar líneas completas sin desplazamiento horizontal.
- La interfaz permanece definida en `FrmStash.Designer.cs`.
