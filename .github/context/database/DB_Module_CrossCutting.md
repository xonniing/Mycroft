# 🗄️ Esquema de Base de Datos: Módulo Cross-Cutting (Auditoría y Trazabilidad)

## 📌 1. Visión General
Este módulo funciona como la "Caja Negra" del sistema. Separa estrictamente los errores de software (para los desarrolladores) de la auditoría de negocio (para los clientes).

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `UserActionLogs` (Auditoría de Negocio)
Historial inmutable de acciones críticas y purgado de datos (RF 06).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`UserId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Usuario que ejecutó la acción (Puede ser nulo si fue el Worker del sistema). |
| **`TaskId`** | `UNIQUEIDENTIFIER` | Not Null | ID de la tarea afectada (No es FK estricta porque la tarea puede ser purgada). |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |
| **`ActionType`** | `NVARCHAR(50)` | Not Null | Ej: `SOFT_DELETE`, `HARD_PURGE`, `STATUS_CHANGED`. |
| **`TaskSnapshot`** | `NVARCHAR(MAX)` | Not Null | Volcado de Título, Descripción y nombres de adjuntos en el momento de la acción. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default `SYSUTCDATETIME()` | Momento exacto de la acción. |

### 2.2. Tabla: `SystemLogs` (Telemetría Técnica)
Captura de excepciones y fallos de integración (RF 03, RF 05).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`Level`** | `NVARCHAR(20)` | Not Null | Ej: `ERROR`, `WARNING`, `INFO`. |
| **`Source`** | `NVARCHAR(50)` | Not Null | Origen: `Mycroft.API`, `AzureDevOps.Client`, `SQL Server`. |
| **`Message`** | `NVARCHAR(MAX)` | Not Null | Mensaje amigable del error. |
| **`ExceptionDetails`**| `NVARCHAR(MAX)` | Nullable | StackTrace completo para debugging. |
| **`TraceId`** | `NVARCHAR(100)` | Nullable | ID de correlación de la petición HTTP. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | Nullable | Tenant (Si el error ocurrió dentro del contexto de un cliente). |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default `SYSUTCDATETIME()` | Cuándo ocurrió el fallo. |

`SystemLogs.OrganizationId` es nullable y no tiene FK a `Organizations`.

### 2.3. Tabla: `ActivityFeedEvents`
Registra eventos visibles de actividad de tareas, incluidos su creación y los cambios de estado.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único del evento. |
| **`ActorUserId`** | `UNIQUEIDENTIFIER` | Not Null | Usuario que originó el evento. |
| **`ActorName`** | `NVARCHAR(150)` | Not Null | Snapshot del nombre visible del actor. |
| **`Action`** | `NVARCHAR(50)` | Not Null | Tipo de evento, por ejemplo `TaskCreated` o `TaskStatusChanged`. |
| **`TaskId`** | `UNIQUEIDENTIFIER` | Not Null | Identificador de la tarea afectada. |
| **`TaskTitleSnapshot`** | `NVARCHAR(255)` | Not Null | Título de la tarea al producirse el evento. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | Not Null | Organización propietaria del evento. |
| **`PreviousStatus`** | `NVARCHAR(50)` | Nullable | Estado anterior cuando el evento representa una transición. |
| **`NewStatus`** | `NVARCHAR(50)` | Nullable | Estado nuevo o estado inicial en `TaskCreated`. |
| **`Reason`** | `NVARCHAR(255)` | Nullable | Motivo de bloqueo cuando la tarea se crea como `Blocked`. |
| **`Changes`** | `NVARCHAR(MAX)` | Nullable, JSON | Campos modificados con valores anterior/nuevo en una edición o transición; `NULL` para eventos históricos sin detalle. |
| **`CreatedAt`** | `DATETIME2` | Not Null | Instante UTC del evento. |

`IDX_ActivityFeedEvents_Organization_CreatedAt` indexa `(OrganizationId, CreatedAt)`. En los eventos de creación antiguos, `NewStatus` y `Reason` pueden permanecer nulos. El motivo inicial de una tarea bloqueada se almacena en `Reason`; los motivos de transiciones posteriores se conservan en `TaskStatusTransitions`.

`Changes` contiene el detalle JSON nullable de campos con valor anterior y nuevo. Los eventos existentes permanecen válidos y no se reescriben durante el backfill de `Tasks.BlockedReason`.

### 2.4. Formato de `UserActionLogs.TaskSnapshot`

`TaskSnapshot` es un objeto JSON almacenado como `NVARCHAR(MAX)`, con este contrato inicial versionado:

```json
{
	"schemaVersion": 1,
	"title": "Título original",
	"description": null,
	"attachmentNames": ["requisitos.pdf"]
}
```

- `schemaVersion` es el entero `1`.
- `title` es el título de la tarea al registrar la acción.
- `description` es la descripción original o `null` cuando no existe.
- `attachmentNames` es una lista de nombres originales de adjuntos; si no hay adjuntos, es una lista vacía.
- `TaskId`, `OrganizationId`, `UserId`, `ActionType` y `CreatedAt` permanecen en sus columnas y no se duplican en el snapshot.

---

## ⚙️ 3. Índices y Rendimiento

Para garantizar que las consultas de auditoría y la monitorización de errores no degraden el rendimiento general del sistema (especialmente dado que estas tablas crecerán muy rápido por su naturaleza "Append-Only"), definimos los siguientes índices:

* **`IDX_UserActionLogs_Tenant_Task`**: Índice compuesto sobre `(OrganizationId, TaskId, CreatedAt DESC)`. Es vital para que el Administrador pueda cargar rápidamente el historial ("Audit Trail") de una tarea específica dentro de su empresa, ordenado del evento más reciente al más antiguo.
* **`IDX_SystemLogs_Level_Date`**: Índice compuesto sobre `(Level, CreatedAt DESC)`. Permite al equipo técnico filtrar y diagnosticar rápidamente picos de errores (ej. buscar todos los `ERROR` de las últimas 24 horas).
* **`IDX_SystemLogs_TraceId`**: Índice sobre `TraceId` para correlacionar rápidamente todas las trazas técnicas y excepciones asociadas a una misma petición HTTP (esencial para el debugging del RF 03).
---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)
1. **Inmutabilidad Absoluta:** Las tablas `UserActionLogs` y `SystemLogs` son de **Solo Inserción (Append-Only)**. La identidad SQL compartida por la aplicación runtime y las migraciones CI tiene permisos de lectura e inserción, pero no de `UPDATE` ni `DELETE` sobre estas tablas.
2. **Gestión de permisos:** La provisión de roles y permisos SQL pertenece a la configuración operativa del despliegue; no se incorpora a las migraciones EF Core ni se aplica al iniciar la API. Deben verificarse los permisos efectivos de ambas identidades.