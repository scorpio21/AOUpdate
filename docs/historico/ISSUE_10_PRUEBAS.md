# Issue #10 — Gestión de Stash (versión de prueba)

1. Abrir `FrmStash.cs [Diseño]` en Visual Studio y comprobar que todos los controles son editables.
2. Compilar AOUpdate y ejecutar las pruebas: `dotnet test AOUpdate.sln -c Debug`.
3. En un repositorio de pruebas, editar un archivo y crear otro. Abrir `Git → Gestionar Stash...`.
4. Guardar con un mensaje e **Incluir archivos nuevos (-u)**. Confirmar que ambos cambios desaparecen del directorio de trabajo y figuran en la lista.
5. Seleccionar el stash: comprobar previsualización del diff. Aplicar: restaurar los cambios sin eliminar el stash.
6. Volver a dejar limpio el directorio de pruebas; usar Recuperar (Pop): recupera y elimina el stash si no hay conflictos.
7. Crear otro stash y probar Eliminar, cancelar primero la confirmación y luego aceptarla.
8. Probar modo oscuro y claro, ampliar/reducir la ventana y verificar Cancelar Git.

## Advertencias
- No utilizar en un repositorio con trabajo importante hasta validar.
- `apply`/`pop` pueden generar conflictos; `pop` conserva el stash si hay conflictos.
- Cancelar Git no revierte automáticamente los cambios que ya hayan ocurrido.
- `--include-untracked` añade archivos nuevos no ignorados; no añade archivos ignorados.
- Las operaciones Git se ejecutan desde el formulario sin modificar otros repositorios.

## Pruebas del aviso mejorado
1. Guardar un stash de `README.md` y luego modificar `README.md` en el directorio de trabajo.
2. Seleccionar el stash y pulsar **Recuperar (Pop)**: el diálogo debe mostrar los archivos locales y recomendar **Guardar** primero.
3. Confirmar que **No** está seleccionado por defecto y que cancelarlo no modifica nada.
4. Elegir **Sí** en un repositorio de pruebas y comprobar que, si Git protege los cambios, aparece una explicación clara y el stash se conserva.
5. Guardar los cambios locales en un segundo stash; después recuperar el stash original.
6. Ejecutar las 42 pruebas automatizadas de la versión anterior.
