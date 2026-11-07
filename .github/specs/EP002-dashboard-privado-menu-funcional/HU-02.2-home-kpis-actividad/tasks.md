# HU-02.2 — Resumen de Home y actividad reciente

## Resumen
- Total de tareas: 10
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 20
- Archivos a modificar: 5
- Estimación total: 10-20 horas
- Decisión PO/técnica (2026-11-06): los cinco tipos y campos visibles están aprobados. Cada evento conserva un snapshot del nombre visible histórico del actor tal como era al producirse, aunque la cuenta deje de estar disponible. El feed usa almacenamiento append-only dedicado, separado de `UserActionLogs`; cada evento se guarda en la misma transacción SQL que su mutación de negocio y se lee con Dapper. `UserActionLogs` + `TaskSnapshot` v1 permanecen limitados a auditoría `SOFT_DELETE`. Las tareas T07-T10 concretan el modelo/esquema sin fijar nombres físicos por inferencia, la migración revisable, append EF Core, consulta Dapper y DI manual.
- Contrato HTTP cerrado para CA-12: T04 expone `GET /api/v1/dashboard/stats` con `200` y el DTO de KPIs de T01, y `GET /api/v1/dashboard/activity` con `200` y hasta cinco eventos (`[]` si no hay); ambas rutas requieren autenticación, derivan `OrganizationId` de la sesión y no aceptan organización en query/body. La falta de sesión devuelve `401` según el esquema de autenticación; los errores de servidor conservan el contrato normal de `ProblemDetails` y nunca se convierten en respuestas vacías. T05 consume ambas rutas por separado y usa los DTOs existentes de T01.
- Preguntas PO abiertas: ninguna.
- Advertencia: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar los diccionarios disponibles y `architecture.md`/`coding-standards.md`.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.2-T06 |
| CA-2, CA-3 | EP02-HU02.2-T01, EP02-HU02.2-T02, EP02-HU02.2-T03, EP02-HU02.2-T04, EP02-HU02.2-T06 |
| CA-4 | EP02-HU02.2-T06 |
| CA-5 | EP02-HU02.2-T01, EP02-HU02.2-T05, EP02-HU02.2-T06, EP02-HU02.2-T09, EP02-HU02.2-T10 |
| CA-6 | EP02-HU02.2-T01, EP02-HU02.2-T07, EP02-HU02.2-T09, EP02-HU02.2-T10; productores EP02-HU02.3-T12, EP02-HU02.5-T03, EP02-HU02.6-T09 y EP02-HU02.7-T06 |
| CA-7 | EP02-HU02.2-T01, EP02-HU02.2-T07, EP02-HU02.2-T10; productor EP02-HU02.7-T06 |
| CA-8 | EP02-HU02.2-T01, EP02-HU02.2-T05, EP02-HU02.2-T06, EP02-HU02.2-T07, EP02-HU02.2-T10; productores EP02-HU02.3-T12, EP02-HU02.5-T03, EP02-HU02.6-T09 y EP02-HU02.7-T06 |
| CA-9 | EP02-HU02.2-T01, EP02-HU02.2-T02, EP02-HU02.2-T03, EP02-HU02.2-T05, EP02-HU02.2-T07, EP02-HU02.2-T08, EP02-HU02.2-T09, EP02-HU02.2-T10 |
| CA-10 | EP02-HU02.2-T02, EP02-HU02.2-T03, EP02-HU02.2-T04, EP02-HU02.2-T10 |
| CA-11 | EP02-HU02.2-T05, EP02-HU02.2-T06 |
| CA-12 | EP02-HU02.2-T01, EP02-HU02.2-T02, EP02-HU02.2-T03, EP02-HU02.2-T04, EP02-HU02.2-T05, EP02-HU02.2-T10 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.2-T07] [Creación] Modelar evento inmutable del feed

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CrossCutting/ActivityFeedEvent.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IActivityFeedRepository.cs`

**Descripción**:
Definir el modelo de dominio inmutable del evento y el contrato de append-only. El modelo contempla OrganizationId y los conceptos de actor, snapshot del nombre visible histórico del actor al producirse el evento, acción, tarea, título histórico y fecha; únicamente cambios de estado incluyen estado anterior/nuevo. No definir aquí nombres físicos de tabla o columnas ni reutilizar/ampliar `UserActionLogs` o `TaskSnapshot` v1.

**Criterios de aceptación**:
- [ ] El evento no expone operaciones de actualización o borrado y conserva todos los conceptos requeridos por CA-8.
- [ ] El modelo conserva el snapshot del nombre visible del actor al momento del evento, de modo que no dependa de la disponibilidad posterior de la cuenta.
- [ ] El contrato permite que Infrastructure agregue el evento en la misma transacción EF Core que la mutación de negocio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

## Application

### [EP02-HU02.2-T01] [Creación] Definir contratos de lectura de Home

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; la semántica funcional y la separación del almacenamiento del feed están decididas.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-6, CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Dashboard/DashboardSummaryResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Dashboard/ActivityItemResponse.cs`
- Crear: `Mycroft.Server/Application/Services/Dashboard/IDashboardService.cs`
- Crear: `Mycroft.Server/Application/Ports/Dashboard/IDashboardReadRepository.cs`
- Crear: `Mycroft.Server/Application/Ports/Dashboard/IActivityFeedReadRepository.cs`

