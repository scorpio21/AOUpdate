# AOUpdate — Estado actual del proyecto

> Punto de partida para retomar el trabajo en un chat nuevo. Actualizar al cerrar cada fase.
> Si este archivo contradice a `CHANGELOG.md`, manda el CHANGELOG.

**Última actualización:** 21-12-2026

## Datos básicos

- **Proyecto:** AOUpdate, C# WinForms (`net10.0-windows`), con un proyecto de pruebas xUnit en `Tests/` (`net10.0`).
- **Carpeta local:** `K:\AOUpdate\AOUpdate`
- **Repositorio:** https://github.com/scorpio21/AOUpdate
- **Última versión publicada:** v1.0.22 (21-12-2026, Latest, tag sobre `78c9c23`, publicada por el autor con el workflow `build-and-release`; `AOUpdate_1.0.22_Setup.exe` 55,7 MB y `AOUpdate_1.0.22_Portable.zip` 71,6 MB): repositorio público con el actualizador sin token (Issue #52), `LICENSE` (MIT), dos mensajes de error y el manual («Actualizaciones y token») retocados, y archivos de trabajo y capturas sin datos ajenos fuera de GitHub. La anterior fue la v1.0.21 (21-12-2026, tag sobre `8fe2f0d`; `AOUpdate_1.0.21_Setup.exe` 55,7 MB y `AOUpdate_1.0.21_Portable.zip` 71,5 MB): Issues #56, #57, #58 y #59 cerrados; tema oscuro en cuadros de texto, consola, Visor de código, desplegables (Krypton, Jira, Plantilla), lista de Adjuntos y ventanas de Jira; Git sin bloquear la ventana; tandas tercera y cuarta del #55. La anterior fue la v1.0.20 (18-12-2026, tag sobre `1298b30`): Ollama en directo con formato e idioma, arreglos de tema oscuro e iconos, validación del arranque tras administrador, pruebas de diseñador como estructura y README con capturas nuevas.
- **Validado en instalación real (18-12-2026):** la v1.0.18 del escritorio avisó de la v1.0.19 al arrancar; tras «Omitir esta versión» no vuelve a avisar al iniciar, y Ayuda > Buscar actualizaciones sí la muestra.
- **Actualización real a v1.0.22 (21-12-2026):** la v1.0.21 del Escritorio avisó de la v1.0.22 al arrancar («Versión instalada: v1.0.21 / Nueva versión disponible: v1.0.22», con las notas del CHANGELOG), sin ningún token (repositorio ya público); descargó el instalador, verificó su SHA-256 y, tras confirmar, lo ejecutó en modo silencioso, cerró la app y la relanzó. Resultado: `AOUpdate.exe` 1.0.22, título «v1.0.22». La carpeta `Configuracion` se conserva: los 26 archivos son idénticos a la copia previa por SHA-256. No probado: «Omitir esta versión» y «Más tarde», el `Setup.exe` en una instalación limpia ni el ZIP portable.
- **Actualización real a v1.0.21 (21-12-2026):** la v1.0.20 del Escritorio avisó de la v1.0.21 al arrancar («Versión instalada: v1.0.20 / Nueva versión disponible: v1.0.21», con las notas del CHANGELOG), descargó el instalador, verificó su SHA-256 y, tras confirmar, lo ejecutó en modo silencioso, cerró la app y la relanzó; sin UAC. Resultado: `AOUpdate.exe` 1.0.21.0, título «v1.0.21», Windows registra «AOUpdate versión 1.0.21» y el manual CHM instalado coincide byte a byte con el del repositorio. La carpeta `Configuracion` se conserva: los 26 archivos son idénticos a la copia previa por SHA-256 (credenciales cifradas incluidas) y `config.json` mantiene sus 34 claves sin cambios. No probado: «Omitir esta versión» y «Más tarde» en esta actualización, el `Setup.exe` en una instalación limpia ni el ZIP portable.
- **Repositorio público (21-12-2026):** `scorpio21/AOUpdate` es público, con licencia MIT (`LICENSE`), y el actualizador funciona sin token (Issue #52 cerrado). Comprobado con el código real de `GitHubReleaseClient` sin token y con un token inválido: devuelve la v1.0.21 y descarga el instalador de forma anónima con el SHA-256 correcto. Auditoría previa: sin secretos en los 233 commits ni archivos sensibles en el historial; el correo personal del autor queda visible en 18 commits antiguos (13-02 a 24-03-2026), aceptado. Los commits nuevos usan `7824081+scorpio21@users.noreply.github.com` (Git global y local) y están activados «Keep my email addresses private» y «Block command line pushes that expose my email». Sin token el límite de GitHub es de 60 consultas por hora por IP.
- **Actualización real a v1.0.20 (18-12-2026):** la v1.0.19 del Escritorio avisó de la v1.0.20 al arrancar y se actualizó desde el aviso (Windows la registra como 1.0.20 en `C:\Users\sonsc\Desktop\AOUpdate`). La carpeta `Configuracion` se conserva: de 26 archivos, 24 idénticos a la copia (incluidas las credenciales cifradas); `config.json` mantiene sus 29 claves sin cambios y añade las 5 nuevas de Ollama con sus valores por defecto, y `logs.txt` solo tiene una línea más de uso.
- **Siguiente versión:** v1.0.23, empezada y sin publicar (24-12-2026): en «Subir cambios» los archivos nuevos (`??`) salen desmarcados. Sin Issues abiertos. El #54 (barra inferior cortada con F5) se cerró como no planificado el 21-12-2026 porque no se ha vuelto a reproducir; se reabre si vuelve a ocurrir, anotando qué se hizo antes. El #55 (pruebas de formularios por comportamiento) se cerró como no planificado el 21-12-2026 tras cuatro tandas: unos 27 archivos de prueba siguen leyendo el código de los formularios como texto (los mayores: `ColumnasFormularios`, `GitHubCredencialCentralFormulario`, `RutasConfiguracion`, `GitHubReleasesDialogos` y `ActualizacionesInicio`); se migran solo si estorban al tocar una ventana, y el issue se puede reabrir. Sin comprobar en la app real: las ventanas de Jira (solo en un arnés; no se abren desde los menús) y el Visor de código. Pendiente aparte: investigar un mecanismo oficial para renovar las credenciales de claude-mem sin lanzar una consulta a mano.
- **Instalación de prueba (#53):** terminada. La carpeta de Program Files ya no existe y la v1.0.19 vuelve a estar instalada en el Escritorio. La copia de las dos configuraciones (`K:\AOUpdate\respaldo-issue53`) se borró el 18-12-2026, tras confirmar que la actualización a v1.0.20 conserva la configuración.
- Las notas de la Release v1.0.16 se corrigieron en GitHub el 15-12-2026 (antes decían «En desarrollo»).
- **Cómo se publica:** el workflow manual `build-and-release.yml` (workflow_dispatch, campo versión sin «v», p. ej. `1.0.18`) compila, genera instalador y ZIP, crea el tag `v1.0.18` y usa como notas la sección de esa versión del CHANGELOG, tal cual. Por eso la cabecera debe llevar fecha antes de lanzarlo.

## Fuentes de verdad (leer antes de trabajar)

1. `CHANGELOG.md`, sección «v1.0.22 - 2026-12-21» (la última publicada)
2. `mejoras_issues.md`, la misma sección y el historial de cada issue
3. `MEMORIA_AOUpdate_Disenador_WinForms.md`: normas y precedentes del diseñador de Visual Studio. Solo en la carpeta local: desde el 21-12-2026 no se publica en GitHub (como `CLAUDE.md`, `.claude/`, `docs/historico/` y `Guia_Compilacion_Instalador.txt`, todos en `.gitignore`)
4. `docs/AuditoriaDialogos.md`: diálogos temáticos

## Trabajo en curso

### Issue #45 — Icono en la barra de tareas (v1.0.18)

- **Causa:** `Forms/ReviewNavigation.cs` oculta a propósito la ventana anterior; si la siguiente tenía `ShowInTaskbar = false`, no quedaba ningún botón. Afectaba a Commit + Push, Cambiar rama, Configuración, Acerca de, Publicar proyecto y Crear repositorio en GitHub.
- **Corrección aplicada (15-12-2026):** la siguiente hereda el botón si la anterior lo tenía (`if (anterior.ShowInTaskbar) siguiente.ShowInTaskbar = true;`). Ocultación conservada y sin duplicados. Prueba `NavegacionBarraTareasTests`; 1481/1481, cero advertencias.
- **Validado en Windows (15-12-2026):** las seis ventanas mantienen un único botón con su icono; sin duplicados en diálogos internos ni en ventanas que ya tenían botón; recuperación tras Windows + D. «Subir cambios» no tiene botón de minimizar (diálogo), sin cambios en eso.
- **Cerrada en GitHub** el 15-12-2026, con un comentario que resume la causa y la corrección.

### «Omitir esta versión» en el aviso automático (v1.0.18, sin issue)

- **Implementado (15-12-2026):** botón `btnOmitir` en `FrmActualizacion` (solo en el aviso automático, oculto durante la descarga). Guarda `Configuracion.VersionOmitida`; el aviso de inicio la descarta con `GitHubReleaseUpdate.EsVersionOmitida`. La búsqueda manual la ignora. 1490/1490 pruebas, cero advertencias.
- **Validado en Windows (15-12-2026)** compilando con `<Version>1.0.16</Version>` temporal: botón visible en el aviso, `VersionOmitida = 1.0.17` guardada, sin aviso al reiniciar y la búsqueda manual sigue ofreciendo la v1.0.17 sin el botón. Para simular una versión antigua hay que cambiar `<Version>`; `AssemblyInformationalVersion` no basta.

## Trabajo cerrado de v1.0.17

### Issue #37 — Centro GitHub: creación de releases

- **Estado:** implementada. En Windows (15-12-2026): 1480/1480 pruebas, cero errores y advertencias en Debug y Release, y CHM recompilado sin avisos. Los 2 fallos de la primera ejecución ya no aparecen.
- **Validación completa (15-12-2026):** diseñador abierto; release preliminar `v0.0.3-prueba-37` creada en `scorpio21/pruebas` con adjunto, sin tocar la latest. El tag duplicado se rechaza sin escribir, con aviso «Release no creada» y el editor abierto. El tema oscuro se conserva durante la creación. CHM revisado: F1, búsqueda e índice funcionan.
- **Cerrada en GitHub** el 15-12-2026, con un comentario que resume la validación.
- **Opcional:** borrar la release de prueba `v0.0.3-prueba-37` en `scorpio21/pruebas`.

### Parche «credencial habitual caducada» (seguimiento de la Issue #46)

- **Estado:** aplicado el 15-12-2026. Con HTTP 401, la consulta de la última Release y la descarga del instalador se repiten una vez sin token, y se muestra un aviso para renovar el token. HTTP 403 no activa el reintento.
- **Archivos:**
  - `Core/GitHubReleaseClient.cs`
  - `Forms/FrmActualizacion.cs`
  - `Forms/FrmAOgodot/FrmAOgodot.Actualizaciones.cs`
  - `Tests/GitHubCredencialCaducadaTests.cs` (nuevo)
  - `Tests/ActualizacionesInicioTests.cs`
  - `docs/Manual.txt`
  - `docs/ManualCHM/cap10.htm`
- **Verificado fuera de Windows:** compila sin advertencias con nullable activado y desactivado, y las pruebas del actualizador pasan (28/28).
- **Verificado en Windows (15-12-2026):** `dotnet build` y `dotnet test` completos, 1480/1480 sin advertencias; CHM recompilado.
- **Verificado en Windows (15-12-2026):** `FrmActualizacion` abre en el diseñador; con token válido la búsqueda indica correctamente que v1.0.17 es posterior a la última Release (v1.0.16).
- **Prueba real (15-12-2026):** token fine-grained de prueba guardado y revocado después. Como `scorpio21/AOUpdate` es privado, el reintento sin token recibe 404 y la ventana muestra el mensaje «HTTP 401: la credencial habitual… Renuévala en Configuración > Seguridad» en lugar de un 404 genérico. Correcto. El aviso sobre las notas solo aparece con Releases públicas (cubierto por pruebas). Temas claro y oscuro correctos.
  - Nota: para la prueba, el token se guarda antes de revocarlo, porque «Guardar» lo comprueba con GitHub; con «Nuevo PAT» vacío solo cambia el nombre local.
- **Actualización real (15-12-2026):** instalación v1.0.15 en `C:\Users\sonsc\Desktop\AOUpdate` → v1.0.17. Aviso automático al iniciar, descarga con SHA-256 verificado, confirmación temática e instalación en la misma carpeta; tras actualizar, «Ya tienes la versión actual (última Release: v1.0.17)». Los 26 archivos de `Configuracion` quedaron idénticos. «Más tarde» vuelve a avisar en el siguiente arranque, y tras instalar AOUpdate se abre solo en la nueva versión, sin pedir reinicio (reapertura de v1.0.16 validada). Sin validar en la app: la descarga con token caducado (cubierta por pruebas).

### Issue #46 — Aviso de actualizaciones

- La validación funcional se completó en v1.0.13 (12-12-2026).
- Cerrada en GitHub (comprobado el 15-12-2026).

## Mejoras propuestas, sin issue todavía

1. ~~**Opción «Omitir esta versión» en el aviso automático.**~~ Hecho en v1.0.18.
2. ~~**Configuración en Program Files tras una ejecución elevada.**~~ Corregido en v1.0.18 (`Preparar`, parámetro `elevado` = `Environment.IsPrivilegedProcess`): como administrador no se crea una carpeta portable nueva; una carpeta existente sin escritura con AppData marcada vuelve a AppData y recupera lo que falte. En realidad el fallo impedía arrancar. Validado con una instalación real en Program Files en la v1.0.20 (#53). El aviso «No se puede escribir junto al ejecutable…» de `Program.cs` ya solo sale la primera vez (`RegistrarAvisoAppData`, marca `.aviso-appdata-v1` en AppData).

## Issues en GitHub

- Abiertas (21-12-2026): ninguna. Cerradas en la v1.0.21: #56, #57, #58 y #59. #55 y #54 cerradas como no planificadas el 21-12-2026 (ver «Siguiente versión»). #52 cerrada el 21-12-2026 al hacer público el repositorio.
- #44 (botones LaVolpe) y #24 (Windows Hello) cerradas como no planificadas por decisión del usuario; #24 se puede reabrir si AOUpdate pasa a usarse en equipos compartidos.

## Normas de trabajo

- Diseñador de Visual Studio operativo, con controles definidos en `*.Designer.cs`.
- Temas claro y oscuro, iconos personalizables y ToolTips profesionales.
- Diálogos temáticos con Cancelar como opción predeterminada; sin `MessageBox.Show` en los formularios.
- Documentación actualizada en cada cambio: `CHANGELOG.md`, `mejoras_issues.md`, `docs/Manual.txt` y las fuentes del CHM en `docs/ManualCHM`.
  - `Manual.txt` debe conservar exactamente 10 capítulos de nivel `# `.
  - Las páginas `cap*.htm` están en codificación windows-1252.
- Cero errores y advertencias en Debug y Release.
- Entrega: cambios en la carpeta y ZIP de los archivos modificados.

## Cómo retomar en un chat nuevo

1. Abre el chat desde la app de escritorio de Claude y conecta la carpeta `K:\AOUpdate\AOUpdate`.
2. Escribe: «Lee `docs/ESTADO_ACTUAL.md` y continúa con [tarea]».
3. Incluye los últimos resultados de Windows: número de pruebas, advertencias y qué fallos aparecen.
