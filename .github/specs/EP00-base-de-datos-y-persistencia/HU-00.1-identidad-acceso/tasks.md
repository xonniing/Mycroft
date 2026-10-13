# Tareas — HU-00.1 Persistencia de identidad y organizaciones

## Trazabilidad de criterios

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | TASK-002, TASK-003, TASK-004 |
| CA-2 | TASK-002, TASK-003, TASK-004 |
| CA-3 | TASK-003, TASK-004 |
| CA-4 | TASK-002, TASK-003, TASK-004 |
| CA-5 | TASK-003, TASK-004 |
| CA-6 | TASK-002, TASK-003, TASK-004 |
| CA-7 | TASK-001, TASK-003, TASK-004 |



> **Estado de planificación**: Spec validada por el PO el 2026-10-12. Clarifier sin bloqueantes; tareas autorizadas para implementación.
>
> **Contexto del repositorio**: existe solo `Mycroft.Server.csproj`, con `AppDbContext` en `Mycroft.Server/Infrastructure/Persistence/`; el PO confirma mantener Domain e Infrastructure como carpetas dentro de este proyecto. Las reglas de dependencia se mantienen por namespaces y convenciones, aunque no las impongan proyectos separados.
>
> **Advertencia de contexto**: no existen `.github/context/database.md` ni `.github/context/dependency-injection.md`; sí están disponibles los cuatro diccionarios `.github/context/database/DB_Module_*.md`. No se proponen servicios/repositorios, por lo que no aplica DI.

## TASK-001: Alinear el contexto EF Core con MycroftDbContext

### Metadata

- **HU**: HU-00.1 — Persistencia de identidad y organizaciones
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ✅ Completada

### Objetivo

> Sustituir el contexto inicial `AppDbContext` por el único contexto EF Core requerido por arquitectura, `MycroftDbContext`, conservando el comportamiento de configuración y migraciones.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Infrastructure | Contexto único de persistencia. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Program.cs` | Registrar `MycroftDbContext` en lugar de `AppDbContext`. |
| `Mycroft.Server/Infrastructure/Persistence/Migrations/20260821133855_InitialCreate.Designer.cs` | Actualizar el tipo de DbContext asociado a la migración existente. |

### Archivos a Renombrar

| Archivo actual | Nuevo archivo |
|---------|------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs` | `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs` |

### Archivos a Eliminar

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/AppDbContext.cs` | Infrastructure | Contexto reemplazado por `MycroftDbContext.cs`. |

### Criterios de Aceptación

- [x] CA-1: La solución registra y usa un solo `MycroftDbContext`.
- [x] CA-2: Se conserva `ApplyConfigurationsFromAssembly` en el contexto.
- [x] CA-3: No quedan referencias a `AppDbContext` en código ni artefactos de migraciones.
- [x] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: Ninguna.
- **Bloquea**: TASK-003, TASK-007, TASK-008, TASK-012, TASK-013, TASK-014, TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Infrastructure/Persistence/AppDbContext.cs`
- `Mycroft.Server/Program.cs`

### Notas de Implementación

> La migración `InitialCreate` está vacía. No aplicar migraciones automáticamente al iniciar la API. Esta tarea solo alinea el contexto y sus metadatos; no introduce esquema de negocio.

## TASK-002: Crear entidades de identidad

### Metadata

- **HU**: HU-00.1 — Persistencia de identidad y organizaciones
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ✅ Completada

### Objetivo

> Crear las entidades `Organization` y `User`, junto con los tipos de rol y cuenta documentados y las invariantes de dominio aprobadas.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/Identity/Organization.cs` | Domain | Propiedades de la tabla Organizations. |
| `Mycroft.Server/Domain/Entities/Identity/User.cs` | Domain | Propiedades de la tabla Users. |
| `Mycroft.Server/Domain/Entities/Identity/UserRole.cs` | Domain | Valores documentados Employee=1, Manager=2 y Admin=3. |
| `Mycroft.Server/Domain/Entities/Identity/AccountType.cs` | Domain | Valores documentados Corporate=1 y Personal=2. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear las entidades en la carpeta Domain nueva del proyecto existente. |

### Criterios de Aceptación

- [x] CA-1: Las entidades contienen únicamente los campos definidos en la spec y tipos CLR compatibles con el esquema aprobado.
- [x] CA-2: `UserRole` y `AccountType` conservan los valores numéricos documentados.
- [x] CA-3: `Organization` valida en Domain la regla de `IsPersonal` y `DomainName` al crear o modificar una organización.
- [x] CA-4: `User` requiere `OrganizationId`; `OrganizationId` y `AccountType` no se pueden modificar después del registro.
- [x] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: Ninguna.
- **Bloquea**: TASK-003.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.1-identidad-acceso/spec.md`

