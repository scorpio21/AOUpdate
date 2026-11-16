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
