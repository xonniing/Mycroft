# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF10; RNF02; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.6 — Tablero Kanban y transiciones de estado

### Descripción

> Como usuario colaborador, quiero consultar y mover tareas en un tablero Kanban, para actualizar su estado conforme al flujo de trabajo acordado.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y un workspace activo; todos los proyectos consultados pertenecen a la organización de esa sesión.
- [ ] Existen tareas visibles en el ámbito solicitado.

### Flujo Principal

1. El usuario abre Tareas (`/tasks`), donde Grid RF08 es la vista inicial.
2. El usuario selecciona Grid o Kanban en un control segmentado; solo se muestra la vista seleccionada y Kanban no tiene una ruta privada independiente en EP02.
2. El sistema muestra columnas `ToDo`, `InProgress`, `InReview`, `Done` y `Blocked`.
3. El usuario arrastra una tarea a un estado permitido.
4. Para entrar en `Blocked`, el sistema solicita obligatoriamente el motivo.
5. El servidor valida la transición y persiste el cambio.
6. El tablero refleja el resultado y la actividad registra el cambio de estado.

### Flujos Alternativos

**FA-1: Cambio permitido**
1. La transición está en la matriz permitida.
2. Se confirma el cambio y se presenta la tarea en la columna destino.

**FA-2: Bloqueo de tarea**
1. El usuario selecciona `Blocked` desde cualquier estado no final.
2. Se solicita un motivo antes de enviar el cambio.

### Flujos de Error

**FE-1: Transición inválida o error del servidor**
1. El servidor rechaza la transición o no responde correctamente.
2. La tarjeta vuelve a su columna original y se informa el motivo cuando esté disponible.

**FE-2: Motivo de bloqueo vacío o solo con espacios**
1. El usuario intenta confirmar el estado `Blocked` sin motivo o con un valor compuesto solo por espacios.
2. No se envía ni persiste la transición y se solicita completar el motivo.

**FE-3: Motivo de bloqueo demasiado largo**
1. El usuario proporciona un motivo de más de 255 caracteres.
2. No se envía ni persiste la transición y se informa el límite permitido.

### Criterios de Aceptación

- [ ] CA-1: `/tasks` integra el grid RF08 y el tablero Kanban, sin una ruta privada independiente para Kanban. Un control segmentado permite alternar entre ambas vistas, mostrando una a la vez; Grid es la vista inicial. El tablero presenta cinco columnas: `ToDo`, `InProgress`, `InReview`, `Done` y `Blocked`.
- [ ] CA-2: Las transiciones permitidas son: `ToDo → InProgress`; `InProgress → ToDo` o `InReview`; `InReview → InProgress` o `Done`; `Blocked → ToDo` o `InProgress`.
- [ ] CA-3: Se puede pasar desde cualquier estado no final a `Blocked` solo si se proporciona un motivo de hasta 255 caracteres, no vacío ni compuesto únicamente por espacios. Si se persiste, el tipo acordado es `NVARCHAR(255)`.
- [ ] CA-4: `Done` es terminal; no se permite reabrir una tarea desde ese estado.
- [ ] CA-5: El backend valida la matriz y expone el cambio mediante `PATCH /api/v1/tasks/{id}/status`, recibiendo `newStatus` y `comment` según RF10; la interfaz no es la única barrera de seguridad.
- [ ] CA-6: Al fallar una transición, el tablero revierte la actualización visual optimista e informa el error.
- [ ] CA-7: Un cambio confirmado genera un evento de actividad con actor, tarea, estado anterior/nuevo y fecha.
- [ ] CA-8: Las tareas y transiciones se limitan a la organización autenticada; los ports/repositorios reciben y aplican explícitamente `OrganizationId`, sin depender de un global query filter aún no implementado ni comprobar membresía de proyecto en el MVP.
- [ ] CA-9: Las lecturas del tablero usan Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; Dapper y EF Core administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02. Se conserva el objetivo de TTFB menor de 300 ms según las condiciones generales de RNF02.
- [ ] CA-10: El motivo de cada transición a `Blocked` se conserva como historial y permanece asociado a esa transición después de que la tarea sale de `Blocked`.
- [ ] CA-11: Desde el ticket, un botón permite navegar a una vista separada del historial de ese ticket. La vista incluye creación, cambios de estado, asignación, comentario nuevo y borrado lógico, con actor, acción, tarea, título histórico y fecha; los cambios de estado muestran el estado anterior/nuevo y los cambios a `Blocked` incluyen el motivo histórico de CA-10. No incluye edición ni borrado de comentarios.

### Mockups / Referencias Visuales

> No se proporcionan mockups. RF10 define la interacción de columnas y arrastre.

### Dependencias

- **Depende de**: HU-02.1 para el shell privado; RF03/HU-02.3 para tareas; HU-02.2 para el evento; RF13 para el modelo y la pertenencia organizacional de proyectos. La autorización por membresía queda fuera del MVP.

### Notas del PO

