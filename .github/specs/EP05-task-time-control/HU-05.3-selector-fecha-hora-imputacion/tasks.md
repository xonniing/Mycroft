# HU-05.3 — Vista mensual y selección de fecha/hora de imputación

## Resumen
- Total de tareas: 8
- Capas afectadas: Application, Infrastructure, Mycroft.Server/API y Frontend.
- Archivos a crear: aproximadamente 7; a modificar: aproximadamente 24, incluidos tests existentes.
- Estimación total: 8-16 horas.
- Estado de la spec: **Aprobada**. Implementación de las 8 tareas: **Completada**. La consulta SQL de integración queda condicionada a `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING`.
- La lectura mensual propuesta es un contrato nuevo, derivado del patrón local `GET /api/v1/time-entries/daily` y sus records `*Dto`: `GET /api/v1/time-entries/monthly?year=YYYY&month=MM`. La respuesta contiene por fecha únicamente `LocalDate`, `TotalMinutes` e `IsJustified`; no devuelve imputaciones ni detalles de ausencia. El contrato diario y los contratos de alta existentes no cambian.
- Patrón verificado: la lectura actual sigue `Controller → Application service → Application read port → Infrastructure Dapper repository`, con registros DI manuales. Aunque `architecture.md` describe MediatR/CQRS como objetivo, no hay `IRequest`/handlers/MediatR en la ruta actual; esta HU extiende el patrón operativo y no introduce otro mecanismo.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP05-HU053-T07 |
| CA-2 | EP05-HU053-T02, EP05-HU053-T07 |
| CA-3 | EP05-HU053-T02, EP05-HU053-T03, EP05-HU053-T04, EP05-HU053-T05, EP05-HU053-T07 |
| CA-4 | EP05-HU053-T07, EP05-HU053-T08 |
| CA-5 | EP05-HU053-T06 |
| CA-6 | EP05-HU053-T01, EP05-HU053-T06 |
| CA-7 | EP05-HU053-T01, EP05-HU053-T02 |
| CA-8 | EP05-HU053-T01, EP05-HU053-T06 |
| CA-9 | EP05-HU053-T06 |
| CA-10 | EP05-HU053-T06, EP05-HU053-T07, EP05-HU053-T08 |
| CA-11 | EP05-HU053-T02, EP05-HU053-T03, EP05-HU053-T04, EP05-HU053-T05 |

