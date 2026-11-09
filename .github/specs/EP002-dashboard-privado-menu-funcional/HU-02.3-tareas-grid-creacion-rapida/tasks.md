# HU-02.3 — Grid de tareas y creación rápida

## Resumen
- Total de tareas: 12
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 32
- Archivos a modificar: 12
- Estimación total: 12-24 horas
- Pendientes técnicos: configurar y verificar que Dapper y EF Core usan `ConnectionStrings:DefaultConnection`. T12 consume el almacenamiento append-only común de HU-02.2.
- RF08: esta HU integra el grid aprobado en `/tasks`; no se presupone ownership distinto ni se crea un grid duplicado.
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar los diccionarios existentes y arquitectura/coding standards.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1, CA-2, CA-3, CA-4, CA-5, CA-12 | EP02-HU02.3-T05, EP02-HU02.3-T06, EP02-HU02.3-T07, EP02-HU02.3-T09, EP02-HU02.3-T10 |
| CA-6, CA-11 | EP02-HU02.3-T08, EP02-HU02.3-T10, EP02-HU02.3-T11 |
| CA-7, CA-8 | EP02-HU02.3-T01, EP02-HU02.3-T02, EP02-HU02.3-T03, EP02-HU02.3-T11 |
| CA-9, CA-10 | EP02-HU02.3-T03, EP02-HU02.3-T04, EP02-HU02.3-T12 |
| HU-02.2 CA-6, CA-8 | EP02-HU02.3-T12 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.3-T01] [Refactorización] Añadir horas estimadas a Task

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Crear: `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`

**Descripción**:
Añadir a Task el campo de horas estimadas como entero obligatorio y mayor que cero. No introducir un máximo no especificado por la PO. Definir aquí el contrato Domain de escritura `ITaskRepository`; los puertos de lectura pertenecen a Application.

**Criterios de aceptación**:
- [ ] La entidad contiene el valor entero requerido para horas estimadas.
- [ ] La creación/modificación de dominio rechaza valores no positivos conforme al patrón vigente de la entidad.
- [ ] No se introducen propiedades ajenas a esta HU.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`

## Infrastructure

### [EP02-HU02.3-T02] [Migración] Persistir horas estimadas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T01
**Criterios de aceptación cubiertos**: CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddEstimatedHoursToTasks.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddEstimatedHoursToTasks.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Modificar: `.github/context/database/DB_Module_Workspace.md`

**Descripción**:
Mapear `EstimatedHours` como entero obligatorio en `Tasks` y generar/revisar el artefacto de migración EF Core para completar las filas históricas existentes con `1` antes de dejar la columna `NOT NULL`. La migración no debe dejar un default permanente: las tareas nuevas deben recibir explícitamente el valor obligatorio, entero y mayor que cero, sin máximo aprobado. La migración no se aplica a ninguna base de datos en esta tarea.

**Criterios de aceptación**:
- [ ] El mapeo persiste el valor requerido y es coherente con la entidad.
- [ ] La migración y el snapshot EF Core reflejan el cambio.
- [ ] El backfill asigna `1` a las tareas históricas existentes y la columna queda `NOT NULL`.
- [ ] No queda un default permanente en EF Core ni en la base de datos que sustituya el valor obligatorio de tareas nuevas.
- [ ] El diccionario Workspace documenta el nuevo campo y su regla.
- [ ] No se ejecuta `dotnet ef database update` ni se incorpora auto-migración en `Program.cs`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`

