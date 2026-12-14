# Revisión de columnas — AOUpdate v1.0.10, Issue #41, fase 2.3.4

Base validada en Windows: 1409 pruebas correctas, cero errores y advertencias (fase 2.3.3.6).

## Inventario

| Formulario | Listados / tablas | Ajuste |
|---|---|---|
| Principal (FrmAOgodot) | Cambios, Historial | Rutina común; actividad incremental |
| GitHub Actions | Workflows, Ejecuciones | Rutina común y rejilla temática |
| GitHub Issues (v1.0.14, #40) | Incidencias | Rutina común; título extensible; validación pendiente |
| GitHub Etiquetas | Etiquetas | Ajuste específico existente |
| GitHub Releases y Tags | Inventario | Ajuste específico + última columna adaptable |
| Git Tags | Tags locales | Ajuste específico existente |
| Solicitudes de revisión | Pull/Merge Requests | Rutina común; título extensible |
| Detalle de revisión | Comentarios/revisiones | Rutina común |
| Auditoría | Operaciones | Rutina común, límite automático de ruta 280 a 96 DPI, Diagnóstico extensible, rejilla temática |
| Stash | Guardados | Rutina común |
| Diff | Archivos | Rutina común |
| Primer commit | Archivos y avisos | Rutina común; conserva casillas de selección |
| Plugins | Catálogo de plugins | Rutina común |
| GitLab | Proyectos | Rutina común; ruta extensible |
| Bitbucket | Repositorios | Rutina común; ruta extensible |
| Bitbucket Pull Requests | Solicitudes | Rutina común |
| Jira | Incidencias (DataGridView) | Rutina común; resumen extensible, ayuda nativa |
| Jira | Adjuntos | Rutina común; archivo extensible |
| Analizador de código | Hallazgos | Rutina común y rejilla temática |
| Gestor de iconos | Destinos personalizables | Rutina común; ubicación extensible |

Total: 20 formularios, 22 listados/tablas de columnas. La galería de iconos (View.Tile), los TreeView, los ComboBox y otros controles sin columnas de datos mantienen su funcionamiento.

## Criterios de la rutina común

- Mide encabezado y celdas de cada página/lote; incluye margen DPI, iconos y casillas en la primera columna.
- Usa el espacio libre sin comprimir otras columnas: si los datos no caben, queda disponible el desplazamiento horizontal. La columna extensible depende del formulario.
- La medida automática está limitada a 1400 píxeles lógicos para textos excepcionalmente largos; se puede ampliar manualmente y consultar el texto recortado. No se limita el contenido de los datos.
- Conserva las anchuras manuales de la rutina común mientras la ventana permanece abierta. Los tres listados específicos mantienen sus reglas previas de recarga y redimensionamiento.
- Al redimensionar se aprovechan las medidas ya calculadas. La actividad Git mide incrementalmente cada línea agregada y vuelve a medir el conjunto al restaurarlo.
- Los ListView nuevos usan la ayuda temática de celdas y su gestión del ciclo de vida. La tabla Jira conserva su propio estilo y usa las ayudas nativas del DataGridView. No se fuerza un nuevo pintor sobre controles especiales.
- GitHub Actions adopta la rejilla temática de Releases/Tags. No se modifican operaciones de borrado, credenciales ni recursos del diseñador.

## Plan histórico de comprobación (fase 2.3.3.1–2.3.3.2)

1. Ejecutar clean, restore, build y test: 1387 pruebas previstas, cero errores y advertencias.
2. Abrir Actions con `scorpio21/pruebas`: revisar los nombres y rutas completos, los dos listados y su rejilla en ambos temas; filtrar y consultar de nuevo. Redimensionar y comprobar scroll horizontal y ayuda al estrechar una columna. Verificar `HobitPc` con contador cero. Los casos 403 se simulan en pruebas, sin modificar tokens.
3. Recorrer los formularios del inventario con datos reales disponibles: columnas de contenido, selección, filtros y paginación, ajuste manual y ToolTips. En Primer commit, comprobar las casillas sin crear un commit de prueba innecesario. En Jira comprobar el resumen y las ayudas de la tabla.
4. Revisar la actividad del formulario principal y la alternancia de tema; ampliar y reducir la ventana. Comprobar que los registros largos se pueden leer y que no se altera la selección ni el historial.
5. Abrir/cerrar en el diseñador y verificar ausencia de asteriscos involuntarios. Confirmar no haber alterado los archivos Designer.cs o resx.
6. No cerrar la Issue #41 hasta validar las comprobaciones pendientes. Mantener las cuatro pruebas finales de instalación/actualización al terminar todas las issues.

## Corrección 2.3.3.1

- Base: `AOUpdate_v1.0.10_Issue41_Fase2.3.3_ColumnasGlobales.zip`, validada en Windows con 1377 pruebas correctas, cero errores y advertencias. El usuario detecta ID, workflow, estado y fechas recortados en Actions pese a la rejilla y ayudas correctas.
- La rutina ya medía tras EndUpdate, pero clasificaba cualquier ColumnWidthChanged externo como ajuste manual, incluidas notificaciones nativas de inicialización. Se elimina esa clasificación indiscriminada: los ListView registran únicamente fin de arrastre y doble clic del separador de su propia cabecera, mediante WM_NOTIFY y estructura NMHDR compatible con x86/x64. Se mide al quedar visible y tras crear/recrear el handle; las anchuras programáticas no se bloquean como manuales. Jira registra cambios durante el gesto de ratón en cabecera. Releases y Tags remotos reutiliza la detección para su columna final; Etiquetas y Git Tags mantienen sus rutinas específicas.
- Se conserva el margen, el límite de textos excepcionales, el desplazamiento horizontal y el ajuste manual. No se modifican Designer.cs, resx, credenciales, operaciones Git ni HTTP. Diez casos adicionales (1387 previstos), incluidos ocho códigos de notificación, un caso de anchuras y una comprobación estática. Sin SDK .NET/WinForms disponible aquí: pendientes compilación, ejecución y confirmación de la causa mediante prueba visual Windows; comprobar Actions, arrastre/doble clic, cambio de tema, filtros, paginación, redimensionamiento y otros listados. Mantener las cuatro pruebas finales de instalación y actualización.


### Validación específica de Auditoría (2.3.3.2)

Comprobar rutas largas, Diagnóstico visible con ancho habitual, desplazamiento horizontal en ventana estrecha, anchura manual, ayudas, filtros y exportación. Revisar cabeceras y desplegables en ambos temas; los selectores de fechas siguen siendo nativos.

### Validación específica del analizador (2.3.3.3)

Comprobar 1393 pruebas previstas, abrir en ambos temas, analizar una carpeta de prueba, verificar la rejilla y ayudas con hallazgos, estrechar y ampliar columnas. Comprobar el indicador en reposo, durante análisis, cancelación y cierre; claro y alto contraste conservan el indicador nativo. Verificar que el diseñador no genera modificaciones.

## Estado de validación a 9 de diciembre de 2026

| Área | Evidencia y pendientes |
|---|---|
| Actions | Captura de 2.3.3.1: nombres, ID, fechas y rejilla correctos en oscuro; repositorio sin workflows validado previamente; HTTP 403 simulado en suite. Pendiente claro, filtros y ajuste manual. |
| Auditoría | Captura de 2.3.3.2: Diagnóstico visible, tema oscuro y rejilla correctos. Pendiente claro, rutas largas, ayudas y exportación. |
| Analizador | Captura de 2.3.3.3: hallazgos, rejilla y botones correctos en oscuro. Pendiente progreso activo, cancelación y claro. |
| Gestor de iconos | Capturas de 2.3.3.6: diseño, temas y ayudas correctos; principal oculto. Pendiente guardado, cierre/cancelación y restauración, ajuste manual y DPI. |
| Etiquetas, Git Tags, Releases y Tags | Validaciones previas de columnas, operaciones y recarga; repetir comprobación de regresión tras ajuste global cuando corresponda. |
| Otros listados del inventario | Pendientes de revisión visual específica tras ajuste global. |

La suite completa pasó 1409/1409 en Windows. No equivale a validar todos los comportamientos visuales. Issue #41 abierta.
