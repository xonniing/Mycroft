# 🗄️ Esquema de Base de Datos: Módulo Workspace (Proyectos, Tareas y Releases)

## 📌 1. Visión General
Este módulo gestiona la jerarquía de trabajo. El diseño permite una gestión ágil donde las tareas pertenecen a proyectos y pueden vincularse a versiones (Releases) de forma dinámica. Implementa reglas de integridad referencial para proteger el historial legal de tiempos (RF 15) y soporte para sincronización externa con Azure DevOps (RF 07).

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `Projects`
Define los contenedores de trabajo, su presupuesto y estado de vida.

| Columna | Tipo de Dato (MySQL) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `CHAR(36)` | **PK**, Not Null | Identificador único (GUID). |
| **`Name`** | `VARCHAR(150)` | Not Null | Nombre del proyecto. |
| **`BudgetHours`** | `DECIMAL(10,2)` | Not Null, Default 0 | Presupuesto de horas asignadas (RF 13). |
| **`OrganizationId`** | `CHAR(36)` | **FK**, Not Null | Vínculo con el Tenant (Organizations.Id). |
| **`IsArchived`** | `BOOLEAN` | Not Null, Default 0 | Modo "Solo Lectura" (RF 15). |
| **`IsDeleted`** | `BOOLEAN` | Not Null, Default 0 | Borrado lógico (RF 05). |
| **`CreatedAt`** | `DATETIME` | Not Null, Default UTC | Fecha de creación del proyecto. |

### 2.2. Tabla: `ProjectUser` (Relación M:N)
Controla el acceso privado a proyectos específicos (RF 13).

| Columna | Tipo de Dato (MySQL) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`ProjectId`** | `CHAR(36)` | **PK, FK** | Referencia a `Projects.Id`. |
| **`UserId`** | `CHAR(36)` | **PK, FK** | Referencia a `Users.Id`. |

### 2.3. Tabla: `Tasks`
Unidad fundamental de trabajo. Almacena metadata de sincronización y auditoría.

| Columna | Tipo de Dato (MySQL) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `CHAR(36)` | **PK**, Not Null | Identificador único (GUID). |
| **`Title`** | `VARCHAR(255)` | Not Null | Título de la tarea. |
| **`Description`** | `LONGTEXT` | Nullable | Contenido en Markdown (RF 03). |
| **`Status`** | `TINYINT` | Not Null | Smart Enum: ToDo, InProgress, InReview, Done, Blocked. |
| **`ExternalId`** | `INT` | Nullable | ID del Work Item en Azure DevOps (RF 07). |
| **`ProjectId`** | `CHAR(36)` | **FK**, Not Null | Proyecto al que pertenece. |
| **`OrganizationId`** | `CHAR(36)` | **FK**, Not Null | Tenant (Aislamiento global). |
| **`CreatedById`** | `CHAR(36)` | **FK**, Not Null | Usuario solicitante (Inmutable). |
| **`AssigneeId`** | `CHAR(36)` | **FK**, Nullable | Usuario responsable actual. |
| **`ReleaseId`** | `CHAR(36)` | **FK**, Nullable | Versión asignada (Releases.Id). |
| **`DueDate`** | `DATETIME` | Nullable | Fecha límite para el calendario (RF 09). |
| **`ClosedAt`** | `DATETIME` | Nullable | Registro automático al pasar a 'Done'. |
| **`DeletedAt`** | `DATETIME` | Nullable | Marca de tiempo para purga física (30 días). |
| **`IsDeleted`** | `BOOLEAN` | Not Null, Default 0 | Soft Delete. |

### 2.4. Tabla: `Releases`
Catálogo de versiones por proyecto con autocreación (RF 14).

| Columna | Tipo de Dato (MySQL) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `CHAR(36)` | **PK**, Not Null | Identificador único (GUID). |
| **`Name`** | `VARCHAR(50)` | Not Null | Etiqueta de versión (ej: "v1.0.0"). |
| **`Status`** | `TINYINT` | Not Null | Smart Enum: Nueva, Staging, Producción. |
| **`ProjectId`** | `CHAR(36)` | **FK**, Not Null | El catálogo es local por proyecto. |
| **`OrganizationId`** | `CHAR(36)` | **FK**, Not Null | Tenant (Aislamiento global). |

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