# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_Core_Tracking.md`, `DB_Module_Identity.md`, `DB_Module_Workspace.md` y `DB_Module_CrossCutting.md`; `.github/docs/Index_Mycroft.md`; requisitos `.github/docs/functional-requirement/RF03_Task_Engine.md`, `RF06_Audit_Logs.md`, `RF07_Sync_Azure_Dev_Ops.md`, `RF11_Time_Tracking.md` y `RF16_Collaboration_Thread.md`; `.github/docs/non-functional-requirement/RNF06_File_Management.md`; decisiones explícitas del PO del 2026-10-12.
- **Fecha**: 2026-10-12
- **Estado**: Validada por PO

---

## HU-00.3 — Core Tracking y colaboración en tareas

### Descripción

> Como usuario de Mycroft, quiero registrar imputaciones y ausencias, colaborar mediante comentarios y adjuntar evidencias a tareas o comentarios, para mantener un historial de trabajo coherente, protegido por tenant y sujeto a las reglas de negocio aprobadas.

### Precondiciones

- [ ] Existen el usuario, la organización y la tarea asociada, y pertenecen al mismo tenant. La identidad autenticada y el contrato confiable de usuario actual dependen de `HU-00.5/EP00-HU005-T14` y `HU-00.5/EP00-HU005-T15`; esta HU nunca confía en un `UserId` recibido en el payload.
- [ ] La zona horaria local usada para entrada y presentación de horas está configurada para el entorno del servidor; su `TimeZoneId` no se hardcodea.
- [ ] La zona horaria local del servidor está configurada en el entorno de despliegue; esta HU no fija ni hardcodea su identificador.

### Flujo Principal

1. El usuario registra una imputación indicando inicio y fin en la hora local de la zona configurada del servidor.
2. El sistema convierte los instantes a UTC, valida rango, futuro, ausencia y solapamiento del mismo usuario, calcula minutos completos transcurridos y persiste la imputación inmutable con sus relaciones de tenant.
3. El usuario publica comentarios en una tarea; el sistema conserva autoría y fecha UTC y presenta el hilo en orden cronológico. Solo el autor puede editar o eliminar su comentario. La proyección del hilo incluye `FullName`; `AvatarUrl` queda fuera del alcance.
4. El usuario adjunta archivos a una tarea o a un comentario; el sistema valida formato y tamaño por archivo, guarda el archivo en el volumen persistente configurado y registra sus metadatos con exactamente un padre.
5. El usuario registra una ausencia de días completos, indicando tipo y rango inclusivo; el sistema rechaza rangos que se solapen con otra ausencia del mismo usuario e impide imputaciones cuyo intervalo toque cualquier fecha local cubierta. `StartDate` y `EndDate` usan SQL `DATE` y CLR `DateOnly`.
6. Se genera y revisa la migración de esta HU. GitHub Actions la aplica automáticamente a Azure SQL; el desarrollador puede aplicarla manualmente a su SQL Server local cuando lo necesite.

### Flujos Alternativos

**FA-1: Adjunto asociado a tarea o comentario**
1. Para una tarea, `Attachments.TaskId` contiene el padre y `CommentId` es nulo; para un comentario, `CommentId` contiene el padre y `TaskId` es nulo.
2. El padre debe existir y pertenecer a la misma organización del adjunto; las FK y constraints aprobadas impiden referencias huérfanas o entre tenants.

**FA-2: Registro de ausencia**
1. El usuario registra `Vacation` o `SickLeave` para un rango de fechas completas, con ambos extremos incluidos.
2. El sistema no almacena detalles médicos, rechaza el rango si se solapa con otra ausencia del usuario y bloquea imputaciones que toquen cualquier fecha local incluida en el rango.

### Flujos de Error

**FE-1: Rango inválido o futuro**
1. `EndTime` es menor o igual que `StartTime`, o cualquiera de los instantes de la imputación está después del instante actual.
2. El sistema rechaza la imputación; la comparación de futuro se realiza entre instantes UTC.

