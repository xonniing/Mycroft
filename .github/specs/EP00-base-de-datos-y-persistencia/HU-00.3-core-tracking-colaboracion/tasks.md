# HU-00.3 — Core Tracking y colaboración en tareas

## Resumen
- Estado de la spec fuente: **Validada por PO el 2026-10-12**. Este backlog reemplaza los IDs y el alcance del backlog anterior.
- Estado de planificación: **Descompuesta; las tareas que requieren el actor autenticado dependen de `HU-00.5/EP00-HU005-T14` y `HU-00.5/EP00-HU005-T15`**. Se incorporan las decisiones PO del 2026-10-12 y la aclaración sobre migraciones locales del 2026-10-18.
- Total de tareas: 36.
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server/API y Frontend, como carpetas/capas temporales dentro del único proyecto backend existente `Mycroft.Server` y del proyecto cliente `mycroft.client`.
- Archivos previstos: 88 nuevos y 15 existentes modificados (rutas únicas; cada tarea enumera sus rutas).
- Estimación: 36-72 horas (4.5-9 días laborables).
- Persistencia: EF Core para escrituras; Dapper para la consulta del hilo según arquitectura, con paquete/fábrica explícitos en T18 porque no existen actualmente.
- Frontend: React/TypeScript existente y `fetch`; no se añaden dependencias de producción. Vitest ya está declarado como framework del proyecto JavaScript; T33 incorpora el mínimo runner/UI testing que falta.
- Tests: se crean proyecto xUnit y workflow CI SQL Server; T33 añade ejecución CI de tests UI. Compose ya ofrece SQL Server local, pero no existe hoy proyecto de tests ni workflow de pruebas.

## Trazabilidad de criterios de aceptación

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | EP00-HU003-T01, EP00-HU003-T05, EP00-HU003-T11, EP00-HU003-T16, EP00-HU003-T22, EP00-HU003-T23, EP00-HU003-T28 |
| CA-2 | EP00-HU003-T01, EP00-HU003-T05, EP00-HU003-T23, EP00-HU003-T25, EP00-HU003-T28, EP00-HU003-T34 |
| CA-3 | EP00-HU003-T01, EP00-HU003-T05, EP00-HU003-T11, EP00-HU003-T16, EP00-HU003-T25, EP00-HU003-T28 |
| CA-4 | EP00-HU003-T15, EP00-HU003-T16, EP00-HU003-T22, EP00-HU003-T23, EP00-HU003-T30 |
| CA-5 | EP00-HU003-T01, EP00-HU003-T05, EP00-HU003-T16, EP00-HU003-T23, EP00-HU003-T28 |
| CA-6 | EP00-HU003-T02, EP00-HU003-T07, EP00-HU003-T12, EP00-HU003-T18, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T28, EP00-HU003-T31, EP00-HU003-T35 |
| CA-7 | EP00-HU003-T03, EP00-HU003-T08, EP00-HU003-T13, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T22, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T28, EP00-HU003-T29, EP00-HU003-T31, EP00-HU003-T35 |
| CA-8 | EP00-HU003-T03, EP00-HU003-T08, EP00-HU003-T13, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T22, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T29 |
| CA-9 | EP00-HU003-T10, EP00-HU003-T11, EP00-HU003-T12, EP00-HU003-T13, EP00-HU003-T14, EP00-HU003-T16, EP00-HU003-T17, EP00-HU003-T18, EP00-HU003-T19, EP00-HU003-T22, EP00-HU003-T29 |
| CA-10 | EP00-HU003-T04, EP00-HU003-T06, EP00-HU003-T14, EP00-HU003-T15, EP00-HU003-T17, EP00-HU003-T22, EP00-HU003-T23, EP00-HU003-T25, EP00-HU003-T28, EP00-HU003-T30, EP00-HU003-T34 |
| CA-11 | EP00-HU003-T03, EP00-HU003-T08, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T22, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T31, EP00-HU003-T35 |
| CA-12 | EP00-HU003-T11, EP00-HU003-T16, EP00-HU003-T22, EP00-HU003-T23 |
| CA-13 | EP00-HU003-T22, EP00-HU003-T36 |

Las tareas de pruebas no convierten un criterio en satisfecho por estar planificadas: CA-4 y CA-5 requieren ejecución reproducible y resultados verificables.

## Traslado del alcance RF11 a EP05 (2026-11-22)

> El PO trasladó a EP05 la titularidad de los entregables pendientes de RF11 para evitar mantenerlos activos en dos épicas. Las tareas anteriores se conservan como trazabilidad histórica; sus partes RF11 quedan sustituidas por las tareas EP05 indicadas. El trabajo de RF03/RF16 y los componentes compartidos de HU-00.3 permanecen en esta HU.

| Alcance RF11 previo | Sustitución EP05 |
|---|---|
| T05/T06 — servicios Application de imputaciones/ausencias | HU-05.1 T01; HU-05.2 T01/T02 |
| T09 — registros Application correspondientes a TimeEntry/UserAbsence | HU-05.1 T01; HU-05.2 T01/T02 |
| T21 — registros Infrastructure correspondientes a repositorios tracking | HU-05.1 T02; HU-05.2 T04 |
| T23 — API de imputaciones/ausencias | HU-05.1 T03; HU-05.2 T05 |
| T25 — UI de imputaciones/ausencias | HU-05.1 T04-T06; HU-05.2 T06-T07 |
| T30 — prueba concurrente de tracking | HU-05.1 T07 |
| T34 — pruebas UI de imputaciones/ausencias | HU-05.1 T08; HU-05.2 T08 |

## Trazabilidad de requisitos aprobados aplicables

