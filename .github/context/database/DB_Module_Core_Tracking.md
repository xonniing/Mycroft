# 🗄️ Esquema de Base de Datos: Módulo Core & Tracking (Colaboración e Imputación)

## 📌 1. Visión General
Este módulo soporta el día a día operativo del usuario. Gestiona el registro de horas trabajadas (RF11), las ausencias, los comentarios (RF16) y los adjuntos de tareas/comentarios (RF03/RF16). Las relaciones deben preservar la coherencia de `OrganizationId`.

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `TimeEntries`
Registro inmutable de tiempo dedicado a una tarea (RF 11).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`TaskId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tarea a la que se imputan las horas. |
| **`UserId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Empleado que realizó el trabajo. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |
| **`StartTime`** | `DATETIME2` | Not Null | Instante de inicio persistido en UTC; la entrada/presentación usa la zona local configurada del servidor. |
| **`EndTime`** | `DATETIME2` | Not Null | Instante de fin persistido en UTC; debe ser posterior al inicio y no futuro. |
| **`DurationMinutes`** | `INT` | Not Null | Minutos completos transcurridos; las fracciones se truncan. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Cuándo se registró la imputación en el sistema. |

### 2.2. Tabla: `Comments`
Hilo de colaboración técnica de una tarea (RF 16).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`TaskId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tarea donde se comenta. |
| **`UserId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Autor del comentario (Solo él puede editarlo/borrarlo). |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |
| **`Content`** | `NVARCHAR(MAX)` | Not Null | Contenido del comentario. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha del comentario (orden cronológico). |

### 2.3. Tabla: `Attachments`
Gestión compartida de metadatos de archivos de tareas y comentarios (RF 03, RF 16).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`GuidName`** | `NVARCHAR(100)` | **Unique**, Not Null | Nombre físico del archivo en el Docker Volume. |
| **`OriginalName`**| `NVARCHAR(255)` | Not Null | Nombre real para mostrar en el Frontend (ej. `error.png`). |
| **`MimeType`** | `NVARCHAR(50)` | Not Null | Tipo MIME verificado (ej. `application/pdf`, `image/png`). |
| **`FileSize`** | `INT` | Not Null | Tamaño en bytes; máximo inclusivo 10,485,760 bytes por archivo. |
| **`TaskId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Tarea padre cuando el adjunto pertenece a una tarea. |
| **`CommentId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Comentario padre cuando el adjunto pertenece a un comentario. |
| **`OrganizationId`**| `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |

La restricción `CK_Attachments_ExactlyOneParent` exige que exactamente uno de `TaskId` y `CommentId` sea no nulo. `GuidName` identifica el archivo dentro del volumen persistente configurado. No se almacenan `RelatedType`, `RelatedId`, `FileName` ni `StoragePath`.

### 2.4. Tabla: `UserAbsence`
Ausencias de día completo por usuario (RF11). No se persisten detalles médicos.

Las propiedades CLR `StartDate` y `EndDate` son `DateOnly` y se mapean a SQL `DATE`.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`UserId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Usuario al que pertenece la ausencia. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant del usuario. |
| **`StartDate`** | `DATE` | Not Null | Propiedad CLR `DateOnly`; primer día de ausencia, incluido. |
| **`EndDate`** | `DATE` | Not Null | Propiedad CLR `DateOnly`; último día de ausencia, incluido; debe ser igual o posterior a StartDate. |
| **`AbsenceType`** | `TINYINT` | Not Null | `1` Vacation, `2` SickLeave. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Momento de registro en UTC. |

Los rangos inclusivos de ausencia del mismo usuario no pueden solaparse.

---

## ⚙️ 3. Índices y Rendimiento
* **`IDX_TimeEntries_Overlap`**: Índice compuesto sobre `(UserId, StartTime, EndTime)` fundamental para acelerar el algoritmo matemático que bloquea el solapamiento horario.
* Índices sobre `(TaskId, OrganizationId)` y `(CommentId, OrganizationId)` para consultar adjuntos por padre y soportar sus relaciones tenant compuestas.
* `UserAbsence` requiere consultas de rangos por usuario; un índice no sustituye el control concurrente de solapamientos.

---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)

1. **Bloqueo de solapamiento horario:** No se admiten intervalos de `TimeEntries` solapados para el mismo usuario, incluso en escrituras concurrentes; un conflicto se rechaza con HTTP 409. El índice solo acelera la consulta.
2. **Coherencia temporal:** La entrada/presentación usa la zona local configurada del servidor; se persisten instantes UTC. `EndTime` debe ser posterior a `StartTime`, ninguno puede ser futuro al compararlo en UTC y `DurationMinutes` trunca fracciones de minuto.
3. **Inmutabilidad de imputaciones:** Una vez creada, una `TimeEntry` no puede actualizarse ni eliminarse.
4. **Ausencias:** `UserAbsence` representa rangos inclusivos de días completos, con `Vacation = 1` y `SickLeave = 2`. Se rechazan rangos solapados del mismo usuario y toda imputación que toque un día local ausente, incluso al cruzar medianoche.
5. **Propiedad de comentarios:** `Comment.UserId` es inmutable. Solo el autor puede editar o eliminar el comentario; un intento de otro usuario se rechaza con HTTP 403.
6. **Integridad de adjuntos y tenant:** Un adjunto tiene exactamente un padre (`TaskId` o `CommentId`), que debe existir y compartir `OrganizationId` con el adjunto. Las relaciones de TimeEntries, Comments, Attachments y UserAbsence deben garantizar consistencia de tenant mediante claves foráneas compuestas.
7. **Validación de archivos:** Solo se admiten PDF, PNG y JPG; el servidor comprueba el contenido real y el máximo inclusivo es 10,485,760 bytes por archivo. `GuidName` identifica el contenido en el volumen persistente.
8. **Borrado referencial:** Todas las FK del módulo usan `ON DELETE NO ACTION`; no hay cascadas.