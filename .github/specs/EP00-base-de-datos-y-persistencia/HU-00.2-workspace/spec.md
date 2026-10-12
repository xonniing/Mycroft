# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_Workspace.md`; `.github/docs/functional-requirement/RF13_Project_Administration.md`; `.github/docs/functional-requirement/RF14_Dynamic_Releases.md`; referencias a RF03, RF05, RF07 y RF15 en el diccionario; aclaraciones del PO del 2026-10-12
- **Fecha**: 2026-10-12
- **Estado**: Validada

---

## HU-00.2 — Persistencia del workspace

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir el esquema persistente de proyectos, miembros, tareas, releases y el catálogo de Clients, para soportar la jerarquía de trabajo descrita en el diccionario y las aclaraciones aprobadas por el PO.

### Precondiciones

- [x] Está disponible el diccionario del módulo Workspace.
- [x] El PO aprobó las decisiones sobre el esquema de `Clients`, la referencia de `Projects` a `Clients` y la acción `ON DELETE` de las FK Workspace.

### Flujo Principal

1. Definir `Project`, `ProjectUser`, `Task`, `Release` y el catálogo `Clients` con los campos aprobados en el diccionario y las aclaraciones del PO.
2. Reflejar que cada `Project` asigna un `Client` de su `Organization` y que todas sus `Tasks` usan ese mismo `Client`, sin poder sustituirlo por otro.
3. Persistir en cada `Task` la fecha de inicio `StartDate DATETIME2 NOT NULL`.
4. Configurar las PK, FK, clave candidata compuesta, defaults e índices aprobados, incluida la FK compuesta que garantiza que el Client y el Project pertenecen a la misma Organization.
5. Configurar todas las FK del esquema Workspace con `ON DELETE NO ACTION`.
6. Generar una migración EF Core para el esquema aprobado.
7. Verificar que la migración aplicada conserva la integridad referencial documentada, incluida la relación del historial mediante `TimeEntries.TaskId` y `Tasks.ProjectId`.

### Flujos Alternativos

**FA-1: Tarea sin Release asignada**
1. `Tasks.ReleaseId` admite NULL.
2. No se crea una Release por esta condición de persistencia; la autocreación funcional se rige por RF14 y no se implementa en esta HU.

### Flujos de Error

**FE-1: Release duplicada dentro del proyecto**
1. Se intenta persistir otra Release con el mismo nombre para el mismo Project.
2. El índice único documentado sobre `(ProjectId, Name)` impide duplicados.

### Criterios de Aceptación

