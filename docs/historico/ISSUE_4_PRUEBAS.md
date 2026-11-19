# Issue #4 — Atajos de teclado (verificación en Windows)

Abrir `AOUpdate.sln` en Visual Studio 2022 y recompilar. En `FrmAOgodot.cs [Diseño]`, seleccionar los menús y comprobar `ShortcutKeys` desde las propiedades del diseñador.

| Atajo | Prueba |
| --- | --- |
| Ctrl+P | Ejecuta la actualización de un repositorio Git de pruebas |
| Ctrl+S | Abre el diálogo de commit; cancelar sin subir nada |
| Ctrl+B | Abre el selector de ramas; cancelar sin cambiar |
| Ctrl+L | Muestra los logs |
| Ctrl+, | Abre Configuración |
| F5 | Actualiza rama/cambios/ahead-behind desde Git local; **no hace fetch/pull** |
| Ctrl+Mayús+C | Comprobar cambios con su operación remota normal |

Comprobar tema claro y oscuro, que los textos de los atajos se muestran a la derecha de los menús y que no se activa ninguna operación Git dos veces cuando hay otra en curso. Repetir las 55 pruebas del proyecto.

Precaución: Ctrl+S es Commit + Push, **no** guardar un archivo. Para probarlo, usar un repositorio de prueba y cancelar en el diálogo.

Compilación no disponible en este entorno: el resultado debe verificarse en Windows.
