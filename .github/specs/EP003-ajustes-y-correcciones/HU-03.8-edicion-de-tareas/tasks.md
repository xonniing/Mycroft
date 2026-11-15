# HU-03.8 — Edición de tareas y trazabilidad de actualizaciones

## Resumen
- Total de tareas: 14
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 18 (incluye migración EF Core y Designer, resultados/contratos nuevos y pruebas focalizadas de repositorio, API y ambas superficies UI)
- Archivos a modificar: 37
- Estimación total: 18-26 horas (aproximadamente 2.5-3.5 días laborables)

**Fuera de alcance**: Investigar o corregir el error HTTP 500 preexistente del historial. Las tareas solo amplían contratos y proyecciones para los nuevos eventos. No aplicar la migración a ninguna base de datos ni añadir migración automática al inicio de la API.

**Advertencias de contexto**: No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se leyeron los contextos disponibles de arquitectura, estándares y datos, además de los requisitos funcionales pertinentes y los patrones de código actuales. Se verificó `mycroft.client/package.json`; no se requieren dependencias nuevas.

**Riesgo técnico pendiente de verificación**: Antes de cerrar la migración, comprobar que cada tarea actualmente Bloqueada tiene un motivo recuperable del evento aplicable. Si faltan fuentes, no inventar un motivo ni reescribir eventos históricos; dejar resuelta esa conducta antes de aplicar la migración.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.8-T04, EP003-HU03.8-T09, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-2 | EP003-HU03.8-T02, EP003-HU03.8-T04, EP003-HU03.8-T09, EP003-HU03.8-T11 |
| CA-3 | EP003-HU03.8-T02, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-4 | EP003-HU03.8-T02, EP003-HU03.8-T11 |
| CA-5 | EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T05, EP003-HU03.8-T06, EP003-HU03.8-T11 |
| CA-6 | EP003-HU03.8-T06, EP003-HU03.8-T08, EP003-HU03.8-T09, EP003-HU03.8-T12, EP003-HU03.8-T13 |
| CA-7 | EP003-HU03.8-T01, EP003-HU03.8-T02, EP003-HU03.8-T05, EP003-HU03.8-T06, EP003-HU03.8-T08, EP003-HU03.8-T12, EP003-HU03.8-T13 |
| CA-8 | EP003-HU03.8-T03, EP003-HU03.8-T04, EP003-HU03.8-T06, EP003-HU03.8-T09, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-9 | EP003-HU03.8-T02, EP003-HU03.8-T03, EP003-HU03.8-T06, EP003-HU03.8-T09, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-10 | EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T05, EP003-HU03.8-T06, EP003-HU03.8-T07, EP003-HU03.8-T09, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-11 | EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T06 |
| CA-12 | EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T06, EP003-HU03.8-T09, EP003-HU03.8-T10, EP003-HU03.8-T11 |
| CA-13 | EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T07, EP003-HU03.8-T09, EP003-HU03.8-T14 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP003-HU03.8-T01] [Refactorización] Modelar motivo vigente, cambios de campo y resultado de edición

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-7, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CrossCutting/TaskFieldChange.cs`
- Crear: `Mycroft.Server/Domain/Entities/Workspace/TaskUpdateResult.cs`
- Crear: `Mycroft.Server/Domain/Entities/Workspace/TaskStatusChangeResult.cs`
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Modificar: `Mycroft.Server/Domain/Entities/CrossCutting/ActivityFeedAction.cs`
- Modificar: `Mycroft.Server/Domain/Entities/CrossCutting/ActivityFeedEvent.cs`
- Modificar: `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`
- Modificar: `Mycroft.Server/Domain/Repositories/ITaskStatusRepository.cs`

**Descripción**: Incorporar a `Task` el motivo vigente del estado Bloqueada y operaciones de dominio para inicializarlo, mantenerlo en transiciones y actualizar los campos editables. La actualización produce pares inmutables de campo/valor anterior/valor nuevo y distingue cambio efectivo de no-op. Añadir la acción `TaskUpdated` y resultados de repositorio distintos para actualización/transición aplicada, no-op, tarea no disponible, conflicto concurrente y proyecto archivado. El dominio representa `ProjectArchived` sin consultar infraestructura. Cambiar el motivo cuando la tarea continúa Bloqueada es una edición ordinaria: no crea ni modifica una transición histórica.

**Criterios de aceptación**:
- [ ] El agregado contiene el motivo vigente y lo cambia junto con el estado conforme a `TransitionTo` y las reglas actuales de `ClosedAt`.
- [ ] Una modificación efectiva informa solo los campos que cambian, incluidos los valores anterior y nuevo del motivo cuando corresponda.
- [ ] Una edición sin cambios no muta el agregado; el resultado permite diferenciar no-op, conflicto y recurso no disponible.
- [ ] El resultado del repositorio permite diferenciar el rechazo por proyecto archivado de recurso no disponible y concurrencia.
- [ ] El contrato de cambio de estado puede informar `ProjectArchived` por separado de una tarea no disponible, sin depender de Infrastructure.
- [ ] `TaskUpdated` y sus cambios no permiten modificar posteriormente los datos del evento.
- [ ] Se conservan las reglas existentes de creación y borrado lógico.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Domain/Repositories/ITaskStatusRepository.cs`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `Mycroft.Server/Domain/Entities/CrossCutting/ActivityFeedEvent.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

## Application

### [EP003-HU03.8-T02] [Creación] Definir contratos de lectura/actualización y validación

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskForEditResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/UpdateTaskRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskFieldChangeResponse.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/UpdateTaskRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/TaskHistoryEventResponse.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Dashboard/ActivityItemResponse.cs`
- Modificar: `Mycroft.Server/Application/Ports/Tasks/ITaskReadRepository.cs`

