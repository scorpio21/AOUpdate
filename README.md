# AOUpdate

**Cliente gráfico de Git para Windows**, desarrollado en C# con .NET 8 y WinForms. Permite gestionar repositorios locales y remotos, revisar cambios y trabajar con GitHub, GitLab y Jira desde una misma aplicación.

Versión estable: **[v1.0.5](https://github.com/scorpio21/AOUpdate/releases/tag/v1.0.5)** · En desarrollo: **v1.0.6**.

<p align="center"><img src="img/menu.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

## Funciones principales

- **Git:** estado, fetch, pull, commit y push con selección de archivos; ramas, tags, stash, historial, diferencias y resolución de conflictos.
- **GitHub y GitLab:** gestión de repositorios (en desarrollo: asistente numerado para publicar proyectos locales en GitHub, con selección de archivos, `.gitignore`, recuperación de la última carpeta, pasos completados, indicador de actividad e iconos propios), consulta y revisión de Pull Requests y Merge Requests; gestión de incidencias GitHub.
- **Jira Cloud:** búsqueda, creación y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** sintaxis C#, JSON y XML; PHP y JavaScript opcionales; complejidad, duplicados, filtros, CSV y corrección segura de espacios finales en C# y JSON con vista previa y respaldo.
- **Interfaz y seguridad:** temas claro y oscuro, auditoría Git, cancelación de operaciones compatibles y almacenamiento opcional de tokens mediante Windows DPAPI.


## Instalación y uso

1. Instala [Git para Windows](https://git-scm.com/download/win) y asegúrate de que esté disponible en PATH.
2. Descarga el instalador o la versión portable desde [GitHub Releases](https://github.com/scorpio21/AOUpdate/releases).
3. Abre AOUpdate y selecciona un repositorio local. Configura las credenciales únicamente para los servicios que utilices.

Requisitos: Windows 10/11 x64. Las distribuciones autónomas incluyen .NET 8. PHP y Node.js solo son necesarios para sus linters opcionales. Las integraciones remotas requieren credenciales y permisos adecuados.

## Desarrollo

Requiere Visual Studio con desarrollo de escritorio .NET y SDK .NET 8.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet restore
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj
```

Los formularios se editan desde el diseñador WinForms; el dibujo personalizado del analizador se activa en ejecución. Los workflows `build-and-test` y `build-and-release` son manuales.

## Documentación y soporte

- [Historial de versiones](CHANGELOG.md)
- [Guía detallada de v1.0.5 (archivo histórico)](docs/historico/README-v1.0.5.md)
- [Incidencias y sugerencias](https://github.com/scorpio21/AOUpdate/issues)
