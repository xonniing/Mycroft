# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_CrossCutting.md`; `.github/docs/functional-requirement/RF06_Audit_Logs.md`; referencias a RF03/RF05 en el diccionario
- **Fecha**: 2026-10-12
- **Estado**: Borrador

---

## HU-00.4 — Persistencia de auditoría y logs técnicos

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir el esquema persistente de auditoría de negocio y telemetría técnica para conservar la trazabilidad descrita en el diccionario Cross-Cutting.

### Precondiciones

- [x] Está disponible el diccionario Cross-Cutting.
- [ ] Deben resolverse las diferencias de estructura con RF06 y la política de inmutabilidad antes de implementar.

### Flujo Principal

1. Definir `UserActionLog` y `SystemLog` según las columnas documentadas.
2. Configurar claves, nulabilidad, valores por defecto e índices especificados.
3. Generar una migración EF Core para el esquema aprobado.
4. Verificar que las tablas conservan la separación entre auditoría de negocio y telemetría técnica.

### Flujos Alternativos

**FA-1: Acción ejecutada por un proceso del sistema**
1. `UserActionLogs.UserId` admite NULL para acciones ejecutadas por un Worker.
2. `SystemLogs.OrganizationId` admite NULL si el error no ocurrió en el contexto de un cliente.

### Flujos de Error

**FE-1: Intento de alterar un log existente**
1. Se intenta actualizar o eliminar un registro de auditoría o telemetría.
2. La documentación establece comportamiento append-only, pero el mecanismo para hacerlo cumplir queda pendiente de decisión.

### Criterios de Aceptación

- [ ] CA-1: `UserActionLogs` contiene `Id UNIQUEIDENTIFIER` PK; `UserId UNIQUEIDENTIFIER` FK nullable; `TaskId UNIQUEIDENTIFIER` requerido sin FK estricta; `OrganizationId UNIQUEIDENTIFIER` FK requerido; `ActionType NVARCHAR(50)` requerido; `TaskSnapshot NVARCHAR(MAX)` requerido; y `CreatedAt DATETIME2` requerido con default UTC.
- [ ] CA-2: `SystemLogs` contiene `Id UNIQUEIDENTIFIER` PK; `Level NVARCHAR(20)`, `Source NVARCHAR(50)` y `Message NVARCHAR(MAX)` requeridos; `ExceptionDetails NVARCHAR(MAX)` y `TraceId NVARCHAR(100)` nullable; `OrganizationId UNIQUEIDENTIFIER` nullable; y `CreatedAt DATETIME2` requerido con default UTC.
- [ ] CA-3: Se crean `IDX_UserActionLogs_Tenant_Task` sobre `(OrganizationId, TaskId, CreatedAt DESC)`, `IDX_SystemLogs_Level_Date` sobre `(Level, CreatedAt DESC)` e `IDX_SystemLogs_TraceId` sobre `TraceId`.
- [ ] CA-4: `UserActionLogs.TaskId` no tiene FK estricta, según el diccionario, para permitir conservar el log aunque la tarea sea purgada.
- [ ] CA-5: La estructura no se modifica para coincidir con RF06 hasta que el PO resuelva el conflicto; el requisito de append-only no se considera satisfecho por una migración de esquema por sí sola.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: HU-00.1 para `Users` y `Organizations`; HU-00.2 para la definición de `Tasks`.
- Bloqueada por: contradicción entre la estructura `UserActionLogs` del diccionario y la de RF06, y por concretar cómo hacer cumplir append-only.

### Notas del PO

> El diccionario Cross-Cutting es la fuente del esquema candidato. RF06 presenta una estructura alternativa para auditoría de tareas; la discrepancia se conserva explícitamente como bloqueante.

### Esquema documentado

| Tabla | Campos y restricciones |
|---|---|
| UserActionLogs | `Id UNIQUEIDENTIFIER` PK; `UserId UNIQUEIDENTIFIER` FK NULL; `TaskId UNIQUEIDENTIFIER` NOT NULL, sin FK estricta; `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `ActionType NVARCHAR(50)` NOT NULL; `TaskSnapshot NVARCHAR(MAX)` NOT NULL; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. |
| SystemLogs | `Id UNIQUEIDENTIFIER` PK; `Level NVARCHAR(20)` NOT NULL; `Source NVARCHAR(50)` NOT NULL; `Message NVARCHAR(MAX)` NOT NULL; `ExceptionDetails NVARCHAR(MAX)` NULL; `TraceId NVARCHAR(100)` NULL; `OrganizationId UNIQUEIDENTIFIER` NULL; `CreatedAt DATETIME2` NOT NULL DEFAULT UTC. |

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-00.4 | El diccionario exige que la aplicación no tenga permisos UPDATE/DELETE sobre estas tablas, pero no determina si los permisos de base de datos forman parte de la migración o del despliegue. | ❓ Pendiente |
| 2 | HU-00.4 | `TaskSnapshot` debe contener título, descripción y nombres de adjuntos, pero no se define su estructura/serialización. | ❓ Pendiente |
| 3 | HU-00.4 | `SystemLogs.OrganizationId` es nullable, pero el diccionario no indica si debe tener FK a Organizations. | ❓ Pendiente |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.4 | RF06 describe `LogId`, `TaskTitle`, `TaskDescription` y `ActionDate`; el diccionario define `Id`, `TaskSnapshot` y `CreatedAt`. RF06 también exige `CustomerId`, mientras el diccionario usa `OrganizationId`. | 🔴 Bloqueante |
| 2 | HU-00.4 | RF06 exige registrar el borrado lógico de una tarea, pero no concreta cómo se dispara la inserción ni cómo se garantiza una sola captura; eso excede el esquema de tablas. | 🟡 Menor |
| 3 | HU-00.4 | El índice maestro identifica RF06 como Time Tracking, pero el documento RF06 y el diccionario Cross-Cutting lo usan para auditoría. | 🔴 Bloqueante |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| 1 | ¿Qué estructura es canónica para `UserActionLogs`: `TaskSnapshot`/`CreatedAt` del diccionario o `TaskTitle`/`TaskDescription`/`ActionDate` de RF06? | — | — |
| 2 | ¿La columna de tenant se llama `OrganizationId` o `CustomerId` en el contrato canónico? | — | — |
| 3 | ¿Cómo se implementan y despliegan las restricciones append-only: permisos SQL, política de aplicación u otro mecanismo? | — | — |
| 4 | ¿Cuál es el formato de `TaskSnapshot` y qué debe conservar exactamente? | — | — |
| 5 | ¿`SystemLogs.OrganizationId` debe tener FK a Organizations? | — | — |
| 6 | ¿Cuál es la asignación correcta de RF06 en el índice maestro: auditoría o Time Tracking? | — | — |