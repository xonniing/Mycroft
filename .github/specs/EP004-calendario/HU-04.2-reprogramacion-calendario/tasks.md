# HU-04.2 — Reprogramar tareas desde el calendario

## Resumen
- Total de tareas: 7
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server/API, Frontend
- Archivos a crear: 12
- Archivos a modificar: 16
- Archivos a eliminar: 0
- Estimación total: 7-14 horas (0.9-1.75 días)

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1, CA-2, CA-3 | EP04-HU04.2-T01, EP04-HU04.2-T02, EP04-HU04.2-T03, EP04-HU04.2-T05, EP04-HU04.2-T06 |
| CA-4, CA-6, CA-10 | EP04-HU04.2-T02, EP04-HU04.2-T03, EP04-HU04.2-T04, EP04-HU04.2-T05, EP04-HU04.2-T06 |
| CA-5 | EP04-HU04.2-T02, EP04-HU04.2-T03, EP04-HU04.2-T04 |
| CA-7, CA-9, CA-11 | EP04-HU04.2-T05, EP04-HU04.2-T06 |
| CA-8 | EP04-HU04.2-T03, EP04-HU04.2-T06 |
| CA-12 | EP04-HU04.2-T07 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Domain
### [EP04-HU04.2-T01] [Creación] Regla de dominio para reprogramar DueDate

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Modificar: `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`
- Crear: `tests/Unit/Domain/Workspace/TaskDueDateReschedulingTests.cs`

**Descripción**:
Agregar una operación de dominio para reprogramar una tarea con vencimiento existente a otro día, conservando su hora y registrando el cambio. Extender el contrato de repositorio para la escritura concurrente de la fecha. La tarea sin `DueDate` no se selecciona ni se modifica desde el calendario.

**Criterios de aceptación**:
- [ ] La operación sustituye el día y conserva exactamente la hora existente de `DueDate`.
- [ ] Una tarea sin `DueDate` no se puede reprogramar por esta operación.
- [ ] La operación deja los demás campos sin cambios y produce el cambio de auditoría correspondiente.
- [ ] Domain no depende de Application, Infrastructure ni ASP.NET Core; las pruebas cubren hora preservada y ausencia de fecha.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`

## Application

### [EP04-HU04.2-T02] [Creación] Servicio autorizado de reprogramación

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T01, EP04-HU04.1-T01, EP04-HU04.3-T02  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/RescheduleTaskDueDateRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskDueDateUpdateContext.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/ITaskDueDateService.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskDueDateService.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/RescheduleTaskDueDateRequestValidator.cs`
- Crear: `tests/Unit/Application/Tasks/TaskDueDateServiceTests.cs`
- Modificar: `Mycroft.Server/Application/Ports/Tasks/ITaskReadRepository.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Calendar/CalendarTaskResponse.cs`
- Modificar: `Mycroft.Server/Application/Services/Calendar/CalendarService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Definir el request con fecha destino y `ExpectedUpdatedAt`, cargar el contexto actual tenant-scoped para autorizar el cambio, y permitirlo únicamente a la persona asignada o al rol `Manager`. Añadir a la respuesta de calendario los metadatos no visuales de concurrencia y una capacidad de edición calculada por el servidor para que el cliente pueda deshabilitar la interacción.

**Criterios de aceptación**:
- [ ] El servicio permite actualizar solo a la persona asignada o a `UserRole.Manager`; no amplía el permiso a otros roles.
- [ ] El contexto de tarea se lee mediante un puerto de Application y se valida dentro de la organización autenticada.
- [ ] El request valida la fecha destino y requiere el timestamp esperado para detectar concurrencia.
- [ ] La respuesta del calendario incluye `UpdatedAt` y `CanReschedule` como metadatos de interacción; no cambia el contenido visible aprobado.
- [ ] El servicio y validador se registran manualmente en DI; pruebas de Application cubren asignada, Manager, no autorizado y conflicto.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `Mycroft.Server/Application/Services/Identity/ICurrentUser.cs`
- `Mycroft.Server/Application/Services/Tasks/TaskTrashService.cs`

## Infrastructure

### [EP04-HU04.2-T03] [Refactorización] Persistir reprogramación con concurrencia y archivado

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T02, EP04-HU04.1-T02, EP04-HU04.3-T03  
**Criterios de aceptación cubiertos**: CA-2, CA-4, CA-5, CA-6, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- Crear: `tests/Unit/Infrastructure/Workspace/TaskDueDateRepositoryTests.cs`

**Descripción**:
Implementar la lectura del contexto requerido para autorización y la escritura EF Core que compara `ExpectedUpdatedAt`, rechaza conflictos, verifica proyecto no archivado y persiste únicamente el día nuevo conservando la hora. Aplicar los resultados dentro de la organización y propagar actividad/auditoría con la infraestructura existente.

**Criterios de aceptación**:
- [ ] La lectura Dapper devuelve solo datos de la organización y excluye tareas eliminadas.
- [ ] EF Core no guarda el cambio si el timestamp no coincide, la tarea no está disponible o el proyecto está archivado.
- [ ] Ante concurrencia devuelve el resultado de conflicto sin dejar actividad ni transición parcial.
- [ ] Una operación exitosa mantiene la hora previa, actualiza `DueDate` y conserva los demás datos.
- [ ] No se requiere migración: `DueDate` y `UpdatedAt` ya existen; las pruebas cubren éxito, conflicto y proyecto archivado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF15_Project_Archiving.md`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`

## Mycroft.Server/API

### [EP04-HU04.2-T04] [Refactorización] Exponer PATCH de fecha de vencimiento

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T02, EP04-HU04.2-T03  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/TasksController.cs`
- Crear: `tests/Unit/API/TaskDueDateControllerTests.cs`

