# Tareas — HU-00.4 Persistencia de auditoría y logs técnicos

## Trazabilidad de criterios

| Criterio de la spec | Tareas |
|---|---|
| CA-1 | TASK-017, TASK-018, TASK-019 |
| CA-2 | TASK-017, TASK-018, TASK-019 |
| CA-3 | TASK-018, TASK-019 |
| CA-4 | TASK-017, TASK-018, TASK-019 |
| CA-5 | TASK-017, TASK-018, TASK-019 |


> **Estado de planificación**: Borrador. La spec no está validada. No iniciar implementación hasta responder los bloqueantes y obtener clarifier-report.md sin bloqueantes.
>
> **Advertencia de contexto**: no existen `.github/context/database.md` ni `.github/context/dependency-injection.md`; sí está disponible `.github/context/database/DB_Module_CrossCutting.md`. No se proponen servicios/repositorios, por lo que no aplica DI.

## TASK-017: Crear entidades de auditoría y telemetría

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Domain
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Crear UserActionLog y SystemLog según el esquema candidato, sin elegir entre los contratos contradictorios del diccionario y RF06.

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

- [ ] CA-1: Las propiedades reflejan exactamente el contrato canónico acordado para cada tabla.
- [ ] CA-2: `UserActionLog.TaskId` no tiene navegación/FK a Task si se conserva el requisito de retención tras purga.
- [ ] CA-3: No se escoge `OrganizationId` frente a `CustomerId` ni `TaskSnapshot` frente a campos separados antes de la respuesta del PO.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-016 y respuesta a preguntas bloqueantes de HU-00.4.
- **Bloquea**: TASK-018.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> El requisito append-only no queda satisfecho solo con estas entidades; su mecanismo se define tras aclaración y no se añaden mecanismos de seguridad de BD por suposición.

## TASK-018: Configurar persistencia Cross-Cutting

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 3
- **Estado**: 🔲 Pendiente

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

- [ ] CA-1: Se mapean los campos, tipos y nulabilidad del contrato canónico aprobado.
- [ ] CA-2: Se crean `IDX_UserActionLogs_Tenant_Task`, `IDX_SystemLogs_Level_Date` e `IDX_SystemLogs_TraceId` con columnas y orden aprobados.
- [ ] CA-3: No se crea FK para TaskId; la FK de SystemLogs.OrganizationId se añade solo si se confirma.
- [ ] CA-4: La configuración no simula permisos append-only que deban gestionarse fuera de EF Core.
- [ ] CA-5: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-001, TASK-017, TASK-004 y respuesta a bloqueantes de HU-00.4.
- **Bloquea**: TASK-019.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> Las tablas son append-only según el diccionario; el mecanismo para impedir UPDATE/DELETE requiere decisión explícita sobre permisos SQL o controles de aplicación/despliegue.

## TASK-019: Generar migración Cross-Cutting

### Metadata

- **HU**: HU-00.4 — Persistencia de auditoría y logs técnicos
- **Épica**: EP00 — Base de datos y persistencia
- **Capa**: Infrastructure
- **Tipo Azure DevOps**: Task
- **Story Points**: 2
- **Estado**: 🔲 Pendiente

### Objetivo

> Generar y revisar la migración para las tablas e índices de auditoría y telemetría aprobados; solo CI la aplica.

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

- [ ] CA-1: La migración incorpora únicamente los contratos, índices y FK aprobados.
- [ ] CA-2: `Down` revierte solo las tablas/índices Cross-Cutting.
- [ ] CA-3: No se aplican migraciones automáticamente al iniciar la API.
- [ ] CA-4: `dotnet build Mycroft.slnx` termina sin errores.

### Dependencias

- **Requiere completar antes**: TASK-018, `HU-00.1/TASK-004`, `HU-00.2/TASK-009`, `HU-00.3/EP00-HU003-T22` y resolución de bloqueantes HU-00.4.
- **Bloquea**: Ninguna.

### Contexto Técnico Requerido

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.4-auditoria-logs/spec.md`

### Notas de Implementación

> La migración se genera contra el único `MycroftDbContext` y se revisa como artefacto; solo el pipeline de CI puede aplicarla. No ejecutar comandos locales para aplicar migraciones ni añadir auto-migración al iniciar la API.