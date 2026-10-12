# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_Workspace.md`; `.github/docs/functional-requirement/RF13_Project_Administration.md`; `.github/docs/functional-requirement/RF14_Dynamic_Releases.md`; referencias a RF03, RF05, RF07 y RF15 en el diccionario
- **Fecha**: 2026-10-12
- **Estado**: Borrador

---

## HU-00.2 — Persistencia del workspace

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir las entidades y el esquema persistente de proyectos, miembros, tareas y releases para soportar la jerarquía de trabajo descrita en el diccionario.

### Precondiciones

- [x] Está disponible el diccionario del módulo Workspace.
- [ ] Deben resolverse las discrepancias de campos, enum, relaciones e índices antes de implementar.

### Flujo Principal

1. Definir `Project`, `ProjectUser`, `Task` y `Release` con los campos documentados.
2. Configurar las PK, FK, unicidad, defaults e índices especificados.
3. Generar una migración EF Core para el esquema aprobado.
4. Verificar que la migración aplicada conserva la integridad referencial documentada.

### Flujos Alternativos

**FA-1: Tarea sin Release asignada**
1. `Tasks.ReleaseId` admite NULL.
2. No se crea una Release por esta condición de persistencia; la autocreación funcional se rige por RF14.

### Flujos de Error

**FE-1: Release duplicada dentro del proyecto**
1. Se intenta persistir otra Release con el mismo nombre para el mismo Project.
2. El índice único documentado sobre `(ProjectId, Name)` impide duplicados.

### Criterios de Aceptación

- [ ] CA-1: `Projects` contiene `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150)` requerido; `BudgetHours DECIMAL(10,2)` requerido con default `0`; `OrganizationId UNIQUEIDENTIFIER` requerido y FK a `Organizations.Id`; `IsArchived BIT` e `IsDeleted BIT` requeridos con default `0`; y `CreatedAt DATETIME2` requerido con default UTC.
- [ ] CA-2: `ProjectUser` contiene `ProjectId` y `UserId`, ambos `UNIQUEIDENTIFIER`, ambos PK compuesta y FK a `Projects.Id` y `Users.Id`, respectivamente.
- [ ] CA-3: `Tasks` contiene `Id UNIQUEIDENTIFIER` PK; `Title NVARCHAR(255)` requerido; `Description NVARCHAR(MAX)` nullable; `Status TINYINT` requerido; `ExternalId INT` nullable; `ProjectId`, `OrganizationId` y `CreatedById` `UNIQUEIDENTIFIER` requeridos y FK a sus entidades documentadas; `AssigneeId` y `ReleaseId` `UNIQUEIDENTIFIER` nullable y FK; `DueDate`, `ClosedAt` y `DeletedAt DATETIME2` nullable; e `IsDeleted BIT` requerido con default `0`.
- [ ] CA-4: `Releases` contiene `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(50)` requerido; `Status TINYINT` requerido; `ProjectId` y `OrganizationId UNIQUEIDENTIFIER` requeridos y FK a Project y Organization.
- [ ] CA-5: Se crean `IDX_Tasks_Project_Status` sobre `(ProjectId, Status)`, `IDX_Tasks_Assignee_Active` sobre `AssigneeId` filtrado por `IsDeleted = 0`, `IDX_Releases_Project_Name` único sobre `(ProjectId, Name)` y el índice de búsqueda por `Tasks.ExternalId` documentado, sujeto a concretar su definición.
- [ ] CA-6: La migración no añade campos mencionados solo en RF y omitidos del diccionario sin aprobación explícita.
- [ ] CA-7: Las reglas de archivado, protección de borrado, soberanía de ADO y aislamiento por organización quedan cubiertas por los requisitos aprobados; no se presuponen mecanismos de enforcement no especificados.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: HU-00.1 para las entidades `Organization` y `User`.
- Bloqueada por: diferencias entre el diccionario y RF13/RF14 y decisiones pendientes sobre índices, estados y borrado.

### Notas del PO

