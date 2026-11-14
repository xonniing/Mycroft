# HU-03.6 — Seleccionar el estado inicial al crear una tarea

## Resumen
- Total de tareas: 6
- Capas afectadas: Domain, Application, Infrastructure, Frontend
- Archivos a crear: 1 migración EF Core (archivos `.cs` y `.Designer.cs`) y pruebas enfocadas donde no exista cobertura equivalente
- Archivos a modificar: contratos, dominio, persistencia, historial y formulario de creación
- Estimación total: 6-12 horas (1-2 horas por tarea)

## Advertencias de contexto
- Existen `.github/context/architecture.md`, `.github/context/coding-standards.md` y los documentos de base de datos `DB_Module_Workspace.md` y `DB_Module_CrossCutting.md`.
- No existen `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se deben seguir los patrones del código existente.
- La configuración de servicios es manual. Se reutilizan el endpoint `POST /api/v1/tasks`, `TaskService`, `TaskRepository` y los servicios actuales; no se prevé agregar servicios ni registros DI.
- La selección inicial conserva los cinco valores actuales de `TaskStatus`; no se crean catálogos ni estados personalizados.
- Las migraciones se generan y revisan, pero no se aplican desde este entorno ni automáticamente al iniciar la API.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.6-T05 |
| CA-2 | EP003-HU03.6-T02, EP003-HU03.6-T05 |
| CA-3 | EP003-HU03.6-T01, EP003-HU03.6-T02, EP003-HU03.6-T03, EP003-HU03.6-T05 |
| CA-4 | EP003-HU03.6-T01, EP003-HU03.6-T02, EP003-HU03.6-T03, EP003-HU03.6-T04, EP003-HU03.6-T05, EP003-HU03.6-T06 |
| CA-5 | EP003-HU03.6-T01, EP003-HU03.6-T02, EP003-HU03.6-T03 |
| CA-6 | EP003-HU03.6-T01, EP003-HU03.6-T03, EP003-HU03.6-T04, EP003-HU03.6-T06 |
| CA-7 | EP003-HU03.6-T01, EP003-HU03.6-T05 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP003-HU03.6-T01] [Refactorización] Permitir estado inicial explícito en una tarea

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Modificar: `Mycroft.Server/Domain/Entities/CrossCutting/ActivityFeedEvent.cs`
- Modificar: `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`
- Modificar o crear pruebas en: `tests/Unit/Domain/Workspace/`

**Descripción**:
Extender las operaciones de creación del dominio para aceptar uno de los valores existentes de `TaskStatus` y el motivo opcional del estado inicial. La tarea creada como `Done` debe establecer `ClosedAt` en UTC; la creada como `Blocked` debe conservar el motivo para el evento de creación. Mantener sin cambios las reglas de transición posteriores y validar el motivo con la regla existente de no vacío y máximo 255 caracteres.

**Criterios de aceptación**:
- [ ] La tarea puede crearse con cualquiera de los cinco valores definidos en `TaskStatus`; no se introducen nuevos estados.
- [ ] La creación en `Done` establece `ClosedAt` con un instante UTC.
- [ ] La creación en `Blocked` requiere motivo no vacío de hasta 255 caracteres.
- [ ] El evento `TaskCreated` puede representar `NewStatus` y un `Reason` opcional sin atribuir una transición previa inexistente.
- [ ] Las transiciones actuales y sus reglas permanecen intactas.
- [ ] Las pruebas de dominio existentes pasan y cubren las nuevas reglas.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `spec.md`

## Application

### [EP003-HU03.6-T02] [Refactorización] Incluir estado y motivo en la creación de tareas

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.6-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/CreateTaskRequest.cs`
- Modificar: `Mycroft.Server/Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- Modificar o crear pruebas en: `tests/Unit/Application/Tasks/`

**Descripción**:
Ampliar el contrato existente de creación para recibir el estado seleccionado y un motivo nullable. Validar que el estado pertenezca al enum vigente, que sea obligatorio y que, para `Blocked`, el motivo cumpla la regla aprobada. Orquestar la creación conservando el usuario, organización y validación de proyecto obtenidos del contexto autenticado. No crear un endpoint nuevo.

**Criterios de aceptación**:
- [ ] `CreateTaskRequest` incluye el estado y el motivo opcional sin aceptar `OrganizationId` ni datos de identidad del cliente.
- [ ] La validación rechaza estado ausente o fuera del enum y rechaza motivo ausente, vacío o mayor de 255 caracteres cuando el estado es `Blocked`.
- [ ] `TaskService` pasa estado y motivo a la creación/persistencia del dominio.
- [ ] Se conserva la validación existente de título, descripción, horas y proyecto, así como el aislamiento por organización.
- [ ] Las pruebas de Application existentes pasan y cubren validación de estado y motivo.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `spec.md`

## Infrastructure

### [EP003-HU03.6-T03] [Migración] Persistir estado inicial y motivo en el evento de creación

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.6-T01, EP003-HU03.6-T02  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/ActivityFeedEventConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Crear mediante EF Core: `Mycroft.Server/Infrastructure/Persistence/Migrations/{timestamp}_AddTaskCreationStatusReason.cs` y su archivo `.Designer.cs`
- Modificar: `.github/context/database/DB_Module_CrossCutting.md`

**Descripción**:
Persistir el estado inicial en `ActivityFeedEvents.NewStatus` y el motivo cuando la creación sea `Blocked`, dentro de la misma escritura que guarda la tarea y su evento `TaskCreated`. Añadir la columna nullable necesaria para el motivo y documentar el esquema. La migración debe ser reversible y no debe aplicarse desde este entorno ni al iniciar la API.

**Criterios de aceptación**:
- [ ] La creación guarda tarea y evento `TaskCreated` en una única operación persistente, incluyendo estado y motivo cuando corresponda.
- [ ] `ActivityFeedEvents` persiste `Reason` nullable, con longitud máxima de 255 caracteres.
- [ ] La migración y el snapshot EF Core coinciden y la migración tiene operación de reversión.
- [ ] El esquema documentado refleja el estado y motivo opcional del evento de creación.
- [ ] No se ejecuta `dotnet ef database update`, no se aplica la migración y no se agrega aplicación automática al arranque.
- [ ] `dotnet build Mycroft.slnx` y `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/ActivityFeedEventConfiguration.cs`
- `.github/copilot-instructions.md`
- `spec.md`

### [EP003-HU03.6-T04] [Refactorización] Proyectar estado inicial y motivo en el historial

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.6-T03  
**Criterios de aceptación cubiertos**: CA-4, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Tasks/TaskHistoryReadRepository.cs`
- Modificar o crear pruebas en: `tests/Unit/Infrastructure/`

