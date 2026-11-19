# Issue #6 — Ver diferencias de Git

Abrir `AOUpdate.sln` en Visual Studio 2022, compilar Debug y ejecutar todas las pruebas (26 existentes + 3 nuevas = **29 esperadas**).

En un repositorio de pruebas, modificar un fichero existente, crear uno nuevo y dejar un cambio en staging (`git add archivo`). Abrir **Git → Ver diferencias (diff)...**, seleccionar cada archivo y comprobar líneas añadidas verdes y eliminadas rojas. Redimensionar ventana y alternar temas. Marcar y desmarcar **Ajustar líneas**: con la opción activa el texto largo debe caber en el panel; desactivada debe permitir desplazamiento horizontal. El botón Actualizar debe reflejar cambios nuevos.

La ventana es de solo lectura: no añade, descarta, confirma ni sube cambios. Usa `git diff HEAD -- <ruta>` para cambios tracked, tanto staged como unstaged, y visualiza archivos untracked de hasta 1 MiB. No muestra contenidos binarios.

Para renombrados complejos se muestra el diff de la ruta final; `git diff HEAD -- <ruta>` puede no mostrar correctamente la eliminación asociada a la ruta antigua. En repositorios sin commit inicial, el fallback puede omitir staged. Estos son límites conocidos de esta primera iteración.

**No compilado aquí:** no existe el SDK .NET para WinForms en este entorno. Verificar la apertura de `FrmDiff.cs [Diseño]`.

## Corrección: barra de herramientas oculta en ejecución (16/11/2026)
- El formulario usa ahora `layoutPrincipal` (TableLayoutPanel) con fila superior fija y fila inferior flexible.
- `layoutCabecera` separa la información y los controles de acción en dos columnas.
- `panelHerramientas` aloja `Ajustar líneas`, `Actualizar` y `Cerrar`, sin superponerse al SplitContainer.
- Todo se declara en `FrmDiff.Designer.cs` y permanece editable en Visual Studio.
- Comprobar en ejecución los tres controles y el redimensionamiento de la ventana.
- Comprobar en el diseñador que el layout conserva los controles.
