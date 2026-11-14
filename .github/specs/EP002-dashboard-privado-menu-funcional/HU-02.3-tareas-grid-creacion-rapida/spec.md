# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF02; RF03; RF08; RNF02; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.3 — Grid de tareas y creación rápida

### Descripción

> Como usuario autenticado, quiero consultar tareas en una tabla y crear una tarea desde cualquier sección privada, para encontrar trabajo y registrarlo sin fricción.

### Precondiciones

- [ ] El usuario tiene sesión autenticada.
- [ ] El usuario pertenece al workspace activo.
- [ ] Para crear una tarea debe existir un proyecto al que el usuario tenga acceso.

### Flujo Principal

1. El usuario selecciona Tareas y navega a `/tasks`.
2. Si no existen filtros explícitos, se muestran tareas asignadas al usuario actual en estados activos (`ToDo`, `InProgress`, `InReview`).
3. El usuario combina filtros de estado, usuario y proyecto; la URL refleja los filtros y la consulta aplica su intersección.
4. El usuario puede ordenar columnas y paginar los resultados.
5. Desde cualquier sección privada, el usuario activa Nueva tarea.
6. El modal solicita título, descripción, horas estimadas y proyecto existente.
7. Al guardar, el sistema crea la tarea con el estado seleccionado conforme a HU-03.6, registra al usuario actual como solicitante y asignado, y cierra el modal tras confirmar.

### Flujos Alternativos

**FA-1: Filtros en URL**
1. El usuario abre `/tasks` con parámetros de filtro válidos.
2. La tabla carga la vista indicada en la URL en lugar de reemplazarla por los valores predeterminados.

**FA-2: No hay proyectos en la organización**
1. El usuario abre Nueva tarea y la organización autenticada no tiene proyectos.
2. La interfaz informa que no hay proyectos para seleccionar y no permite enviar el formulario.

### Flujos de Error

**FE-1: Validación de formulario**
1. Falta título, descripción, horas estimadas válidas o proyecto.
2. Se impide guardar y se identifican los campos que deben corregirse.

**FE-2: Error de lectura o creación**
1. La carga del grid o la creación falla.
2. Se informa el error, se conservan los filtros/formulario cuando sea posible y se permite reintentar.

### Criterios de Aceptación

- [ ] CA-1: `/tasks` integra el grid definido por RF08; no se implementa un grid alternativo para la Home.
- [ ] CA-2: Sin filtros en URL, el grid filtra por `Assignee = Me` y estados `ToDo`, `InProgress`, `InReview`.
- [ ] CA-3: Los filtros combinados de estado, usuario y proyecto se reflejan en URL y se aplican como intersección dentro de la organización derivada de la sesión autenticada; el puerto/repositorio aplica explícitamente ese ámbito y no filtra por membresía de proyecto en el MVP.
- [ ] CA-4: El grid pagina desde servidor y nunca devuelve más de 50 registros por petición.
- [ ] CA-5: Las consultas del grid usan Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; Dapper y EF Core administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02. Se conserva el objetivo de TTFB menor de 300 ms según las condiciones generales de RNF02.
- [ ] CA-6: La acción Nueva tarea está disponible en Home, Tareas, Calendario y Control horario.
- [ ] CA-7: El formulario exige título, descripción, horas estimadas y un proyecto existente.
- [ ] CA-8: Para nuevas tareas, las horas estimadas son un número entero mayor que cero; el PO no ha aprobado un máximo. El campo se añade al modelo de tarea y a su persistencia sin inventar un límite superior.
- [ ] CA-9: El backend asigna el usuario autenticado como solicitante y asignado inicial y deriva de esa sesión `OrganizationId`; el cliente no puede suplantar esos valores y el repositorio valida explícitamente que proyecto y tarea pertenecen a esa organización, sin comprobar membresía de proyecto en el MVP.
- [ ] CA-10: La tarea se crea con el estado elegido en el formulario conforme a HU-03.6; el selector no tiene valor preseleccionado y ofrece los cinco estados vigentes. Al crearla como `Blocked`, se requiere y conserva el motivo; al crearla como `Done`, se establece `ClosedAt` en UTC.
- [ ] CA-11: Si la organización no tiene proyectos, no se crea la tarea ni se habilita el envío.
- [ ] CA-12: Los controles de filtro, orden y paginación mantienen estado accesible al navegar mediante URL.
- [ ] CA-13: El grid muestra título, estado, horas estimadas y vencimiento; permite ordenar por `title`, `status`, `estimatedHours` y `dueDate`. El filtro `status` representa un único valor enum por URL/API y el filtro `assigneeId` se captura como GUID.

### Mockups / Referencias Visuales

> No se proporcionan mockups. Reutilizar la especificación de grid de RF08 y la dirección visual existente de Mycroft.

### Dependencias

- **Depende de**: HU-02.1 para el shell y la acción global; RF08 para el grid; RF03 para el flujo de creación; RF13 para el modelo y la pertenencia organizacional de proyectos. La autorización por membresía de proyecto queda fuera del MVP.
- **Relacionado con**: HU-02.2 para el evento de creación/asignación.

### Notas del PO