**Descripción**:
Actualizar la consulta Dapper del historial para devolver `NewStatus` y `Reason` desde el evento `TaskCreated`, en vez de proyectarlos como nulos. Mantener intacta la lectura de transiciones posteriores y el aislamiento por `TaskId` y `OrganizationId`.

**Criterios de aceptación**:
- [ ] Un evento `TaskCreated` devuelve el estado inicial en `NewStatus`.
- [ ] Si el estado inicial es `Blocked`, el historial devuelve el motivo guardado.
- [ ] Los eventos de creación antiguos sin estado/motivo y las transiciones existentes siguen leyéndose correctamente.
- [ ] La consulta mantiene el filtro de organización y el orden actual del historial.
- [ ] `dotnet build Mycroft.slnx` y `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Application/Contracts/Tasks/TaskHistoryEventResponse.cs`
- `Mycroft.Server/Infrastructure/Repositories/Tasks/TaskHistoryReadRepository.cs`
- `spec.md`

## Mycroft.Server

No se requiere una tarea independiente de Controller: `TasksController` ya acepta `CreateTaskRequest` en el endpoint autenticado `POST /api/v1/tasks`. T02 modifica el contrato consumido por el endpoint sin añadir rutas ni cambiar los códigos HTTP existentes.

## Frontend

### [EP003-HU03.6-T05] [Refactorización] Elegir estado y motivo en el formulario de nueva tarea

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.6-T02  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/types/taskDto.ts`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.css` solo si hace falta adaptar el layout del formulario

**Descripción**:
Añadir al formulario un selector requerido sin valor preseleccionado, usando las etiquetas españolas de los cinco valores actuales de `TaskStatus`. Al elegir `Blocked`, mostrar y validar el campo de motivo con máximo de 255 caracteres. Enviar el estado y motivo en el POST actual, mapear los errores de validación devueltos por el servidor y conservar el resto del flujo del formulario.

**Criterios de aceptación**:
- [ ] El selector presenta Por hacer, En curso, En revisión, Completada y Bloqueada, sin estado preseleccionado.
- [ ] El formulario no se envía hasta elegir estado y completar los campos obligatorios vigentes.
- [ ] Al elegir Bloqueada se solicita un motivo no vacío de hasta 255 caracteres; en otros estados no se requiere motivo.
- [ ] El POST envía el estado elegido y el motivo para `Blocked` mediante el contrato existente.
- [ ] Las pruebas del modal cubren la selección obligatoria, validación condicional del motivo y payload enviado.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`
- `mycroft.client/src/features/tasks/types/taskDto.ts`
- `spec.md`

### [EP003-HU03.6-T06] [Refactorización] Mostrar el estado inicial en el historial de tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.6-T04  
**Criterios de aceptación cubiertos**: CA-4, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/types/taskHistory.ts`
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskHistoryPage.test.tsx`

**Descripción**:
Ampliar el tipo discriminado del historial para que `TaskCreated` pueda incluir el estado inicial y, si está bloqueada, el motivo. Presentar el estado inicial con su etiqueta localizada en la entrada «Tarea creada», y mostrar el motivo de bloqueo cuando corresponda. Mantener el formato de los cambios de estado posteriores.

**Criterios de aceptación**:
- [ ] Un evento `TaskCreated` con `NewStatus` muestra la etiqueta localizada del estado inicial.
- [ ] Una creación en `Blocked` muestra también el motivo persistido.
- [ ] Los eventos históricos antiguos sin estado siguen renderizando correctamente.
- [ ] Las transiciones posteriores conservan su presentación actual de estado anterior, nuevo y motivo.
- [ ] La prueba del historial cubre estado inicial normal, estado inicial bloqueado con motivo y evento antiguo sin estado.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `mycroft.client/src/features/tasks/types/taskHistory.ts`
- `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `spec.md`
