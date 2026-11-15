# 🗄️ Esquema de Base de Datos: Módulo Workspace (Proyectos, Tareas y Releases)

## 📌 1. Visión General
Este módulo gestiona la jerarquía de trabajo. El diseño permite una gestión ágil donde las tareas pertenecen a proyectos y pueden vincularse a versiones (Releases) de forma dinámica. Implementa reglas de integridad referencial para proteger el historial legal de tiempos (RF 15) y soporte para sincronización externa con Azure DevOps (RF 07).

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `Projects`
Define los contenedores de trabajo, su presupuesto y estado de vida.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`Name`** | `NVARCHAR(150)` | Not Null | Nombre del proyecto. |
| **`BudgetHours`** | `DECIMAL(10,2)` | Not Null, Default 0 | Presupuesto de horas asignadas (RF 13). |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Vínculo con el Tenant (Organizations.Id). |
| **`ClientId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Cliente opcional de la organización. La migración a nullable preserva los valores existentes; nuevos proyectos pueden no tener cliente (decisión PO EP003-HU-03.4). |
| **`IsArchived`** | `BIT` | Not Null, Default 0 | Modo "Solo Lectura" (RF 15). |
| **`IsDeleted`** | `BIT` | Not Null, Default 0 | Borrado lógico (RF 05). |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha de creación del proyecto. |

### 2.2. Tabla: `ProjectUser` (Relación M:N)
Controla el acceso privado a proyectos específicos (RF 13).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`ProjectId`** | `UNIQUEIDENTIFIER` | **PK, FK** | Referencia a `Projects.Id`. |
| **`UserId`** | `UNIQUEIDENTIFIER` | **PK, FK** | Referencia a `Users.Id`. |

### 2.3. Tabla: `Tasks`
Unidad fundamental de trabajo. Almacena metadata de sincronización y auditoría.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`Title`** | `NVARCHAR(255)` | Not Null | Título de la tarea. |
| **`Description`** | `NVARCHAR(MAX)` | Nullable | Contenido en Markdown (RF 03). |
| **`Status`** | `TINYINT` | Not Null | Smart Enum: ToDo, InProgress, InReview, Done, Blocked. |
| **`EstimatedHours`** | `INT` | Not Null, > 0 | Esfuerzo estimado en horas enteras para tareas nuevas; sin máximo aprobado. Las filas históricas reciben `1` mediante backfill. |
| **`ExternalId`** | `INT` | Nullable | ID del Work Item en Azure DevOps (RF 07). |
| **`ProjectId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Proyecto al que pertenece. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |
| **`CreatedById`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Usuario solicitante (Inmutable). |
| **`AssigneeId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Usuario responsable actual. |
| **`ReleaseId`** | `UNIQUEIDENTIFIER` | **FK**, Nullable | Versión asignada (Releases.Id). |
| **`DueDate`** | `DATETIME2` | Nullable | Fecha límite para el calendario (RF 09). |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default `SYSUTCDATETIME()` | Fecha y hora UTC de creación de la tarea. |
| **`ClosedAt`** | `DATETIME2` | Nullable | Registro automático al pasar a 'Done'. |
| **`UpdatedAt`** | `DATETIME2` | Nullable | Fecha y hora UTC de última actualización cuando exista un flujo de actualización. |
| **`BlockedReason`** | `NVARCHAR(255)` | Nullable | Motivo vigente cuando `Status = Blocked`; independiente de los motivos inmutables del historial. |
| **`DeletedAt`** | `DATETIME2` | Nullable | Marca de tiempo para purga física (30 días). |
| **`IsDeleted`** | `BIT` | Not Null, Default 0 | Soft Delete. |

### 2.4. Tabla: `Releases`
Catálogo de versiones por proyecto con autocreación (RF 14).

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único (GUID). |
| **`Name`** | `NVARCHAR(50)` | Not Null | Etiqueta de versión (ej: "v1.0.0"). |
| **`Status`** | `TINYINT` | Not Null | Smart Enum: Nueva, Staging, Producción. |
| **`ProjectId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | El catálogo es local por proyecto. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Tenant (Aislamiento global). |

