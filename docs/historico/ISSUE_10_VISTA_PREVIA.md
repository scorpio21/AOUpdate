# Comprobación del visor Git Stash

1. Abre `FrmStash.cs` con el diseñador de Visual Studio y verifica que puedes seleccionar `chkAjustarLineas` y `layoutVistaPrevia`.
2. Ejecuta y abre Git > Gestionar Stash, selecciona un stash con líneas largas.
3. La vista previa debe ocupar aproximadamente el 62 % del espacio y mostrar líneas completas con «Ajustar líneas del diff» marcado.
4. Desmarca la casilla: las líneas conservarán su formato original y podrás desplazarte horizontalmente.
5. Arrastra el separador para modificar los anchos de lista y vista previa.
6. Repite las 42 pruebas existentes.

No se altera la ejecución de Git.