### [EP02-HU02.3-T05] [Configuración] Añadir Dapper y fábrica de conexiones para lecturas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; ninguna dependencia de esquema  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Mycroft.Server.csproj`
- Crear: `Mycroft.Server/Infrastructure/Persistence/IDbConnectionFactory.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/SqlConnectionFactory.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Instalar Dapper, encapsular la creación de conexiones SQL para lecturas y registrar manualmente la fábrica en Infrastructure DI. La fábrica obtiene `ConnectionStrings:DefaultConnection`, la misma configuración de base SQL que usa EF Core; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No crear otra clave/cadena de lectura ni configurar una réplica.

**Criterios de aceptación**:
- [ ] Dapper está referenciado explícitamente y la conexión se crea fuera de Controllers.
- [ ] La fábrica usa `ConnectionStrings:DefaultConnection`, sin definir una clave/cadena de lectura adicional; la configuración efectiva se verifica y no incluye secretos.
- [ ] Las conexiones Dapper se administran separadamente de las conexiones EF Core; no se comparte una instancia física `SqlConnection` ni se usa réplica en el MVP.
- [ ] DI es explícita y no usa assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Program.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

### [EP02-HU02.3-T06] [Creación] Implementar lectura filtrada y paginada de tareas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T03, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Repositories/Workspace/ProjectReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar consultas Dapper parametrizadas para `GET /api/v1/tasks` y `GET /api/v1/projects`. La lectura de tareas devuelve filas y total para `TaskListResponse`, usa paginación 1-based (default `page=1`, `pageSize=50`, máximo 50), y obtiene la ordenación de un mapeo estático de la allowlist de `TaskFilterRequest`; no interpola SQL con valores recibidos. La lectura de proyectos devuelve proyecciones `ProjectDto` solo de la organización autenticada y una lista vacía si no hay proyectos. Aplicar explícitamente `OrganizationId` en ambas consultas y los filtros de usuario solicitados; no confiar en IDs de tenant enviados por el cliente, global query filters ni autorización por membresía de proyecto.

**Criterios de aceptación**:
- [ ] El repositorio de tareas aplica `status`, `assigneeId` y `projectId` como filtros parametrizados con semántica AND; si los tres se omiten, aplica el usuario de sesión y los estados activos de CA-2. La proyección de cada elemento incluye `id`, `title` y `status`, además de los demás campos requeridos por el grid.
- [ ] La paginación calcula el offset desde `page` 1-based, usa defaults `page=1` y `pageSize=50`, nunca lee más de 50 tareas por página y devuelve el total para `totalCount`.
- [ ] La ordenación usa únicamente un mapeo estático de la allowlist declarada en `TaskFilterRequest` y las columnas ordenables existentes; ningún valor de `sortBy` o `sortDirection` se concatena/interpola en SQL.
- [ ] Cada query de tareas y proyectos recibe y aplica explícitamente `OrganizationId` derivado de la sesión; no depende de global query filters ni valida membresía de proyecto.
- [ ] La lectura de proyectos devuelve únicamente filas de la organización autenticada como `ProjectDto` y devuelve una lista vacía si no hay proyectos, sin filtro de membresía de proyecto.
- [ ] Infrastructure DI registra manualmente `ITaskReadRepository` → `TaskReadRepository` e `IProjectReadRepository` → `ProjectReadRepository` en `Infrastructure/DependencyInjection.cs`, sin assembly scanning; no se registran en Application DI.
- [ ] Las consultas Dapper usan la fábrica T05 y `ConnectionStrings:DefaultConnection`, la misma base SQL que EF Core; se conserva el objetivo de TTFB <300 ms bajo las condiciones generales de medición de RNF02.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`

### [EP02-HU02.3-T04] [Creación] Implementar persistencia EF Core de tareas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T01, EP02-HU02.3-T02, EP02-HU02.3-T03  
**Criterios de aceptación cubiertos**: CA-7, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Crear escritura mediante EF Core, asignando server-side `CreatedById`, `AssigneeId`, estado inicial y organización. Validar que el proyecto exista y pertenezca a la organización autenticada, sin comprobar membresía de proyecto. Registrar `ITaskRepository` → `TaskRepository` solo en `Infrastructure/DependencyInjection.cs`; no registrar el repositorio en Application DI.