**Descripción**: Definir respuesta plana para precargar título, descripción, horas, proyecto, estado, motivo vigente condicional y `UpdatedAt`; definir petición completa de actualización con marca de concurrencia esperada y sin `OrganizationId`. Añadir al puerto de lectura la consulta por tarea. Extender los contratos de historial/feed para los cambios de campo. El validador sigue las reglas ya aplicadas por `CreateTaskRequestValidator`, incluido motivo obligatorio en estado Bloqueada y longitud máxima de 255, sin modificar el contrato ni las reglas de creación.

**Criterios de aceptación**:
- [ ] La respuesta incluye todos los valores para edición y el motivo vigente solo cuando la tarea está Bloqueada.
- [ ] La petición contiene únicamente campos funcionales aprobados y la marca de concurrencia; no acepta organización del cliente.
- [ ] Los contratos de historial y actividad exponen cambios tipados con valores anterior/nuevo.
- [ ] La validación coincide con la creación en los campos compartidos y limita el motivo a 255 caracteres.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Application/Contracts/Tasks/CreateTaskRequest.cs`
- `Mycroft.Server/Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T03] [Refactorización] Orquestar lectura y actualización autenticadas

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T01, EP003-HU03.8-T02  
**Criterios de aceptación cubiertos**: CA-5, CA-8, CA-9, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskEditConflictException.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskProjectArchivedException.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/ITaskService.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/TaskStatusService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**: Añadir al servicio los casos de uso de obtener detalle y actualizar, aplicando el validador, `ICurrentUser` y resultados de `ITaskRepository` sin depender de Infrastructure. Traducir conflictos concurrentes a `TaskEditConflictException` y los resultados `ProjectArchived` de edición y cambio de estado a `TaskProjectArchivedException`, conservando la diferenciación entre no-op y recurso no disponible. Ante un proyecto archivado, no presentar ninguna operación como aplicada. En la creación existente, pasar al agregado el motivo inicial para que el valor vigente quede persistido desde la creación sin alterar el evento ni las reglas actuales. Registrar manualmente el validador.

**Criterios de aceptación**:
- [ ] Las lecturas y escrituras usan organización y actor autenticados; el cliente no sustituye la organización.
- [ ] El servicio distingue no-op, recurso no disponible y conflicto para el mapeo HTTP.
- [ ] `ProjectArchived` se traduce a `TaskProjectArchivedException`, distinta de `TaskEditConflictException` y del recurso no disponible, sin convertirlo en una actualización exitosa.
- [ ] El servicio de cambio de estado traduce `ProjectArchived` a la misma excepción de aplicación, distinta de tarea no disponible o transición inválida.
- [ ] El motivo de una creación Bloqueada inicializa el valor vigente del agregado y conserva el flujo existente.
- [ ] El validador queda registrado explícitamente en Application DI.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- `Mycroft.Server/Application/DependencyInjection.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`
- `Mycroft.Server/Application/Services/Tasks/TaskStatusService.cs`

## Infrastructure

