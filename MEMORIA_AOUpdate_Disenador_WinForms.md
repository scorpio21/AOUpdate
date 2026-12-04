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

Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Validado por el usuario en Visual Studio: ya no aparece el asterisco. Compilación correcta y 1191/1191 pruebas superadas, sin errores ni advertencias. Sin cambios en operaciones Git ni pruebas.


## MSB3577: reincidencia y diagnóstico confirmado (2 de diciembre de 2026)

Tras la fase 1.2.1, Visual Studio generó otro recurso vacío: `Forms/FrmAOgodot/FrmAOgodot.GitLab.resx`. La exclusión `EmbeddedResource Remove` no bastó. Se añadió además, en el primer PropertyGroup, la siguiente propiedad, conservando las exclusiones existentes:

```xml
<DefaultItemExcludes>$(DefaultItemExcludes);Forms/FrmAOgodot/**/*.resx</DefaultItemExcludes>
```

El error persistió porque Visual Studio había añadido una inclusión explícita posterior en AOUpdate.csproj:

```xml
<EmbeddedResource Include="Forms\FrmAOgodot\FrmAOgodot.GitLab.resx" />
```

### Diagnóstico y reparación verificados

1. Cerrar Visual Studio y listar los recursos con `Get-ChildItem Forms -Recurse -Filter "FrmAOgodot*.resx"`.
2. Ejecutar `dotnet msbuild AOUpdate.csproj -getItem:EmbeddedResource > recursos.txt` y `dotnet msbuild AOUpdate.csproj -getProperty:DefaultItemExcludes`. El JSON confirmó que el recurso principal procedía del SDK y el accidental del propio AOUpdate.csproj (`DefiningProjectFullPath`).
3. Retirar únicamente la inclusión explícita accidental del .csproj. Mantener ambas exclusiones y el recurso auténtico `Forms/FrmAOgodot.resx`. Conservar también `docs/Manual.txt`.
4. Compilar manteniendo temporalmente el archivo accidental en disco: compilación correcta y 1191/1191 pruebas.
5. Tras la comprobación posterior del diseñador, la compilación volvió a ser correcta y `Select-String -Path AOUpdate.csproj -Pattern 'EmbeddedResource Include'` mostró únicamente la inclusión legítima del manual.
6. Confirmar que el .resx accidental carece de entradas reales `data` y `metadata`; eliminar únicamente ese archivo. Ejecutar clean, build y test: compilación correcta, 1191/1191 pruebas, cero errores y advertencias. Revisar git diff y retirar recursos.txt del árbol de trabajo antes del commit.

### Limitación pendiente

Las exclusiones protegen frente a recursos incorporados automáticamente, pero no garantizan impedir una inclusión explícita posterior creada por Visual Studio. No se ha demostrado que el diseñador no vuelva a generar el problema. No abrir las clases parciales como formularios; utilizar el diseñador del archivo principal. Si reaparece MSB3577, repetir el diagnóstico anterior antes de modificar o eliminar archivos. No confundir las pruebas independientes correctas con una compilación correcta de AOUpdate.csproj.

Estado: reparación comprobada; issue #39 permanece abierta para la fase 2 (borrado seguro de releases y tags).

## Regla de continuidad — v1.0.10

Conservar el protocolo de anclajes y recursos descrito arriba al trabajar en las siete issues abiertas. La fase 0 solo modifica metadatos de versión y documentación, además del User-Agent de comprobación del token; no altera archivos Designer.cs o resx. Es obligatoria la comprobación real del diseñador en Windows antes de validar la fase. Tras terminar las siete issues, realizar las cuatro pruebas de instalación y actualización enumeradas en `mejoras_issues.md`, aunque el número de versión sea distinto.

## Continuidad — Issue #42, fase 1.1

Fase 0: 1218 pruebas correctas y commit/push confirmados por el usuario. La fase 1.1 cambia únicamente lógica de credenciales, User-Agent, pruebas y documentación; ningún Designer.cs ni resx. Mantener el protocolo de comprobación visual y las cuatro pruebas finales de instalación y actualización.

## Continuidad — Issue #42, fase 1.2

Fase 1.1 validada: 1221 pruebas, commit/push confirmado. Fase 1.2 solo cambia lógica de presentación de permisos, ocultamiento de credenciales, pruebas y documentación. Sin modificaciones de Designer.cs ni resx. Validación Windows pendiente (1225 pruebas previstas). Mantener las cuatro pruebas finales de instalación y actualización.

## Continuidad — Issue #42, fase 1.3

Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.


## v1.0.10 — Issue #42, fase 1.4.1

Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.


## v1.0.10 — Fase 1.4.2

Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues. Los nuevos cuadros de nombre del formulario de creación usan anclaje horizontal; no se agregan controles de interfaz dinámicamente. Revisar asteriscos espontáneos al abrir y cerrar ambos diseñadores. Los archivos .resx se mantienen intactos.


## Fase 1.4.2a — Catálogo de iconos

Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

## FrmConfiguracion (issue #42, fase 1.4.2b)

Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

## Confirmación posterior — FrmConfiguracion y FrmCrearRepoGitHub (4 de diciembre de 2026)

La fase 1.4.2b fue compilada y probada en Windows: 1237/1237, cero errores y advertencias. Las capturas posteriores muestran ambos diseñadores abiertos sin asterisco involuntario. La corrección localizada de alturas de TextBox (27 a 23 px) y etiqueta (25 a 21 px) en FrmConfiguracion queda validada para el síntoma observado; no se aisló una causa única mediante ComponentChanging. En paneles de posición fija, comprobar alturas nativas y solapamientos antes de aplicar cambios de anclaje propios de TableLayoutPanel. No se confirmó expresamente el cierre sin solicitud de guardado; si reaparece, seguir el protocolo de diagnóstico previo. Ambos temas fueron confirmados por el usuario antes de esta corrección; el borde del token aparece completo en la prueba posterior. Push de 1.4.2b confirmado por el usuario.


Issue #41, fase 2.1: solo servicio y pruebas; no se modifican Designer ni resx. Mantener el protocolo de comprobación al incorporar el formulario en fase 2.2.
