# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y captura del formulario «Nueva tarea» compartidas el 2026-11-14
- **Fecha**: 2026-11-14
- **Estado**: Validada por el PO (2026-11-14)

---

## HU-03.6 — Seleccionar el estado inicial al crear una tarea

### Descripción

> Como colaborador autenticado, quiero elegir el estado inicial de una tarea al crearla, para indicar desde el principio si ya está en curso, completada o bloqueada.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y pertenece a una organización.
- [ ] El usuario puede abrir el formulario «Nueva tarea».

### Flujo Principal

1. El usuario abre el formulario «Nueva tarea».
2. El formulario muestra un selector de estado sin ninguna opción preseleccionada.
3. El selector ofrece los estados actuales: «Por hacer», «En curso», «En revisión», «Completada» y «Bloqueada».
4. El usuario completa los campos obligatorios y selecciona un estado.
5. Si selecciona «Bloqueada», el formulario solicita el motivo del bloqueo.
6. El usuario envía la creación y el sistema guarda la tarea con el estado seleccionado en su organización.
7. El sistema registra el estado inicial en el historial; si se creó como «Bloqueada», también conserva el motivo.
8. Si se seleccionó «Completada», el sistema registra `ClosedAt` con la fecha y hora UTC de creación.

### Flujos Alternativos

**FA-1: Falta seleccionar un estado**
1. El usuario intenta crear la tarea sin seleccionar un estado.
2. El sistema impide el envío e indica que el estado es obligatorio.

**FA-2: Tarea creada como bloqueada**
1. El usuario selecciona «Bloqueada».
2. El usuario proporciona un motivo no vacío, de hasta 255 caracteres.
3. El sistema crea la tarea y conserva el motivo en el historial.

### Flujos de Error

**FE-1: El motivo de bloqueo no es válido**
1. El usuario selecciona «Bloqueada» e intenta enviar un motivo vacío, compuesto solo por espacios o mayor de 255 caracteres.
2. El sistema impide la creación e indica el error en el campo del motivo.

**FE-2: No se puede guardar la tarea**
1. La operación de creación falla.
2. El sistema informa que la tarea no se pudo crear y no presenta el cambio como guardado.

### Criterios de Aceptación

- [ ] CA-1: «Nueva tarea» muestra un selector requerido con los cinco estados actuales y sus etiquetas en español; no muestra estados personalizados.
- [ ] CA-2: El selector inicia sin valor seleccionado y la tarea no se puede enviar hasta elegir un estado.
- [ ] CA-3: La API persiste el estado seleccionado para la tarea en la organización autenticada; se conservan los demás campos y reglas existentes de creación.
- [ ] CA-4: Al seleccionar «Bloqueada», se requiere un motivo no vacío de hasta 255 caracteres; el motivo se persiste y aparece en el historial de la tarea.
- [ ] CA-5: Al seleccionar «Completada», `ClosedAt` queda establecido con la fecha y hora UTC de creación.
- [ ] CA-6: El historial muestra el estado inicial de la tarea creada, cualquiera que haya sido el estado seleccionado.
- [ ] CA-7: La selección del estado inicial no altera las reglas de transición del Kanban para cambios posteriores.

### Mockups / Referencias Visuales

> La captura del formulario «Nueva tarea» muestra los campos Título, Descripción, Horas estimadas y Proyecto. El selector de estado se incorpora en ese formulario; la ubicación visual exacta queda a criterio de la implementación, manteniendo el diseño privado vigente.

### Dependencias

- **Depende de**: HU-02.3 — creación de tareas; RF 03 — Gestión de Tareas; RF 10 — Tablero Kanban y gestión de estados.
- **Bloqueada por**: Ninguna decisión funcional pendiente.

### Notas del PO

> El PO reformula la HU: no se crearán estados personalizados ni una nueva opción de menú. Al crear la tarea, el usuario selecciona uno de los cinco estados actuales (`ToDo`, `InProgress`, `InReview`, `Done`, `Blocked`). El selector no tendrá selección inicial.
>
> Crear como `Blocked` requiere un motivo no vacío, de hasta 255 caracteres, que debe guardarse y mostrarse en el historial. Crear como `Done` establece `ClosedAt` en el instante UTC de creación. El historial registra el estado inicial. Las transiciones posteriores conservan las reglas actuales.

## Ambigüedades Detectadas

Ninguna pendiente tras las aclaraciones del PO del 2026-11-14.

## Gaps Detectados

Ninguno bloqueante. El historial de actividad actual permite `NewStatus` en eventos `TaskCreated`, pero no almacena `Reason`; la implementación debe extender la persistencia sin alterar la inmutabilidad del historial.

## Preguntas para el PO

Ninguna pendiente.
