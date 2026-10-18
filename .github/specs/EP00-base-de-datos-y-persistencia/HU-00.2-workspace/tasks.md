# Tareas — HU-00.2 Persistencia del workspace

## Resumen
- Total de tareas: 8
- Capas afectadas: Domain, Infrastructure
- Archivos a crear: 13
- Archivos a modificar: 2
- Estimación total: 8-16 horas (1-2 días laborables)

La spec validada y sus criterios actuales contienen las decisiones aprobadas del PO. Este backlog no conserva como prerrequisitos las preguntas técnicas ya resueltas en el clarifier. Los contextos `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen; se consultaron los contextos disponibles y solo se proponen tareas Domain e Infrastructure.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | TASK-010, TASK-005, TASK-011, TASK-007, TASK-009 |
| CA-2 | TASK-005, TASK-007, TASK-009 |
| CA-3 | TASK-006, TASK-008, TASK-009 |
| CA-4 | TASK-006, TASK-012, TASK-009 |
| CA-5 | TASK-008, TASK-012, TASK-009 |
| CA-6 | TASK-010, TASK-005, TASK-006, TASK-011, TASK-007, TASK-008, TASK-012, TASK-009 |
| CA-7 | TASK-010, TASK-005, TASK-006, TASK-011, TASK-007, TASK-008, TASK-012, TASK-009 |
| CA-8 | TASK-008, TASK-009 |
| CA-9 | TASK-011, TASK-007, TASK-008, TASK-012, TASK-009 |

## Tabla de contenidos
- [Domain](#domain)
- [Infrastructure](#infrastructure)
- [Capas fuera de alcance](#capas-fuera-de-alcance)

## Domain

### [TASK-010] [Creación] Crear la entidad Client del catálogo por organización

**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: HU-00.1 TASK-002 (Organization, completada)
**Criterios de aceptación cubiertos**: CA-1, CA-6, CA-7
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Workspace/Client.cs`

**Descripción**: Modelar `Client` con exactamente `Id Guid`, `Name string` y `OrganizationId Guid`, que corresponden a `Id UNIQUEIDENTIFIER` como PK, `Name NVARCHAR(150) NOT NULL` y `OrganizationId UNIQUEIDENTIFIER NOT NULL` con FK a `Organizations.Id`. La entidad pertenece a una Organization; nombres repetidos en una misma Organization son válidos. No añadir operaciones de catálogo ni gestión/alta desde menú.

**Criterios de aceptación**:
- [x] La entidad contiene únicamente `Id`, `Name` y `OrganizationId`; sus tipos CLR corresponden a los tipos SQL indicados.
- [x] No se incorpora unicidad para `Name` dentro de una Organization ni lógica de menú.
- [x] Domain no depende de EF Core ni de Infrastructure.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-005] [Creación] Crear las entidades Project y ProjectUser

