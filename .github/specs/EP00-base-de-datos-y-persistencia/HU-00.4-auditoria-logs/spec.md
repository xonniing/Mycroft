# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_CrossCutting.md`; `.github/docs/functional-requirement/RF06_Audit_Logs.md`; referencias a RF03/RF05 en el diccionario
- **Fecha**: 2026-10-12
- **Estado**: Validada por PO el 2026-10-15

---

## HU-00.4 — Persistencia de auditoría y logs técnicos

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir el esquema persistente de auditoría de negocio y telemetría técnica para conservar la trazabilidad descrita en el diccionario Cross-Cutting.

### Precondiciones

- [x] Está disponible el diccionario Cross-Cutting.
- [x] El PO confirmó el diccionario Cross-Cutting como contrato canónico de persistencia frente al esquema técnico previo de RF06.
- [x] El PO aprobó el enforcement append-only con una identidad SQL compartida para runtime y migraciones, el formato JSON versionado de `TaskSnapshot` y la ausencia de FK en `SystemLogs.OrganizationId`.
- [x] El PO validó formalmente esta spec el 2026-10-15.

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

- [ ] CA-1: `UserActionLogs` contiene `Id UNIQUEIDENTIFIER` PK; `UserId UNIQUEIDENTIFIER` FK nullable; `TaskId UNIQUEIDENTIFIER` requerido sin FK estricta; `OrganizationId UNIQUEIDENTIFIER` FK requerido; `ActionType NVARCHAR(50)` requerido; `TaskSnapshot NVARCHAR(MAX)` requerido; y `CreatedAt DATETIME2` requerido con default `SYSUTCDATETIME()`.
- [ ] CA-2: `SystemLogs` contiene `Id UNIQUEIDENTIFIER` PK; `Level NVARCHAR(20)`, `Source NVARCHAR(50)` y `Message NVARCHAR(MAX)` requeridos; `ExceptionDetails NVARCHAR(MAX)` y `TraceId NVARCHAR(100)` nullable; `OrganizationId UNIQUEIDENTIFIER` nullable y sin FK a `Organizations`; y `CreatedAt DATETIME2` requerido con default `SYSUTCDATETIME()`.
- [ ] CA-3: Se crean `IDX_UserActionLogs_Tenant_Task` sobre `(OrganizationId, TaskId, CreatedAt DESC)`, `IDX_SystemLogs_Level_Date` sobre `(Level, CreatedAt DESC)` e `IDX_SystemLogs_TraceId` sobre `TraceId`.
- [ ] CA-4: `UserActionLogs.TaskId` no tiene FK estricta, según el diccionario, para permitir conservar el log aunque la tarea sea purgada.
- [ ] CA-5: El esquema sigue el diccionario Cross-Cutting. `TaskSnapshot` es JSON con `schemaVersion = 1`, `title`, `description` nullable y `attachmentNames` como lista de nombres originales; los demás datos de auditoría permanecen en sus columnas. La misma identidad SQL se usa en runtime y para migraciones CI; tiene lectura e inserción, sin permisos efectivos `UPDATE`/`DELETE` sobre los logs. El provisioning de permisos se configura fuera de la migración EF y no se aplica al iniciar la API.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: HU-00.1 para `Users` y `Organizations`; HU-00.2 para la definición de `Tasks`.
- Bloqueada por: validación formal de esta spec.
- Fuera de alcance de HU-00.4: insertar el log automáticamente durante el borrado lógico pertenece a la HU que implemente RF05; esa HU debe hacerlo en la misma transacción y evitar duplicados.

### Notas del PO

> Decisiones aprobadas por el PO (2026-10-15): el diccionario Cross-Cutting es el contrato canónico; `TaskSnapshot` usa el JSON versionado de CA-5; `SystemLogs.OrganizationId` no tiene FK; runtime y migraciones CI usan la misma identidad SQL, sin permisos `UPDATE`/`DELETE` sobre logs. El evento funcional de RF06 se asigna a la HU que implemente RF05. `Index_Mycroft.md` ya clasifica RF06 como Auditoría de Cambios.
>
> Validación formal del PO: esta especificación queda aprobada para implementación el 2026-10-15.

### Esquema documentado

| Tabla | Campos y restricciones |
|---|---|
| UserActionLogs | `Id UNIQUEIDENTIFIER` PK; `UserId UNIQUEIDENTIFIER` FK NULL; `TaskId UNIQUEIDENTIFIER` NOT NULL, sin FK estricta; `OrganizationId UNIQUEIDENTIFIER` FK NOT NULL; `ActionType NVARCHAR(50)` NOT NULL; `TaskSnapshot NVARCHAR(MAX)` NOT NULL, JSON v1; `CreatedAt DATETIME2` NOT NULL DEFAULT `SYSUTCDATETIME()`. |
| SystemLogs | `Id UNIQUEIDENTIFIER` PK; `Level NVARCHAR(20)` NOT NULL; `Source NVARCHAR(50)` NOT NULL; `Message NVARCHAR(MAX)` NOT NULL; `ExceptionDetails NVARCHAR(MAX)` NULL; `TraceId NVARCHAR(100)` NULL; `OrganizationId UNIQUEIDENTIFIER` NULL, sin FK; `CreatedAt DATETIME2` NOT NULL DEFAULT `SYSUTCDATETIME()`. |

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-00.4 | La configuración y verificación de los permisos SQL depende del provisioning de los entornos de despliegue; no forma parte de la migración EF. | ✅ Resuelta: tarea operativa TASK-020 con identidad compartida. |
| 2 | HU-00.4 | `TaskSnapshot` debe contener título, descripción y nombres de adjuntos; el PO aprobó el formato JSON versionado. | ✅ Resuelta: contrato de CA-5. |
| 3 | HU-00.4 | `SystemLogs.OrganizationId` es nullable; el diccionario no lo declara FK. | ✅ Resuelta: queda sin FK. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.4 | RF06 requiere insertar el registro al procesar un borrado lógico; el comportamiento se asigna a la HU que implemente RF05 y queda fuera de esta HU de esquema. | 🟡 Menor |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| 1 | ¿Qué estructura es canónica para `UserActionLogs`: `TaskSnapshot`/`CreatedAt` del diccionario o `TaskTitle`/`TaskDescription`/`ActionDate` de RF06? | El diccionario Cross-Cutting es el contrato canónico. | 2026-10-15 |
| 2 | ¿La columna de tenant se llama `OrganizationId` o `CustomerId` en el contrato canónico? | `OrganizationId`, según el diccionario Cross-Cutting. | 2026-10-15 |
| 3 | ¿Cómo se implementan y despliegan las restricciones append-only: permisos SQL, política de aplicación u otro mecanismo? | La identidad compartida tendrá lectura/inserción sin `UPDATE`/`DELETE` sobre logs. El provisioning se gestiona fuera de EF. | 2026-10-15 |
| 4 | ¿Cuál es el formato de `TaskSnapshot` y qué debe conservar exactamente? | JSON v1 con `schemaVersion`, `title`, `description` nullable y `attachmentNames`; campos de auditoría permanecen en columnas. | 2026-10-15 |
| 5 | ¿`SystemLogs.OrganizationId` debe tener FK a Organizations? | No; queda nullable y sin FK. | 2026-10-15 |
| 6 | ¿Cuál es la asignación correcta de RF06 en el índice maestro: auditoría o Time Tracking? | Auditoría de Cambios, según `Index_Mycroft.md`. | 2026-10-15 |