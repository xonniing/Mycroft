# Tareas — HU-00.2 Persistencia del workspace

## Trazabilidad de criterios

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | TASK-005, TASK-007, TASK-009 |
| CA-2 | TASK-005, TASK-007, TASK-009 |
| CA-3 | TASK-006, TASK-008, TASK-009 |
| CA-4 | TASK-006, TASK-008, TASK-009 |
| CA-5 | TASK-008, TASK-009 |
| CA-6 | TASK-005, TASK-006, TASK-008, TASK-009 |
| CA-7 | TASK-005, TASK-006, TASK-007, TASK-008, TASK-009 |


> **Estado de planificación**: Borrador. La spec no está validada. No iniciar implementación hasta responder los bloqueantes y obtener clarifier-report.md sin bloqueantes.
>
> **Advertencia de contexto**: no existen `.github/context/database.md` ni `.github/context/dependency-injection.md`; sí está disponible `.github/context/database/DB_Module_Workspace.md`. No se proponen servicios/repositorios, por lo que no aplica DI.

## TASK-005: Crear entidades Project y ProjectUser

### Metadata

- **HU**: HU-00.2 — Persistencia del workspace
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear Project y la entidad de unión ProjectUser con las propiedades definidas por la spec.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/Workspace/Project.cs` | Domain | Propiedades persistentes de Projects. |
| `Mycroft.Server/Domain/Entities/Workspace/ProjectUser.cs` | Domain | Relación de acceso Project–User. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear entidades en la carpeta Domain nueva del proyecto actual. |

### Criterios de Aceptación

- [ ] CA-1: Las propiedades reflejan los campos y tipos de CA-1 y CA-2 de la spec.
- [ ] CA-2: `ProjectUser` representa la clave compuesta ProjectId/UserId sin añadir columnas.
- [ ] CA-3: No se añaden Cliente, fecha de inicio ni `EstimatedHours` hasta resolver la discrepancia con RF13.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-004 y aclaración del nombre canónico de tenant/campos de Project.
- **Bloquea**: TASK-007.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### Notas de Implementación

> No acoplar Domain a EF Core. La identidad del usuario y la cardinalidad de la relación se ajustan a las decisiones aprobadas.

## TASK-006: Crear entidades Task y Release

### Metadata

- **HU**: HU-00.2 — Persistencia del workspace
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear Task y Release con los campos documentados, preservando como byte los estados cuyos valores numéricos siguen sin definición.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/Workspace/Task.cs` | Domain | Propiedades persistentes de Tasks. |
| `Mycroft.Server/Domain/Entities/Workspace/Release.cs` | Domain | Propiedades persistentes de Releases. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear entidades en la carpeta Domain nueva del proyecto actual. |

### Criterios de Aceptación

- [ ] CA-1: Las propiedades reflejan los campos, tipos y nulabilidad de CA-3 y CA-4 de la spec.
- [ ] CA-2: Los campos `Status` conservan almacenamiento compatible con `TINYINT`; no se inventan valores enum.
- [ ] CA-3: No se añaden reglas de borrado, transición de estado o sincronización ADO no definidas en el esquema aprobado.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-004 y aclaración de estados, tenant y campos funcionales divergentes.
- **Bloquea**: TASK-008.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### Notas de Implementación

> No usar el nombre de tipo CLR `Task` sin resolver colisiones con `System.Threading.Tasks.Task`; mantener el nombre de entidad exigido y usar namespace explícito.

## TASK-007: Configurar persistencia de Projects

### Metadata

- **HU**: HU-00.2 — Persistencia del workspace
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Configurar Projects y ProjectUser con Fluent API, incluida la clave compuesta, las FK y el mapeo de columnas aprobados.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectConfiguration.cs` | Infrastructure | Mapeo, índices y relación de Projects. |
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectUserConfiguration.cs` | Infrastructure | Clave compuesta y FK de ProjectUser. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSets para Project y ProjectUser. |

### Criterios de Aceptación

- [ ] CA-1: Se mapean tabla, columnas, longitudes, defaults y clave compuesta según la spec.
- [ ] CA-2: Se configura la FK Organization y las relaciones Project–User solo con el tenant/cardinalidad aprobados.
- [ ] CA-3: No se configura `ON DELETE` por convención sin decisión explícita del PO.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-005 y TASK-004.
- **Bloquea**: TASK-009.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### Notas de Implementación

> Usar Fluent API en `Infrastructure/Persistence/Configurations`. No añadir restricciones sobre presupuesto si no están aprobadas.

## TASK-008: Configurar persistencia de Tasks y Releases

### Metadata

- **HU**: HU-00.2 — Persistencia del workspace
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: 🔲 Pendiente

### Objetivo

> Configurar Tasks y Releases con Fluent API, relaciones, defaults e índices documentados.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs` | Infrastructure | Mapeo, FK e índices de Tasks. |
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ReleaseConfiguration.cs` | Infrastructure | Mapeo y unicidad por Project/Name. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSets para Task y Release. |

### Criterios de Aceptación

- [ ] CA-1: Se crean `IDX_Tasks_Project_Status`, `IDX_Tasks_Assignee_Active`, `IDX_Releases_Project_Name` y el índice de ExternalId únicamente con la definición aprobada.
- [ ] CA-2: Se mapean FK y columnas exactamente como el esquema aprobado.
- [ ] CA-3: Los valores `Status` no se convierten a enum persistido hasta recibir sus valores numéricos.
- [ ] CA-4: No se asume `ON DELETE` ni unicidad de `ExternalId` mientras estén pendientes.
- [ ] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-006, TASK-004 y respuestas a las decisiones bloqueantes de HU-00.2.
- **Bloquea**: TASK-009.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### Notas de Implementación

> El índice de `ExternalId` carece de definición completa en el diccionario. No fijar unicidad, filtro ni columnas adicionales sin respuesta.

## TASK-009: Generar migración de Workspace

### Metadata

- **HU**: HU-00.2 — Persistencia del workspace
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Generar la migración manual para Projects, ProjectUser, Tasks y Releases con las relaciones e índices aprobados.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddWorkspaceSchema.cs` | Infrastructure | Operaciones Up/Down de Workspace. |
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddWorkspaceSchema.Designer.cs` | Infrastructure | Metadatos generados. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs` | Reflejar el esquema acumulado aprobado. |

### Criterios de Aceptación

- [ ] CA-1: La migración depende de Identity y añade solo el esquema aprobado para esta HU.
- [ ] CA-2: `Down` revierte el esquema Workspace sin eliminar objetos de Identity.
- [ ] CA-3: No se aplica automáticamente al iniciar la API; la aplicación en SQL Server es manual.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-007, TASK-008 y TASK-004.
- **Bloquea**: TASK-012, TASK-013, TASK-014, TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`

### Notas de Implementación

> Generar contra `MycroftDbContext`. No aplicar la migración a una base de datos real en esta tarea.