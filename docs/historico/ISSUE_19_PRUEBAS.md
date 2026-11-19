# Issue #19 — Comprobaciones v1.0.4

1. Recompilar AOUpdate.sln (Debug y Release) y comprobar versión 1.0.4 en barra de estado.
2. Ejecutar las pruebas automatizadas (antes 160, ahora 171).
3. Abrir Herramientas → Gestionar complementos en modo claro y oscuro.
4. Abrir Carpeta plugins y crear `documentacion.json` con el ejemplo del README.
5. Recargar: debe aparecer inactivo; Activar: debe pasar a activo; Abrir enlace debe pedir confirmación.
6. Desactivar y volver a abrir ventana: debe permanecer inactivo.
7. Colocar un JSON malformado en la carpeta: debe rechazarse sin bloquear AOUpdate.
8. Confirmar que GitHub Actions usa versión 1.0.4 en ejecución manual.

**Alcance:** primera fase declarativa; NO ejecuta DLL, scripts ni código arbitrario. Issue #19 sigue abierto.