> El grid RF08 y Kanban se integran en Tareas y se alternan mediante un control segmentado; solo se muestra una vista a la vez y Grid es la vista inicial. No se crea una ruta Kanban aparte. `Blocked` se muestra como quinta columna. Se aprueba la matriz del MVP indicada en CA-2 a CA-4: `Done` terminal y salida de `Blocked` hacia `ToDo` o `InProgress`. Decisión del PO del 2026-11-06: el motivo es obligatorio, se rechazan valores vacíos o compuestos solo por espacios, el máximo es 255 caracteres y, si se persiste, el tipo es `NVARCHAR(255)`. El motivo de cada transición a `Blocked` se conserva como historial después de salir de ese estado y se consulta desde una vista separada accesible mediante un botón desde el ticket. Esta vista incluye los mismos cinco tipos de evento aprobados para el feed en HU-02.2; no incluye la edición ni el borrado de comentarios.
>
> Decisión del PO del 2026-11-06 para el MVP: el usuario tiene acceso a las tareas de todos los proyectos de la organización autenticada. No se aplica autorización por membresía de proyecto; se conserva el aislamiento por `OrganizationId`. La gestión de acceso por proyecto de RF13 queda fuera del MVP.
>
> Decisión del PO del 2026-11-06 para el MVP: las lecturas Dapper y escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.
> Decisión técnica aceptada para la actividad compartida de HU-02.2: cada cambio confirmado de estado genera un evento con actor, tarea, estado anterior/nuevo y fecha. El evento se guarda en la misma transacción SQL que el cambio de estado, en el almacenamiento append-only dedicado al feed y separado de `UserActionLogs`; se mantienen los campos de CA-8 sin ampliar el contrato de auditoría de borrado `TaskSnapshot` v1.

> Decisión técnica aprobada el 2026-11-07 para CA-10: una tabla inmutable `TaskStatusTransitions` conserva una fila por cada cambio confirmado, con `TaskId`, `OrganizationId` explícito, estados anterior/nuevo, fecha UTC, snapshot del actor, `TaskTitleSnapshot` y el motivo nullable. El motivo es obligatorio al entrar en `Blocked` y se persiste como `NVARCHAR(255)`. La tabla es independiente del feed; el registro de transición, el estado actual de `Task` y el evento del feed se confirman en la misma transacción.

> Decisión técnica aprobada el 2026-11-07 para CA-11: `GET /api/v1/tasks/{id}/history` se expone desde `TasksController`. La consulta Dapper combina `TaskStatusTransitions` para cambios de estado y el feed append-only de HU-02.2 para creación, asignación, comentario nuevo y borrado lógico; excluye los eventos de cambio de estado del feed para evitar duplicados. Ambas fuentes se filtran por `TaskId` y `OrganizationId` explícitos. La respuesta contiene eventos ordenados por fecha UTC descendente con tipo, actor, acción, tarea, título histórico y fecha; los cambios de estado incluyen estado anterior/nuevo y los que entran a `Blocked` incluyen el motivo. El título histórico de las transiciones procede de `TaskTitleSnapshot`.

> Decisión técnica aprobada el 2026-11-07 para CA-1/CA-6: el tablero usa `@dnd-kit/core` como única biblioteca de drag and drop, con sensores de puntero y teclado.

> Decisión del PO del 2026-11-07 para los enlaces de actividad a historial: la ruta frontend privada de historial de tarea es `/tasks/{taskId}/history`. La API de historial conserva su ruta independiente `GET /api/v1/tasks/{id}/history`.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.6 | Columnas y matriz de transición confirmadas por el PO. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 1 | HU-02.6 | La decisión PO del 2026-11-06 cierra el gate de réplica para el MVP. Sigue pendiente configurar y verificar que las lecturas Dapper y escrituras EF Core usen efectivamente `ConnectionStrings:DefaultConnection`; no se presupone que esa configuración o implementación ya exista. | 🟡 Pendiente técnico |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Qué longitud máxima y tipo debe admitir el motivo de bloqueo? | Máximo de 255 caracteres; `NVARCHAR(255)` si se persiste. Se rechazan valores vacíos o compuestos solo por espacios. | 2026-11-06 |
| 2 | ¿El motivo debe conservarse como historial después de que la tarea sale de `Blocked`? | Sí; el motivo de cada transición a `Blocked` debe permanecer como historial. | 2026-11-06 |
| 3 | ¿La vista de historial del ticket debe incluir otros eventos además de los motivos de las transiciones a `Blocked`? | Sí. Incluye los mismos cinco tipos aprobados para el feed en HU-02.2: creación, cambio de estado, asignación, comentario nuevo y borrado lógico. No incluye edición ni borrado de comentarios. | 2026-11-06 |

### Decisiones técnicas pendientes

- Configurar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por Dapper y EF Core, sin asumir que la cadena ya está implementada; la decisión PO del 2026-11-06 descarta una réplica de lectura en el MVP.