**Descripción**:
Definir DTOs planos y puertos Application separados para los KPIs y la lectura del feed: creación, asignación, cambio de estado, comentario nuevo y borrado lógico. Cada evento representa actor, su snapshot de nombre visible histórico capturado al producirse, acción, tarea, título histórico y fecha; el cambio de estado representa también estado anterior y nuevo. El puerto del feed recibe `OrganizationId` explícito. El almacenamiento dedicado y su esquema se concretan en T07-T10; `UserActionLogs` + `TaskSnapshot` v1 siguen limitados a auditoría `SOFT_DELETE`.

**Criterios de aceptación**:
- [ ] Los contratos no exponen entidades EF Core.
- [ ] El servicio deriva OrganizationId de la sesión y el puerto recibe ese valor explícitamente para que el repositorio aplique el ámbito en cada lectura; no se depende de global query filters.
- [ ] La semántica del contrato Application representa los cinco tipos y los datos visibles aprobados en CA-5…CA-8, incluido el snapshot del nombre visible histórico del actor y los estados anterior/nuevo solo para cambios de estado.
- [ ] Los contratos reflejan los campos funcionales de CA-8, sin fijar nombres físicos de tabla/columnas ni extender `TaskSnapshot` v1.
- [ ] Los puertos permiten consultar los KPIs y el feed con `OrganizationId` explícito; la lectura del feed usa el almacenamiento dedicado definido en T07-T10.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

### [EP02-HU02.2-T03] [Creación] Implementar servicio de consulta del dashboard

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-5, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Dashboard/DashboardService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Implementar el caso de uso de lectura del resumen/feed, orquestando los puertos de KPIs y feed. El servicio obtiene identidad de `ICurrentUser` y no acepta organización ni usuario arbitrarios desde el cliente. Registrar únicamente el servicio y validadores en Application DI; los repositorios se registran en Infrastructure DI en T02 y T10.

**Criterios de aceptación**:
- [ ] El servicio deriva el ámbito del `ICurrentUser`.
- [ ] Application depende de la abstracción de lectura y no de Infrastructure.
- [ ] Los errores de lectura no se convierten en respuesta vacía.
- [ ] El servicio y validadores se registran manualmente en Application DI, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/IdentityController.cs`
- `Mycroft.Server/Application/DependencyInjection.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

## Infrastructure

