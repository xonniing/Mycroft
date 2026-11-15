# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO del 2026-11-14
- **Fecha**: 2026-11-14
- **Estado**: Validada por el PO (2026-11-14)

---

## HU-03.8 — Edición de tareas y trazabilidad de actualizaciones

### Descripción

> Como persona usuaria autorizada, quiero editar una tarea existente con los mismos campos que se ofrecen al crearla, para mantener sus datos actualizados y consultar el cambio en el historial y la actividad.

### Precondiciones

- [ ] La persona usuaria tiene una sesión autenticada y acceso a la tarea dentro de su organización.
- [ ] La tarea existe y no está eliminada.
- [ ] La acción de edición está disponible desde la fila de la tarea.

### Flujo Principal

1. La persona usuaria selecciona «Editar» en una tarea.
2. La aplicación abre el formulario de edición asociado a esa tarea y carga sus valores actuales.
3. El formulario permite editar los mismos campos que el formulario actual de creación: título, descripción, horas estimadas, proyecto y estado; el motivo se solicita cuando el estado es «Bloqueada».
4. La persona usuaria modifica uno o más valores y guarda la tarea.
5. El sistema valida los datos y guarda los cambios permitidos, aplicando las reglas de transición del Kanban si cambia el estado.
6. El sistema actualiza la fecha de última modificación de la tarea (`UpdatedAt`) con la fecha y hora UTC.
7. El cambio queda reflejado en el historial de la tarea y en la actividad reciente: una edición sin cambio de estado registra «Tarea actualizada»; si también cambia el estado, registra un único evento de transición que incluye todos los campos modificados.
8. La interfaz confirma el guardado y presenta los valores actualizados.

### Flujos Alternativos

**FA-1: No se modifican valores**
1. La persona usuaria abre el formulario y guarda sin cambiar ningún campo.
2. El sistema no persiste cambios, no modifica `UpdatedAt` y no crea eventos.

**FA-2: La tarea queda Bloqueada**
1. La persona usuaria selecciona el estado «Bloqueada».
2. El formulario solicita el motivo conforme a las reglas vigentes del Kanban.
3. El sistema guarda el motivo con el cambio y lo incluye en el evento de transición.

**FA-3: El estado cambia junto con otros campos**
1. La persona usuaria modifica el estado y uno o más campos adicionales.
2. El sistema aplica las reglas vigentes de transición y crea un único evento de transición que detalla todos los campos modificados.

**FA-4: Cambia el motivo de una tarea que ya está Bloqueada**
1. La persona usuaria modifica el motivo sin cambiar el estado Bloqueada.
2. El sistema guarda el motivo como parte de la edición y crea un evento «Tarea actualizada» con el motivo anterior y el nuevo.

### Flujos de Error

**FE-1: Datos no válidos**
1. Uno o más valores no cumplen las reglas de validación vigentes.
2. El sistema impide el guardado, señala los campos afectados y conserva los valores introducidos.

**FE-2: Tarea no disponible**
1. La tarea deja de existir, se elimina o no está disponible para la persona usuaria antes de guardar.
2. El sistema informa que no se pudo actualizar y no registra la operación como una edición exitosa.

**FE-3: Error al guardar**
1. La operación de actualización falla.
2. La interfaz informa el fallo y no presenta los cambios como guardados.
3. No se muestra un evento de edición que indique que el guardado tuvo éxito.

**FE-4: Conflicto de edición concurrente**
1. La tarea cambia después de que la persona usuaria cargó el formulario.
2. El sistema rechaza el guardado para evitar sobrescribir el cambio más reciente, informa del conflicto y permite recargar los valores actuales.

**FE-5: Proyecto archivado**
1. La persona usuaria intenta guardar cambios en una tarea cuyo proyecto está archivado.
2. El sistema rechaza la actualización con `409 Conflict` y muestra «Este proyecto está archivado y no admite modificaciones».
3. La misma respuesta se aplica si intenta cambiar el estado de una tarea archivada desde el Kanban.

### Criterios de Aceptación

