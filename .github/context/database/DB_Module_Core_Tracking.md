# 🗄️ Esquema de Base de Datos: Módulo Core & Tracking (Colaboración e Imputación)

## 📌 1. Visión General
Este módulo soporta el día a día operativo del usuario. Gestiona el registro legal de horas trabajadas (Time Tracking) y centraliza la comunicación técnica (Hilos de comentarios y evidencias multimedia). Todo está fuertemente vinculado a una `Task` y filtrado por `OrganizationId`.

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
| **`StartTime`** | `DATETIME2` | Not Null | Hora exacta de inicio (<= DateTime.Now). |
| **`EndTime`** | `DATETIME2` | Not Null | Hora exacta de fin (<= DateTime.Now). |
| **`DurationMinutes`** | `INT` | Not Null | Campo pre-calculado para lecturas rápidas de BI/Reportes. |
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
Gestión de metadatos de archivos físicos (RF 03, RF 06, RF 16).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`GuidName`** | `NVARCHAR(100)` | **Unique**, Not Null | Nombre físico del archivo en el Docker Volume. |
| **`OriginalName`**| `NVARCHAR(255)` | Not Null | Nombre real para mostrar en el Frontend (ej. `error.png`). |
| **`MimeType`** | `NVARCHAR(50)` | Not Null | Tipo MIME verificado (ej. `application/pdf`, `image/png`). |
| **`FileSize`** | `INT` | Not Null | Tamaño en bytes (Validación < 10MB). |
| **`RelatedType`** | `TINYINT` | Not Null | Smart Enum Polimórfico: `1` (Task), `2` (Comment). |
| **`RelatedId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | ID de la Tarea o del Comentario correspondiente. |
| **`OrganizationId`**| `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |

---

## ⚙️ 3. Índices y Rendimiento
* **`IDX_TimeEntries_Overlap`**: Índice compuesto sobre `(UserId, StartTime, EndTime)` fundamental para acelerar el algoritmo matemático que bloquea el solapamiento horario.
* **`IDX_Attachments_Polymorphic`**: Índice compuesto sobre `(RelatedType, RelatedId)` para cargar rápidamente los adjuntos al abrir una tarea o su hilo.

---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)

1. **Bloqueo Matemático de Solapamiento (Legal):** No pueden existir dos registros en `TimeEntries` para un mismo `UserId` cuyos intervalos de tiempo (`StartTime` a `EndTime`) se intersecten. Si se detecta colisión, la capa de dominio debe lanzar una excepción antes de tocar la base de datos (RF 11).
2. **Coherencia Temporal Estricta:** En `TimeEntries`, el `EndTime` debe ser estrictamente mayor que el `StartTime`, y ninguna de las dos fechas puede ser superior al reloj del servidor (`DateTime.UtcNow`). Queda terminantemente prohibida la imputación de horas en el futuro.
3. **Propiedad Inmutable (Comentarios):** La autoría de un `Comment` es inmutable. Solo el `UserId` original que lo redactó tiene permisos de dominio para editar el `Content` o eliminarlo. Ni siquiera un rol `Manager` puede alterar el texto de un empleado (RF 16).
4. **Integridad Referencial Polimórfica:** Antes de persistir un `Attachment`, el backend debe validar físicamente la existencia de su padre. Si `RelatedType == 1`, debe buscar en la tabla `Tasks`; si `RelatedType == 2`, en `Comments`. No se admiten archivos huérfanos.