### [EP003-HU03.8-T04] [Refactorización] Leer el detalle actual para precargar el formulario

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T02, EP003-HU03.8-T05  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-8  
**Estimación**: 1 hora

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`

**Descripción**: Extender el repositorio Dapper existente con la lectura por ID del detalle de edición. Consultar el motivo vigente directamente desde `Tasks`, no reconstruirlo ni modificarlo desde eventos históricos. Limitar por identificador, organización autenticada y tarea no eliminada; no cambiar el grid.

**Criterios de aceptación**:
- [ ] La respuesta incluye título, descripción, horas estimadas, proyecto, estado, `UpdatedAt` y motivo vigente condicional al estado Bloqueada.
- [ ] Una tarea eliminada, inexistente o de otra organización no se devuelve.
- [ ] La consulta parametriza valores y propaga `CancellationToken` con `CommandDefinition`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T05] [Migración] Persistir motivo vigente y cambios de eventos

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T01  
**Criterios de aceptación cubiertos**: CA-5, CA-7, CA-10  
**Estimación**: 2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddTaskEditingData.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddTaskEditingData.Designer.cs` (generado por EF Core)
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskStatusTransitionConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/ActivityFeedEventConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Entities/Workspace/TaskStatusTransition.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Modificar: `.github/context/database/DB_Module_Workspace.md`
- Modificar: `.github/context/database/DB_Module_CrossCutting.md`

**Descripción**: Añadir `Tasks.BlockedReason` como `NVARCHAR(255)` nullable para almacenar el motivo vigente por separado del historial. Añadir detalle nullable de cambios anterior/nuevo a `ActivityFeedEvents` y `TaskStatusTransitions`, serializado como JSON en `NVARCHAR(MAX)`, manteniendo válidos los eventos existentes. La migración inicializa `BlockedReason` de las tareas actualmente Bloqueadas a partir del evento de creación o transición aplicable más reciente; solo actualiza la nueva columna de `Tasks`, sin reescribir ni eliminar eventos históricos. Marcar `UpdatedAt` e `IsDeleted` como tokens de concurrencia EF en la configuración, sin requerir columnas adicionales.

**Criterios de aceptación**:
- [ ] Modelo y snapshot incluyen el motivo vigente y el detalle nullable de ambos tipos de evento.
- [ ] El backfill recupera el último motivo aplicable para tareas actualmente Bloqueadas y no altera registros append-only.
- [ ] Se verifica que las tareas Bloqueadas existentes tienen un motivo recuperable; si faltan fuentes, no se inventan motivos ni se reescribe el historial, y se define la conducta antes de aplicar la migración.
- [ ] Los diccionarios de Workspace y Cross-Cutting documentan columnas, nulabilidad y origen vigente frente a historial.
- [ ] Se genera y revisa migración y SQL; no se aplica a ninguna base de datos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T06] [Refactorización] Guardar edición y evento en una única operación

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T01, EP003-HU03.8-T03, EP003-HU03.8-T05  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7, CA-8, CA-9, CA-10, CA-11, CA-12  
**Estimación**: 2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- Crear: `tests/Unit/Infrastructure/Workspace/TaskRepositoryTests.cs`

**Descripción**: Implementar la actualización de `ITaskRepository` con EF Core: cargar tarea y proyecto dentro de la organización, comprobar en servidor `Project.IsArchived` y la marca `UpdatedAt` esperada antes de mutar la tarea o anexar eventos, y devolver el resultado diferenciado `ProjectArchived` si el proyecto está archivado. Ante cambios efectivos, actualizar `UpdatedAt` en UTC y guardar tarea más eventos en el mismo `SaveChanges`. Sin cambio de estado, insertar un solo evento lógico `TaskUpdated`, incluido el cambio del motivo cuando la tarea permanece Bloqueada. Con cambio de estado, guardar una sola transición lógica con todos los cambios asociados, sin evento adicional `TaskUpdated`; conservar la representación necesaria en las tablas de transición e actividad usadas por sus lectores. El evento incluye actor, fecha y snapshots vigentes. Traducir `DbUpdateConcurrencyException` al resultado de conflicto de Domain. No guardar ni insertar eventos ante no-op ni ante proyecto archivado. Añadir una prueba de repositorio focalizada para el rechazo por archivado.