- [ ] CA-1: Desde la acción «Editar» se abre el formulario correspondiente a la tarea seleccionada.
- [ ] CA-2: El formulario carga los valores actuales de título, descripción, horas estimadas, proyecto y estado; el motivo se carga y se presenta cuando corresponda al estado «Bloqueada».
- [ ] CA-3: Se pueden editar los mismos campos ofrecidos por el formulario actual de creación, sin incorporar campos adicionales por inferencia.
- [ ] CA-4: Se conservan las reglas de validación vigentes para los campos compartidos con creación, incluido el motivo requerido para el estado «Bloqueada» y su límite de 255 caracteres.
- [ ] CA-5: Un guardado válido con cambios efectivos persiste los valores modificados y actualiza `UpdatedAt` con la fecha y hora UTC de la modificación.
- [ ] CA-6: Cada edición guardada correctamente se refleja tanto en el historial de la tarea como en la actividad reciente de la Home; no se crean eventos si no hay cambios efectivos.
- [ ] CA-7: Una edición que no cambia el estado crea un evento «Tarea actualizada»; esto incluye cambiar el motivo de una tarea que permanece Bloqueada. Si el estado también cambia, se crea un único evento de transición. El evento muestra actor, fecha y campos modificados con sus valores anterior y nuevo.
- [ ] CA-8: Las lecturas y escrituras respetan la organización autenticada y las reglas de acceso vigentes; no se acepta del cliente una organización distinta.
- [ ] CA-9: Si la validación o el guardado falla, los cambios no se presentan como persistidos ni como una edición exitosa en historial/actividad.
- [ ] CA-10: Si cambia el estado, la edición aplica las reglas vigentes del Kanban, incluido el motivo requerido para «Bloqueada» y el comportamiento actual de `ClosedAt`; una edición concurrente se rechaza y permite recargar los valores actuales.
- [ ] CA-11: La edición no altera las reglas de creación de tareas ni el borrado lógico.
- [ ] CA-12: El servidor impide editar tareas cuyo proyecto está archivado; responde `409 Conflict`, la interfaz muestra «Este proyecto está archivado y no admite modificaciones», y no se modifica la tarea, `UpdatedAt` ni se crean eventos.
- [ ] CA-13: El endpoint actual de cambio de estado del Kanban también impide cambiar tareas cuyo proyecto está archivado; responde `409 Conflict` y no modifica la tarea ni crea eventos. El cliente muestra el mismo aviso de proyecto archivado.

### Mockups / Referencias Visuales

> Reutilizar como referencia los campos y las reglas visibles del formulario actual «Nueva tarea». No se proporcionó un diseño específico para el formulario de edición.

### Dependencias

- **Depende de**: HU-02.3 — grid y creación de tareas; HU-02.2 — actividad reciente; HU-02.6 — estados de tareas e historial; HU-03.6 — estado inicial y motivo de bloqueo; HU-03.7 — acción de edición desde el grid.
- **Relacionado con**: RF 03 — gestión de tareas; RF 06 — auditoría y actividad; RF 08 — grid de tareas; RF 15 — archivado de proyectos y modo de solo lectura; `.github/context/database/DB_Module_Workspace.md` para `Tasks.UpdatedAt`.
- **Bloqueada por**: Ninguna.

### Notas del PO

> La edición debe permitir los mismos campos que la creación, cargar sus valores actuales, actualizar `UpdatedAt` únicamente ante cambios efectivos y reflejarse tanto en el historial como en la actividad. Se conservan permisos y visibilidad actuales de la acción Editar. Los cambios de estado aplican las reglas del Kanban. Si una edición cambia el estado, se registra un único evento de transición que incluye el detalle de todos los campos modificados; si no cambia el estado, se registra «Tarea actualizada», incluido el cambio del motivo de una tarea que permanece Bloqueada. Guardar sin cambios no actualiza la fecha ni genera eventos. Los conflictos concurrentes se rechazan para evitar sobrescrituras y se permite recargar el estado actual. Conforme a RF15, las ediciones y los cambios de estado de una tarea en proyecto archivado se rechazan con `409 Conflict`, sin mutación ni eventos, y muestran «Este proyecto está archivado y no admite modificaciones». «updateAd» se confirma como `UpdatedAt`.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.8 | Permisos, reglas de transición, evento, guardado sin cambios, concurrencia, proyectos archivados, aplicación de RF15 al Kanban y significado de «updateAd» fueron aclarados por el PO el 2026-11-14. | Resueltas |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-03.8 | El contrato y el formulario actuales de creación contienen título, descripción, horas estimadas, proyecto, estado y motivo condicional; el grid no expone todos esos valores para precargar el formulario. | 🟡 Se necesita definir cómo obtener todos los datos actuales al editar. |
| 2 | HU-03.8 | El modelo actual no contempla una acción general de edición ni detalle de otros campos en una transición. Historial y feed deben ampliarse para presentar el evento conforme a CA-7, incluyendo el motivo vigente cuando se edita una tarea que permanece Bloqueada. | 🟡 Trabajo técnico requerido en la descomposición. |
| 3 | HU-03.8 | La respuesta del grid no contiene todos los valores necesarios para precargar el formulario de edición. | 🟡 Debe definirse cómo recuperar los datos completos de la tarea. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | No quedan preguntas funcionales pendientes tras las respuestas del PO del 2026-11-14. | 2026-11-14 |