### [EP02-HU02.2-T02] [Creación] Consultar KPIs con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T01, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Dashboard/DashboardReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar únicamente las lecturas parametrizadas de los dos KPIs para todos los proyectos de la organización autenticada, sin autorización por membresía de proyecto. Reutilizar la fábrica Dapper de HU-02.3-T05, que usa la misma `ConnectionStrings:DefaultConnection` que EF Core. Esta tarea no consulta el feed ni resuelve actores de eventos; la lectura del feed y de su snapshot persistido se implementa en T10 contra el almacenamiento append-only dedicado.

**Criterios de aceptación**:
- [ ] Pendientes cuenta tareas activas asignadas al usuario actual; bloqueadas cuenta tareas `Blocked` de todos los proyectos de la organización autenticada, sin filtro de membresía de proyecto.
- [ ] Toda variable de usuario/tenant se parametriza; no hay concatenación de filtros o SQL.
- [ ] La lectura propaga `CancellationToken` y usa la fábrica Dapper configurada con `ConnectionStrings:DefaultConnection`, compartida con EF Core; cada tecnología administra sus conexiones normalmente, sin compartir una instancia física `SqlConnection` ni usar réplica o una segunda cadena de lectura.
- [ ] Se conserva para los KPIs el objetivo TTFB <300 ms de RNF02, bajo las condiciones generales de medición.
- [ ] El repositorio está registrado manualmente en `Infrastructure/DependencyInjection.cs`, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

### [EP02-HU02.2-T08] [Migración] Diseñar y mapear almacenamiento dedicado del feed

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T07  
**Criterios de aceptación cubiertos**: CA-6, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/ActivityFeedEventConfiguration.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddActivityFeedEvent.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddActivityFeedEvent.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**:
Diseñar el esquema físico dedicado y mapear con Fluent API los campos funcionales de CA-8, el snapshot del nombre visible histórico del actor y el ámbito explícito de OrganizationId. Decidir aquí, junto con el esquema, el nombre físico del campo que almacena el snapshot; no anticiparlo en tareas anteriores. Definir los demás nombres físicos como parte de esta tarea y documentar el diseño en la migración/configuración, sin que este backlog los infiera. Generar y revisar la migración; no aplicarla a ninguna base ni agregar auto-migración.

**Criterios de aceptación**:
- [ ] El almacenamiento es independiente de `UserActionLogs`; `UserActionLogs` y `TaskSnapshot` v1 permanecen limitados a auditoría `SOFT_DELETE`.
- [ ] El esquema contiene los datos necesarios para actor, su snapshot de nombre visible histórico, acción, tarea, título histórico y fecha; solo cambios de estado necesitan los estados anterior/nuevo.
- [ ] La configuración EF Core corresponde al modelo Domain y aplica el ámbito organizacional requerido.
- [ ] La migración y el snapshot son revisables y no se aplican; no se agrega `Database.Migrate()` ni equivalente al inicio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

### [EP02-HU02.2-T09] [Creación] Implementar append EF Core del feed

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T07, EP02-HU02.2-T08  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CrossCutting/ActivityFeedRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el append del evento usando EF Core y el contrato Domain, con registro manual en Infrastructure DI. El append persiste también el snapshot del nombre visible histórico suministrado por el productor, sin resolver el nombre mediante una consulta posterior de usuario. Debe participar en la misma transacción SQL y `MycroftDbContext` de la mutación de negocio; el almacenamiento no ofrece actualización ni borrado. Esta es la dependencia común que deben declarar todos los productores EP02.

**Criterios de aceptación**:
- [ ] El evento se agrega append-only y Infrastructure DI registra manualmente `IActivityFeedRepository` → `ActivityFeedRepository`, sin assembly scanning.
- [ ] El append usa la misma transacción/commit EF Core que la mutación de negocio; no confirma eventos de una mutación fallida.
- [ ] El evento persiste el snapshot del nombre visible histórico del actor recibido del productor y no depende de una consulta posterior de usuario.
- [ ] El repositorio no actualiza ni elimina eventos y no escribe en `UserActionLogs`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