**FE-2: Solapamiento de imputaciones**
1. Una nueva imputación se solapa con otra del mismo usuario, incluso si ambas solicitudes concurrentes intentan crear el conflicto.
2. El sistema rechaza la nueva imputación con `409 Conflict`; las tareas deben definir y verificar un enforcement seguro frente a concurrencia, sin presuponer aquí su mecanismo técnico.

**FE-3: Día cubierto por ausencia**
1. Cualquier fecha local tocada por el intervalo de imputación pertenece al rango inclusivo de una ausencia del usuario, incluso si el intervalo cruza medianoche.
2. El sistema rechaza la imputación.

**FE-4: Padre, tenant o autor no válido**
1. Una relación apunta a un padre inexistente o de otra organización, o un usuario que no es autor intenta editar o eliminar un comentario.
2. El sistema rechaza la operación; la base de datos impide las relaciones inválidas y la autorización de comentarios se verifica en la lógica de dominio.

**FE-5: Adjunto inválido**
1. El archivo no es PDF, PNG o JPG, su MIME real no corresponde al formato permitido, o supera el máximo inclusivo de 10,485,760 bytes (10 MiB) por archivo.
2. El sistema rechaza la carga. El límite no se calcula como suma de los archivos de una petición.

**FE-6: Ausencias solapadas**
1. El rango de ausencia inclusivo se solapa con otra ausencia del mismo usuario.
2. El sistema rechaza el nuevo registro.

**FE-7: Fallo al eliminar un comentario con adjuntos**
1. Falla la eliminación de los bytes de uno o más adjuntos, de sus metadatos o del comentario.
2. La operación se informa como fallida y nunca como exitosa. Las tareas técnicas deben definir el manejo de fallos y reintentos para converger a un estado consistente, sin establecer aquí una estrategia de coordinación entre SQL y el volumen.

### Criterios de Aceptación

