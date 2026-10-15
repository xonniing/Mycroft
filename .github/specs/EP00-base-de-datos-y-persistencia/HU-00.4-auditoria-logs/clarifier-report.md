# Informe de Coherencia — HU-00.4

## Resumen Ejecutivo
- Estado general: ⚠️ Sin bloqueantes; quedan advertencias documentales y operativas.
- Bloqueantes encontrados: 0
- Advertencias encontradas: 5
- TASK-017 puede empezar: ✅ Sí, sujeto a sus dependencias ya declaradas.
- Revisión realizada el 2026-10-15 conforme a `.github/agents/clarifier.md`.

## Fuentes Revisadas
- `.github/agents/clarifier.md`, `.github/copilot-instructions.md`.
- `spec.md`, `tasks.md` y este informe de HU-00.4.
- Contextos disponibles: `.github/context/architecture.md`, `.github/context/coding-standards.md` y `.github/context/database/DB_Module_CrossCutting.md`.
- `.github/docs/functional-requirement/RF06_Audit_Logs.md` y `.github/docs/Index_Mycroft.md`.
- Para comprobar el contrato que consume TASK-017: entidades existentes `User`, `Organization` y `Task`, y `.github/context/database/DB_Module_Workspace.md`.
- No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se registra en advertencias, sin asumir su contenido.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ La spec ya no está en borrador: indica **Validada por PO el 2026-10-15**, registra esa aprobación en precondiciones y notas, y elimina la validación formal como dependencia pendiente.
- ✅ Todos los criterios de la spec están trazados: CA-1 y CA-2 a TASK-017/018/019; CA-3 a TASK-018/019; CA-4 a TASK-017/018/019; CA-5 a TASK-017/018/019/020.
- ✅ El alcance se distribuye coherentemente: TASK-017 entidades; TASK-018 configuración EF, DbSets, índices y relaciones; TASK-019 migración; TASK-020 provisioning operativo append-only.
- ✅ Las tareas siguen pendientes de ejecución, lo cual es coherente con el estado de planificación y no contradice la validación de la spec.

### Arquitectura Backend y TASK-017
- ✅ TASK-017 solo añade entidades en Domain. No incorpora dependencia de Infrastructure/EF, acceso a datos, servicios, repositorios, controladores ni registros DI; estos últimos no aplican a esta tarea.
- ✅ Las columnas requeridas pueden expresarse mediante propiedades escalares del contrato: `Guid`/`Guid?`, cadenas y fecha. El contexto fija `TaskSnapshot` como JSON versionado almacenado en `NVARCHAR(MAX)`; su forma serializada está suficientemente definida para iniciar la entidad sin introducir una dependencia de infraestructura.
- ✅ `UserActionLog.TaskId` carece de navegación/FK estricta, conservando auditoría tras purga. `UserActionLog.OrganizationId` es requerido y `UserId` nullable. `SystemLog.OrganizationId` es nullable y sin FK.
- ✅ No se requiere que TASK-017 cree relaciones de navegación con `Task`, `User` u `Organization`; las claves escalares y sus constraints se configuran después en Infrastructure. Las entidades existentes usan GUID para sus identificadores.
- ✅ No se detecta violación de capas ni ciclo de dependencias. La tarea no requiere migración propia; esta corresponde a TASK-019 después de TASK-018.
- ✅ TASK-017 puede comenzar al estar satisfechos los prerrequisitos que declara (`HU-00.1/TASK-002` completada y spec validada). La regla de no iniciar con bloqueantes queda satisfecha con cero bloqueantes.

### Acceso a Datos, EF Core y contrato persistente
- ✅ TASK-018 conserva el único `MycroftDbContext`, añade sus DbSets y configura Fluent API en `Infrastructure/Persistence/Configurations/CrossCutting/`.
- ✅ TASK-019 genera migración, Designer y snapshot; limita `Down` al esquema Cross-Cutting y prohíbe aplicar migraciones desde el arranque de la API. La aplicación queda a cargo de CI.
- ✅ EF Core es el mecanismo pertinente para mapeo, constraints e índices; no hay consulta que requiera Dapper en este alcance. No se accede al DbContext desde Controllers ni se omiten repositorios en flujos de aplicación: la HU solo define esquema.
- ✅ Se reflejan `SYSUTCDATETIME()`, los tres índices y las FK aprobadas. No se crea FK para `UserActionLogs.TaskId` ni para `SystemLogs.OrganizationId`.
- ✅ `TaskSnapshot` es JSON v1 con `schemaVersion`, `title`, `description` nullable y `attachmentNames`; los otros campos de auditoría quedan en columnas.
- ✅ La decisión vigente es una misma identidad SQL y `MYCROFT_CONNECTION_STRING` para runtime y migraciones, con lectura/inserción y sin permisos efectivos `UPDATE`/`DELETE` en ambas tablas. La provisión ocurre fuera de EF y no al iniciar la API.

### RF06, índice, frontend y convenciones
- ✅ RF06 asigna a la futura HU de RF05 la inserción durante el borrado lógico, en la misma transacción y evitando duplicados. La spec excluye esa conducta de HU-00.4; no falta una tarea de evento en el alcance de persistencia de esta HU.
- ✅ `.github/docs/Index_Mycroft.md` clasifica RF06 como Auditoría de Cambios.
- ✅ No aplica frontend: no se crean componentes, hooks, servicios ni tipos de cliente.
- ✅ Los nombres y ubicaciones propuestas para entidades, configuraciones y migración son coherentes con las convenciones disponibles. No hay DTOs de entrada ni API; validadores, mappers de contrato, Swagger y JSDoc no aplican.

## Advertencias ⚠️
1. ⚠️ **Contextos prescritos ausentes:** no se pudieron consultar `database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`. La revisión cubrió todos los contextos existentes pertinentes y no presume el contenido de los ausentes.
2. ⚠️ **Texto de permisos obsoleto:** Cross-Cutting aún menciona verificar permisos de “ambas identidades”, y la nota de implementación de TASK-018 presenta como pendiente decidir el mecanismo. Esto contradice la decisión formal vigente de identidad compartida y provisioning externo a EF. No bloquea TASK-017, pero conviene alinear esos textos en una revisión documental futura.
3. ⚠️ **Riesgo residual aceptado:** compartir identidad entre runtime y CI reduce el aislamiento y asocia los privilegios de migración al mismo principal. La decisión está aprobada; TASK-020 deberá verificar que el principal no tenga `UPDATE`/`DELETE` efectivos sobre las tablas de logs.
4. ⚠️ **Verificación de entorno pendiente:** la spec y las tareas definen los permisos requeridos, pero la evidencia de permisos efectivos solo puede obtenerse al ejecutar TASK-020 en el entorno objetivo. Es un gate previo al despliegue que consume las tablas, no un prerrequisito para TASK-017.
5. ⚠️ **Cobertura automatizada no especificada:** no hay tarea explícita de pruebas automatizadas para el modelo/configuración/esquema; las tareas sí exigen build y revisión de migración. No bloquea la creación de entidades en TASK-017.

## Bloqueantes ❌
- Ninguno. No queda bloqueo arquitectónico ni contractual para TASK-017.

## Preguntas ❓
- No quedan preguntas abiertas que impidan esta HU. El contrato canónico, JSON v1, nulabilidad/FK de `SystemLogs.OrganizationId`, identidad compartida, enforcement append-only y asignación del evento de borrado a la futura HU de RF05 están decididos.

**Acción requerida**: puede iniciarse TASK-017. Mantener el contrato aprobado; completar la configuración, migración y verificación de permisos en las tareas posteriores antes de desplegar una versión que utilice estas tablas.