**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-010; HU-00.1 TASK-002 (Organization y User, completadas)
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-6, CA-7
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Workspace/Project.cs`
- Crear: `Mycroft.Server/Domain/Entities/Workspace/ProjectUser.cs`

**Descripción**: Modelar `Project` con `Id Guid`, `Name string`, `BudgetHours decimal`, `OrganizationId Guid`, `ClientId Guid`, `IsArchived bool`, `IsDeleted bool` y `CreatedAt DateTime`; corresponden respectivamente a `UNIQUEIDENTIFIER`, `NVARCHAR(150)`, `DECIMAL(10,2)`, `UNIQUEIDENTIFIER`, `UNIQUEIDENTIFIER`, `BIT`, `BIT` y `DATETIME2`. `Name`, `BudgetHours`, `OrganizationId`, `ClientId`, ambos flags y `CreatedAt` son requeridos. Modelar `ProjectUser` únicamente con `ProjectId Guid` y `UserId Guid`, que forman la PK compuesta y sus respectivas FK. No incluir `Project.StartDate`.

**Criterios de aceptación**:
- [x] `Project` contiene los campos, tipos y nulabilidad indicados; `BudgetHours` es requerido y se representa como decimal(10,2) en SQL.
- [x] `Project.ClientId` es requerido. Su relación al Client de la misma Organization se garantiza en Infrastructure mediante la FK compuesta aprobada.
- [x] `ProjectUser` contiene solo `ProjectId` y `UserId`, ambos `Guid` requeridos.
- [x] No se implementan reglas de archivado, borrado ni aislamiento tenant.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-006] [Creación] Crear las entidades Task, Release y el estado de Task

**Capa**: Domain
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-005; HU-00.1 TASK-002 (Organization y User, completadas)
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-6, CA-7
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Crear: `Mycroft.Server/Domain/Entities/Workspace/Release.cs`
- Crear: `Mycroft.Server/Domain/Entities/Workspace/TaskStatus.cs`

**Descripción**: Modelar `Task` con los campos de CA-3 y `Release` con los de CA-4. `Task` usa el Client de su Project transitivamente: no tiene `ClientId` ni relación independiente con Client. Definir `TaskStatus` con los valores numéricos aprobados. `Release` no contiene `Status`.

**Criterios de aceptación**:
- [x] `Task` contiene: `Id Guid` (`UNIQUEIDENTIFIER` PK); `Title string` (`NVARCHAR(255) NOT NULL`); `Description string?` (`NVARCHAR(MAX) NULL`); `Status TaskStatus` (`TINYINT NOT NULL`); `ExternalId int?` (`INT NULL`); `ProjectId`, `OrganizationId` y `CreatedById Guid` requeridos (`UNIQUEIDENTIFIER` FK); `AssigneeId` y `ReleaseId Guid?` nullable (`UNIQUEIDENTIFIER` FK); `StartDate DateTime` (`DATETIME2 NOT NULL`); `DueDate`, `ClosedAt` y `DeletedAt DateTime?` (`DATETIME2 NULL`); e `IsDeleted bool` (`BIT NOT NULL`, default 0 en persistencia).
- [x] `TaskStatus` contiene exactamente `ToDo = 1`, `InProgress = 2`, `InReview = 3`, `Done = 4` y `Blocked = 5`, y admite conversión a `TINYINT`.
- [x] `Task` no tiene `ClientId`; el Client se deriva exclusivamente de `ProjectId` y su Project.
- [x] `ExternalId` es nullable y no incorpora integración ADO ni regla de unicidad.
- [x] `Release` contiene `Id Guid`, `Name string` (`NVARCHAR(50) NOT NULL`), `ProjectId Guid` y `OrganizationId Guid`, ambas FK requeridas; no tiene `Status`.
- [x] No se implementan reglas funcionales de archivado, borrado ni aislamiento.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

## Infrastructure

### [TASK-011] [Creación] Configurar Clients con Fluent API

**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-010; HU-00.1 TASK-003 (configuración Identity, completada)
**Criterios de aceptación cubiertos**: CA-1, CA-6, CA-7, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ClientConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Configurar la tabla `Clients` por Fluent API y añadir `DbSet<Client>` al `MycroftDbContext` único existente. Definir PK `Id`, columnas `Id UNIQUEIDENTIFIER`, `Name NVARCHAR(150) NOT NULL` y `OrganizationId UNIQUEIDENTIFIER NOT NULL`, además de la clave candidata/única `(Id, OrganizationId)` que será principal de la FK compuesta de Projects. Configurar FK `Clients.OrganizationId -> Organizations.Id`.

**Criterios de aceptación**:
- [x] `Clients.Id` es PK `UNIQUEIDENTIFIER`; `Name` es `NVARCHAR(150) NOT NULL`; `OrganizationId` es `UNIQUEIDENTIFIER NOT NULL`.
- [x] Se configura la clave candidata/única `(Clients.Id, Clients.OrganizationId)` además de la PK `Id`.
- [x] `Clients.OrganizationId -> Organizations.Id` tiene `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`.
- [x] No existe índice único sobre `Name` ni sobre `(OrganizationId, Name)`.
- [x] Se actualiza el contexto único existente; no se añade lógica funcional ni enforcement adicional de aislamiento.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-007] [Creación] Configurar Projects y ProjectUser con Fluent API

**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-005, TASK-011; HU-00.1 TASK-003 (configuración Identity, completada)
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-6, CA-7, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectConfiguration.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectUserConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear `Projects` y `ProjectUser` por Fluent API y añadir ambos DbSet al contexto existente. Configurar la FK de Project a Client como FK compuesta `(Projects.ClientId, Projects.OrganizationId) -> (Clients.Id, Clients.OrganizationId)` usando la clave candidata de `Clients`. Esta restricción de base de datos garantiza la igualdad de Organization.

**Criterios de aceptación**:
- [x] `Projects` tiene `Id UNIQUEIDENTIFIER` PK; `Name NVARCHAR(150) NOT NULL`; `BudgetHours DECIMAL(10,2) NOT NULL DEFAULT 0`; `OrganizationId UNIQUEIDENTIFIER NOT NULL`; `ClientId UNIQUEIDENTIFIER NOT NULL`; `IsArchived BIT NOT NULL DEFAULT 0`; `IsDeleted BIT NOT NULL DEFAULT 0`; y `CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()`.
- [x] Existe FK `Projects.OrganizationId -> Organizations.Id` con `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`.
- [x] Existe la FK compuesta exacta `(Projects.ClientId, Projects.OrganizationId) -> (Clients.Id, Clients.OrganizationId)` con `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`; no se sustituye por FK simple a Client.
- [x] No se añade `Projects.StartDate` ni unicidad para el nombre de Client.
- [x] `ProjectUser` tiene PK compuesta `(ProjectId, UserId)`, ambas columnas `UNIQUEIDENTIFIER NOT NULL`, y FK `ProjectId -> Projects.Id` y `UserId -> Users.Id`; ambas usan `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`.
- [x] No se crea relación Client-Task ni se implementan reglas operativas de archivado, borrado o aislamiento.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-012] [Creación] Configurar Releases e índice único

**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-006, TASK-007; HU-00.1 TASK-003 (configuración Identity, completada)
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-7, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ReleaseConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear `Releases` con `Id UNIQUEIDENTIFIER` PK, `Name NVARCHAR(50) NOT NULL`, `ProjectId UNIQUEIDENTIFIER NOT NULL` y `OrganizationId UNIQUEIDENTIFIER NOT NULL`; añadir su DbSet al contexto único. Configurar las FK y el índice único documentado.

**Criterios de aceptación**:
- [x] `Releases` contiene solo los campos aprobados y no tiene columna `Status`.
- [x] `Releases.ProjectId -> Projects.Id` y `Releases.OrganizationId -> Organizations.Id` son FK requeridas con `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`.
- [x] Se crea `IDX_Releases_Project_Name` único sobre `(ProjectId, Name)`.
- [x] No se implementa autocreación funcional ni gestión de Releases de RF14.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-008] [Creación] Configurar Tasks, FK e índices aprobados

**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-006, TASK-007, TASK-012; HU-00.1 TASK-003 (configuración Identity, completada)
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-6, CA-7, CA-8, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**: Mapear todos los campos, relaciones e índices de `Tasks` con Fluent API y añadir su DbSet al contexto existente. Las FK de Task son: `ProjectId -> Projects.Id`, `OrganizationId -> Organizations.Id`, `CreatedById -> Users.Id`, `AssigneeId -> Users.Id` (nullable) y `ReleaseId -> Releases.Id` (nullable). Todas deben impedir cascadas.

**Criterios de aceptación**:
- [x] Se configuran los tipos SQL y nulabilidad de CA-3: `Id UNIQUEIDENTIFIER` PK; `Title NVARCHAR(255) NOT NULL`; `Description NVARCHAR(MAX) NULL`; `Status TINYINT NOT NULL`; `ExternalId INT NULL`; `ProjectId`, `OrganizationId`, `CreatedById UNIQUEIDENTIFIER NOT NULL`; `AssigneeId`, `ReleaseId UNIQUEIDENTIFIER NULL`; `StartDate DATETIME2 NOT NULL`; `DueDate`, `ClosedAt`, `DeletedAt DATETIME2 NULL`; `IsDeleted BIT NOT NULL DEFAULT 0`.
- [x] `Status` persiste los valores `1 = ToDo`, `2 = InProgress`, `3 = InReview`, `4 = Done`, `5 = Blocked` como `TINYINT`.
- [x] Las cinco FK indicadas (`ProjectId`, `OrganizationId`, `CreatedById`, `AssigneeId`, `ReleaseId`) usan `DeleteBehavior.NoAction` / SQL `ON DELETE NO ACTION`, incluidas las dos nullable.
- [x] Se crean `IDX_Tasks_Project_Status` sobre `(ProjectId, Status)` e `IDX_Tasks_Assignee_Active` sobre `AssigneeId` filtrado por `IsDeleted = 0`; no se crea índice para `ExternalId`.
- [x] `Tasks` no contiene `ClientId`: el Client se deriva de `Tasks.ProjectId -> Projects.ClientId` y no puede sustituirse desde Task.
- [x] No se modifica `TimeEntries`: el historial se relaciona por `TimeEntries.TaskId` y el Project se deriva por `Tasks.ProjectId`; no se añade `TimeEntries.ProjectId`.
- [x] No se implementan sincronización ADO, archivado, borrado ni enforcement funcional de aislamiento.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### [TASK-009] [Migración] Generar y verificar la migración de Workspace para CI

**Capa**: Infrastructure
**Tipo Azure DevOps**: Task
**Dependencias**: TASK-007, TASK-008, TASK-011, TASK-012; HU-00.1 TASK-004 (migración Identity, completada)
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddWorkspaceSchema.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddWorkspaceSchema.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**: Generar manualmente con EF Core la migración de `Clients`, `Projects`, `ProjectUser`, `Tasks` y `Releases` sobre el `MycroftDbContext` y el esquema Identity existente. Revisar `Up`, `Down`, el snapshot y el SQL generado para confirmar todas las columnas, constraints, claves e índices del alcance. La migración no se aplica automáticamente al iniciar la API.

**Criterios de aceptación**:
- [x] `Up` y el snapshot contienen PKs, tipos, nulabilidad, defaults e índices de CA-1 a CA-5; incluye la clave candidata `(Clients.Id, Clients.OrganizationId)`.
- [x] La migración incluye la FK compuesta `(Projects.ClientId, Projects.OrganizationId) -> (Clients.Id, Clients.OrganizationId)` y la FK independiente `Projects.OrganizationId -> Organizations.Id`.
- [x] Toda FK de Workspace queda con `ON DELETE NO ACTION`: Client-Organization; Project-Organization y Project-Client compuesta; ProjectUser-Project y ProjectUser-User; Task-Project, Task-Organization, Task-CreatedBy, Task-Assignee y Task-Release; Release-Project y Release-Organization.
- [x] La verificación del esquema migrado/SQL generado confirma las constraints y FK indicadas, incluidos los nombres/columnas de la FK compuesta; no hay acciones en cascada.
- [x] `Down` elimina únicamente los objetos de Workspace añadidos y conserva el esquema Identity.
- [x] No se añaden `Tasks.ClientId`, `Releases.Status`, `Projects.StartDate`, un índice de `Tasks.ExternalId` ni unicidad para nombres de Client dentro de Organization.
- [x] No se altera el esquema de `TimeEntries` ni se añaden reglas operativas de archivado, borrado o aislamiento.
- [x] La migración se genera/revisa y actualiza el snapshot acumulado; CI la aplica automáticamente al entorno de despliegue. El desarrollador puede aplicarla manualmente a SQL Server local; no hay auto-migración al iniciar la API.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

## Capas fuera de alcance

- **Application, Mycroft.Server/API y Frontend**: no se requieren casos de uso, endpoints ni interfaz; el alta/gestión de Clients desde menú queda fuera de esta HU.
- **DI y repositorios**: no se crean servicios, repositorios ni dependencias que requieran registro.
- **Tests**: no se crean tareas de tests.
- **Integración ADO**: no se implementa sincronización ni índice para `ExternalId`.
- **Reglas operativas**: no se implementan archivado, borrado, aislamiento tenant ni enforcement funcional. La FK compuesta solo garantiza en base de datos la igualdad de Organization entre Project y Client.