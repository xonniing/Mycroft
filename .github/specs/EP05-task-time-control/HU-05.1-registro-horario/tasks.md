# HU-05.1 — Registrar tiempo trabajado en tareas

## Resumen
- Total de tareas: 9
- Capas afectadas: Application, Infrastructure, Mycroft.Server/API, Frontend, pruebas y rendimiento/CI.
- Archivos a crear: 26
- Archivos a modificar: 4
- Estimación total: 11-21 horas (1.5-2.5 días laborables).
- Aclaraciones PO incorporadas el 2026-11-22: estados elegibles `ToDo`, `InProgress`, `InReview` y `Blocked`; se excluyen `Done` y tareas eliminadas. El formulario permite imputar hoy o fechas pasadas, nunca futuras.
- Estado de entrada: spec validada por PO el 2026-11-22. Los entregables RF11 pendientes trasladados desde HU-00.3 se trazan en `HU-00.3/tasks.md`.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP05-HU051-T01, EP05-HU051-T02, EP05-HU051-T03, EP05-HU051-T05 |
| CA-2 | EP05-HU051-T01, EP05-HU051-T05 |
| CA-3 | EP05-HU051-T01, EP05-HU051-T02 |
| CA-4 | EP05-HU051-T01, EP05-HU051-T03, EP05-HU051-T04, EP05-HU051-T05 |
| CA-5 | EP05-HU051-T01, EP05-HU051-T03, EP05-HU051-T04, EP05-HU051-T08 |
| CA-6 | EP05-HU051-T01, EP05-HU051-T03, EP05-HU051-T05 |
| CA-7 | EP05-HU051-T02, EP05-HU051-T03, EP05-HU051-T07 |
| CA-8 | EP05-HU051-T07 |
| CA-9 | EP05-HU051-T01, EP05-HU051-T03 |
| CA-10 | EP05-HU051-T03, EP05-HU051-T04, EP05-HU051-T05, EP05-HU051-T08 |
| CA-11 | EP05-HU051-T06 |
| CA-12 | EP05-HU051-T09 |
| CA-13 | EP05-HU051-T02, EP05-HU051-T03 |

