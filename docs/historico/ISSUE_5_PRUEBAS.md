# Issue #5 — Pruebas manuales

1. Compilar `AOUpdate.sln` y ejecutar los tests (74 esperados: 65 previos + 9 nuevos).
2. Cambiar tema claro/oscuro; ejecutar Comprobar y Actualizar. Durante cada operación aparece «Git en curso» en la barra inferior.
3. Actualizar un repositorio limpio: aparece aviso de éxito, desaparece solo después de 4,5 segundos y no elimina el mensaje del registro.
4. Subir un commit en repositorio de prueba: aparece aviso de éxito; el botón × permite cerrarlo.
5. Provocar un error Git no destructivo y verificar el aviso rojo y el mensaje completo en Actividad Git.
6. Alternar el tema con aviso todavía visible: colores adaptados y texto legible.
7. Comprobar que no sale un toast por cada mensaje de progreso ni en cada refresco automático del estado Git.

Los avisos son internos a la ventana principal, no notificaciones del Centro de actividades de Windows.
