# Issue #7 — Cancelación de operaciones Git (fases 1, 2 y 3)

## Funciones implementadas
- Botón «Cancelar» en `FrmAOgodot.Designer.cs`, visible únicamente durante comandos cancelables.
- Ejecutor Git sin shell, con lectura paralela de salida y error, token de cancelación y cierre del árbol de procesos.
- **Actualizar**, **Comprobar**, **Commit + Push**, **Cambiar rama**, **Ver commits nuevos**, **Ver commits recientes** y **Descartar cambios** son operaciones asíncronas cancelables.
- Se impide ejecutar dos operaciones compatibles simultáneamente.
- Al cancelar un push **no** se elimina el commit local creado. Si el proceso Git se cancela tras enviar objetos, su resultado remoto puede ser incierto.
- Al cancelar `git add`, pueden quedar cambios preparados; al cancelar `git checkout`, verificar la rama actual.

## Pruebas en Visual Studio
1. Recompilar y ejecutar `dotnet test AOUpdate.sln -c Debug` (31 pruebas anteriores).
2. Abrir `FrmAOgodot.cs [Diseño]` y comprobar el botón Cancelar editable.
3. Probar «Actualizar» y «Comprobar» con un repositorio de pruebas; comprobar botón y mensaje de cancelación.
4. Probar «Commit + Push» **en un repositorio de pruebas con remoto local o remoto de pruebas**. El diálogo muestra los archivos que se incluirán con `git add .`; si aparece uno no deseado, pulsa Cancelar. Verificar el botón de cancelación durante `add`, `commit` y `push`.
5. Cancelar durante un push lento. Comprobar `git log -1`, `git status` y `git status -sb`; no repetir automáticamente sin comprobar si llegó al remoto.
6. Probar «Cambiar rama» y cancelar con Git ocupado; comprobar `git branch --show-current` y `git status`.
7. Comprobar los colores de Cancelar en modo claro y oscuro.

## Pendiente
- La creación de repositorios en GitHub sigue siendo síncrona y NO admite cancelación en esta fase. Queda pendiente.
- Los diálogos de commit y selección de rama se han trasladado a `FrmMensajeCommit.Designer.cs` y `FrmSelectorRama.Designer.cs`; comprobar que Visual Studio los abre en modo Diseño.
- Compilar y ejecutar las pruebas en Visual Studio 2022 sobre Windows. No disponible el SDK en este entorno.

## Selector de ramas (mejora)
- «Cambiar rama» ofrece las ramas locales, `RamaPorDefecto` y `main`/`aolibre`, con entrada libre.
- Si no existe una rama local, pide confirmación y ejecuta `git checkout -b <rama>` desde la rama actual.
- El nombre se valida con `git check-ref-format --branch`. No modifica `RamaPorDefecto` automáticamente.
- Probar selección existente, creación de una nueva, nombre inválido y cancelación.

## Fase 3 — consultas y descarte cancelable
- Ver commits nuevos usa `fetch --prune`, `branch --show-current` y `log HEAD..origin/rama` con token cancelable, comprobando `ExitCode` (Git puede escribir avisos en stderr incluso cuando funciona).
- Ver commits recientes usa `git log --oneline -10` cancelable.
- Descartar consulta primero `git status --short` y `git clean -nd`, presenta los archivos afectados y **solo después de confirmar** ejecuta `git restore .` y `git clean -fd` con cancelación.
- Si la vista previa supera 3.000 caracteres, la operación se cancela sin descartar: revisar en terminal para evitar una confirmación truncada.
- La cancelación del descarte **no lo revierte**; si empezó, puede haber archivos parcialmente restaurados o eliminados. Probar únicamente con un repositorio desechable.

### Verificaciones adicionales
1. En un repositorio de pruebas con remoto local, hacer commits en el remoto y pulsar Git → Ver commits nuevos; verificar que aparecen.
2. Pulsar Ver commits recientes; verificar hasta 10 commits y que el botón Cancelar aparece mientras trabaja.
3. Crear un archivo versionado modificado y otro no versionado en un repositorio de pruebas; pulsar Descartar. Confirmar que se muestra una lista en el aviso y pulsar **No**: comprobar que siguen intactos.
4. Repetir y pulsar **Sí**, únicamente en ese repositorio de pruebas; comprobar que quedan descartados y que Git no bloquea la interfaz.
5. Ejecutar `dotnet test AOUpdate.sln -c Debug`: se mantienen las **31 pruebas previas**, sin pruebas nuevas en esta fase.

## Fase 4 — creación GitHub cancelable
- `Crear repo en GitHub` solicita la carpeta y los datos en un formulario `FrmCrearRepoGitHub.Designer.cs` editable.
- Validación del nombre de repositorio y del PAT; llamada HTTP cancelable a `user/repos`.
- Se utiliza la URL `clone_url` devuelta por GitHub; no hay propietario fijo.
- `init`, `add`, `commit`, `branch`, `remote add` y `push` utilizan `GitProcessRunner.RunAsync`.
- Si ya existe `origin`, no se sobrescribe: se detiene antes de llamar a GitHub.
- La cancelación no revierte la creación remota ni los cambios locales: se informa al usuario.

### Pruebas manuales imprescindibles
1. Comprobar que `FrmCrearRepoGitHub.cs [Diseño]` abre sin errores.
2. Usar únicamente una carpeta de pruebas desechable y, si se publica, un repositorio de pruebas.
3. Verificar que el propietario del repositorio sea la cuenta real autenticada con el PAT (no un usuario fijo).
4. Cancelar durante una operación lenta y comprobar que la ventana sigue respondiendo.
5. Si se cancela después del POST, comprobar en GitHub si existe el repo antes de reintentar (HTTP puede finalizar en el servidor aunque el cliente cancele).
6. Probar con remoto `origin` existente: no debe modificarlo ni crear un repositorio remoto nuevo.
7. Ejecutar las 31 pruebas previas; no se añaden pruebas unitarias en esta fase.

**No probado en Windows ni contra GitHub por este entorno.**

## Comprobación del aviso de cancelación
- Cancela mientras GitHub procesa la creación: si no hay respuesta confirmada, el panel debe indicar estado desconocido.
- Cancela una vez confirmado el repositorio remoto: deben mostrarse la URL y el aviso de publicación no confirmada.
- Nunca se elimina el repositorio remoto automáticamente. Verifica manualmente si el push llegó a completarse.
- El texto de los avisos se reparte entre varias líneas del panel de actividad.