> El diccionario Workspace es la fuente del esquema candidato. RF13 y RF14 contienen campos adicionales o con otros nombres; se registran como discrepancias y no se incorporan automáticamente.

### Esquema documentado

| Tabla | Campos y restricciones |
|---|---|
| Projects | `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150)` NOT NULL; `BudgetHours DECIMAL(10,2)` NOT NULL DEFAULT 0; `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `IsArchived BIT` NOT NULL DEFAULT 0; `IsDeleted BIT` NOT NULL DEFAULT 0; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. |
| ProjectUser | `ProjectId UNIQUEIDENTIFIER` PK/FK; `UserId UNIQUEIDENTIFIER` PK/FK; PK compuesta. |
| Tasks | `Id UNIQUEIDENTIFIER` PK; `Title NVARCHAR(255)` NOT NULL; `Description NVARCHAR(MAX)` NULL; `Status TINYINT` NOT NULL; `ExternalId INT` NULL; `ProjectId`, `OrganizationId`, `CreatedById UNIQUEIDENTIFIER` FK NOT NULL; `AssigneeId`, `ReleaseId UNIQUEIDENTIFIER` FK NULL; `DueDate`, `ClosedAt`, `DeletedAt DATETIME2` NULL; `IsDeleted BIT` NOT NULL DEFAULT 0. |
| Releases | `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(50)` NOT NULL; `Status TINYINT` NOT NULL; `ProjectId`, `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL. |

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-00.2 | El diccionario define `BudgetHours`; RF13 utiliza `EstimatedHours`. También RF13 menciona Cliente y Fecha de Inicio, ausentes de `Projects`. | ❓ Pendiente |
| 2 | HU-00.2 | `Tasks.Status` lista nombres de estados, pero no asigna sus valores numéricos. `Releases.Status` tampoco tiene asignación numérica; RF14 enumera estados por nombre. | ❓ Pendiente |
| 3 | HU-00.2 | `IDX_Tasks_ExternalId` se menciona sin declarar expresamente columnas, unicidad, filtro ni nombre exacto. | ❓ Pendiente |
| 4 | HU-00.2 | No se documenta el comportamiento `ON DELETE` de las FK ni cómo se hace cumplir que un proyecto archivado no permita escrituras. | ❓ Pendiente |
| 5 | HU-00.2 | No se especifica cómo comprobar que las FK de tareas y miembros pertenecen a la misma organización del proyecto. | ❓ Pendiente |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.2 | RF13 requiere Cliente, Fecha de Inicio y `CustomerId`/asociación a `ExternalClient`, pero el diccionario no define esas columnas ni tabla/relación. | 🔴 Bloqueante |
| 2 | HU-00.2 | RF14 usa `CustomerId`, mientras el diccionario usa `OrganizationId`; debe definirse el nombre y contrato canónico del tenant. | 🔴 Bloqueante |
| 3 | HU-00.2 | La regla de impedir hard delete si hay tareas o imputaciones requiere aclarar las FK y la relación con TimeEntries, que pertenece a otro módulo. | 🔴 Bloqueante |
| 4 | HU-00.2 | No se define la unicidad o alcance de `Tasks.ExternalId` ni cómo manejar tareas ADO de organizaciones/proyectos distintos. | 🟡 Menor |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| 1 | ¿El campo de presupuesto se llama `BudgetHours` o `EstimatedHours`? ¿Se requieren Cliente y Fecha de Inicio en Projects? | — | — |
| 2 | ¿Se confirma `OrganizationId` como FK/tenant canónico en lugar de `CustomerId`? | — | — |
| 3 | ¿Cuáles son los valores numéricos persistidos para cada estado de Task y Release? | — | — |
| 4 | ¿Cuál es la definición exacta del índice `Tasks.ExternalId` (columnas, unicidad y filtro)? | — | — |
| 5 | ¿Qué comportamiento de borrado deben tener las FK? ¿Cómo se evita el hard delete de Projects vinculados a TimeEntries? | — | — |
| 6 | ¿Cómo se garantiza la coherencia de `OrganizationId` entre Project, Task, User y Release? | — | — |