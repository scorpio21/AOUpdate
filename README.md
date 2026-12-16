# AOUpdate

Cliente gráfico de Git para Windows, desarrollado en C# con .NET 10 y WinForms. Centraliza la gestión de repositorios, la revisión de código y las integraciones con plataformas de desarrollo.

**Versión actual:** v1.0.19 (16 de diciembre de 2026) · [Descargas oficiales](https://github.com/scorpio21/AOUpdate/releases)

<p align="center"><img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

## Funciones principales

- **Git:** repositorios, ramas con publicación guiada y subida de commits pendientes sin duplicarlos, tags con SHA de commit, rejilla temática y diálogos adaptados, stash, commits, historial, diferencias y resolución de conflictos.
- **GitHub:** repositorios, gestión de etiquetas (consulta, creación, edición y eliminación), incidencias con selectores filtrables de etiquetas y asignados y acciones personalizables, pull requests, Actions y mantenimiento seguro de releases y tags con columnas adaptadas al contenido y recarga automática tras borrado.
- **GitLab y Bitbucket:** gestión de repositorios y solicitudes de revisión. Bitbucket Server/Data Center pendiente de validación real.
- **Jira Cloud:** consulta y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** diagnóstico, duplicados, exportación CSV, correcciones seguras con vista previa e indicador de actividad adaptado al tema.
- **Interfaz:** temas claro y oscuro, columnas adaptadas al contenido, botones principales y gestor de iconos con distribución adaptable, catálogo ampliado y estilo temático e iconos personalizables en acciones y diálogos, auditoría con columnas adaptables y configuración portable.

## Instalación

El actualizador verifica SHA-256 y requiere acceso al repositorio GitHub cuando es privado. La descarga autenticada (#46), el aviso automático, Más tarde y la actualización real v1.0.12 → v1.0.13 con conservación de configuración se han validado en Windows.

Requisitos: Windows 10/11 x64 y [Git para Windows](https://git-scm.com/download/win) disponible en PATH. Las distribuciones autónomas incluyen .NET 10.

1. Descarga el instalador o la versión portable desde [Releases](https://github.com/scorpio21/AOUpdate/releases).
2. Abre AOUpdate y selecciona un repositorio local.
3. Configura únicamente las credenciales de los servicios que utilices.

## Seguridad

Gestiona el PAT principal de GitHub en **Configuración → Seguridad → Gestionar token**. El respaldo anterior se conserva para diagnóstico. Las credenciales guardadas se protegen mediante Windows DPAPI. Las operaciones de mantenimiento remoto requieren permisos adecuados, confirmación y auditoría; las acciones de borrado son irreversibles desde AOUpdate. No publiques la carpeta local `Configuracion`.

## Desarrollo

Visual Studio 2026 (18.0 o superior), desarrollo de escritorio .NET y SDK .NET 10.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet restore AOUpdate.sln
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj --framework net10.0
```

Última validación en Windows: **1541 pruebas correctas**, cero errores y advertencias en Debug y Release (16 de diciembre de 2026, v1.0.19). Botón «Generar» (sin IA y con Ollama local) y botones legibles en tema oscuro validados en Windows.

Editor Markdown de GitHub (#40): desde Herramientas > GitHub — Gestión de Issues, o desde Gestionar Issue > Editar contenido. Vista previa local sin HTML activo ni carga remota; creación, edición, pegado, refresco automático y ambos temas validados en Windows.

## Documentación

- **Manual ilustrado CHM:** Ayuda → Manual y F1 contextual; [manual de texto de respaldo](docs/Manual.txt) y [fuentes editables](docs/ManualCHM/LEEME.md).
- [Guía visual del Gestor de iconos](docs/GuiaVisual.md).
- [Historial de versiones](CHANGELOG.md).
- [Mejoras e issues](mejoras_issues.md) — registro técnico y validaciones.
- [Incidencias y sugerencias](https://github.com/scorpio21/AOUpdate/issues).

La v1.0.19 añade el botón «Generar» en Subir cambios, que propone el mensaje del commit a partir del git diff o, de forma opcional, lo redacta con Ollama en tu propio equipo. También ayuda a preparar carpetas sin Git, abre la carpeta de un repositorio con clic derecho y mantiene legibles los botones del tema oscuro durante las operaciones.