- [ ] CA-1: `Projects` contiene `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150)` requerido; `BudgetHours DECIMAL(10,2)` requerido con default `0`; `OrganizationId UNIQUEIDENTIFIER` requerido y FK a `Organizations.Id`; `ClientId UNIQUEIDENTIFIER NOT NULL`; `IsArchived BIT` e `IsDeleted` requeridos con default `0`; y `CreatedAt DATETIME2` requerido con default UTC. La FK compuesta `(Projects.ClientId, Projects.OrganizationId)` referencia `(Clients.Id, Clients.OrganizationId)`. `Clients` contiene `Id UNIQUEIDENTIFIER` PK, `Name NVARCHAR(150) NOT NULL` y `OrganizationId UNIQUEIDENTIFIER NOT NULL` FK a `Organizations.Id`, además de una clave candidata compuesta `(Id, OrganizationId)` para la FK de `Projects`. No hay unicidad sobre el nombre de Client dentro de una Organization.
- [ ] CA-2: `ProjectUser` contiene `ProjectId` y `UserId`, ambos `UNIQUEIDENTIFIER`, ambos PK compuesta y FK a `Projects.Id` y `Users.Id`, respectivamente. La acción de ambas FK es `ON DELETE NO ACTION`.
- [ ] CA-3: `Tasks` contiene `Id UNIQUEIDENTIFIER` PK; `Title NVARCHAR(255)` requerido; `Description NVARCHAR(MAX)` nullable; `Status TINYINT` requerido con los valores `1 = ToDo`, `2 = InProgress`, `3 = InReview`, `4 = Done` y `5 = Blocked`; `ExternalId INT` nullable; `ProjectId`, `OrganizationId` y `CreatedById` `UNIQUEIDENTIFIER` requeridos y FK a sus entidades documentadas; `AssigneeId` y `ReleaseId` `UNIQUEIDENTIFIER` nullable y FK; `DueDate`, `ClosedAt` y `DeletedAt DATETIME2` nullable; `StartDate DATETIME2 NOT NULL`; e `IsDeleted BIT` requerido con default `0`. Todas sus FK usan `ON DELETE NO ACTION`. La Task usa el Client asignado a su Project y no puede sustituirlo por otro.
- [ ] CA-4: `Releases` contiene `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(50)` requerido; `ProjectId` y `OrganizationId UNIQUEIDENTIFIER` requeridos y FK a Project y Organization con `ON DELETE NO ACTION`. No contiene columna `Status` en el MVP.
- [ ] CA-5: Se crean `IDX_Tasks_Project_Status` sobre `(ProjectId, Status)`, `IDX_Tasks_Assignee_Active` sobre `AssigneeId` filtrado por `IsDeleted = 0` e `IDX_Releases_Project_Name` único sobre `(ProjectId, Name)`. `IDX_Tasks_ExternalId` queda fuera del MVP y se pospone a la futura integración ADO; no se fija ahora su definición, unicidad ni filtro.
- [ ] CA-6: No se añaden campos mencionados solo en RF y no acordados aquí. Se conservan las aclaraciones aprobadas del PO sobre Client y fecha de inicio, sin inferir atributos o reglas adicionales.
- [ ] CA-7: Esta HU define persistencia; no implementa las reglas de archivado, borrado ni aislamiento, que se remiten a sus HUs funcionales respectivas. La presencia de los campos de estado lógico en el esquema no implica implementar aquí su enforcement.
- [ ] CA-8: El historial de imputaciones se relaciona mediante `TimeEntries.TaskId`; el proyecto asociado se deriva de `Tasks.ProjectId`. No se presupone un `ProjectId` adicional en `TimeEntries`.
- [ ] CA-9: Todas las FK del esquema Workspace usan `ON DELETE NO ACTION`; no se configuran cascadas.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: HU-00.1 para las entidades `Organization` y `User`.

### Notas del PO

> Decisiones y aclaraciones explícitas aprobadas por el PO el 2026-10-12:
>
> - El campo de presupuesto se denomina `BudgetHours` y representa horas estimadas.
> - `OrganizationId` es el tenant canónico, ratificando HU-00.1.
> - Los nombres y valores de ejemplo de `Task.Status` son vinculantes. La fuente local `.github/context/architecture.md` los enumera exactamente como `ToDo = 1`, `InProgress = 2`, `InReview = 3`, `Done = 4` y `Blocked = 5`.
> - `Release.Status` no se implementa en el MVP; se excluye del esquema de esta HU.
> - Cada Task tiene una fecha de inicio con día y hora, persistida como `StartDate DATETIME2 NOT NULL`.
> - `Clients` contiene `Id UNIQUEIDENTIFIER` PK, `Name NVARCHAR(150) NOT NULL` y `OrganizationId UNIQUEIDENTIFIER NOT NULL` FK a `Organizations.Id`. Además de la PK `Id`, tiene la clave candidata compuesta `(Id, OrganizationId)`. `Projects` contiene `ClientId UNIQUEIDENTIFIER NOT NULL` y referencia al Client de su Organization mediante la FK compuesta `(ClientId, OrganizationId)` a `(Clients.Id, Clients.OrganizationId)`. Los nombres de Client pueden repetirse dentro de una misma Organization. Project asigna un Client y todas sus Tasks heredan ese Client sin poder sustituirlo. La gestión/alta desde un punto de menú pertenece a otra HU.
> - `ExternalId` se conserva nullable. No habrá integración ADO en el MVP y `IDX_Tasks_ExternalId` se pospone fuera de su alcance, sin adoptar ahora unicidad ni filtro. La soberanía de los datos corresponde a Mycroft; ADO aportará el identificador externo en esa integración futura.
> - La relación del historial es `TimeEntries.TaskId`; el proyecto se deriva mediante `Tasks.ProjectId`.
> - Archivado, borrado e aislamiento se remiten a sus HUs funcionales respectivas; no se implementan en esta HU de persistencia.
> - Todas las FK del esquema Workspace usan `ON DELETE NO ACTION`, sin cascadas.
> - RF13 conserva la asociación de Client al Project. La fecha de inicio solicitada originalmente para el alta de Project se retira de RF13; la fecha de inicio de esta HU pertenece a cada Task.

