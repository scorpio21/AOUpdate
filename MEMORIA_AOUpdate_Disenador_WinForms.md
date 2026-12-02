# Memoria técnica — AOUpdate: asterisco espontáneo del diseñador WinForms

Fecha: 1 de diciembre de 2026. Versión: v1.0.9, issue #38, fase 1.5.7.

## Síntomas
Al abrir formularios en el diseñador de Visual Studio aparece un asterisco sin editar nada. Al cerrar solicita guardar .cs, .Designer.cs y .resx. Los hashes SHA-256 pueden permanecer idénticos antes y después de guardar. Las marcas de Git son independientes del asterisco del diseñador.

## Causa y solución
En la issue #34 se identificaron mediante IComponentChangeService.ComponentChanging notificaciones de cambio de txtCarpeta.Size provocadas por TableLayoutPanel. El control de altura fija usaba DockStyle.Fill. La corrección consistió en sustituirlo por anclaje horizontal:

```csharp
// Antes
 txtCarpeta.Dock = DockStyle.Fill;
// Después
 txtCarpeta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
```

Ajustar Location, Size y Margin cuando corresponda para conservar el diseño. No reemplazar indiscriminadamente DockStyle.Fill en paneles, listas o controles que deban llenar toda la celda. Mantener el dibujo personalizado y la inicialización de ejecución fuera del diseño cuando proceda.

## Aplicación a Jira
La fase 1.5.7 aplicó esta estrategia a 16 controles: FrmGestionJira (4), FrmIncidenciasJira (5), FrmConsultaJira (3), FrmCrearJira (3) y FrmEditarJira (1). El usuario confirmó el resultado con «perfecto». No se aportó todavía una salida nueva de compilación o pruebas de esta fase en esta conversación; la última salida confirmada fue de 1155 pruebas correctas, cero errores y advertencias, en fase 1.5.5.

Paquete: AOUpdate_v1.0.9_Issue38_Fase1.5.7_AnclajesJira.zip.

## Protocolo si reaparece
1. Revisar controles de altura fija dentro de TableLayoutPanel, especialmente TextBox y ComboBox de una línea con DockStyle.Fill.
2. Si no está clara la causa, registrar temporalmente ComponentChanging para identificar componente y propiedad; retirar el diagnóstico después.
3. Comparar hashes antes y después de abrir y guardar; git diff compara contra el commit, no necesariamente contra el estado inmediatamente anterior.
4. Verificar apertura y cierre sin asterisco ni solicitud de guardar, F5, redimensionamiento y temas claro/oscuro.
5. Ejecutar dotnet clean, dotnet restore AOUpdate.sln, dotnet build AOUpdate.csproj y dotnet test Tests/AOUpdate.Tests.csproj --framework net10.0. Conservar todas las pruebas y exigir cero errores y advertencias antes de commit/push.
6. Conservar la reparación anterior de recursos de pruebas: copias durante compilación en lugar de enlaces en el árbol del proyecto de pruebas.

## Referencias históricas
- Issue #34: https://github.com/scorpio21/AOUpdate/issues/34#issuecomment-7171542204
- Commit de solución: https://github.com/scorpio21/AOUpdate/commit/6438d0608c207f0c04db8e690d0a13885fbb3871
- Issue #38: https://github.com/scorpio21/AOUpdate/issues/38

## MSB3577: recursos duplicados de FrmAOgodot (issue #39, fase 1.2)

Visual Studio creó `Forms/FrmAOgodot/FrmAOgodot.Estadisticas.resx`, sin entradas `data` ni `metadata`. Al asociarlo a la misma clase parcial que el recurso principal, MSBuild generó dos salidas `AOUpdate.FrmAOgodot.resources`. El archivo accidental no estaba versionado. Su eliminación manual restauró la compilación, con 1189 pruebas correctas y cero errores y advertencias (2 de diciembre de 2026).

Protección preventiva: en AOUpdate.csproj se aplica `<EmbeddedResource Remove="Forms\FrmAOgodot\**\*.resx" />`. La carpeta contiene exclusivamente clases parciales del formulario principal y no recursos legítimos. Se conserva la asociación `SubType=Code` de esas clases y el recurso auténtico `Forms/FrmAOgodot.resx`. Si alguna vez se necesita un recurso legítimo en esa carpeta, habrá que revisar expresamente la exclusión. No eliminar otros .resx ni ignorarlos globalmente.

Para reproducir la protección, con Visual Studio cerrado, copiar temporalmente el recurso vacío de FrmGitHubReleasesTags al nombre accidental anterior (solo si no existe), compilar y retirar la copia de prueba. Abrir únicamente el archivo principal FrmAOgodot.cs como diseñador, no sus clases parciales. Comprobar los nueve formularios de fase 1.1, y ejecutar las 1191 pruebas previstas. Las dos pruebas nuevas verifican la estructura del proyecto y los recursos de formularios reales; la compilación con un recurso accidental y la validación visual requieren Windows.


## FrmStash (fase 1.2.1)

Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Hipótesis pendiente de validar en Visual Studio; sin cambios en operaciones Git ni pruebas.
