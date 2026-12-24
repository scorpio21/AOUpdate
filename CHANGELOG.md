## v1.0.23 - 2026-12-24

### Subir cambios: los archivos nuevos salen desmarcados
- En «Subir cambios», los archivos que Git todavía no sigue (`??`) aparecen ahora sin marcar; los modificados, eliminados, renombrados y ya preparados siguen marcados. Así no se publica por descuido un archivo local recién creado.
- Para incluir un archivo nuevo hay que marcarlo.

## v1.0.22 - 2026-12-21

### Repositorio público: el actualizador no necesita token (Issue #52)
- `scorpio21/AOUpdate` pasa a ser público y se añade `LICENSE` (MIT). El aviso y la descarga de actualizaciones ya no dependen de ninguna credencial: si el token habitual caduca o se revoca, AOUpdate sigue avisando de las versiones nuevas.
- Comprobado el 21-12-2026 con el código real del actualizador (`GitHubReleaseClient`), sin token y con un token inválido (reintenta sin credencial y marca el aviso): devuelve la v1.0.21 y descarga el instalador de forma anónima; su SHA-256 coincide con el publicado por GitHub. Sin comprobar la interfaz completa en un equipo sin token guardado. Sin credencial, GitHub limita a 60 consultas por hora por IP.
- Dos mensajes de error dejan de hablar de «repositorio privado»: el 404 del instalador («La Release puede haberse retirado; comprueba la página de Releases») y el 404 de la consulta de la última Release («No hay Releases publicadas en scorpio21/AOUpdate»).
- Manual (texto y CHM recompilado): la sección «Actualizaciones en repositorios privados» pasa a «Actualizaciones y token», y la frase de «Buscar actualizaciones» deja de exigir token.

### Repositorio público: archivos de trabajo locales fuera de GitHub
- Se dejan de publicar (siguen en la carpeta local y pasan a `.gitignore`): `.claude/` (hooks que ejecutan comandos del entorno del autor), `CLAUDE.md`, `MEMORIA_AOUpdate_Disenador_WinForms.md`, `docs/historico/` (notas de pruebas manuales antiguas), `Guia_Compilacion_Instalador.txt` (obsoleta) y los diagnósticos puntuales del diseñador (`scripts/DiagnosticoDisenador.ps1` y `scripts/DiagnosticoDisenadorJira.ps1`; `scripts/CompilarManualChm.ps1` se mantiene). También se ignoran `AGENTS.md`, `Claude outputs/` y `graphify-out/` para que no se suban por error.
- El historial anterior no se reescribe: esos archivos siguen en commits antiguos, sin secretos. La publicación de versiones no cambia (workflow `build-and-release`).
- Las capturas de la ventana principal del README (`img/principal.png`) y del manual (`docs/ManualCHM/img/principal.png`, que además viaja dentro del CHM instalado) se rehacen con una copia aislada de la app que solo conoce el repositorio `AOUpdate`: ya no se ven los nombres de otros repositorios.

## v1.0.21 - 2026-12-21

