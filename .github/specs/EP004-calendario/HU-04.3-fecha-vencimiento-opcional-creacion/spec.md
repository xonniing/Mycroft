# Especificación Funcional

## Metadata

- **Épica**: EP004 — Calendario
- **Fuente**: Aclaración del PO del 2026-11-15; HU-02.3 — Grid de tareas y creación rápida; RF 03
- **Fecha**: 2026-11-15
- **Estado**: Validada por el PO (2026-11-15)

---

## HU-04.3 — Fecha de vencimiento opcional al crear tareas

### Descripción

> Como persona usuaria autenticada, quiero poder indicar o quitar opcionalmente la fecha de vencimiento en los formularios de creación y edición de tareas, para mantener su planificación actualizada sin que la fecha sea obligatoria.

### Precondiciones

- [ ] La persona usuaria tiene una sesión autenticada.
- [ ] La persona usuaria puede acceder a un formulario de creación o edición de tareas.

### Flujo Principal

1. La persona usuaria abre cualquier formulario para crear o editar una tarea.
2. Completa o actualiza los campos obligatorios vigentes.
3. Opcionalmente indica una fecha de vencimiento.
4. Envía el formulario y el sistema crea o actualiza la tarea.
5. Si indicó una fecha, esta queda asociada a `DueDate` a las 00:00:00; si la dejó vacía, la tarea queda sin `DueDate`.

### Flujos Alternativos

**FA-1: Crear sin fecha de vencimiento**
1. La persona usuaria deja vacío el campo de fecha de vencimiento.
2. El sistema permite crear la tarea si los demás campos obligatorios son válidos.

**FA-2: Quitar una fecha de vencimiento existente**
1. La persona usuaria edita una tarea que tiene fecha de vencimiento.
2. Deja vacío el campo de fecha y guarda el formulario.
3. El sistema elimina el valor de `DueDate` de la tarea.

### Flujos de Error

**FE-1: Error de validación o guardado**
1. Se aplican las validaciones y el manejo de errores definidos en HU-02.3 para creación y HU-03.8 para edición.
2. La ausencia de fecha de vencimiento no se trata como un error.

### Criterios de Aceptación

- [ ] CA-1: La fecha de vencimiento es opcional en todos los formularios de creación y edición de tareas.
- [ ] CA-2: Si se proporciona una fecha, se guarda en `DueDate` con la hora `00:00:00`.
- [ ] CA-3: Si no se proporciona una fecha al crear una tarea, esta se crea sin `DueDate` y se mantienen las demás validaciones del formulario correspondiente.
- [ ] CA-4: Si se deja vacío el campo al editar una tarea, se elimina su `DueDate` y se mantienen las demás validaciones del formulario correspondiente.
- [ ] CA-5: Las tareas sin `DueDate` no aparecen en el calendario, conforme a HU-04.1.

### Mockups / Referencias Visuales

> No se proporcionó mockup. El campo se incorpora a todos los formularios existentes de creación y edición de tareas.

### Dependencias

- **Depende de**: HU-02.3 — Grid de tareas y creación rápida; HU-03.8 — edición de tareas.
- **Relacionado con**: HU-04.1 — Consultar el calendario; RF 03 — gestión de tareas; `.github/context/database/DB_Module_Workspace.md` para `Tasks.DueDate` nullable.
- **Bloqueada por**: Ninguna.

### Notas del PO

> El PO confirmó que la fecha de vencimiento es opcional en todos los formularios de creación y edición, y que la hora guardada es `00:00:00`. `Tasks.DueDate` está documentado como nullable. Las tareas sin `DueDate` no aparecen en el calendario, conforme a HU-04.1.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-04.3 | El PO confirmó que aplica a todos los formularios de creación y edición y que se guarda a las 00:00:00. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-04.3 | El alcance de formularios y la hora de `DueDate` quedaron aclarados por el PO el 2026-11-15. | Resuelto |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | No quedan preguntas funcionales pendientes para HU-04.3. | — |