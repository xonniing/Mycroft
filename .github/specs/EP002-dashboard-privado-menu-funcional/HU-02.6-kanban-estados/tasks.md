# HU-02.6 — Tablero Kanban y transiciones de estado

## Resumen
- Total de tareas: 13
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 26
- Archivos a modificar: 17
- Estimación total: 13-26 horas, excluyendo la configuración/verificación de conexión pendiente de HU-02.3-T05
- Decisiones PO/técnicas (2026-11-06 y 2026-11-07): el evento de cambio de estado muestra actor, acción, tarea, título histórico, fecha y estado anterior/nuevo, y se almacena en la misma transacción de la transición mediante el feed append-only común de HU-02.2. El motivo de `Blocked` es obligatorio, admite hasta 255 caracteres, se rechaza si está vacío o compuesto solo por espacios y se conserva por transición como `NVARCHAR(255)`. El modelo aprobado es la tabla inmutable `TaskStatusTransitions`, independiente del feed; cada cambio confirmado guarda una fila con `TaskId`, `OrganizationId` explícito, estados anterior/nuevo, fecha UTC, snapshot de actor, `TaskTitleSnapshot` y motivo nullable. La fila, el estado actual de `Task` y el evento independiente del feed se confirman en la misma transacción. El historial aprobado se consulta mediante `GET /api/v1/tasks/{id}/history`, combinando transiciones y eventos no relacionados con cambios de estado del feed; las tareas T10-T13 implementan su lectura e integración sin gate pendiente. Para DnD se aprobó `@dnd-kit/core` con sensores de puntero y teclado.
- Decisión PO para CA-1: la opción más sencilla y visualmente clara es integrar Grid RF08 y Kanban en `/tasks`, iniciar en Grid y alternar mediante un control segmentado que muestra una sola vista a la vez. Kanban no tiene ruta independiente; no se añade query param ni persistencia de preferencia.
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar diccionarios, arquitectura/coding standards y código.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.6-T06, EP02-HU02.6-T07 |
| CA-2, CA-3, CA-4, CA-5 | EP02-HU02.6-T01, EP02-HU02.6-T03, EP02-HU02.6-T04, EP02-HU02.6-T05 |
| CA-6 | EP02-HU02.6-T04, EP02-HU02.6-T05, EP02-HU02.6-T07 |
| CA-7 | EP02-HU02.6-T09 (evento append-only en la transacción del cambio de estado; consulta del feed en HU-02.2-T10) |
| CA-8 | EP02-HU02.6-T02, EP02-HU02.6-T03, EP02-HU02.6-T04, EP02-HU02.6-T05, EP02-HU02.6-T07 |
| CA-9 | EP02-HU02.6-T05, EP02-HU02.6-T07 |
| CA-10 | EP02-HU02.6-T02, EP02-HU02.6-T03, EP02-HU02.6-T04 (persistencia); EP02-HU02.6-T10, EP02-HU02.6-T11, EP02-HU02.6-T12, EP02-HU02.6-T13 (consulta y presentación) |
| CA-11 | EP02-HU02.6-T10, EP02-HU02.6-T11, EP02-HU02.6-T12, EP02-HU02.6-T13 |
| HU-02.2 CA-6, CA-8 | EP02-HU02.6-T09 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.6-T01] [Refactorización] Aplicar matriz de transiciones de Task

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T01
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/TaskStatus.cs`

**Descripción**:
Encapsular la matriz aprobada y actualizar ClosedAt al alcanzar Done conforme a RF03. Exigir `comment` al intentar entrar en Blocked y rechazarlo cuando esté vacío o compuesto solo por espacios o supere 255 caracteres. La decisión PO de conservar cada motivo como historial está tomada; esta tarea valida la transición sin definir el modelo técnico de almacenamiento. No añadir reglas de formato o sanitización. Evitar setters que permitan saltar validaciones.

**Criterios de aceptación**:
- [x] Matriz permitida: ToDo→InProgress; InProgress→ToDo/InReview; InReview→InProgress/Done; Blocked→ToDo/InProgress.
- [x] Desde cualquier estado no final se puede entrar a Blocked solo si se proporciona `comment` no vacío, no compuesto solo por espacios y de hasta 255 caracteres.
- [x] No se añaden reglas de formato o sanitización; esta tarea valida la transición sin definir su persistencia.
- [x] Done es terminal y actualiza ClosedAt según regla existente.
- [x] Una transición no permitida lanza una regla de dominio identificable por Application.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`

