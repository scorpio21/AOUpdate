# Corrección de tema claro — AOUpdate 1.0.3

## Síntoma
Al activar el modo claro, el menú principal cambia a claro pero los submenús de Archivo/Git/Herramientas/Apariencia/Ayuda conservan el fondo oscuro.

## Causa
`SetModoOscuro()` modifica los colores de `DropDownItems`, pero `SetModoClaro()` solo restablecía los colores de los elementos principales.

## Corrección
En `Forms/FrmAOgodot/FrmAOgodot.Apariencia.cs`, `SetModoClaro()` ahora restablece también el fondo y color del texto de cada desplegable y sus elementos. No se han creado controles, alterado el diseñador ni cambiado la lógica de Git.

## Prueba en Visual Studio
1. Abrir los formularios `FrmAOgodot.cs [Diseño]` y `FrmConfiguracion.cs [Diseño]`.
2. Compilar: `dotnet build AOUpdate.sln -c Release`.
3. Ejecutar; seleccionar Apariencia > Modo oscuro y después Modo claro.
4. Comprobar los cinco menús, incluidos los desplegables, y reiniciar la aplicación.

**Nota:** no compilado en este entorno. Verificar en Windows.
