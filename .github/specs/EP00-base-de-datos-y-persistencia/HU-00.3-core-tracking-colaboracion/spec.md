# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_Core_Tracking.md`; `.github/docs/functional-requirement/RF11_Time_Tracking.md`; `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`; referencias a RF03/RF06 en el diccionario
- **Fecha**: 2026-10-12
- **Estado**: Borrador

---

## HU-00.3 — Persistencia de imputaciones, comentarios y adjuntos

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir las entidades y el esquema persistente de imputaciones horarias, comentarios y metadatos de adjuntos para conservar la colaboración y el registro de tiempo vinculados a tareas.

### Precondiciones

- [x] Está disponible el diccionario Core & Tracking.
- [ ] Deben resolverse las discrepancias de RF y la integridad referencial polimórfica antes de implementar.

### Flujo Principal

1. Definir `TimeEntry`, `Comment` y `Attachment` con los campos documentados.
2. Configurar las FK, unicidad e índices especificados.
3. Generar una migración EF Core para el esquema aprobado.
4. Verificar que las entidades mantienen los vínculos con Task, User y Organization indicados.

### Flujos Alternativos

**FA-1: Adjunto de tarea o de comentario**
1. El adjunto declara `RelatedType` igual a `1` para Task o `2` para Comment.
2. La entidad padre debe existir antes de persistir el adjunto, conforme a la validación de dominio documentada.

### Flujos de Error

**FE-1: Rango horario inconsistente**
1. Se intenta registrar un `EndTime` menor o igual a `StartTime`, o una fecha futura.
2. La regla de dominio documentada rechaza la imputación.

### Criterios de Aceptación

- [ ] CA-1: `TimeEntries` contiene `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId` y `OrganizationId UNIQUEIDENTIFIER` requeridos y FK; `StartTime` y `EndTime DATETIME2` requeridos; `DurationMinutes INT` requerido; y `CreatedAt DATETIME2` requerido con default UTC.
- [ ] CA-2: `Comments` contiene `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId` y `OrganizationId UNIQUEIDENTIFIER` requeridos y FK; `Content NVARCHAR(MAX)` requerido; y `CreatedAt DATETIME2` requerido con default UTC.
- [ ] CA-3: `Attachments` contiene `Id UNIQUEIDENTIFIER` PK; `GuidName NVARCHAR(100)` único y requerido; `OriginalName NVARCHAR(255)`, `MimeType NVARCHAR(50)` y `FileSize INT` requeridos; `RelatedType TINYINT` y `RelatedId UNIQUEIDENTIFIER` requeridos; y `OrganizationId UNIQUEIDENTIFIER` requerido y FK.
- [ ] CA-4: Se crea `IDX_TimeEntries_Overlap` sobre `(UserId, StartTime, EndTime)` y `IDX_Attachments_Polymorphic` sobre `(RelatedType, RelatedId)`.
- [ ] CA-5: Los valores documentados para `RelatedType` son `1 = Task` y `2 = Comment`; la existencia del padre y el bloqueo de solapamientos son reglas de dominio, no se da por sentado que una FK convencional pueda cubrir la relación polimórfica.
- [ ] CA-6: La migración no incorpora tablas como `UserAbsence`, `CommentAttachment` ni otros campos que aparezcan solo en RF sin aprobación; esas diferencias quedan registradas como gaps.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: HU-00.1 para `Users` y `Organizations`; HU-00.2 para `Tasks`.
- Bloqueada por: resolución de la FK polimórfica de `Attachments.RelatedId` y de las discrepancias RF.

### Notas del PO

> El diccionario define `Attachments.RelatedId` como FK y, a la vez, como vínculo a dos tablas según `RelatedType`. Se registra esta incompatibilidad sin elegir una estrategia alternativa.

### Esquema documentado

| Tabla | Campos y restricciones |
|---|---|
| TimeEntries | `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `StartTime`, `EndTime DATETIME2` NOT NULL; `DurationMinutes INT` NOT NULL; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. |
| Comments | `Id UNIQUEIDENTIFIER` PK; `TaskId`, `UserId`, `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `Content NVARCHAR(MAX)` NOT NULL; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. |
| Attachments | `Id UNIQUEIDENTIFIER` PK; `GuidName NVARCHAR(100)` UNIQUE NOT NULL; `OriginalName NVARCHAR(255)` NOT NULL; `MimeType NVARCHAR(50)` NOT NULL; `FileSize INT` NOT NULL; `RelatedType TINYINT` NOT NULL; `RelatedId UNIQUEIDENTIFIER` FK NOT NULL (relación polimórfica pendiente); `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL. |

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-00.3 | No es posible expresar una FK SQL convencional desde `Attachments.RelatedId` a `Tasks` o `Comments` dependiendo de `RelatedType`; el diccionario no define la estrategia referencial. | ❓ Pendiente |
| 2 | HU-00.3 | `DurationMinutes` está precalculado, pero no se define el redondeo ni la precisión de la duración derivada de `StartTime`/`EndTime`. | ❓ Pendiente |
| 3 | HU-00.3 | `TimeEntries` se describe como inmutable, pero no se precisa si la inmutabilidad aplica a updates/deletes SQL, permisos de aplicación o solo reglas de dominio. | ❓ Pendiente |
| 4 | HU-00.3 | El índice anti-solapamiento acelera una validación matemática pero no impide por sí mismo intervalos solapados; no se especifica coordinación frente a escrituras concurrentes. | ❓ Pendiente |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.3 | RF11 exige `UserAbsence`, mientras el diccionario no define esa entidad o tabla. | 🔴 Bloqueante |
| 2 | HU-00.3 | RF16 describe `CommentAttachment` con `CommentId`, `FileName` y `StoragePath`; el diccionario usa una tabla genérica `Attachments` y no incluye esos campos. | 🔴 Bloqueante |
| 3 | HU-00.3 | RF11 permite imputaciones pasadas y prohíbe futuras; el diccionario impone fechas no futuras, pero no establece zona horaria ni si los límites temporales se guardan en UTC. | 🟡 Menor |
| 4 | HU-00.3 | RNF06 limita adjuntos a 10 MB y PDF/JPG/PNG, mientras el diccionario no define restricciones de tamaño/formato en persistencia ni especifica si se validan fuera de SQL. | 🟡 Menor |
| 5 | HU-00.3 | Hay referencias RF divergentes: el índice maestro identifica RF06 como Time Tracking, pero el diccionario referencia RF11; RF11 detalla Time Tracking. | 🔴 Bloqueante |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| 1 | ¿Cómo debe modelarse y garantizarse la integridad de `Attachments.RelatedId` para Tasks y Comments? | — | — |
| 2 | ¿Se incluye `UserAbsence` en el alcance? Si sí, ¿cuáles son sus campos, tipos y reglas? | — | — |
| 3 | ¿`CommentAttachment` es una tabla independiente o se confirma la tabla genérica `Attachments`? ¿Cómo se relaciona con RF03? | — | — |
| 4 | ¿Qué precisión/algoritmo calcula `DurationMinutes` y en qué zona horaria se guardan los timestamps? | — | — |
| 5 | ¿Qué nivel de inmutabilidad se exige para TimeEntries y qué controles deben impedir cambios? | — | — |
| 6 | ¿Los límites de 10 MB y formatos permitidos se validan solo en aplicación o también se representan en persistencia? | — | — |
| 7 | ¿Cuál es la asignación correcta de RF06 y RF11 para Time Tracking? | — | — |