- [ ] CA-1: `TimeEntries` contiene `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId` y `OrganizationId UNIQUEIDENTIFIER` requeridos; `StartTime`, `EndTime`, `CreatedAt DATETIME2` requeridos; y `DurationMinutes INT` requerido. `CreatedAt` se establece en UTC.
- [ ] CA-2: La entrada y presentación de `StartTime`/`EndTime` usan la hora local de la zona configurada del servidor; se persisten como instantes UTC. El `TimeZoneId` se configura por entorno, no se hardcodea. Las horas locales ambiguas o inexistentes por DST se rechazan con `400 Bad Request`. Una imputación solo se acepta si `EndTime > StartTime` y ambos instantes no son futuros al compararlos en UTC.
- [ ] CA-3: `DurationMinutes` es la cantidad de minutos completos transcurridos entre los instantes UTC; se truncan las fracciones, equivalente a `floor(elapsed minutes)`. El valor se calcula a partir del rango validado.
- [ ] CA-4: No existen dos `TimeEntries` solapados para el mismo usuario. Ante dos solicitudes concurrentes con intervalos solapados, no se admiten ambas. La descomposición debe definir cómo implementar y verificar esta semántica sin cambiarla; esta spec no prescribe un mecanismo técnico. Un conflicto se rechaza como `409 Conflict`.
- [ ] CA-5: `TimeEntries` es inmutable después de su creación: no se permite actualizar ni eliminar una imputación. La descomposición debe incluir la implementación y pruebas de esta regla.
- [ ] CA-6: `Comments` contiene `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId` y `OrganizationId UNIQUEIDENTIFIER` requeridos; `Content NVARCHAR(MAX)` y `CreatedAt DATETIME2` requeridos; `CreatedAt` usa UTC. Los comentarios se muestran cronológicamente; la proyección del hilo requiere `FullName` de Identity y no incluye `AvatarUrl`. Solo el autor puede editar o eliminar el comentario, y la autoría no puede cambiarse. Un intento de edición o eliminación por otro usuario responde `403 Forbidden`. Al eliminar un comentario con adjuntos, la aplicación elimina explícitamente los bytes y metadatos de todos sus adjuntos y después el comentario; las FK usan `NO ACTION`, sin cascade SQL. La operación solo se presenta como exitosa cuando se completaron todos esos pasos; cualquier fallo se presenta como fallo, y las tareas deben definir manejo de fallos y reintentos para no dejar bytes y metadatos inconsistentes. Esta semántica no prescribe cómo coordinar SQL y el volumen.
- [ ] CA-7: Existe una única tabla `Attachments` para Task y Comment, con `Id UNIQUEIDENTIFIER` PK; `GuidName NVARCHAR(100)` único y requerido; `OriginalName NVARCHAR(255)`, `MimeType NVARCHAR(50)`, `FileSize INT` y `OrganizationId UNIQUEIDENTIFIER` requeridos; `TaskId` y `CommentId` son nullable. No existen `RelatedType`, `RelatedId`, tabla `CommentAttachment`, `FileName` ni `StoragePath` persistido. `GuidName` identifica el archivo dentro del volumen persistente configurado.
- [ ] CA-8: `Attachments` tiene un CHECK que exige exactamente uno de `TaskId` y `CommentId` no nulo, FK reales al padre correspondiente y FK a `Organizations`. El padre debe existir y compartir `OrganizationId` con el adjunto.
- [ ] CA-9: `TimeEntries`, `Comments`, `Attachments` y `UserAbsence` tienen FK a `Organizations` y constraints compuestas que garantizan que sus referencias a Task, User y/o Comment pertenezcan a la misma organización indicada en la fila. Todas las FK de las tablas de esta HU usan `ON DELETE NO ACTION`; no hay borrado en cascada.
- [ ] CA-10: Existe `UserAbsence` con `Id`, `UserId`, `OrganizationId`, `StartDate`, `EndDate`, `AbsenceType` y `CreatedAt`; tiene FK reales a User y Organization y constraints compuestas de tenant. `StartDate` y `EndDate` representan días completos con extremos inclusivos y se mapean a SQL `DATE` y CLR `DateOnly`; `AbsenceType` codifica `Vacation = 1` y `SickLeave = 2`; `CreatedAt` se registra en UTC. No se persisten detalles médicos. No se permiten rangos de ausencia inclusivos solapados para el mismo usuario. No se acepta una imputación si cualquiera de las fechas locales tocadas por su intervalo, convertido a la zona configurada del servidor, está cubierta por una ausencia; se consideran también los intervalos que cruzan medianoche.
- [ ] CA-11: Los adjuntos aceptados son PDF, PNG o JPG; el backend verifica el MIME real o Magic Number, además de la validación del cliente. Cada archivo se carga en una petición independiente; se admiten múltiples archivos mediante peticiones separadas. El tamaño máximo inclusivo es `10,485,760 bytes (10 MiB)` por archivo, nunca la suma de la petición. `FileSize` se almacena en bytes.
- [ ] CA-12: `TimeEntries` referencia `Tasks` mediante `TaskId`; no se agrega `ProjectId`, pues el proyecto se deriva mediante `Tasks.ProjectId` según HU-00.2.
- [ ] CA-13: Esta HU genera y revisa su migración. GitHub Actions la aplica automáticamente a Azure SQL durante el despliegue. El desarrollador puede aplicar migraciones manualmente a SQL Server local de Docker mediante una acción explícita; no se ejecutan automáticamente al iniciar la API, levantar Compose ni arrancar la aplicación.

### Mockups / Referencias Visuales

> No aplica a esta especificación de reglas de dominio y persistencia.

### Dependencias

- Depende de: HU-00.1 para `Users` y `Organizations`; HU-00.2 para `Tasks`; `HU-00.5/EP00-HU005-T14` para el contrato confiable de usuario actual y `HU-00.5/EP00-HU005-T15` para su adaptador al principal JWT validado. HU-00.2 no creó físicamente `TimeEntries`. `UserId` nunca se acepta desde el payload.
- Dependencia posterior: HU-00.4 referencia la migración de esta HU como `HU-00.3/EP00-HU003-T22`.
- Las tareas técnicas deben ampliarse para implementar y probar todas las reglas funcionales de esta HU, no limitarse a persistencia.

### Notas del PO