### [EP02-HU02.2-T10] [Creación] Consultar feed con Dapper y registrar DI

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T01, EP02-HU02.2-T08, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Dashboard/ActivityFeedReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar con Dapper la lectura parametrizada del almacenamiento dedicado, limitando a cinco eventos de todos los proyectos de la organización autenticada y ordenándolos por fecha descendente. Aplicar explícitamente OrganizationId, proyectar el snapshot persistido del nombre visible histórico del actor sin resolverlo desde la cuenta actual, mapear los campos de CA-8 y registrar manualmente el puerto de lectura en Infrastructure DI. Reutilizar la fábrica de HU-02.3-T05 y `ConnectionStrings:DefaultConnection`; Dapper y EF Core administran conexiones separadas contra la misma base, sin réplica ni segunda cadena de lectura.

**Criterios de aceptación**:
- [ ] La lectura devuelve como máximo cinco eventos, con el snapshot del nombre visible histórico del actor, acción, tarea, título histórico y fecha; los cambios de estado incluyen estado anterior/nuevo.
- [ ] El nombre visible del actor se obtiene del snapshot del evento y la lectura no depende de consultar la cuenta actual.
- [ ] Se aplica OrganizationId explícitamente; no se filtra por membresía de proyecto.
- [ ] No se generan eventos de edición/borrado de comentarios; el título del borrado lógico se conserva sin requerir enlace a una tarea inexistente.
- [ ] El repositorio usa Dapper, `ConnectionStrings:DefaultConnection`, parámetros y CancellationToken; no consulta `UserActionLogs` como fuente completa del feed.
- [ ] Infrastructure DI registra manualmente `IActivityFeedReadRepository` → `ActivityFeedReadRepository`, sin assembly scanning. Se conserva el objetivo TTFB <300 ms de RNF02 para las lecturas del feed.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`

## Mycroft.Server

### [EP02-HU02.2-T04] [Creación] Exponer consulta autenticada del dashboard

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T01, EP02-HU02.2-T02, EP02-HU02.2-T03, EP02-HU02.2-T10  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-5, CA-9, CA-10, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/DashboardController.cs`

**Descripción**:
Crear `DashboardController` con `[Route("api/v1/[controller]")]`, `[Authorize]` y acciones `GET /api/v1/dashboard/stats` y `GET /api/v1/dashboard/activity`, delegando exclusivamente al servicio de Application. `stats` responde `200` con el DTO de KPIs definido por T01; `activity` responde `200` con hasta cinco eventos del DTO definido por T01 o `[]` cuando no hay eventos. Ninguna acción acepta `OrganizationId` en query/body: Application lo deriva de la sesión autenticada. La autenticación devuelve `401` ante falta de sesión según el esquema JWT existente; los errores de servidor siguen el contrato normal de `ProblemDetails` y no se convierten en respuestas `200` vacías.

**Criterios de aceptación**:
- [ ] `GET /api/v1/dashboard/stats` requiere autenticación y devuelve `200` con el DTO de KPIs definido por T01; la falta de sesión produce `401` según el esquema de autenticación existente.
- [ ] `GET /api/v1/dashboard/activity` requiere autenticación y devuelve `200` con como máximo cinco eventos o `[]` si no hay eventos; la falta de sesión produce `401` según el esquema de autenticación existente.
- [ ] Ambas acciones obtienen `OrganizationId` de la sesión mediante Application y no aceptan un ID de organización en query/body.
- [ ] Controller no accede a DbContext, repositorio ni SQL.
- [ ] Las acciones declaran las rutas y respuestas HTTP anteriores en OpenAPI y delegan únicamente a Application; la persistencia y consulta del feed se implementan mediante T07-T10.
- [ ] Los errores de servidor no se convierten en `200` vacío y conservan el contrato normal de `ProblemDetails`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/IdentityController.cs`

## Frontend

### [EP02-HU02.2-T05] [Creación] Consumir datos de Home

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.2-T01, EP02-HU02.2-T04  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7, CA-8, CA-9, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/dashboard/types/dashboardDto.ts`
- Crear: `mycroft.client/src/features/dashboard/services/dashboardApi.ts`
- Crear: `mycroft.client/src/features/dashboard/hooks/useDashboardSummary.ts`