### [EP02-HU02.6-T08] [Creación] Definir contrato Domain para transiciones

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T01  
**Criterios de aceptación cubiertos**: CA-5, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Repositories/ITaskStatusRepository.cs`

**Descripción**:
Definir el contrato de persistencia del cambio de estado por tarea y organización, con CancellationToken. No incluir persistencia del feed ni schema de auditoría.

**Criterios de aceptación**:
- [x] El contrato vive en Domain y no depende de Application/Infrastructure.
- [x] Permite al repositorio comprobar que la tarea y su proyecto pertenecen a la organización autenticada antes de mutar, sin comprobar membresía de proyecto.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- HU-02.6 `spec.md`

## Infrastructure

### [EP02-HU02.6-T02] [Migración] Persistir las transiciones de estado

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T02, EP02-HU02.6-T01
**Criterios de aceptación cubiertos**: CA-3, CA-8, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Entities/Workspace/TaskStatusTransition.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskStatusTransitionConfiguration.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_CreateTaskStatusTransitions.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_CreateTaskStatusTransitions.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Modificar: `.github/context/database/DB_Module_Workspace.md`

**Descripción**:
Definir y mapear la tabla inmutable `TaskStatusTransitions` aprobada el 2026-11-07, independiente del feed, con una fila por cambio confirmado. Cada fila contiene `TaskId`, `OrganizationId` explícito, estados anterior/nuevo, fecha UTC, snapshot del actor, `TaskTitleSnapshot` y motivo nullable; para `NewStatus = Blocked`, el motivo es obligatorio y se persiste como `NVARCHAR(255)`. Añadir `TaskTitleSnapshot` a la entidad de persistencia, configuración Fluent API, migración y diccionario de datos. La migración se genera después de EP02-HU02.3-T02, que crea `Tasks`. Generar y revisar los artefactos EF Core sin aplicarlos a ninguna base de datos ni agregar auto-migración.

**Criterios de aceptación**:
- [x] La tabla `TaskStatusTransitions` conserva una fila inmutable por cada cambio confirmado, independiente del feed, y cada fila incluye `TaskId`, `OrganizationId` explícito, estados anterior/nuevo, fecha UTC, snapshot del actor, `TaskTitleSnapshot` y motivo nullable.
- [x] El motivo se asocia a la transición y se conserva después de que la tarea sale de `Blocked`; cuando `NewStatus = Blocked`, es obligatorio y la columna usa `NVARCHAR(255)`.
- [x] La migración se genera después de EP02-HU02.3-T02, que crea `Tasks`; la migración y el snapshot EF Core reflejan el nuevo modelo.
- [x] El diccionario Workspace documenta la tabla y sus campos, incluido `TaskTitleSnapshot`.
- [x] Los artefactos se generan/revisan, pero no se aplican a ninguna base de datos.
- [x] No se añade auto-migración en startup.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`

## Application

### [EP02-HU02.6-T03] [Creación] Definir caso de uso de transición

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T01, EP02-HU02.6-T08  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/ChangeTaskStatusRequest.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/ITaskStatusService.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskStatusService.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/ChangeTaskStatusRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Crear el caso de uso que valida que la tarea y su proyecto pertenecen a la organización autenticada, invoca la matriz de dominio y obtiene actor desde `ICurrentUser`. El request conserva los nombres `newStatus` y `comment` de RF10; el motivo validado continúa por el flujo de escritura para persistirse en la fila de transición correspondiente conforme al modelo aprobado en T02, sin agregar campos al contrato. El contrato de repositorio vive en Domain/T08. Registrar servicio/validator manualmente en Application DI.