**Criterios de aceptación**:
- [ ] La escritura usa EF Core y transacción según el patrón actual.
- [ ] La entidad persiste ProjectId, horas estimadas, solicitante y asignado inicial desde el caso de uso.
- [ ] Se rechaza un proyecto inexistente o que no pertenezca a la organización autenticada.
- [ ] Infrastructure DI registra explícitamente `ITaskRepository` → `TaskRepository`; Application DI no registra la implementación de repositorio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`

## Application

### [EP02-HU02.3-T03] [Creación] Definir contratos y caso de uso de tareas

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-7, CA-8, CA-9, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/CreateTaskRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskFilterRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TaskListResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/ProjectDto.cs`
- Crear: `Mycroft.Server/Application/Ports/Tasks/ITaskReadRepository.cs`
- Crear: `Mycroft.Server/Application/Ports/Tasks/IProjectReadRepository.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/ITaskService.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/TaskFilterRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Definir los contratos HTTP de aplicación para crear y consultar tareas, listar proyectos de la organización, los puertos de lectura y los validadores. `CreateTaskRequest` contiene únicamente `title`, `description`, `estimatedHours` y `projectId`. `TaskFilterRequest` define `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy` y `sortDirection`; `page` es 1-based, default `1`, y `pageSize` default `50`, con máximo `50`. `TaskListResponse` expone `items`, `page`, `pageSize` y `totalCount`. `ProjectDto` es una proyección plana con `id` y `name` para el selector. El contrato de escritura `ITaskRepository` se define en Domain/T01. `UserId` y `OrganizationId` se resuelven mediante `ICurrentUser`; el assignee inicial también es el usuario de sesión, nunca un valor del request.

**Criterios de aceptación**:
- [ ] `CreateTaskRequest` contiene `title`, `description`, `estimatedHours` entero mayor que cero y `projectId`; no contiene `CreatedById`, `OrganizationId` ni assignee.
- [ ] `TaskFilterRequest` expone `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy` y `sortDirection`; `page` usa base 1 con default `1`, y `pageSize` default `50` y validación de rango hasta `50`.
- [ ] Si no se especifican `status`, `assigneeId` ni `projectId`, el caso de uso aplica los defaults de CA-2: `assigneeId` del usuario autenticado y estados `ToDo`, `InProgress` e `InReview`; los filtros explícitos se combinan con AND.
- [ ] `sortBy` solo acepta `title`, `status`, `estimatedHours` o `dueDate`; `sortDirection` solo acepta `asc` o `desc`. `status` es un único valor enum por request.
- [ ] `TaskListResponse` declara `items`, `page`, `pageSize` y `totalCount`; cada elemento de `items` contiene `id`, `title`, `status`, `estimatedHours` y `dueDate`; `ProjectDto` expone solo `id` y `name`.
- [ ] La validación de `CreateTaskRequest` exige título, descripción, proyecto y horas estimadas enteras mayores que cero; la inexistencia o pertenencia organizacional del proyecto se resuelve como 404, no como error de validación 400.
- [ ] Servicio/validadores se registran explícitamente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`
- `Mycroft.Server/Application/DependencyInjection.cs`

## Mycroft.Server

### [EP02-HU02.3-T07] [Creación] Exponer endpoints de tareas y proyectos de la organización

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T03, EP02-HU02.3-T04, EP02-HU02.3-T06  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-7, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/TasksController.cs`
- Crear: `Mycroft.Server/Controllers/ProjectsController.cs`

**Descripción**:
Crear `TasksController` y `ProjectsController`, ambos con `[Route("api/v1/[controller]")]`, autenticación y delegación a Application. `TasksController` implementa `GET /api/v1/tasks` con query `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy` y `sortDirection`, y `POST /api/v1/tasks` con `title`, `description`, `estimatedHours` y `projectId`. `GET /api/v1/tasks` responde 200 con `TaskListResponse` (`items`, `page`, `pageSize`, `totalCount`); sin filtros aplica los defaults de CA-2. `POST /api/v1/tasks` responde 201; sus errores son 400 por validación, 401 sin sesión autenticada y 404 si el proyecto no existe o no pertenece a la organización. Actor, assignee inicial y tenant proceden de la sesión; `OrganizationId` nunca se acepta del cliente. `ProjectsController` implementa `GET /api/v1/projects`, devuelve 200 con la lista de proyectos de la organización autenticada o `[]` si no tiene proyectos. No alojar acciones de proyectos en `TasksController`. RF08 se integra en `/tasks`; no se duplica el grid en Home.

**Criterios de aceptación**:
- [ ] `GET /api/v1/tasks` enlaza los siete query params aprobados, aplica defaults `page=1`/`pageSize=50` y responde 200 con `items`, `page`, `pageSize` y `totalCount`; cada elemento de `items` incluye `id`, `title` y `status`, además de los demás campos requeridos por el grid; sin filtros de estado, assignee o proyecto aplica CA-2.
- [ ] `POST /api/v1/tasks` acepta solo `title`, `description`, `estimatedHours` y `projectId`; responde 201, 400 por validación, 401 sin sesión autenticada y 404 por proyecto inexistente o ajeno a la organización.
- [ ] `GET /api/v1/projects` vive en `ProjectsController`, responde 200 con proyectos de la organización autenticada o una lista vacía, y no está implementado como acción de `TasksController`.
- [ ] Ningún request acepta `OrganizationId`; el actor, el assignee inicial y el tenant derivan de la sesión y el filtrado por organización es explícito.
- [ ] Los controllers delegan a Application y no acceden directamente a repositorios, EF Core ni SQL.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/IdentityController.cs`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`

### [EP02-HU02.3-T12] [Refactorización] Registrar eventos de creación y asignación

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T04, EP02-HU02.2-T09 (append EF Core del feed)
**Criterios de aceptación cubiertos**: CA-9, CA-10; HU-02.2 CA-6, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`

