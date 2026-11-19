# Issue #11 — comprobación de Tags

1. Abrir `FrmTags.cs [Diseño]` y comprobar que se editan los controles.
2. En modo claro y oscuro, abrir Git → Gestionar Tags.
3. Crear tag anotado de prueba `prueba-v1` con mensaje en un repositorio temporal.
4. Seleccionarlo y publicarlo en un remoto de pruebas. Comprobar columna de publicación.
5. Con cambios locales, verificar que checkout se bloquea; sin ellos, comprobar aviso de HEAD separado.
6. Eliminar tag local; para eliminarlo en remoto debe marcarse explícitamente la casilla.
7. Ejecutar pruebas automatizadas: se esperan 65 (55 previas + 10 nuevas).

No ejecutar borrados de tags en un repositorio de producción. Requiere compilación y validación en Visual Studio 2022.
