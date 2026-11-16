# Issue #31 — comprobación de diseño (v1.0.3)

## Condición obligatoria
Toda la interfaz se define mediante `InitializeComponent()` en los archivos `Forms/*.Designer.cs`. Los eventos de los nuevos botones están conectados a métodos existentes. La lógica de aplicación no crea controles.

## Verificación en Visual Studio 2022
1. Ejecutar `dotnet restore` y `dotnet build AOUpdate.sln -c Release`.
2. Abrir `Forms/FrmAOgodot.cs` → **Ver diseñador**. Mover un control y deshacer; guardar.
3. Abrir `Forms/FrmConfiguracion.cs` → **Ver diseñador**. Comprobar los GroupBox y guardar.
4. Ejecutar en modo claro y oscuro, probar menú y cada botón (especialmente Commit + Push y Descartar solo en repositorio de pruebas).
5. Redimensionar la ventana principal y comprobar el listado, cabecera y barra de estado.
6. Verificar que la configuración se guarda y que los botones Guardar/Cancelar siguen actuando correctamente.

## Alcance
Primera fase de modernización de la interfaz; sin pestañas ni nuevas funciones Git. No se ha realizado compilación en este entorno (SDK .NET no disponible). No cerrar el issue #31 sin validar en Visual Studio.
