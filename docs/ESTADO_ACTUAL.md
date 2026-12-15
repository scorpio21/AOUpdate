# AOUpdate — Estado actual del proyecto

> Punto de partida para retomar el trabajo en un chat nuevo. Actualizar al cerrar cada fase.
> Si este archivo contradice a `CHANGELOG.md`, manda el CHANGELOG.

**Última actualización:** 15-12-2026

## Datos básicos

- **Proyecto:** AOUpdate, C# WinForms (`net10.0-windows`), con un proyecto de pruebas xUnit en `Tests/` (`net10.0`).
- **Carpeta local:** `K:\AOUpdate\AOUpdate`
- **Repositorio:** https://github.com/scorpio21/AOUpdate
- **Versión preparada para publicar:** v1.0.17 (15-12-2026). CHANGELOG fechado y redactado para el usuario; el detalle de la validación está en `mejoras_issues.md`.
- **Última versión publicada:** v1.0.16 (14-12-2026). Sus notas en GitHub todavía dicen «En desarrollo».
- **Cómo se publica:** el workflow manual `build-and-release.yml` (workflow_dispatch, versión `1.0.17`) compila, genera instalador y ZIP, crea el tag `v1.0.17` y usa como notas la sección de esa versión del CHANGELOG, tal cual. Por eso la cabecera debe llevar fecha antes de lanzarlo.

## Fuentes de verdad (leer antes de trabajar)

1. `CHANGELOG.md`, sección «v1.0.17 - En desarrollo»
2. `mejoras_issues.md`, la misma sección y el historial de cada issue
3. `MEMORIA_AOUpdate_Disenador_WinForms.md`: normas y precedentes del diseñador de Visual Studio
4. `docs/AuditoriaDialogos.md`: diálogos temáticos

## Trabajo en curso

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
- **Sin validar en la app:** el aviso automático al iniciar y la descarga del instalador con token caducado, que solo se ejecutan si existe una Release más nueva que la instalada (cubiertos por pruebas).

### Issue #46 — Aviso de actualizaciones

- La validación funcional se completó en v1.0.13 (12-12-2026).
- Cerrada en GitHub (comprobado el 15-12-2026).

## Mejoras propuestas, sin issue todavía

1. **Opción «Omitir esta versión» en el aviso automático.** Ahora «Más tarde» vuelve a avisar en cada arranque.
2. **Configuración en Program Files tras una ejecución elevada.** Si AOUpdate se ejecuta una vez como administrador, se crea `{app}\Configuracion`. En los arranques posteriores sin elevación, `ComprobarEscritura` falla y no se pasa a AppData (`Core/RutasConfiguracion.cs`, `Preparar`). Prioridad baja.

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