### 2.5. Tabla: `TaskStatusTransitions`
Historial inmutable de cambios confirmados de estado. Se conserva aunque la tarea se purgue físicamente y es independiente de `ActivityFeedEvents`.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único de la transición. |
| **`TaskId`** | `UNIQUEIDENTIFIER` | Not Null, sin FK estricta | Identificador histórico de la tarea; no restringe el purgado físico. |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Organización propietaria de la transición. |
| **`PreviousStatus`** | `TINYINT` | Not Null | Estado anterior (`TaskStatus`). |
| **`NewStatus`** | `TINYINT` | Not Null | Estado nuevo (`TaskStatus`). |
| **`CreatedAt`** | `DATETIME2` | Not Null, UTC | Fecha y hora UTC de la transición. |
| **`ActorUserId`** | `UNIQUEIDENTIFIER` | Not Null, sin FK estricta | Identificador del actor al producirse la transición. |
| **`ActorName`** | `NVARCHAR(150)` | Not Null | Snapshot del nombre visible del actor. |
| **`TaskTitleSnapshot`** | `NVARCHAR(255)` | Not Null | Título de la tarea al producirse la transición. |
| **`Reason`** | `NVARCHAR(255)` | Nullable; requerido y no vacío si `NewStatus = Blocked` | Motivo asociado a esta transición; permanece en el historial al cambiar posteriormente el estado. |
| **`Changes`** | `NVARCHAR(MAX)` | Nullable, JSON | Detalle de campos con valores anterior/nuevo asociado a esta transición; permanece inmutable junto con la fila. |

`TaskId` no tiene FK a `Tasks` porque el historial append-only debe sobrevivir a la purga física de la tarea. `OrganizationId` conserva FK con `DeleteBehavior.NoAction`; actor y título son snapshots y no dependen de filas actuales de usuario o tarea. Cada fila representa una transición; no se actualiza ni se elimina por los flujos de negocio.

`Tasks.BlockedReason` contiene el motivo vigente y se inicializa desde la creación bloqueada o la transición aplicable más reciente. La migración no modifica eventos ni transiciones. Si no hay un motivo histórico recuperable, deja `BlockedReason` en `NULL`; el número de tareas bloqueadas en esa condición debe verificarse en la base destino antes de aplicar la migración. Esa verificación está pendiente porque no se consultó ninguna base de datos.

### 2.6. Identificador de proyecto

En EP003-HU-03.4, el PO confirmó que el formulario solicita únicamente el nombre y no muestra el identificador. `Projects.Id` conserva el tipo actual `UNIQUEIDENTIFIER`; el servidor genera un GUID al crear cada proyecto. `ProjectUser.ProjectId`, `Tasks.ProjectId`, `Releases.ProjectId` y los contratos que transportan `projectId` conservan GUID. No se agrega una columna autonumérica ni se migran estas FK.

La configuración EF actual declara `Project.Id` con `ValueGeneratedNever`, por lo que la aplicación debe asignar el GUID antes de persistir. `Projects.ClientId` actualmente es obligatorio en EF y la base de datos; la decisión aprobada en HU-03.4 lo convierte en nullable, preservando valores existentes y permitiendo proyectos nuevos sin cliente.

---

## ⚙️ 3. Índices y Rendimiento

* **`IDX_Tasks_Project_Status`**: Índice compuesto sobre `ProjectId` y `Status` para el Kanban (RF 10).
* **`IDX_Tasks_Assignee_Active`**: Índice sobre `AssigneeId` donde `IsDeleted = 0` para la Home (RF 02).
* **`IDX_Releases_Project_Name`**: Índice `UNIQUE` sobre `(ProjectId, Name)` para soportar la autocreación sin duplicados (RF 14).
* **`IDX_Tasks_ExternalId`**: Para búsquedas rápidas durante los webhooks/sincronización de ADO.

---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)

1.  **Integridad de Archivados:** Si `Projects.IsArchived == true`, el backend debe rechazar cualquier `INSERT` o `UPDATE` en la tabla `Tasks` vinculada a ese ID (RF 15).
2.  **Protección de Borrado:** No se puede ejecutar un *Hard Delete* sobre un Proyecto si existen registros en `Tasks` o `TimeEntries` vinculados (Regla de integridad legal).
3.  **Soberanía de ADO:** El `ExternalId` se obtiene tras el primer POST exitoso a Azure DevOps. Una vez asignado, es la clave de unión para todos los `PATCH` futuros.