### Notas de Implementación

> Una Organization puede tener múltiples Users. Mantener Domain independiente de EF Core. El PAT no se usa en el MVP y permanece null.

## TASK-003: Configurar persistencia de Identity

### Metadata

- **HU**: HU-00.1 — Persistencia de identidad y organizaciones
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: ✅ Completada

### Objetivo

> Configurar con Fluent API las tablas Organizations y Users, sus índices, columnas, defaults y relación aprobada, y añadir sus DbSets al contexto único.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/OrganizationConfiguration.cs` | Infrastructure | Mapeo de Organizations e índice filtrado de DomainName. |
| `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs` | Infrastructure | Mapeo de Users e índices de email/organización. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSets para Organization y User. |

### Criterios de Aceptación

- [x] CA-1: Los nombres, tipos, nulabilidad, longitudes y defaults coinciden con la spec.
- [x] CA-2: Se configuran `IDX_Users_Email` único filtrado por `IsDeleted = 0`, `IDX_Users_Organization` sobre `Users.OrganizationId` e `IDX_Organizations_Domain` único filtrado por `DomainName IS NOT NULL`.
- [x] CA-3: Se configura Organization 1:N User y FK con `DeleteBehavior.NoAction` para impedir hard delete con dependientes.
- [x] CA-4: Se configura una CHECK constraint que exige `DomainName IS NULL` cuando `IsPersonal = 1` y `DomainName IS NOT NULL` cuando `IsPersonal = 0`.
- [x] CA-5: `AzureDevOpsPat` permanece nullable y sin valor en el MVP; no se añade cifrado en esta HU.
- [x] CA-6: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-002 y respuesta a las preguntas bloqueantes de HU-00.1.
- **Bloquea**: TASK-004.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.1-identidad-acceso/spec.md`

### Notas de Implementación

> Usar Fluent API. Mapear `CreatedAt` como requerido con default SQL `SYSUTCDATETIME()`. Las FK usan `DeleteBehavior.NoAction`; los borrados funcionales son lógicos.

## TASK-004: Generar migración de Identity

### Metadata

- **HU**: HU-00.1 — Persistencia de identidad y organizaciones
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ✅ Completada

### Objetivo

> Generar la migración manual de EF Core para el esquema aprobado de Organizations y Users.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddIdentitySchema.cs` | Infrastructure | Operaciones Up/Down del esquema Identity. |
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddIdentitySchema.Designer.cs` | Infrastructure | Metadatos generados de la migración. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs` | Reflejar el esquema Identity aprobado. |

### Criterios de Aceptación

- [x] CA-1: La migración crea las tablas, columnas, FK, índices filtrados y CHECK constraint aprobados en la spec revisada.
- [x] CA-2: `Down` revierte los objetos introducidos por la migración.
- [x] CA-3: No se ejecuta `Database.Migrate()` al arrancar la API; únicamente el pipeline de CI aplica la migración en SQL Server.
- [x] CA-4: `CreatedAt` queda `NOT NULL` con default `SYSUTCDATETIME()`.
- [x] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-003 y resolución de bloqueantes de HU-00.1.
- **Bloquea**: TASK-007, TASK-008, TASK-012, TASK-013, TASK-014, TASK-016.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.1-identidad-acceso/spec.md`

### Notas de Implementación

> Crear la migración con EF Core contra `MycroftDbContext`. No ejecutar la migración en un entorno real dentro de esta tarea. La spec debe estar formalmente validada antes de empezar.