### Esquema documentado

| Tabla / concepto | Campos y restricciones aprobados |
|---|---|
| Projects | `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150)` NOT NULL; `BudgetHours DECIMAL(10,2)` NOT NULL DEFAULT 0; `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `ClientId UNIQUEIDENTIFIER NOT NULL`; FK compuesta `(ClientId, OrganizationId)` → `Clients(Id, OrganizationId)`; `IsArchived BIT` NOT NULL DEFAULT 0; `IsDeleted BIT` NOT NULL DEFAULT 0; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. FK a Organization y Clients con `ON DELETE NO ACTION`. No tiene fecha de inicio en el alcance aprobado de HU-00.2. |
| ProjectUser | `ProjectId UNIQUEIDENTIFIER` PK/FK; `UserId UNIQUEIDENTIFIER` PK/FK; PK compuesta. Ambas FK con `ON DELETE NO ACTION`. |
| Tasks | `Id UNIQUEIDENTIFIER` PK; `Title NVARCHAR(255)` NOT NULL; `Description NVARCHAR(MAX)` NULL; `Status TINYINT` NOT NULL, valores `1 = ToDo`, `2 = InProgress`, `3 = InReview`, `4 = Done`, `5 = Blocked`; `ExternalId INT` NULL; `ProjectId`, `OrganizationId`, `CreatedById UNIQUEIDENTIFIER` FK NOT NULL; `AssigneeId`, `ReleaseId` `UNIQUEIDENTIFIER` FK NULL; `StartDate DATETIME2 NOT NULL`; `DueDate`, `ClosedAt`, `DeletedAt DATETIME2` NULL; `IsDeleted BIT` NOT NULL DEFAULT 0. Todas las FK con `ON DELETE NO ACTION`. La Task usa el Client del Project y no tiene asociación independiente a otro Client. |
| Releases | `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(50)` NOT NULL; `ProjectId`, `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL, ambas con `ON DELETE NO ACTION`. Sin columna `Status` en el MVP. |
| Clients | `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150) NOT NULL`; `OrganizationId UNIQUEIDENTIFIER NOT NULL` FK a `Organizations.Id` con `ON DELETE NO ACTION`; clave candidata compuesta `(Id, OrganizationId)` además de la PK `Id`. No hay unicidad del nombre dentro de Organization. Cada Project referencia un Client de su Organization mediante la FK compuesta y sus Tasks heredan ese Client. La gestión/alta desde menú queda fuera de esta HU. |

Índices aprobados por el diccionario: `IDX_Tasks_Project_Status` sobre `(ProjectId, Status)`; `IDX_Tasks_Assignee_Active` sobre `AssigneeId` donde `IsDeleted = 0`; `IDX_Releases_Project_Name` único sobre `(ProjectId, Name)`. La clave candidata compuesta `(Clients.Id, Clients.OrganizationId)` permite la FK compuesta de Projects, además de la PK `Clients.Id`. No se crea unicidad para nombres de Client dentro de Organization. `IDX_Tasks_ExternalId` se pospone fuera del MVP por no haber integración ADO; no se fijan columnas adicionales, unicidad ni filtro.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| — | — | No quedan ambigüedades pendientes para esta HU. | — |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| — | — | No quedan gaps de información pendientes para el alcance aprobado de esta HU. | — |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| — | No quedan preguntas funcionales pendientes del PO para esta HU. | — | — |