## Tabla de contenidos
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.ServerAPI](#mycroftserverapi)
- [Frontend](#frontend)
- [Pruebas](#pruebas)
- [Advertencias](#advertencias)

## Application

### [EP05-HU051-T01] [Refactorización] Completar el servicio de creación de imputaciones

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: `HU-00.5/EP00-HU005-T14`; reutiliza `EP00-HU003-T01` y `EP00-HU003-T16` cuando estén presentes.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/ITimeTrackingService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/TimeTrackingService.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CreateTimeEntryRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/TimeEntryDto.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/TimeContextDto.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/TrackingTaskDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/CreateTimeEntryRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Ports/CoreTracking/ITimeZoneProvider.cs`
- Crear: `Mycroft.Server/Application/Ports/CoreTracking/ITrackingTaskReadRepository.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**: Crear la orquestación de Application sobre la entidad inmutable `TimeEntry` y el repositorio EF `ITimeEntryRepository` ya existentes. Obtener usuario y organización exclusivamente de `ICurrentUser`; validar la tarea mediante una lectura tenant-scoped y permitir únicamente estados `ToDo`, `InProgress`, `InReview` y `Blocked`, no eliminada. Interpretar wall-times con el proveedor de zona configurada, rechazar horas locales DST ambiguas/inexistentes, convertir a UTC y delegar las invariantes de rango, futuro y duración al Domain. Exponer el contexto temporal (`TimeZoneId`, `serverNowUtc`) y tareas elegibles; no añadir operaciones de actualización o eliminación. El validador cubre forma/campos requeridos sin duplicar reglas de Domain.

**Criterios de aceptación**:
- [x] Ningún request permite enviar `UserId` u `OrganizationId` como actor/tenant confiable.
- [x] La consulta de tarea respeta el tenant y excluye tareas eliminadas y `Done`; incluye `ToDo`, `InProgress`, `InReview` y `Blocked`.
- [x] Las horas locales se convierten usando `ITimeZoneProvider`; no se usa la zona local del host ni del navegador.
- [x] Las horas DST ambiguas/inexistentes se rechazan; el instante futuro, el rango y los minutos completos se validan conforme a la entidad existente.
- [x] El servicio no expone actualización o borrado de imputaciones.
- [x] `Application/DependencyInjection.cs` registra explícitamente el servicio y su validador, sin assembly scanning.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `.github/docs/functional-requirement/RF11_Time_Tracking.md`

### [EP05-HU051-T02] [Refactorización] Registrar adaptadores de persistencia y zona horaria

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T01`; reutiliza `EP00-HU003-T15` y `EP00-HU003-T16`.  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-7, CA-13
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/CoreTracking/TrackingTaskReadRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Services/CoreTracking/TimeTrackingOptions.cs`
- Crear: `Mycroft.Server/Infrastructure/Services/CoreTracking/ConfiguredTimeZoneProvider.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**: Implementar `ITrackingTaskReadRepository` con Dapper y parámetros, consultando solo la organización solicitante, sin tareas eliminadas y con los cuatro estados elegibles aprobados. Configurar el `TimeZoneId` por opciones/entorno, validar la configuración al iniciar y registrar el proveedor. Registrar manualmente `ITimeEntryRepository`, `UserTrackingTransactionExecutor` y `SqlServerUserTrackingLock` según sus constructores existentes; no recrear entidades, configuración EF ni migración.

**Criterios de aceptación**:
- [x] El SQL de lectura usa parámetros y filtra `OrganizationId`, `IsDeleted = 0` y los estados aprobados, incluidos `Blocked` y excluido `Done`.
- [x] `Infrastructure/DependencyInjection.cs` registra explícitamente `ITrackingTaskReadRepository` con `TrackingTaskReadRepository`, además de los adaptadores de tracking indicados; no usa assembly scanning.
- [x] Los repositorios de escritura siguen usando EF Core y el mecanismo de transacción/lock existente.
- [x] La zona horaria se obtiene de configuración del entorno y una configuración ausente o inválida falla de forma explícita; no se hardcodea un identificador.
- [x] Las dependencias se registran manualmente en `Infrastructure/DependencyInjection.cs`.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/tasks.md`

## Mycroft.Server/API

### [EP05-HU051-T03] [Creación] Exponer creación, contexto temporal y tareas elegibles

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T01`, `EP05-HU051-T02`, `HU-00.5/EP00-HU005-T15`.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-6, CA-7, CA-9, CA-10, CA-13
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/TimeEntriesController.cs`
- Crear: `tests/Unit/API/TimeEntriesControllerTests.cs`

**Descripción**: Exponer endpoints autenticados para contexto temporal, tareas elegibles y creación de una imputación, siguiendo las rutas/metadata OpenAPI y el manejo de errores de los Controllers existentes. Delegar toda lógica a Application; mapear entrada inválida/DST a 400 y solapamiento a 409. No añadir endpoints de edición o borrado.

**Criterios de aceptación**:
- [x] Usuario no autenticado recibe 401 y los datos quedan limitados al actor/tenant autenticado.
- [x] Los endpoints publican el contrato de hora servidor y las tareas elegibles sin aceptar esos valores desde el cliente.
- [x] La creación mapea errores de validación a 400 y conflictos de intervalo a 409.
- [x] No existe endpoint de actualización o eliminación de `TimeEntry`.
- [x] Las pruebas de Controller verifican estados 400/409 y respuesta satisfactoria usando servicios controlados.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `Mycroft.Server/Controllers/CalendarController.cs`
- `Mycroft.Server/Controllers/TasksController.cs`

## Frontend

### [EP05-HU051-T04] [Creación] Añadir cliente API y hook de imputaciones

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T03`.  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/services/timeTrackingApi.ts`
- Crear: `mycroft.client/src/features/timeTracking/types/timeEntry.ts`
- Crear: `mycroft.client/src/features/timeTracking/hooks/useTimeTracking.ts`

**Descripción**: Encapsular solicitudes para obtener contexto temporal/tareas elegibles y crear imputaciones, usando el mecanismo de sesión y autenticación ya existente. El hook gestiona loading/error/success y conserva los errores HTTP devueltos; reutilizar TanStack Query si encaja con el patrón local, sin agregar dependencias.

**Criterios de aceptación**:
- [x] Los tipos son explícitos y no usan `any`.
- [x] El cliente transmite wall-times sin reinterpretar la zona del navegador y envía el token de sesión existente.
- [x] Los errores 400/409 se conservan para que la interfaz muestre el mensaje del servidor.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `mycroft.client/src/features/calendar/services/calendarApi.ts`
- `mycroft.client/package.json`

### [EP05-HU051-T05] [Creación] Crear formulario y selector de tarea

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T04`.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-6, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- Crear: `mycroft.client/src/features/timeTracking/components/TimeTrackingTaskSelector.tsx`

**Descripción**: Permitir seleccionar tarea elegible e introducir fecha/hora de inicio y fin locales para hoy o fechas pasadas. Deshabilitar fechas futuras con `TimeZoneId` y `serverNowUtc` recibidos del servidor; presentar errores de validación, DST y conflicto, además de estados de envío/success. No aceptar `UserId` como dato editable.

**Criterios de aceptación**:
- [x] El selector presenta los estados elegibles aprobados y no incluye tareas eliminadas ni `Done`.
- [x] La fecha futura se bloquea usando el contexto temporal del servidor, aunque difiera el reloj/zona del navegador.
- [x] Se puede registrar una fecha pasada; los errores 400/409 se muestran asociados al formulario.
- [x] Los controles conservan dimensiones estables y se ajustan a móvil/escritorio; la implementación privada sigue la referencia visual exigida por RF11.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPlaceholderPage.tsx`
- `mycroft.client/src/features/calendar/`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

### [EP05-HU051-T06] [Refactorización] Integrar la página privada de control horario

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T05`.  
**Criterios de aceptación cubiertos**: CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**: Componer el formulario dentro de la ruta privada existente `/time-tracking` y sustituir el placeholder «Próximamente», preservando `PrivateAppLayout`, permisos, navegación y acción rápida existente. No alterar rutas ni contratos de otras vistas.

**Criterios de aceptación**:
- [x] `/time-tracking` muestra la página funcional dentro del shell autenticado.
- [x] La ruta y el comportamiento de sesión permanecen sin cambios.
- [x] La página contempla carga, error y resultado vacío/satisfactorio sin solapamientos ni overflow horizontal en 360×640 y 1280×720 CSS px.
- [x] La página privada sigue la referencia visual de Home pública indicada por RF11.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

## Pruebas

### [EP05-HU051-T07] [Creación] Verificar exclusión concurrente de imputaciones

**Capa**: Infrastructure / pruebas SQL Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T02`, `EP05-HU051-T03`.  
**Criterios de aceptación cubiertos**: CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `tests/Unit/Infrastructure/CoreTracking/TimeTrackingConcurrencySqlServerTests.cs`
- Crear: `.github/workflows/core-tracking-tests.yml`

**Descripción**: Probar con dos contextos/conexiones SQL Server independientes y sincronización concurrente que dos intervalos solapados del mismo usuario no se confirman ambos y que el conflicto llega a la API como 409. Usar una base efímera de pruebas y las entidades/repositorios/executor existentes; no aplicar migraciones a una base de desarrollo o Azure ni agregar migración al arranque de la API. La CI automática ejecuta las pruebas unitarias sin iniciar SQL Server; los tests marcados `SqlServerFact` se omiten cuando no se proporciona explícitamente `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING` y se ejecutan en el entorno local de integración.

**Criterios de aceptación**:
- [x] La prueba usa SQL Server real, dos conexiones independientes y una barrera de inicio concurrente.
- [x] Como máximo una escritura solapada termina correctamente; la otra se rechaza como conflicto.
- [x] El test no se considera satisfecho por mocks, SQLite ni revisión estática.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` pasa en el entorno con SQL Server de pruebas.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/tasks.md` (T15, T16 y T30)
- `tests/Unit/Mycroft.Server.UnitTests.csproj`

### [EP05-HU051-T08] [Creación] Probar estados y reglas temporales del formulario

**Capa**: Frontend / pruebas  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T04`, `EP05-HU051-T05`, `EP05-HU051-T06`.  
**Criterios de aceptación cubiertos**: CA-2, CA-4, CA-5, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Usar Vitest y React Testing Library ya instalados, con servicios controlados. Cubrir loading/error/resultado, fecha pasada, bloqueo de futuro al divergir la hora/zona del navegador, errores DST y conflicto, y selección de tarea elegible.

**Criterios de aceptación**:
- [x] Las interacciones verifican accesiblemente los estados de carga, error y éxito.
- [x] Una fecha futura se deshabilita con `TimeZoneId`/`serverNowUtc` del servicio incluso si el reloj/zona del navegador difieren.
- [x] Las horas DST inválidas y el 409 se muestran como errores y no se reinterpretan en cliente.
- [x] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/agents/unit-tester.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/timeTracking/`

### [EP05-HU051-T09] [Creación] Medir el SLA de Core Tracking con carga controlada

**Capa**: Pruebas de rendimiento / CI  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T02`, `EP05-HU051-T03`, `EP05-HU051-T07`, `EP05-HU052-T03`, `EP05-HU052-T04`, `EP05-HU052-T05`.  
**Criterios de aceptación cubiertos**: HU-05.1 CA-12; HU-05.2 CA-9  
**Estimación**: 3-5 horas

**Archivos**:
- Crear: `.github/workflows/core-tracking-performance.yml`
- Crear: `tests/Performance/Mycroft.Server.PerformanceTests.csproj`
- Crear: `tests/Performance/Program.cs`
- Modificar: `Mycroft.Server/Program.cs`

**Descripción**: Crear un benchmark HTTP separado de la suite unitaria. Provisionar SQL Server 2022 y una base efímera exclusiva del benchmark; aplicar migraciones únicamente a esa base y sembrar una organización, 50 usuarios, 100 tareas y 10.000 imputaciones históricas por usuario. Medir individualmente los tres GET y los dos POST definidos por las specs con .NET 10 y un runner Linux x64 dedicado con recursos fijos/documentados, equivalente al entorno objetivo. Excluir dos minutos de calentamiento; medir cinco minutos con 30 usuarios concurrentes, cada uno limitado a una solicitud por segundo (30 solicitudes/s agregadas), y mezcla 80 % lecturas / 20 % escrituras válidas. Repetir la ejecución completa tres veces; verificar p95 por endpoint (`<300 ms` lectura, `<600 ms` escritura) y menos de 1 % de respuestas 5xx en cada repetición. El artefacto conserva SHA, recursos, volumen semilla, p50, p95 y errores. El workflow se ejecuta manualmente o bajo demanda y no reemplaza ni prolonga la suite normal.

**Criterios de aceptación**:
- [x] El harness mide el pipeline HTTP real de la API hasta completar serialización, incluyendo Application y SQL Server; excluye arranque y latencia de red/cliente.
- [ ] Cada endpoint de lectura cumple p95 `<300 ms` y cada endpoint de escritura p95 `<600 ms` en tres ejecuciones consecutivas.
- [x] Cada ejecución usa el volumen de datos, concurrencia, mezcla, calentamiento y duración establecidos en HU-05.1 CA-12.
- [ ] Cada ejecución registra menos de 1 % de respuestas HTTP 5xx y produce el artefacto reproducible definido en la spec.
- [x] La base de datos se crea y elimina de forma aislada; ninguna migración se aplica a una base local o de desarrollo.
- [x] La CI exige el runner dedicado `mycroft-perf`; las pruebas de rendimiento no se ejecutan como parte de `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj`.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/workflows/core-tracking-tests.yml`
- `tests/Unit/Infrastructure/CoreTracking/TimeTrackingConcurrencySqlServerTests.cs`
- `.github/specs/EP05-task-time-control/HU-05.1-registro-horario/spec.md` (CA-12)
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md` (CA-9)

## Advertencias

- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se usaron `architecture.md`, `coding-standards.md` y los diccionarios modulares disponibles.
- El modelo EF, `TimeEntry`, `ITimeEntryRepository`, su implementación transaccional y la migración existían antes de esta HU y se reutilizaron; no se duplicaron entidades ni migraciones.
- No se añaden dependencias frontend. Los registros de servicios/repositorios son manuales.
- CA-12 tiene protocolo y harness aprobados; su cumplimiento permanece pendiente de tres ejecuciones válidas en el runner dedicado. El entorno de CI requiere registrar el runner self-hosted con etiqueta `mycroft-perf`, definir `CORE_TRACKING_PERF_RUNNER_PROFILE` y configurar `MYCROFT_TEST_SQLSERVER_PASSWORD` como secret.
