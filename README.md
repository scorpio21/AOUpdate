# AOUpdate

Cliente gráfico de Git para Windows, desarrollado en C# con .NET 10 y WinForms. Centraliza la gestión de repositorios, la revisión de código y las integraciones con plataformas de desarrollo.

**Versión en desarrollo:** v1.0.10 · [Descargas oficiales](https://github.com/scorpio21/AOUpdate/releases)

<p align="center"><img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

## Funciones principales

- **Git:** repositorios, ramas, tags, stash, commits, historial, diferencias y resolución de conflictos.
- **GitHub:** repositorios, incidencias, pull requests, Actions y mantenimiento seguro de releases y tags.
- **GitLab y Bitbucket:** gestión de repositorios y solicitudes de revisión. Bitbucket Server/Data Center pendiente de validación real.
- **Jira Cloud:** consulta y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** diagnóstico, duplicados, exportación CSV y correcciones seguras con vista previa.
- **Interfaz:** temas claro y oscuro, iconos personalizables, auditoría y configuración portable.

## Instalación

Requisitos: Windows 10/11 x64 y [Git para Windows](https://git-scm.com/download/win) disponible en PATH. Las distribuciones autónomas incluyen .NET 10.

1. Descarga el instalador o la versión portable desde [Releases](https://github.com/scorpio21/AOUpdate/releases).
2. Abre AOUpdate y selecciona un repositorio local.
3. Configura únicamente las credenciales de los servicios que utilices.

## Seguridad

Las credenciales guardadas se protegen mediante Windows DPAPI. Las operaciones de mantenimiento remoto requieren permisos adecuados, confirmación y auditoría; las acciones de borrado son irreversibles desde AOUpdate. No publiques la carpeta local `Configuracion`.

## Desarrollo

Visual Studio 2026 (18.0 o superior), desarrollo de escritorio .NET y SDK .NET 10.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet restore AOUpdate.sln
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj --framework net10.0
```

Última validación en Windows: **1218 pruebas correctas** (2 de diciembre de 2026).

## Documentación

- [Manual de usuario](docs/Manual.txt) — también disponible en Ayuda → Manual.
- [Historial de versiones](CHANGELOG.md).
- [Mejoras e issues](mejoras_issues.md) — registro técnico y validaciones.
- [Incidencias y sugerencias](https://github.com/scorpio21/AOUpdate/issues).
