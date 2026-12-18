# AOUpdate

Cliente gráfico de Git para Windows, desarrollado en C# con .NET 10 y WinForms. Reúne en una sola aplicación el trabajo diario con repositorios locales y las integraciones con GitHub, GitLab, Bitbucket y Jira.

**Versión actual:** v1.0.20 · [Descargas](https://github.com/scorpio21/AOUpdate/releases)

<p align="center"><img src="img/principal.png" alt="Ventana principal de AOUpdate" width="760" /></p>

## Características

- **Git:** commits, ramas, tags, stash, historial, diferencias y resolución de conflictos.
- **Mensajes de commit:** propuesta automática a partir de los cambios, o redactada por un modelo de IA local con Ollama, sin que el código salga del equipo.
- **GitHub:** repositorios, issues, etiquetas, pull requests, Actions, releases y tags.
- **GitLab, Bitbucket y Jira Cloud:** repositorios, solicitudes de revisión e incidencias.
- **Análisis de código:** diagnóstico, duplicados y correcciones con vista previa.
- **Interfaz:** temas claro y oscuro, iconos personalizables y manual de ayuda integrado (F1).
- **Actualizaciones:** aviso de nuevas versiones con descarga verificada.

<p align="center"><img src="img/configuracion.png" alt="Configuración de AOUpdate" width="600" /></p>

## Instalación

Requisitos: Windows 10/11 x64 y [Git para Windows](https://git-scm.com/download/win) en el PATH. El instalador y la versión portable incluyen .NET 10.

1. Descarga el instalador o la versión portable desde [Releases](https://github.com/scorpio21/AOUpdate/releases).
2. Abre AOUpdate y añade un repositorio local.
3. En **Configuración**, introduce solo las credenciales de los servicios que vayas a usar.

## Seguridad

Las credenciales se guardan cifradas con Windows DPAPI y solo se usan en este equipo. Las operaciones que borran datos remotos piden confirmación y quedan registradas. No compartas la carpeta `Configuracion`.

## Desarrollo

Requiere Visual Studio 2026 con el desarrollo de escritorio .NET y el SDK de .NET 10.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj
```

## Documentación

- Manual de usuario: **Ayuda → Manual** o F1 dentro de la aplicación ([versión de texto](docs/Manual.txt)).
- [Historial de versiones](CHANGELOG.md).