**Criterios de aceptación**:
- [ ] Motivo y demás campos vigentes se actualizan de forma atómica; los eventos previos no se modifican ni reescriben.
- [ ] Cambiar solo el motivo manteniendo Bloqueada persiste el valor vigente nuevo y un `TaskUpdated` con motivo anterior/nuevo, sin transición.
- [ ] Una edición con cambio de estado guarda una única transición lógica con todos los campos modificados y no inserta `TaskUpdated`.
- [ ] Una marca desactualizada produce conflicto sin sobrescritura; organización, proyecto y tarea se verifican en servidor.
- [ ] Si el proyecto asociado está archivado, la comprobación server-side devuelve `ProjectArchived` antes de mutar la tarea, cambiar `UpdatedAt` o anexar eventos.
- [x] La prueba focalizada verifica que, ante proyecto archivado, los campos de la tarea y `UpdatedAt` permanecen intactos y no se crean eventos de actividad ni transiciones.
- [x] Un no-op no llama a `SaveChanges`, no cambia `UpdatedAt` y no crea eventos.
- [ ] Un fallo de persistencia no deja una edición/evento parcial; no se investiga el error HTTP 500 preexistente del historial.
- [ ] Se conservan los flujos existentes de creación y borrado lógico.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- `tests/Unit/Infrastructure/Workspace/ProjectRepositoryTests.cs`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskStatusRepository.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T07] [Refactorización] Avanzar concurrencia en transiciones de estado existentes

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T01, EP003-HU03.8-T05  
**Criterios de aceptación cubiertos**: CA-10, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskStatusRepository.cs`
- Crear: `tests/Unit/Infrastructure/Workspace/TaskStatusRepositoryTests.cs`

**Descripción**: Actualizar `Tasks.UpdatedAt` en UTC cuando el endpoint actual de transición de estado persista una transición válida. Antes de llamar a `TransitionTo`, avanzar `UpdatedAt` o anexar historial/actividad, verificar server-side que tarea y proyecto pertenecen a la organización y que el proyecto no está archivado. Devolver el resultado `ProjectArchived` para el servicio, sin mutar ni persistir la tarea cuando corresponda. Para un proyecto activo, el agregado mantiene el motivo vigente asociado al nuevo estado y el repositorio guarda la transición y actividad actuales. Así, una edición cuyo formulario se cargó antes de un cambio de estado no puede sobrescribirlo. Añadir prueba focalizada del rechazo por archivado.

**Criterios de aceptación**:
- [ ] Una transición válida avanza `UpdatedAt` en UTC en la misma persistencia que sus registros históricos.
- [ ] Para un proyecto archivado, el repositorio devuelve `ProjectArchived` antes de mutar la tarea o anexar transición/actividad.
- [x] La prueba focalizada confirma que en ese rechazo permanecen intactos estado, campos y `UpdatedAt`, y no se crean transiciones ni eventos de actividad.
- [ ] Una transición inválida o no persistida no se presenta como guardada.
- [ ] Una edición concurrente detecta el `UpdatedAt` avanzado y puede traducirse a HTTP 409.
- [ ] Se conservan las reglas de transición y el comportamiento actual de `ClosedAt`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskStatusRepository.cs`
- `tests/Unit/Infrastructure/Workspace/ProjectRepositoryTests.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T08] [Refactorización] Proyectar cambios en historial y actividad con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T02, EP003-HU03.8-T05, EP003-HU03.8-T06  
**Criterios de aceptación cubiertos**: CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Tasks/TaskHistoryReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Dashboard/ActivityFeedReadRepository.cs`

**Descripción**: Ampliar las consultas Dapper para incorporar `TaskUpdated` al historial y los cambios de transiciones, y proyectar en Home los cambios de ediciones/transiciones desde `ActivityFeedEvents`. Deserializar el detalle JSON al contrato plano compartido, manteniendo actor, fecha, estados, motivo y snapshots actuales. Preservar el aislamiento por organización, el orden y la legibilidad de eventos históricos sin detalle.

**Criterios de aceptación**:
- [ ] El historial distingue `TaskUpdated` y `TaskStatusChanged` y devuelve cambios anterior/nuevo junto con actor y fecha.
- [ ] El feed incluye cambios de `TaskUpdated` y de transiciones sin duplicar la entrada lógica.
- [ ] Eventos anteriores con detalle nulo siguen siendo legibles; las consultas mantienen filtros tenant y orden actual.
- [ ] No se diagnostica ni corrige el error HTTP 500 preexistente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Infrastructure/Repositories/Tasks/TaskHistoryReadRepository.cs`
- `Mycroft.Server/Infrastructure/Repositories/Dashboard/ActivityFeedReadRepository.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

## Mycroft.Server

