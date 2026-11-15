# Especificación Funcional

## Metadata

- **Épica**: EP004 — Calendario
- **Fuente**: RF 09 — Vista de Planificación y aclaraciones del PO del 2026-11-15
- **Fecha**: 2026-11-15
- **Estado**: Validada por el PO (2026-11-15)

---

## HU-04.2 — Reprogramar tareas desde el calendario

### Descripción

> Como persona usuaria autorizada, quiero mover una tarea a otro día desde el calendario, para cambiar su fecha de vencimiento sin abrir el formulario de edición.

### Precondiciones

- [ ] La persona usuaria tiene una sesión autenticada y acceso a la tarea dentro de su organización.
- [ ] La tarea pertenece a un proyecto que permite modificaciones conforme a RF 15.
- [ ] La persona usuaria es la asignada a la tarea o tiene rol Manager, conforme a RF 09.

### Flujo Principal

1. La persona usuaria visualiza una tarea en la vista semanal o mensual del calendario.
2. La persona usuaria arrastra la tarea a otro día y la suelta.
3. La interfaz refleja de inmediato la fecha propuesta.
4. El servidor valida que la persona usuaria sea la asignada o tenga rol Manager, tanto para el `PATCH` de reprogramación como para cualquier ruta de edición que cambie `DueDate`; si está autorizada, persiste la nueva fecha.
5. Tras confirmarse el guardado, el calendario conserva la tarea en la fecha nueva.

### Flujos Alternativos

**FA-1: La fecha nueva queda fuera del periodo visible**
1. La persona usuaria mueve una tarea a una fecha que no pertenece al periodo que está viendo.
2. Tras guardar, la tarea desaparece de la vista del periodo actual.

**FA-2: Asignar fecha a una tarea sin vencimiento**
1. La persona usuaria asigna una fecha de vencimiento a una tarea que no tenía `DueDate`.
2. La tarea sin `DueDate` no se muestra ni se abre desde el calendario; asignarle una fecha se realiza fuera de este flujo.

**FA-3: Cambiar el vencimiento desde el modal de edición**
1. La persona usuaria hace clic en el día en que aparece la tarea.
2. El sistema abre el modal de edición de la tarea.
3. La persona usuaria puede cambiar la fecha de vencimiento o dejar el campo vacío para quitarla.
4. Después de guardar exitosamente, el calendario vuelve a cargar los datos del periodo y los filtros activos.
5. Si cambia `DueDate`, la tarea aparece en el nuevo día cuando pertenece al periodo visible; si se quita la fecha o queda fuera del periodo, deja de aparecer en esa vista.

### Flujos de Error

**FE-1: Rechazo o error al guardar**
1. El sistema rechaza el cambio o no puede guardarlo.
2. La interfaz revierte la tarea a la fecha original.
3. Si existe un conflicto de edición concurrente, el sistema rechaza el cambio y solicita recargar los datos.
4. Para otros errores de guardado, se muestra el mensaje «Error al guardar».

**FE-2: Persona no autorizada**
1. La persona que intenta mover la tarea no es su asignada ni tiene rol Manager.
2. El servidor rechaza el cambio y no persiste una nueva fecha, tanto por el `PATCH` de reprogramación como por cualquier ruta de edición que cambie `DueDate`. La restricción de la interfaz no sustituye la autorización server-side.

**FE-3: Proyecto archivado**
1. La tarea pertenece a un proyecto archivado.
2. El sistema rechaza el cambio conforme a RF 15 y no modifica la tarea.

### Criterios de Aceptación

- [ ] CA-1: En las vistas semanal y mensual, una persona autorizada puede arrastrar una tarea a otro día para modificar su fecha de vencimiento.
- [ ] CA-2: Al mover una tarea a otro día, se conserva la hora existente de `DueDate`; los demás datos de la tarea permanecen sin cambios.
- [ ] CA-3: La persona asignada o una persona con rol Manager puede reprogramar tareas en cualquiera de los estados disponibles; el servidor aplica esta regla al `PATCH` y a cualquier ruta de edición que cambie `DueDate`. Las demás personas no pueden cambiar la fecha; las restricciones de interfaz no son la autoridad final.
- [ ] CA-4: Si la operación falla, la interfaz revierte la fecha mostrada a la fecha original.
- [ ] CA-5: Una tarea de un proyecto archivado no se puede reprogramar, conforme a RF 15.
- [ ] CA-6: Ante un conflicto de edición concurrente, el cambio se rechaza y se solicita recargar los datos.
- [ ] CA-7: La reprogramación no cambia rutas, permisos ni los datos distintos de `DueDate`.
- [ ] CA-8: Si la fecha nueva queda fuera del periodo visible, la tarea desaparece de la vista actual después de guardar.
- [ ] CA-9: Al hacer clic en el día en que aparece una tarea, se abre el modal de edición y desde allí se puede cambiar su fecha de vencimiento.
- [ ] CA-10: Ante un error de guardado que no sea un conflicto concurrente, se muestra «Error al guardar» y se revierte la fecha mostrada a la original.
- [ ] CA-11: Desde el modal de edición se puede dejar vacío el campo de vencimiento para quitar `DueDate`.
- [ ] CA-12: Después de guardar exitosamente desde el modal, el calendario refresca los datos del periodo y filtros activos. Si cambia `DueDate`, la tarea aparece en el nuevo día cuando corresponde al periodo visible; si se quita `DueDate` o la nueva fecha queda fuera del periodo, deja de aparecer en esa vista.

