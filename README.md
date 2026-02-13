# AOUpdate

Aplicación WinForms (NET Framework 4.7.2) para gestionar la actualización y el estado de un repositorio Git desde una interfaz gráfica.

## Requisitos

- Windows
- Git instalado y disponible en `PATH`
- Acceso a la carpeta del repositorio (por defecto se usa `K:\AO_Jonathan\` si no hay configuración)

## Configuración

La aplicación guarda la configuración (incluida la ruta del repositorio) en `config.json` (en el mismo directorio donde se ejecuta la app).

- Si `config.json` existe, se usa su contenido.
- Si no existe, se usan valores por defecto.

## Funciones

- Actualizar repositorio (`git pull`)
- Comprobar estado y cambios locales (`git status --porcelain`)
- Ver si estás adelantado/atrasado respecto a `origin` (según la rama actual)
- Cambiar de rama (`git checkout`)
- Ver commits locales respecto a `origin/main`
- Descartar cambios locales (`git restore .` y `git clean -fd`)
- Ver y limpiar logs (archivo `logs.txt`)
- Crear repositorio en GitHub y publicar una carpeta (menú `Git -> Crear repo en GitHub...`)

## Estructura del proyecto

- `Forms/`
  - Formularios WinForms (`FrmAOgodot`, `FrmConfiguracion`) y sus `.Designer.cs`/`.resx`.
  - Parciales de `FrmAOgodot` en `Forms/FrmAOgodot/`.
- `Core/`
  - Clases de configuración (`Configuracion.cs`).

## Notas

- `Descartar cambios locales` ejecuta una limpieza que puede borrar archivos no trackeados. Úsalo con cuidado.

## GitHub: crear repo y subir carpeta

La opción `Git -> Crear repo en GitHub...` permite:

- Crear un repositorio en tu usuario de GitHub.
- Inicializar Git en una carpeta que elijas.
- Hacer commit inicial y `push` a GitHub.

Requisitos:

- Un token **PAT** (Personal Access Token) de GitHub.

Importante:

- `GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}` es un token **de GitHub Actions** (CI) y no sirve para una app local.
- Debes usar el **valor real** de un PAT (el que generas en GitHub). No lo hardcodees en el código.
- Si durante el `push` GitHub te pide credenciales, usa:
  - Usuario: tu usuario de GitHub
  - Contraseña: tu PAT

### Guardado del token

- La app puede **recordar el token cifrado** en `configGIT.json` (local, no se sube a GitHub).
- Marca “Recordar token” para no volver a pegarlo.
- Si desmarcas, se borra el cifrado local.