### [EP003-HU03.8-T09] [Refactorización] Exponer endpoints autenticados de detalle y edición

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T03, EP003-HU03.8-T04, EP003-HU03.8-T06, EP003-HU03.8-T07  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-8, CA-9, CA-10, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/TasksController.cs`
- Crear: `tests/Unit/API/TasksControllerTests.cs`

**Descripción**: Añadir `GET api/v1/tasks/{id:guid}` para obtener el detalle y `PUT api/v1/tasks/{id:guid}` para actualizarlo usando solo Application. Tomar actor y organización del contexto autenticado. Mapear validación, tarea/proyecto no disponible y conflicto concurrente a 400, 404 y 409. Mapear `TaskProjectArchivedException` tanto en PUT como en el endpoint existente `PATCH api/v1/tasks/{id:guid}/status` a `409 Conflict` con un `ProblemDetails.detail` igual a «Este proyecto está archivado y no admite modificaciones», distinto de la respuesta de concurrencia. Mantener el contrato normal de PATCH y responder 204 al cambio válido. Añadir una prueba focalizada del mapeo del PATCH archivado y conservar los endpoints existentes de creación, historial y borrado.

**Criterios de aceptación**:
- [ ] GET solo devuelve detalles dentro de la organización autenticada y responde 404 ante tarea no disponible.
- [ ] PUT no acepta organización del body y responde 204 tras operación aceptada, incluido no-op sin eventos.
- [ ] Validación devuelve 400, recurso no disponible 404 y concurrencia 409.
- [ ] El resultado de proyecto archivado devuelve 409 y el mensaje funcional exacto de CA-12 en la respuesta; no se confunde con concurrencia.
- [ ] PATCH status devuelve 409 con el mismo `ProblemDetails.detail` exacto cuando Application comunica `TaskProjectArchivedException`.
- [x] La prueba focalizada del controller verifica status 409 y el detalle exacto para PATCH, y la prueba del PUT conserva la misma respuesta funcional.
- [ ] Los endpoints requieren la autorización ya aplicada al controller.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Controllers/TasksController.cs`
- `tests/Unit/API/ProjectsControllerTests.cs`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

## Frontend

### [EP003-HU03.8-T10] [Creación] Añadir tipos, servicios y hooks para editar tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T02, EP003-HU03.8-T09  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-6, CA-8, CA-9, CA-10, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/hooks/useTaskForEdit.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useUpdateTask.ts`
- Modificar: `mycroft.client/src/features/tasks/types/taskDto.ts`
- Modificar: `mycroft.client/src/features/tasks/services/tasksApi.ts`

**Descripción**: Añadir tipos estrictos para detalle, petición con `updatedAt` y cambios; ampliar `tasksApi` con GET y PUT autenticados y crear hooks TanStack Query para carga/actualización. La mutación invalida tareas, historial y la clave de actividad de Home que implementará T13. No añadir paquetes.

**Criterios de aceptación**:
- [ ] Los tipos coinciden con los contratos API y no usan `any` ni organización enviada por cliente.
- [ ] La consulta maneja carga/error/no disponible y la mutación conserva errores 400/404/409, incluido el `ProblemDetails.detail` específico de proyecto archivado.
- [ ] Tras éxito se invalidan tareas, historial y actividad; antes del éxito no se presentan cambios guardados.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/src/features/tasks/hooks/useTaskHistory.ts`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T11] [Refactorización] Completar formulario de edición desde el grid

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T10  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-8, CA-9, CA-10, CA-12  
**Estimación**: 2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.css`
- Crear: `mycroft.client/src/features/tasks/components/TaskEditModal.test.tsx`

**Descripción**: Sustituir el placeholder ya conectado a «Editar» por el formulario con campos y validaciones de `CreateTaskModal`, usando el detalle para precargar título, descripción, horas, proyecto, estado y motivo vigente cuando Bloqueada, además del catálogo existente `useProjects`. Enviar `updatedAt`. Conservar entrada ante errores. Para el conflicto concurrente previsto en CA-10, permitir recargar los valores actuales; para el `409` de proyecto archivado, mostrar el mensaje exacto «Este proyecto está archivado y no admite modificaciones» y no presentar la edición como exitosa. El cambio del motivo manteniendo Bloqueada debe poder guardarse y solo confirmarse como edición exitosa tras respuesta aceptada. Mantener permisos/visibilidad existentes.