> Tickets pasa a llamarse Tareas y la sección integra el grid RF08. EP02 lo integra, no duplica su implementación. La creación rápida aparece en Home, Tareas, Calendario y Control horario e incluye solo creación de tarea, no adjuntos ni ciclo de vida completo de RF03. El proyecto existente es obligatorio; si no hay proyectos disponibles, se bloquea el envío. La decisión original del PO del 2026-11-06 estableció `ToDo` como estado inicial; esa regla queda supersedida por la decisión posterior de HU-03.6 del 2026-11-14: al crear una tarea, el usuario debe elegir uno de los cinco estados vigentes, sin selección predeterminada. Se mantiene la asignación al usuario autenticado, quien también queda como solicitante. Las horas estimadas para tareas nuevas son enteras y mayores que cero; no hay máximo aprobado y el campo debe añadirse al modelo como obligatorio/no nullable. Para las tareas históricas existentes, el backfill de `EstimatedHours` será el entero `1`, según decisión del PO del 2026-11-06. Este valor resuelve únicamente el backfill histórico: no autoriza aplicar migraciones ni establece un default permanente para nuevas tareas.
>
> Decisión del PO del 2026-11-06 para el MVP: el usuario tiene acceso a todos los proyectos y tareas de la organización autenticada; el grid y el selector de proyectos no aplican autorización por membresía de proyecto. Se conserva la validación de `OrganizationId`. La gestión de acceso por proyecto de RF13 queda fuera del MVP.
>
> Decisión del PO del 2026-11-06 para el MVP: las lecturas Dapper y escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.
> Decisión técnica aceptada para la actividad compartida de HU-02.2: la creación de tarea y su asignación inicial al usuario autenticado generan los eventos de creación y asignación del feed. Cada evento se guarda en la misma transacción SQL que el cambio de negocio que lo origina, en el almacenamiento append-only dedicado al feed y separado de `UserActionLogs`; se conservan los campos funcionales de CA-8. `UserActionLogs` y `TaskSnapshot` v1 no se amplían para estos eventos.

> Contrato HTTP aprobado por el PO (2026-11-06): `GET /api/v1/tasks` acepta los filtros `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy` y `sortDirection`; `pageSize` no puede superar 50. Responde `200` con resultados paginados. Cuando no hay filtros, aplica los valores predeterminados de CA-2: tareas asignadas al usuario de la sesión en estados `ToDo`, `InProgress` e `InReview`. `GET /api/v1/projects` devuelve los proyectos de la organización autenticada o una lista vacía. `POST /api/v1/tasks` recibe `title`, `description`, `estimatedHours` y `projectId`; el actor, la organización y el assignee se derivan de la sesión, y responde `201`. Los errores aprobados son `400` por validación, `401` sin sesión y `404` cuando el proyecto no existe o no pertenece a la organización autenticada.

> Actualización del contrato de creación aprobada en HU-03.6 (2026-11-14): `POST /api/v1/tasks` recibe también el estado inicial seleccionado y, cuando el estado es `Blocked`, el motivo obligatorio. Se mantienen los campos derivados de la sesión, la respuesta `201` y los errores HTTP ya aprobados.

> Decisión técnica aprobada el 2026-11-07 para HU-02.6: los elementos de `TaskListResponse.items` incluyen `id`, `title` y `status`, campos necesarios para identificar, mostrar y ubicar cada tarea en Kanban. El tablero reutiliza `GET /api/v1/tasks` con una consulta por cada estado y la paginación existente; al enviar `status`, no aplican los defaults de asignación/estados usados cuando no se especifican filtros. No se crea un repositorio de lectura duplicado y se mantiene el filtrado por `OrganizationId` en servidor.
>
> Decisión PO del 2026-11-07 para el grid: mostrar título, estado, horas estimadas y vencimiento; permitir orden ascendente/descendente por `title`, `status`, `estimatedHours` y `dueDate`. `status` es un único valor enum por URL/API. El filtro assignee acepta un GUID escrito por el usuario; no se añade un endpoint de directorio de usuarios.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.3 | Alcance de integración, valores iniciales y reglas de horas confirmados por el PO. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 2 | HU-02.3 | La decisión PO del 2026-11-06 cierra el gate de réplica para el MVP. Sigue pendiente configurar y verificar que las consultas Dapper y escrituras EF Core usen efectivamente `ConnectionStrings:DefaultConnection`; no se presupone que esa configuración o implementación ya exista. | 🔴 Pendiente técnico |
| 3 | HU-02.3 | Las tareas de lectura descritas en el informe no dejan explícitos todos los bindings DI de los repositorios. | 🟡 Pendiente técnico |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|

### Decisiones técnicas pendientes

- Configurar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por Dapper y EF Core, sin asumir que la cadena ya está implementada; la decisión PO del 2026-11-06 descarta una réplica de lectura en el MVP.
- Especificar y verificar los bindings manuales de DI para los repositorios de lectura en Infrastructure.

La integración de RF08 en la sección Tareas y la ausencia de un máximo aprobado para horas estimadas quedan resueltas por las decisiones del PO; no se consideran preguntas abiertas.