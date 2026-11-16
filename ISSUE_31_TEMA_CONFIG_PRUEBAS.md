# Issue #31 — Tema de FrmConfiguracion

- La configuración aplica al abrirse el tema guardado (claro/oscuro).
- Marcar/desmarcar **Modo oscuro** actualiza la vista previa sin guardar.
- **Guardar** conserva el valor elegido; **Cancelar** no modifica la configuración del formulario principal.
- Se mantienen los controles y el layout exclusivamente en `FrmConfiguracion.Designer.cs`; solo se modifican colores y estilos en `FrmConfiguracion.cs`.

## Comprobaciones en Visual Studio
1. Abrir `FrmConfiguracion.cs [Diseño]` y comprobar que los controles son editables.
2. Compilar con `dotnet build AOUpdate.sln -c Debug`.
3. Abrir Configuración con modo oscuro y verificar grupos, textos, botones y campos oscuros.
4. Desactivar Modo oscuro y verificar la vista previa clara.
5. Pulsar Cancelar y confirmar que el modo anterior sigue guardado.
6. Reabrir, cambiar modo, pulsar Guardar y verificar que la ventana principal utiliza el tema seleccionado.

**Nota:** No se ha podido ejecutar la compilación WinForms en este entorno (sin SDK de .NET). La prueba real de diseñador y de runtime debe hacerse en Visual Studio/Windows.