**Descripción**:
Registrar los eventos funcionales de creación y asignación inicial de tarea usando el almacenamiento append-only común de HU-02.2. Para cada evento, capturar el nombre visible actual del actor en el momento de producirlo y conservarlo como snapshot del evento, sin depender de una consulta posterior de usuario. Ambos eventos se agregan en la misma transacción EF Core que crea y asigna la tarea. Cada evento conserva actor, snapshot del nombre visible histórico, acción, tarea, título histórico y fecha; no se reutilizan `UserActionLogs` ni `TaskSnapshot` v1.

**Criterios de aceptación**:
- [ ] Creación y asignación inicial se representan como los tipos de actividad aprobados y preservan actor, su nombre visible actual capturado como snapshot al producirse el evento, acción, tarea, título histórico y fecha; no dependen de una consulta posterior de usuario.
- [ ] Ambos eventos y la creación/asignación quedan confirmados en el mismo commit/transacción EF Core; un fallo de la mutación no deja eventos parciales.
- [ ] La tarea depende explícitamente del append común EP02-HU02.2-T09; no actualiza ni elimina eventos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

## Frontend

### [EP02-HU02.3-T08] [Configuración] Añadir dependencias de tabla y estado de UI

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-6, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/package.json`
- Modificar: `mycroft.client/src/main.tsx`
- Crear: `mycroft.client/src/features/tasks/hooks/useAppUIStore.ts`

**Descripción**:
Este es el único setup de dependencias/proveedor frontend compartido en EP002: incorporar una sola vez `@tanstack/react-table`, `@tanstack/react-query` y `zustand`, configurar un `QueryClientProvider` y crear el store mínimo de apertura/cierre del modal. HU-02.3 integra el grid RF08 en `/tasks`; las demás HUs reutilizan esta instalación y no repiten el setup.

**Criterios de aceptación**:
- [ ] Las dependencias se declaran en package.json y el proveedor Query se monta una sola vez.
- [ ] El store mantiene únicamente el estado global del modal.
- [ ] No se persiste estado de autenticación ni token en el store.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`
- `mycroft.client/package.json`

### [EP02-HU02.3-T09] [Creación] Crear tipos y servicio frontend de tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T07, EP02-HU02.3-T08  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-7, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/types/taskDto.ts`
- Crear: `mycroft.client/src/features/tasks/services/tasksApi.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useTasks.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useProjects.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useCreateTask.ts`

**Descripción**:
Implementar los tipos y llamadas autenticadas para `GET /api/v1/tasks`, `GET /api/v1/projects` y `POST /api/v1/tasks`, junto con hooks de lectura/creación. El listado serializa exactamente `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy` y `sortDirection`; pagina desde `1`, usa `pageSize=50` por defecto y no solicita más de 50. Su respuesta tipada contiene `items`, `page`, `pageSize` y `totalCount`. La respuesta de proyectos es una lista de objetos `id`/`name`, incluida `[]`. La mutación envía solo `title`, `description`, `estimatedHours` y `projectId`. Reutilizar el access token en memoria y QueryClient configurado.