**Descripción**:
Crear el tipo, servicio y hook para cargar datos autenticados usando el token en memoria. El servicio llama por separado a `GET /api/v1/dashboard/stats` y `GET /api/v1/dashboard/activity`; sus respuestas usan los DTOs existentes de T01 (`DashboardSummaryResponse` y `ActivityItemResponse`) sin redefinir ni añadir campos. El hook conserva estados de carga, error, éxito y reintento independientes para KPIs y actividad; un fallo de una llamada no se representa como respuesta vacía ni oculta el resultado/fallo de la otra. Si se reutiliza React Query, depender de HU-02.3 y no crear un cliente global paralelo.

**Criterios de aceptación**:
- [ ] El servicio no persiste el token en almacenamiento web.
- [ ] El servicio realiza llamadas separadas a los dos endpoints acordados y envía el token en memoria.
- [ ] El hook distingue carga, error, vacío y éxito independientemente para KPIs y actividad; permite reintentar cada solicitud fallida.
- [ ] Los tipos contemplan los cinco tipos aprobados y los datos visibles de cada evento; los cambios de estado incluyen estado anterior y nuevo.
- [ ] La respuesta de KPIs coincide con `DashboardSummaryResponse` y cada elemento de actividad con `ActivityItemResponse` de T01; no se inventan campos y no se usa `any`.
- [ ] Solo una respuesta exitosa de actividad con `[]` se representa como estado vacío; los fallos de cada endpoint se mantienen visibles y no se sustituyen por datos vacíos.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`
- `mycroft.client/src/features/auth/services/identityApi.ts`
- `mycroft.client/src/shared/auth/AuthSessionContext.ts`

### [EP02-HU02.2-T06] [Creación] Renderizar KPIs y actividad en Home

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01, EP02-HU02.2-T05, EP02-HU02.3-T10  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/dashboard/components/DashboardHomePage.tsx`
- Crear: `mycroft.client/src/features/dashboard/components/DashboardHomePage.css`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Reemplazar el placeholder de `/dashboard` por un resumen compacto, con indicadores, feed ordenado y estados de carga, error y vacío. Cada fila presenta el snapshot del nombre visible histórico del actor conservado al producirse el evento, acción, tarea, título histórico y fecha, aunque la cuenta ya no esté disponible; no sustituirlo por una consulta posterior del actor. Los cambios de estado presentan también el estado anterior y el nuevo. Los timestamps se persisten y transportan en UTC; al presentar las fechas, se convierten a la zona horaria local detectada por el navegador. El borrado no enlaza a una tarea inexistente y las ediciones/borrados de comentario no aparecen como eventos. No renderizar el grid ni el KPI de sprint/hito.

**Criterios de aceptación**:
- [ ] Home presenta solo los KPIs de pendientes y bloqueadas y hasta cinco eventos de creación, asignación, cambio de estado, comentario nuevo y borrado lógico.
- [ ] Cada evento muestra el snapshot del nombre visible histórico del actor, acción, tarea, título histórico y fecha; los cambios de estado muestran además estado anterior y nuevo.
- [ ] La presentación del actor usa el nombre conservado en el evento y no depende de que su cuenta siga disponible ni de una consulta posterior.
- [ ] Las fechas de los eventos se presentan convertidas a la zona horaria local detectada por el navegador.
- [ ] Tareas existentes enlazadas navegan a su destino; un evento de tarea borrada conserva su título y no presenta un enlace inválido.
- [ ] No se muestran eventos por editar o borrar comentarios.
- [ ] La Home no simula eventos ni oculta errores como ausencia de datos.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.2-home-kpis-actividad/spec.md`
- `mycroft.client/src/App.tsx`
