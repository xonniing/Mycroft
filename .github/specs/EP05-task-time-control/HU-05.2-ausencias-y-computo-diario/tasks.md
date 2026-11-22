# HU-05.2 — Registrar ausencias y consultar el cómputo diario

## Resumen
- Total de tareas: 8
- Capas afectadas: Application, Infrastructure, Mycroft.Server/API, Frontend y pruebas.
- Archivos a crear: 17
- Archivos a modificar: 9
- Estimación total: 8-16 horas (1-2 días laborables).
- Aclaraciones PO incorporadas el 2026-11-22: el selector inicia hoy y permite pasado; la duración exacta se distribuye por fecha local y cada total diario agregado se redondea hacia arriba una vez; el solapamiento de ausencia responde con 400 genérico; no hay saldo/cómputo global.
- Estado de entrada: spec validada por PO el 2026-11-22. Los entregables RF11 pendientes trasladados desde HU-00.3 se trazan en `HU-00.3/tasks.md`.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP05-HU052-T02, EP05-HU052-T07, EP05-HU052-T08 |
| CA-2 | EP05-HU052-T01, EP05-HU052-T05, EP05-HU052-T07 |
| CA-3 | EP05-HU052-T01, EP05-HU052-T05 |
| CA-4 | EP05-HU052-T01, EP05-HU052-T05 |
| CA-5 | EP05-HU052-T02, EP05-HU052-T03, EP05-HU052-T05, EP05-HU052-T08 |
| CA-6 | EP05-HU052-T02, EP05-HU052-T07 |
| CA-7 | EP05-HU052-T05, EP05-HU052-T06, EP05-HU052-T07, EP05-HU052-T08 |
| CA-8 | EP05-HU052-T07 |
| CA-9 | EP05-HU051-T09 |
| CA-10 | EP05-HU052-T03, EP05-HU052-T05 |

## Aclaraciones incorporadas

- Una imputación que cruza medianoche se reparte por fecha local según la zona horaria configurada del servidor. Se suman primero las duraciones transcurridas exactas de todas las porciones del día; el total se redondea hacia arriba una sola vez al minuto entero. `TimeEntry.DurationMinutes` persistido sigue truncando fracciones.
- El selector inicia en hoy, permite fechas pasadas y bloquea fechas futuras.
- El solapamiento de rangos de ausencia se rechaza con `400 Bad Request` genérico.
- La ausencia justifica ese día en la UI, pero esta HU no calcula un saldo ni una meta global de jornada.
- RF11 conserva verde para totales diarios `<= 8 h` y naranja para `> 8 h`; esta lógica de color permanece en la UI.

