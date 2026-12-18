# AOUpdate — Estado actual del proyecto

> Punto de partida para retomar el trabajo en un chat nuevo. Actualizar al cerrar cada fase.
> Si este archivo contradice a `CHANGELOG.md`, manda el CHANGELOG.

**Última actualización:** 15-12-2026

## Datos básicos

- **Proyecto:** AOUpdate, C# WinForms (`net10.0-windows`), con un proyecto de pruebas xUnit en `Tests/` (`net10.0`).
- **Carpeta local:** `K:\AOUpdate\AOUpdate`
- **Repositorio:** https://github.com/scorpio21/AOUpdate
- **Última versión publicada:** v1.0.19 (16-12-2026, tag sobre `f15a0f9`), con instalador y un solo ZIP portable. Es la latest. Incluye el botón «Generar» (sin IA u Ollama local), el aviso para carpetas sin Git, «Ir a la carpeta» y los botones legibles en tema oscuro.
- **Validado en instalación real (18-12-2026):** la v1.0.18 del escritorio avisó de la v1.0.19 al arrancar; tras «Omitir esta versión» no vuelve a avisar al iniciar, y Ayuda > Buscar actualizaciones sí la muestra.
- **Siguiente versión:** v1.0.20 (en desarrollo). Hechas y cerradas: #47 menú de la consola en tema oscuro, #48 iconos en la ventana de actualización, #49 flechas de desplegables del editor de releases, #50 texto en directo al generar con Ollama, #51 formato e idioma del mensaje con IA, #53 arranque tras ejecutar como administrador (validado el 18-12-2026 con la v1.0.19 instalada en `C:\Program Files\AOUpdate`: usa AppData con aviso único, la ejecución elevada no crea `Configuracion` y la recuperación copia lo que falta sin sobrescribir). Abiertas: #52 actualizaciones sin token, #54 barra inferior cortada con F5 (no reproducido), #55 pruebas de formularios por comportamiento (en curso: primera y segunda tanda hechas con la ayuda `Tests/Disenador.cs`; el resto se cambia al tocar cada ventana).
- **Instalación de prueba (#53):** queda la v1.0.19 instalada en `C:\Program Files\AOUpdate`, registrada en Windows en lugar de la del Escritorio. Para volver: reinstalar eligiendo `C:\Users\sonsc\Desktop\AOUpdate` y borrar después la carpeta de Program Files como administrador. Copia de las dos configuraciones en `K:\AOUpdate\respaldo-issue53`. La instalación en Program Files usa la configuración antigua de `%LOCALAPPDATA%\AOUpdate`, no la del Escritorio: es lo esperado.
- Las notas de la Release v1.0.16 se corrigieron en GitHub el 15-12-2026 (antes decían «En desarrollo»).
- **Cómo se publica:** el workflow manual `build-and-release.yml` (workflow_dispatch, campo versión sin «v», p. ej. `1.0.18`) compila, genera instalador y ZIP, crea el tag `v1.0.18` y usa como notas la sección de esa versión del CHANGELOG, tal cual. Por eso la cabecera debe llevar fecha antes de lanzarlo.

## Fuentes de verdad (leer antes de trabajar)

1. `CHANGELOG.md`, sección «v1.0.19 - 2026-12-16»
2. `mejoras_issues.md`, la misma sección y el historial de cada issue
3. `MEMORIA_AOUpdate_Disenador_WinForms.md`: normas y precedentes del diseñador de Visual Studio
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
2. ~~**Configuración en Program Files tras una ejecución elevada.**~~ Corregido en v1.0.18 (`Preparar`, parámetro `elevado` = `Environment.IsPrivilegedProcess`): como administrador no se crea una carpeta portable nueva; una carpeta existente sin escritura con AppData marcada vuelve a AppData y recupera lo que falte. En realidad el fallo impedía arrancar. Pendiente: prueba real con una instalación en Program Files. El aviso «No se puede escribir junto al ejecutable…» de `Program.cs` ya solo sale la primera vez (`RegistrarAvisoAppData`, marca `.aviso-appdata-v1` en AppData).

## Issues en GitHub

- Sin issues abiertas (16-12-2026). #44 (botones LaVolpe) y #24 (Windows Hello) cerradas como no planificadas por decisión del usuario; #24 se puede reabrir si AOUpdate pasa a usarse en equipos compartidos.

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