**Criterios de aceptación**:
- [x] Request contiene `newStatus` y `comment` con los nombres de RF10; no agrega campos no documentados.
- [x] El flujo de Application no descarta `comment` antes del write path requerido por CA-10 ni altera los campos del request aprobados.
- [x] Se valida que la tarea y su proyecto pertenecen a la organización autenticada; no se comprueba membresía de proyecto.
- [x] Reglas de dominio se traducen a errores de aplicación/API estables.
- [x] Application DI registra explícitamente `ITaskStatusService` y el validator, sin assembly scanning.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`

### [EP02-HU02.6-T11] [Creación] Definir contrato y servicio de consulta del historial

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T02, EP02-HU02.6-T04, EP02-HU02.2-T01  
**Criterios de aceptación cubiertos**: CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskHistoryEventResponse.cs`
- Crear: `Mycroft.Server/Application/Ports/Tasks/ITaskHistoryReadRepository.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/ITaskHistoryService.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskHistoryService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Definir la respuesta plana de evento y el puerto/servicio Application para consultar el historial de una tarea. El contrato contiene tipo, actor, acción, tarea, título histórico y fecha UTC; solo los eventos de cambio de estado contienen estado anterior/nuevo y los que entran a `Blocked` contienen el motivo. Representar exclusivamente creación, cambio de estado, asignación, comentario nuevo y borrado lógico, sin introducir otros tipos de evento. El servicio obtiene `OrganizationId` de la sesión autenticada y lo pasa explícitamente junto con `TaskId` al puerto. Registrar el servicio manualmente en Application DI.

**Criterios de aceptación**:
- [ ] El DTO es plano y expresa los campos requeridos; estado anterior/nuevo y motivo aplican únicamente a los eventos de cambio de estado según corresponda.
- [ ] Los únicos tipos representados son creación, cambio de estado, asignación, comentario nuevo y borrado lógico.
- [ ] El servicio deriva `OrganizationId` de `ICurrentUser` y el puerto requiere explícitamente `TaskId` y `OrganizationId`.
- [ ] Application depende del puerto y no de Infrastructure; Application DI registra el servicio manualmente, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/tasks.md`

## Infrastructure

### [EP02-HU02.6-T04] [Refactorización] Persistir transición con EF Core

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T03, EP02-HU02.6-T08, EP02-HU02.6-T02  
**Criterios de aceptación cubiertos**: CA-5, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskStatusRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Persistir con EF Core la transición y el estado actual de `Task` después de validar que la tarea y su proyecto pertenecen a la organización autenticada. Insertar una fila inmutable en `TaskStatusTransitions` por cada cambio confirmado, incluyendo `TaskTitleSnapshot`, motivo nullable y el motivo obligatorio al entrar en `Blocked`; no modificar ni borrar filas previas. T09 agrega el evento independiente del feed al mismo DbContext/transacción, de modo que la fila de transición, el estado de `Task` y el evento se confirman atómicamente.

**Criterios de aceptación**:
- [ ] La escritura vuelve a cargar la tarea y valida su pertenencia a la organización autenticada antes de cambiar estado, sin comprobar membresía de proyecto.
- [ ] Una transición rechazada no produce mutación.
- [ ] Cada transición confirmada inserta una fila inmutable en `TaskStatusTransitions` con el título histórico de la tarea en `TaskTitleSnapshot`; una transición a `Blocked` incluye su motivo obligatorio, y ninguna operación modifica ni borra filas anteriores.
- [ ] La fila de transición y el cambio de estado de `Task` se confirman en la misma transacción que el evento independiente del feed incorporado por T09; un fallo no deja ninguno de los cambios parciales.
- [ ] Infrastructure DI registra explícitamente `ITaskStatusRepository` → `TaskStatusRepository`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.
- [x] La escritura vuelve a cargar la tarea y valida su pertenencia a la organización autenticada antes de cambiar estado, sin comprobar membresía de proyecto.
- [x] Una transición rechazada no produce mutación.
- [x] Cada transición confirmada inserta una fila inmutable en `TaskStatusTransitions` con el título histórico de la tarea en `TaskTitleSnapshot`; una transición a `Blocked` incluye su motivo obligatorio, y ninguna operación modifica ni borra filas anteriores.
- [x] La fila de transición y el cambio de estado de `Task` se confirman en la misma transacción que el evento independiente del feed incorporado por T09; un fallo no deja ninguno de los cambios parciales.
- [x] Infrastructure DI registra explícitamente `ITaskStatusRepository` → `TaskStatusRepository`.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`

### [EP02-HU02.6-T09] [Refactorización] Registrar actividad de cambio de estado

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T04, EP02-HU02.2-T09 (append EF Core del feed)
**Criterios de aceptación cubiertos**: CA-7; HU-02.2 CA-6, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskStatusRepository.cs`

