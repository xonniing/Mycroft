# Tareas — HU-00.4 Persistencia de auditoría y logs técnicos

## Trazabilidad de criterios

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | TASK-017, TASK-018, TASK-019 |
| CA-2 | TASK-017, TASK-018, TASK-019 |
| CA-3 | TASK-018, TASK-019 |
| CA-4 | TASK-017, TASK-018, TASK-019 |
| CA-5 | TASK-017, TASK-018, TASK-019, TASK-020 |


> **Estado de planificación**: Spec validada por el PO el 2026-10-15. Iniciar implementación solo cuando clarifier-report.md no tenga bloqueantes.
>
> **Advertencia de contexto**: no existen `.github/context/database.md` ni `.github/context/dependency-injection.md`; sí está disponible `.github/context/database/DB_Module_CrossCutting.md`. No se proponen servicios/repositorios, por lo que no aplica DI.

## TASK-017: Crear entidades de auditoría y telemetría

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ✅ Completada

### Objetivo

> Crear UserActionLog y SystemLog con las propiedades del contrato canónico aprobado en el diccionario Cross-Cutting.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Domain/Entities/CrossCutting/UserActionLog.cs` | Domain | Propiedades de auditoría de negocio. |
| `Mycroft.Server/Domain/Entities/CrossCutting/SystemLog.cs` | Domain | Propiedades de telemetría técnica. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| Ninguno | Crear entidades Domain a partir del contrato aprobado. |

### Criterios de Aceptación

- [x] CA-1: Las propiedades reflejan exactamente el contrato canónico acordado para cada tabla.
- [x] CA-2: `UserActionLog.TaskId` no tiene navegación ni FK a Task; el diccionario exige conservar la auditoría tras purga.
- [x] CA-3: `UserActionLog` usa `OrganizationId` y `TaskSnapshot`, conforme al diccionario Cross-Cutting aprobado por el PO.
- [x] CA-4: `TaskSnapshot` contiene JSON v1 con `schemaVersion`, `title`, `description` nullable y `attachmentNames`; los campos de auditoría se almacenan en sus columnas.
- [x] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: `HU-00.1/TASK-002` (entidades Organization y User, completada), validación de la spec y clarifier-report.md sin bloqueantes.
- **Bloquea**: TASK-018.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> El enforcement append-only se configura en TASK-020; esta tarea de Domain no añade mecanismos de seguridad de base de datos.

## TASK-018: Configurar persistencia Cross-Cutting

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: ✅ Completada

### Objetivo

> Configurar UserActionLogs y SystemLogs con Fluent API, índices y relaciones aprobados.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/UserActionLogConfiguration.cs` | Infrastructure | Mapeo e índice de auditoría. |
| `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/SystemLogConfiguration.cs` | Infrastructure | Mapeo e índices de telemetría. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs` | Añadir DbSets de UserActionLog y SystemLog. |

### Criterios de Aceptación

- [x] CA-1: Se mapean los campos, tipos, nulabilidad y defaults `SYSUTCDATETIME()` del contrato canónico aprobado.
- [x] CA-2: Se crean `IDX_UserActionLogs_Tenant_Task`, `IDX_SystemLogs_Level_Date` e `IDX_SystemLogs_TraceId` con columnas y orden aprobados.
- [x] CA-3: No se crea FK para `UserActionLogs.TaskId` ni para `SystemLogs.OrganizationId`; se mapean las FK de `UserActionLogs.UserId` y `UserActionLogs.OrganizationId`.
- [x] CA-4: La configuración EF no simula permisos append-only; TASK-020 gestiona el provisioning SQL fuera de EF Core.
- [x] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: `HU-00.1/TASK-003` (configuración de Users/Organizations, completada), TASK-017 y validación formal de la spec.
- **Bloquea**: TASK-019.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> Las tablas son append-only. El PO aprobó enforcement mediante permisos de la identidad SQL compartida; el provisioning se realiza fuera de EF Core en TASK-020.

## TASK-019: Generar migración Cross-Cutting

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ✅ Completada

### Objetivo

> Generar y revisar la migración para las tablas e índices de auditoría y telemetría aprobados; CI la aplica automáticamente al entorno de despliegue y el desarrollador puede aplicarla manualmente a SQL Server local.

### Archivos a Crear

| Archivo | Capa | Descripción |
|---------|------|-------------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCrossCuttingSchema.cs` | Infrastructure | Operaciones Up/Down de Cross-Cutting. |
| `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddCrossCuttingSchema.Designer.cs` | Infrastructure | Metadatos generados. |

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs` | Reflejar el esquema acumulado aprobado. |

### Criterios de Aceptación

- [x] CA-1: La migración incorpora únicamente los contratos, índices, defaults `SYSUTCDATETIME()` y FK aprobados; no crea FK para `UserActionLogs.TaskId` ni `SystemLogs.OrganizationId`.
- [x] CA-2: `Down` revierte solo las tablas/índices Cross-Cutting.
- [x] CA-3: No se aplican migraciones automáticamente al iniciar la API.
- [x] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-018, `HU-00.1/TASK-004`, `HU-00.2/TASK-009`, `HU-00.3/EP00-HU003-T22` y validación formal de la spec de HU-00.4.
- **Bloquea**: Ninguna.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> La migración se genera contra el único `MycroftDbContext` y se revisa como artefacto. GitHub Actions la aplica automáticamente a Azure SQL; el desarrollador puede aplicarla manualmente a SQL Server local. No añadir auto-migración al iniciar la API.

## TASK-020: Provisionar permisos append-only para identidad compartida

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Deployment / Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: ⏸ Bloqueada por entorno objetivo

### Objetivo

> Configurar los permisos append-only de la identidad SQL compartida por la aplicación runtime y las migraciones CI.

### Archivos a Modificar

| Archivo | Cambio |
|---------|--------|
| `.github/workflows/deploy-aca.yml` | Usar `MYCROFT_CONNECTION_STRING` tanto para EF como para la conexión runtime. |

### Configuración Operativa

- Provisionar únicamente el secreto `MYCROFT_CONNECTION_STRING`; no versionar su valor.
- Configurar una identidad SQL compartida por runtime y CI, con los permisos necesarios para ejecutar migraciones y lectura/inserción en `UserActionLogs` y `SystemLogs`, sin permisos efectivos de `UPDATE` ni `DELETE` sobre estas tablas.
- El provisioning se ejecuta fuera de las migraciones EF y no se añade al arranque de la API.

### Criterios de Aceptación

- [x] El workflow de migraciones y la Container App usan `MYCROFT_CONNECTION_STRING`.
- [x] Runtime y CI se autentican con la misma identidad SQL.
- [ ] Los permisos efectivos de la identidad compartida permiten lectura/inserción y no permiten `UPDATE` ni `DELETE` en ambas tablas.
- [ ] Se verifica que los permisos están provisionados en el entorno objetivo antes de desplegar la versión que use estas tablas.
- [x] No se guardan secretos en el repositorio, las migraciones ni archivos `appsettings*.json`.

### Dependencias

- **Requiere completar antes**: TASK-019 y disponer de las tablas Cross-Cutting en el entorno objetivo.
- **Bloquea**: Despliegue de la versión que use estas tablas.

### Notas

> La configuración concreta de permisos pertenece al entorno de base de datos/despliegue. La identidad compartida reduce el aislamiento entre runtime y CI; se acepta para el alcance universitario del proyecto. No se incorporan `GRANT`/`DENY` a la migración del esquema.