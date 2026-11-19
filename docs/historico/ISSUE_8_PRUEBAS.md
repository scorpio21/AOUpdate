# Issue #8 — Comprobaciones para Visual Studio 2022

1. Abrir `Forms/FrmAOgodot.cs [Diseño]` y editar los rótulos nuevos de StatusStrip.
2. Ejecutar la solución, sin repositorio: no debe fallar.
3. Seleccionar repo Git con cambios locales y archivos nuevos: `Cambios: N`.
4. Cambiar a otra rama: debe actualizarse `Rama: ...`.
5. Probar repo con upstream, con 1 commit delante y 1 detrás: debe mostrar flechas `↑1 ↓1`.
6. Probar repo sin remoto y sin upstream, deben mostrarse estados explícitos.
7. Antes de fetch, `No verificada`; tras fetch correcto, `Remoto OK HH:mm`.
8. Forzar fallo de fetch sin perder los cambios: `Operación remota fallida HH:mm`.
9. Tema claro y oscuro, redimensionar, maximizar y comprobar textos legibles.
10. Ejecutar las pruebas automatizadas. Se esperan 55 (42 anteriores + 13 nuevas).

No se ejecutó compilación WinForms en este entorno. Git se consulta de forma local en la barra; conexión solo se comprueba durante operaciones remotas explícitas.

## Tema de Gestión de Stash
1. Elegir Apariencia > Modo claro y abrir Git > Gestionar Stash: debe mostrarse claro.
2. Elegir Apariencia > Modo oscuro y volver a abrir Stash: debe mostrarse oscuro.
3. Reiniciar AOUpdate y verificar que recuerda el tema seleccionado.
4. Verificar también el tema del visor Diff y selector de ramas.
5. Ejecutar las 55 pruebas automatizadas.
