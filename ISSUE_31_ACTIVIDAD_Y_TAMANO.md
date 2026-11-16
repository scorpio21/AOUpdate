# Issue #31 — Panel de actividad y redimensionamiento

## Cambios
- Los seis botones de la ventana principal se alojan en un `TableLayoutPanel` de seis columnas iguales, **declarado en `FrmAOgodot.Designer.cs`** y editable desde Visual Studio [Diseño].
- El panel de actividad conserva su `ListView`, iconos y eventos; la única columna adapta su ancho al espacio disponible con el evento `Resize`.
- El modo claro y oscuro aplica colores a los botones del contenedor y mejora el contraste de la barra de estado en modo oscuro.
- No se modifican comandos Git, configuración del repositorio ni los formularios de configuración.

## Comprobaciones manuales en Visual Studio
1. Abrir `FrmAOgodot.cs [Diseño]` y `FrmConfiguracion.cs [Diseño]`.
2. Confirmar que `barraAcciones` se muestra como `TableLayoutPanel` con seis botones seleccionables desde el diseñador.
3. Compilar `dotnet build AOUpdate.sln -c Debug`.
4. Redimensionar la ventana desde el mínimo hasta pantalla maximizada: los botones deben adaptarse, sin solaparse.
5. Ejecutar `Comprobar` en un repositorio de pruebas y verificar que el texto de actividad utiliza el ancho del panel y que el historial sigue siendo legible.
6. Alternar claro/oscuro: botones, lista, menús y barra de estado deben mantener contraste.
7. Verificar `Actualizar`, `Commit + Push` y `Descartar` exclusivamente con un repositorio de pruebas.

> En este entorno no hay SDK de .NET / diseñador de WinForms. Hay revisión estructural, pero queda pendiente la compilación y apertura real del diseñador en Windows.