### Mockups / Referencias Visuales

> No se proporcionó mockup para drag-and-drop ni para el acceso al modal. La referencia funcional procede de RF 09 y de la aclaración del PO del 2026-11-15.

### Dependencias

- **Depende de**: HU-04.1 — consultar el calendario; HU-02.1 — sesión y navegación privada; HU-03.8 — edición de tareas y reglas sobre proyectos archivados.
- **Relacionado con**: RF 03 — gestión de tareas; RF 09 — reprogramación desde calendario; RF 15 — archivado de proyectos.
- **Bloqueada por**: Ninguna.

### Notas del PO

> La reprogramación por drag-and-drop se separa de la visualización y tiene prioridad Should-Have en RF 09. La persona asignada o una persona con rol Manager puede reprogramar tareas en cualquiera de los estados disponibles; el servidor aplica esta autorización al `PATCH` y a cualquier ruta de edición que cambie `DueDate`, y es la autoridad final. Las demás personas no pueden cambiar la fecha. La interfaz aplica una actualización optimista y revierte el cambio si el guardado falla. Se conserva la hora existente de `DueDate`; los cambios de fecha se interpretan en la zona horaria local del dispositivo, de lunes a domingo, conforme a HU-04.1. Los conflictos concurrentes se rechazan y requieren recargar. Si la nueva fecha queda fuera del periodo visible, la tarea desaparece de la vista actual. Al hacer clic en el día en que aparece una tarea, se abre su modal de edición, desde donde se puede cambiar el vencimiento o quitarlo dejando el campo vacío. Después de un guardado exitoso desde el modal, se refrescan los datos del periodo y filtros activos; la tarea aparece en el nuevo día si permanece dentro del periodo y deja de aparecer si se quita `DueDate` o sale del periodo. Un error de guardado muestra «Error al guardar». Las tareas sin `DueDate` no aparecen ni se abren desde el calendario; asignarles una fecha ocurre fuera de este flujo.

### Advertencias de contexto local

> No se encontraron archivos dedicados `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Sí están disponibles y se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md`, `.github/context/database/DB_Module_Workspace.md` y `.github/docs/architecture/Arquitectura_Mycroft.md`; la advertencia se refiere a la ausencia de aquellos archivos dedicados, no a la ausencia total de contexto de base de datos o frontend.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-04.2 | La autorización de la persona asignada o Manager debe ser validada por el servidor para el `PATCH` y cualquier ruta de edición que cambie `DueDate`; la interfaz no es la autoridad final. | Resuelta por el PO el 2026-11-15 |
| — | HU-04.2 | El comportamiento del calendario después de guardar desde el modal debía especificar refresco y visibilidad según periodo, filtros y `DueDate`. | Resuelta por el PO el 2026-11-15 |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-04.2 | Se aclaró que las tareas sin `DueDate` no aparecen ni se abren desde el calendario; asignarles fecha queda fuera de este flujo. | Resuelto |
| — | HU-04.2 | Se confirmó que se quita `DueDate` dejando vacío el campo en el modal de edición. | Resuelto |
| — | HU-04.2 | Faltaba definir la aplicación server-side del permiso y el refresco del calendario tras guardar desde el modal. | Resuelto por el PO el 2026-11-15 |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Cómo se selecciona una tarea sin `DueDate` para asignarle una fecha, dado que no aparece en el calendario? | No se abre ni selecciona desde el calendario; la asignación de fecha ocurre fuera de este flujo. | 2026-11-15 |
| 2 | ¿Se permite quitar una fecha de vencimiento existente? Si sí, ¿cómo? | Sí; desde el modal de edición se deja vacío el campo de fecha. | 2026-11-15 |
| 3 | ¿Qué rutas deben aplicar el permiso de reprogramación? | El servidor permite el cambio únicamente a la persona asignada o a una persona con rol Manager, tanto en el `PATCH` de reprogramación como en cualquier ruta de edición que cambie `DueDate`. La interfaz no es la autoridad final. | 2026-11-15 |
| 4 | ¿Qué debe ocurrir en el calendario después de guardar exitosamente desde el modal? | Refrescar los datos del periodo y filtros activos; mostrar la tarea en el nuevo día si su `DueDate` queda dentro del periodo y dejar de mostrarla si se quita la fecha o sale del periodo. | 2026-11-15 |