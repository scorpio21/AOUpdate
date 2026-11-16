# Issue #31 — Configuración visual

## Ajustes

- Separados los controles en cuatro grupos: Repositorio Git, Apariencia, Registro de actividad y Seguridad.
- Conservados los controles y los nombres utilizados en `FrmConfiguracion.cs`.
- Añadido texto explicativo a la confirmación de operaciones destructivas.
- Todos los controles de interfaz están definidos en `FrmConfiguracion.Designer.cs` (sin controles creados en tiempo de ejecución).
- Conservadas las conexiones existentes (`BtnExaminar_Click`, Guardar y Cancelar).

## Comprobación pendiente en Visual Studio 2022

1. Abrir `FrmConfiguracion.cs [Diseño]` y guardar el formulario.
2. Compilar en Release: `dotnet build AOUpdate.sln -c Release`.
3. Abrir configuración y comprobar ruta, rama, checks, Guardar y Cancelar.
4. Comprobar escalado de Windows 125 % y 150 %.
5. Abrir `FrmAOgodot.cs [Diseño]` y comprobar que el formulario principal no ha cambiado.

No se ha podido realizar compilación WinForms en este entorno Linux.