**Descripción**:
Registrar el evento funcional del feed al confirmar un cambio de estado: actor, snapshot del nombre visible actual del actor capturado al producirse, acción, tarea, título histórico, fecha y estados anterior/nuevo, según HU-02.2 CA-8. No depender de una consulta posterior de usuario para recuperar el nombre. Es un evento independiente de la fila `TaskStatusTransitions` y del motivo histórico; usa el almacenamiento append-only dedicado y se agrega en la misma transacción/commit EF Core que la fila de transición y la actualización de estado de `Task`, mediante HU-02.2-T09. No añadir el motivo como campo inferido del evento. El Controller no escribe eventos.

**Criterios de aceptación**:
- [x] Todo cambio confirmado debe producir semánticamente el evento requerido por HU-02.6 CA-7 y HU-02.2 CA-6/CA-8, incluidos el snapshot del nombre visible histórico del actor capturado al producirse, título histórico y ambos estados; no depende de una consulta posterior de usuario.
- [x] El evento independiente del feed, la fila de `TaskStatusTransitions` y el cambio de estado se confirman en el mismo commit/transacción EF Core, incluidos los estados anterior/nuevo; una transición fallida no deja un evento ni una fila parcial.
- [x] La tarea depende explícitamente del append común EP02-HU02.2-T09; no se actualizan ni borran eventos.
- [x] T09 cubre exclusivamente el evento independiente del feed; no reemplaza ni redefine el almacenamiento de motivos requerido por CA-10.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- HU-02.2 `spec.md`
- HU-02.6 `spec.md`

### [EP02-HU02.6-T12] [Creación] Consultar historial combinado con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T11, EP02-HU02.6-T02, EP02-HU02.2-T08, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Tasks/TaskHistoryReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el puerto de lectura con Dapper combinando `TaskStatusTransitions` como fuente exclusiva de cambios de estado y el feed append-only de HU-02.2 para creación, asignación, comentario nuevo y borrado lógico. Excluir del feed los eventos de cambio de estado para no duplicarlos. Aplicar `TaskId` y `OrganizationId` explícitos a cada fuente, proyectar el título de las transiciones desde `TaskTitleSnapshot` y ordenar el resultado por fecha UTC descendente. Los eventos de transición a `Blocked` incluyen su motivo persistido. Reutilizar la fábrica Dapper de HU-02.3 y registrar manualmente el repositorio en Infrastructure DI.

**Criterios de aceptación**:
- [ ] La consulta combina las dos fuentes aprobadas; los cambios de estado proceden exclusivamente de `TaskStatusTransitions` y no se duplican desde el feed.
- [ ] Cada fuente aplica parámetros explícitos `TaskId` y `OrganizationId`; no se depende de global query filters ni se comprueba membresía de proyecto.
- [ ] La proyección incluye tipo, actor, acción, tarea, título histórico y fecha UTC; los cambios de estado incluyen estados anterior/nuevo y, al entrar en `Blocked`, el motivo.
- [ ] El título de los cambios de estado procede de `TaskTitleSnapshot`; los eventos se ordenan por fecha UTC descendente.
- [ ] La consulta usa Dapper, parámetros, `CancellationToken` y la fábrica configurada con `ConnectionStrings:DefaultConnection`; Infrastructure DI registra manualmente el puerto y repositorio, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/tasks.md`

## Mycroft.Server

### [EP02-HU02.6-T05] [Creación] Exponer endpoint de cambio de estado

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T07, EP02-HU02.6-T03, EP02-HU02.6-T04  
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/TasksController.cs`

**Descripción**:
En el `TasksController` con `[Route("api/v1/[controller]")]`, exponer únicamente `PATCH /api/v1/tasks/{id}/status` conforme a RF10 y delegar a Application. El body contiene exactamente `newStatus` y `comment`; no inventar otros contratos o acciones.

**Criterios de aceptación**:
- [x] La ruta requiere autenticación y no acepta tenant del cliente.
- [x] `409 Conflict` representa transición inválida conforme al contrato de RF10.
- [x] La ruta base sigue `[Route("api/v1/[controller]")]` y la acción conserva la ruta/método documentados por RF10.
- [x] Controller no accede a infraestructura.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `Mycroft.Server/Controllers/IdentityController.cs`