## Tabla de contenidos
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.ServerAPI](#mycroftserverapi)
- [Frontend](#frontend)
- [Pruebas](#pruebas)
- [Advertencias](#advertencias)

## Application

### [EP05-HU052-T01] [Refactorización] Completar el servicio de ausencias

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T01`; reutiliza `EP00-HU003-T04` y `EP00-HU003-T17`.  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/IUserAbsenceService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/UserAbsenceService.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CreateUserAbsenceRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/UserAbsenceDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/CreateUserAbsenceRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**: Orquestar altas de `UserAbsence` con la identidad/organización de `ICurrentUser` y el `IUserAbsenceRepository.AddAsync` EF existente. Conservar `DateOnly`, extremos inclusivos, tipos `Vacation`/`SickLeave` y ausencia de campos médicos; las reglas de dominio/repo existentes rechazan rangos inválidos y solapados. No agregar edición/borrado ni detalles que RF11 no define.

**Criterios de aceptación**:
- [x] El request no acepta `UserId`, `OrganizationId` ni datos médicos.
- [x] Inicio/fin se conservan como días completos `DateOnly` inclusivos y solo se admiten tipos aprobados.
- [x] Los rangos solapados del mismo usuario se rechazan delegando en el repositorio existente.
- [x] Application registra explícitamente servicio y validador, sin assembly scanning.
- [x] Las pruebas de Application cubren tipos permitidos, rango inclusivo y propagación del solapamiento.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `.github/docs/functional-requirement/RF11_Time_Tracking.md`

### [EP05-HU052-T02] [Creación] Calcular resumen diario por fecha local

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU051-T01`.  
**Criterios de aceptación cubiertos**: CA-1, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/IDailyTimeSummaryService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/DailyTimeSummaryService.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/DailyTimeSummaryDto.cs`
- Crear: `Mycroft.Server/Application/Ports/CoreTracking/ITimeTrackingReadRepository.cs`
- Crear: `tests/Unit/Application/CoreTracking/DailyTimeSummaryServiceTests.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**: Consultar intervalos que intersectan el día local elegido y distribuir cada tramo por los límites de fecha local calculados con el `TimeZoneId` del `ITimeZoneProvider`; sumar la duración transcurrida exacta de todas las porciones y redondear hacia arriba una sola vez el agregado diario al minuto entero. Obtener los intervalos y ausencias mediante un puerto de lectura; no consultar directamente `DbContext`, conexiones ni SQL desde Application. La ausencia marca el día como justificado, pero no calcula un objetivo/saldo global. La UI, no este servicio, aplica el color del umbral. Esta regla de resumen no modifica `TimeEntry.DurationMinutes`, que trunca fracciones.

**Criterios de aceptación**:
- [x] El rango del día elegido se calcula en la zona horaria configurada y se consulta por instantes UTC.
- [x] Una imputación que cruza medianoche aporta solo el tiempo transcurrido exacto que intersecta cada fecha local; el test cubre dos fechas y verifica que no se duplica ni se pierde duración.
- [x] Se suman primero todas las duraciones exactas que intersectan la fecha y se redondea hacia arriba una sola vez el agregado diario a minuto entero; tests cubren un total entero y uno fraccionario.
- [x] La regla de redondeo del resumen no cambia el truncamiento de `TimeEntry.DurationMinutes`; no se calcula saldo global ni se devuelve un color desde el servicio.
- [x] Una fecha con ausencia se marca como justificada sin persistir detalles médicos ni impedir la lectura del total.
- [x] `Application/DependencyInjection.cs` registra explícitamente el servicio.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `.github/docs/functional-requirement/RF11_Time_Tracking.md`

## Infrastructure

### [EP05-HU052-T03] [Creación] Consultar imputaciones y ausencias para el día

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T02`; reutiliza `EP00-HU003-T18` como patrón Dapper/fábrica SQL cuando aplique.  
**Criterios de aceptación cubiertos**: CA-1, CA-5, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/CoreTracking/TimeTrackingReadRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Repositories/CoreTracking/TimeTrackingReadRow.cs`

**Descripción**: Implementar `ITimeTrackingReadRepository` con Dapper y consultas parametrizadas: intervalos que intersectan el rango UTC del día y ausencias inclusivas que cubren la fecha. Filtrar siempre por usuario y `OrganizationId`; incluir el contexto mínimo requerido para mostrar la imputación. No modificar entidades ni esquema.

**Criterios de aceptación**:
- [x] La consulta de intervalos usa `StartTime < dayEndUtc && EndTime > dayStartUtc` y permite incluir imputaciones iniciadas antes del día seleccionado.
- [x] La consulta de ausencias respeta extremos inclusivos y solo devuelve el usuario/tenant solicitados.
- [x] No hay concatenación de datos del usuario; todos los valores dinámicos se envían como parámetros Dapper.
- [x] No se accede a EF Core/DbContext para estas lecturas; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/tasks.md`

### [EP05-HU052-T04] [Configuración] Registrar persistencia de ausencias y consultas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T01`, `EP05-HU052-T03`; reutiliza `EP05-HU051-T02`.  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-5, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**: Registrar explícitamente el `IUserAbsenceRepository` EF y el `ITimeTrackingReadRepository` Dapper con las implementaciones existentes/nuevas. Reutilizar el lock/transacción por usuario ya registrado en HU-05.1; no duplicar registro de infraestructura común.

**Criterios de aceptación**:
- [x] `IUserAbsenceRepository` resuelve `UserAbsenceRepository` y las operaciones de alta mantienen lock/transacción existentes.
- [x] `ITimeTrackingReadRepository` resuelve el repositorio Dapper creado en T03.
- [x] El registro es manual, sin assembly scanning; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

## Mycroft.Server/API

### [EP05-HU052-T05] [Creación] Exponer ausencias y resumen del día

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T01`, `EP05-HU052-T02`, `EP05-HU052-T04`, `EP05-HU051-T03`, `HU-00.5/EP00-HU005-T15`.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-7, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/UserAbsencesController.cs`
- Modificar: `Mycroft.Server/Controllers/TimeEntriesController.cs`
- Crear: `tests/Unit/API/UserAbsencesControllerTests.cs`

**Descripción**: Exponer alta/consulta de ausencias y consulta de resumen para una fecha local seleccionada. Delegar en servicios de Application, obtener actor/tenant del principal autenticado y traducir errores siguiendo los contratos HTTP existentes. Un rango de ausencia solapado se rechaza con `400 Bad Request` genérico. No se define ni persiste información médica. No alterar rutas privadas del cliente.

**Criterios de aceptación**:
- [x] Las rutas requieren autenticación; ningún payload permite elegir el actor o tenant.
- [x] El request de ausencia acepta fechas completas inclusivas y tipos aprobados; rangos solapados se rechazan con `400 Bad Request` genérico, sin requerir un formato de error de negocio específico.
- [x] La consulta recibe un día local no futuro, devuelve el resumen y las imputaciones/ausencia de ese día, sin exponer datos de otro usuario/tenant.
- [x] Los Controllers no acceden directamente a repositorios, `DbContext` ni SQL.
- [x] Las pruebas verifican auth, aceptación de respuesta válida y rechazo del solapamiento con status 400 genérico.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `Mycroft.Server/Controllers/CalendarController.cs`
- `Mycroft.Server/Controllers/TasksController.cs`

## Frontend

### [EP05-HU052-T06] [Refactorización] Consultar resumen diario y ausencias desde el cliente

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T05`, `EP05-HU051-T04`.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-7, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/services/timeTrackingApi.ts`
- Modificar: `mycroft.client/src/features/timeTracking/types/timeEntry.ts`
- Modificar: `mycroft.client/src/features/timeTracking/hooks/useTimeTracking.ts`

**Descripción**: Añadir al cliente operaciones tipadas de consulta diaria y alta/consulta de ausencias; conservar el manejo de errores y token existente. El selector usa hoy como valor inicial, admite fechas pasadas y bloquea futuras con el contexto temporal del servidor.

**Criterios de aceptación**:
- [x] Requests de ausencia solo envían tipo y fechas; no incluyen actor ni detalle médico.
- [x] Consulta diaria transmite la fecha elegida como día local y maneja respuesta, vacío y errores.
- [x] El selector bloquea futuro por reloj/zona del servidor y no modifica las fechas inclusivas recibidas.
- [x] No se agregan dependencias frontend; build y lint pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `mycroft.client/src/features/timeTracking/services/timeTrackingApi.ts`
- `mycroft.client/package.json`

### [EP05-HU052-T07] [Creación] Mostrar total diario y gestionar ausencias

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T06`, `EP05-HU051-T06`.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/components/DailyTimeSummary.tsx`
- Crear: `mycroft.client/src/features/timeTracking/components/UserAbsenceForm.tsx`
- Crear: `mycroft.client/src/features/timeTracking/components/TimeEntryList.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`

**Descripción**: Añadir selector de fecha y vista diaria con lista, total y ausencia. Aplicar solo en UI el verde para `<=8 h` y naranja para `>8 h`. Presentar ausencias como días completos inclusivos, bloquear la imputación en días ausentes y mostrar una ausencia como justificación; no construir saldo, meta ni cómputo global de jornada.

**Criterios de aceptación**:
- [x] El selector inicia en hoy, permite fechas pasadas y no permite futuro.
- [x] El total diario suma la duración transcurrida exacta de las porciones de intervalos que caen en esa fecha local y redondea hacia arriba una sola vez el total agregado al minuto entero; los intervalos que cruzan medianoche se dividen y no se duplican.
- [x] El indicador conserva exactamente el umbral verde/naranja aprobado y se calcula en UI.
- [x] La UI permite crear Vacation/SickLeave con fechas inclusivas, refleja rangos bloqueados y no solicita ni muestra detalle médico.
- [x] Una fecha ausente se presenta como justificada; no existe saldo global ni una meta diaria adicional.
- [x] Se conservan ruta `/time-tracking`, shell, navegación y acción rápida; identidad visual según RF11.
- [x] Build y lint pasan sin desbordamiento horizontal en 360×640 y 1280×720 CSS px.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `mycroft.client/src/features/timeTracking/`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

## Pruebas

### [EP05-HU052-T08] [Creación] Probar distribución diaria y estados de ausencias

**Capa**: Frontend / pruebas  
**Tipo Azure DevOps**: Task  
**Dependencias**: `EP05-HU052-T02`, `EP05-HU052-T05`, `EP05-HU052-T06`, `EP05-HU052-T07`.  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-5, CA-6, CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Ampliar la suite Vitest/React Testing Library existente para verificar navegación de fecha, total diario, colores, ausencia inclusiva y estados loading/error/empty/success. La suite de Application de T02 verifica el algoritmo temporal y los límites por fecha local; estas pruebas no duplican esa responsabilidad.

**Criterios de aceptación**:
- [x] Las pruebas UI verifican verde a 8 h o menos y naranja por encima de 8 h.
- [x] Se verifica que el selector inicia hoy, acepta pasado y bloquea futuro según el contexto servidor.
- [x] Se verifica que alta y visualización de ausencias usan fechas completas inclusivas y no exponen campos médicos.
- [x] Se verifica la presentación de error al intentar imputar una fecha ausente y los estados de carga/vacío/éxito.
- [x] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/agents/unit-tester.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/timeTracking/`

## Advertencias

- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se usaron `architecture.md`, `coding-standards.md` y diccionarios modulares disponibles.
- `UserAbsence`, `IUserAbsenceRepository`, su repositorio EF y la migración ya existen; no se recrean ni se genera migración nueva.
- La consulta Dapper es necesaria para cumplir el patrón CQRS de lectura; los comandos mantienen EF Core y repositorios.
- El PO decidió responder los solapamientos de ausencia con `400 Bad Request` genérico; no se requiere un cuerpo de error de dominio específico.
- CA-9 comparte el protocolo y harness aprobados para HU-05.1 CA-12; su cumplimiento permanece pendiente de tres ejecuciones válidas en el runner dedicado `mycroft-perf`.
