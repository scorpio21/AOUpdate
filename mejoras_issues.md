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

### Git sin bloquear la ventana al subir cambios y al crear un repo
- «Commit + Push» consultaba `git status` y el remoto `origin` con una llamada que bloqueaba la ventana y quedaba fuera del control de errores: si Git tardaba la ventana se congelaba, y si Git no estaba en el PATH la aplicación se cerraba. Ahora usa `GitProcessRunner.RunAsync` y un fallo se muestra como «No se pudo consultar el repositorio: …».
- «Crear repo en GitHub» comprueba Git con `GitProcessRunner.RunAsync`; se elimina `EjecutarCmd`, que solo usaba esa comprobación.
- Como la ventana sigue activa mientras Git responde, un segundo clic no abre otro diálogo, y si en ese intervalo se cierra la ventana, empieza otra operación o se cambia de repositorio, la subida no continúa.
- Sin cambios en mensajes, confirmaciones ni operaciones Git. Las consultas del remoto al abrir Releases, Etiquetas, Issues, Actions y Solicitudes de revisión siguen igual (lectura local y rápida).

### Solicitudes de revisión: carga de repositorios en tema oscuro (Issue #59)
- En tema oscuro, «Cargar repositorios» fallaba con «Value does not fall within the expected range»: el pintor de la flecha del desplegable (Issue #49) se enganchaba al `ComboBox` editable mientras creaba su ventana y rompía el autocompletado (`IAutoComplete2.Init`) al rellenar la lista. Ahora ese enganche se hace un instante después de crearse la ventana; la flecha del Issue #49 se conserva.
- Comprobado con el formulario real instanciado en un arnés: antes fallaba el `AddRange` en oscuro, ahora funciona, y el enganche sigue activo. No hay prueba automática: el proyecto de pruebas no carga WinForms y una prueba de texto sobre el código iría contra el Issue #55.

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

### Tema oscuro: menú de la consola (Issue #47)

- El menú contextual de la zona de actividad («Desacoplar Consola Git») usaba los colores del sistema: en tema oscuro salía claro con texto negro. Ahora sigue el tema claro u oscuro, igual que «Ir a la carpeta». Una prueba nueva; comprobado en la app.

### Ventana de actualización: iconos en todos los botones (Issue #48)

- «Descargar e instalar», «Ver en GitHub», «Omitir esta versión», «Cancelar» y «Cerrar»/«Más tarde» llevan icono por defecto, igual que «Buscar». Antes solo tenía icono el botón que se hubiera elegido a mano en el Gestor de iconos. Se pueden cambiar en el Gestor de iconos.
- «Cancelar» y «Cerrar» pasan de 90 a 100 px para que quepan icono y texto («Más tarde»). Siete pruebas nuevas; comprobado en la app.

### Tema oscuro: misma flecha en todos los desplegables (Issue #49)

- En tema oscuro los desplegables editables (por ejemplo «Tag existente o nuevo» y «Rama o SHA de destino» en Crear release, o «Repositorio» en Releases y tags) mostraban la flecha nativa de Windows, distinta de la de los no editables. Ahora todos llevan la misma flecha del tema. Antes solo se hacía con un desplegable concreto, por su nombre. Dos pruebas nuevas; comprobado en la app.

### Pruebas de formularios: segunda tanda (Issue #55)
- La ayuda `Tests/Disenador.cs` entiende también los submenús (`DropDownItems`) y el tipo con el que se crea cada control (por ejemplo `TextBoxMensajeCommit`).
- Pasadas a la ayuda las comprobaciones de diseñador de: menús de Etiquetas e Issues en Herramientas, editor y gestión de Issues, Subir cambios (Enter no sube el commit), menú de la lista de repositorios, desplegables del editor de releases y catálogo de botones del Gestor de iconos.
- Una prueba nueva (1578 en total, cero advertencias). Comprobado que poner `AcceptButton = btnSubir` o quitar Issues del menú Herramientas hace fallar las pruebas, y que un cambio de formato no.

### Pruebas de formularios: leer el diseñador como estructura (Issue #55, primera tanda)
- Nueva ayuda de pruebas `Tests/Disenador.cs`: lee un `*.Designer.cs` con Roslyn y responde por controles, propiedades, contenedor, eventos y elementos de las listas. No le afectan el orden, `this.`, los espacios ni los comentarios. Se probó con los 52 diseñadores del proyecto.
- Pasadas a la ayuda las pruebas del diseñador de Subir cambios (botón Generar), Configuración > IA local, la ventana de actualización y el menú de la consola.
- La conversión entre la opción elegida en los desplegables de formato e idioma y el valor guardado pasa a `OllamaCommitClient` (`Estilos`, `Idiomas`, `Indice`, `Opcion`) y se prueba directamente; Configuración la usa sin copias propias.
- Trece pruebas nuevas (1577 en total, cero advertencias). Comprobado que reducir un botón a 90 px hace fallar su prueba y que un cambio de formato no. El resto de pruebas que leen código como texto se irán cambiando al tocar cada ventana.

### Validación: arranque tras ejecutar como administrador (Issue #53)
- Probado con la v1.0.19 instalada en `C:\Program Files\AOUpdate`: el arranque normal usa AppData y muestra el aviso una sola vez; abrirlo como administrador no crea `Configuracion` junto al ejecutable y el siguiente arranque normal funciona; con una `Configuracion` ya creada en Program Files, arranca desde AppData, copia lo que falta y no sobrescribe `config.json`. Sin cambios de código.

### Generar con IA: formato e idioma del mensaje (Issue #51)
- En **Configurar AOUpdate > IA local** hay dos opciones nuevas: **Formato del mensaje** («Título y viñetas» o «Solo título») e **Idioma** («Español» o «English»). Por defecto, título y viñetas en español, como hasta ahora.
- Las instrucciones al modelo se escriben en el idioma elegido; con «Solo título» se conserva únicamente la primera línea aunque el modelo añada más. El borrador sin IA no cambia.
- Seis pruebas nuevas (1564 en total, cero advertencias); probado en la app con `qwen2.5:7b` («Solo título» + «English» devolvió una sola línea en inglés). Manual (texto, CHM y captura de IA local) actualizado.

### Generar con IA: el mensaje se ve mientras Ollama lo escribe (Issue #50)

- Con Ollama activo, «Generar» ya no deja el cuadro vacío durante la espera: primero indica «Generando con Ollama…» (la primera vez puede tardar mientras se carga el modelo) y después el mensaje aparece a medida que el modelo lo escribe. El cuadro no admite cambios hasta terminar; al acabar se deja el mensaje limpio. Cancelar, el límite de 3 minutos y el paso al borrador sin IA siguen igual.
- La petición usa la respuesta en directo de Ollama (`stream: true`); los errores que llegan a mitad se muestran como motivo. Seis pruebas nuevas (1558 en total, cero advertencias); probado en la app con Ollama real y `qwen2.5:7b`: el texto aparece a medida que se escribe y Cancelar a mitad deja el borrador sin IA. Manual (texto y CHM), capítulo 2, actualizado.

## v1.0.19 - 2026-12-16

### Carpeta sin Git al añadir un repositorio

- Si con Añadir o Archivo > Elegir ruta del repo se elige una carpeta que todavía no tiene Git, AOUpdate ya no se limita a rechazarla: pregunta si se quiere abrir el asistente Publicar proyecto con esa carpeta (No es la respuesta predeterminada).
- El asistente se abre con la carpeta elegida, aunque recordara otra de un uso anterior. Al cerrarlo, la carpeta se añade a la lista si ya tiene Git.
- Tres pruebas nuevas: 1499 pruebas, cero errores y advertencias en Debug y Release. Pendiente de probar en Windows.

### Lista de repositorios: «Ir a la carpeta»

- Clic derecho sobre un repositorio de la lista > «Ir a la carpeta» abre su carpeta en el Explorador sin cambiar el repositorio activo. Si la carpeta ya no existe, la opción aparece desactivada.
- Menú definido en el diseñador, con ToolTip, icono de carpeta y tema claro u oscuro. Dos pruebas nuevas: 1501 pruebas, cero errores y advertencias. Pendiente de probar en Windows.
### Subir cambios: botón «Generar»

- Nuevo botón junto al mensaje del commit. Propone un borrador sin IA a partir de los archivos marcados y de `git diff --numstat`: tipo (feat, fix, docs, test o chore) según los archivos, un título con los archivos de código más cambiados y la lista de archivos nuevos, modificados, renombrados y eliminados con sus líneas (+/-).
- No envía nada fuera del equipo. Si ya hay un mensaje escrito, pide confirmación (No por defecto) antes de reemplazarlo. El título queda seleccionado para retocarlo.
- Un formulario y su `.Designer` cuentan como uno solo en el título, y los archivos nuevos sin seguimiento cuentan sus líneas leyéndolas del disco (texto de hasta 1 MB), ya que `git diff` no los incluye.
- Definido en el diseñador, con icono personalizable, ToolTip y ambos temas. Quince pruebas nuevas: 1516 pruebas, cero errores y advertencias. Probado en Windows.
### Subir cambios: «Generar» con IA local (Ollama)

- Nueva sección **Configurar AOUpdate > IA local**: interruptor «Usar Ollama al pulsar Generar», servidor (por defecto `http://127.0.0.1:11434`; solo se admiten direcciones de este equipo), modelo con **Cargar modelos** (consulta `/api/tags` y propone `qwen2.5:7b`) y **Probar**. Desactivada por defecto.
- Con la opción activa, **Generar** envía a Ollama el borrador sin IA, el `git diff` de los archivos marcados (recortado a 12.000 caracteres) y el principio de los archivos nuevos, y muestra el mensaje redactado. El botón pasa a **Cancelar** mientras genera; límite de 3 minutos. Si Ollama falla (cerrado, modelo ausente, tiempo agotado), avisa del motivo y deja el borrador sin IA.
- Probado con Ollama real y `qwen2.5:7b` en este equipo. Manual: sección «Generar con IA local (Ollama)» del capítulo 2 con los pasos de instalación, configuración, uso y problemas, y dos capturas; capítulo 9 la enlaza. Índice y contenido del CHM actualizados.
- Veintidós pruebas nuevas (cliente de Ollama, sección del diseñador y flujo de cancelación): 1539 pruebas, cero errores y advertencias.
### Tema oscuro: botones desactivados legibles

- Durante una operación Git (por ejemplo al subir un commit) los botones de la barra principal se desactivan. Como llevan icono, el repintado del tema los saltaba y Windows pintaba su texto en gris oscuro, ilegible en tema oscuro. Ahora el tema también repinta los botones con el icono antes del texto: icono atenuado y texto al 60 % del color del tema, legible en claro y oscuro. Dos pruebas nuevas. Probado en Windows al subir un commit.

### Publicación de versiones

- El workflow `build-and-release` comprueba antes de compilar que la cabecera de la versión en el CHANGELOG lleva fecha (`## vX.Y.Z - AAAA-MM-DD`); si dice «En desarrollo», se detiene sin publicar nada.
- La sección de notas se busca por coincidencia exacta (antes «v1.0.1» podía encontrar «v1.0.18»).
- Se publica un solo ZIP portable: el antiguo `win-x64_singlefile.zip` era idéntico a `Portable.zip`.

### Manual

- Capítulo 4: nueva sección «Proyecto nuevo sin Git» con los siete pasos del asistente. Capítulo 1: remite a ella al añadir una carpeta sin Git. Capítulo 2: nueva sección «Generar mensaje de commit» que explica cómo se construye el borrador. Índice y contenido del CHM actualizados.
## v1.0.18 - 2026-12-16

### Icono en la barra de tareas (Issue #45)

- Causa: `ReviewNavigation.Mostrar` oculta a propósito la ventana anterior (también la principal) mientras la siguiente está abierta. Si la siguiente estaba diseñada como diálogo (`ShowInTaskbar = false`), AOUpdate se quedaba sin ningún botón en la barra de tareas. Afectaba a Commit + Push, Cambiar rama, Configuración, Acerca de, Publicar proyecto y Crear repositorio en GitHub.
- Corrección: la ventana siguiente hereda el botón de la anterior oculta. Se conserva la ocultación; si la anterior no tenía botón (diálogo interno sobre una ventana visible) no se añade otro, así que no hay botones duplicados. Cada ventana muestra su icono personalizado. Mismo criterio que ya aplicaba el Gestor de iconos.
- Una prueba de regresión nueva (1481 pruebas), cero errores y advertencias en Debug y Release. Validado en Windows (15-12-2026): las seis ventanas mantienen un único botón con su propio icono; los diálogos internos de Commit + Push no añaden otro botón, Releases y tags sigue con uno solo y tras Windows + D la ventana se recupera desde la barra de tareas.

### Configuración tras ejecutar como administrador

- Antes, si AOUpdate instalado en Program Files se abría una vez como administrador, creaba `Configuracion` junto al ejecutable; en los arranques normales no podía escribir en ella y no llegaba a iniciarse («No se pudo preparar la configuración»). Lo cambiado en la sesión elevada quedaba solo en esa carpeta.
- Ahora, como administrador, no se crea una carpeta portable nueva: se usa AppData, y una instalación portable real la crea en el siguiente arranque normal migrando desde AppData.
- Si la carpeta ya existe sin permiso de escritura y AppData era el almacén alternativo (marca `.migracion-v1`), AOUpdate vuelve a AppData y copia los archivos que falten, sin sobrescribir los existentes. Una instalación portable real en solo lectura sin AppData previa sigue deteniendo el arranque.
- El aviso «No se puede escribir junto al ejecutable…» solo se muestra la primera vez (marca `.aviso-appdata-v1` en AppData); antes salía en cada arranque con la instalación en Program Files.
- Seis pruebas nuevas, cuatro de ellas con carpetas sin permiso de escritura: 1496 pruebas, cero errores y advertencias en Debug y Release. Manual (capítulo 9) actualizado y quitada la marca «en validación» de «Diálogos comunes».

### Aviso de actualización: «Omitir esta versión»

- Nuevo botón en el aviso automático al iniciar. Guarda esa versión en la configuración (`VersionOmitida`) y deja de avisar de ella en los siguientes arranques; si se publica una posterior, el aviso vuelve. «Más tarde» sigue avisando en el siguiente inicio.
- Ayuda > Buscar actualizaciones no tiene en cuenta la versión omitida: siempre muestra la última y permite instalarla.
- Botón definido en el diseñador, oculto fuera del aviso automático y durante la descarga; icono personalizable, ToolTip y ambos temas. Las configuraciones anteriores empiezan sin versión omitida.
- Nueve pruebas nuevas (comparación de versiones, compatibilidad de la configuración y cableado del aviso): 1490 pruebas, cero errores y advertencias en Debug y Release. Manual (capítulo 10) actualizado. Validado en Windows (15-12-2026): el aviso muestra el botón, tras omitir la v1.0.17 no vuelve a avisar al iniciar y Ayuda > Buscar actualizaciones la sigue ofreciendo sin el botón.

## v1.0.17 - 2026-12-15

### Issue #37 — Centro GitHub: creación de releases

- Nuevo editor WinForms accesible desde Herramientas > GitHub — Releases y tags > Crear release. Tag existente o nuevo, rama/SHA editable, título, descripción Markdown con vista previa local, selección y retirada de adjuntos, borrador/preliminar/estable.
- Usa el token habitual (Contents: Write), sin alternar credenciales; consulta el inventario paginado para evitar duplicados. Crea primero un borrador, confirma los adjuntos mediante estado y tamaño, y publica únicamente si la operación anterior ha terminado correctamente. No marca la release como latest ni altera protecciones de borrado existentes. Si falla, no borra automáticamente el borrador ni reintenta escrituras; consultar GitHub antes de repetir. La comprobación no es atómica ante cambios externos simultáneos.
- Registro local de inicio, ID conocido, adjuntos y resultado; no se registran secretos. Controles definidos en Designer.cs, iconos personalizables, ToolTips, ambos temas y ayuda F1. Catálogos de ramas/tags limitados a 10 páginas cada uno, entrada manual disponible; SHA se introduce manualmente.
- Base v1.0.16 publicada: 1464 pruebas correctas, cero errores y advertencias, CHM recompilado; reapertura automática todavía pendiente de prueba real. Ocho casos de regresión nuevos: objetivo 1472, pendientes de ejecución en Windows. Recompilar CHM y validar diseñador y operaciones en repositorio de pruebas antes del cierre de #37.
- Corrección de validación: conservar la longitud del adjunto antes de enviar la petición HTTP (su contenido se libera al terminar); integrar la creación de releases como subsección del capítulo 6 del manual, conservando los diez capítulos. Pruebas iniciales en Windows: 1470/1472, sin advertencias; pendiente repetir tras corregir ambos fallos.
- Validación en Windows (15-12-2026): suite completa 1480/1480 (incluye las 8 pruebas del actualizador), cero errores y advertencias en Debug y Release; CHM recompilado sin errores ni advertencias (22 temas). Pendiente: validar diseñador (`FrmGitHubReleaseEditor`) y operaciones en el repositorio de pruebas antes del cierre de #37.
- Validación funcional en `scorpio21/pruebas` (15-12-2026): release preliminar `v0.0.3-prueba-37` creada desde `main` con un adjunto confirmado (153 bytes, `uploaded`); queda como pre-release y la latest no cambia. Diseñador abierto sin errores. Un segundo intento con el mismo tag se rechaza sin escribir.
- Corrección: el rechazo previo a cualquier escritura (tag duplicado o inventario demasiado extenso) ya no se presenta como «Resultado no confirmado» con aviso de borrador parcial. Ahora indica el ID de la release existente, aclara que no se ha enviado ninguna escritura y mantiene abierto el editor para cambiar el tag. Prueba `DuplicadoNoEscribe` reforzada; total sin cambios: 1480/1480. Comprobado en la app: aviso «Release no creada» con el ID 483154050.
- Corrección visual: durante la creación, desactivar todo el panel rompía el tema oscuro (vista previa y combos de tag y rama en blanco, etiquetas en gris oscuro). Ahora solo se desactivan los botones y la lista «Tipo de publicación»; título y Markdown pasan a solo lectura, los combos editables ignoran el teclado y las etiquetas no se tocan. Al desbloquear se recalcula el estado de «Crear release».
- Validación completa en Windows (15-12-2026): tema oscuro conservado durante la creación, editor abierto tras el aviso de tag duplicado y manual CHM revisado (F1, búsqueda e índice). Issue #37 lista para cerrar.

### Actualizador — credencial habitual caducada (seguimiento de Issue #46)

- Si GitHub rechaza el token habitual con HTTP 401 (caducado o revocado), la consulta de la última Release y la descarga del instalador se repiten una sola vez sin credencial, válido para las Releases públicas de AOUpdate. Antes, el aviso automático al iniciar fallaba en silencio y la búsqueda manual mostraba un error técnico.
- La ventana de actualización antepone a las notas un aviso para renovar el token en Configuración > Seguridad, tanto en la búsqueda manual como en el aviso automático. Si la Release tampoco es accesible sin credencial, se informa del HTTP 401 en lugar de un 404 genérico.
- Sin cambios en la verificación SHA-256, las confirmaciones, DPAPI ni el diseñador. No se usa ninguna otra credencial guardada, y HTTP 403 (permisos o límites) no activa el reintento. Manual (capítulo 10, Manual.txt y cap10.htm) actualizado.
- Ocho pruebas nuevas: siete de comportamiento HTTP con un manejador simulado (401 con y sin token, token válido, 403, repositorio inaccesible, descarga y cabeceras) y una de inspección del cableado en formulario e inicio. Compiladas sin advertencias con nullable activado y desactivado, y verificadas de forma aislada fuera de Windows (28/28 junto con las pruebas existentes del actualizador). Objetivo acumulado: 1480 pruebas. Suite completa en Windows: 1480/1480, sin advertencias; CHM recompilado (15-12-2026).
- Validación real en Windows (15-12-2026): diseñador correcto y temas claro y oscuro correctos. Con un token fine-grained revocado, como el repositorio de AOUpdate es privado, el reintento sin credencial recibe 404 y la ventana muestra el aviso de HTTP 401 con la indicación de renovarlo, en lugar de un 404 genérico. El aviso antepuesto a las notas (Release pública) y los caminos de aviso al iniciar y descarga solo se ejecutan con una Release más nueva; quedan cubiertos por pruebas.
- Actualización real tras publicar (15-12-2026): v1.0.15 instalada en el escritorio → v1.0.17. Aviso automático al iniciar con las notas de la Release, descarga del instalador con SHA-256 verificado, confirmación temática, instalación en la misma carpeta (sin crear `Program Files\AOUpdate`) y configuración conservada (26 archivos idénticos a la copia previa). Tras actualizar, la búsqueda indica v1.0.17 como versión actual. «Más tarde» vuelve a mostrar el aviso en el siguiente arranque; al terminar el instalador, AOUpdate se abre solo en la versión nueva sin solicitud de reinicio (queda validada en real la reapertura de v1.0.16).

## v1.0.16 - 2026-12-14

### Reapertura tras actualizar

- Corregida la exclusión de ejecución posterior en instalaciones silenciosas (`skipifsilent`). Una única entrada postinstall abre el ejecutable instalado con el usuario original, conserva la casilla de inicio manual y evita una segunda solicitud de reinicio por Restart Manager.
- No se cambia la descarga autenticada, SHA-256, DPAPI, los formularios ni la configuración. El inicio posterior depende de una instalación satisfactoria sin reinicio de Windows pendiente. Ejecutar AOUpdate sin elevación para conservar el contexto de usuario.
- Tres pruebas de regresión de configuración del instalador; objetivo 1464 pruebas. Pendiente validar Inno Setup, actualización real v1.0.15 a v1.0.16, una sola instancia, cancelación y configuración. Recompilar CHM antes de publicar.

## v1.0.15 - En desarrollo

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

## 2026-12-14 — v1.0.14 — Issue #40 (validación funcional completada)

- Validación final en Windows comunicada por el usuario el 14 de diciembre de 2026: 1449/1449 pruebas correctas (17 adicionales respecto a v1.0.13), cero errores y advertencias.
- Lista funcional final confirmada (8/8): diseñador sin asterisco, pegado Markdown con saltos de línea, confirmaciones en ambos temas, creación real, refresco y selección automáticos, edición y recuperación de cambios.
- Validación funcional completada. Pendientes: commit/push, publicación de v1.0.14, cierre administrativo de #40 y recompilación del manual CHM en Windows. Sin cambios de código en esta fase documental.

- Gestión directa desde Herramientas > GitHub — Gestión de Issues: abiertas/cerradas, filtro local, búsqueda por número, creación, edición, gestión y comentarios. Usa el token habitual; límite de cinco páginas API.
- Editor con barra Markdown de dos filas, ajuste de línea, iconos personalizables, ToolTips y vista previa local aproximada (sin HTML activo, navegación ni carga remota de imágenes).
- Confirmaciones temáticas con Cancelar predeterminado; actualización automática y selección de la incidencia creada mediante la respuesta del POST, incluso si la consulta posterior devuelve datos antiguos. Normalización LF/CRLF en el editor y envío LF a GitHub.
- Ajuste de columnas, registro de iconos y corrección de asterisco del diseñador conforme al precedente #34: anclaje horizontal de TextBox de una línea, alturas explícitas y registro de iconos fuera del constructor de diseño.
- Edición limitada a título y descripción, comprobación previa del contenido remoto (no atómica), conservación de cambios locales ante error y confirmación de descarte.

<details>
<summary>Historial de implementación y correcciones (estados históricos)</summary>


- Validación previa comunicada: 1446/1446, cero errores y advertencias; diseñador sin asterisco confirmado por el usuario. La Issue de prueba #2 se creó correctamente con Markdown íntegro, pero solo apareció tras pulsar Consultar. Se conserva la respuesta del POST, se incorpora al listado aun si la consulta devuelve datos antiguos y se selecciona automáticamente; si falla la recarga se conserva la incidencia creada. Se reutiliza TextBoxMensajeCommit para normalizar también el pegado LF a CRLF, y el diálogo editable FrmConfirmacionJira recibe una variante temática para crear, guardar y descartar con Cancelar predeterminado. Tres pruebas adicionales (objetivo 1449); pendiente validar compilación, diseñador, pegado, recarga y ambos temas en Windows.


- Validación comunicada en Windows: 1444/1444 pruebas, cero errores y advertencias; acceso directo y ambos temas visibles. Reaparece el asterisco. Según el precedente #34 (6438d06), se sustituye DockStyle.Fill del TextBox de una línea txtTitulo por anclaje horizontal; se normalizan alturas de campos de FrmGitHubIssues a 23 px y se retira el registro de iconos del constructor de diseño de FrmIssueGestion. Hipótesis pendiente de confirmar en Visual Studio; si persiste, seguir protocolo ComponentChanging y DiagnosticoDisenador.ps1.
- Editar contenido pasa a una fila superior independiente en FrmIssueGestion, con altura suficiente; se conserva el acceso directo desde Herramientas. Se convierten saltos LF/CRLF a CRLF al presentar Markdown en TextBox y a LF al enviar a GitHub, conservando líneas vacías y comparación remota. Dos pruebas nuevas; objetivo 1446. Validación funcional, diseñador y CHM pendientes.

- Validación anterior comunicada: 1438/1438 pruebas, cero errores y advertencias. Nuevo acceso directo Herramientas > GitHub — Gestión de Issues: listado de abiertas/cerradas, filtro local, búsqueda por número, creación Markdown, edición, gestión y comentarios. Usa exclusivamente la credencial habitual; no inicia un commit. Listado limitado a cinco páginas API, consulta por número disponible.
- Editor con ajuste de línea, barra de formato en cuadrícula de 2 × 5 sin desplazamiento, geometría explícita en Designer.cs y registro de iconos únicamente en el constructor de ejecución. Pendiente comprobar si desaparece el asterisco involuntario en Visual Studio.
- Seis pruebas adicionales de acceso, listado, creación y diseño (objetivo 1444). Pendientes compilación, ejecución de pruebas, comprobaciones funcionales de ambos formularios y recompilación CHM en Windows.

- Editor de título y descripción desde Gestionar Issue > Editar contenido. Formulario independiente con Designer.cs y resx, barra de formato, texto fuente y vista previa local.
- Markdown básico: negrita, cursiva, encabezados, código, listas, tareas, enlaces e imágenes mediante referencias. Vista previa aproximada, no motor GFM completo: no ejecuta HTML, no navega ni descarga imágenes.
- PATCH limitado a título y descripción, confirmación explícita, comprobación previa del contenido remoto (no atómica), conservación de cambios locales ante error, confirmación al descartar. Usa el token habitual de la consulta.
- Temas y catálogo de iconos existentes, ToolTips y seis pruebas nuevas. Compilación, pruebas completas, diseñador, validación de escritura real y recompilación CHM pendientes. No publicar ni cerrar #40 hasta validar.

</details>

## 2026-12-12 — Issue #46, fase 2.6 (v1.0.13)

- Release v1.0.13 publicada el 12 de diciembre de 2026; instalador, portable y singlefile con digest SHA-256 disponible en GitHub.
- Validación en Windows comunicada por el usuario: 1432/1432 pruebas correctas, cero errores y advertencias; actualización real v1.0.10 → v1.0.11 → v1.0.12 → v1.0.13 en instalación independiente.
- Aviso automático al iniciar, Más tarde (permite continuar y vuelve a avisar al reiniciar), uso sin Internet, descarga autenticada sin HTTP 404, verificación SHA-256, confirmaciones en modo claro y oscuro e instalación silenciosa confirmados.
- Conservación de ambas credenciales GitHub, repositorios, preferencias, temas e iconos personalizados y reinicio sin aviso de versión superior confirmados. Configuración centralizada Debug/Release y diseñador de Visual Studio validados en fases anteriores.
- Validación funcional completada; cierre administrativo de Issue #46 pendiente de commit/push y cierre en GitHub. Sin cambios de código ni de versión en esta fase documental.
- Seguimiento no bloqueante: revisar centrado del diálogo de descarga y recompilar/validar el manual CHM en Windows. Las notas de la release publicada conservan el texto previo a la validación; no se modifica la release en esta fase.

## 2026-12-11 — Issue #46, fase 2.5.3 (v1.0.12)

- Validación Windows (11 de diciembre de 2026): 1432/1432 pruebas correctas, cero errores y advertencias; opción de búsqueda al iniciar revisada en modo claro y oscuro, activación/desactivación y persistencia al reiniciar confirmadas. Búsqueda manual operativa aun con la opción automática desactivada; informa de que no hay una versión superior.
- Pendiente: comprobar diseñador de Visual Studio, aviso automático ante una versión superior, Más tarde, ausencia de red, confirmaciones temáticas de descarga e instalación y actualización real v1.0.11 → v1.0.12 con conservación de preferencias y credenciales. Issue #46 abierta.
- Actualización exclusivamente documental; sin cambios de código ni de pruebas.

## 2026-12-11 — Issue #46, fase 2.5.1 (v1.0.12)

- Base v1.0.11 validada en instalación independiente; actualización v1.0.10 → v1.0.11, SHA-256, tema, repositorios y credenciales GitHub operativos.
- Aviso de actualización al iniciar configurable, sin bloquear la consulta; se reutiliza FrmActualizacion con la release ya consultada. Se aplaza el diálogo si hay operación Git u otra ventana activa y se cancela la consulta al abrir la búsqueda manual o cerrar el principal.
- Dos confirmaciones temáticas con cancelación predeterminada. Se conserva DPAPI, instalación portable y verificación SHA-256. La configuración avanzada conserva propiedades no editadas.
- Pendiente build/test (1432 previstas), revisión del diseñador y pruebas reales claro/oscuro, sin red, sin novedades, opción desactivada, Más tarde y actualización v1.0.11 → v1.0.12. No cerrar Issue #46.

# Mejoras e issues de AOUpdate

## Issue #46 — Fase 2.4.2.2: corrección CS8603

- Validación Windows de la fase 2.4.2.1: compilación principal sin advertencias, 1425/1425 pruebas correctas y una advertencia CS8603 en el proyecto de pruebas. Se habilitan localmente las anotaciones nullable en `Core/RutasConfiguracion.cs` y se declara explícitamente el retorno nullable de `RaizDesarrollo`. No se modifica la lógica, DPAPI ni la configuración portable. Pendiente repetir build y test en Windows y validar Debug/Release y actualización real. Issue #46 abierta.


## Issue #46 — Fase 2.4.2 (10 de diciembre de 2026): configuración centralizada en desarrollo

- Base aportada: v1.0.10 publicada y 1421 pruebas correctas (según validación del usuario). En esta fase se prepara el código de v1.0.11 y el instalador.
- `Core/RutasConfiguracion.cs`: las salidas directas `bin/Debug/net10.0-windows` y `bin/Release/net10.0-windows` del proyecto comparten ahora `<raíz del proyecto>/Configuracion`. Primera ejecución: copia sin sobrescribir los datos existentes del modo actual y después los del otro; se marca la migración para no recuperar credenciales eliminadas posteriormente.
- DPAPI `CurrentUser` permanece intacto: los ficheros cifrados se copian byte a byte; requieren el mismo usuario de Windows. Los ejecutables publicados fuera del árbol de compilación siguen utilizando `<carpeta del ejecutable>/Configuracion`, con respaldo previo en AppData cuando no sea escribible. El instalador sigue excluyendo `Configuracion`.
- Pruebas nuevas: detección Debug/Release, aislamiento de publicación, prioridad del destino y conservación de bytes de credenciales. Pendiente ejecutar `dotnet build` y `dotnet test` en Windows y probar Debug/Release bajo la misma cuenta.
- **No cerrar Issue #46**: pendientes instalación real v1.0.10 en otra ruta, actualización a v1.0.11, comprobación de configuración, credenciales y funcionamiento real, y validación visual. No publicar release ni modificar tokens desde este ZIP.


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

Registro técnico histórico de cambios, fases y validaciones. Las notas de cada fase reflejan su estado en el momento de preparación; consultar la validación posterior para el estado actual.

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

## v1.0.10 — Issue #42, fase 1.4.2b: revisión del diseñador

- Fase 1.4.2b: la fase 1.4.2a fue validada en Windows con 1237/1237 pruebas, sin errores ni advertencias; persistencia del alias AuPrueba y ambos temas confirmados por el usuario. Al abrir FrmConfiguracion en el diseñador aparece un asterisco espontáneo. Según el protocolo de la memoria técnica, se revisó el diseño: FrmConfiguracion usa paneles de posición fija, no TableLayoutPanel, por lo que no procede sustituir DockStyle.Fill. Se normaliza la altura inicial de cuatro TextBox de una línea de Seguridad de 27 a 23 px (altura habitual para Segoe UI 9 y borde estándar) y se reduce de 25 a 21 px la altura de lblMantenimiento, cuyo límite inferior solapaba 2 px con el campo del token. Se conservan las posiciones, anchos, AutoSize nativo, iconos, ToolTips, credenciales, recursos y lógica de ejecución. Es una corrección preventiva de geometría, no una causa demostrada del asterisco. FrmCrearRepoGitHub conserva sus anclajes y su diseño sin cambios hasta observar allí un problema concreto. Pendiente comprobar en Visual Studio apertura/cierre de ambos diseñadores, sin asterisco, y repetir compilación y 1237 pruebas. Si persiste, seguir el protocolo de ComponentChanging y comparar SHA-256 con scripts/DiagnosticoDisenador.ps1. No cerrar #42: quedan pruebas funcionales de credencial separada DPAPI y escritura remota segura. Se mantienen las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.4.2a

- Fase 1.4.2a: corregida la ausencia de la sugerencia de icono para «Guardar nombre del token habitual» en DestinosIconosSecundarios, reutilizando IconoBtnGuardar. La ejecución anterior en Windows obtuvo 1236/1237; se conserva intacta la prueba que detectó el fallo. Pendiente repetir compilación y las 1237 pruebas, además de la validación visual y DPAPI. Sin cambios en Designer ni resx.

## v1.0.10 — Issue #42, fase 1.4.2: nombres de credenciales

- Issue #42, fase 1.4.2: Fase 1.4.1 validada en Windows con 1233 pruebas correctas; consulta del repositorio privado AOUpdate confirmada (93 repositorios verificados, 8 releases, 2 workflows y 5 ejecuciones). El 403 desapareció tras añadir Actions al token fine-grained. Nuevos nombres opcionales para token habitual y separado en Configuración > Seguridad y para el habitual al crear/conectar repositorio. Metadatos DPAPI independientes vinculados a la huella del token, fecha local de almacenamiento cuando se conoce, nombre no asignado y fecha desconocida para credenciales anteriores. Renombrar no reescribe el secreto; el diagnóstico muestra nombre, tipo, fecha y origen. Se conserva el formato original de ambos almacenes. Se cambian dos Designer.cs, se registra el nuevo botón en el catálogo de iconos y se añaden ToolTips. Cuatro pruebas nuevas (1237 previstas); compilación, suite, diseñador, temas y persistencia real pendientes de validar en Windows. Los nombres se introducen manualmente y no acreditan permisos; no se modifican las autorizaciones ni las operaciones de borrado. Pendiente comprobar DPAPI y escritura remota en un repositorio de pruebas; issue #42 abierta. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.4.1: diagnóstico seguro

- Fase 1.3 validada con 1228 pruebas y push confirmado. Fase 1.4.1: diagnóstico de solo lectura HTTP 403/429 mediante categorías cerradas, cabeceras numéricas de límites y origen/tipo de credencial en Configuración. No se muestran cuerpos ni cabeceras libres. Cinco casos nuevos (1233 previstos), pendientes de Windows. La causa del 403 en el repositorio privado AOUpdate sigue sin confirmar; gestor-de-enlaces permite lectura. Nombre persistente del token pendiente de una fase separada. No se cambian permisos, Designer ni borrados. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.3: auditoría y resultados inciertos

- Fase 1.2 validada en Windows: 1225 pruebas correctas, cero errores y advertencias; commit/push confirmado. Fase 1.3: validación de huellas SHA-256, estados y códigos HTTP del historial; aviso explícito de resultados inciertos en historial y Actions; tres pruebas nuevas (1228 previstas), pendientes de Windows. Sin cambios en Designer.cs, resx, permisos ni endpoints. La auditoría local no es resistente a una manipulación que produzca registros sintácticamente válidos. Mantener las cuatro pruebas finales de instalación y actualización tras las siete issues.
- Pendiente validar en Windows y con repositorio de pruebas; issue #42 abierta.

## v1.0.10 — Issue #42, fase 1.2: permisos y filtrado de credenciales

- Base exclusiva: ZIP fase 1.1, 1221/1221 pruebas correctas en Windows, cero errores y advertencias comunicados; commit/push confirmado.
- Se centraliza el ocultamiento literal del token activo y de patrones conocidos en mensajes de excepción de Actions/releases/tags, detalles de borrado e informes de mantenimiento. No garantiza detectar secretos desconocidos o transformados ni sanea historiales antiguos.
- Configuración muestra requisitos orientativos fine-grained de lectura (Actions Read / Contents Read) y escritura (Actions Write / Contents Write). Las consultas públicas pueden ser accesibles sin esos permisos; GET no demuestra escritura. Sin nuevos endpoints ni cambios de autorización.
- Cuatro pruebas nuevas, 1225 previstas. Compilación, suite y comprobación visual/remota pendientes. No se modifican Designer.cs ni resx. Issue #42 abierta; siguiente revisión: fallos de auditoría, resultados inciertos y validación real de permisos.
- Se mantienen las cuatro pruebas obligatorias de instalación y actualización tras las siete issues.

## v1.0.10 — Issue #42, fase 1.1: selección segura de credenciales

- Base: ZIP Fase 0, compilación Windows y 1218/1218 pruebas confirmadas; commit y push comunicados por el usuario.
- `File.Exists` puede devolver false ante errores de acceso. La lectura DPAPI ahora solo permite alternativa ante FileNotFoundException o DirectoryNotFoundException; errores de acceso, formato o cifrado bloquean la operación. La alternativa habitual se evalúa de forma diferida, únicamente si falta el archivo separado. Se aplica a Actions, releases/tags y diagnóstico de Configuración; no modifica la elección explícita de un token escrito para comprobar ni la combinación de catálogos de solo lectura.
- Tres pruebas de regresión adicionales: ruta ocupada por directorio, ausencia real y token separado válido/corrupto en Windows. Total esperado: 1221; no ejecutado en el entorno de preparación. User-Agent de los clientes de mantenimiento actualizado a 1.0.10.
- Sin cambios en Designer.cs, resx, temas, iconos, ToolTips, confirmaciones, endpoints de borrado o auditoría. Pendiente compilación y comprobación en Windows, revisión de sanitización de mensajes y resultados de red, y validación real de permisos. Issue #42 sigue abierta.
- Hito obligatorio al terminar las siete issues: instalación anterior en otra ruta, actualización a última versión publicada, conservación de configuración y credenciales, funcionamiento posterior. No se considera cumplido.

## v1.0.10 — Fase 0: revisión y planificación (2 de diciembre de 2026)

**Base exclusiva:** `AOUpdate(20261202-193449).zip`. Última validación comunicada por el usuario: 1218 pruebas correctas, cero errores y advertencias en Windows (v1.0.9). **Este paquete aún no se ha compilado ni probado en Windows.** Issue #39 confirmada fuera de la lista de abiertas de GitHub. Abiertas: #42, #41, #40, #37, #45, #44 y #24 (7); #37 es agrupadora, por lo que no representa necesariamente una implementación independiente.

### Auditoría de alcance de la issue #42

- **Ya implementado en la base:** mapa orientativo de permisos de Actions y Contents (`GitHubMaintenancePolicy`); token opcional separado cifrado con DPAPI (`GitHubMaintenanceCredentialStore`); diagnóstico de solo lectura y HTTP sin cuerpos (`GitHubMaintenanceRepositoryCheck`); confirmación explícita, registro de inicio/resultado y huellas SHA-256 (`GitHubMaintenanceGuard`); integraciones de limpieza de Actions, releases y tags; pruebas específicas de estos componentes.
- **Ya validado externamente, con alcance limitado:** según la validación del 2/12/2026, consulta con token de solo lectura y rechazo HTTP 403 de dos borrados en un repositorio de pruebas, con recursos conservados. Esto no demuestra exhaustivamente los permisos de todos los tipos de token ni todos los escenarios de red.
- **Pendiente para dar por cerrada #42:** repasar todos los flujos que crean, presentan y registran errores HTTP para evitar exposición de credenciales; comprobar que no se filtran tokens por mensajes, rutas o excepciones; auditar por separado la selección de credencial cuando falla DPAPI; revisar la clasificación de resultados inciertos (timeouts, cancelación tras petición, 5xx); inspeccionar y ampliar pruebas de permisos, cancelación, fallos de auditoría y no repetición de borrados; validación visual en ambos temas y del diseñador. No confundir comprobaciones GET con autorización de escritura.
- **Condición de cierre:** evidencia de compilación y suite completa en Windows, validación de interfaz y operaciones seguras con credenciales acotadas en repositorio de pruebas, documentación actualizada y commit/push desde AOUpdate; después cerrar #42 en GitHub. Nunca escribir tokens de prueba en documentos ni ZIP.

### Hoja de ruta propuesta

1. **Fase 1 — #42 Seguridad (prioridad alta):** revisión completa, correcciones puntuales y pruebas; no sustituir infraestructura estable.
2. **Fase 2 — #41 Etiquetas y listado GitHub:** lectura, creación y edición/borrado protegidos; estados y paginación.
3. **Fase 3 — #40 Editor Markdown:** edición fuente, vista previa inerte sin HTML activo ni carga remota automática; pruebas.
4. **Fase 4 — #37 Centro GitHub:** verificar criterios globales, integrar lo anterior y cerrar la agrupadora cuando proceda.
5. **Fase 5 — #45 Icono en barra de tareas:** investigar antes de tocar código; si la causa es ocultación deliberada del formulario principal, documentar sin modificar comportamiento.
6. **Fase 6 — #44 LaVolpe:** prototipo aislado únicamente después de resolver licencia y compatibilidad; prioridad muy baja.
7. **Fase 7 — #24 Windows Hello:** estudiar compatibilidad y mecanismo de desbloqueo/confirmación; implementar solo con seguridad y pruebas justificadas.

### Hito transversal obligatorio al terminar las siete issues (cualquier versión)

1. Instalar una versión anterior de AOUpdate en **otra ubicación del disco**; documentar ruta, versión inicial y método de instalación.
2. Verificar detección de la última versión publicada y actualización a ella, comprobando versión final y tratamiento de errores.
3. Comparar antes/después la configuración, iconos, preferencias y credenciales DPAPI **sin mostrar secretos**, teniendo en cuenta ámbito de usuario Windows y permisos de carpeta.
4. Reabrir AOUpdate tras actualizar; probar arranque, Git, integraciones pertinentes, ambos temas, diseñador, registros y pruebas automatizadas. No declarar el hito superado sin ejecución real en Windows.

**Normas por fase:** partir del último ZIP completo; no perder funcionalidades; README corto; `mejoras_issues.md` para detalle; CHANGELOG y memoria técnica al día; mantener diseñador y temas, iconos y ToolTips; cero errores, cero advertencias y suite completa verificada **antes** de hacer commit/push desde La Fragata. Entregar ZIP completo de cada fase.

## Validación más reciente — 2 de diciembre de 2026

- Issue #39, fase 2.2.1: compilación correcta y 1218/1218 pruebas superadas en Windows, sin advertencias notificadas. Validación real en `scorpio21/pruebas`: protección de v0.0.2, borrado de v0.0.1 y v0.0.3-beta, ausencia confirmada e historial legible con HTTP 204.
- Fase 2.1.5: 1206 pruebas correctas; navegación, temas, carga automática de repositorios e historial legible confirmados.
- Issue #39, fase 3: validación real de permisos mínimos en `scorpio21/pruebas`, el 2 de diciembre de 2026. Token fine-grained limitado a ese repositorio, Contents de solo lectura y Metadata obligatorio. Consultas de releases y tags correctas.
- Borrado del tag `prueba-seguridad` y de la prerelease `v0.0.4-seguridad`: ambos rechazados por GitHub con HTTP 403. La consulta posterior confirmó que los recursos permanecían intactos; el historial legible y la auditoría original registraron ambos rechazos. También se confirmó la protección del tag asociado a la prerelease.
- Finalizada la prueba, el usuario confirmó que retiró el token temporal de AOUpdate y lo revocó en GitHub. No se incluyen credenciales en esta documentación.
- Validación funcional prevista de #39 completada; pendiente commit/push y cierre formal de la issue en GitHub. La revisión global de #42 se mantiene separada. No se garantiza atomicidad entre la revalidación y el DELETE ni se extrapolan estas pruebas a todas las políticas de GitHub.

## Historial de mejoras y fases

- Issue #39, fase 2.2.1: borrado individual de tags remotos sin release asociada, inventarios completos y revalidación de nombre/SHA tras confirmación, auditoría de inicio y resultado y verificación independiente de ausencia. Nunca se borran releases ni tags locales. Se reutiliza el botón de borrado según el inventario y el historial existente. No hay atomicidad entre la revalidación y DELETE. Fase 2.1.5 validada con 1206 pruebas, navegación, temas, catálogo e historial legible. Doce casos nuevos previstos (1218); compilación y validación real pendientes en Windows.


- Issue #39, fase 2.1.5: el historial de releases y tags utiliza ReviewNavigation.Mostrar para ocultar el formulario anterior y restaurarlo al cerrar, conservando su estado. Sin cambios en consultas, auditoría, diseñador ni operaciones remotas. Fase 2.1.4 validada en Windows con 1206 pruebas correctas y visualización de dos operaciones históricas HTTP 204. Pendiente validar navegación, selector y nuevos informes en Windows.

- Issue #39, fase 2.1.4: carga automática del selector al abrir, autocompletado, combinación paginada de repositorios accesibles con las credenciales de mantenimiento y habitual (solo GET; sin cambiar el token de borrado), aviso de catálogo parcial y botón Historial con informes legibles nuevos y lectura de la auditoría histórica por huellas. Se mantiene la protección del tema durante consultas. Fase 2.1.3 validada con 1201 pruebas y borrados reales de v0.0.1 y v0.0.3-beta en scorpio21/pruebas, conservando los tres tags y v0.0.2 protegida. Cinco pruebas nuevas previstas (1206); pendiente de compilación y validación Windows. Los nombres de objetivos históricos no son recuperables de sus huellas.

- Issue #39, fase 2.1.3: se conserva el fondo de la lista durante consultas y se muestra el repositorio en una etiqueta temática de solo lectura mientras hay una operación activa; las acciones remotas permanecen bloqueadas. Sin cambios en el diseñador ni en la lógica de borrado. Base 2.1.2 validada: 1201 pruebas correctas, cero errores y advertencias. Validación visual y repetición de pruebas pendientes en Windows.

- Issue #39, fase 2.1.2: añadida la sugerencia «Borrar release» con IconoBtnEliminar. Fase 2.1.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas. Validación estática del catálogo completa; compilación y pruebas de esta corrección pendientes.
- Issue #39, fase 2.1.1: registrado btnBorrarRelease en el catálogo de iconos secundarios con IconoBtnEliminar. Fase 2.1 compilada en Windows sin errores ni advertencias; 1200/1201 pruebas correctas (fallo de catálogo). Pruebas completas y validación visual y remota pendientes tras esta corrección.

- Issue #39, fase 2.1: borrado individual de releases con inventario completo, protección de la última estable (incluida la designada por GitHub), releases inmutables, confirmación explícita, revalidación previa, auditoría local y comprobación posterior independiente. Nunca se envía DELETE de tags. Columnas ajustadas y ayuda emergente. Base validada en Windows: 1191 pruebas; diez nuevas previstas (1201). Compilación, pruebas y validación visual y remota pendientes. Tags, borrado masivo e historial visible quedan para fases posteriores.

Issue #39, fase 1.2.1: FrmStash conserva el anclaje horizontal de txtMensaje y corrige su margen vertical (la celda de 34 px dejaba 18 px para un TextBox de 23 px). Se ajusta la posición inicial, se explicita el margen de lblMensaje y se evita inicializar temas y eventos de ejecución en el diseñador. Hipótesis pendiente de validar en Visual Studio; sin cambios en operaciones Git ni pruebas.

- Issue #39, fase 1.2: protección frente a MSB3577. Se excluyen de EmbeddedResource los .resx accidentales de Forms/FrmAOgodot/ (carpeta exclusivamente de clases parciales); se conserva Forms/FrmAOgodot.resx. Se incluyen y asocian cuatro recursos vacíos que Visual Studio había generado para formularios reales. Se amplía la memoria técnica y se añaden dos pruebas de regresión de estructura. La eliminación manual del recurso accidental fue validada en Windows con 1189 pruebas correctas; esta protección preventiva queda pendiente de compilación y prueba real (1191 previstas). Sin cambios en la lógica de releases/tags.

- Issue #39, fase 1.1: revisión de todos los Designer.cs de Forms; sustituido DockStyle.Fill por anclaje horizontal en 17 controles de altura fija dentro de TableLayoutPanel de nueve formularios afectados. Se mantienen los controles multilínea, listas, paneles, márgenes y lógica. Se añade diagnóstico SHA-256 generalizado. Base validada: 1189 pruebas; no se modifican pruebas ni lógica de releases/tags. Hipótesis pendiente de validar en Visual Studio, sin compilación local.

- Issue #39, fase 1: inventario de releases (estable, borrador, prerelease) y tags remotos de solo lectura, con selección de repositorio, paginación y cancelación. Reutiliza credencial de mantenimiento DPAPI y diagnóstico de permisos; sin operaciones DELETE. ToolTips, temas e iconos personalizables. Manual actualizado. Base validada: 1181 pruebas; ocho nuevas previstas (1189). Compilación y validación visual pendientes en Windows. Protección y borrado de releases/tags pendientes de fases posteriores.

- Issue #43, fase 1: mensaje de commit multilínea con Enter, normalización CRLF al pegar y LF al enviar a Git; Ctrl+Enter o Subir solicitan confirmación explícita (No por defecto). Se mantiene la selección de archivos y las referencias GitHub/Jira. Manual actualizado. Base validada: 1175 pruebas; seis casos nuevos (1181 previstos). Compilación, pegado, diseñador y commit real pendientes de validar en Windows. La cancelación de mantenimiento de #38 fue validada por el usuario.

- Fase 1.6.8: acceso directo de configuración mediante engranaje personalizable en la barra superior derecha; orden visual engranaje, selector de tema, separador y Ayuda. Se mantiene Apariencia y el atajo Ctrl+, así como el identificador de icono y el evento existentes. Se elimina el acceso duplicado de Herramientas, se añade ayuda emergente profesional para el engranaje y se actualiza el manual. Base validada: 1173 pruebas; dos pruebas nuevas acumuladas desde 1.6.7 (1175 previstas). Compilación y comportamiento visual pendientes en Windows; cancelación de mantenimiento pendiente.

- Fase 1.6.7: GitHub Actions pasa de Git a Herramientas; se conserva el evento y el identificador del menú. Manual actualizado. Historial persistente validado con 122 eliminaciones confirmadas; cancelación manual pendiente. Base: 1173 pruebas correctas; una prueba nueva prevista (1174). Validación de esta fase pendiente en Windows.

**Manual de usuario:** Ayuda → Manual abre la [guía rápida en español](docs/Manual.txt), integrada en el ejecutable y disponible sin conexión. Incluye las funciones actuales y las precauciones de mantenimiento de GitHub Actions. Ventana con texto de solo lectura, ambos temas, iconos personalizables y ayuda emergente. Base validada en Windows: 1170 pruebas correctas, sin errores ni advertencias; 3 pruebas nuevas previstas (1173). Compilación y revisión visual de esta incorporación pendientes.

Issue #38, fase 1.6.5: la verificación posterior de ejecuciones reintenta inventarios temporalmente incoherentes hasta cinco consultas de solo lectura, sin repetir DELETE ni modificar las protecciones previas. Los informes distinguen confirmación completa, pendientes e inventario no verificable. Se mantienen ProgressBar y ToolTips. Tres pruebas adicionales (1170 previstas); compilación y validación real pendientes en Windows. Historial persistente pendiente de comprobación manual.

Issue #38, fase 1.6.4: ayuda emergente reutilizable con ToolTip.OwnerDraw en las tres ventanas de GitHub Actions, icono actual del botón o alternativo, título en negrita, descripción ajustada, borde y colores claro/oscuro y alto contraste. Escalado según DPI; posición y ajuste a pantalla delegados a Windows, demora de 500 ms. Solo inicialización de ejecución; sin cambios en Designer.cs, resx, pruebas ni lógica de mantenimiento. Base confirmada: 1167 pruebas correctas, cero errores y advertencias. Validación visual, compilación y repetición de pruebas pendientes en Windows; borrado final y cancelación pendientes de validar.

Issue #38, fase 1.6.3: verificación posterior de ejecuciones aceptadas mediante inventario completo (hasta cinco lecturas separadas por dos segundos, sin repetir DELETE); informe distingue aceptadas, ausentes, pendientes y no procesadas. Historial local en Configuracion/historial-actions.txt, accesible desde Historial, con repositorio e identificadores pero sin tokens. ToolTips en las tres ventanas de Actions; quedan pendientes los demás formularios. Se mantienen detención ante fallo, retención y auditoría. Base validada: 1163 pruebas; cuatro nuevas previstas (1167). Borrado de logs: 30 aceptados y 35 ejecuciones conservadas; borrado de ejecuciones quedó en 10 de 35, causa exacta no confirmada sin informe anterior. Validación Windows pendiente.

Issue #38, fase 1.6.2.1: registradas las sugerencias de iconos Cerrar / cancelar y Confirmar borrado, reutilizando los recursos existentes. Base 1.6.2: compilación correcta, 1162/1163 pruebas superadas; repetir las 1163 tras la corrección. Sin cambios en la lógica de borrado.

Issue #38, fase 1.6.2: ambas acciones de borrado abarcan todo el repositorio sin selección de filas ni filtros de rama/workflow/estado; se mantiene antigüedad adicional, mínimo de cinco recientes y protección de activas. La vista previa del borrado integra confirmación explícita Borrar/Cancelar, sin segundo aviso; la simulación independiente sigue siendo de solo lectura. Se conservan progreso, auditoría, revalidación y detención ante fallo. Contadores R/W/E del seleccionado, cola de hasta cinco consultas de repositorios simultáneas, prioridad al seleccionado en la siguiente plaza libre, reutilización en memoria de contadores confirmados hasta recargar y respuestas W/E de un elemento usando total_count. Ante HTTP 401/403/429 se detiene la carga de contadores por prudencia; ? indica desconocido. Base 1.6.1 validada: 1158 pruebas, cero errores y advertencias, vista previa correcta. Cinco casos nuevos (1163 previstos); compilación, pruebas, velocidad, validación visual y borrado real pendientes en Windows.

Issue #38, fase 1.6.1: vista previa con saltos CRLF y formulario principal oculto temporalmente; progreso real por elemento para ejecuciones y logs, contadores de aceptadas/otras/pendientes, cancelación entre operaciones sin cancelar deliberadamente el DELETE en curso, resumen y actualización del listado manteniendo filtros. Se conservan la confirmación, auditoría y verificaciones de retención. Nuevo formulario editable con iconos personalizables. Simulación comprobada por el usuario: 35 ejecuciones, 30 elegibles, cinco protegidas. Se añaden tres pruebas de progreso y cancelación; compilación, 1158 pruebas previstas y validación visual y borrado real pendientes en Windows.

Issue #38, fase 1.5.7: siguiendo el precedente confirmado de la issue #34 (6438d06), se sustituye DockStyle.Fill por anclaje horizontal en 16 TextBox de una línea y ComboBox alojados en TableLayoutPanel de cinco formularios Jira. Se conservan los campos multilínea, los temas, los iconos y las pruebas. Se corrige la comparación SHA-256 por nombre de archivo. Hipótesis pendiente de validar en Visual Studio; no se confirma aún la causa de los demás formularios. Base de fase 1.5.5: 1155 pruebas correctas.

Issue #38, fase 1.5.6: normalización puntual de la distribución de FrmGestionJira según el diff de Visual Studio, recurso vacío asociado a FrmAdjuntosJira y diagnóstico SHA-256 de los formularios Jira antes/después de guardar. No cambia la lógica de ejecución ni la copia de fixtures de pruebas. No se confirma todavía la causa del asterisco recurrente. Compilación y diseñador pendientes de validar en Windows.

Issue #38, fase 1.5.5: protección de inicialización de ejecución en nueve formularios Jira/Bitbucket y del registro/aplicación de iconos personalizados mediante LicenseManager y Site.DesignMode. Se difiere la creación de almacenes de credenciales de Consulta Jira y Configuración Bitbucket hasta superar la protección. No se modifican Designer.cs, resx, proyectos, pruebas ni mantenimiento GitHub. Base comunicada: 1155 pruebas correctas. Hipótesis pendiente de validar en Visual Studio; compilación y pruebas no ejecutadas en el entorno de preparación.

Issue #38, fase 1.5.4 (diagnóstico del diseñador): las pruebas copian los recursos y fuentes de diseñador durante la compilación, en vez de enlazarlos en el árbol del proyecto de pruebas. Se preservan las rutas de fixtures y el código de las pruebas. No se modifica ningún recurso ni formulario. Hipótesis de conflicto de documentos compartidos en Visual Studio; pendiente de confirmar en Windows.

## Referencia técnica del README anterior

**Cliente gráfico de Git para Windows**, desarrollado en C# con .NET 10 y WinForms. Permite gestionar repositorios locales y remotos, revisar cambios y trabajar con GitHub, GitLab y Jira desde una misma aplicación.

Versión: **v1.0.9 (en desarrollo)** · [Descargas oficiales](https://github.com/scorpio21/AOUpdate/releases).

<p align="center"><img src="img/principal.png" alt="Interfaz principal de AOUpdate" width="600" /></p>

El botón de tema situado a la derecha de la barra de menús alterna entre claro y oscuro y conserva la preferencia. El menú Apariencia conserva el gestor de iconos y el editor de color, sin duplicar el cambio de tema.

## Funciones principales

- **Git:** estado, fetch, pull, commit y push con selección de archivos (incluidas selecciones masivas); ramas, tags, stash, historial, gráfica de commits en pestaña, diferencias y resolución de conflictos.
- **GitHub y GitLab:** gestión de repositorios (asistente numerado para publicar proyectos locales en GitHub, con selección de archivos, `.gitignore`, recuperación de la última carpeta, pasos completados, indicador de actividad e iconos propios), consulta y revisión de Pull Requests y Merge Requests; gestión de incidencias GitHub.
- **Jira Cloud:** búsqueda, creación y edición de incidencias, comentarios y adjuntos.
- **Análisis de código:** sintaxis C#, JSON y XML; PHP y JavaScript opcionales; complejidad, duplicados, filtros, CSV y corrección segura de espacios finales en C# y JSON con vista previa y respaldo.
- **Interfaz y seguridad:** temas claro y oscuro, gestor de iconos de menús, ventanas, botones principales y botones secundarios (57 iconos de acciones, importación y exportación múltiple de PNG e ICO con nombres originales, sugerencias para botones principales y secundarios y confirmación de guardado al cerrar), auditoría Git, cancelación de operaciones compatibles y almacenamiento opcional de tokens mediante Windows DPAPI.


En el catálogo de iconos, usa Ctrl o Mayús para seleccionar varios, o Todos/Ninguno. Importar conserva los nombres y permite renombrar u omitir coincidencias; Exportar conserva el nombre del catálogo y permite reemplazar, renombrar u omitir archivos existentes. La exportación PNG se obtiene del ICO almacenado, no del PNG original.

Mantenimiento GitHub (#42): en Configuración → Seguridad puedes introducir un token separado opcional, guardarlo cifrado con DPAPI, comprobarlo mediante una consulta de solo lectura o quitarlo localmente (no se revoca en GitHub). Los tres botones muestran de forma predeterminada los iconos de guardar, comprobar y eliminar y admiten personalización; al restaurar se recupera el icono predeterminado. Estas acciones guardan inmediatamente, de forma independiente del botón Guardar general. Si no hay token separado se podrá usar el habitual; si existe y no se puede leer, debe sustituirse o quitarse explícitamente. Comprobar sin repositorio solo valida la credencial. Introduce opcionalmente propietario/repositorio y pulsa Comprobar para consultar Actions, Releases y Tags mediante GET (una entrada por consulta). El informe diferencia lectura correcta y errores HTTP; los permisos de escritura permanecen sin verificar y no se realiza ningún borrado. Un GET correcto en un repositorio público no prueba permisos de escritura. Las operaciones destructivas de Actions se confirman y auditan desde su formulario; el diagnóstico de Seguridad sigue siendo de solo lectura. Fase 1.2.3: corrección del analizador xUnit en la prueba de iconos, sin cambios funcionales.

GitHub Actions (#38, fase 1.5.1): servicio interno de solo lectura para workflows y ejecuciones, páginas de hasta 100 entradas, filtros de estado, rama y workflow, fechas y conclusión. Desde Herramientas → GitHub — Actions se abre el formulario de mantenimiento: selecciona el repositorio en el catálogo automático (o escribe propietario/repositorio), pulsa Consultar y usa los controles de página y Filtrar. Utiliza la credencial de mantenimiento si existe; si no, el token habitual recordado. El filtro de antigüedad (Todas, 7, 30, 90, 180 o 365 días) se aplica solo a la página cargada, por fecha de creación UTC; las páginas vacías por filtro no impiden seguir paginando. Selecciona filas con Ctrl o Mayús y pulsa Vista previa de limpieza. La selección no se conserva al cambiar de página o filtro. La vista previa de solo lectura excluye ejecuciones no finalizadas, fechas desconocidas/futuras e identificadores inválidos; no acredita permisos de escritura y no ejecuta borrados. Distingue la eliminación de ejecuciones completas y la de sus logs. Los botones deshabilitados aparecen en gris en ambos temas. Borrar ejecuciones y Borrar logs son acciones separadas e irreversibles: muestran el lote exacto, exigen confirmación explícita, vuelven a consultar cada ejecución antes de borrar y registran inicio y resultado mediante la protección de #42. Se detienen ante rechazo, resultado incierto, fallo de auditoría o cancelación; las ejecuciones que ya no son elegibles se excluyen. El resumen indica resultados y elementos sin procesar. Pulsa Consultar para volver a habilitar las acciones. El token classic requiere repo para borrar logs y para borrar ejecuciones privadas; fine-grained requiere Actions Write. No se garantiza atomicidad entre consulta y borrado. Las búsquedas filtradas de GitHub pueden estar limitadas a 1000 resultados.

El catálogo consulta todos los repositorios accesibles al token mediante paginación; si el repositorio Git activo tiene origen github.com, lo preselecciona. Rojo = privado, verde = público; R = releases, W = workflows, E = ejecuciones, ? = contador no confirmado. Los contadores se cargan de forma cancelable y se reutilizan en la ventana; Cargar repositorios los actualiza. No se consulta el contenido de los logs para contarlos. La limpieza de logs y ejecuciones siempre abarca todo el repositorio e ignora los filtros de rama, workflow y estado para calcular la retención global y aplica la antigüedad configurada a las candidatas. Conserva como mínimo las cinco ejecuciones más recientes y todas las activas, incluso fuera de la página visible; se puede aumentar la cantidad. No es necesario seleccionar filas. Si hay 15 ejecuciones completadas y válidas y no hay filtros adicionales, las diez más antiguas serán elegibles; si hay cinco o menos no se borra ninguna. La vista previa se recalcula al pulsar un botón de borrado, permite Borrar o Cancelar, y el inventario se verifica otra vez después de confirmar. Antes de cada DELETE se verifica que aún existan al menos N ejecuciones más recientes. Un inventario incoherente bloquea el borrado. El borrado de logs no elimina las ejecuciones, por lo que su contador no disminuye. No hay garantía atómica ante cambios externos simultáneos.

Configuración utiliza un diseño piloto Fluent con Krypton Toolkit en los desplegables; requiere restaurar el paquete NuGet durante la compilación.

Bitbucket (en desarrollo): Configuración → Configurar Bitbucket permite guardar y eliminar las credenciales locales cifradas. Cloud utiliza correo Atlassian y token API; Server / Data Center utiliza URL HTTPS y token personal. Pulsa Comprobar para consultar la cuenta Cloud o la API de proyectos Server sin guardar credenciales ni modificar repositorios. En Server con acceso anónimo, una respuesta correcta no demuestra que el token sea válido. Menú Git → Bitbucket — Repositorios: consultar espacios/proyectos, filtrar, crear previa confirmación, copiar URL HTTPS y abrir en navegador. Para crear repositorios Cloud se requiere admin:repository:bitbucket además de los permisos de consulta; conserva el token de lectura si no necesitas crear. La clave Cloud introducida o seleccionada se recuerda por cuenta y espacio de trabajo en las preferencias locales, sin guardar tokens en ese archivo. Consulta de Pull Requests disponible desde el repositorio seleccionado (Cloud: 50 por página y navegación que oculta la ventana anterior hasta cerrar); Cloud permite crear PR entre ramas del mismo repositorio (selectores de ramas Cloud paginados), fusionar y rechazar con confirmación y sin solicitar borrar la rama de origen. Requiere read:pullrequest:bitbucket y write:pullrequest:bitbucket, además de permisos del repositorio. Si falla una operación, se conserva la lista y selección y se exige consultar antes de repetir; los errores habituales se explican en español y las acciones sobre PR cerradas se deshabilitan. Los botones deshabilitados de Pull Requests tienen un fondo gris diferenciado en ambos temas. El destino predeterminado es main si existe y se conservan las selecciones válidas. Una respuesta HTTP 2xx indica aceptación de la solicitud, no confirma por sí sola el estado final; la consulta posterior actualiza la lista. Si no se confirma la operación o falla la actualización, consulta antes de repetirla. Server/Data Center incorpora consulta paginada de ramas y creación de PR en el mismo repositorio, fusión y rechazo mediante la versión de PR consultada; si falta la versión se bloquean estas dos acciones. Los conflictos HTTP 409 requieren actualizar el estado. No se reintentan escrituras automáticamente. Requiere token personal con permisos de repositorio adecuados; validación contra servidor real no realizada. Bitbucket Cloud se ha validado con operaciones reales de Pull Requests; la fase 4.3.1 superó 1044 pruebas automatizadas en Windows .NET 10 sin errores ni advertencias. La compatibilidad real de Server/Data Center no está confirmada.

Si se selecciona un repositorio local cuya carpeta ya no existe en una unidad accesible, AOUpdate retira su registro de la lista sin borrar archivos. Para otras rutas no disponibles solicita confirmación.

## Instalación y uso

1. Instala [Git para Windows](https://git-scm.com/download/win) y asegúrate de que esté disponible en PATH.
2. Descarga el instalador o la versión portable desde [GitHub Releases](https://github.com/scorpio21/AOUpdate/releases).
3. Abre AOUpdate y selecciona un repositorio local. Configura las credenciales únicamente para los servicios que utilices.

Requisitos: Windows 10/11 x64. Las distribuciones autónomas incluyen .NET 10. PHP y Node.js solo son necesarios para sus linters opcionales. Las integraciones remotas requieren credenciales y permisos adecuados.

### Configuración portable

Al iniciar, AOUpdate crea `Configuracion` junto a `AOUpdate.exe` (en depuración, bajo `bin/Debug/net10.0-windows`). Migra una sola vez los datos conocidos de `%LOCALAPPDATA%/AOUpdate` y los dos JSON históricos, sin sobrescribir datos portables ni borrar el origen. Incluye credenciales cifradas, preferencias, repositorios, temas, iconos, plugins, caché y auditoría. El marcador `.migracion-v1` evita recuperar datos eliminados posteriormente. Si no puede crear la carpeta junto al ejecutable (por ejemplo, Program Files), avisa y mantiene AppData; si una carpeta portable existente no admite escritura o falla la migración, detiene el arranque. No ejecutar como administrador para evitar estas restricciones. Copia la carpeta con el ejecutable al actualizar una distribución portable; no la publiques ni la subas a Git. DPAPI conserva el ámbito del usuario Windows: en otro equipo o usuario puede ser necesario volver a introducir credenciales. Los archivos que referencian rutas externas pueden requerir ajustar esas rutas al mover el programa. No borres la copia antigua hasta verificar la migración; contiene datos privados históricos.

### Mantenimiento GitHub (issue #42)

Fase 1.4: base reutilizable `GitHubMaintenanceGuard` para presentar repositorio, operación, objetivo y consecuencia antes de confirmar. Registra inicio y resultado en `Configuracion/auditoria-mantenimiento.jsonl` (o directorio efectivo de configuración), con huellas de repositorio y objetivo, sin guardar tokens, URLs, cuerpos HTTP ni excepciones. Si no se puede registrar el inicio, bloquea la acción; si falla el registro final, devuelve esa limitación. Un resultado aceptado HTTP no equivale a estado remoto verificado. Las futuras pantallas deben integrar esta base y las protecciones específicas de cada tipo de recurso. No se incluyen endpoints de escritura ni botones de borrado en esta fase. Las pruebas emplean ejecutores simulados.

Fase 1.1: base de permisos mínimos para tokens fine-grained: Actions Read para consultar, Actions Write para borrar ejecuciones o logs; Contents Read para consultar releases y tags, Contents Write para eliminarlos. GitHub determina el acceso efectivo según repositorio, políticas y permisos. HTTP 403 no prueba caducidad; HTTP 404 puede ocultar recursos privados. No se habilitan todavía operaciones destructivas ni credencial separada. La base de diagnóstico usa solo el estado HTTP y la revisión de PR oculta el token conocido antes de truncar el mensaje.

## Desarrollo

Requiere Visual Studio 2026 (18.0 o superior) con desarrollo de escritorio .NET y SDK .NET 10.

```powershell
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate
dotnet restore
dotnet build AOUpdate.csproj
dotnet test Tests/AOUpdate.Tests.csproj
```

Los formularios se editan desde el diseñador WinForms. Los workflows `build-and-test` y `build-and-release` son manuales.

## Documentación y soporte

- [Historial de versiones](CHANGELOG.md)
- [Guía detallada de v1.0.5 (archivo histórico)](docs/historico/README-v1.0.5.md)
- [Incidencias y sugerencias](https://github.com/scorpio21/AOUpdate/issues)

### Iconos personalizados
En Apariencia > Gestor de iconos, pulsa **Importar icono**, selecciona un PNG o ICO (hasta 8 MB), elige una ubicación, pulsa **Cambiar icono** y **Aplicar**. Se utiliza automáticamente el nombre original sin extensión como nombre del catálogo; no hay diálogo adicional de guardado. Los PNG se convierten a ICO multirresolución; las copias se guardan en `%LOCALAPPDATA%/AOUpdate/iconos-importados`, sin depender del archivo original. Restaurar un icono elimina su asignación, no la copia importada.

Configuración: navegación por secciones; Bitbucket se encuentra en Integraciones. Las credenciales se guardan de forma independiente, con comprobación de conexión disponible.

Bitbucket Cloud: para listar proyectos se requiere `read:project:bitbucket`; alternativamente introduce la clave del proyecto manualmente. La creación requiere `admin:repository:bitbucket`.

### Diagnóstico del diseñador WinForms

La fase 1.5.3 explicita las asociaciones de formularios, Designer.cs y recursos .resx existentes y clasifica los parciales de FrmAOgodot como código. No distribuye AOUpdate.csproj.user. Si el diseñador devuelve HRESULT E_FAIL al cargar recursos, cerrar Visual Studio, renombrar el archivo AOUpdate.csproj.user local (si existe), limpiar .vs y probar desde una copia local en C: sin copiar Configuracion. No se ha confirmado la causa del error COM ni la apertura del diseñador en Windows.

## Issue #41 — Fase 2.2.14 (7 de diciembre de 2026)

- Base 2.2.13 validada con 1312 pruebas, cero errores y advertencias; rama de prueba publicada y PR #1 consultada en AOUpdate. Sin cambios remotos en esta fase.
- Revisión de cambios carga el catálogo GitHub paginado al abrir, permite recargar, autocompletar y seleccionar repositorios públicos (verde) y privados (rojo), y preselecciona el origen GitHub del repositorio local activo. Conserva entrada manual y credencial independiente para GitLab. Se usa el PAT de la consulta sin recurrir al respaldo, se cancela la carga y se invalidan resultados al cambiar filtros o credencial.
- Confirmación de publicación de rama con tema, iconos personalizables y ayudas; Cancelar es el foco y acción predeterminada. Se mantiene la publicación sin force push. Los controles nuevos se construyen en ejecución, sin modificar Designer.cs ni resx.
- Cuatro casos de prueba nuevos (1316 previstas). Pendientes compilación y suite Windows, ambos temas, catálogo y cambio de proveedor, cancelación, personalización y diseñador. Mantener las cuatro pruebas finales de instalación y actualización.


## Issue #37 — Ampliación acordada (pendiente)

Creación de releases desde AOUpdate: ampliación implementada en v1.0.17; pendiente de validación en Windows y cierre de #37.