### [EP02-HU02.6-T13] [Refactorización] Exponer consulta del historial del ticket

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.6-T05, EP02-HU02.6-T11, EP02-HU02.6-T12  
**Criterios de aceptación cubiertos**: CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/TasksController.cs`

**Descripción**:
En `TasksController`, exponer `GET /api/v1/tasks/{id}/history` y delegar la consulta a `ITaskHistoryService`. Requerir autenticación; no aceptar `OrganizationId` del cliente ni acceder directamente a repositorios, `DbContext`, conexiones o SQL. El contrato es el DTO de Application definido en T11.

**Criterios de aceptación**:
- [ ] La ruta exacta es `GET /api/v1/tasks/{id}/history` en `TasksController` y requiere autenticación.
- [ ] La acción delega a Application y no accede a Infrastructure ni acepta tenant desde el cliente.
- [ ] Devuelve los eventos de historial con el contrato de Application y no convierte errores de lectura en una colección vacía.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/TasksController.cs`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`

## Frontend

### [EP02-HU02.6-T06] [Configuración] Añadir librería de drag and drop

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna
**Criterios de aceptación cubiertos**: CA-1, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/package.json`

**Descripción**:
Declarar `@dnd-kit/core` como única biblioteca DnD, conforme a la decisión técnica aprobada el 2026-11-07. La integración del tablero en T07 debe configurar `PointerSensor` y `KeyboardSensor` para permitir operar las interacciones con puntero y teclado de forma accesible. No repetir el setup de TanStack Table/Query/Zustand de HU-02.3 ni añadir dependencias de estado/cache.

**Criterios de aceptación**:
- [ ] `@dnd-kit/core` está declarada como única dependencia DnD; no se agrega `@hello-pangea/dnd`.
- [ ] La integración accesible definida para T07 usa `PointerSensor` y `KeyboardSensor`, permitiendo operar el tablero con puntero y teclado.
- [ ] La elección no agrega dependencias de estado/cache ya disponibles por HU-02.3.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `mycroft.client/package.json`

### [EP02-HU02.6-T07] [Creación] Implementar tablero Kanban y rollback visual

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T06, EP02-HU02.3-T09, EP02-HU02.3-T10, EP02-HU02.6-T05, EP02-HU02.6-T06 (`@dnd-kit/core`)
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-6, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.css`
- Crear: `mycroft.client/src/features/tasks/hooks/useChangeTaskStatus.ts`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.tsx`

**Descripción**:
Integrar en `TasksPage` el grid RF08 y el tablero Kanban dentro de `/tasks`, usando `@dnd-kit/core` con `PointerSensor` y `KeyboardSensor` para interacción accesible con puntero y teclado. Mantener Grid como vista inicial y un control segmentado para alternar entre las dos vistas, mostrando solo la seleccionada. Renderizar en Kanban las columnas ToDo, InProgress, InReview, Done y Blocked; para listar cada estado reutilizar `GET /api/v1/tasks` con una consulta por estado (`ToDo`, `InProgress`, `InReview`, `Done`, `Blocked`), enviando `status` junto con `page` y `pageSize`, sin `assigneeId` ni `projectId`. Cada llamada devuelve como máximo 50 tareas; recorrer páginas sucesivas para listar todas las tareas del estado. Al especificar `status` no aplican los defaults de CA-2. El backend filtra explícitamente por `OrganizationId` derivado de la sesión autenticada; no crear un nuevo read repository. Permitir solo transiciones aprobadas, pedir motivo antes de Blocked e impedir confirmar si está vacío, compuesto solo por espacios o supera 255 caracteres. Actualizar visualmente de forma optimista con rollback ante fallo. No añadir una ruta Kanban, query param ni persistencia de preferencia.