## Tabla de contenidos
- [Frontend Controls](#frontend-controls)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)
- [Riesgos](#riesgos)

## Frontend Controls

### [EP05-HU053-T01] [Refactorización] Separar fecha y hora de Inicio y Fin

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: HU-05.1; ninguna tarea técnica de HU-05.3.  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.css`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Sustituir cada `datetime-local` por controles diferenciados de fecha y hora. Al enviar, combinar literalmente ambos valores como wall-time `YYYY-MM-DDTHH:mm` para `startTime`/`endTime`; no convertirlos con `Date`, UTC ni la zona del navegador. Mantener el contrato de alta y las reglas de HU-05.1: hoy o pasado, límite de hora calculado desde `TimeZoneId`/`serverNowUtc`, `EndTime > StartTime`, cruce de medianoche válido y validación autoritativa del servidor para futuro y DST.

**Criterios de aceptación**:
- [x] Inicio y Fin exponen controles separados, accesibles e identificados por extremo.
- [x] Tests verifican que el payload conserva exactamente los wall-times elegidos, incluido un intervalo válido que cruza medianoche.
- [x] Las fechas futuras quedan bloqueadas con el contexto temporal del servidor; las fechas pasadas siguen admitidas y el límite de hora de hoy se conserva.
- [x] Se preservan tarea, estados de envío/éxito/error y mensajes 400/409; el cliente no reinterpreta una hora DST.
- [x] No cambian ruta, sesión, permisos, contrato API, persistencia UTC ni validaciones de HU-05.1.
- [x] Pasan los tests focales de tracking, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.1-registro-horario/spec.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`
- `mycroft.client/package.json`

## Application

### [EP05-HU053-T02] [Creación] Calcular resúmenes mensuales de fechas consultables

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: Ninguna tarea técnica; HU-05.2 para las reglas de cómputo diario.  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-7, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/MonthlyTimeSummaryDto.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/IMonthlyTimeSummaryService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/MonthlyTimeSummaryService.cs`
- Crear: `Mycroft.Server/Application/Ports/CoreTracking/MonthlyTimeTrackingReadModel.cs`
- Crear: `tests/Unit/Application/CoreTracking/MonthlyTimeSummaryServiceTests.cs`
- Modificar: `Mycroft.Server/Application/Ports/CoreTracking/ITimeTrackingReadRepository.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`
- Modificar: `Mycroft.Server/Application/Services/CoreTracking/DailyTimeSummaryService.cs`
- Modificar: `tests/Unit/Application/CoreTracking/DailyTimeSummaryServiceTests.cs`

**Descripción**: Añadir el caso de lectura mensual junto al servicio diario existente. El actor y `OrganizationId` se obtienen exclusivamente de `ICurrentUser`; la zona y el día actual se calculan con `ITimeZoneProvider` y el reloj UTC del servidor. Rechazar meses posteriores al mes local actual. Producir un resumen por cada fecha desde el inicio del mes hasta `min(fin del mes, hoy local)`; no producir ni solicitar fechas posteriores. Cada día incluye solo fecha local, minutos agregados y marca de ausencia. Como el cálculo necesario está encapsulado en métodos privados de `DailyTimeSummaryService`, extraer/exponer una rutina de cálculo pura compartida por diario y mensual o reorganizar el servicio para que ambos casos invoquen exactamente la misma rutina; no duplicar conversión de límites locales, intersecciones, distribución ni redondeo. La rutina debe admitir una proyección interna mínima del puerto con intervalos de imputación y rangos de ausencia, distinta del DTO de presentación y sin datos de tarea o médicos. Preservar el servicio, DTO y resultados diarios actuales.

**Criterios de aceptación**:
- [x] El contrato mensual es plano y contiene solo fecha local, total de minutos y marca de justificación; no contiene entradas, tareas ni detalles de ausencia.
- [x] El puerto entrega a Application una proyección interna de solo intervalos (`StartTime`, `EndTime`) y rangos inclusivos de ausencia (`StartDate`, `EndDate`); no reutiliza DTOs de presentación ni incluye datos de tarea o médicos.
- [x] Un mes pasado incluye todos sus días; el mes actual incluye días hasta hoy; un mes futuro se rechaza antes de consultar el repositorio.
- [x] Cada fecha sin imputación genera total cero; las fechas posteriores a hoy no aparecen en el resultado.
- [x] Los tests cubren mes/año inválidos o futuros, usuario y organización autenticados, reparto entre fechas locales y a través de un límite mensual, ausencia inclusiva, redondeo agregado una sola vez y un día local de duración distinta de 24 horas por DST.
- [x] Los tests de `DailyTimeSummaryService` confirman que los resultados diarios existentes se preservan tras compartir la rutina; no cambia `DailyTimeSummaryDto` ni el contrato diario.
- [x] El servicio y su puerto se registran según convenciones existentes; `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` pasan.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `Mycroft.Server/Application/Services/CoreTracking/DailyTimeSummaryService.cs`
- `Mycroft.Server/Application/Ports/CoreTracking/ITimeTrackingReadRepository.cs`
- `tests/Unit/Application/CoreTracking/DailyTimeSummaryServiceTests.cs`

## Infrastructure

### [EP05-HU053-T03] [Creación] Leer el agregado mensual con Dapper y aislamiento tenant

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T02.  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/CoreTracking/TimeTrackingReadRepository.cs`
- Modificar: `tests/Unit/Infrastructure/CoreTracking/TimeTrackingConcurrencySqlServerTests.cs`

**Descripción**: Implementar el método mensual del puerto con una lectura Dapper por mes, preferentemente un único comando parametrizado con conjuntos de resultados separados para intervalos y ausencias. Proyectar exclusivamente `StartTime`/`EndTime` de imputaciones y `StartDate`/`EndDate` de ausencias, conforme al modelo de lectura de Application; no seleccionar título, tarea, DTO de presentación ni datos médicos. Cada conjunto debe filtrar por `UserId` y `OrganizationId` autenticados; imputaciones usan intersección semiabierta de instantes y ausencias sus fechas inclusivas. Propagar `CancellationToken` y no crear tablas ni migraciones. Reutilizar el registro existente de `ITimeTrackingReadRepository` en `Infrastructure/DependencyInjection.cs`; revisar que no haya registros duplicados y modificar ese archivo solo si una justificación concreta lo requiere.

**Criterios de aceptación**:
- [x] No se realizan consultas diarias en abanico: una llamada al puerto obtiene los datos del período mensual.
- [x] SQL parametrizado selecciona solo los cuatro campos de la proyección mensual y aplica aislamiento simultáneo por usuario y `OrganizationId` en imputaciones y ausencias, con límites correctos de intersección.
- [x] No se devuelve información de tareas, contratos de presentación, datos médicos ni filas de otros usuarios/tenants.
- [x] La prueba SQL comprueba parámetros, límites, tenant y exclusión de datos ajenos; solo se ejecuta mediante el mecanismo condicional `SqlServerFact` cuando se configura `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING`.
- [x] Se conserva una sola inscripción de `ITimeTrackingReadRepository` en `Infrastructure/DependencyInjection.cs`; no se añade una segunda. No se modifica el esquema.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` pasa sin requerir SQL local (las pruebas SQL quedan omitidas si no se configura la variable); `dotnet build Mycroft.slnx` pasa.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Infrastructure/Repositories/CoreTracking/TimeTrackingReadRepository.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- `tests/Unit/Infrastructure/CoreTracking/TimeTrackingConcurrencySqlServerTests.cs`

## Mycroft.Server

### [EP05-HU053-T04] [Creación] Exponer la lectura mensual autenticada

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T02 y EP05-HU053-T03.  
**Criterios de aceptación cubiertos**: CA-3, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/TimeEntriesController.cs`
- Modificar: `tests/Unit/API/TimeEntriesControllerTests.cs`

**Descripción**: Añadir a `TimeEntriesController` el endpoint autenticado mensual hermano de `daily`, usando los parámetros de año/mes y el record de Application definidos en T02 según las convenciones verificadas. Devolver únicamente los campos mínimos para la grilla. Delegar en Application; mapear mes inválido o futuro a `400 Bad Request`. No aceptar actor/tenant en query o body y no alterar endpoints, payloads o respuestas existentes.

**Criterios de aceptación**:
- [x] Una solicitud de mes vigente devuelve solo fechas hasta hoy local; las fechas futuras no forman parte del contrato de respuesta.
- [x] Mes/año inválidos o mes posterior al actual local se rechazan con 400 antes de leer datos.
- [x] La prueba de Controller verifica respuesta, mapeo 400 y atributo `[Authorize]`; el servicio recibe solo el período, no actor/tenant del cliente.
- [x] Se preservan sin cambios el endpoint y DTO `daily`, las rutas de altas, las respuestas 400/409 de HU-05.1 y las rutas de ausencias de HU-05.2.
- [x] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` pasan.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.1-registro-horario/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/TimeEntriesController.cs`
- `tests/Unit/API/TimeEntriesControllerTests.cs`

## Frontend

### [EP05-HU053-T05] [Creación] Integrar el cliente y la consulta mensual

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T04.  
**Criterios de aceptación cubiertos**: CA-3, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/types/timeEntry.ts`
- Modificar: `mycroft.client/src/features/timeTracking/services/timeTrackingApi.ts`
- Modificar: `mycroft.client/src/features/timeTracking/services/timeTrackingApi.test.ts`
- Modificar: `mycroft.client/src/features/timeTracking/hooks/useTimeTracking.ts`
- Crear: `mycroft.client/src/features/timeTracking/hooks/useTimeTracking.test.tsx`

**Descripción**: Añadir tipos para los tres campos del resumen mensual y un método API tipado usando el endpoint/contrato mensual propuesto por esta descomposición. El hook realiza una consulta por mes con la sesión vigente, clave de caché por actor/mes, propagación de cancelación y errores existentes; las altas de imputación y ausencia invalidan el resumen mensual. El mes inicial seleccionado se deriva de `serverNowUtc` en `TimeZoneId`, no del reloj/zona del navegador. Mantener disponible la operación diaria sin cambiar su contrato ni usarla para poblar la grilla.

**Criterios de aceptación**:
- [x] La prueba de API verifica URL/mes, token de sesión, propagación de `AbortSignal` y preservación de errores HTTP.
- [x] Tests focales del hook verifican que el mes inicial se deriva de `serverNowUtc`/`TimeZoneId` incluso al cruzar el límite de mes UTC/local, y que se carga el resumen mensual seleccionado.
- [x] Tests focales verifican la propagación/cancelación de la consulta mensual y la invalidez de su caché tras el éxito de ambas mutaciones: crear imputación y registrar ausencia.
- [x] La consulta del mes produce una única llamada mensual y no genera una petición por día ni solicitudes para fechas futuras.
- [x] El tipo de respuesta no incluye entradas, datos de tarea ni datos médicos; el cliente no envía `UserId` ni `OrganizationId`.
- [x] Se conserva el método diario y las mutaciones actuales; sus contratos y autenticación no cambian.
- [x] Pasan los tests focales de tracking, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/timeTracking/types/timeEntry.ts`
- `mycroft.client/src/features/timeTracking/services/timeTrackingApi.ts`
- `mycroft.client/src/features/timeTracking/hooks/useTimeTracking.ts`
- `mycroft.client/package.json`

### [EP05-HU053-T06] [Refactorización] Separar acciones y formularios en modales

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T01.  
**Criterios de aceptación cubiertos**: CA-5, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.css`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Sustituir la presentación permanente de los formularios por dos acciones explícitas, una para imputación y otra para ausencia, que abren diálogos independientes. Reutilizar `TimeEntryForm`, `UserAbsenceForm`, mutaciones, validaciones, payloads y estados existentes; seguir el patrón accesible de diálogo del cliente. No añadir edición/eliminación, saldos ni detalles médicos.

**Criterios de aceptación**:
- [x] Cada acción abre/cierra su propio diálogo accesible y no mezcla los formularios.
- [x] La imputación conserva selección de tarea, controles fecha/hora, wall-times, estados y errores 400/409 de HU-05.1.
- [x] La ausencia conserva `Vacation`/`SickLeave`, fechas inclusivas, rechazo 400 vigente y ausencia de campos médicos.
- [x] Tests verifican apertura, cancelación y envío de ambos payloads existentes y presentan un error del servicio.
- [x] Ruta `/time-tracking`, sesión, shell, navegación, permisos y contratos permanecen intactos.
- [x] Pasan los tests focales de tracking, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.1-registro-horario/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- `mycroft.client/src/features/timeTracking/components/UserAbsenceForm.tsx`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- `mycroft.client/package.json`

### [EP05-HU053-T07] [Creación] Integrar la grilla mensual como vista principal

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T05 y EP05-HU053-T06.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/timeTracking/components/MonthlyTimeTrackingGrid.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.css`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Reemplazar el resumen diario aislado por una grilla mensual a ancho completo. Abrir en el mes local actual calculado con el contexto del servidor; permitir navegar únicamente hacia meses anteriores. Representar todos los días del mes: los días posteriores a hoy en el mes actual quedan vacíos y deshabilitados, no se seleccionan ni generan consultas diarias. Para días consultables mostrar fecha, total y ausencia justificada; calcular en UI el indicador verde para `<= 8 h` y naranja para `> 8 h`. Pulsar una celda habilitada únicamente la selecciona en la grilla; no abre ningún modal. Conservar la nota de identidad visual aplicable ya presente en RF11/HU-05.1/HU-05.2, sin ampliar el alcance visual EP002 ni crear RF/RNF.

**Criterios de aceptación**:
- [x] La página abre en el mes local del servidor, ofrece navegación hacia atrás y no permite avanzar al mes actual ni a meses futuros.
- [x] La grilla presenta todos los días del mes y ocupa el ancho disponible; la vista sustituye el resumen diario como contenido principal.
- [x] Los días futuros del mes actual están vacíos/deshabilitados; no se solicita resumen por fecha y el endpoint mensual devuelve solo días hasta hoy local.
- [x] Pulsar un día habilitado solo lo selecciona en la grilla y no abre el modal de imputación ni el de ausencia.
- [x] Los tests verifican que un día futuro/deshabilitado no puede seleccionarse ni sustituir la selección vigente.
- [x] Los tests cubren mes inicial frente a una zona del navegador distinta, navegación hacia atrás, días vacíos/deshabilitados, total/color y ausencia.
- [x] Se mantienen `/time-tracking`, shell, navegación, permisos, identidad visual aplicable y estados accesibles de carga/error/vacío.
- [x] Pasan los tests focales de tracking, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.2-ausencias-y-computo-diario/spec.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/docs/functional-requirement/RF11_Time_Tracking.md`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- `mycroft.client/src/features/timeTracking/components/DailyTimeSummary.tsx`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/package.json`

### [EP05-HU053-T08] [Refactorización] Abrir imputación con el día seleccionado

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada
**Dependencias**: EP05-HU053-T01, EP05-HU053-T06 y EP05-HU053-T07.  
**Criterios de aceptación cubiertos**: CA-4, CA-6, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- Modificar: `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

**Descripción**: Mantener la selección de día como un paso separado de la apertura del modal. Al invocar la acción «Imputación», abrir su modal con el día actualmente seleccionado en la grilla precargado como fecha de Inicio; no cambiar automáticamente la fecha de Fin ni inventar otro efecto funcional. La celda no abre el modal y las celdas futuras/deshabilitadas no pueden seleccionar una fecha. La acción independiente de registrar ausencia conserva su propio modal y no se invoca desde la celda ni como parte de esta acción.

**Criterios de aceptación**:
- [x] Tras seleccionar un día habilitado en la grilla, invocar la acción separada «Imputación» abre el modal y precarga exactamente ese día como fecha de Inicio.
- [x] Un test verifica los dos pasos por separado: el clic en celda solo selecciona y la acción «Imputación» abre el modal con esa fecha inicial.
- [x] La selección no convierte el día mediante la zona horaria del navegador y conserva hora vacía/selección manual según el formulario vigente.
- [x] Un día futuro/deshabilitado no puede seleccionarse; no abre el modal ni cambia la fecha seleccionada o la fecha del formulario.
- [x] La acción de ausencia permanece separada y su flujo/modal no se activa al seleccionar un día ni al abrir «Imputación».
- [x] Se preservan wall-time, límites temporales, errores, permisos y ruta; pasan tests, build y lint frontend.

**Contexto a leer**:
- `.github/specs/EP05-task-time-control/HU-05.3-selector-fecha-hora-imputacion/spec.md`
- `.github/specs/EP05-task-time-control/HU-05.1-registro-horario/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.tsx`
- `mycroft.client/src/features/timeTracking/components/MonthlyTimeTrackingGrid.tsx`
- `mycroft.client/src/features/timeTracking/components/TimeEntryForm.tsx`
- `mycroft.client/src/features/timeTracking/components/TimeTrackingPage.test.tsx`

## Riesgos
- **Límites temporales y DST**: los límites de cada fecha deben seguir la zona configurada del servidor, incluyendo cambios DST; no asumir días de 24 horas. Reutilizar el algoritmo diario y sumar ticks exactos antes del redondeo único por fecha.
- **Futuro**: el cliente pide un mes, nunca un resumen por cada celda. La API rechaza meses futuros y recorta el mes actual a hoy local; la grilla renderiza los días restantes vacíos y deshabilitados.
- **Aislamiento**: toda lectura mensual se filtra en Infrastructure por usuario autenticado y organización; no confiar en IDs enviados por el cliente.
- **Contrato**: limitar la respuesta mensual a fecha, minutos y marca de justificación. No reutilizar el DTO diario (que contiene entradas y detalle de ausencia) como respuesta mensual ni alterar ese DTO.
- **Rendimiento**: el lote elimina el fan-out HTTP; la lectura Dapper debe mantenerse acotada al rango mensual y tenant. El SLA existente es del endpoint diario, por lo que la latencia mensual real queda como riesgo operativo a observar, sin introducir una tarea de benchmark fuera del alcance.
- **Arquitectura**: la documentación describe MediatR como objetivo, pero la lectura actual implementa servicio/puerto/repositorio sin handlers. No introducir MediatR, una migración o cambios de arquitectura como parte de esta HU.
- **Visual**: conservar las referencias y notas de identidad visual ya aplicables en RF11/HU-05.1/HU-05.2; no extender por este backlog la directriz privada de EP002 ni crear requisitos visuales nuevos.