> Decisiones aprobadas; spec validada por PO el 2026-10-12:
> - Respuesta PO del 2026-10-12 — autenticación: se implementa en una HU separada. Esta HU depende del contrato confiable de usuario actual de `HU-00.5/EP00-HU005-T14` y del adaptador al principal JWT validado de `HU-00.5/EP00-HU005-T15`; nunca confía en `UserId` del payload.
> - Respuesta PO del 2026-10-12 — borrar comentarios con adjuntos: la aplicación elimina explícitamente bytes y metadatos de todos los adjuntos y luego el comentario; las FK usan `NO ACTION`, sin cascade SQL. El éxito se comunica solo al completar la operación; ante fallos no se comunica éxito. Las tareas deben definir manejo de fallos y reintentos para evitar inconsistencias entre metadatos y bytes, sin fijar aquí una estrategia entre SQL y volumen.
> - Respuesta PO del 2026-10-12 — RF16: se elimina `AvatarUrl` del contrato/proyección del hilo. El hilo requiere únicamente `FullName`, disponible en Identity; Avatar queda fuera del alcance.
> - Respuesta PO del 2026-10-12 — carga y DST: cada archivo se envía en una petición independiente; se permiten múltiples adjuntos mediante peticiones separadas, sin límite agregado de negocio. Las horas locales ambiguas o inexistentes por DST se rechazan con `400 Bad Request`.
> - Aclaración de fechas aprobada por PO el 2026-10-12: las ausencias son días completos inclusivos; `StartDate` y `EndDate` se representan como SQL `DATE` y CLR `DateOnly`, sin añadir comportamiento de negocio.
> - Adjuntos: respuesta del PO del 2026-10-12: máximo inclusivo de `10,485,760 bytes (10 MiB)` por archivo; nunca se limita por la suma de los archivos de una petición.
> - Ausencias: se rechazan intervalos solapados para el mismo usuario. Se rechaza una imputación si su intervalo toca cualquier día local marcado como ausencia, también cuando cruza medianoche.
> - `Attachments` es la tabla genérica para adjuntos de Task y Comment. Incluye `Id`, `GuidName`, `OriginalName`, `MimeType`, `FileSize`, `OrganizationId` y los nullable `TaskId`/`CommentId`; exactamente uno es no nulo mediante CHECK. Se requieren FK reales a ambos padres según corresponda. Se eliminan `RelatedType`/`RelatedId`; `CommentAttachment` no es una tabla aparte. No se persiste `StoragePath`: `GuidName` identifica el archivo en el volumen configurado; el campo no aplica al modelo actual.
> - `UserAbsence` pertenece a HU-00.3 y contiene `Id`, `UserId`, `OrganizationId`, `StartDate`, `EndDate`, `AbsenceType` y `CreatedAt`. Los tipos son `Vacation = 1` y `SickLeave = 2`; el rango es de días completos e inclusivo; no se guardan detalles médicos.
> - `TimeEntries`, `Comments`, `Attachments` y `UserAbsence` deben garantizar consistencia de tenant mediante constraints compuestas, además de sus FK a Organization. Todas las FK usan `ON DELETE NO ACTION`, sin cascada.
> - Las horas se ingresan y presentan en la zona local configurada del servidor y se persisten en UTC. La duración trunca fracciones de minuto. El futuro se valida comparando instantes UTC. El `TimeZoneId` depende de configuración de entorno y no se hardcodea.
> - Las reglas funcionales de rangos, fechas futuras, duración, ausencias, solapamiento de imputaciones incluso concurrente, inmutabilidad de `TimeEntries`, existencia de padres y propiedad/autorización de comentarios forman parte de esta HU. Decomposer ampliará tareas para implementarlas y verificarlas; no se aprueba aquí una estrategia técnica de concurrencia.
> - Canon RF aprobado: RF06 = auditoría (`RF06_Audit_Logs`), RF07 = sincronización Azure DevOps (`RF07_Sync_Azure_Dev_Ops`) y RF11 = Time Tracking (`RF11_Time_Tracking`). El solapamiento pertenece a RF11 y no es un requisito autónomo RF07.
> - Los IDs de tarea son locales a cada HU; las dependencias entre HUs se cualifican con HU y task ID. HU-00.4 depende de `HU-00.3/EP00-HU003-T22`.
> - Aclaración PO del 2026-10-18 — migraciones: GitHub Actions aplica automáticamente las migraciones a Azure SQL durante el despliegue. El desarrollador puede aplicarlas manualmente a SQL Server local de Docker cuando lo necesite; no se ejecutan al levantar Compose ni al iniciar la API. Copilot no aplica migraciones ni ejecuta `database update`.