| Requisito canónico | Alcance aplicado en esta HU | Tareas principales |
|---|---|---|
| RF03 — Task Engine | Adjuntos a Task; límite por archivo y MIME real. | EP00-HU003-T08, EP00-HU003-T13, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T26, EP00-HU003-T35 |
| RF11 — Time Tracking | Rangos, futuro, duración, solapamiento, inmutabilidad, ausencias y UI. | EP00-HU003-T01, EP00-HU003-T05, EP00-HU003-T06, EP00-HU003-T11, EP00-HU003-T15, EP00-HU003-T16, EP00-HU003-T17, EP00-HU003-T23, EP00-HU003-T25, EP00-HU003-T34 |
| RF16 — Collaboration Thread | Comentarios, autoría, adjuntos y presentación del hilo. | EP00-HU003-T02, EP00-HU003-T03, EP00-HU003-T07, EP00-HU003-T08, EP00-HU003-T12, EP00-HU003-T13, EP00-HU003-T18, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T35 |
| RNF06 — File Management | PDF/JPG/PNG, MIME real, 10,485,760 bytes inclusivos por archivo, volumen persistente. | EP00-HU003-T08, EP00-HU003-T19, EP00-HU003-T20, EP00-HU003-T24, EP00-HU003-T26, EP00-HU003-T35 |
| RF06 — Audit Logs | No se incorpora auditoría a esta HU. RF06 es auditoría, no Time Tracking. | Fuera del alcance funcional de esta HU. |
| RF07 — Azure DevOps Sync | No se incorpora sincronización ADO. RF07 no define solapamientos. | Fuera del alcance funcional de esta HU. |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)
- [Pruebas](#pruebas)
- [Documentación](#documentación)
- [Pruebas de UI](#pruebas-de-ui)
- [Puntos abiertos](#puntos-abiertos)

## Domain

### [EP00-HU003-T01] [Creación] Modelar TimeEntry válida e inmutable
**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: `HU-00.2/TASK-006`; `HU-00.1/TASK-002`
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CoreTracking/TimeEntry.cs`
- Crear: `Mycroft.Server/Domain/Repositories/ITimeEntryRepository.cs`

**Descripción**: Modelar los campos aprobados. La creación recibe instantes UTC y `utcNow`, exige `EndTime > StartTime`, rechaza futuro y calcula minutos completos truncando fracciones. Propiedades no mutables y contrato sin Update/Delete; no incluir ProjectId.

**Criterios de aceptación**:
- [ ] La validación y `DurationMinutes = floor(elapsed minutes)` se aplican en Domain sobre instantes UTC.
- [ ] No hay operaciones de actualización/borrado ni dependencia de EF Core, Application, ASP.NET Core o Infrastructure.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

### [EP00-HU003-T02] [Creación] Modelar propiedad y operaciones de Comment
**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: `HU-00.2/TASK-006`; `HU-00.1/TASK-002`
**Criterios de aceptación cubiertos**: CA-6
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CoreTracking/Comment.cs`
- Crear: `Mycroft.Server/Domain/Repositories/ICommentRepository.cs`

**Descripción**: Modelar Comment con autoría inmutable, contenido y fecha UTC. Edición/eliminación de contenido verifica `actorUserId == UserId`; el contrato permite lecturas por tarea para orden cronológico.

**Criterios de aceptación**:
- [ ] `UserId` no puede cambiar; solo el autor edita o elimina.
- [ ] La infracción de propiedad se distingue para traducirse a `403 Forbidden`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF16.

### [EP00-HU003-T03] [Creación] Modelar Attachment con exactamente un padre
**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T02`; `HU-00.2/TASK-006`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CoreTracking/Attachment.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IAttachmentRepository.cs`

**Descripción**: Modelar solo `Id`, `GuidName`, `OriginalName`, `MimeType`, `FileSize`, `OrganizationId`, `TaskId?` y `CommentId?`. Validar un padre y usar GuidName como identificador del volumen. No incluir RelatedType/RelatedId, CommentAttachment, FileName ni StoragePath.

**Criterios de aceptación**:
- [ ] Se rechaza cero o dos padres; `FileSize` representa bytes.
- [ ] La entidad no sustituye inspección MIME ni validación de tamaño por archivo.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF03; RF16.

### [EP00-HU003-T04] [Creación] Modelar UserAbsence y tipos aprobados
**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: `HU-00.1/TASK-002`
**Criterios de aceptación cubiertos**: CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/CoreTracking/UserAbsence.cs`
- Crear: `Mycroft.Server/Domain/Entities/CoreTracking/AbsenceType.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IUserAbsenceRepository.cs`

**Descripción**: Modelar `StartDate`/`EndDate` como `DateOnly`, rango de días completos inclusivo, `Vacation = 1`, `SickLeave = 2` y `CreatedAt` UTC. No admitir ni persistir detalles médicos.

**Criterios de aceptación**:
- [ ] `EndDate >= StartDate`; rango inclusivo solapado se define por `existing.StartDate <= requested.EndDate && existing.EndDate >= requested.StartDate`.
- [ ] No se agregan campos médicos ni tipos no aprobados.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

## Application

### [EP00-HU003-T05] [Creación] Orquestar imputaciones y zona horaria
**Capa**: Application
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T01`; `HU-00.2/TASK-006`; `HU-00.1/TASK-002`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-12
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/ITimeTrackingService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/TimeTrackingService.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CreateTimeEntryRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/TimeEntryDto.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/TimeContextDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/CreateTimeEntryRequestValidator.cs`

**Descripción**: Obtener el actor exclusivamente de `ICurrentUser` definido por `HU-00.5/EP00-HU005-T14`; nunca aceptar `UserId` en el request. Resolver cada wall-time usando explícitamente el `TimeZoneInfo` configurado por entorno, convertirlo a UTC y rechazar valores locales inexistentes o ambiguos por DST; no recurrir a la zona horaria del host. Proveer `TimeContextDto` con el `TimeZoneId` configurado y el instante actual `serverNowUtc` obtenido en UTC para que la UI use el reloj/zona del servidor. Validar con FluentValidation solo campos requeridos/forma de entrada, sin duplicar reglas de Domain ni introducir límites no aprobados; las reglas DST permanecen en el servicio. Persistir/leer instantes UTC, comparar futuro en UTC y delegar rango/duración a Domain. Solo creación/lectura, nunca Update/Delete; no hardcodear `TimeZoneId`.

**Criterios de aceptación**:
- [ ] La conversión wall-time ↔ UTC usa el `TimeZoneInfo` configurado explícitamente, nunca la zona del host; rechaza horas locales inexistentes o ambiguas por DST para traducirlas a HTTP 400.
- [ ] Las pruebas de Application cubren wall-times inválidos/ambiguos y valores válidos en ambos bordes de las transiciones DST con una zona de prueba explícita.
- [ ] El validador rechaza únicamente campos requeridos ausentes/default definidos por el contrato; no sustituye la validación DST ni duplica invariantes de Domain.
- [ ] El contexto temporal devuelve el `TimeZoneId` configurado y `serverNowUtc`; ambos valores provienen de configuración/reloj del servidor, nunca del payload.
- [ ] Entrada y presentación usan la zona configurada del servidor; almacenamiento/validación usan UTC.
- [ ] Fracciones de minuto se truncan y no se agrega ProjectId.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

### [EP00-HU003-T06] [Creación] Orquestar ausencias y bloqueo por fechas locales
**Capa**: Application
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T04`, `EP00-HU003-T05`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/IUserAbsenceService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/UserAbsenceService.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CreateUserAbsenceRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/UserAbsenceDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/CreateUserAbsenceRequestValidator.cs`

**Descripción**: Obtener el usuario únicamente del contrato confiable de usuario actual, nunca del request. El validador comprueba campos requeridos y que el tipo sea uno de los dos valores aprobados, sin añadir restricciones de rango; Application/Domain rechazan rangos inclusivos inválidos/solapados. Antes de crear una imputación, convertir ambos instantes a fechas locales `DateOnly` y rechazar si cualquier fecha tocada, incluido cruce de medianoche, está cubierta.

**Criterios de aceptación**:
- [ ] No se crea una ausencia que se solapa inclusivamente con otra del usuario.
- [ ] Se revisan todos los días locales tocados por la imputación, no solo su fecha inicial.
- [ ] El validador no introduce campos médicos ni reglas o tipos de ausencia distintos de los aprobados.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

### [EP00-HU003-T07] [Creación] Orquestar hilo y autorización de Comments
**Capa**: Application
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T02`, `EP00-HU003-T03`, `EP00-HU003-T08`; `HU-00.2/TASK-006`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-6
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/ICommentService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/CommentService.cs`
- Crear: `Mycroft.Server/Application/Ports/ICommentQueryRepository.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CreateCommentRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/UpdateCommentRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/CommentDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/CreateCommentRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/UpdateCommentRequestValidator.cs`

**Descripción**: Obtener el actor de `ICurrentUser` definido por `HU-00.5/EP00-HU005-T14`, nunca del payload. Implementar publicación, listado cronológico, edición y borrado por usuario actual; los validadores comprueban que el contenido requerido no sea nulo/esté ausente, sin rechazar cadenas vacías ni fijar longitudes u otras reglas no especificadas. El puerto de query de Application devuelve un DTO de hilo con `FullName` y sin `AvatarUrl`. Para borrar un Comment con adjuntos, verificar autoría, eliminar explícitamente bytes y luego borrar filas Attachment y Comment en una transacción SQL, con FK `NoAction`. Si falla una eliminación física o SQL, no responder éxito; hacer el borrado físico idempotente (archivo ausente cuenta como ya eliminado), conservar las filas SQL cuando falle la fase física y permitir reintentar hasta converger; los errores se exponen como operación fallida, nunca como éxito parcial. No cambiar autoría.

**Criterios de aceptación**:
- [ ] El hilo se ordena del más antiguo al más reciente y expone solo `FullName` como dato de Identity.
- [ ] La lectura depende de un puerto de query definido en Application; no filtra DTOs de Application a Domain.
- [ ] Solo el autor puede editar/eliminar; otros actores reciben 403 sin modificar el comentario.
- [ ] Los validadores aplican los campos requeridos por los contratos y no añaden restricciones de contenido no aprobadas.
- [ ] Borrar con adjuntos elimina bytes, metadatos y Comment por pasos explícitos; el éxito solo se devuelve al completar todos y un reintento es idempotente tras fallos físicos/SQL.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF16.

### [EP00-HU003-T08] [Creación] Orquestar carga y validación de adjuntos
**Capa**: Application
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T03`; `HU-00.2/TASK-006`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/CoreTracking/IAttachmentService.cs`
- Crear: `Mycroft.Server/Application/Services/CoreTracking/AttachmentService.cs`
- Crear: `Mycroft.Server/Application/Ports/IAttachmentStorage.cs`
- Crear: `Mycroft.Server/Application/Ports/IAttachmentContentInspector.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/UploadAttachmentRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/CoreTracking/AttachmentDto.cs`
- Crear: `Mycroft.Server/Application/Validators/CoreTracking/UploadAttachmentRequestValidator.cs`

**Descripción**: Obtener la organización/actor del contexto confiable, nunca de `UserId` recibido en el request. Cada petición de carga contiene exactamente un archivo; varios adjuntos se envían en peticiones separadas, sin límite agregado de negocio. El validador exige el archivo único requerido; el servicio/inspector conserva como autoridad las comprobaciones de padre/tenant, tamaño inclusivo y contenido real. Persistir metadatos/bytes sin ruta física. Si falla la persistencia SQL tras guardar bytes, limpiar el objeto escrito; la limpieza es idempotente y los fallos de compensación se registran y no se presentan como carga exitosa. La reconciliación posterior de objetos huérfanos queda fuera de esta HU como riesgo residual aceptado por PO.

**Criterios de aceptación**:
- [ ] Rechaza padre inválido/otro tenant, formatos distintos de PDF/PNG/JPG y archivo de más de 10,485,760 bytes; el límite exacto se admite.
- [ ] Acepta exactamente un archivo por petición; múltiples adjuntos usan peticiones independientes y no se aplica un límite agregado de negocio.
- [ ] MIME persistido deriva de los bytes inspeccionados, no solo del nombre o MIME declarado.
- [ ] La validación de request exige exactamente un archivo y no convierte el tamaño máximo por archivo en un límite agregado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF03; RF16; RNF06.

### [EP00-HU003-T09] [Configuración] Registrar Application explícitamente
**Capa**: Application
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T05`, `EP00-HU003-T06`, `EP00-HU003-T07`, `EP00-HU003-T08`
**Criterios de aceptación cubiertos**: CA-2, CA-6, CA-10, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/DependencyInjection.cs`
- Modificar: `Mycroft.Server/Mycroft.Server.csproj`

**Descripción**: Registrar explícitamente los servicios y validadores Application de esta HU. FluentValidation está aprobado por `architecture.md` y `coding-standards.md`, pero no está instalado: añadir solo el paquete necesario y registrar los validadores de forma manual, sin assembly scanning. No instalar MediatR ni paquetes adicionales no requeridos.

**Criterios de aceptación**:
- [ ] Servicios, puertos y validadores de T05-T08 están registrados manualmente, sin escaneo de assemblies.
- [ ] La dependencia añadida se limita a FluentValidation; no se duplican invariantes de Domain en validadores.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3.

## Infrastructure

### [EP00-HU003-T10] [Refactorización] Añadir claves candidatas compuestas tenant
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `HU-00.1/TASK-003`; `HU-00.2/TASK-008`
**Criterios de aceptación cubiertos**: CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`

**Descripción**: Añadir claves candidatas únicas `(Id, OrganizationId)` a Users y Tasks, necesarias para FKs compuestas. Conservar PKs, columnas y reglas preexistentes.

**Criterios de aceptación**:
- [ ] Users/Tasks exponen clave candidata única referenciable `(Id, OrganizationId)` y conservan PK `Id`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionarios Identity y Workspace; spec HU-00.3.

### [EP00-HU003-T11] [Creación] Configurar persistencia de TimeEntries
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T01`, `EP00-HU003-T10`; `HU-00.2/TASK-008`
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-9, CA-12
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/TimeEntryConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER NOT NULL`; `StartTime`, `EndTime`, `CreatedAt DATETIME2 NOT NULL`; `DurationMinutes INT NOT NULL`. Añadir FK compuestas Task/User por Organization y FK a Organization; todas `DeleteBehavior.NoAction`. Crear `IDX_TimeEntries_Overlap` solo para optimizar. Materializar `DATETIME2` conforme al contrato UTC; no añadir ProjectId.

**Criterios de aceptación**:
- [ ] Tipos, nulabilidad y DbSet reflejan CA-1; `CreatedAt` y tiempos son UTC por contrato.
- [ ] FKs validan coherencia tenant y no tienen cascada; el índice no se declara enforcement concurrente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionarios Identity, Workspace y Core Tracking; spec HU-00.3.

### [EP00-HU003-T12] [Creación] Configurar persistencia de Comments
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T02`, `EP00-HU003-T10`, `EP00-HU003-T11`
**Criterios de aceptación cubiertos**: CA-6, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/CommentConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear `Id`, `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER NOT NULL`; `Content NVARCHAR(MAX) NOT NULL`; `CreatedAt DATETIME2 NOT NULL`. Añadir FKs compuestas a Task/User, FK a Organization y clave candidata `(Id, OrganizationId)` para Attachments. Todas las FK son NoAction.

**Criterios de aceptación**:
- [ ] Columnas/tipos aprobados y fecha UTC configurados; la clave candidata Comment existe.
- [ ] Las referencias garantizan Organization coherente y ninguna FK tiene cascada.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionarios Identity, Workspace y Core Tracking; spec HU-00.3; RF16.

### [EP00-HU003-T13] [Creación] Configurar Attachments con CHECK XOR y FKs reales
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T03`, `EP00-HU003-T10`, `EP00-HU003-T12`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-9, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/AttachmentConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Configurar una tabla Attachments con `Id UNIQUEIDENTIFIER` PK; `GuidName NVARCHAR(100) UNIQUE NOT NULL`; `OriginalName NVARCHAR(255) NOT NULL`; `MimeType NVARCHAR(50) NOT NULL`; `FileSize INT NOT NULL`; `OrganizationId UNIQUEIDENTIFIER NOT NULL`; `TaskId` y `CommentId UNIQUEIDENTIFIER NULL`. Añadir CHECK XOR y FK compuestas reales a Task/Comment más FK a Organization; todas NoAction.

**Criterios de aceptación**:
- [ ] CHECK exige exactamente un parent no nulo.
- [ ] FKs comprueban OrganizationId y no hay RelatedType/RelatedId, CommentAttachment, FileName ni StoragePath.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionarios Identity, Workspace y Core Tracking; spec HU-00.3; RF03; RF16.

### [EP00-HU003-T14] [Creación] Configurar persistencia de UserAbsence
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T04`, `EP00-HU003-T10`
**Criterios de aceptación cubiertos**: CA-9, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/UserAbsenceConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear `StartDate` y `EndDate` de CLR `DateOnly` a SQL Server `DATE`; mapear `Id`, `UserId`, `OrganizationId UNIQUEIDENTIFIER NOT NULL`, `CreatedAt DATETIME2 NOT NULL` y `AbsenceType TINYINT NOT NULL`. Añadir FKs compuestas User/Organization, todas NoAction. No pretender que un índice evite solapamientos de rangos.

**Criterios de aceptación**:
- [ ] `DateOnly` se persiste como `DATE`; enum 1/2 y `CreatedAt` UTC correctos, sin datos médicos.
- [ ] Coherencia tenant garantizada por FK compuesta; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionarios Identity y Core Tracking; spec HU-00.3; RF11.

### [EP00-HU003-T15] [Creación] Serializar operaciones tracking por usuario
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T11`, `EP00-HU003-T14`
**Criterios de aceptación cubiertos**: CA-4, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/SqlServerUserTrackingLock.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/UserTrackingTransactionExecutor.cs`

**Descripción**: Implementar `sp_getapplock` exclusivo con `LockOwner = Transaction` y recurso estable por UserId. Ejecutar la operación transaccional dentro de `Database.CreateExecutionStrategy().ExecuteAsync(...)` porque SQL Server ya tiene `EnableRetryOnFailure(5)`. Cada intento abre una transacción EF nueva; la llamada al procedimiento usa la misma conexión y transacción EF que las consultas, escrituras de UserAbsence/TimeEntry y `SaveChanges`. Validar el código de retorno (`>= 0` adquirido; cualquier valor negativo aborta). El lock cubre consulta y escritura de ambos flujos y se libera solo con commit/rollback. Hacer reintentable el bloque completo con IDs de operación estables y verificación de resultado ante commit ambiguo; no incluir efectos externos en el delegado reintentable. Si no existe aún harness, crearlo en T27 y verificar con SQL Server real; no dar T15 por aceptada solo con revisión de código.

**Criterios de aceptación**:
- [ ] El lock, consultas de overlap/ausencias, insert de TimeEntry/UserAbsence y `SaveChanges` usan la misma EF connection/transaction, dentro de la execution strategy.
- [ ] Código negativo de `sp_getapplock` aborta y se propaga; no se continúa sin lock.
- [ ] La prueba SQL Server de T30 demuestra que solicitudes concurrentes solapadas no admiten ambas y el conflicto se traduce a 409; la prueba es requisito de aceptación, no una propuesta pendiente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11; tooling de tests existente.

### [EP00-HU003-T16] [Creación] Implementar repositorio EF de TimeEntries
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T01`, `EP00-HU003-T11`, `EP00-HU003-T15`
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-9, CA-12
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/TimeEntryRepository.cs`

**Descripción**: Usar EF Core; ejecutar toda la unidad bajo `UserTrackingTransactionExecutor` y el lock de T15. Consultar intersección estricta `existing.StartTime < requested.EndTime && existing.EndTime > requested.StartTime` y comprobar las fechas locales tocadas (`DateOnly`) contra UserAbsence, todo para el usuario/tenant y dentro de la misma transacción que inserta. Application pasa las fechas locales calculadas con la zona configurada. No implementar Update/Delete.

**Criterios de aceptación**:
- [ ] Lock, consulta de overlap, revalidación de ausencia y SaveChanges son atómicos; conflicto se traduce a 409.
- [ ] Contrato de repositorio no expone modificación/borrado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

### [EP00-HU003-T17] [Creación] Implementar repositorio EF de UserAbsence
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T04`, `EP00-HU003-T14`, `EP00-HU003-T15`
**Criterios de aceptación cubiertos**: CA-9, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/UserAbsenceRepository.cs`

**Descripción**: Persistir/query con EF Core y fórmula inclusiva de solapamiento sobre `DateOnly`; ejecutar consulta e inserción dentro de la execution strategy/transacción de T15 y tomar el mismo lock de usuario antes de ambas.

**Criterios de aceptación**:
- [ ] Rechaza solapamientos inclusivos del mismo usuario, también cuando coinciden los extremos.
- [ ] Todo acceso pasa por el repositorio; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF11.

### [EP00-HU003-T18] [Creación] Implementar comandos EF y query Dapper de Comments
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T02`, `EP00-HU003-T07`, `EP00-HU003-T12`, `EP02-HU02.2-T09` (append EF Core del feed antes de producir eventos de comentario), `EP02-HU02.3-T05` (fábrica de conexión SQL compartida)
**Criterios de aceptación cubiertos**: CA-6, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/CommentRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/CommentQueryRepository.cs`

**Descripción**: Usar EF Core para comandos de Comment y Dapper para implementar `ICommentQueryRepository`: consulta de solo lectura del hilo con JOIN a Users que proyecta `FullName` y excluye `AvatarUrl`. Reutilizar `IDbConnectionFactory` implementada por `EP02-HU02.3-T05`; EF Core y Dapper usan la misma base SQL y `ConnectionStrings:DefaultConnection`, pero abren y administran conexiones independientes. No usar réplica ni definir una segunda cadena de lectura. El repositorio de query consume el puerto/fábrica dentro de Infrastructure; Controllers no acceden a DbContext, conexiones ni SQL. Esta tarea no crea otra fábrica ni añade de nuevo el paquete Dapper; T21 registra manualmente el repositorio de query. La configuración efectiva de la cadena se verifica sin asumir que ya existe.

**Criterios de aceptación**:
- [ ] Lectura Dapper ascendente por `CreatedAt`, filtrada por tenant y con proyección `FullName`, sin `AvatarUrl`.
- [ ] Dapper y EF Core usan la misma base SQL y `ConnectionStrings:DefaultConnection`; comprobar el uso efectivo de esa configuración sin asumir que ya existe.
- [ ] Dapper y EF Core administran conexiones independientes; no comparten una instancia física `SqlConnection`, no usan réplica ni una segunda cadena de lectura.
- [ ] Los comandos siguen con EF Core; el controller no ejecuta SQL ni crea conexiones.
- [ ] No permite cambiar autoría; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF16.

### [EP00-HU003-T19] [Creación] Implementar repositorio EF de metadatos Attachment
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T03`, `EP00-HU003-T13`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-9, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/AttachmentRepository.cs`

**Descripción**: Persistir/leer metadatos con EF Core y validar padre/tenant antes de guardar; constraints SQL son la garantía final. GuidName identifica el objeto, sin ruta persistida.

**Criterios de aceptación**:
- [ ] Consultas por Task/Comment respetan OrganizationId.
- [ ] No se añade relación/tabla/campo excluido; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Core_Tracking.md`; spec HU-00.3; RF03; RF16.

### [EP00-HU003-T20] [Configuración] Añadir volumen persistente e inspección de magic number
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T08`, `EP00-HU003-T19`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Attachments/VolumeAttachmentStorage.cs`
- Crear: `Mycroft.Server/Infrastructure/Attachments/MagicNumberFileInspector.cs`
- Crear: `Mycroft.Server/Infrastructure/Attachments/AttachmentStorageOptions.cs`
- Modificar: `docker-compose.yml`

**Descripción**: Inspeccionar firmas reales PDF/PNG/JPG y escribir cada archivo con GuidName en directorio configurado, montado como volumen persistente de API. Comprobar bytes por archivo, sin límite agregado de negocio ni StoragePath persistido. Cada petición contiene un solo archivo; varios adjuntos usan peticiones separadas. El endpoint debe aceptar el archivo máximo de 10 MiB más el framing multipart válido, conforme a los límites de transporte configurados en T24.

**Criterios de aceptación**:
- [ ] Bytes que no coinciden con PDF/PNG/JPG se rechazan aunque extensión/MIME declarado parezcan válidos.
- [ ] 10,485,760 bytes se admiten; el volumen persiste fuera del contenedor y su ruta viene de configuración/environment.
- [ ] La inspección aplica el límite por archivo sin sumar bytes de peticiones independientes ni imponer un máximo agregado de negocio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3; RF03; RF16; RNF06.

### [EP00-HU003-T21] [Configuración] Registrar Infrastructure manualmente
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T11`, `EP00-HU003-T12`, `EP00-HU003-T13`, `EP00-HU003-T14`, `EP00-HU003-T15`, `EP00-HU003-T16`, `EP00-HU003-T17`, `EP00-HU003-T18`, `EP00-HU003-T19`, `EP00-HU003-T20`
**Criterios de aceptación cubiertos**: CA-1, CA-6, CA-7, CA-10, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**: Registrar DbContext/repositories/adaptadores/options de forma explícita. La invocación desde Program.cs pertenece a la tarea API; no usar assembly scanning.

**Criterios de aceptación**:
- [ ] Cada interfaz, incluida la fábrica SQL requerida por la query Dapper, tiene registro manual explícito y no se crea un segundo DbContext.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3.

### [EP00-HU003-T22] [Migración] Generar y revisar esquema; aplicación exclusiva por CI
**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T10`, `EP00-HU003-T11`, `EP00-HU003-T12`, `EP00-HU003-T13`, `EP00-HU003-T14`; `HU-00.2/TASK-009`; `HU-00.1/TASK-004`
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-7, CA-8, CA-9, CA-10, CA-11, CA-12, CA-13
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCoreTrackingSchema.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCoreTrackingSchema.Designer.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/Scripts/<timestamp>_AddCoreTrackingSchema.sql`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**: Generar la migración con el único DbContext y revisar Up/Down, snapshot y script SQL. Down revierte exclusivamente Core Tracking. El script es artefacto de revisión/pipeline; CI aplica automáticamente las migraciones a Azure SQL. T36 documenta la aplicación manual explícita en SQL Server local.

**Criterios de aceptación**:
- [x] Migración/snapshot reflejan las cuatro tablas, candidate keys, FK/constraints tenant e índices; todas las FK son NoAction.
- [x] TimeEntries referencia Task sin ProjectId; no existen RelatedType/RelatedId, CommentAttachment ni StoragePath.
- [x] Esta tarea genera/revisa la migración sin aplicarla. CI la aplica automáticamente a Azure SQL; T36 permite al desarrollador aplicarla manualmente a SQL Server local. No se agrega `Database.Migrate()` al inicio de la API ni ejecución al levantar Compose; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; los cuatro `.github/context/database/DB_Module_*.md`; `.github/copilot-instructions.md`; spec HU-00.3; `HU-00.2/TASK-009` y migraciones actuales.

## Mycroft.Server/API

### [EP00-HU003-T23] [Creación] Exponer API de imputaciones y ausencias
**Capa**: Mycroft.Server/API
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T05`, `EP00-HU003-T06`, `EP00-HU003-T09`, `EP00-HU003-T16`, `EP00-HU003-T17`, `EP00-HU003-T21`, `EP00-HU003-T27`; `HU-00.5/EP00-HU005-T14`, `HU-00.5/EP00-HU005-T15`
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-10, CA-12
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/TimeEntriesController.cs`
- Crear: `Mycroft.Server/Controllers/UserAbsencesController.cs`
- Modificar: `Mycroft.Server/Program.cs`

**Descripción**: Exponer altas/consultas por servicios Application; obtener el actor únicamente del principal validado mediante el adaptador `HU-00.5/EP00-HU005-T15` y el contrato `ICurrentUser` de `HU-00.5/EP00-HU005-T14`, nunca de `UserId` en el body; mapear validación, incluidas horas locales inexistentes o ambiguas por DST, a 400 y solapamiento a 409. Resolver y entregar a Application el `TimeZoneInfo` construido desde `TimeZoneId` de configuración/environment; no usar la zona del host ni incluir un ID hardcodeado. Exponer el contexto temporal de solo lectura definido por Application con `TimeZoneId` configurado y `serverNowUtc` actual para que la UI calcule límites horarios usando la fuente de tiempo del servidor. No ofrecer edición/borrado de TimeEntry. Registrar capas nuevas sin auto-migración y respetar convención API existente.

**Criterios de aceptación**:
- [ ] Actor y zona horaria no se controlan desde el payload; la zona se resuelve desde configuración del entorno y respuestas presentan la hora local configurada.
- [ ] El contexto temporal expone `TimeZoneId` y `serverNowUtc` desde configuración/reloj del servidor para uso de la UI; no acepta esos valores desde el cliente.
- [ ] Wall-times válidos se convierten a UTC con el `TimeZoneInfo` configurado explícitamente; valores inexistentes y ambiguos por DST responden 400. Las pruebas de bordes de conversión y respuesta HTTP pasan.
- [ ] Las pruebas API verifican 400 para wall-times inexistentes/ambiguos y conversión correcta de valores válidos a ambos lados de la transición.
- [ ] No hay endpoint de actualización/borrado de TimeEntry; conflictos reales responden 409.
- [ ] Los endpoints incluyen metadata OpenAPI de respuestas/contratos y documentación XML útil donde aporte contexto, usando el soporte ASP.NET OpenAPI existente y sin añadir paquetes Swagger.
- [ ] Las validaciones de Application se traducen a 400; no se duplican reglas de Domain en Controllers.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3; RF11.

### [EP00-HU003-T24] [Creación] Exponer API de Comments y Attachments
**Capa**: Mycroft.Server/API
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T07`, `EP00-HU003-T08`, `EP00-HU003-T18`, `EP00-HU003-T19`, `EP00-HU003-T20`, `EP00-HU003-T21`, `EP00-HU003-T23`; `HU-00.5/EP00-HU005-T14`, `HU-00.5/EP00-HU005-T15`
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/CommentsController.cs`
- Crear: `Mycroft.Server/Controllers/AttachmentsController.cs`

**Descripción**: Exponer creación/listado cronológico y edición/borrado de Comments, más carga/lectura de adjuntos para Task o Comment. Obtener actor del principal validado mediante el adaptador `HU-00.5/EP00-HU005-T15` y el contrato `ICurrentUser` de `HU-00.5/EP00-HU005-T14`, nunca de `UserId` del cliente; falta de propiedad da 403 y archivo inválido 400. El borrado delega a Application y solo responde éxito después de eliminar explícitamente bytes, metadatos Attachment y Comment; fallo físico/SQL responde fallo y permite reintento idempotente, con FK `NO ACTION` y sin cascade. Cada petición multipart acepta exactamente un archivo; varios adjuntos se cargan en peticiones separadas. Configurar `FormOptions.MultipartBodyLengthLimit` y `KestrelServerLimits.MaxRequestBodySize`/`RequestSizeLimit` para admitir un archivo de 10 MiB más su framing multipart válido. El límite finito de transporte es por petición y no constituye un límite agregado de negocio. Controllers dependen solo de Application; el listado consume `FullName`, sin `AvatarUrl`.

**Criterios de aceptación**:
- [ ] No autor recibe 403; autoría no cambia.
- [ ] Se valida MIME real y límite inclusivo de 10 MiB por archivo; cada request lleva exactamente un archivo y varios adjuntos requieren requests separados, sin límite agregado de negocio.
- [ ] Los límites HTTP admiten una petición multipart con exactamente 10 MiB de contenido de archivo más framing válido; una prueba de borde confirma que 10 MiB se acepta y 10 MiB + 1 byte se rechaza.
- [ ] Borrado Comment ejecuta limpieza física explícita, luego Attachment rows y Comment bajo `NoAction`; solo informa éxito total, y los fallos físicos/SQL se informan como fallo y son reintentables/idempotentes.
- [ ] Ningún contrato de request incluye `UserId` como actor.
- [ ] Los endpoints incluyen metadata OpenAPI de respuestas/contratos y documentación XML útil donde aporte contexto, usando el soporte ASP.NET OpenAPI existente y sin añadir paquetes Swagger.
- [ ] Las validaciones de Application se traducen a 400; no se duplican reglas de Domain en Controllers.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3; RF03; RF16; RNF06.

## Frontend

### [EP00-HU003-T25] [Creación] Añadir UI de imputaciones y ausencias
**Capa**: Frontend
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T23`
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/time-tracking/services/timeTrackingApi.ts`
- Crear: `mycroft.client/src/features/time-tracking/types/timeEntry.ts`
- Crear: `mycroft.client/src/features/time-tracking/hooks/useTimeTracking.ts`
- Crear: `mycroft.client/src/features/time-tracking/components/TimeEntryForm.tsx`
- Crear: `mycroft.client/src/features/time-tracking/components/TimeEntryList.tsx`
- Crear: `mycroft.client/src/features/time-tracking/components/UserAbsenceForm.tsx`
- Crear: `mycroft.client/src/features/time-tracking/pages/TimeTrackingPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**: UI de imputaciones/ausencias con loading/error/empty/success. Consumir el contexto temporal de T23 (`TimeZoneId` y `serverNowUtc`) para calcular la hora local configurada y desactivar fechas futuras; no confiar en el reloj ni zona del navegador. Enviar wall-times para interpretación del servidor; el backend es autoridad y responde 400 ante valores locales inexistentes o ambiguos por DST.

**Criterios de aceptación**:
- [ ] Consume `TimeZoneId`/`serverNowUtc` de T23 para desactivar fechas futuras según la hora local del servidor; presenta duración de API y errores de rango/futuro/ausencia/409.
- [ ] Presenta como error de validación 400 las horas locales inexistentes o ambiguas por DST, sin reinterpretarlas usando la zona del navegador.
- [ ] Permite registrar Vacation/SickLeave inclusivas y refleja rechazo de día cubierto.
- [ ] Las funciones exportadas incluyen JSDoc solo cuando explican reglas o efectos no evidentes; no se documentan mecánicamente funciones triviales.
- [ ] Sin dependencias nuevas de producción; `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` si existen (no encontrados); spec HU-00.3; RF11; `mycroft.client/package.json`.

### [EP00-HU003-T26] [Creación] Añadir UI de colaboración y adjuntos
**Capa**: Frontend
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T24`
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/collaboration/services/collaborationApi.ts`
- Crear: `mycroft.client/src/features/collaboration/types/collaboration.ts`
- Crear: `mycroft.client/src/features/collaboration/hooks/useComments.ts`
- Crear: `mycroft.client/src/features/collaboration/components/CommentThread.tsx`
- Crear: `mycroft.client/src/features/collaboration/components/AttachmentUploader.tsx`
- Crear: `mycroft.client/src/features/collaboration/components/AttachmentViewer.tsx`
- Crear: `mycroft.client/src/features/collaboration/pages/TaskCollaborationPanel.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**: Mostrar hilo cronológico con `FullName` y sin `AvatarUrl`, y controles edit/delete solo al autor; manejar 403. Permitir adjuntar a Task o Comment, validando formato y tamaño individualmente. Enviar cada archivo en una petición independiente; varios adjuntos generan peticiones separadas, sin límite agregado de negocio. Representar estados de carga/error/éxito por archivo y previsualizar/descargar archivos admitidos. El cliente no envía `UserId` como actor.

**Criterios de aceptación**:
- [ ] Orden antiguo→reciente, muestra `FullName` sin `AvatarUrl`; no autores no ven controles y los 403 no se muestran como éxito.
- [ ] PDF/PNG/JPG de hasta 10,485,760 bytes inclusive pasan; tamaño/formato no permitido se rechaza antes de subir. Cada archivo usa una petición independiente, también cuando se seleccionan varios; no hay límite agregado de negocio. El visor presenta los archivos admitidos en Lightbox; MIME del servidor sigue siendo autoridad.
- [ ] Las funciones exportadas incluyen JSDoc solo cuando explican reglas o efectos no evidentes; no se documentan mecánicamente funciones triviales.
- [ ] Sin dependencias nuevas de producción; `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` si existen (no encontrados); spec HU-00.3; RF03; RF16; RNF06; `mycroft.client/package.json`.

## Pruebas

### [EP00-HU003-T27] [Configuración] Crear proyecto xUnit y ejecución SQL Server en CI
**Capa**: Pruebas / infraestructura de test
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T22`
**Criterios de aceptación cubiertos**: Habilita pruebas reproducibles para CA-4, CA-5, CA-6, CA-7, CA-8, CA-9 y CA-10; no satisface por sí sola ningún criterio funcional.
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server.Tests/Mycroft.Server.Tests.csproj`
- Crear: `Mycroft.Server.Tests/Infrastructure/SqlServerTestDatabase.cs`
- Crear: `.github/workflows/tests.yml`
- Modificar: `Mycroft.slnx`

**Descripción**: Añadir proyecto xUnit para `net10.0`, referencia a `Mycroft.Server` y dependencias mínimas del test runner. Configurar fixture que requiere connection string dedicada y un workflow de tests con servicio SQL Server 2022 aislado. En CI, inicializar solo la base efímera de tests con la migración de la HU y ejecutar `dotnet test`; no usar la conexión de despliegue ni ejecutar migraciones desde desarrollo/local. T33 amplía este workflow con las pruebas UI; Compose ya contiene SQL Server para desarrollo, pero el workflow actual solo despliega y aplica migraciones.

**Criterios de aceptación**:
- [ ] La solución incluye el proyecto xUnit y compila.
- [ ] El workflow ejecuta build y tests contra SQL Server 2022 desechable, con health check y connection string separada de producción.
- [ ] La base de integración se prepara exclusivamente en CI; el fixture no aplica migraciones a bases locales ni de producción.
- [ ] `dotnet build Mycroft.slnx` y `dotnet test Mycroft.Server.Tests/Mycroft.Server.Tests.csproj` pasan en CI.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.3; `Mycroft.Server/Mycroft.Server.csproj`; `docker-compose.yml`; `.github/workflows/deploy-aca.yml`.

### [EP00-HU003-T28] [Creación] Probar reglas de Domain de Core Tracking
**Capa**: Pruebas / Domain
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T01`, `EP00-HU003-T02`, `EP00-HU003-T03`, `EP00-HU003-T04`, `EP00-HU003-T27`
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-6, CA-7, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server.Tests/Domain/CoreTracking/TimeEntryTests.cs`
- Crear: `Mycroft.Server.Tests/Domain/CoreTracking/CommentTests.cs`
- Crear: `Mycroft.Server.Tests/Domain/CoreTracking/AttachmentTests.cs`
- Crear: `Mycroft.Server.Tests/Domain/CoreTracking/UserAbsenceTests.cs`

**Descripción**: Cubrir validación de rango/futuro/duración truncada e inmutabilidad de TimeEntry; autoría inmutable y autorización del autor en Comment; exactamente un padre en Attachment; y fechas completas `DateOnly`, extremos inclusivos y rango válido de UserAbsence. Las pruebas de inmutabilidad verifican que el API público no permite modificar/eliminar TimeEntry.

**Criterios de aceptación**:
- [ ] Las pruebas cubren entradas válidas y límites/rechazos definidos por el dominio.
- [ ] `StartDate`/`EndDate` se manejan como `DateOnly`; no se convierten a instantes.
- [ ] Las pruebas del proyecto pasan en CI; CA-5 no se considera cumplido sin este resultado reproducible.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionario Core Tracking; spec HU-00.3; RF11; RF16.

### [EP00-HU003-T29] [Creación] Verificar integridad tenant y NO ACTION en SQL Server
**Capa**: Pruebas / Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T10`, `EP00-HU003-T11`, `EP00-HU003-T12`, `EP00-HU003-T13`, `EP00-HU003-T14`, `EP00-HU003-T22`, `EP00-HU003-T27`
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server.Tests/Infrastructure/CoreTrackingConstraintsSqlServerTests.cs`

**Descripción**: Ejecutar contra SQL Server con esquema aplicado en CI y comprobar CHECK XOR, rechazo de padre inexistente y de tenant cruzado en Task/Comment/User, FK `NO ACTION` que bloquean la eliminación de padres referenciados y consistencia de OrganizationId para las cuatro tablas. Los tests usan datos aislados y no sustituyen las constraints por mocks.

**Criterios de aceptación**:
- [ ] SQL Server rechaza cada FK/tenant inconsistente y la asociación con cero o dos padres.
- [ ] El borrado de cada padre referenciado falla por `NO ACTION`; no hay cascada.
- [ ] `dotnet test` ejecuta los casos sobre el servicio SQL Server del workflow T27.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; los diccionarios Identity, Workspace y Core Tracking; spec HU-00.3.

### [EP00-HU003-T30] [Creación] Verificar concurrencia de imputaciones y ausencias
**Capa**: Pruebas / Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T15`, `EP00-HU003-T16`, `EP00-HU003-T17`, `EP00-HU003-T27`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-4, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server.Tests/Infrastructure/UserTrackingConcurrencySqlServerTests.cs`

**Descripción**: Con dos contextos/conexiones SQL Server independientes y arranque coordinado, competir por imputaciones solapadas del mismo usuario y por ausencias inclusivamente solapadas. Verificar que gana como máximo una escritura en cada caso; además comprobar que una imputación que cruza medianoche y toca un `DateOnly` ausente se rechaza. La prueba recorre el repositorio/servicio de tracking, no simula JWT/Claims ni depende de un proveedor de autenticación inexistente.

**Criterios de aceptación**:
- [ ] Para dos imputaciones concurrentes solapadas, exactamente una se persiste; el caso perdedor se expone como conflicto 409 por la capa Application/API cuando la HU de autenticación esté integrada.
- [ ] Para dos ausencias concurrentes solapadas, exactamente una se persiste y la otra se rechaza.
- [ ] Una imputación que toca cualquier día local de ausencia, incluido cruce de medianoche, se rechaza.
- [ ] La ejecución SQL Server es repetible en CI y CA-4 no se declara cumplido antes de que pase.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionario Core Tracking; spec HU-00.3; RF11.

### [EP00-HU003-T31] [Creación] Probar reintentos del borrado de Comment con adjuntos
**Capa**: Pruebas / integración
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T07`, `EP00-HU003-T12`, `EP00-HU003-T13`, `EP00-HU003-T19`, `EP00-HU003-T20`, `EP00-HU003-T27`; `HU-00.5/EP00-HU005-T14`
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server.Tests/Infrastructure/CommentAttachmentCleanupSqlServerTests.cs`

**Descripción**: Con SQL Server real y storage de test con fallos inyectables, verificar que un fallo al borrar bytes o al confirmar SQL nunca se presenta como éxito; no se eliminan filas Attachment/Comment si falla la fase física; la transacción revierte conjuntamente las filas; objetos ya ausentes se consideran eliminados para que el reintento idempotente complete metadatos y Comment. El test verifica respuesta fallida en la primera operación y éxito solo tras completar el reintento, sin cascade SQL.

**Criterios de aceptación**:
- [ ] Fallo físico deja Comment y metadatos SQL intactos y retorna resultado fallido.
- [ ] Fallo SQL después de limpiar bytes revierte filas; repetir no falla por archivos ausentes y termina eliminando Attachments y Comment.
- [ ] No se informa éxito hasta que todos los bytes y filas Attachment y Comment se han eliminado.
- [ ] Los casos se ejecutan en CI contra SQL Server; el storage falso se limita a inyectar fallos físicos.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; diccionario Core Tracking; spec HU-00.3; RF16; RNF06.

## Documentación

### [EP00-HU003-T32] [Documentación] Alinear diccionario de Core Tracking a DateOnly
**Capa**: Documentación
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T04`, `EP00-HU003-T14`
**Criterios de aceptación cubiertos**: Ninguno adicional; mantiene trazabilidad del contrato aprobado de CA-10.
**Estimación**: 1 hora

**Archivos**:
- Modificar: `.github/context/database/DB_Module_Core_Tracking.md`

**Descripción**: El diccionario ya documenta correctamente SQL `DATE`; completar la brecha documental añadiendo que las propiedades CLR `StartDate`/`EndDate` se representan como `DateOnly`, coherente con T04, T14 y la spec. No cambiar el tipo SQL ni las reglas de negocio.

**Criterios de aceptación**:
- [ ] El diccionario conserva SQL `DATE` y documenta explícitamente CLR `DateOnly`, coincidiendo con spec, T04 y T14.
- [ ] No se editan otros diccionarios ni la spec en esta tarea.

**Contexto a leer**: `.github/context/database/DB_Module_Core_Tracking.md`; `.github/context/coding-standards.md`; spec HU-00.3.

## Pruebas de UI

### [EP00-HU003-T33] [Configuración] Configurar pruebas UI con Vitest
**Capa**: Frontend / infraestructura de test
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T27`
**Criterios de aceptación cubiertos**: Habilita pruebas automatizadas de UI para CA-2, CA-6, CA-7, CA-10 y CA-11; no satisface por sí sola ningún criterio funcional.
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/package.json`
- Modificar: `mycroft.client/package-lock.json`
- Modificar: `mycroft.client/vite.config.ts`
- Modificar: `.github/workflows/tests.yml`
- Crear: `mycroft.client/src/test/setup.ts`

**Descripción**: El proyecto JavaScript ya declara `Vitest` en `mycroft.client.esproj`, y las instrucciones locales de testing establecen Vitest + React Testing Library; hoy faltan sus dependencias, configuración y script. Instalar solo el runner y utilidades mínimas necesarias (Vitest, jsdom, React Testing Library, user-event y jest-dom si se usa), configurar el entorno de componentes, agregar `npm run test` y extender el workflow T27 para instalar dependencias con lockfile y ejecutar el script. No añadir herramientas E2E ni dependencias de producción.

**Criterios de aceptación**:
- [ ] `vite.config.ts` configura Vitest con entorno DOM y carga el setup de pruebas; `package.json` y lockfile declaran únicamente dependencias de test necesarias y un script `test`.
- [ ] El workflow T27 ejecuta `npm ci --prefix mycroft.client` y `npm run test --prefix mycroft.client`, además de las validaciones backend ya asignadas.
- [ ] La configuración permite tests React Testing Library sin llamadas a APIs reales.
- [ ] Las tareas T34 y T35 pueden ejecutarse mediante el script `test`.

**Contexto a leer**: `.github/context/coding-standards.md`; `.github/agents/unit-tester.md`; `.github/process/spec-to-tasks.md`; `mycroft.client/package.json`; `mycroft.client/mycroft.client.esproj`; `.github/workflows/tests.yml`.

### [EP00-HU003-T34] [Creación] Probar estados UI de imputaciones y ausencias
**Capa**: Frontend / pruebas
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T25`, `EP00-HU003-T33`
**Criterios de aceptación cubiertos**: CA-2, CA-10
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/time-tracking/pages/TimeTrackingPage.test.tsx`

**Descripción**: Probar la pantalla con React Testing Library y respuestas de servicio controladas en el test. Cubrir loading/error/success; wall-times que el backend rechaza con 400 por DST inexistente o ambiguo; wall-times válidos junto a ambos lados de una transición que el cliente transmite sin reinterpretar la zona del navegador; y registro de ausencias Vacation/SickLeave enviando las fechas inclusivas sin alterarlas. Con un contexto temporal simulado (`TimeZoneId`, `serverNowUtc`), verificar que el límite de fechas futuras corresponde a la zona/reloj del servidor incluso si difiere del navegador. Verificar que el rechazo del servicio para una imputación que toca una fecha ausente, incluso al cruzar medianoche, se presenta como error; no fijar un código HTTP no especificado. Estas pruebas no sustituyen la conversión de Application/API ni las reglas backend de ausencias.

**Criterios de aceptación**:
- [ ] Los dos errores 400 de DST se presentan como error de validación y no se convierten localmente a otra hora.
- [ ] Wall-times válidos próximos a la transición llegan al servicio sin alteración de zona por el cliente.
- [ ] Con `TimeZoneId` y `serverNowUtc` del contexto API, las fechas futuras se desactivan según la hora local del servidor, aunque reloj/zona del navegador difieran.
- [ ] El registro de ausencias envía `StartDate` y `EndDate` como fechas completas inclusivas; el rechazo del servicio al imputar un intervalo que toca una fecha ausente, incluido cruce de medianoche, se presenta como error sin asumir un código HTTP.
- [ ] Los estados loading/error/success se verifican mediante interacciones y aserciones accesibles.
- [ ] `npm run test --prefix mycroft.client` ejecuta la suite en CI una vez completada T33.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-00.3; RF11; `mycroft.client/src/features/time-tracking/`.

### [EP00-HU003-T35] [Creación] Probar carga y estados UI de colaboración
**Capa**: Frontend / pruebas
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T26`, `EP00-HU003-T33`
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-11
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/collaboration/components/AttachmentUploader.test.tsx`
- Crear: `mycroft.client/src/features/collaboration/components/CommentThread.test.tsx`

**Descripción**: Probar validación cliente, publicación y visualización por archivo con APIs simuladas en el límite del servicio. Cubrir selección de varios archivos enviando un request independiente por cada uno, 10,485,760 bytes inclusivos, rechazo de 10,485,761 bytes y formato no permitido; cubrir estados loading/error/success independientes por archivo, 403 de edición/borrado y presentación cronológica con `FullName` sin `AvatarUrl`. La validación MIME del servidor permanece cubierta por pruebas backend.

**Criterios de aceptación**:
- [ ] Varios archivos válidos producen requests independientes y no se rechazan por la suma de tamaños.
- [ ] El tamaño exacto 10,485,760 bytes se admite; 10,485,761 bytes y formatos no permitidos se rechazan antes del request.
- [ ] Un fallo de un archivo no marca los demás como exitosos; loading/error/success se comprueban por archivo.
- [ ] El hilo mantiene el orden cronológico, muestra `FullName` y trata 403 como error, nunca como éxito.
- [ ] `npm run test --prefix mycroft.client` ejecuta la suite en CI una vez completada T33.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-00.3; RF03; RF16; RNF06; `mycroft.client/src/features/collaboration/`.

### [EP00-HU003-T36] [Documentación] Preparar el flujo manual de migraciones en SQL local
**Capa**: Infrastructure / Developer Experience
**Tipo Azure DevOps**: Task
**Dependencias**: `EP00-HU003-T22`
**Criterios de aceptación cubiertos**: CA-13
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/non-functional-requirement/RNF04_Docker.md`

**Descripción**: Documentar cómo levantar únicamente SQL Server mediante Compose y cómo el desarrollador puede crear/aplicar manualmente el esquema acumulado de EF Core en el contenedor local cuando lo necesite. No añadir automatización a Compose, al arranque de la API ni a scripts ejecutados automáticamente. Mantener sin cambios el workflow que aplica migraciones a Azure SQL.

**Criterios de aceptación**:
- [ ] La guía usa el servicio Compose `sqlserver`, conserva la persistencia existente y conecta desde el host a `localhost,1433`.
- [ ] La aplicación local se realiza solo por un comando explícito del desarrollador dirigido a la base local; la guía no usa la connection string de Azure ni expone credenciales.
- [ ] El proceso no aplica migraciones al iniciar la API ni al levantar Compose; GitHub Actions sigue aplicándolas automáticamente a Azure SQL.

**Contexto a leer**: `.github/context/architecture.md`; `.github/copilot-instructions.md`; `docker-compose.yml`; `Mycroft.Server/Infrastructure/Persistence/MycroftDbContextFactory.cs`; workflow `.github/workflows/deploy-aca.yml`.

## Puntos abiertos

- **Migración local manual**: T36 debe documentar el arranque exclusivo del servicio SQL Server local y la aplicación manual de las migraciones contra `localhost`; no se automatiza desde Compose ni desde la API. GitHub Actions conserva la aplicación automática a Azure SQL.
- **Riesgo residual aceptado por PO: reconciliación de archivos huérfanos (T08/T20)**. La HU mantiene compensación inmediata tras fallos y registra los fallos de compensación; nunca responde éxito si la carga no completó. No se añade un barrido ni mecanismo durable de reconciliación a este alcance. Un objeto puede quedar huérfano si falla también la limpieza compensatoria; su detección y recuperación quedan fuera de HU-00.3 y requieren planificación independiente, sin borrar objetos mientras puedan pertenecer a cargas activas.
- **Dependencia externa: autenticación**. El contrato confiable de usuario actual y su adaptador al principal JWT validado se planifican en `HU-00.5/EP00-HU005-T14` y `HU-00.5/EP00-HU005-T15`; la integración de endpoints que obtienen actor autenticado (T05–T08, T23–T24) depende de esos entregables. HU-00.1 aporta persistencia de Identity, no autenticación. No se simulan JWT/Claims como sustituto ni se acepta `UserId` del payload.
- **Dapper en el estado actual**: `Mycroft.Server.csproj` no incluye Dapper y no existe connection factory. La decisión arquitectónica para el listado puro de Comments es Dapper con JOIN a Users y solo `FullName`; T18 crea paquete/fábrica y T21 registra la dependencia. Mantener toda consulta SQL tras interfaces de repositorio/servicio, nunca en Controllers; no añadir `AvatarUrl`.
- **Pruebas aún no verificadas**: no hay actualmente proyecto xUnit, workflow de pruebas ni runner UI instalado. T27 crea el workflow SQL Server y T33 añade Vitest/UI; el `.esproj` ya declara Vitest y las guías locales prescriben React Testing Library. CA-4/CA-5 y las pruebas de T28-T35 no se consideran satisfechas hasta que sus suites pasen reproduciblemente en CI.
- **Validación y documentación**: T05-T09 asignan validadores FluentValidation para campos requeridos y su registro manual, conservando las invariantes de Domain; T23-T24 asignan metadata OpenAPI/XML con soporte ya presente, sin paquete Swagger adicional; T25-T26 limitan JSDoc a funciones exportadas con reglas/efectos no obvios. Estos criterios siguen pendientes de implementación.
- **Migraciones**: esta HU genera y revisa migración, snapshot y script. CI las aplica automáticamente a Azure SQL; el desarrollador puede aplicarlas manualmente a SQL Server local siguiendo T36. No se auto-aplican al iniciar la API ni al levantar Compose; Copilot no ejecuta ni aplica migraciones.