**Criterios de aceptación**:
- [ ] Tipos son explícitos y no usan `any`.
- [ ] El cliente usa las rutas aprobadas y nombres exactos de parámetros; todos los filtros, orden y paginación integran la query key.
- [ ] El tipo de listado declara `items`, `page`, `pageSize` y `totalCount`; cada elemento de `items` declara `id`, `title` y `status`, además de los demás campos requeridos por el grid; `page` es 1-based, default `1`, y `pageSize` default `50` y máximo `50`.
- [ ] El tipo de fila declara `id`, `title`, `status`, `estimatedHours` y `dueDate`; `status` es un único valor y `sortBy` solo permite `title`, `status`, `estimatedHours` o `dueDate`.
- [ ] `useProjects` consume `GET /api/v1/projects` y tipa una lista `id`/`name`, incluida la lista vacía.
- [ ] La creación envía solo `title`, `description`, `estimatedHours` y `projectId`, sin actor, assignee ni tenant controlables por cliente.
- [ ] Los errores 400, 401 y 404 se conservan como errores tipados/accionables para la UI, con detalle de validación cuando exista; las llamadas usan los contratos HTTP aprobados para esta HU.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`
- `mycroft.client/src/features/auth/services/identityApi.ts`
- `mycroft.client/src/shared/auth/AuthSessionContext.ts`

### [EP02-HU02.3-T10] [Creación] Implementar grid de tareas con deep linking

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T08, EP02-HU02.3-T09  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskDataGrid.css`
- Crear: `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Construir la vista de tabla RF08 con TanStack Table y React Router. Los parámetros válidos de URL son fuente de verdad y se traducen al contrato de listado de tareas. Cuando no hay filtros de estado, assignee ni proyecto, el servidor aplica los estados activos y el usuario de sesión de CA-2.

**Criterios de aceptación**:
- [ ] La ruta `/tasks` muestra el grid reutilizable y no duplica el grid en Home.
- [ ] Filtros de estado, assignee y proyecto se reflejan en URL y el cliente envía `status`, `assigneeId` y `projectId` con semántica AND.
- [ ] La paginación es 1-based, empieza en `page=1`, usa `pageSize=50` como default, nunca solicita más de 50 y presenta los campos `page`, `pageSize` y `totalCount` de la respuesta.
- [ ] Hay estados de carga, error, vacío y datos; las columnas son título, estado, horas estimadas y vencimiento; la ordenación envía `sortBy`/`sortDirection` y solo ofrece `title`, `status`, `estimatedHours` y `dueDate`.
- [ ] El filtro assignee captura un GUID y conserva su valor en la URL; no depende de un endpoint de directorio de usuarios.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`
- `mycroft.client/src/App.tsx`

### [EP02-HU02.3-T11] [Creación] Integrar acción global y modal de nueva tarea

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T02, EP02-HU02.3-T08, EP02-HU02.3-T09, EP02-HU02.3-T07  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/QuickCreateTaskButton.tsx`
- Crear: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Crear: `mycroft.client/src/features/tasks/components/CreateTaskModal.css`
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.tsx`

**Descripción**:
Montar una acción persistente en las cuatro rutas privadas y modal accesible que permite crear título, descripción, horas enteras positivas y seleccionar proyecto existente cargado mediante `GET /api/v1/projects`. Enviar `POST /api/v1/tasks` con solo `title`, `description`, `estimatedHours` y `projectId`; el cliente no envía actor, assignee ni `OrganizationId`. Deshabilitar envío si la organización no tiene proyectos.

**Criterios de aceptación**:
- [ ] La acción aparece en Home, Tareas, Calendario y Control horario.
- [ ] La validación en cliente y servidor impide campos obligatorios ausentes y horas no positivas.
- [ ] El selector consume la lista de `GET /api/v1/projects`; con respuesta `[]` muestra estado sin proyectos y no habilita el envío.
- [ ] En `201` el modal confirma la creación y cierra; ante `400` muestra errores de validación, ante `401` informa el error de autenticación y ante `404` informa que el proyecto no está disponible, conservando el formulario cuando sea posible.
- [ ] El modal cierra solo al confirmar o cancelar explícitamente; informa errores recuperables.
- [ ] La UI privada de EP002 sigue la identidad visual normativa de Home pública, sin alterar rutas, permisos, contratos ni interacciones funcionales aprobados; `/`, `/login` y `/register` conservan su apariencia y comportamiento propios.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/copilot-instructions.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