### Esquema acordado

| Tabla | Campos y restricciones |
|---|---|
| `TimeEntries` | `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER` NOT NULL; `StartTime`, `EndTime`, `CreatedAt DATETIME2` NOT NULL; `DurationMinutes INT` NOT NULL. FK a Task, User y Organization; constraints compuestas para que Task y User compartan `OrganizationId`. `CreatedAt` UTC. Entrada/presentación en zona local configurada y persistencia UTC; rango válido y no futuro; minutos completos truncados; inmutable y sin solapamiento por usuario, incluso ante solicitudes concurrentes. |
| `Comments` | `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER` NOT NULL; `Content NVARCHAR(MAX)` y `CreatedAt DATETIME2` NOT NULL. FK a Task, User y Organization; constraints compuestas para consistencia tenant. `CreatedAt` UTC. Autoría inmutable y autorización de edición/borrado exclusiva del autor; las operaciones de terceros responden `403 Forbidden`. El hilo proyecta `FullName`, no `AvatarUrl`. Al borrar, se eliminan explícitamente bytes y metadatos de todos los adjuntos antes del comentario; éxito solo cuando se completan todos los pasos y sin cascade SQL. Las tareas definen recuperación/reintentos ante fallos. |
| `Attachments` | `Id UNIQUEIDENTIFIER` PK; `GuidName NVARCHAR(100)` UNIQUE NOT NULL; `OriginalName NVARCHAR(255)` y `MimeType NVARCHAR(50)` NOT NULL; `FileSize INT` (bytes) y `OrganizationId UNIQUEIDENTIFIER` NOT NULL; `TaskId` y `CommentId` nullable. CHECK XOR para exigir exactamente un padre; FK real al padre elegido y a Organization, con consistencia tenant compuesta. Sin `RelatedType`, `RelatedId`, `CommentAttachment` ni `StoragePath`. Máximo de carga inclusivo `10,485,760 bytes (10 MiB)` por archivo, no por suma de petición. |
| `UserAbsence` | `Id`, `UserId`, `OrganizationId`, `StartDate`, `EndDate`, `AbsenceType`, `CreatedAt`. `StartDate` y `EndDate` se mapean a SQL `DATE` y CLR `DateOnly`; rango de fechas completas inclusivo; `Vacation = 1`, `SickLeave = 2`; registro UTC; sin detalles médicos. FK reales a User y Organization, con consistencia tenant compuesta. Se rechazan rangos solapados del mismo usuario. |

Todas las FK de estas tablas usan `ON DELETE NO ACTION`. Para validar ausencias, el intervalo de imputación se interpreta en la zona horaria configurada del servidor y se rechaza si toca una fecha local cubierta por una ausencia, incluso al cruzar medianoche. El diccionario documenta `IDX_TimeEntries_Overlap` sobre `(UserId, StartTime, EndTime)`. Ese índice no sustituye la garantía de que no se admitan solapamientos concurrentes; Decomposer especificará opciones técnicas sin cambiar esa semántica. No se añade `ProjectId` a `TimeEntries`; el proyecto se deriva por `Tasks.ProjectId` según HU-00.2.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.3 | La descomposición debía cubrir `UserAbsence`, reglas de negocio, pruebas, fallos/reintentos al borrar comentarios con adjuntos y mapeo CLR `DateOnly` a SQL `DATE`. El backlog actualizado asigna estas áreas a T04/T06/T28-T32; el diccionario documenta SQL `DATE` y CLR `DateOnly`. | ✅ Resuelto en la descomposición y documentación actualizadas. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|

No quedan preguntas funcionales abiertas para esta HU. La integración de endpoints que requieren actor autenticado depende de `HU-00.5/EP00-HU005-T14` y `HU-00.5/EP00-HU005-T15`. La ejecución de las tareas y la verificación de sus pruebas siguen pendientes.