### Solicitudes de revisión: carga de repositorios en tema oscuro (Issue #59)
- En tema oscuro, «Cargar repositorios» fallaba con «Value does not fall within the expected range»: el pintor de la flecha del desplegable (Issue #49) se enganchaba al `ComboBox` editable mientras creaba su ventana y rompía el autocompletado (`IAutoComplete2.Init`) al rellenar la lista. Ahora ese enganche se hace un instante después de crearse la ventana; la flecha del Issue #49 se conserva.
- Comprobado con el formulario real instanciado en un arnés: antes fallaba el `AddRange` en oscuro, ahora funciona, y el enganche sigue activo. No hay prueba automática: el proyecto de pruebas no carga WinForms y una prueba de texto sobre el código iría contra el Issue #55.

### Git sin bloquear la ventana al subir cambios y al crear un repo
- «Commit + Push» consultaba `git status` y el remoto `origin` con una llamada que bloqueaba la ventana y quedaba fuera del control de errores: si Git tardaba la ventana se congelaba, y si Git no estaba en el PATH la aplicación se cerraba. Ahora usa `GitProcessRunner.RunAsync` y un fallo se muestra como «No se pudo consultar el repositorio: …».
- «Crear repo en GitHub» comprueba Git con `GitProcessRunner.RunAsync`; se elimina `EjecutarCmd`, que solo usaba esa comprobación.
- Como la ventana sigue activa mientras Git responde, un segundo clic no abre otro diálogo, y si en ese intervalo se cierra la ventana, empieza otra operación o se cambia de repositorio, la subida no continúa.
- Sin cambios en mensajes, confirmaciones ni operaciones Git. Las consultas del remoto al abrir Releases, Etiquetas, Issues, Actions y Solicitudes de revisión siguen igual (lectura local y rápida).

### Ayudas del menú principal con el estilo nuevo (Issue #58)
- Las 38 opciones de los menús y «Cambiar tema» muestran la misma ayuda que los botones, con título, icono y texto. Antes solo dos tenían ayuda, con el aspecto nativo de Windows. Se quitan los `ToolTipText` nativos del diseñador.
- La ayuda de menús admite ya varias opciones en el mismo desplegable (antes solo una por menú); los textos están en `Core/AyudasMenu.cs`.
- «GitHub — Etiquetas», «Manual» y «Acerca de» se quedaban sin icono: sus claves no las carga el gestor de iconos. Ahora usan iconos del catálogo, y una prueba comprueba que todas las claves del menú se pueden cargar.
- Dos pruebas nuevas (1585 en total, cero advertencias en Debug y Release). Comprobado en la app: icono de Etiquetas, menú Ayuda y ayudas al pasar de una opción a otra en Herramientas y Git.

### Iconos actuales en los menús (Issue #57)
- Las 38 opciones de los menús Archivo, Git, Herramientas, Apariencia y Ayuda tienen icono del catálogo: las acciones usan el de su botón de la barra principal (Actualizar, Comprobar, Commit + Push, Cambiar rama…) y las que abren una ventana, el de esa ventana. Antes 15 llevaban círculos de color y 23 no tenían icono. Lo elegido en el Gestor de iconos sigue mandando y Restaurar vuelve a este icono.
- Dos pruebas nuevas (1583 en total, cero advertencias en Debug y Release): ninguna opción del menú sin icono y todos los iconos existen en los recursos. Comprobado en la app con los cinco menús.

### Iconos por defecto en todos los botones (Issue #56)
- En 31 ventanas los botones salían solo con texto (Complementos, Editor de temas, Analizador de código, Jira, Bitbucket, GitLab, Publicar proyecto, Stash, Resolver conflictos, parte de Configuración…). Ahora los 158 botones llevan icono por defecto, el mismo que ya sugería el Gestor de iconos para esa acción. Lo elegido en el gestor sigue mandando y Restaurar vuelve al predeterminado.
- Los botones de las ventanas con tema propio (24, entre ellas Complementos, Editor de temas, las de Jira, Stash y GitLab) eran cuadrados; ahora tienen la misma forma redondeada y el mismo borde que la barra principal. Las ventanas que ya la tenían conservan sus colores. Comprobado en la app con Complementos y Editor de temas.
- Se quitan los símbolos de texto que repetían el icono en los botones de Jira (↻, ✎, ✓, ⌕, −, ✕, ↺, +, ◀, ▶).
- Más anchos 13 botones para que quepan icono y texto; en el Editor de temas, «Buscar imagen...» y «Guardar tema».
- Tres pruebas nuevas (1581 en total, cero advertencias en Debug y Release): ningún botón secundario sin icono predeterminado del catálogo, el predeterminado coincide con la sugerencia y ningún texto de botón empieza o acaba en símbolo. Manual (texto y CHM), capítulo 8, actualizado.

### Publicar proyecto: desplegable «Plantilla» oscuro
- Visto en la app real: el desplegable «Plantilla» salía blanco en tema oscuro porque el control nativo ignora `BackColor`. Ahora usa el dibujo oscuro del tema (`AplicarComboOscuro`, el mismo de las ventanas Jira) solo en oscuro; en claro no cambia.
- De paso, un desplegable desactivado ya no se pinta con el resaltado azul de «seleccionado» (`DibujarCombo`): afecta a todos los desplegables con el dibujo oscuro, solo cuando están desactivados.
- Comprobado con el formulario real en un arnés, en oscuro y claro, con el desplegable desactivado (su estado inicial). Sin comprobar en la app real tras el cambio. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Comentarios de Jira: marco del grupo «Nuevo comentario» en tema oscuro
- El grupo «Nuevo comentario» se dibujaba con un marco gris claro, casi blanco, sobre el fondo azul: el `GroupBox` nativo pinta su borde con el tema del sistema e ignora `FlatStyle` y `ForeColor`. Nuevo `GroupBoxTema` (con marco coloreable, editable desde el diseñador): `JiraModernUI` le da el azul de borde de las ventanas Jira. Sin color asignado y en alto contraste se comporta como un `GroupBox` normal. Solo en la ventana de Comentarios de Jira: el grupo de `FrmIssueComentarios` (GitHub) no cambia.
- Comprobado con la ventana real de Comentarios en un arnés. Sin comprobar en la app real. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Analizador de código: desplegables con marco en tema claro
- Los desplegables «Mostrar» y «Gravedad» del Analizador, con `FlatStyle.Flat`, no dibujaban ningún marco en tema claro y se fundían con el fondo. `ComboBoxTemaAnalizador` pinta ahora un marco del color de sistema (`ControlDark`) en claro, además de la flecha que ya pintaba en oscuro. En oscuro y en alto contraste no cambia.
- Comprobado con el formulario real del Analizador en un arnés, en claro y oscuro. Sin comprobar en la app real, ni con el desplegable activo o desactivado. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Ventanas de Jira: barras de desplazamiento oscuras
- Los cuadros de texto multilínea y las listas de las ventanas Jira (Detalle: resumen y descripción; Comentarios: lista, detalle y nuevo comentario; Crear incidencia y Editar: descripción; Gestión: usuarios) mostraban barras de desplazamiento blancas sobre el fondo azul. `JiraModernUI` les aplica ahora el tema nativo oscuro (`AplicarNativos`). Los cuadros de una línea no cambian.
- Comprobado con las ventanas reales de Detalle, Comentarios, Crear y Editar en un arnés, con 40 líneas o elementos de ejemplo. Sin comprobar en la app real. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Ventanas de Jira: desplegables oscuros
- Los cinco desplegables de las ventanas Jira (Gestión: estado y prioridad; Crear incidencia: tipo; Adjuntos: ordenar; Incidencias: asignado) salían con el blanco nativo sobre el fondo azul. Ahora usan el dibujo oscuro del tema (`TemaControlesOscuro.AplicarComboOscuro`: elementos y flecha), aplicado desde `JiraModernUI` a todos los desplegables de las ventanas Jira. Las barras de desplazamiento claras de los cuadros de texto siguen pendientes (siguiente paso).
- Comprobado con las ventanas reales de Gestión, Crear, Adjuntos e Incidencias en un arnés (con elementos de ejemplo). Sin comprobar en la app real, ni la lista desplegada abierta. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Adjuntos de Jira: cabecera y rejilla de la lista en tema oscuro
- La lista de adjuntos mostraba la cabecera nativa blanca y la rejilla nativa blanca sobre el fondo azul de las ventanas Jira, que no tratan las listas. Ahora usa la cabecera, las celdas, la rejilla y las barras de desplazamiento del tema oscuro (`TemaControlesOscuro.AplicarListaOscura`, que reutiliza el dibujo ya existente). Solo en esta ventana: el estilo común de Jira y las demás listas no cambian.
- Comprobado con la ventana real y cinco filas de ejemplo en un arnés (fila seleccionada incluida). Sin comprobar en la app real ni con adjuntos reales de Jira. El desplegable «Ordenar» sigue claro (pendiente aparte). Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Editor de releases: «Quitar adjuntos» solo con adjuntos
- «Quitar adjuntos» aparecía activo aunque no hubiera ningún archivo seleccionado, y al pulsarlo no hacía nada. Ahora está desactivado sin adjuntos y se activa al elegirlos con «Adjuntos…»; se desactiva de nuevo al quitarlos y mientras la ventana está bloqueada (cargando referencias o creando la release).
- Comprobado con el formulario real en un arnés, en claro y oscuro: inicial, con adjuntos, bloqueado, desbloqueado y tras pulsar el botón. No se probó el selector de archivos real ni la ventana en la app real. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Desplegables editables de Krypton desactivados sin fondo blanco en tema oscuro
- Un `KryptonComboBox` editable (el de «Proyecto Cloud» de Bitbucket, y el resto de desplegables editables de Krypton) desactivado se veía blanco en tema oscuro aunque la paleta era oscura: su cuadro de edición nativo se pinta con el color de sistema. La nueva clase `FondoEditableKrypton` le da el color de la tarjeta y el del texto inactivo respondiendo a `WM_CTLCOLORSTATIC`/`WM_CTLCOLOREDIT` en el combo interno. Solo en oscuro; al volver a claro se desengancha.
- Comprobado con el formulario real de Bitbucket Repositorios en un arnés: desactivado y con texto, en oscuro, claro y oscuro otra vez; activado y en claro no cambian. En la app real se vio el estado activado (correcto), pero no el desactivado, porque la ventana carga el espacio de trabajo al abrirse. Sin prueba automática: el proyecto de pruebas no carga WinForms.

### Consola y Visor de código en tema oscuro sin marco blanco
- La consola de la ventana principal (y la flotante, que es el mismo cuadro) y el Visor de código también pasan por `AplicarBordeTexto`: la consola con borde fino y barras oscuras; el Visor, sin borde.
- Los `RichTextBox` (Visor de código, Diff, Stash, Manual, Editor de issues y de releases…) dibujan su propio marco 3D aunque el borde sea fino, y ningún tema nativo lo oscurece: solo `BorderStyle.None` lo quita. Por eso en oscuro los `RichTextBox` quedan sin borde (el fondo ya los separa de la ventana) y los `TextBox` multilínea con borde fino, como antes. Al volver a claro recuperan su borde original.
- En el Visor, el tema nativo desplazaba la vista inicial y la línea pedida quedaba fuera; ahora se vuelve a mostrar al abrir. Con el borde ninguno, los números de línea quedan alineados con el texto.
- Comprobado con el Visor real en claro y oscuro y con las ventanas anteriores en el arnés. Sin comprobar la ventana principal en la app real (solo el mismo código sobre el cuadro del Resolver de conflictos), ni Diff, Stash, Manual, Editor de issues/releases ni Actualización con su `RichTextBox`.

### Cuadros de texto en tema oscuro: sin marco blanco en las ventanas con tema nativo
- Los cuadros de texto de una línea (Bitbucket, Solicitudes de revisión, Analizador…) llevan ahora el tema nativo `DarkMode_CFD`: marco gris oscuro en lugar del blanco, sin cambiar de borde ni recrear el control, así que se conservan foco, selección y desplazamiento. En oscuro no se ve el subrayado azul de foco, solo la selección y el cursor.
- Los de varias líneas y los `RichTextBox` (Resolver conflictos, Publicar proyecto…) pasan a borde fino con barras oscuras, y al volver a claro recuperan su borde original. Al cambiar el borde se conservan selección, foco y desplazamiento, ahora también el horizontal (antes se perdía).
- Se aplica desde `TemaControlesOscuro.Aplicar`, en ambos sentidos. Quedan fuera la consola de la ventana principal y el Visor de código, que no pasan por `Aplicar`. Cada cuadro de varias líneas cambia 1 px de área útil.
- Comprobado con los formularios reales instanciados en un arnés (Resolver conflictos, Bitbucket Repositorios, Analizador, Publicar proyecto, Solicitudes de revisión), en claro y oscuro, incluido el cambio de tema de ida y vuelta. Sin comprobar en la app real ni en Plugins (sin cuadros de texto) ni en Bitbucket Pull Requests (el arnés no pudo crearlo).

### Publicar proyecto: bordes y barras de los cuadros de texto en tema oscuro
- Los cuatro cuadros de texto (carpeta, resultado, rama y .gitignore) se veían con un marco blanco y barras de desplazamiento claras en tema oscuro. `TemaControlesOscuro.AplicarBordeTexto` les pone borde fino y tema nativo (barras oscuras) solo a ellos (en los de una línea se prefirió después `DarkMode_CFD`, ver arriba); en claro conserva el borde original y el tema del sistema, y no cambia nada si nunca se aplicó el oscuro. Admite el cambio de tema en ambos sentidos conservando texto, selección, desplazamiento vertical y foco. Dimensiones, posiciones y anclajes no cambian, y el diseñador sigue editable.
- Por ahora solo en Publicar proyecto; el resto de cuadros de texto de la aplicación no cambia.

### Barra de título oscura en las ventanas con tema propio
- Publicar proyecto, Primer commit, Visor de código, Vista previa de corrección, Consola flotante y las ventanas de Jira mantenían la barra de título clara con el cuerpo oscuro. `TemaControlesOscuro.AplicarBarraTitulo` fija solo el atributo de barra de título (reutiliza la misma llamada DWM que ya usaba el tema nativo, sin tocar los controles interiores ni los desplegables). Las ventanas de Jira, con cuerpo azul marino en cualquier tema, la llevan siempre oscura; las demás siguen el tema de la aplicación.
- Comprobado leyendo el atributo de cada ventana en ambos temas y a la vista en la aplicación (Publicar proyecto en claro y oscuro, Consultar Jira). Sin prueba automática: exige instanciar formularios.

### Publicar proyecto: aviso legible en tema oscuro
- El texto de estado de la ventana (por ejemplo «1. Selecciona una carpeta.») salía en negro sobre el fondo oscuro. El tema se aplicaba después de fijar la carpeta, y el aviso ya había copiado el color por defecto. Ahora se aplica el tema primero. Comprobado en la ventana en ambos temas; no hay prueba automática porque exige instanciar el formulario.

### Botones desactivados legibles en las ventanas con tema propio (Issue #56)
- En las ventanas de Jira, un botón desactivado conservaba su color verde, azul o rojo con texto gris claro encima (por ejemplo «Gestionar» antes de consultar una incidencia) y apenas se leía. Ahora, mientras está desactivado, usa el mismo fondo neutro que el resto de botones desactivados, y recupera su color al activarse.
- Los colores y esa regla pasan a `Core/EstiloBotonOscuro.cs`; `JiraModernUI` los usa. Revisadas en la app las ventanas de GitLab y Stash (tema claro y oscuro) y las de Jira Consultar e Incidencias: icono y texto caben en todos los botones.
- Seis pruebas nuevas con sus variantes (1612 en total, cero advertencias en Debug y Release): fondo de cada tipo de botón activo y desactivado, y contraste mínimo de 4,5 del texto desactivado.

### Detalle de Jira: Resumen y Descripción dentro de la tarjeta (Issue #56)
- En la ventana de detalle de una incidencia, los cuadros de Resumen y Descripción medían 1400 px dentro de una tarjeta de unos 966: se salían por la derecha, su barra de desplazamiento quedaba fuera de la vista y el texto largo se partía más allá del borde. El diseñador no daba tamaño a la tarjeta, así que el anclaje a la derecha tomaba como referencia 200 px. Ahora la tarjeta lleva su tamaño y los cuadros su ancho real, con el mismo margen a ambos lados.
- Revisadas con una captura real de cada formulario (tema claro y oscuro, botones activos, desactivados y reactivados) las ventanas de Jira Gestión, Detalle, Editar, Crear, Comentarios, Adjuntos y Confirmación, y Bitbucket (configuración, repositorios), Resolver conflictos, Publicar proyecto, Analizador de código, Complementos y Editor de temas. No se encontraron más defectos de botones.
- Tres pruebas nuevas (1615 en total, cero advertencias en Debug y Release): ningún control anclado a la derecha de los 52 diseñadores puede ser más ancho que su contenedor (Panel o GroupBox) al anclarse, con dos casos de comprobación de la propia regla.

### Iconos de los botones: orden de prioridad probado (Issue #56)
- La regla «lo elegido en el Gestor de iconos manda y el predeterminado es el respaldo» estaba solo dentro del código de la ventana y sin pruebas. Pasa a `BotonSecundario.IconosCandidatos` (en `Core/DestinosIconosSecundarios.cs`) y `IconosBotonesSecundarios.Aplicar` la usa; el comportamiento no cambia.
- Cinco pruebas nuevas (1620 en total, cero advertencias en Debug y Release): sin preferencias solo se prueba el predeterminado en los 311 botones, lo elegido va primero y el predeterminado queda de respaldo, elegir el predeterminado no lo duplica, la preferencia de un botón no afecta a otro con el mismo nombre, y tras «Restaurar» (guardar y cargar) vuelve el predeterminado.
- Comprobado en la aplicación con el Gestor de iconos: cambiar, guardar, reabrir, restaurar y restablecer todo.

### Pruebas de formularios: cuarta tanda (Issue #55)
- La lógica de «Git Tags» y «Etiquetas de GitHub» sale a `Core/` (`GitTagsAcciones`: estado de los botones según la operación, la selección y si el tag está publicado; `GitHubLabelsModificacion`: validación previa a editar o borrar una etiqueta) y se prueba directamente en lugar de buscar texto en el código de los formularios. `FrmTags` y `FrmGitHubLabels` usan `PoliticaColumnas.Relleno` para la última columna. Sin cambios visibles.
- Quedan pruebas que leen como texto el código de los formularios; se irán cambiando al tocar cada ventana.

### Pruebas de formularios: tercera tanda (Issue #55)
- Pasadas a la ayuda `Tests/Disenador.cs` las últimas pruebas que leían un `*.Designer.cs` como texto: el inventario de listados de detalles y tablas que necesitan ajuste de columnas, los menús de la ventana principal (Actions en Herramientas; Configuración, Tema y Ayuda alineados a la derecha y seguidos; Ayuda > Manual) el diálogo temático común (texto desplazable, resultados de los botones, escala y botones planos) y «Omitir esta versión» oculto por defecto en la ventana de actualización.
- Sin pruebas nuevas (1578 en total, cero advertencias en Debug y Release). Comprobado que cambiar el texto de Manual, el atajo de Configuración, el resultado de «No» o la vista de la lista de tags hace fallar las pruebas.
- Quedan pruebas que leen como texto el código de los formularios (no el diseñador); se irán cambiando al tocar cada ventana.

## v1.0.20 - 2026-12-18

### Generar mensaje con IA local (Ollama)

- El mensaje aparece a medida que el modelo lo escribe. Mientras tanto el cuadro indica «Generando con Ollama…» y no admite cambios. Cancelar, el límite de 3 minutos y el borrador sin IA siguen igual.
- Nuevas opciones en Configurar AOUpdate > IA local: **Formato del mensaje** («Título y viñetas» o «Solo título») e **Idioma** («Español» o «English»). Por defecto, título y viñetas en español, como hasta ahora.

### Tema oscuro e iconos

- El menú de la zona de actividad («Desacoplar Consola Git») sigue el tema claro u oscuro.
- Todos los desplegables muestran la misma flecha del tema, también los editables (por ejemplo, Tag y Destino en Crear release).
- Todos los botones de la ventana de actualización llevan icono por defecto («Descargar e instalar», «Ver en GitHub», «Omitir esta versión», «Cancelar» y «Más tarde»).

### Fiabilidad

- Validado con una instalación real en `C:\Program Files`: abrir AOUpdate como administrador no impide los arranques normales y la configuración se conserva.
- Pruebas automáticas de las ventanas más robustas: comprueban la estructura del diseñador en lugar de buscar texto en el código.

### Documentación

- README renovado, con capturas actuales de la ventana principal y de Configuración.
- Manual actualizado (capítulo 2): cómo se ve el mensaje en directo y cómo elegir formato e idioma, con la captura nueva de IA local.

## v1.0.19 - 2026-12-16

### Subir cambios: botón «Generar»

- Nuevo botón junto al mensaje del commit que propone un borrador a partir de los archivos marcados y de las líneas cambiadas (git diff): tipo (feat, fix, docs, test o chore), título y lista de archivos nuevos, modificados, renombrados y eliminados.
- Opcional, con IA local: en Configurar AOUpdate > IA local puedes activar Ollama para que redacte el mensaje con un modelo de tu propio equipo (recomendado `qwen2.5:7b`). El código no sale del PC. Mientras genera, el botón permite cancelar; si Ollama no responde, se usa el borrador sin IA.
- Si ya hay un mensaje escrito, pide confirmación antes de reemplazarlo.

### Proyectos nuevos sin Git

- Al elegir con Añadir (o Archivo > Elegir ruta del repo) una carpeta que todavía no tiene Git, AOUpdate ofrece abrir el asistente Publicar proyecto con esa carpeta. Al cerrarlo, la carpeta se añade a la lista si ya tiene Git.

### Lista de repositorios: «Ir a la carpeta»

- Clic derecho sobre un repositorio > «Ir a la carpeta» abre su carpeta en el Explorador sin cambiar el repositorio activo. Si la carpeta ya no existe, la opción aparece desactivada.

### Tema oscuro

- Los botones de la barra principal se leen bien mientras dura una operación Git (por ejemplo al subir un commit); antes su texto salía en negro.

### Publicación y manual

- Las descargas incluyen un solo ZIP portable (el segundo ZIP era idéntico).
- Manual (texto y CHM): «Proyecto nuevo sin Git» (capítulo 4), «Generar mensaje de commit» y «Generar con IA local (Ollama)» con capturas (capítulo 2), y el menú «Ir a la carpeta» (capítulo 1).
- 1541 pruebas correctas, cero errores y advertencias en Debug y Release.

## v1.0.18 - 2026-12-16

### Icono en la barra de tareas (Issue #45)

- Commit + Push, Cambiar rama, Configuración, Acerca de, Publicar proyecto y Crear repositorio en GitHub ya muestran su propio botón en la barra de tareas mientras la ventana principal está oculta. Antes AOUpdate se quedaba sin ningún botón y no se podía recuperar la ventana tras minimizar o cambiar de aplicación.
- Sin botones duplicados: los diálogos internos que se abren sobre una ventana visible no añaden otro.

### Aviso de actualización: «Omitir esta versión»

- Nuevo botón en el aviso automático al iniciar. Deja de avisar de esa versión en los siguientes arranques; si se publica una posterior, el aviso vuelve. «Más tarde» sigue avisando en el siguiente inicio.
- Ayuda > Buscar actualizaciones no tiene en cuenta la versión omitida: siempre muestra la última y permite instalarla.

### Configuración tras ejecutar como administrador

- Instalado en Program Files, abrir AOUpdate una vez como administrador ya no impide los arranques normales. Antes se creaba la configuración junto al ejecutable y después AOUpdate no se iniciaba («No se pudo preparar la configuración»).
- Quien ya tenía el problema recupera el arranque automáticamente: AOUpdate vuelve a la configuración de AppData y copia los archivos que falten, sin sobrescribir ninguno.
- El aviso «No se puede escribir junto al ejecutable…» solo se muestra la primera vez.

### Manual y calidad

- Manual (texto y CHM) actualizado: capítulo 9 (configuración) y capítulo 10 (aviso de actualización).
- 1496 pruebas correctas, cero errores y advertencias en Debug y Release. Validado en Windows.
## v1.0.17 - 2026-12-15

### Centro GitHub: creación de releases (Issue #37)

- Nuevo editor en Herramientas > GitHub — Releases y tags > Crear release: tag existente o nuevo, rama o SHA de destino, título, descripción Markdown con vista previa local y adjuntos. Puede crear un borrador, una versión preliminar o una estable.
- Usa el token habitual (permiso Contents: Write). Antes de escribir comprueba que no exista ya una release con ese tag; si existe, avisa con su ID, no envía nada a GitHub y deja el editor abierto para cambiar el tag.
- Crea primero un borrador, confirma cada adjunto con GitHub y solo entonces publica. No marca la release como latest. Si algo falla a mitad, no borra ni reintenta nada: indica el ID conocido para revisarlo en GitHub.
- Registro local de cada operación, sin secretos. Temas claro y oscuro (también mientras se crea la release), iconos personalizables, ToolTips y ayuda F1.

### Actualizador: token caducado o revocado

- Si GitHub rechaza el token habitual (HTTP 401), la búsqueda de actualizaciones y la descarga del instalador se repiten una vez sin credencial. Antes, el aviso automático al iniciar fallaba en silencio y la búsqueda manual mostraba un error técnico.
- Si la consulta sin credencial funciona, las notas de la versión van precedidas de un aviso para renovar el token en Configuración > Seguridad. Si no (por ejemplo, con un repositorio privado), se explica que el token ha sido rechazado y cómo renovarlo, en lugar de mostrar un 404 genérico.
- Sin cambios en la verificación SHA-256 ni en el cifrado DPAPI. HTTP 403 (permisos o límites) no activa el reintento.

### Manual y calidad

- Manual (texto y CHM) actualizado con la creación de releases (capítulo 6) y el aviso de token caducado (capítulo 10).
- 1480 pruebas correctas, cero errores y advertencias en Debug y Release. Validado en Windows, incluido el diseñador de Visual Studio.

## v1.0.16 - 2026-12-14

### Reapertura tras actualizar

- Corregida la exclusión de ejecución posterior en instalaciones silenciosas (`skipifsilent`). Una única entrada postinstall abre el ejecutable instalado con el usuario original, conserva la casilla de inicio manual y evita una segunda solicitud de reinicio por Restart Manager.
- No se cambia la descarga autenticada, SHA-256, DPAPI, los formularios ni la configuración. El inicio posterior depende de una instalación satisfactoria sin reinicio de Windows pendiente. Ejecutar AOUpdate sin elevación para conservar el contexto de usuario.
- Tres pruebas de regresión de configuración del instalador; objetivo 1464 pruebas. Pendiente validar Inno Setup, actualización real v1.0.15 a v1.0.16, una sola instancia, cancelación y configuración. Recompilar CHM antes de publicar.

## v1.0.15 - 2026-12-14

### Mantenimiento — fase 3

- Revisión estática de integración: los formularios no contienen llamadas directas a MessageBox.Show; permanecen dos avisos nativos en Program.cs antes de inicializar la configuración.
- Diálogo común: escala de diseñador explícita, botones planos temáticos y resultado no afirmativo al cerrar preguntas con X/Escape. Ayuda contextual asociada al capítulo 10.
- Publicación protegida: falla si falta Inno Setup, si el compilador devuelve error o si falta el instalador esperado; los tres artefactos de la versión son obligatorios.
- Fuentes HTML del manual sincronizadas a v1.0.15; script `scripts/CompilarManualChm.ps1` para recompilación aislada en Windows, con comprobación del resultado y cabecera ITSF antes de sustituir el CHM anterior.
- Tres pruebas de regresión adicionales; objetivo 1461 pruebas (pendiente de ejecución). Falta generar el CHM en Windows, validar diseñador, diálogos, pruebas y ejecución real de GitHub Actions. No se modifica la versión publicada.

### Mantenimiento — fase 2

- Diálogo común WinForms editable para 172 llamadas de 44 archivos; conserva resultados de aceptación, negativa y cancelación, y selecciona por defecto una opción no afirmativa. Texto largo desplazable, propietario explícito, tema heredado e iconos personalizables. Se mantienen los dos avisos de arranque anteriores a la configuración.
- Tres casos de regresión adicionales: objetivo acumulado 1458 pruebas, pendientes de ejecución.
- Pendiente validar compilación, ejecución, diseñador, GitHub Actions y recompilar CHM en Windows.

### Mantenimiento — fase 1

- Reutilización del diálogo temático existente para confirmar commit/push, revisión y caducidad de credencial y cambio de estado de Issue. El editor Markdown comparte el mismo ayudante. Propietario explícito, centrado y Cancelar predeterminado; controles del diseñador sin cambios.
- GitHub Actions: checkout v5, setup-dotnet v5 y action-gh-release v3 (Node.js 24); ejecución real pendiente.
- Inventario de llamadas restantes a MessageBox en `docs/AuditoriaDialogos.md`. Migración general, mensajes largos, pruebas Windows y recompilación CHM pendientes.
- Seis casos de regresión nuevos; objetivo 1455 pruebas, sin ejecutar todavía.

## v1.0.14 - 2026-12-14

### Issue #40 — Cierre funcional

- Validación final en Windows comunicada por el usuario el 14 de diciembre de 2026: 1449/1449 pruebas correctas (17 adicionales respecto a v1.0.13), cero errores y advertencias.
- Lista funcional final confirmada (8/8): diseñador sin asterisco, pegado Markdown con saltos de línea, confirmaciones en ambos temas, creación real, refresco y selección automáticos, edición y recuperación de cambios.
- Validación funcional completada. Pendientes: commit/push, publicación de v1.0.14, cierre administrativo de #40 y recompilación del manual CHM en Windows. Sin cambios de código en esta fase documental.

- Gestión directa desde Herramientas > GitHub — Gestión de Issues: abiertas/cerradas, filtro local, búsqueda por número, creación, edición, gestión y comentarios. Usa el token habitual; límite de cinco páginas API.
- Editor con barra Markdown de dos filas, ajuste de línea, iconos personalizables, ToolTips y vista previa local aproximada (sin HTML activo, navegación ni carga remota de imágenes).
- Confirmaciones temáticas con Cancelar predeterminado; actualización automática y selección de la incidencia creada mediante la respuesta del POST, incluso si la consulta posterior devuelve datos antiguos. Normalización LF/CRLF en el editor y envío LF a GitHub.
- Ajuste de columnas, registro de iconos y corrección de asterisco del diseñador conforme al precedente #34: anclaje horizontal de TextBox de una línea, alturas explícitas y registro de iconos fuera del constructor de diseño.
- Edición limitada a título y descripción, comprobación previa del contenido remoto (no atómica), conservación de cambios locales ante error y confirmación de descarte.


## v1.0.13 - 2026-12-12

### Issue #46 — Fase 2.6

- Release v1.0.13 publicada el 12 de diciembre de 2026; instalador, portable y singlefile con digest SHA-256 disponible en GitHub.
- Validación en Windows comunicada por el usuario: 1432/1432 pruebas correctas, cero errores y advertencias; actualización real v1.0.10 → v1.0.11 → v1.0.12 → v1.0.13 en instalación independiente.
- Aviso automático al iniciar, Más tarde (permite continuar y vuelve a avisar al reiniciar), uso sin Internet, descarga autenticada sin HTTP 404, verificación SHA-256, confirmaciones en modo claro y oscuro e instalación silenciosa confirmados.
- Conservación de ambas credenciales GitHub, repositorios, preferencias, temas e iconos personalizados y reinicio sin aviso de versión superior confirmados. Configuración centralizada Debug/Release y diseñador de Visual Studio validados en fases anteriores.
- Validación funcional completada; cierre administrativo de Issue #46 pendiente de commit/push y cierre en GitHub. Sin cambios de código ni de versión en esta fase documental.
- Seguimiento no bloqueante: revisar centrado del diálogo de descarga y recompilar/validar el manual CHM en Windows. Las notas de la release publicada conservan el texto previo a la validación; no se modifica la release en esta fase.

## v1.0.12 - 2026-12-11

### Issue #46 — Fase 2.5.1

- Base v1.0.11 publicada: actualización real desde v1.0.10 validada por el usuario, sin HTTP 404, con SHA-256 correcto y conservación de repositorios, tema y ambas credenciales GitHub. 1425 pruebas correctas, cero errores y advertencias en la base.
- Aviso de nueva versión al iniciar, consulta asíncrona única, aplazamiento mientras Git u otro diálogo están activos, opción en configuración avanzada (Registro y avisos) activada por defecto. Se conserva la búsqueda manual.
- Confirmaciones de descarga e instalación con tema claro/oscuro y Cancelar predeterminado; se conserva la descarga autenticada y la comprobación SHA-256.
- Siete pruebas nuevas: cuatro de regresión por inspección de fuentes y tres de configuración (compatibilidad, persistencia y copia de edición).
- Validación Windows (11 de diciembre de 2026): 1432/1432 pruebas correctas, cero errores y advertencias; opción de búsqueda al iniciar revisada en modo claro y oscuro, activación/desactivación y persistencia al reiniciar confirmadas. Búsqueda manual operativa aun con la opción automática desactivada; informa de que no hay una versión superior.
- Pendiente: comprobar diseñador de Visual Studio, aviso automático ante una versión superior, Más tarde, ausencia de red, confirmaciones temáticas de descarga e instalación y actualización real v1.0.11 → v1.0.12 con conservación de preferencias y credenciales. Issue #46 abierta.

## v1.0.11 - 2026-12-11

- Configuración compartida entre Debug y Release, con migración de datos y conservación de credenciales DPAPI y modo portable.
- Validación en Windows: 1425/1425 pruebas correctas; compilaciones Debug y Release sin errores ni advertencias; consultas de GitHub con ambas credenciales operativas.
- Instalación independiente v1.0.10 comprobada con credenciales operativas y copia de seguridad realizada.
- Publicación v1.0.11 y actualización real desde v1.0.10 validadas: sin HTTP 404, SHA-256 correcto, preferencias y ambas credenciales GitHub conservadas. Issue #46 sigue abierta para las mejoras de aviso al inicio y confirmaciones temáticas.

### Issue #46 — Fase 2.4.2.2: corrección CS8603

- Validación Windows de la fase 2.4.2.1: compilación principal sin advertencias, 1425/1425 pruebas correctas y una advertencia CS8603 en el proyecto de pruebas. Se habilitan localmente las anotaciones nullable en `Core/RutasConfiguracion.cs` y se declara explícitamente el retorno nullable de `RaizDesarrollo`. No se modifica la lógica, DPAPI ni la configuración portable. Pendiente repetir build y test en Windows y validar Debug/Release y actualización real. Issue #46 abierta.

### Issue #46 — Fase 2.4.2.1: corrección CS8632

- Validación Windows aportada: 1425/1425 pruebas correctas, cero errores y dos advertencias CS8632. Se eliminan las dos anotaciones de referencia nullable fuera del contexto habilitado, sin modificar la lógica ni los valores null. Pendiente repetir compilación y pruebas.

### Issue #46 — Fase 2.4.2 (10 de diciembre de 2026): configuración centralizada en desarrollo

- Base aportada: v1.0.10 publicada y 1421 pruebas correctas (según validación del usuario). En esta fase se prepara el código de v1.0.11 y el instalador.
- `Core/RutasConfiguracion.cs`: las salidas directas `bin/Debug/net10.0-windows` y `bin/Release/net10.0-windows` del proyecto comparten ahora `<raíz del proyecto>/Configuracion`. Primera ejecución: copia sin sobrescribir los datos existentes del modo actual y después los del otro; se marca la migración para no recuperar credenciales eliminadas posteriormente.
- DPAPI `CurrentUser` permanece intacto: los ficheros cifrados se copian byte a byte; requieren el mismo usuario de Windows. Los ejecutables publicados fuera del árbol de compilación siguen utilizando `<carpeta del ejecutable>/Configuracion`, con respaldo previo en AppData cuando no sea escribible. El instalador sigue excluyendo `Configuracion`.
- Pruebas nuevas: detección Debug/Release, aislamiento de publicación, prioridad del destino y conservación de bytes de credenciales. Pendiente ejecutar `dotnet build` y `dotnet test` en Windows y probar Debug/Release bajo la misma cuenta.
- **No cerrar Issue #46**: pendientes instalación real v1.0.10 en otra ruta, actualización a v1.0.11, comprobación de configuración, credenciales y funcionamiento real, y validación visual. No publicar release ni modificar tokens desde este ZIP.

## v1.0.10 - 2026-12-10

## Issue #46 — Fase 2.4.1 (10 de diciembre de 2026): descarga autenticada

- Base validada por el usuario: 1412 pruebas correctas; Issue #41 cerrada. La Release v1.0.10 privada contiene instalador y digest SHA-256 en la API.
- Descarga por identificador del asset en la API de GitHub con el token habitual, Accept application/octet-stream y sin Authorization predeterminada; HttpClientHandler elimina la cabecera de autorización al redirigir. Se mantiene la comprobación SHA-256 antes de ejecutar el instalador.
- Diagnósticos HTTP 401/403/404, rechazo de respuestas JSON/HTML, límite de tiempo para la descarga y cierre del archivo antes de lanzar el instalador. Nueve casos adicionales; 1421 pruebas previstas, pendientes de ejecución.
- Pendiente: validación real en Windows, prueba de instalación en otra ruta, conservación de configuración, revisión visual del actualizador y recompilación del CHM desde sus fuentes. La v1.0.9 publicada necesita actualización manual inicial; no se modifica ninguna Release ni token.


## Issue #41 — Fase 2.3.6 (10 de diciembre de 2026): integración del manual CHM

- CHM de fase 2.3.5.3 aportado por el usuario, con título, icono, menú y buscador comprobados en Windows. Compilación CHM anterior sin errores ni advertencias.
- Ayuda → Manual y F1 contextual por formulario mediante API nativa de Windows, sin PowerShell; el manual de texto se conserva como respaldo si falta el CHM o no se abre.
- Recursos CHM, ICO y BMP incluidos en build/publish (externos al ejecutable single-file); Inno Setup instala la tira BMP externa con nombre versionado en Windows. La edición portable no escribe en el sistema y puede mostrar iconos genéricos si falta la tira externa.
- Fuentes editables en `docs/ManualCHM`; se añaden tres pruebas de rutas y cabeceras. Base anterior validada: 1409 pruebas; total previsto 1412. Pendiente compilar y validar F1, título, icono, respaldo, publicación portable e instalador en Windows. Issue #41 permanece abierta.

## Issue #41 — Fase 2.3.4 (9 de diciembre de 2026): documentación

- Base: fase 2.3.3.6 compilada en Windows con 1409/1409 pruebas correctas, cero errores y advertencias. Capturas del gestor confirman el nuevo diseño en claro y oscuro, ayudas y ventana principal oculta; no acreditan por sí solas guardado, restauración del principal, DPI o alto contraste.
- Manual integrado actualizado a v1.0.10 en desarrollo: etiquetas, recarga de inventario, SHA, subida pendiente, revisión de GitHub, Actions, auditoría, columnas, indicador de análisis y nuevo flujo Guardar y cerrar. Conserva las diez secciones y el recurso de texto sin conexión.
- README, revisión de columnas y memoria técnica actualizados; guía visual separada con capturas reales del gestor. Se conserva el historial anterior.
- Issue #41 sigue abierta: queda validar los demás listados y comportamientos pendientes del gestor, así como el manual recompilado. Issue #37: creación manual de releases acordada y documentada localmente, no implementada ni registrada remotamente en esta fase. Mantener las pruebas finales de instalación de versión anterior en otra ubicación y actualización a la última versión cuando terminen las issues.
- Solo documentación; sin cambios de código, pruebas, diseñador, credenciales ni repositorios remotos. Total esperado: 1409 pruebas; pendiente nueva ejecución en Windows.

## Issue #41 — Fase 2.3.3.6 (9 de diciembre de 2026)

- Base: fase 2.3.3.5 validada con 1407 pruebas correctas, cero errores y advertencias. El gestor tenía un catálogo pequeño, acciones dispersas y el principal quedaba visible.
- Gestor: distribución adaptable en ejecución con ubicaciones, buscador y destinos, muestras compactas y catálogo ampliado. Acciones de catálogo neutras y guardado destacado; pie común de acciones y estado. Se mantienen los nueve destinos de iconos, ayudas y selección múltiple. Se conservan los controles y eventos del diseñador, la lógica de guardado y los diálogos existentes.
- Principal: se oculta durante el diálogo modal del gestor y se restaura en finally al salir, incluso al cancelar. No se cierra ni se recrea; las preferencias se aplican solo al resultado OK. Se solicita mostrar el gestor en la barra de tareas y centrarlo en pantalla; comprobar este comportamiento en Windows.
- Dos pruebas estáticas adicionales (1409 previstas); se actualiza la comprobación previa del layout para la nueva distribución. Pendientes compilación y ejecución Windows, comprobación visual en ambos temas, DPI, alto contraste, redimensionamiento, nombres largos, ayudas, importación/exportación, cierre con cambios pendientes y restauración del principal. No se han modificado Designer.cs ni resx ni se han realizado operaciones remotas. Mantener las pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.5 (9 de diciembre de 2026)

- Base: fase 2.3.3.4, validada con 1397 pruebas correctas, cero errores y advertencias; botones principales confirmados en oscuro. Gestor de iconos mostraba botones rectangulares sin iconos y textos recortados en la barra del catálogo.
- Gestor: nueve acciones con recursos predeterminados existentes y personalizables, ayudas profesionales, forma compartida y paleta propia conservada. Las dos muestras también reutilizan la forma, sin sustituir sus imágenes dinámicas. Se reorganizan Importar, Exportar, Todos y Ninguno en dos filas en ejecución tras el escalado; el catálogo conserva su vista Tile. No se modifica la lógica de importación, exportación, asignación ni guardado. Los diálogos nativos existentes se mantienen.
- Diez casos adicionales (1407 previstos): nueve asociaciones de iconos y una comprobación estática de integración. Pendientes compilación y suite Windows, validación visual en ambos temas, DPI, alto contraste, ayudas, previsualización, importación/exportación y restauración. Sin cambios en Designer.cs, resx ni repositorios remotos. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.4 (9 de diciembre de 2026)

- Base: fase 2.3.3.3, validada en Windows con 1393 pruebas correctas, cero errores y advertencias; la captura confirma el analizador en oscuro. El formulario principal conserva botones rectangulares.
- Principal: los seis botones de acciones y los dos de repositorios reutilizan la forma, borde y estados del estilo compartido, junto con Cancelar operación cuando sea visible. La paleta existente y los acentos personalizados se aplican antes del estilo; no se cambia la disposición ni las acciones Git. El estilo se aplica al arrancar y al cambiar de tema; alto contraste conserva el borde rectangular.
- Se completan los tres iconos predeterminados y ayudas de Añadir, Quitar y Cancelar operación con recursos existentes y se actualiza la ayuda de Commit + Push para describir la subida pendiente. La ayuda cambia de tema también mediante el menú rápido. Sin cambios en Designer.cs, resx ni credenciales.
- Cuatro casos adicionales (1397 previstos): tres asociaciones de iconos/ayudas y una comprobación estática de integración. Pendientes compilación, ejecución en Windows y validación visual de ambos temas, cambio rápido, acento personalizado, estados deshabilitados, cancelación, cambio de repositorio, ayudas, DPI y diseñador. No se han ejecutado operaciones Git ni HTTP remotas. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.3 (9 de diciembre de 2026)

- Base: fase 2.3.3.2, validada en Windows con 1390 pruebas correctas, cero errores y advertencias; Auditoría muestra Diagnóstico y rejilla en oscuro. El analizador mostraba separadores discontinuos, botones antiguos y progreso blanco.
- Analizador: se eliminan pintores locales redundantes de cabecera, celdas, combos y botones; se reutilizan TemaConfiguracion, TemaControlesOscuro, rejilla e iconos existentes, con ayudas de las acciones y conservación del ajuste común tras cargar los hallazgos. No se modifica la lógica de análisis, filtrado ni correcciones.
- En ejecución y únicamente al abrir en oscuro sin alto contraste se oculta la barra nativa y se inserta en su posición un indicador indeterminado temático con doble búfer y temporizador de WinForms; se detiene al terminar/cancelar, ocultar o destruir el control y se libera al disponer. Claro y alto contraste conservan la barra nativa. No representa un porcentaje real. No se cambia el diseñador ni los recursos.
- Tres comprobaciones estáticas nuevas (1393 previstas); pendientes compilación y ejecución en Windows y validación visual de ambos temas, análisis activo, cancelación, cierre, alto contraste, ayudas, selección y ajuste manual. No se han ejecutado análisis ni operaciones remotas aquí. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.2 (9 de diciembre de 2026)

- Base: fase 2.3.3.1, validada en Windows con 1387 pruebas correctas, cero errores y advertencias; Actions muestra ID, workflow, estado y fechas completos. Auditoría mostraba una ruta de repositorio demasiado ancha y ocultaba Diagnóstico; cabeceras y desplegables claros en tema oscuro.
- Auditoría: límite automático de Repositorio de 280 unidades lógicas (96 DPI), sin limitar el ajuste manual. Diagnóstico recibe el espacio sobrante; si no cabe se conserva el desplazamiento horizontal. La rutina compartida conserva por defecto sus límites anteriores en los demás formularios. Rutas completas accesibles mediante ayudas de celdas recortadas; no se alteran registros ni exportación CSV.
- Se reutilizan TemaConfiguracion, TemaControlesOscuro y su rejilla; botones con iconos existentes y ayudas. Se conservan los DateTimePicker nativos: sus colores pueden depender de Windows, incluso con colores de calendario configurados. Sin cambios en Designer.cs, resx ni credenciales.
- Tres pruebas adicionales (1390 previstas): límite optativo, espacio de Diagnóstico y conexiones del formulario. Pendientes compilación y suite en Windows, comprobar los 608 registros, ambos temas, fechas, rutas largas, redimensionamiento manual, filtros, exportación y diseñador. No cerrar la issue hasta terminar la validación. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3.1 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.3_ColumnasGlobales.zip`, validada en Windows con 1377 pruebas correctas, cero errores y advertencias. El usuario detecta ID, workflow, estado y fechas recortados en Actions pese a la rejilla y ayudas correctas.
- La rutina ya medía tras EndUpdate, pero clasificaba cualquier ColumnWidthChanged externo como ajuste manual, incluidas notificaciones nativas de inicialización. Se elimina esa clasificación indiscriminada: los ListView registran únicamente fin de arrastre y doble clic del separador de su propia cabecera, mediante WM_NOTIFY y estructura NMHDR compatible con x86/x64. Se mide al quedar visible y tras crear/recrear el handle; las anchuras programáticas no se bloquean como manuales. Jira registra cambios durante el gesto de ratón en cabecera. Releases y Tags remotos reutiliza la detección para su columna final; Etiquetas y Git Tags mantienen sus rutinas específicas.
- Se conserva el margen, el límite de textos excepcionales, el desplazamiento horizontal y el ajuste manual. No se modifican Designer.cs, resx, credenciales, operaciones Git ni HTTP. Diez casos adicionales (1387 previstos), incluidos ocho códigos de notificación, un caso de anchuras y una comprobación estática. Sin SDK .NET/WinForms disponible aquí: pendientes compilación, ejecución y confirmación de la causa mediante prueba visual Windows; comprobar Actions, arrastre/doble clic, cambio de tema, filtros, paginación, redimensionamiento y otros listados. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.3 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.2_ColumnasEtiquetas.zip` (1366/1366 pruebas, cero errores y advertencias); validación de etiquetas en ambos temas y desaparición del ToolTip confirmadas. GitHub Actions: consulta de `scorpio21/pruebas` con 1 workflow y 5 ejecuciones y de `scorpio21/HobitPc` con 0 workflows y 0 ejecuciones confirmadas.
- Revisión completa de listados WinForms con columnas: 19 formularios, 20 ListView en modo Details y 1 DataGridView. Se incorporan medidas por encabezado y contenido en 18 listados de 16 formularios; ajuste del espacio libre en la columna más útil, scroll si no cabe, anchuras manuales durante la sesión, ayudas para celdas recortadas y adaptación a fuente, DPI y tamaño. Se evita medir todo el listado de actividad por cada línea nueva. Se mantienen los ajustes específicos de Etiquetas y Git Tags y se adapta la última columna de Releases/Tags remotos al redimensionar. No se convierte la galería de iconos (View.Tile) en una tabla.
- GitHub Actions: ambos listados utilizan la rejilla temática existente y se ajustan tras consultar, paginar o filtrar. Se conservan las protecciones de borrado y la distinción de contador 0 frente a desconocido (`?`); cuatro casos HTTP simulados prueban totales de workflows/ejecuciones vacíos (200) y denegados (403). No se necesitan credenciales nuevas ni consultas remotas reales. La tabla Jira conserva su estilo propio y la ayuda nativa de celdas.
- Once pruebas nuevas (1377 previstas): cuatro de política de anchuras, cuatro de HTTP simulado y tres comprobaciones estáticas de formularios. Copia de fuentes de prueba en compilación normal, sin enlazar el diseñador. Ver `docs/RevisionColumnas.md` para el inventario y protocolo de validación. Pendientes compilación, suite y validación visual/funcional en Windows, apertura del diseñador sin asterisco y prueba de redimensionamiento. No cerrar la Issue #41 hasta confirmar resultados; mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.2 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.1_IconosEtiquetas.zip`, validada en Windows con 1364 pruebas correctas, cero errores y advertencias. Edición y eliminación de etiquetas verificadas por el usuario; recarga de 13 a 12 etiquetas confirmada.
- Etiquetas: rejilla temática existente, anchuras por contenido y encabezado incluyendo muestra de color, descripción ocupa el espacio restante con scroll horizontal si no cabe. Ajuste tras consultar, crear, editar o eliminar y al redimensionar. Ayuda temática para celdas recortadas; el cálculo común incluye el espacio de imágenes en la primera columna.
- Dos comprobaciones estáticas nuevas (1366 previstas). Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas. Pendientes compilación y suite Windows, validación visual en ambos temas, DPI, scroll, ayudas y diseñador; comprobar distinción de ausencia de Actions y errores de permisos antes del cierre. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.3.1 (9 de diciembre de 2026)

- Fase 2.3: compilación correcta sin advertencias; 1362 de 1364 pruebas correctas. Faltaban cuatro sugerencias de iconos y cinco destinos de botones dinámicos en la comprobación de catálogo.
- Se completan las sugerencias con recursos existentes y se verifica cada botón dinámico contra la fuente real de FrmGitHubLabels, conservando la igualdad exacta del catálogo y todas las pruebas. Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas. Total previsto: 1364; pendiente ejecutar en Windows y validar edición y borrado de etiquetas.


## Issue #41 — Fase 2.3 (9 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.17_PushPendiente.zip`, validada en Windows con 1358 pruebas correctas, cero errores y advertencias. Push pendiente de Gasolina, SHA de tags y recarga automática de tags remotos confirmados por el usuario.
- Gestión de etiquetas: editar nombre, color y descripción mediante PATCH; eliminar mediante DELETE con confirmación temática y aviso de impacto sobre incidencias y PR. Se utiliza únicamente el PAT principal; se comprueba el inventario antes de escribir, se bloquean escrituras tras un resultado incierto y se recarga automáticamente después de la escritura. La comprobación previa no es atómica respecto a cambios remotos concurrentes. Cinco destinos de iconos nuevos, ayudas profesionales; controles creados exclusivamente en ejecución, sin tocar Designer.cs ni resx.
- Seis casos de prueba nuevos (1364 previstos). Pendientes compilación y ejecución en Windows, validación de ambos temas, edición, cancelación, borrado real de etiqueta temporal y distinción entre ausencia de Actions y errores de permisos. Sin operaciones remotas ni cambios en credenciales. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.17 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.4_SHA_Tags.zip`, validada en Windows con 1354 pruebas correctas, cero errores y advertencias. En Gasolina, rama main con seguimiento, un commit adelantado y árbol limpio, Commit + Push no ofrecía subirlo.
- La ruta sin cambios ahora consulta el upstream real y la divergencia local, ofrece subir los commits existentes sin crear otro commit, y reutiliza la confirmación temática con iconos y Cancelar por defecto. Se comprueba de nuevo el plan después de confirmar. Push explícito del SHA a la rama remota de seguimiento, sin force, sin tags adicionales ni submódulos; conserva auditoría y no modifica upstream existente. Si está atrasada/divergente, no ofrece la subida; si no hay seguimiento válido, informa, manteniendo el flujo anterior de publicación inicial en origin. El conteo usa referencias locales y Git rechazará un remoto no fast-forward.
- Cuatro pruebas de integración nuevas (1358 previstas). Comprobados los comandos Git de consulta y push explícito en un remoto local temporal; compilación y suite .NET/WinForms pendientes de Windows. Sin cambios en Designer.cs, resx ni credenciales. Pendientes validación de Gasolina y prueba de recarga remota del tag temporal; conservar pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.4 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.3_GitTags.zip`, validada en Windows con 1350 pruebas correctas, cero errores y advertencias. El usuario confirma los iconos y observa SHA vacíos y espacio sobrante a la derecha del listado de Git Tags.
- `FrmTags`: consulta local mediante `git for-each-ref` con tipo y SHA del objeto directo y del destino de tags anotados; resuelve tags anidados mediante `rev-parse --verify refs/tags/<nombre>^{commit}`. No presenta el SHA de un objeto tag/blob/tree como si fuera un commit. Conserva el estado de publicación y las operaciones Git existentes. El guion se reserva para referencias sin commit resoluble.
- Las tres columnas se conservan: Tag y Publicado en origin ajustadas al contenido; Commit ocupa el espacio restante y mantiene ancho suficiente para el SHA, con desplazamiento horizontal cuando no cabe. Ajuste en ejecución al redimensionar, ayudas de celdas existentes y rejilla temática intacta. Sin cambios en Designer.cs ni resx.
- Cuatro pruebas nuevas (1354 previstas): tres de análisis de referencias y una comprobación estática del formulario. Comprobada la salida de Git con tags ligeros y anotados en repositorio temporal local; pendientes compilación y suite Windows, validación visual en ambos temas, DPI, scroll y diseñador. Pendiente comprobar recarga automática al borrar el tag remoto temporal. Sin cambios remotos ni de credenciales. Mantener pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.3 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.2_RecargaRejilla.zip`, validada en Windows con 1338 pruebas correctas, cero errores y advertencias. El usuario observa fondo blanco durante operaciones Git Tags, separadores discontinuos y diálogos nativos.
- Gestión de Git Tags: temas comunes, rejilla temática, anchuras por contenido y ayudas de celdas recortadas. El ListView permanece habilitado durante Git para evitar el fondo nativo de control deshabilitado; los botones de operación y sus manejadores bloquean nuevas acciones mientras existe una operación. Se conservan las confirmaciones y comandos Git originales.
- Siete botones existentes con icono predeterminado y dos destinos independientes para los diálogos temáticos de aviso y confirmación; Cancelar por defecto, texto ajustado y sin selección inicial. ToolTips profesionales. No se modifican Designer.cs ni resx.
- Doce casos nuevos de comprobación estática y catálogo (1350 pruebas previstas). Pendientes compilación y suite Windows, validación de ambos temas durante operaciones, confirmaciones, DPI, personalización y diseñador. Comprobar publicación del tag temporal antes de borrarlo desde mantenimiento remoto y verificar recarga automática. No se modifica ningún repositorio ni credencial. Mantener pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.2 (8 de diciembre de 2026)

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.2.16.1_RejillaToolTips.zip`, validada en Windows con 1335 pruebas correctas, cero errores y advertencias. El usuario confirma borrado independiente de prerelease y tag remoto, y detecta inventario vacío tras ambos borrados y rejilla excesivamente clara.
- Releases y Tags: recarga automática con la misma credencial y bloqueo de operación, sin reintentar escrituras. Si una página queda vacía se retrocede hasta una página válida. Cancelar conserva inventario; si la recarga falla, se identifican los datos como obsoletos y se deshabilitan nuevas eliminaciones y paginación hasta consultar. Se conserva el resultado y la auditoría del borrado.
- Rejilla oscura: se desactiva la rejilla nativa blanca únicamente en los listados que optan por el nuevo pintor; se utiliza gris RGB(65,75,88) tanto en celdas como en el área vacía. Tema claro y alto contraste conservan rejilla nativa. Sin cambios en Designer.cs, resx, credenciales o protección de releases/tags.
- Tres comprobaciones estáticas nuevas: 1338 pruebas previstas, pendientes de compilación y ejecución en Windows. Validar visualmente scroll, selección, DPI, recarga y fallo de red; mantener las pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16.1 (8 de diciembre de 2026)

- Base: ZIP adjunto `AOUpdate(20261208-130501).zip`, con fase 2.2.16 validada en Windows: 1332 pruebas correctas, cero errores y advertencias. El usuario confirma los diálogos temáticos y la conservación del inventario al cancelar; detecta discontinuidad de separadores y ayudas que permanecen al ocultar/cerrar ventanas.
- `AyudaEmergente`: oculta ayudas y detiene esperas propias al desactivar, ocultar o cerrar el formulario, deshabilitar/ocultar el control, pulsarlo o destruir su handle. Se valida visibilidad, estado y foco antes de mostrar; se desvinculan eventos y liberan temporizadores al disponer la ayuda. Se conserva el tiempo de lectura de 9000 ms, no es necesario acortarlo para cerrar una ayuda huérfana.
- Releases y Tags: se activa la rejilla nativa durante la ejecución; el pintado oscuro de listas con rejilla repone separadores verticales y horizontales en las celdas dibujadas. El tema claro conserva el dibujo nativo. No se altera la política de protección, paginación, anchuras, credenciales ni operaciones remotas. La rejilla no se activa indiscriminadamente en otros listados.
- Tres comprobaciones estáticas nuevas (1335 pruebas previstas). Fixtures de fuentes copiadas al compilar, sin enlazar recursos ni diseñadores en el IDE. Pendientes compilación y suite Windows, validación visual de rejilla/selección/scroll/DPI, ayudas al cerrar y cambiar de ventana, comprobación del diseñador y borrado de la prerelease de prueba y su tag. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.16 (8 de diciembre de 2026)

- Base exclusiva: `AOUpdate_v1.0.10_Issue41_Fase2.2.15_DialogosRevision.zip`, validada en Windows con 1327 pruebas, cero errores y advertencias. PR abierta y cerrada, comentario, Actions (tres ejecuciones antiguas eliminadas y cinco conservadas), y protección de releases/tags comprobadas por el usuario. La aceptación del borrado de logs no acredita su ausencia independiente.
- Releases y tags: anchuras automáticas por encabezado y contenido de cada página, redimensionamiento manual, desplazamiento horizontal cuando no caben todas las columnas y ayuda temática para celdas recortadas. El estado inferior dispone de ayuda anclada. El resto de listados queda para una fase independiente.
- Confirmaciones y resultados reutilizan la vista temática de mantenimiento con ajuste de texto, iconos personalizables existentes, ayudas y Cancelar por defecto. La confirmación se lleva al hilo UI; al cancelar se conserva inventario, página y selección. Tras una operación no cancelada se exige actualizar el inventario antes de repetir. No se altera Designer.cs ni resx.
- Se mantiene el criterio original: release latest de GitHub, estable más reciente por fecha de publicación e inmutables protegidas; tags asociados a cualquier release protegidos. Los mensajes distinguen latest y fecha. No se añade orden semántico de versiones ni se debilita ninguna protección; la comprobación completa se repite antes de DELETE.
- Cinco casos nuevos (1332 pruebas previstas): una regresión de protección por fecha con numeración invertida y cuatro comprobaciones estáticas del código de formularios. Pendientes compilación y ejecución en Windows, validación de diálogos, DPI, celdas recortadas, cancelación, borrado real de la prerelease de prueba y su tag, personalización y diseñador. No se modifican credenciales ni repositorios remotos. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.15 (7 de diciembre de 2026)

- Base 2.2.14 validada: 1316 pruebas, cero errores y advertencias; PR #1 de pruebas y publicación de comentario confirmadas por el usuario.
- Detalle y editor de revisión usan los temas común y nativo, ocho destinos de iconos (seis existentes y dos de confirmación), ayudas y mensajes inferiores en fila adaptable. El estado ya no indica solo lectura cuando hay PAT; disponer de PAT no acredita permiso de escritura.
- Confirmación propia antes de publicar, aprobar o solicitar cambios; Cancelar por defecto, sin POST al cancelar y sin reintentos automáticos. GitHub y GitLab conservan la lógica y credenciales anteriores. Los avisos nativos de error/validación se conservan.
- Once casos de prueba nuevos (1327 previstas). Pendientes compilación y suite Windows, validación de ambos temas, DPI, diseñador, cancelación, publicación y personalización. Sin modificaciones remotas en esta fase. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.14 (7 de diciembre de 2026)

- Base 2.2.13 validada con 1312 pruebas, cero errores y advertencias; rama de prueba publicada y PR #1 consultada en AOUpdate. Sin cambios remotos en esta fase.
- Revisión de cambios carga el catálogo GitHub paginado al abrir, permite recargar, autocompletar y seleccionar repositorios públicos (verde) y privados (rojo), y preselecciona el origen GitHub del repositorio local activo. Conserva entrada manual y credencial independiente para GitLab. Se usa el PAT de la consulta sin recurrir al respaldo, se cancela la carga y se invalidan resultados al cambiar filtros o credencial.
- Confirmación de publicación de rama con tema, iconos personalizables y ayudas; Cancelar es el foco y acción predeterminada. Se mantiene la publicación sin force push. Los controles nuevos se construyen en ejecución, sin modificar Designer.cs ni resx.
- Cuatro casos de prueba nuevos (1316 previstas). Pendientes compilación y suite Windows, ambos temas, catálogo y cambio de proveedor, cancelación, personalización y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.13 (7 de diciembre de 2026)

- Base 2.2.12.1: 1306 pruebas correctas, cero errores y advertencias, corrección visual confirmada. La prueba de una rama nueva mostró error 128 por ausencia de upstream después de crear el commit local.
- Commit + Push ofrece publicar en origin una rama local sin seguimiento y con commit, previa confirmación (No por defecto). Usa referencias completas, sin force, sin tags adicionales ni push recursivo de submódulos. No reemplaza un upstream configurado. Si no hay cambios locales, permite publicar una rama pendiente sin crear otro commit. Las ramas con seguimiento conservan el flujo habitual.
- FrmErrorGit aplica tema común y nativo, ajuste de línea, foco inicial en Cerrar, iconos personalizables y ayudas en ambos botones. Designer.cs y resx intactos. Sin cambios de credenciales.
- Seis casos de prueba nuevos (1312 previstas): integración Git local, argumentos y catálogo. Pendiente compilación y suite Windows, publicación real en pruebas, cancelación, validación visual y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.12.1 (7 de diciembre de 2026)

- Base: 1305 pruebas correctas, cero errores y advertencias; usuario confirma iconos y legibilidad del PAT en ambos temas, pero el estado inferior se corta.
- FrmSolicitudesRevision separa el estado de la fila de botones en ejecución, con ancho completo, altura según texto y fuente y ajuste al redimensionar. Los botones pueden saltar de línea. No se modifica Designer.cs, resx, API ni credenciales.
- Una prueba estática adicional (1306 previstas). Pendientes compilación y suite Windows, validación visual en ambos temas, tamaño mínimo y DPI, diseñador y consulta de una PR real. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.12 (7 de diciembre de 2026)

- Base 2.2.11.1: 1298 pruebas correctas, cero errores y advertencias; usuario valida ToolTips de ventana principal. La API devolvió cero PR en AOUpdate y pruebas.
- Revisión de cambios: siete destinos existentes reciben iconos predeterminados personalizables (incluido eliminar token GitLab). Estilo común de Configuración y ayudas profesionales. El control de mostrar/ocultar token conserva su imagen funcional. GitHub muestra una etiqueta legible en vez de un CheckBox deshabilitado; GitLab mantiene su CheckBox y DPAPI independiente. Sin cambios en lógica API, Designer.cs, resx ni credenciales.
- Siete casos de catálogo adicionales: 1305 pruebas previstas. Pendiente compilación y validación visual en Windows, cambio de proveedor, DPI, personalización, diseñador y consulta de una PR real. No se crea ninguna PR automáticamente. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.11 (7 de diciembre de 2026)

- Base: 1292 pruebas correctas y compilación sin errores ni advertencias; usuario confirmó visualmente Subir cambios, selector, detalles y comentarios de Issues.
- Los seis botones principales reciben iconos predeterminados de recursos existentes, ayudas profesionales y vista previa del icono original en el Gestor de iconos. Las preferencias existentes conservan prioridad; si faltan o no se pueden cargar se utiliza el predeterminado. Actualizar deja de duplicar el símbolo de recarga al mostrar imagen. Se mantienen los otros tres destinos principales sin cambios de icono predeterminado.
- Seis casos de catálogo adicionales (1298 pruebas previstas). Sin cambios en Designer.cs, resx, credenciales ni operaciones Git. Pendiente compilación y suite en Windows, validación de ambos temas, DPI, ayudas, personalización/restauración y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.10 (7 de diciembre de 2026)

- Base validada por el usuario: 1272 pruebas correctas, ambos temas, filtrado de etiquetas y persistencia de marcas. ToolTips visibles y bien posicionados.
- Iconos predeterminados y personalizables para Subir cambios (8), selector de Issue (2), Detalles (4) y Comentarios (6). Los iconos de visibilidad del PAT mantienen su comportamiento independiente. Se agregan ayudas profesionales y estilo de Configuración en ejecución; se ajustan anchos de botones sin cambiar el diseñador.
- 20 casos de catálogo adicionales (1292 pruebas previstas); se amplía la comprobación de destinos dinámicos. Sin cambios en Designer.cs, resx, credenciales ni operaciones GitHub. Pendiente compilación y validación visual en Windows, especialmente DPI, anchos y botones deshabilitados. Mantener las cuatro pruebas finales de instalación y actualización tras todas las issues.

## Issue #41 — Fase 2.2.9 (7 de diciembre de 2026)

- Base: 1270 pruebas correctas, ambos temas y guardado de etiquetas y asignados de la Issue #41 confirmados por el usuario.
- Selectores con búsqueda local por nombre, contador de visibles y seleccionados, conservación de marcas ocultas por el filtro y altura ajustada al catálogo con límite y desplazamiento. Aplicar sigue modificando únicamente el campo local; Cancelar no lo cambia.
- Iconos personalizables para Aplicar selección y Cancelar, reutilizados en ambos selectores; ayudas profesionales para búsqueda y acciones. Sin cambios en Designer.cs, resx, credenciales ni operaciones remotas.
- Dos casos adicionales de catálogo de iconos (1272 pruebas previstas). Pendientes compilación, suite y comprobación visual en Windows, especialmente filtrado con marcas ocultas, DPI y catálogos grandes. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.8 (7 de diciembre de 2026)

- Base: fase 2.2.7 validada en Windows con 1268 pruebas correctas y compilación sin errores ni advertencias.
- Los botones Seleccionar etiquetas y Seleccionar asignados reciben iconos predeterminados existentes (tag y usuario), con destinos independientes en el Gestor de iconos. Se conservan las ayudas y la lógica de selección; no se modifican credenciales ni operaciones remotas.
- Dos casos adicionales de prueba (1270 previstas). Sin cambios en Designer.cs ni resx; pendiente compilación, suite y comprobación visual en ambos temas y del diseñador en Windows. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.7 (7 de diciembre de 2026)

- Base: fase 2.2.6 validada en Windows con 1265 pruebas, sin errores ni advertencias. El usuario confirmó listado de repositorios públicos/privados, lectura de Actions, Releases, Tags, Issues y creación de Prueba1265 con el PAT principal. Falta validar escritura de mantenimiento, gestión de Issues y Pull Requests.
- Gestión de Issues: selectores múltiples de etiquetas con muestra de color y asignables paginados. Se conservan las entradas manuales y los valores existentes ausentes del catálogo. Aplicar selección solo cambia los campos locales; guardar sigue requiriendo confirmación independiente. No se modifican credenciales ni operaciones remotas de escritura existentes.
- Selector de Issues, detalles, gestión y comentarios: aplicar tema de Configuración y controles nativos. Detalles inicia sin selección de texto; los botones de gestión reutilizan destinos de iconos personalizables existentes. Ayuda en los controles de gestión; los nuevos selectores de ejecución todavía no tienen destinos de icono independientes.
- Tres pruebas nuevas del catálogo de asignables (1268 previstas). Sin cambios en Designer.cs ni resx. Pendientes compilación, suite y validación visual en Windows, comprobar apertura/cancelación de selectores y guardar sobre una Issue de pruebas, no sobre #41. Mantener las cuatro pruebas finales de instalación y actualización tras todas las issues.

## Issue #41 — Fase 2.2.6 (6 de diciembre de 2026)

- Base: fase 2.2.5 validada con 1262 pruebas correctas, sin errores ni advertencias. El usuario amplió los permisos del PAT principal y confirmó creación/eliminación de etiqueta temporal (HTTP 201/204); el PAT separado devolvió 403. No se conoce el motivo exacto del rechazo del PAT antiguo.
- GitHub Actions y Releases/Tags pasan a usar el PAT principal de ConfigGit para lectura y escritura; el catálogo de Releases/Tags usa la misma credencial que la operación. Etiquetas mantiene el mismo origen. Las protecciones, confirmaciones, cancelación y auditoría existentes no se modifican. No hay alternativa automática en caso de ausencia o fallo del PAT principal.
- Pull Requests de GitHub y consulta de Issues en el commit cargan el PAT principal; las ediciones manuales en estos dos formularios son temporales. GitLab conserva su almacén por servidor. Se conserva el almacén antiguo de GitHub para revisiones y el PAT separado de mantenimiento sin borrarlos ni revocarlos. Crear/conectar repositorio conserva su opción explícita de guardar el PAT principal. Git CLI, Jira y Bitbucket no cambian su autenticación.
- Seguridad identifica el PAT separado como respaldo de diagnóstico: comprobarlo no usa el principal ni modifica la selección operativa. Gestionar token > Comprobar añade lecturas de Actions, Releases y Tags para el repositorio indicado; no acredita escritura. Probar ambos conserva la prueba explícita limitada a scorpio21/pruebas. Los cambios de textos y ayudas son de ejecución; Designer.cs y resx intactos.
- Tres pruebas de integración estática adicionales (1265 previstas); se actualiza la prueba de selección de credencial para el nuevo comportamiento. Pendientes compilación y suite Windows, temas, ToolTips, diálogos, diseñador y comprobación funcional del principal en Actions, Releases, Tags, Issues, Pull Requests y creación de repositorios. No retirar credenciales anteriores hasta confirmar esas funciones. Mantener las cuatro pruebas finales de instalación y actualización tras todas las issues.

## Issue #41 — Fase 2.2.5 (6 de diciembre de 2026)

- Base: 1260 pruebas correctas y compilación sin errores ni advertencias confirmadas. PowerShell reprodujo el 403 con el PAT anterior y creó una etiqueta con AOUpdate_Principal; el usuario confirmó también creación desde AOUpdate. No se conoce el motivo exacto de la autorización anterior.
- Diálogos de credenciales: propietario visualmente oculto mediante opacidad durante el modal y restaurado en finally; centrado respecto al propietario, altura según texto con límite y desplazamiento, foco inicial en Aceptar o Cancelar (confirmaciones), sin selección inicial. No se pierde configuración pendiente ni se modifican Designer.cs o resx.
- Token único: ampliar en GitHub solo los repositorios y permisos necesarios: Issues, Contents, Actions, Pull requests (escritura según funciones); Administration escritura solo si se requiere crear/administrar repositorios; Workflows solo si se modifican archivos de workflow. Mantener Metadata lectura. Validar funciones antes de quitar explícitamente el PAT separado local; no revocar credenciales ni cambiar su prioridad automáticamente. Git CLI y otros proveedores conservan su autenticación.
- Dos pruebas estáticas adicionales (1262 previstas). Pendientes compilación y suite Windows, centrado/DPI, ambos temas, diseñador, ToolTip y validación de mantenimiento con el nuevo PAT. Eliminar manualmente la etiqueta temporal de PowerShell en pruebas. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.4 (6 de diciembre de 2026)

- Base: fase 2.2.3, 1256 pruebas correctas confirmadas. Ambos PAT superaron consultas de lectura, sin acreditar escritura.
- Seguridad > Gestionar token > Probar ambos: confirmación explícita, solo scorpio21/pruebas, cada PAT guardado por separado sin alternativa ni cambios de credenciales. POST de etiqueta temporal única y DELETE únicamente tras HTTP 201; HTTP 204 confirma limpieza. Si falla la comunicación o limpieza, se informa del nombre para revisión manual. No se repiten solicitudes automáticamente.
- Resultados de lectura y escritura en diálogo modal con tema claro/oscuro y texto seleccionable. Designer.cs y resx intactos. Cuatro casos nuevos (1260 previstos); compilación, pruebas y validación real pendientes en Windows. El 403 no se considera resuelto. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.3 (6 de diciembre de 2026)

- Base: fase 2.2.2, 1253/1253 pruebas confirmadas en Windows. Cuenta API scorpio21 y lectura de pruebas correctas; persiste 403. El permiso de escritura del PAT sigue sin confirmarse.
- Configuración > Seguridad > Gestionar token: permite guardar o sustituir el PAT principal y su alias, consultar la huella y comprobar cuenta/acceso de lectura sin guardar. El campo secreto está vacío y enmascarado; conservar el actual dejando el campo vacío. Guardado explícito cifrado DPAPI en el archivo existente mediante sustitución temporal. El alias local no prueba el nombre del PAT en GitHub. Si falla el guardado del alias después del secreto, verificar el estado al reabrir.
- Los consumidores de ConfigGit comparten ObtenerTokenHabitual. Se conserva el PAT separado opcional para mantenimiento y su prioridad si existe; no se cambia ni revoca automáticamente ningún token. Git por línea de comandos y credenciales de otros proveedores no se modifican. Para utilizar solo el principal en mantenimiento, quitar expresamente el separado local desde Seguridad una vez comprobado el principal.
- En ejecución se desactiva AutoEllipsis en los dos rótulos del formulario de etiquetas, evitando la ayuda nativa adicional y conservando la ayuda profesional anclada. No se modifican Designer.cs ni resx. El diálogo de edición es modal de ejecución, con tema y ayudas profesionales; no incorpora nuevos destinos de iconos personalizados.
- Tres pruebas de integración estática añadidas (1256 previstas); pendientes compilación, ejecución de pruebas, comprobación visual en ambos temas y prueba funcional del POST. No se ha resuelto aún el 403. Mantener las cuatro pruebas finales de instalación y actualización.

## Issue #41 — Fase 2.2.2 (6 de diciembre de 2026)

- Base: fase 2.2.1, 1250/1250 pruebas correctas confirmadas en Windows; persiste HTTP 403 después de guardar permisos de AuPrueba. ToolTip aparece lejos del formulario.
- Diagnóstico tras rechazo de creación: GET /user y GET /repos/{owner}/{repo} con el mismo PAT del POST; cuenta, estado HTTP y permisos de repositorio orientativos, no equivalentes al permiso Issues del PAT. Huella SHA-256 truncada a 16 caracteres hexadecimales; no se muestra el secreto. No se repite el POST ni se cambian credenciales.
- ToolTips de estado y credencial anclados al puntero y al área de trabajo de su monitor, con escala DPI; otros ToolTips conservan su comportamiento. Sin cambios en Designer.cs ni resx. Comprobar ambos temas, varios monitores y apertura/cierre del diseñador.
- Centralización: se conserva ConfigGit como origen habitual y se indica Configuración > Seguridad para el nombre. La edición central del secreto y migración de consumidores quedan pendientes; no se elimina la credencial separada ni se alteran protecciones de mantenimiento.
- Tres casos de prueba nuevos (1253 previstos). Compilación, suite y prueba funcional pendientes en Windows; no se ha resuelto aún el 403. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2.1: diagnóstico HTTP 403 (6 de diciembre de 2026)

- Base: AOUpdate(20261205-230401).zip; 1247 pruebas correctas comunicadas por el usuario. El formulario utiliza ConfigGit y la credencial habitual; su alias local se vincula a la huella SHA-256 mediante los metadatos existentes.
- El POST de etiquetas devuelve ahora el repositorio y los requisitos de escritura reconocidos de X-Accepted-GitHub-Permissions, sin reproducir cabeceras libres ni el secreto. La cabecera indica requisitos, no permisos concedidos. La lectura pública no demuestra acceso de escritura. El detalle completo se consulta en el ToolTip del estado.
- Tres casos de prueba nuevos (1250 previstos). No se cambia el token, no se reintenta el POST ni se usa otra credencial. No se toca el diseñador ni los recursos. Pendientes compilación, pruebas, verificación visual y diagnóstico real en Windows. La causa del 403 aún no está confirmada.
- La centralización del token en Configuración se evaluará después del diagnóstico, conservando las protecciones de mantenimiento de #42. Siguen pendientes las cuatro pruebas finales de instalación y actualización.


## Issue #41 — Fase 2.2: formulario de etiquetas (4 de diciembre de 2026)

- Base: ZIP AOUpdate(20261204-142701).zip; fase 2.1 validada por el usuario con 1245/1245 pruebas y push confirmado.
- Herramientas > GitHub — Etiquetas: nuevo formulario editable con selector de repositorios, contador, consulta paginada, lista con color hexadecimal y descripción, selector de color y creación. Usa exclusivamente la credencial habitual y muestra su identidad. No modifica la credencial separada ni sus permisos.
- Consulta cancelable; creación no cancelable una vez iniciada. Ante resultado incierto se exige consultar antes de repetir. No se realizan operaciones de edición/borrado ni asociación con issues en esta fase.
- Iconos personalizables, ToolTips, ambos temas y asociaciones explícitas de diseñador. Dos pruebas de integración estática añadidas (1247 previstas); pendiente compilar, probar y verificar diseñador y funcionamiento en Windows.
- Se mantienen las cuatro pruebas finales de instalación y actualización automática tras terminar las siete issues.


## Issue #41 — Fase 2.1: servicio de etiquetas (4 de diciembre de 2026)

- #42: fase 1.6 validada por el usuario con 1237 pruebas correctas, cero errores y advertencias; commit/push y cierre comunicados por el usuario.
- Nuevo servicio GitHubRepositoryLabels: consulta paginada, creación mediante POST, validación de nombre/color/descripción y diagnóstico seguro; credencial explícita, sin recurrir a otro token. Ocho casos de prueba nuevos (1245 previstos). Sin cambios en formularios ni diseñador. Pendiente compilar y validar en Windows.
- Próximas fases: formulario, edición y eliminación con confirmación, integración con issues, catálogo de repositorios y presencia de Actions, validación funcional. Para escritura de etiquetas usar token autorizado (Issues: lectura/escritura, o permiso compatible de Pull requests); el token separado de mantenimiento no se amplía automáticamente.
- Las cuatro pruebas finales de instalación y actualización automática siguen pendientes tras las siete issues.

## v1.0.10 — Issue #42, fase 1.6: cierre documental de validación (4 de diciembre de 2026)

**Estado actual:** validación funcional realizada en Windows; pendiente validar este paquete documental, commit/push y cierre efectivo en GitHub. Base: fase 1.4.2b, 1237/1237 pruebas correctas, 0 errores, 0 advertencias, 0 omitidas. Esta fase no modifica código ni pruebas.

- Diseñador: capturas de FrmConfiguracion y FrmCrearRepoGitHub sin asterisco al abrir tras la normalización de geometría de 1.4.2b. Ambos temas confirmados por el usuario en 1.4.2a; el campo de mantenimiento muestra el borde completo en la captura posterior. No se aisló experimentalmente una propiedad causal única.
- Diagnóstico: el HTTP 403 del repositorio privado AOUpdate desapareció tras añadir Actions al PAT fine-grained habitual; lectura de Actions, releases y tags correcta. El carácter privado por sí solo no era la causa demostrada.
- Credenciales: alias habitual y separado conservados tras reinicio; la credencial separada se recuperó y permitió consultar el repositorio de pruebas sin introducirla de nuevo. El listado pasó de 93 a 67 repositorios verificados al usar el PAT limitado; no se interpreta como pérdida de repositorios. El nombre es manual, no acredita permisos.
- DPAPI: PowerShell Unprotect con CurrentUser y entropía nula devolvió OK para github_habitual_metadata.dat (342 bytes), github_maintenance.dat (310 bytes) y github_maintenance_metadata.dat (390 bytes); no se mostró el contenido. No se comprobó directamente el archivo del secreto habitual ni el descifrado por otro usuario.
- Releases y tags en scorpio21/pruebas: release estable v0.0.2 y su tag protegidos; cancelación registrada; prerelease v0.0.4-seguridad eliminada con HTTP 204, tag conservado inicialmente y eliminado después mediante confirmación independiente con HTTP 204 y ausencia confirmada. Tag prueba-seguridad conservado. Auditoría de aceptación, cancelación y rechazos anteriores visible.
- Actions: workflow manual de prueba creado en scorpio21/pruebas (commit 39b5ed87a9a6134a802236d72143f4ecf95c6733). Siete ejecuciones de prueba; vista previa con dos elegibles y cinco recientes protegidas. Borrado de logs: dos aceptados, cero otros/sin procesar; ausencia de logs no verificada independientemente antes de borrar las ejecuciones. Borrado de ejecuciones: dos aceptados, dos ausentes del inventario, cero sin confirmar; quedaron cinco ejecuciones correctas. Historial de ambas operaciones comprobado. Protección de activas declarada en la vista previa, sin prueba real con ejecución activa.
- Permisos mínimos del PAT separado probado: Actions y Contents lectura/escritura, Metadata lectura; limitado a scorpio21/pruebas, caducidad elegida 04/03/2027 (no universal). No ampliar permisos por defecto. Mejora futura propuesta, no implementada: mostrar alias activo en ventanas de mantenimiento.
- Tras validar y subir esta fase, cerrar #42; quedarán #41, #40, #37, #45, #44 y #24 según inventario previo, sujeto a nueva consulta de GitHub. No cerrar #37 automáticamente. Mantener el README breve.

### Hito obligatorio al terminar las siete issues (independiente de la versión alcanzada)

1. Instalar una versión anterior de AOUpdate en otra ubicación del disco duro.
2. Comprobar que detecta y actualiza automáticamente a la última versión disponible.
3. Verificar que conserva configuración y credenciales.
4. Comprobar funcionamiento tras actualizar.

Estas cuatro pruebas siguen pendientes y deben trasladarse a las siguientes conversaciones. No dar por completado el hito sin evidencia real.


- Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

- Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

- Issue #42, fase 1.2: filtrado del token activo y patrones conocidos en errores e informes de mantenimiento; requisitos orientativos de lectura y escritura por área. Fase 1.1 validada en Windows con 1221 pruebas y commit/push confirmado. Cuatro casos nuevos (1225 previstos), pendientes de ejecutar en Windows. Sin cambios en Designer ni operaciones de borrado.

- Issue #42, fase 1.1: selección de credencial de mantenimiento sin alternativa silenciosa ante errores de lectura/DPAPI; resolución diferida de la habitual. Tres pruebas nuevas (1221 previstas); base Fase 0 validada con 1218. Compilación y pruebas de esta fase pendientes en Windows. Sin cambios en el diseñador ni borrados.

- Fase 0: apertura de versión y revisión inicial de seguridad #42. Sin cambios en los mecanismos de autorización, borrado o auditoría. Hoja de ruta y pruebas finales en `mejoras_issues.md`; versión de ensamblado, instalador y User-Agent actualizados. Pendiente compilar y ejecutar pruebas en Windows antes del commit/push.

## v1.0.9 - Finalizada

- Validación final del mantenimiento de releases y tags: consultas con credencial de solo lectura correctas, borrados rechazados con HTTP 403, recursos conservados y auditoría verificada en un repositorio de pruebas. 1218 pruebas automatizadas correctas en la última ejecución de Windows. Detalles en `mejoras_issues.md`.

- Documentación: README simplificado y registro técnico trasladado a `mejoras_issues.md`. Sin cambios de código ni de pruebas.

- Issue #39, fase 2.2.1: borrado individual de tags remotos sin release asociada, inventarios completos y revalidación de nombre/SHA tras confirmación, auditoría de inicio y resultado y verificación independiente de ausencia. Nunca se borran releases ni tags locales. Se reutiliza el botón de borrado según el inventario y el historial existente. No hay atomicidad entre la revalidación y DELETE. Fase 2.1.5 validada con 1206 pruebas, navegación, temas, catálogo e historial legible. Doce casos nuevos previstos (1218); compilación y validación real pendientes en Windows.


- Issue #39, fase 2.1.5: el historial de releases y tags utiliza ReviewNavigation.Mostrar para ocultar el formulario anterior y restaurarlo al cerrar, conservando su estado. Sin cambios en consultas, auditoría, diseñador ni operaciones remotas. Fase 2.1.4 validada en Windows con 1206 pruebas correctas y visualización de dos operaciones históricas HTTP 204. Pendiente validar navegación, selector y nuevos informes en Windows.

- Issue #39, fase 2.1.4: carga automática del selector al abrir, autocompletado, combinación paginada de repositorios accesibles con las credenciales de mantenimiento y habitual (solo GET; sin cambiar el token de borrado), aviso de catálogo parcial y botón Historial con informes legibles nuevos y lectura de la auditoría histórica por huellas. Se mantiene la protección del tema durante consultas. Fase 2.1.3 validada con 1201 pruebas y borrados reales de v0.0.1 y v0.0.3-beta en scorpio21/pruebas, conservando los tres tags y v0.0.2 protegida. Cinco pruebas nuevas previstas (1206); pendiente de compilación y validación Windows. Los nombres de objetivos históricos no son recuperables de sus huellas.

- Issue #39, fase 2.1.3: se conserva el fondo de la lista durante consultas y se muestra el repositorio en una etiqueta temática de solo lectura mientras hay una operación activa; las acciones remotas permanecen bloqueadas. Sin cambios en el diseñador ni en la lógica de borrado. Base 2.1.2 validada: 1201 pruebas correctas, cero errores y advertencias. Validación visual y repetición de pruebas pendientes en Windows.

- Issue #39, fase 2.1.2: añadida la sugerencia «Borrar release» con IconoBtnEliminar. Fase 2.1.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas. Validación estática del catálogo completa; compilación y pruebas de esta corrección pendientes.
- Issue #39, fase 2.1.1: registrado btnBorrarRelease en el catálogo de iconos secundarios con IconoBtnEliminar. Fase 2.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas (fallo de catálogo). Pruebas completas y validación visual y remota pendientes tras esta corrección.

- Issue #39, fase 2.1: borrado individual de releases con inventario completo, protección de la última estable (incluida la designada por GitHub), releases inmutables, confirmación explícita, revalidación previa, auditoría local y comprobación posterior independiente. Nunca se envía DELETE de tags. Columnas ajustadas y ayuda emergente. Base validada en Windows: 1191 pruebas; diez nuevas previstas (1201). Compilación, pruebas y validación visual y remota pendientes. Tags, borrado masivo e historial visible quedan para fases posteriores.

- Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Hipótesis pendiente de validar en Visual Studio; sin cambios en operaciones Git ni pruebas.

- Issue #39, fase 1.2: protección frente a MSB3577. Se excluyen de EmbeddedResource los .resx accidentales de Forms/FrmAOgodot/ (carpeta exclusivamente de clases parciales); se conserva Forms/FrmAOgodot.resx. Se incluyen y asocian cuatro recursos vacíos que Visual Studio había generado para formularios reales. Se amplía la memoria técnica y se añaden dos pruebas de regresión de estructura. La eliminación manual del recurso accidental fue validada en Windows con 1189 pruebas correctas; esta protección preventiva queda pendiente de compilación y prueba real (1191 previstas). Sin cambios en la lógica de releases/tags.

- Issue #39, fase 1.1: revisión de todos los Designer.cs de Forms; sustituido DockStyle.Fill por anclaje horizontal en 17 controles de altura fija dentro de TableLayoutPanel de nueve formularios afectados. Se mantienen los controles multilínea, listas, paneles, márgenes y lógica. Se añade diagnóstico SHA-256 generalizado. Base validada: 1189 pruebas; no se modifican pruebas ni lógica de releases/tags. Hipótesis pendiente de validar en Visual Studio, sin compilación local.

- Issue #39, fase 1: inventario de releases (estable, borrador, prerelease) y tags remotos de solo lectura, con selección de repositorio, paginación y cancelación. Reutiliza credencial de mantenimiento DPAPI y diagnóstico de permisos; sin operaciones DELETE. ToolTips, temas e iconos personalizables. Manual actualizado. Base validada: 1181 pruebas; ocho nuevas previstas (1189). Compilación y validación visual pendientes en Windows. Protección y borrado de releases/tags pendientes de fases posteriores.

- Issue #43, fase 1: mensaje de commit multilínea con Enter, normalización CRLF al pegar y LF al enviar a Git; Ctrl+Enter o Subir solicitan confirmación explícita (No por defecto). Se mantiene la selección de archivos y las referencias GitHub/Jira. Manual actualizado. Base validada: 1175 pruebas; seis casos nuevos (1181 previstos). Compilación, pegado, diseñador y commit real pendientes de validar en Windows. La cancelación de mantenimiento de #38 fue validada por el usuario.

- Fase 1.6.8: acceso directo de configuración mediante engranaje personalizable en la barra superior derecha; orden visual engranaje, selector de tema, separador y Ayuda. Se mantiene Apariencia y el atajo Ctrl+, así como el identificador de icono y el evento existentes. Se elimina el acceso duplicado de Herramientas, se añade ayuda emergente profesional para el engranaje y se actualiza el manual. Base validada: 1173 pruebas; dos pruebas nuevas acumuladas desde 1.6.7 (1175 previstas). Compilación y comportamiento visual pendientes en Windows; cancelación de mantenimiento pendiente.

- Fase 1.6.7: GitHub Actions pasa de Git a Herramientas; se conserva el evento y el identificador del menú. Manual actualizado. Historial persistente validado con 122 eliminaciones confirmadas; cancelación manual pendiente. Base: 1173 pruebas correctas; una prueba nueva prevista (1174). Validación de esta fase pendiente en Windows.

- Fase 1.6.6: nuevo menú Ayuda → Manual y guía rápida de diez secciones en español, integrada como recurso del ejecutable para uso sin conexión. Formulario editable desde el diseñador, texto de solo lectura, títulos destacados, temas claro/oscuro, iconos personalizables y ToolTip de cierre. Tres pruebas adicionales (1173 previstas). Base 1.6.5 validada: 1170 pruebas correctas, cero errores y advertencias, borrado real de 122 ejecuciones en un repositorio de 127, conservando las cinco recientes; historial persistente y cancelación aún pendientes de validación manual. No se modifica la lógica de mantenimiento.

- Issue #38, fase 1.6.5: la verificación posterior de ejecuciones reintenta inventarios temporalmente incoherentes hasta cinco consultas de solo lectura, sin repetir DELETE ni modificar las protecciones previas. Los informes distinguen confirmación completa, pendientes e inventario no verificable. Se mantienen ProgressBar y ToolTips. Tres pruebas adicionales (1170 previstas); compilación y validación real pendientes en Windows. Historial persistente pendiente de comprobación manual.

- Issue #38, fase 1.6.4: ayuda emergente reutilizable con ToolTip.OwnerDraw en las tres ventanas de GitHub Actions, icono actual del botón o alternativo, título en negrita, descripción ajustada, borde y colores claro/oscuro y alto contraste. Escalado según DPI; posición y ajuste a pantalla delegados a Windows, demora de 500 ms. Solo inicialización de ejecución; sin cambios en Designer.cs, resx, pruebas ni lógica de mantenimiento. Base confirmada: 1167 pruebas correctas, cero errores y advertencias. Validación visual, compilación y repetición de pruebas pendientes en Windows; borrado final y cancelación pendientes de validar.

- Issue #38, fase 1.6.3: verificación posterior de ejecuciones aceptadas mediante inventario completo (hasta cinco lecturas separadas por dos segundos, sin repetir DELETE); informe distingue aceptadas, ausentes, pendientes y no procesadas. Historial local en Configuracion/historial-actions.txt, accesible desde Historial, con repositorio e identificadores pero sin tokens. ToolTips en las tres ventanas de Actions; quedan pendientes los demás formularios. Se mantienen detención ante fallo, retención y auditoría. Base validada: 1163 pruebas; cuatro nuevas previstas (1167). Borrado de logs: 30 aceptados y 35 ejecuciones conservadas; borrado de ejecuciones quedó en 10 de 35, causa exacta no confirmada sin informe anterior. Validación Windows pendiente.

- Issue #38, fase 1.6.2.1: registradas las sugerencias de iconos Cerrar / cancelar y Confirmar borrado, reutilizando los recursos existentes. Base 1.6.2: compilación correcta, 1162/1163 pruebas superadas; repetir las 1163 tras la corrección. Sin cambios en la lógica de borrado.

- Issue #38, fase 1.6.2: ambas acciones de borrado abarcan todo el repositorio sin selección de filas ni filtros de rama/workflow/estado; se mantiene antigüedad adicional, mínimo de cinco recientes y protección de activas. La vista previa del borrado integra confirmación explícita Borrar/Cancelar, sin segundo aviso; la simulación independiente sigue siendo de solo lectura. Se conservan progreso, auditoría, revalidación y detención ante fallo. Contadores R/W/E del seleccionado, cola de hasta cinco consultas de repositorios simultáneas, prioridad al seleccionado en la siguiente plaza libre, reutilización en memoria de contadores confirmados hasta recargar y respuestas W/E de un elemento usando total_count. Ante HTTP 401/403/429 se detiene la carga de contadores por prudencia; ? indica desconocido. Base 1.6.1 validada: 1158 pruebas, cero errores y advertencias, vista previa correcta. Cinco casos nuevos (1163 previstos); compilación, pruebas, velocidad, validación visual y borrado real pendientes en Windows.

- Issue #38, fase 1.6.1: vista previa con saltos CRLF y formulario principal oculto temporalmente; progreso real por elemento para ejecuciones y logs, contadores de aceptadas/otras/pendientes, cancelación entre operaciones sin cancelar deliberadamente el DELETE en curso, resumen y actualización del listado manteniendo filtros. Se conservan la confirmación, auditoría y verificaciones de retención. Nuevo formulario editable con iconos personalizables. Simulación comprobada por el usuario: 35 ejecuciones, 30 elegibles, cinco protegidas. Se añaden tres pruebas de progreso y cancelación; compilación, 1158 pruebas previstas y validación visual y borrado real pendientes en Windows.

- Issue #38, fase 1.5.7: siguiendo el precedente confirmado de la issue #34 (6438d06), se sustituye DockStyle.Fill por anclaje horizontal en 16 TextBox de una línea y ComboBox alojados en TableLayoutPanel de cinco formularios Jira. Se conservan los campos multilínea, los temas, los iconos y las pruebas. Se corrige la comparación SHA-256 por nombre de archivo. Hipótesis pendiente de validar en Visual Studio; no se confirma aún la causa de los demás formularios. Base de fase 1.5.5: 1155 pruebas correctas.

- Issue #38, fase 1.5.6: normalización puntual de la distribución de FrmGestionJira según el diff de Visual Studio, recurso vacío asociado a FrmAdjuntosJira y diagnóstico SHA-256 de los formularios Jira antes/después de guardar. No cambia la lógica de ejecución ni la copia de fixtures de pruebas. No se confirma todavía la causa del asterisco recurrente. Compilación y diseñador pendientes de validar en Windows.

- Issue #38, fase 1.5.5: protección de inicialización de ejecución en nueve formularios Jira/Bitbucket y del registro/aplicación de iconos personalizados mediante LicenseManager y Site.DesignMode. Se difiere la creación de almacenes de credenciales de Consulta Jira y Configuración Bitbucket hasta superar la protección. No se modifican Designer.cs, resx, proyectos, pruebas ni mantenimiento GitHub. Base comunicada: 1155 pruebas correctas. Hipótesis pendiente de validar en Visual Studio; compilación y pruebas no ejecutadas en el entorno de preparación.

- Issue #38, fase 1.5.4 (diagnóstico del diseñador): las pruebas copian los recursos y fuentes de diseñador durante la compilación, en vez de enlazarlos en el árbol del proyecto de pruebas. Se preservan las rutas de fixtures y el código de las pruebas. No se modifica ningún recurso ni formulario. Hipótesis de conflicto de documentos compartidos en Visual Studio; pendiente de confirmar en Windows.

- Issue #38, fase 1.5.3: eliminado el cambio de tema duplicado del menú Apariencia; se conserva el botón rápido. Asociaciones explícitas de formularios, diseñadores y recursos existentes en el proyecto; parciales de FrmAOgodot clasificados como código. No se distribuye el archivo local .csproj.user. Diagnóstico de HRESULT E_FAIL pendiente de validar en Visual Studio. Compilación y 1155 pruebas pendientes de repetir. No se modifica la lógica de mantenimiento.

- Issue #38, fase 1.5.2: acceso directo de tema en la barra superior, indicador exclusivo del tema activo y ajuste de listas de lectura y casillas deshabilitadas en Actions. Constructores sin argumentos para ventana principal y auditoría; protección de inicialización de ejecución en diseñador de estas ventanas, Crear Jira y Repositorios Bitbucket. Base validada: 1155 pruebas, sin errores ni advertencias; nueva compilación y apertura del diseñador pendientes en Windows. No se ha modificado la retención ni el borrado.

- Issue #38, fase 1.5.1: corregida la declaracion de serializacion del disenador WinForms (WFO1000) en RepositorioInicial, propiedad de uso en tiempo de ejecucion. 1155 pruebas de fase 1.5 superadas en Windows; compilacion de la aplicacion pendiente de revalidar. Sin cambios en borrados ni retencion.


- Issue #38, fase 1.5 (adelanto #41): selector de repositorios paginado con token existente, autocompletado, selección del origen GitHub activo, colores rojo/verde para privados/públicos y leyenda de releases, workflows y ejecuciones. Contadores en segundo plano, cancelables; desconocidos si no se confirman. Limpieza automática con retención mínima de cinco ejecuciones recientes (configurable al alza), protección de activas, inventario completo sin filtros remotos, antigüedad adicional, vista previa, confirmación y revalidación antes de cada DELETE; selección manual también protegida. Los logs se eliminan por separado y no reducen el número de ejecuciones. Fase 1.4 validada con 1141 pruebas sin errores ni advertencias; 14 casos adicionales (1155 previstos). Pendiente compilación y validación visual y remota en Windows. No se realizaron borrados reales durante el desarrollo. La API no ofrece atomicidad entre comprobaciones y borrado.

- Issue #38, fase 1.4: borrado explícito de ejecuciones y logs por separado, vista previa del lote, confirmación obligatoria, revalidación GET individual de estado y antigüedad, auditoría #42, cancelación, resultados parciales y nueva consulta obligatoria. Once casos adicionales (1141 previstos); fase 1.3 validada con 1130 pruebas sin errores ni advertencias. Pendiente compilación y validación visual. Sin borrados reales durante el desarrollo.

- Issue #38, fase 1.3: selección múltiple por página, filtro local por antigüedad de creación UTC, contadores de filas visibles y total API, vista previa de limpieza sin escritura (solo finalizadas y fechas válidas), botones deshabilitados en gris y nuevos destinos de iconos. Diez casos adicionales (1130 previstos). Fase 1.2 validada con 1120 pruebas sin errores ni advertencias, ambos temas y filtro por workflow; filtros de rama y estado pendientes de comprobación real. Compilación y validación de fase 1.3 pendientes.

- Issue #38, fase 1.2: formulario de solo lectura accesible desde Git → GitHub — Actions, listas de workflows y ejecuciones con paginación independiente, filtros por workflow seleccionado, rama y estado, cancelación y credencial de mantenimiento opcional. Temas y catálogo de iconos integrados. Ocho casos adicionales de iconos (1120 previstos). Fase 1.1 validada en Windows con 1112 pruebas, cero errores y advertencias. Pendiente compilación y validación visual. Sin operaciones destructivas.

- Issue #38, fase 1.1: servicio de lectura de workflows y ejecuciones de GitHub Actions, paginación explícita por cabecera Link, filtros de workflow, estado y rama, fechas y conclusión, cancelación y diagnóstico sin cuerpos de error. Cinco pruebas simuladas nuevas (1112 previstas); base #42 fase 1.4 validada en Windows con 1107 pruebas, cero errores y advertencias. Sin interfaz todavía ni operaciones de escritura. Las búsquedas filtradas de GitHub pueden estar limitadas a 1000 resultados.

- Issue #42, fase 1.4: infraestructura de vista previa, confirmación obligatoria y auditoría de mantenimiento en `auditoria-mantenimiento.jsonl`. Se exige registrar el inicio antes de ejecutar; no hay reintentos automáticos y los resultados inciertos se distinguen de los rechazos. Identificadores de repositorio y objetivo registrados como huellas SHA-256, sin cuerpos ni excepciones libres. Sin endpoints de borrado ni integración visual todavía. 16 casos nuevos (1107 previstos); fase 1.3 validada por el usuario con 1091 pruebas, sin errores ni advertencias y lectura real de Actions, Releases y Tags. Pendiente compilación de fase 1.4.

- Issue #42, fase 1.3: diagnóstico opcional por propietario/repositorio desde Seguridad, consultas GET de Actions, Releases y Tags, sin redirecciones ni escrituras, errores HTTP sin cuerpo y permisos de escritura expresamente no verificados. Ocho casos nuevos (1091 previstos). Base 1.2.3 validada: 1083 pruebas, cero errores y advertencias. Pendiente compilación y comprobación real de fase 1.3.

- Issue #42, fase 1.2.3: corregida la advertencia xUnit2031 usando Assert.Single con predicado directo, sin cambiar las comprobaciones ni el número de pruebas. Fase 1.2.2: 1083 pruebas superadas, cero errores y una advertencia; token guardado, aceptado y persistente, iconos visibles en modo oscuro. Pendiente validar compilación sin advertencias y modo claro.

- Issue #42, fase 1.2.2: los tres botones de mantenimiento muestran sus iconos predeterminados sin preferencias guardadas; se mantienen las personalizaciones y se recupera el icono predeterminado al restaurar o si el recurso personalizado no está disponible. Base validada en Windows: 1080 pruebas, cero errores y advertencias. Tres casos adicionales (1083 previstos); pendiente compilación y comprobación visual.

- Issue #42, fase 1.2.1: sugerencias de iconos para guardar, comprobar y quitar el token de mantenimiento, reutilizando recursos existentes. Fase 1.2 compilada sin advertencias; 1076/1077 pruebas superadas antes de la corrección. Tres casos específicos añadidos (1080 previstos); pendiente repetir pruebas en Windows.

- Issue #42, fase 1.2: credencial opcional de mantenimiento GitHub en Configuración → Seguridad, cifrada con DPAPI en `github_maintenance.dat`; guardar y quitar localmente con acciones independientes, comprobar mediante GET /user sin escritura. La aceptación de la credencial no acredita permisos de repositorio. Si falta el token separado se permite usar el habitual; si existe pero no se puede descifrar, no se recurre al habitual. Diez casos nuevos (1077 previstos); compilación y revisión visual pendientes. Sin operaciones destructivas habilitadas.

- Issue #42, fase 1.1: base de permisos mínimos para mantenimiento GitHub y clasificación de errores HTTP sin cuerpo ni credenciales. Corrección de ocultación del token antes del truncado en ReviewHttpError. 16 casos nuevos (1067 superados en Windows sin errores ni advertencias). Sin operaciones destructivas habilitadas ni cambios de almacenamiento de tokens.

## v1.0.8 - En desarrollo

- Configuración portable: rutas centralizadas en `Configuracion` junto al ejecutable, migración única sin sobrescritura desde AppData y JSON histórico, preservación de DPAPI, protección de datos en Git y exclusión del instalador. Aviso y alternativa AppData si no puede crearse la carpeta; fallo explícito ante errores de migración. Siete nuevas pruebas (1051 acumuladas), compilación y validación portable confirmadas en Windows por el usuario.

- Cierre documental de la issue #23: compilación Windows .NET 10 sin errores ni advertencias; 1044 pruebas correctas, ninguna omitida. Bitbucket Cloud validado con operaciones reales de creación, fusión, rechazo, filtros y conflicto; Server/Data Center implementado y cubierto por pruebas automatizadas, sin validación contra un servidor real. No se ha instalado un servidor para esta validación. La compatibilidad real Server/Data Center queda sin confirmar.

- Issue #23, fase 4.3.1: operaciones PR Server/Data Center (creación, fusión y rechazo), consulta paginada de ramas y control de versión de PR para escrituras. HTTP 409 con diagnóstico y sin reintentos. Base Cloud 4.2.4 validada: 1037 pruebas. Ocho casos sustituyen un caso obsoleto de solo lectura (1044 superadas en Windows, sin errores ni advertencias). Validación contra servidor real no realizada.

- Issue #23, fase 4.2.4: destino main por defecto si existe, conservando elecciones válidas; las escrituras PR Cloud reconocen respuestas HTTP 2xx sin depender del cuerpo y distinguen aceptación de actualización fallida; mensajes de cancelación y conexión sin reintento automático. Base 4.2.3 validada en Windows: 1026 pruebas y ambos temas. Once casos nuevos (1037 previstos); pendiente compilación y validación real.

- Issue #23, fase 4.2.3: contraste visual de botones deshabilitados en Pull Requests Bitbucket para ambos temas, restaurando sus colores originales al habilitarse y respetando alto contraste. Base validada: 1026 pruebas; comprobación visual y compilación pendientes.

- Issue #23, fase 4.2.2: selectores de ramas Cloud paginados, conservación de lista y selección tras errores, bloqueo de escritura hasta actualizar el estado, mensajes habituales en español y acciones de fusión/rechazo solo sobre PR abiertas. Base validada en Windows y Bitbucket Cloud: 1017 pruebas y operaciones reales de creación, fusión y rechazo. Nueve casos nuevos (1026 previstas); pendiente compilación y revisión visual Windows.

- Issue #23, fase 4.2.1: creación de Pull Requests Cloud entre ramas del mismo repositorio, fusión y rechazo con confirmación, actualización de filtros y botones personalizables. No solicita borrar la rama origen. Server/Data Center conserva lectura. Base validada: 1011 pruebas; seis casos nuevos (1017 previstas). Compilación y API real pendientes.

- Corrección adicional: al seleccionar un repositorio local cuya carpeta ha desaparecido de una unidad accesible, se retira su registro y pestaña, se guarda la configuración y se conserva el resto de repositorios. Para rutas no disponibles o sin .git se ofrece retirada manual. Tres pruebas nuevas previstas (1011 acumuladas); pendiente validación Windows.

- Issue #23, fase 4.1.3: persistencia local de la clave del proyecto Cloud por cuenta y espacio de trabajo, incluso sin permiso de listado de proyectos. Guardado al consultar, cambiar de espacio, crear, abrir Pull Requests o cerrar; recuperación por clave o texto manual. Base comunicada: 1003 pruebas correctas; cinco nuevas previstas (1008). Pendiente compilación y validación Windows.

- Issue #23, fase 4.1.2: corregida la consulta Cloud de Pull Requests (pagelen=50 en lugar de 100), manteniendo la paginación y los límites de los demás endpoints. Navegación con ReviewNavigation: oculta Repositorios mientras se consulta PR y lo restaura al cerrar. Base validada: 1000 pruebas; tres casos de regresión nuevos (1003 previstas). Pendiente validación Windows y API real.

- Issue #23, fase 4.1.1: corregida la sugerencia de icono del botón Pull Requests con IconoBtnResumen. Compilación de fase 4.1 correcta en Windows; 999 de 1000 pruebas superadas antes de esta corrección. Pendiente repetir las 1000 pruebas y validar la consulta real.

- Issue #23, fase 4.1: consulta de Pull Requests Cloud y Server/Data Center desde el repositorio seleccionado, filtros por estado, ramas, autor y descripción, paginación y cancelación. Nuevo formulario editable y personalizable. Base validada en Windows: 992 pruebas; ocho nuevas previstas (1000). Pendiente compilación y prueba real. Creación y acciones de escritura pendientes.

- Issue #23, fase 3.2: selector de proyectos Cloud con clave editable, envío explícito del proyecto al crear repositorios, diagnóstico JSON de errores sin token y tres pruebas nuevas (992 previstas). Validada en Windows: 992 pruebas y creación privada Cloud correcta.

- Issue #23, fase 3.1: migración de la consulta Cloud a GET /2.0/user/workspaces tras la retirada de /2.0/workspaces. Lectura del objeto workspace anidado, nombre alternativo mediante slug y pruebas de paginación ajustadas al contrato actual. Diagnóstico HTTP con método y ruta sin credenciales. Base: 989 pruebas correctas; pendiente validación real de la corrección.

- Issue #23, fase 3: gestión de repositorios Bitbucket desde menú Git, espacios Cloud y proyectos Server paginados, filtro local, creación con confirmación y visibilidad privada por defecto, copia de URL HTTPS sin credenciales, apertura web y cancelación. Nuevo formulario con Krypton y botones personalizables. Base validada: 980 pruebas; nueve casos nuevos previstos (989). Pendiente compilación y validación real; Server puede aplicar restricciones propias de visibilidad.

- Issue #23, fase 2: adaptador API Bitbucket Cloud (Basic) y Server/Data Center (Bearer), comprobación de solo lectura, HTTPS sin redirecciones, cancelación y diagnóstico sin secretos. Botón Comprobar editable y personalizable. Base validada en Windows: 969 pruebas; 11 nuevos casos previstos (980 en total). Compilación y conexión real pendientes.

- Issue #23, fase 1.2.5: mostrar y ocultar el token Bitbucket con los iconos existentes del monito, copiar al portapapeles bajo petición y mantener la confirmación de eliminación. Botón Copiar incluido en el catálogo; el monito conserva su función visual. Base validada en Windows: 969 pruebas; nueva compilación pendiente.

- Issue #23, fase 1.2.4: corregidos ocho errores CS1061 al eliminar las propiedades Color2 y ColorStyle no disponibles en PaletteInputControlBackStates de Krypton. Se conserva Color1 y el resto del diseño. Las 969 pruebas pasaron en Windows en la fase 1.2.3; compilación y revisión visual de esta corrección pendientes.

- Issue #23, fase 1.2.3: colores explícitos de los estados de Krypton para los desplegables de rama y Bitbucket, sin superponer el pintor nativo compartido; contorno redondeado completo en botones secundarios. Base validada: 969 pruebas. Compilación y revisión visual de esta corrección pendientes en Windows.

- Issue #23, fase 1.2.2: pulido Fluent de Configuración y Bitbucket; colores del ComboBox nativo alojado en Krypton, campos con borde discreto y foco, botones redondeados e interruptores que conservan la semántica CheckBox. Base validada: 969 pruebas; nueva revisión Windows pendiente.

- Issue #23, fase 1.2.1: corregida la sugerencia del botón «Examinar» de Configuración, reutilizando IconoBtnCarpeta y conservando la variante «Examinar...». Compilación del piloto confirmada en Windows; pendiente repetir las 969 pruebas tras esta corrección y validar visualmente.

- Issue #23, piloto Fluent/Krypton: dependencia Krypton.Toolkit 105.26.7.201, desplegables Krypton en Configuración y Bitbucket, tarjetas de 8 px adaptadas a DPI, iconografía Segoe Fluent Icons con alternativa MDL2 y navegación lateral con indicador de selección. Se conservan los botones WinForms y su personalización. Compilación y validación visual pendientes.

- Issue #23, fase 1.1: centro de configuración con navegación lateral, tarjetas, estado de cambios y sección de integraciones; configuración Bitbucket rediseñada con campos según tipo, icono propio y tema claro/oscuro. Prueba adicional de recurso ICO. Validación visual Windows pendiente.

- Issue #23, fase 1: configuración local Bitbucket Cloud y Server / Data Center, validación HTTPS, credenciales cifradas con DPAPI y diálogo editable desde el diseñador. Conexión API y pruebas Windows pendientes.

## v1.0.7 - 2026-11-27

### Mejoras

- Issue #35, fase 4.2: importación múltiple PNG/ICO, exportación de selección o catálogo completo a ICO original o PNG, nombres originales, gestión de colisiones y resumen por lote. Botones de colores y tres pruebas nuevas de exportación. Validación Windows pendiente.

- Issue #35, fase 4.1: nombre original automático en el catálogo de iconos importados, sin sufijo ni extensión; se conservan las claves existentes. Una prueba adicional de nombres y compatibilidad. Validación Windows pendiente.

- Issue #35, fase 4: importación local de PNG e ICO con validación de tamaño, formato y dimensiones; conversión PNG a ICO multirresolución, vista previa, claves estables y almacenamiento local. Nuevo botón editable en el diseñador. Cuatro pruebas de almacenamiento y validación; compilación y pruebas visuales Windows pendientes.

- Issue #35: iconos de comprobar cambios, importar icono y corregir código incorporados al catálogo y recursos ICO multirresolución. Sugerencias actualizadas y tres casos de prueba adicionales. La importación sigue pendiente de la fase 4.

- Issue #35: diez iconos nuevos incrustados (cinco ventanas y cinco acciones principales), con nombres estables, ICO multirresolución y sugerencias para botones principales. Cinco casos de prueba adicionales; validación Windows pendiente.

- Issue #35, fase 3.2.2: 39 nuevos iconos de acciones (49 en total), con sugerencias para los 189 botones secundarios sin modificar asignaciones existentes. Dos pruebas adicionales; validación Windows pendiente.

- Issue #35, fase 3.2.1: diez iconos de acciones con nombres estables, PNG originales e ICO multirresolución; catálogo integrado y muestras de botones a 16 px.

- Issue #35, fase 3.2: 189 botones secundarios del diseñador (incluida la gráfica de commits), catálogo con nombre de formulario y acción, preferencias independientes y restauración. Se conservan los iconos funcionales de visibilidad de tokens y las muestras del gestor. Tres pruebas nuevas; validación WinForms pendiente.

- Issue #35, fase 3.1: personalización de iconos de ventanas y nueve botones principales mediante el catálogo integrado; claves separadas, restauración individual y persistencia. Tres pruebas nuevas de catálogo e independencia de preferencias. Validada en Windows. Importación pendiente.

- Issue #35: iconos ICO multirresolución para 17 formularios sin icono propio, asignados mediante recursos del diseñador e incorporados al catálogo integrado. La selección personalizada de iconos de ventanas y botones sigue pendiente.

- Gráfica de commits integrada en la ventana principal, con actualización al seleccionar repositorio o finalizar operaciones Git. Acceso exclusivo desde la pestaña para evitar duplicidades en el menú Git.

- Migración a .NET 10 LTS (WinForms y pruebas), System.Management 10.0.0 y ProtectedData 10.0.0 en el proyecto de pruebas, workflows manuales actualizados.

- Issue #35, fase 1: gestor de iconos de menús con búsqueda, filtro, catálogo integrado, vista previa, asignación individual, restauración y persistencia local. La personalización de ventanas, botones e importación queda para fases siguientes.

### Correcciones

- Issue #35: confirmación al cerrar el gestor con cambios pendientes y reaplicación de preferencias al mostrar formularios; pruebas de recursos y detección de cambios. Validación Windows pendiente.

- Issue #36: Commit + Push prepara las rutas seleccionadas mediante un archivo temporal UTF-8 delimitado por NUL, con rutas literales, sin superar el límite de argumentos de Windows. Conserva la cancelación y elimina el temporal en finally. Cuatro pruebas nuevas de regresión; validada en Windows con subida masiva real.

- Ventana principal: las bandas de pestañas oscuras utilizan el fondo de la página activa en lugar del color nativo de TabControl; se repasan sus bordes y se evita el marco 3D claro de la lista de repositorios. Validación visual pendiente.

- Tema oscuro: tratamiento compartido del espacio sobrante en cabeceras de listas, bandas de pestañas, flechas de desplegables y solicitud de barras de título y desplazamiento oscuras. Aplicado también a la ventana principal y gráfica integrada, con restauración del tema nativo al cambiar a claro. Validación visual en Windows pendiente.

- Tema oscuro: rutina compartida para cabeceras y filas de listas, desplegables de selección, texto de botones deshabilitados y solicitud del tema nativo para barras de desplazamiento en los diez formularios revisados. Validación visual en Windows pendiente.

- Issue #35, fase 2.1: asignación explícita del índice de imagen de cada fila y dibujo administrado del icono en modo oscuro. Pendiente de validación visual en Windows.

- Issue #35, fase 2.1: dibujo explícito de las celdas en modo oscuro para conservar el contraste del texto, incluidos los elementos seleccionados; ajuste del ancho al área cliente de la lista. Pendiente de validación visual en Windows.

- Issue #35, fase 2.1: corregida la excepción al ajustar columnas durante la carga de la lista; protección contra reentrada y elementos incompletos. Pendiente de comprobación en Windows.

- Issue #35, fase 2.1: cabecera oscura, ajuste automático de columnas, contraste de acciones deshabilitadas, vista previa compacta y catálogo ampliado. Tema nativo oscuro solicitado para las listas (dependiente de Windows). Validación visual pendiente.

- Eliminada la referencia redundante a ProtectedData del proyecto WinForms para corregir NU1510; conservada en las pruebas net10.0. Validación pendiente en Windows tras eliminar bin/obj anteriores.

- Derivación PBKDF2 mediante API estática, conservando los parámetros y la compatibilidad con tokens antiguos.
- Corregida advertencia CS8604 en preferencias de iconos.

### Pruebas

- 937 pruebas correctas en Windows antes de la fase 3.2, sin errores ni advertencias. Total previsto tras esta fase: 940.

- 930 pruebas correctas y compilación sin errores ni advertencias en .NET 10 antes del ajuste final de las pestañas; pendiente repetir tras dicho ajuste.

- 913 pruebas correctas en .NET 10 según la validación de la fase 2; pendiente repetir compilación y pruebas tras la fase 2.1.

## v1.0.6 - 2026-11-25

### Mejoras

- Issue #33: asistente guiado para publicar proyectos locales en GitHub. Inspección del repositorio, inicialización Git, rama configurable y plantillas `.gitignore` editables para C#, Visual Basic, PHP, Godot y genérica.
- Selección explícita de archivos para el primer commit, avisos de tamaño y posibles secretos, y confirmaciones independientes para commit, creación o conexión de remoto y push.
- Creación de repositorios públicos o privados y conexión de repositorios vacíos de la cuenta autenticada. Primer push verificado sin fuerza ni tags automáticos, con configuración de seguimiento y protección del historial existente.
- Asistente con pasos numerados, recuperación de la última carpeta, indicador de actividad, estados visuales en ambos temas y tres iconos multirresolución incrustados.
- README simplificado; guía anterior conservada como documentación histórica.

### Correcciones

- Issue #34: corregidas las modificaciones involuntarias del diseñador de `FrmAnalizadorCodigo`. Anclaje horizontal de `txtCarpeta` en lugar de `DockStyle.Fill` y conservación de los ajustes de diseño necesarios. Retirado el diagnóstico temporal.
- Eliminados archivos gráficos redundantes tras comprobar la compilación con los recursos incrustados. Conservados los archivos gráficos necesarios.
- Sincronizada la versión 1.0.6 del proyecto, instalador y textos visibles.

### Pruebas

- 910 pruebas correctas en Windows, sin errores ni advertencias de compilación. `git diff --check` correcto tras la limpieza de recursos.
- Publicación real en un repositorio privado de prueba, verificación del primer push y recuperación del estado al reabrir el asistente.
- Temas claro y oscuro e iconos nuevos comprobados visualmente.
- Diseñador de `FrmAnalizadorCodigo` validado sin asterisco, sin solicitud de guardar al cerrar y con F5 sin errores.

## v1.0.5 - 2026-11-25

### Mejoras

- Analizador: filtro combinado por regla y gravedad, umbral inclusivo de complejidad configurable (2–1000), exclusión opcional de `.Designer.cs` en análisis básico y sintaxis C#, y persistencia local de las opciones de análisis. El resumen y CSV conservan todos los hallazgos.

- Analizador: apertura explícita del visor de línea, corrección múltiple de hasta 100 hallazgos del mismo archivo con vista previa y una copia, restauración de la última corrección de la sesión con comprobación de ambos archivos y reanálisis automático.

- Analizador: clasificación orientativa por gravedad, recomendaciones por regla y vista previa de la corrección individual de espacios y tabuladores finales en C# y JSON UTF-8. Confirmación explícita y copia de seguridad junto al archivo; se conservan BOM y finales de línea. El visor de línea existente se mantiene.

- Diagnóstico de Git: código de salida y categoría orientativa en auditoría y CSV, compatible con registros anteriores. Diálogo de error de push con salida estándar y de error, desplazamiento y copia, ocultando patrones comunes de credenciales. No se guarda la salida libre en auditoría.

- Analizador: límite configurable por análisis básico y por linter (0 sin límite de cantidad), progreso indeterminado con contador de archivos, cancelación cooperativa, resumen por regla y exportación CSV completa con protección de fórmulas. Se conservan los límites de tamaño y tiempo.

- Detección de cuerpos C# duplicados mediante Roslyn, dentro de un archivo y entre archivos, con filtro `CS_DUPLICADO`, origen y número de tokens. Ignora comentarios y formato, conserva identificadores y literales; mínimo de cuatro sentencias directas y 30 tokens. Se mantiene la detección de bloques de seis líneas.

- Complejidad ciclomática sintáctica C# mediante Roslyn: umbral inclusivo de 10, métodos de expresión, constructores, accesores y funciones anidadas evaluadas por separado. Se conserva el filtro `COMPLEJIDAD_ALTA`.
- Opción «Estilo JSON» para recuperar avisos de formato y duplicación; por defecto se conserva únicamente la validación sintáctica JSON.

- **Análisis de código (fase 7):** comprobación sintáctica opcional de C# con Roslyn (`CS_SINTAXIS`), limitada a 100 archivos de 1 MB, sin compilación ni ejecución de código. Casilla y filtro propios, con opciones distribuidas en filas independientes. Siete pruebas unitarias añadidas; pendientes de ejecutar en Windows.

- Analizador de código: validación opcional de sintaxis JavaScript (`node --check`) para `.js`, `.mjs` y `.cjs`, sin ejecutar el código, con filtros, límites y aviso si falta Node.js.

- **Análisis de código (fase 5):** linter externo opcional para PHP mediante `php -n -l`, sin ejecutar los scripts. Casilla en la ventana, filtro `PHP_SINTAXIS`, límites de archivos y tiempo, aviso si falta PHP y siete pruebas unitarias nuevas. Se conserva el análisis interno para proyectos sin PHP instalado.

- **Análisis de código (fase 4):** validadores locales de sintaxis JSON y XML, con reglas `JSON_INVALIDO` y `XML_INVALIDO`, línea del error y filtros en WinForms. XML bloquea DTD y recursos externos por seguridad; nueve pruebas unitarias nuevas. No requiere instalar herramientas. Queda pendiente integrar linters externos (C#, PHP, JS/TS).

- **Visor de hallazgos:** números de línea en un margen fijo, sincronizados con el desplazamiento vertical y con resaltado del número de línea seleccionado.

- **Analizador de código:** doble clic sobre un hallazgo para abrir un visor interno de solo lectura, situado en la línea correspondiente. Se comprueba que la ruta permanezca dentro de la carpeta analizada; cinco pruebas nuevas de validación.

- **Análisis de código (fase 3):** detección heurística de métodos C# con complejidad elevada (umbral aproximado de 10 por decisiones y operadores lógicos), disponible en el filtro `COMPLEJIDAD_ALTA`. No se analizan métodos de expresión ni equivale al cálculo de Roslyn; seis pruebas nuevas.

- **Análisis de código (fase 2):** nueva ventana en Herramientas para elegir carpeta, ejecutar el análisis sin bloquear la interfaz, filtrar hallazgos por regla y copiar las entradas seleccionadas. Controles editables desde el diseñador WinForms, con modo claro y oscuro.

- **Análisis de código (Issue #30, fase 1):** motor local para detectar espacios finales, líneas demasiado largas y bloques idénticos de seis líneas, con exclusión de carpetas generadas, límites de lectura y pruebas. La integración con linters queda pendiente.

- **GitHub Issues:** vinculación de commits mediante `Refs #N` y solicitud de cierre con `Fixes #N` al integrar cambios en la rama predeterminada. Cierre automático comprobado con una incidencia de prueba.
- Consulta de incidencias públicas y privadas con autenticación; selector paginado de abiertas, búsqueda local, detalles y enlaces al navegador.
- Gestión de GitHub Issues: publicación, edición y eliminación de comentarios propios; etiquetas, responsables y cierre o reapertura con confirmación.
- **Jira Cloud:** consulta y búsqueda de incidencias mediante filtros y paginación; creación y edición de resumen y descripción, respetando las limitaciones del formato ADF.
- Gestión de estado, responsable, prioridad y etiquetas en Jira; lectura, publicación, edición y eliminación de comentarios propios según permisos.
- Consulta de descripciones y navegación directa entre listado, detalle, edición, gestión y comentarios, conservando filtros y selección cuando es posible.
- Adjuntos Jira: búsqueda por nombre o autor, ordenación por nombre y tamaño, subida, descarga y eliminación individual o múltiple, con validación previa, confirmación y progreso.
- Referencias de incidencias Jira en mensajes de commit mediante `Refs PROY-123`. La referencia no cambia por sí sola el estado de Jira; su vinculación visible depende de la integración Jira–Git.
- **Credenciales:** opción de recordar tokens de GitHub/GitLab y Jira cifrados con Windows DPAPI para el usuario actual.
- Avisos de errores HTTP 401 y 403 que permiten revisar el token manualmente, sin confundir falta de permisos con caducidad confirmada ni sobrescribir tokens válidos tras una consulta fallida.
- Aviso preventivo cuando GitHub comunica que el token caduca en 14 días o menos, tanto en Pull Requests como en GitHub Issues; permite seleccionar el campo para sustituirlo y evita avisos repetidos en la misma ventana.
- Botones para mostrar, ocultar y copiar tokens, con imágenes de monitos e iconos incrustados en los recursos de la aplicación. El token permanece oculto por defecto.
- **Revisiones:** consulta de Pull Requests de GitHub y Merge Requests de GitLab; lectura y publicación confirmada de comentarios y revisiones con los permisos correspondientes.
- Navegación entre ventanas de revisión que restaura el contexto anterior, y mensajes HTTP resumidos sin exponer credenciales.
- **Interfaz:** editor de temas con paletas, imágenes y perfiles; panel lateral redimensionable, consola Git desacoplable y restauración de posición y tamaño de las ventanas.
- **Rendimiento:** caché por repositorio para estado e historial; reintentos limitados de operaciones HTTP GET ante fallos transitorios, respetando cancelación y `Retry-After`.
- **Auditoría Git:** registro local y visor de operaciones con filtros, exportación CSV y diferenciación de las actualizaciones sin cambios.
- **Commit + Push:** selección individual de archivos, incluidos nuevos, borrados y renombrados, antes de preparar el commit.
- Formularios WinForms editables en el diseñador de Visual Studio e iconos integrados en `Properties/Resources.resx` como `byte[]`.

### Correcciones

- Analizador: invalida los resultados al cambiar carpeta u opciones de análisis para impedir exportaciones obsoletas; añade Gravedad al CSV. Se reorganizan las propiedades de los nuevos controles en el diseñador y se reserva la inicialización de ejecución al constructor con argumentos. Eliminados espacios reintroducidos en Apariencia. Validación del diseñador pendiente en Windows.

- Analizador: se separa la configuración de ejecución del constructor y se aplaza hasta OnLoad, con protección en modo diseño y en eventos de selección/tamaño. Se conserva la estructura serializada por Visual Studio y la selección visible de hallazgos. Pendiente de verificar que el diseñador no marque cambios al abrirlo.

- Corrector C#: comparación sintáctica mediante `SyntaxFactory.AreEquivalent` sin trivia, validación de ambos árboles y comprobación de espacios exteriores sin descender en trivia estructurada. Renombrado el método de representación de espacios para evitar CS0108.

- El visor y el corrector utilizan la carpeta del último análisis, no una ruta editada posteriormente. Se invalidan los resultados al aplicar una corrección. Se recupera el recurso del analizador que faltaba en el ZIP, idéntico al registrado en Git.

- Los errores de push ya no dependen únicamente de avisos temporales truncados. La ventana de detalles espera al cierre explícito. La causa del fallo original sigue sin confirmarse.

- Ampliada la fila de progreso del analizador y ajustados los márgenes de Cancelar para evitar recortes; texto deshabilitado con contraste en modo oscuro. Validación visual en Windows pendiente.

- Ajustes del tema oscuro en el analizador: relleno de la última columna, flecha del selector de reglas y contraste del botón de copia deshabilitado; pendientes de validación visual en Windows.

- Dibujo personalizado de las cabeceras de resultados y elementos del selector de reglas para respetar el tema oscuro, conservando el tema claro.

- Separadas las casillas de C#, PHP y JavaScript del selector de filtros para evitar solapamientos incluso al reducir el formulario.

- Corregida la distribución inferior del analizador de código: opciones en una primera fila y botones/resumen en una segunda, sin solapamientos ni desplazamiento horizontal.

- Normalizados los finales de línea según `.gitattributes` para evitar avisos de conversión LF/CRLF al ejecutar comandos Git en Windows.
- Corregida la referencia a `IconosAplicacion` en el visor de hallazgos y el enlace de `RutaHallazgoCodigo` al proyecto de pruebas.
- Sincronizada la versión `1.0.5` del ejecutable, los textos del diseñador y el instalador; GitHub Actions obtiene la versión del archivo de proyecto y rechaza publicaciones con versiones discordantes.
- Corrección de acceso al hilo de interfaz durante las operaciones múltiples de adjuntos Jira y tratamiento de cancelaciones y errores parciales.
- Corrección de solapamientos y alineación de controles en formularios Jira y campos de token; ajuste de las imágenes de los monitos para evitar recortes.
- Mejoras de compatibilidad con el diseñador de Visual Studio mediante formularios parciales, constructores de diseño y controladores de eventos con nombre.
- Protección contra modificaciones indebidas en operaciones Git y contra consultas duplicadas o referencias anteriores al cambiar los datos de una incidencia.
- Clasificación más precisa de errores de autenticación y permisos, sin suponer caducidad ante errores HTTP 403, 404 o 429.
- Mejoras del tratamiento de credenciales y recursos gráficos, evitando mostrar tokens en los mensajes y problemas al editar archivos `.resx`.
- Corrección de caracteres mal codificados en `README.md` y actualización de las referencias de versión de la aplicación a 1.0.5.

### Pruebas

- Validación final en Windows: **858 pruebas superadas**, cero errores y advertencias de compilación, `git diff --check` limpio antes de publicar. La incidencia del asterisco del diseñador sigue abierta por separado. Los resultados inferiores son registros históricos de validaciones intermedias.

- 849 pruebas confirmadas en Windows y diseñador validado sin cambios involuntarios. Seis pruebas nuevas de preferencias, exclusión y umbral; total previsto: 855, pendiente de ejecución.

- Fase de corrección múltiple: 849 pruebas superadas en Windows antes del ajuste del diseñador. Repetición de compilación, pruebas y apertura/cierre del diseñador pendiente.

- Cinco pruebas nuevas para corrección múltiple, rechazo de selecciones inseguras y restauración. Total previsto: 849; pendiente de ejecución en Windows.

- Primera validación del corrector en Windows: 837 de 838 pruebas correctas y una advertencia CS0108. Corregidas ambas incidencias y añadidos seis casos de regresión; 844 pruebas previstas, pendientes de validar.

- 815 pruebas confirmadas en Windows tras la corrección del botón Cancelar; 12 casos nuevos de diagnóstico y auditoría pendientes de ejecución (827 previstos).

- 810 pruebas validadas en Windows, sin errores ni advertencias; cinco casos adicionales de límite, cancelación, resumen y CSV validados posteriormente (815).

- Diez pruebas de duplicación C# incluidas en las 810 validadas.

- Fase 7 validada en Windows: 791 pruebas correctas, cero errores y advertencias, `git diff --check` limpio.
- Fase 8 validada en Windows: 800 pruebas correctas, cero errores y advertencias, `git diff --check` limpio.

- Añadidas siete pruebas para el analizador Roslyn. Requieren ejecutar `dotnet test` en Windows; no se atribuyen como superadas sin ejecución.

- **743 pruebas automatizadas superadas** en Windows, sin errores ni advertencias de compilación, en la validación de esta versión en desarrollo.
- Cobertura de consultas y operaciones HTTP simuladas, autenticación, permisos, protección de tokens, fechas de caducidad, cancelación y tratamiento de errores.
- Pruebas de selección de archivos, incidencias, comentarios, adjuntos, filtrado, ordenación y operaciones Git.
- Comprobación del cierre automático de una incidencia GitHub mediante un commit con `Fixes #N`.
- `dotnet clean`, `dotnet test`, `dotnet build AOUpdate.csproj` y `git diff --check` ejecutados correctamente tras los últimos cambios comunicados.

## v1.0.4 - 2026-11-17

### Mejoras
- Sistema de complementos declarativos: enlaces HTTPS, copiar texto y copiar ruta del repositorio.
- Ventana «Acerca de» rediseñada con versión, créditos y enlaces.
- Notas de GitHub Releases con formato de títulos, listas y código en ambos temas.

## v1.0.3 - 2026-11-16

### Mejoras
- Comprobación de actualizaciones desde GitHub Releases, descarga de instalador con validación SHA-256 y ejecución únicamente tras confirmación (issue #18).
- Interfaz principal con pestañas Cambios, Historial y Consola Git, con historial local y consola por repositorio.
- Estadísticas de commits por autor, actividad mensual y métricas objetivas del historial local (issue #17).
- GitLab: consulta y creación de proyectos mediante la API REST, con token temporal y URL de clonación sin credenciales (issue #16, en pruebas).
- Visor de conflictos Git con comparador de tres versiones y editor de resolución confirmada (issue #15).
- Gráfico visual de commits con nodos y conexiones de ramas/merges dibujados en GDI+ (issue #14).
- Gráfico local de commits con ramas, merges, detalles de SHA y lectura cancelable (issue #14).
- Integración opcional con el menú contextual de Windows (issue #12), activación y eliminación por usuario desde Configuración.
- Gestión de varios repositorios con panel lateral y pestañas, rutas persistentes y cambio seguro entre proyectos.
- Historial independiente de actividad Git por repositorio durante la sesión, recuperado al cambiar de pestaña.
- Notificaciones de operaciones Git, indicador de actividad y estado de sincronización en la barra inferior.
- Gestión de etiquetas Git, stashes, diferencias de archivos, cancelación y atajos de teclado.
- Mejoras en el diseño de formularios WinForms, redimensionado y temas claro y oscuro.

### Correcciones
- Protección ante cambios locales al cambiar de rama o consultar una etiqueta.
- Temas coherentes en las ventanas de operaciones y configuración.
- Pruebas automatizadas de las funciones Git y de gestión de repositorios.

## v1.0.2 - 2026-11-14

### Correcciones
- Ejecución directa de Git sin `cmd.exe` para reducir el riesgo de inyección de comandos.
- Argumentos de rama, URL y mensajes de commit separados de los comandos.
- Tokens protegidos con Windows DPAPI; migración automática desde el cifrado antiguo cuando se pueda descifrar.
- Configuración y logs en `%LOCALAPPDATA%\AOUpdate` con migración desde `Json/` junto al ejecutable.
- GitHub Actions preparado para `main` y versión 1.0.2.
- Eliminación de `App.config` obsoleto de .NET Framework.

## v1.0.1 - 2026-09-30

### Added

- **StatusBar con información en tiempo real**:
  - Fecha y hora actual (se actualiza cada segundo)
  - Nombre del repositorio configurado
  - Versión de la aplicación (se lee automáticamente del archivo de proyecto)
- **Timer para actualización automática**: La fecha/hora se actualiza cada segundo en el StatusBar
- **Forzado de versión explícita**: Agregado `<Version>` y `<Deterministic>` al .csproj para evitar versiones automáticas incorrectas

### Changed

- **Configuración de rama por defecto**: Ahora permite escribir manualmente el nombre de la rama en lugar de limitarse a las opciones predefinidas ("main" y "aolibre")
- El ComboBox de "Rama por defecto" ahora es editable (modo DropDown)
- La información del StatusBar se actualiza automáticamente cuando se cambia la ruta del repositorio
- StatusBar visible en modo claro y oscuro
- Versión actualizada de 1.0.0 a 1.0.1
- Ancho del formulario aumentado de 889px a 950px para acomodar el StatusBar

### Technical Details

- StatusBar con LayoutStyle `HorizontalStackWithOverflow`
- Orden de labels: Versión (derecha, 150px) → Repo (centro, 180px) → Fecha (izquierda, Spring)
- RenderMode del StatusBar configurado a `System` para visibilidad en modo claro
- AssemblyVersion, FileVersion y AssemblyInformationalVersion forzados a 1.0.1

## v1.0 - 2026-02-13

### Added

- **Interfaz gráfica completa** para gestionar repositorios Git desde Windows
- **Operaciones Git principales**:
  - Actualizar repositorio (`git pull`)
  - Comprobar estado y cambios locales (`git status --porcelain`)
  - Ver si estás adelantado/atrasado respecto a `origin`
  - Cambiar de rama (`git checkout`)
  - Ver commits locales respecto a `origin/main`
  - Descartar cambios locales (`git restore .` y `git clean -fd`)
- **Gestión de logs**:
  - Ver logs en la aplicación
  - Limpiar archivo `logs.txt`
- **Sistema de configuración**:
  - Configurar ruta del repositorio
  - Guardar preferencias en `config.json`
- **Personalización visual**:
  - Modo claro/oscuro
  - Iconos modernos opcionales
- **Creación de repositorios GitHub**:
  - Crear repositorio en tu usuario de GitHub desde la app
  - Inicializar Git en una carpeta local
  - Hacer commit inicial y push a GitHub
  - Soporte para repositorios públicos y privados
- **Seguridad mejorada**:
  - Token PAT cifrado con AES-256 + PBKDF2
  - Salt aleatorio por fichero
  - Clave derivada del SID de Windows (no portable entre máquinas/usuarios)
  - Opción "Recordar token" con almacenamiento cifrado local (`configGIT.json`)
- **Integración con el sistema**:
  - Abrir carpetas directamente desde la app
  - Acceso rápido a GitHub en el navegador
- **Build y distribución**:
  - Scripts de compilación e instalador (Inno Setup)
  - GitHub Actions para releases automáticas
  - Soporte para ejecutable single-file y portable

### Technical Details

- **Framework**: .NET 8.0-windows (WinForms)
- **Plataforma**: Windows x64
- **Dependencias**: Git (debe estar instalado y en PATH)
- **Cifrado**: AES-256-CBC con PBKDF2 (100k iteraciones, SHA-256)
- **Configuración**: JSON local (`config.json`, `configGIT.json`)

### Security Notes

- Los tokens se cifran localmente y no se suben al repositorio
- `configGIT.json` está excluido en `.gitignore`
- El cifrado depende del SID de Windows, por lo que no es portable entre máquinas

### Documentation

- Guía de compilación e instalador incluida
- README.md actualizado con todas las funcionalidades
- Scripts para generación de releases automáticas