**Descripción**:
Exponer el endpoint aprobado por RF09 `PATCH /api/v1/tasks/{id}/due-date`, invocar el servicio de Application y traducir errores de validación, autorización, inexistencia, conflicto y archivado a respuestas HTTP.

**Criterios de aceptación**:
- [ ] La ruta recibe la fecha destino y `ExpectedUpdatedAt` y responde `204` al guardar.
- [ ] Responde `400` por request inválido, `401` sin sesión, `403` sin permiso, `404` para tarea no disponible y `409` por concurrencia o proyecto archivado.
- [ ] El controller no llama directamente a repositorios, DbContext ni SQL.
- [ ] Las pruebas de API verifican los códigos definidos; `dotnet build Mycroft.slnx` pasa.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- `.github/docs/functional-requirement/RF15_Project_Archiving.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `Mycroft.Server/Controllers/TasksController.cs`

## Frontend

### [EP04-HU04.2-T05] [Creación] Mutación optimista para reprogramar

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T04, EP04-HU04.1-T04  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-6, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/calendar/hooks/useRescheduleTask.ts`
- Crear: `mycroft.client/src/features/calendar/hooks/useRescheduleTask.test.ts`
- Modificar: `mycroft.client/src/features/tasks/services/tasksApi.ts`
- Modificar: `mycroft.client/src/features/calendar/types/calendarTask.ts`

**Descripción**:
Agregar la llamada al endpoint y una mutación React Query para actualizar el evento inmediatamente. Guardar snapshot de caché y revertirlo ante error; ante `409`, invalidar los datos para exigir recarga; ante otros errores mostrar «Error al guardar».

**Criterios de aceptación**:
- [ ] El request envía fecha destino y timestamp observado al cargar el calendario.
- [ ] La mutación actualiza optimistamente la fecha visible sin alterar otros campos.
- [ ] Cualquier fallo restaura el valor previo; un `409` invalida la consulta y solicita recargar.
- [ ] Un error distinto de conflicto presenta «Error al guardar».
- [ ] Pruebas de Vitest cubren éxito, rollback, conflicto e invalidación; build y lint frontend pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `mycroft.client/src/features/calendar/hooks/useCalendarTasks.ts`
- `mycroft.client/src/features/tasks/hooks/useUpdateTask.ts`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/package.json`

### [EP04-HU04.2-T06] [Refactorización] Integrar drag-and-drop y edición desde calendario

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T05, EP04-HU04.1-T06, EP04-HU04.1-T07, EP04-HU04.3-T06  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-7, CA-8, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/calendar/components/CalendarPage.tsx`
- Modificar: `mycroft.client/src/features/calendar/components/CalendarPage.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.test.tsx`

**Descripción**:
Conectar eventos de FullCalendar con la mutación de reprogramación. Permitir drag únicamente cuando `canReschedule` sea verdadero; al hacer clic abrir el modal compartido de edición. Pasar permiso para que la edición del vencimiento quede deshabilitada a quien no sea asignado ni Manager; la eliminación del campo permanece cubierta por HU-04.3.

**Criterios de aceptación**:
- [ ] Una persona autorizada puede arrastrar una tarea en vistas semanal y mensual y se conserva la hora.
- [ ] Una tarea que sale del periodo desaparece tras confirmarse el guardado.
- [ ] Una persona no autorizada no puede arrastrar ni cambiar el campo de vencimiento; la API continúa siendo la autoridad final.
- [ ] El clic sobre una tarea abre `TaskEditModal` con su identificador y respeta el permiso de edición de `DueDate`.
- [ ] Si el request falla, se revierte la posición y se presenta el mensaje/error de recarga correspondiente.
- [ ] Las pruebas de Vitest cubren drop autorizado, bloqueo de interacción y apertura del modal; build, lint y tests frontend pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `mycroft.client/src/features/calendar/components/CalendarPage.tsx`
- `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`

### [EP04-HU04.2-T07] [Refactorización] Refrescar calendario tras editar una tarea

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.2-T06, EP04-HU04.3-T06  
**Criterios de aceptación cubiertos**: CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/hooks/useUpdateTask.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useUpdateTask.test.ts`

**Descripción**:
Al actualizar correctamente una tarea desde el modal abierto en el calendario, invalidar la consulta de calendario mediante el prefijo `['calendar-tasks']` para que las consultas activas se vuelvan a cargar con su periodo y filtros actuales. El resultado debe reflejar el nuevo día de `DueDate`; si se quita la fecha o queda fuera del periodo, la tarea debe dejar de aparecer en esa vista.

**Criterios de aceptación**:
- [ ] `useUpdateTask` invalida la clave base `['calendar-tasks']` tras una actualización exitosa, sin alterar los filtros ni el periodo visibles.
- [ ] El calendario vuelve a mostrar la tarea en su nueva fecha después de cambiar `DueDate` desde el modal.
- [ ] La tarea desaparece del periodo actual si se elimina `DueDate` o la nueva fecha queda fuera de dicho periodo.
- [ ] Las pruebas verifican la invalidación/refetch después del éxito; un error no se trata como guardado exitoso.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.2-reprogramacion-calendario/spec.md`
- `mycroft.client/src/features/tasks/hooks/useUpdateTask.ts`
- `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- `mycroft.client/src/features/calendar/hooks/useCalendarTasks.ts`
- `mycroft.client/package.json`

## Advertencias
- No se encontraron `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se siguieron los contextos disponibles y el código existente.
- No se encontró una spec local de HU-03.8; se verificaron los contratos y controles de archivado directamente en `TaskService`, `TaskEditModal` y RF15.