**Criterios de aceptación**:
- [ ] El modal muestra carga, error/recurso no disponible y formulario precargado, incluido el motivo vigente si está Bloqueada.
- [ ] Campos y reglas coinciden con `CreateTaskModal`; se permite cambiar el motivo manteniendo Bloqueada.
- [ ] El 409 informa del conflicto y permite recargar; los errores conservan los valores introducidos.
- [ ] El 409 por proyecto archivado muestra «Este proyecto está archivado y no admite modificaciones», distinto del conflicto concurrente, y no comunica éxito.
- [x] Una prueba focalizada verifica que el 409 por proyecto archivado muestra el mensaje exacto y no presenta la edición como guardada.
- [ ] Solo se cierra y confirma tras éxito; un no-op no comunica que los datos fueron modificados.
- [ ] La acción «Editar» conserva sus condiciones actuales.
- [ ] `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client -- TaskEditModal.test.tsx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- `mycroft.client/src/features/tasks/hooks/useProjects.ts`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T12] [Refactorización] Mostrar cambios en el historial individual

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T08, EP003-HU03.8-T10  
**Criterios de aceptación cubiertos**: CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/types/taskHistory.ts`
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.css`

**Descripción**: Añadir `TaskUpdated` a la unión de eventos y representar en el historial cada campo con valores anterior/nuevo, actor y fecha. Las transiciones editadas se presentan una sola vez con estado y demás cambios; mantener la presentación de creación, motivo y eventos históricos sin detalle. No incluir diagnóstico ni corrección del error HTTP 500 preexistente.

**Criterios de aceptación**:
- [ ] `TaskUpdated` se etiqueta «Tarea actualizada» y muestra los pares anterior/nuevo recibidos.
- [ ] La transición editada muestra una única entrada con todos los cambios devueltos.
- [ ] Eventos históricos sin detalle siguen siendo legibles y TypeScript permanece estrictamente tipado.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/tasks/types/taskHistory.ts`
- `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T13] [Refactorización] Mostrar cambios en actividad reciente de Home

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T08, EP003-HU03.8-T10  
**Criterios de aceptación cubiertos**: CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/dashboard/types/dashboardDto.ts`
- Modificar: `mycroft.client/src/features/dashboard/components/DashboardHomePage.tsx`
- Modificar: `mycroft.client/src/features/dashboard/hooks/useDashboardSummary.ts`

**Descripción**: Extender el tipo y la presentación del feed para `TaskUpdated` y los pares de cambios de ediciones/transiciones. Hacer que la consulta de actividad use la clave `dashboard-activity` de TanStack Query para que la invalidación tras editar actualice Home; conservar el comportamiento actual del resumen de métricas y el formato de eventos existentes.

**Criterios de aceptación**:
- [ ] Home distingue actualización de tarea y transición, y muestra actor, fecha y cambios anterior/nuevo.
- [ ] Las transiciones con campos editados mantienen una sola entrada lógica en el feed.
- [ ] La invalidación posterior a edición actualiza actividad sin alterar el resumen ni otras acciones existentes.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/dashboard/types/dashboardDto.ts`
- `mycroft.client/src/features/dashboard/hooks/useDashboardSummary.ts`
- `mycroft.client/src/features/dashboard/components/DashboardHomePage.tsx`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`

### [EP003-HU03.8-T14] [Refactorización] Mostrar el rechazo por proyecto archivado en Kanban

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.8-T09  
**Criterios de aceptación cubiertos**: CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.test.tsx`

**Descripción**: Asegurar que un rechazo 409 de PATCH status propaga y muestra en el tablero el detalle exacto «Este proyecto está archivado y no admite modificaciones», y que el rollback optimista conserva la tarea en su estado previo. Reutilizar la presentación de error del tablero y el parseo `ProblemDetails.detail` existente en `tasksApi`; no añadir dependencias ni cambiar reglas/transiciones del Kanban.

**Criterios de aceptación**:
- [ ] Ante un PATCH rechazado por proyecto archivado, el Kanban presenta el aviso exacto «Este proyecto está archivado y no admite modificaciones» en un elemento accesible de alerta.
- [ ] La tarea vuelve a su columna original tras el 409 y no se anuncia una transición exitosa.
- [x] Una prueba focalizada del componente verifica el aviso y la conservación del estado anterior.
- [ ] `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client -- TaskKanbanBoard.test.tsx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- `mycroft.client/src/features/tasks/hooks/useChangeTaskStatus.ts`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.8-edicion-de-tareas/spec.md`