**Criterios de aceptación**:
- [ ] El arrastre funciona con `PointerSensor` y `KeyboardSensor`; las acciones de arrastre y selección de destino se pueden realizar con teclado y puntero.
- [ ] Al abrir `/tasks`, se muestra Grid RF08 por defecto.
- [ ] Un control segmentado permite alternar entre Grid y Kanban.
- [ ] En `/tasks` solo se muestra una de las vistas (Grid o Kanban) a la vez.
- [ ] La navegación permanece en `/tasks`: Kanban no tiene ruta independiente y no se añade query param ni persistencia de preferencia para la selección.
- [ ] Se muestran cinco columnas y las tarjetas pertenecen al tenant/proyectos que devuelve API.
- [ ] Una transición no permitida no se envía desde UI.
- [ ] Un motivo vacío, compuesto solo por espacios o de más de 255 caracteres impide confirmar la transición a Blocked.
- [ ] La consulta del historial se implementa en T11-T13; esta tarea integra el botón y la vista contra `GET /api/v1/tasks/{id}/history`, sin gate pendiente.
- [ ] Ante error, tarjeta vuelve a la columna previa y se anuncia el fallo.
- [ ] El selector y la convivencia con Grid siguen la decisión PO de CA-1; no se consulta al PO de nuevo sobre esta decisión.
- [ ] Para cada estado (`ToDo`, `InProgress`, `InReview`, `Done`, `Blocked`), Kanban consulta `GET /api/v1/tasks` enviando `status`, `page` y `pageSize`, sin `assigneeId` ni `projectId`; cada llamada devuelve como máximo 50 tareas y se usan páginas sucesivas para listar el estado completo. Se reutiliza el endpoint/listado Dapper de HU-02.3, sin crear un nuevo read repository, sobre la misma base `ConnectionStrings:DefaultConnection` que EF Core; se conserva el objetivo TTFB <300 ms bajo las condiciones generales de RNF02.
- [ ] Al especificar `status` no aplican los defaults de CA-2; el backend filtra explícitamente por `OrganizationId` derivado de la sesión autenticada.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`

### [EP02-HU02.6-T10] [Creación] Añadir navegación y vista separada del historial del ticket

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01, EP02-HU02.6-T07, EP02-HU02.6-T11, EP02-HU02.6-T12, EP02-HU02.6-T13  
**Criterios de aceptación cubiertos**: CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskHistoryPage.css`
- Crear: `mycroft.client/src/features/tasks/hooks/useTaskHistory.ts`
- Crear: `mycroft.client/src/features/tasks/services/taskHistoryApi.ts`
- Crear: `mycroft.client/src/features/tasks/types/taskHistory.ts`
- Modificar: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Agregar desde el ticket un botón que navegue a una vista separada del historial del mismo ticket. Consumir `GET /api/v1/tasks/{id}/history`, definido en T13, mediante el servicio frontend; la consulta combina las fuentes y contrato definidos en T11-T12. La vista presenta exactamente los cinco tipos aprobados para el feed de HU-02.2: creación, cambio de estado, asignación, comentario nuevo y borrado lógico. Cada evento muestra actor, acción, tarea, título histórico y fecha; el cambio de estado muestra estado anterior/nuevo y, al entrar en `Blocked`, el motivo histórico de CA-10. No incluir edición ni borrado de comentarios ni otros tipos de evento.

**Criterios de aceptación**:
- [ ] Cada ticket expone un botón accesible que navega a `/tasks/{taskId}/history`, la ruta frontend privada aprobada por el PO, asociada al mismo ticket.
- [ ] La vista presenta exactamente creación, cambio de estado, asignación, comentario nuevo y borrado lógico; no presenta edición ni borrado de comentarios ni otros tipos.
- [ ] Cada evento presenta actor, acción, tarea, título histórico y fecha; los cambios de estado presentan el estado anterior y el nuevo.
- [ ] Cada transición a `Blocked` presenta su motivo histórico de CA-10, incluso si el ticket ya salió de ese estado.
- [ ] El tipo frontend refleja el contrato de eventos de Application, incluidos estado anterior/nuevo y motivo solo para los cambios de estado que correspondan.
- [ ] La pantalla consulta `GET /api/v1/tasks/{id}/history` usando el `TaskId` del ticket; el endpoint y la consulta Dapper se implementan en T11-T13.
- [ ] El botón navega a una vista separada asociada al ticket en `/tasks/{taskId}/history`; la API sigue siendo `GET /api/v1/tasks/{id}/history` y no se agregan tipos de evento.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/tasks.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/tasks.md`
