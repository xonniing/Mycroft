# HU-02.5 — Papelera, restauración y purgado de tareas

## Resumen
- Total de tareas: 8
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 16
- Archivos a modificar: 6
- Estimación total: 8-16 horas
- Política aprobada: solo el creador restaura sus tareas; Manager/Admin no restaura tareas ajenas.
- Decisiones técnicas cerradas: el evento `SOFT_DELETE` se escribe en la misma transacción que el borrado lógico y su auditoría, mediante el append común de HU-02.2; el worker usa `sp_getapplock` exclusivo por invocación/lote; las rutas y respuestas HTTP de listar, borrar y restaurar están fijadas en T08.
- Pendiente de ejecución: implementar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por Dapper y EF Core conforme a HU-02.3-T05/T04.
- El manejo de archivos queda fuera del MVP; se conservan los IDs de las tareas restantes para no invalidar referencias existentes.
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar diccionarios disponibles y arquitectura/coding standards.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.5-T01, EP02-HU02.5-T03, EP02-HU02.5-T08, EP02-HU02.5-T10 |
| CA-2, CA-3, CA-4, CA-8, CA-9 | EP02-HU02.5-T01, EP02-HU02.5-T02, EP02-HU02.5-T03, EP02-HU02.5-T04, EP02-HU02.5-T07, EP02-HU02.5-T08, EP02-HU02.5-T09, EP02-HU02.5-T10 |
| CA-10 | EP02-HU02.5-T04 |
| CA-5, CA-6 | EP02-HU02.5-T03 |
| CA-7 | EP02-HU02.5-T07 |
| HU-02.2 CA-6, CA-8 | EP02-HU02.5-T03 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.5-T01] [Refactorización] Encapsular borrado lógico y restauración en Task

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T01, EP02-HU02.6-T01 (secuencia para cambios concurrentes de `Task.cs`)  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Crear: `Mycroft.Server/Domain/Repositories/ITaskTrashRepository.cs`

**Descripción**:
Agregar operaciones de dominio para marcar borrado y restaurar preservando DeletedAt/IsDeleted coherentes, y el contrato de repositorio mínimo. Restaurar está permitido solo al creador; no ampliar a Manager/Admin.

**Criterios de aceptación**:
- [x] El borrado lógico fija IsDeleted y DeletedAt sin eliminar la entidad.
- [x] Restaurar limpia IsDeleted/DeletedAt solo si no venció el plazo.
- [x] La entidad rechaza restaurar un registro que excede 30 días.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF05_Trash_Management.md`

## Application

### [EP02-HU02.5-T02] [Creación] Definir permisos y casos de uso de papelera

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.5-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TrashTaskRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Tasks/TrashTaskResponse.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/ITaskTrashService.cs`
- Crear: `Mycroft.Server/Application/Services/Tasks/TaskTrashService.cs`
- Crear: `Mycroft.Server/Application/Validators/Tasks/TaskTrashRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Ports/Tasks/ITaskTrashReadRepository.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Definir los casos de uso de listar, borrar y restaurar con puertos separados para lectura y comandos. `TrashTaskResponse` representa cada elemento de la respuesta del listado y expone únicamente los campos aprobados por el PO. La restauración se limita exclusivamente al creador; el listado aplica explícitamente el OrganizationId derivado de sesión.

**Criterios de aceptación**:
- [x] Los contratos usan actor y organización de `ICurrentUser`.
- [x] La autorización de borrado distingue creador, Manager/Admin y usuario no autorizado.
- [x] Restaurar una tarea ajena se rechaza incluso para Manager/Admin.
- [x] Se rechaza restauración fuera del plazo de 30 días.
- [x] `TrashTaskResponse` contiene exactamente `Id` (`Guid`), `Title` (`string`) y `DeletedAt` (`DateTime` UTC); no incorpora otros campos.
- [x] El puerto de lectura de la papelera requiere OrganizationId y CancellationToken, devuelve elementos `TrashTaskResponse` y no depende de un global query filter.
- [x] Servicio/validator se registran manualmente.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.5-papelera-restauracion-purgado/spec.md`

## Infrastructure

### [EP02-HU02.5-T03] [Refactorización] Persistir borrado, restauración y auditoría

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.5-T01, EP02-HU02.5-T02, EP02-HU02.2-T09 (append EF Core del feed)
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-6, CA-9; HU-02.2 CA-6, CA-8
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskTrashRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Reutilizar: `Mycroft.Server/Domain/Entities/CrossCutting/UserActionLog.cs`
- Reutilizar: `Mycroft.Server/Infrastructure/Persistence/Configurations/CrossCutting/UserActionLogConfiguration.cs`

**Descripción**:
Persistir con EF Core el borrado lógico, el registro de auditoría `SOFT_DELETE` usando `TaskSnapshot` v1 sin cambios y el evento correspondiente del feed dedicado, todos en la misma transacción SQL. Al producir el evento, capturar el nombre visible actual del actor como snapshot del evento, sin depender de una consulta posterior de usuario. El evento del feed conserva los campos funcionales aprobados y se agrega mediante el append común de HU-02.2-T09; no se escribe el evento en `UserActionLogs` ni se amplía `TaskSnapshot`. Registrar `ITaskTrashRepository` → `TaskTrashRepository` manualmente en Infrastructure DI. La restauración no actualiza ni elimina registros append-only. El listado de papelera se implementa en el read repository Dapper de T04.

**Criterios de aceptación**:
- [x] Borrado lógico y `SOFT_DELETE` se confirman atómicamente.
- [x] El `TaskSnapshot` v1 especificado conserva el título del evento `SOFT_DELETE` aun si la tarea se purga; no se extiende ese snapshot a otros tipos de actividad.
- [x] El evento de feed conserva el nombre visible actual del actor como snapshot capturado al producirse y se agrega al almacenamiento append-only dedicado mediante T09, separado de `UserActionLogs`, en la misma transacción que el borrado lógico y el registro de auditoría; no depende de una consulta posterior de usuario.
- [x] Restauración no modifica los logs existentes.
- [x] Cada comando valida explícitamente OrganizationId y los permisos de borrado/restauración definidos en T02; no asume global filters.
- [x] Infrastructure DI registra explícitamente `ITaskTrashRepository` → `TaskTrashRepository`.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`

### [EP02-HU02.5-T04] [Creación] Leer papelera con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.5-T02, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-3, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskTrashReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el puerto de consulta de papelera con Dapper, proyectando las tareas eliminadas recuperables de todos los proyectos de la organización autenticada dentro de los 30 días. Cada consulta debe recibir y filtrar explícitamente `OrganizationId`, sin autorización por membresía de proyecto ni asumir global query filters. Reutilizar la fábrica Dapper de HU-02.3-T05 configurada con `ConnectionStrings:DefaultConnection`, la misma base SQL que EF Core; cada tecnología administra sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP, esta consulta no tiene objetivo TTFB <300 ms ni timeout de consulta a nivel de aplicación para forzar ese umbral; puede aplicar el timeout ya configurado para la base de datos/conexión. No se usa réplica ni una segunda cadena de lectura.

**Criterios de aceptación**:
- [x] La consulta parametriza OrganizationId y los demás valores; filtra por organización, `IsDeleted` y ventana UTC de 30 días (`DeletedAt` no anterior a UTC ahora menos 30 días), e incluye tareas de todos los proyectos de esa organización.
- [x] La proyección contiene únicamente `Id`, `Title` y `DeletedAt`, asignados a `TrashTaskResponse`; no incluye `projectName` ni otros campos.
- [x] La consulta usa Dapper y la fábrica T05 con `ConnectionStrings:DefaultConnection`, compartida con EF Core; no usa réplica ni una segunda cadena de lectura.
- [x] CA-3/CA-9 no queda bloqueado por la topología de lectura; se verifica que Dapper y EF Core usan efectivamente la misma configuración.
- [x] No se impone a esta consulta el objetivo TTFB <300 ms ni un timeout a nivel de aplicación para forzar ese umbral; puede aplicar el timeout configurado para la base de datos/conexión.
- [x] Infrastructure DI registra manualmente `ITaskTrashReadRepository` → `TaskTrashReadRepository`, sin assembly scanning.
- [x] Propaga `CancellationToken` y no modifica datos.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.5-papelera-restauracion-purgado/spec.md`

### [EP02-HU02.5-T07] [Creación] Ejecutar purgado diario tras 30 días con exclusión SQL

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.5-T03
**Criterios de aceptación cubiertos**: CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Services/TaskPurgeService.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskTrashRepository.cs`

**Descripción**:
Implementar el procesamiento diario por lotes de tareas con `DeletedAt` vencido por más de 30 días. Por la decisión PO del 2026-11-08, eliminar en orden las filas de `Attachments` asociadas a la tarea y a sus comentarios, `Comments`, `TimeEntries` y finalmente `Task`, respetando las FK `NO ACTION`. La eliminación de `TimeEntries` es una excepción de este purgado físico; no permite editarlas ni eliminarlas desde otros flujos. No eliminar archivos físicos ni registros append-only de auditoría/feed/transiciones, y no depender de storage. Adquirir por invocación/lote un `sp_getapplock` exclusivo con propietario de sesión y mantenerlo en la misma conexión/sesión SQL durante el lote; liberar el lock y la conexión al finalizarlo. Si no se adquiere, omitir esa ejecución. Revalidar la elegibilidad de cada tarea vencida dentro del lote y purgar cada tarea en una transacción corta, reintentable e idempotente ante fallos, usando esa misma sesión. Usar el repositorio indicado y registrar el worker manualmente. `HARD_PURGE` no es requisito. No aplicar migraciones ni purgar al arrancar la API.

**Criterios de aceptación**:
- [x] Cada invocación/lote adquiere `sp_getapplock` exclusivo con lock de sesión; la misma conexión/sesión se conserva durante el lote y el lock se libera al terminarlo. Si falla la adquisición, se omite la ejecución sin purgar.
- [x] La elegibilidad vencida se vuelve a validar dentro de cada lote y cada tarea se purga en una transacción corta, reintentable e idempotente ante fallos.
- [x] El worker procesa únicamente tareas vencidas mediante el repositorio indicado, sin invocar ni depender de storage.
- [x] Se eliminan filas dependientes de `Attachments`, `Comments` y `TimeEntries` antes de la tarea, sin eliminar archivos físicos ni registros append-only de auditoría/feed/transiciones; la eliminación de `TimeEntries` solo aplica a esta purga física.
- [x] El cumplimiento de esta HU no depende de generar un registro de auditoría `HARD_PURGE` al purgar físicamente una tarea.
- [x] El worker se registra explícitamente y no ejecuta `Database.Migrate()`.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/docs/functional-requirement/RF05_Trash_Management.md`

## Mycroft.Server

### [EP02-HU02.5-T08] [Creación] Exponer API de papelera

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.5-T02, EP02-HU02.5-T03, EP02-HU02.5-T04
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/TaskTrashController.cs`

**Descripción**:
Crear `TaskTrashController` con `[Route("api/v1/[controller]")]` y delegación a Application. Implementar los contratos acordados: `GET /api/v1/TaskTrash` → 200; `DELETE /api/v1/TaskTrash/{taskId}` → 204; `POST /api/v1/TaskTrash/{taskId}/restore` → 204. Devolver 403 por permisos insuficientes, 404 si la tarea no existe o no pertenece a la organización, y 409 si existe en la organización pero no es restaurable por vencimiento/estado. No crear endpoint de purge ni acceder a DbContext desde el controller.
Para `GET /api/v1/TaskTrash`, el 200 devuelve `{ "items": [{ "id": UUID, "title": string, "deletedAt": datetime UTC }] }`, exclusivamente con tareas aún recuperables dentro del plazo de 30 días y sin `projectName` ni otros campos.

**Criterios de aceptación**:
- [x] Borrado y restauración aplican permisos de servidor.
- [x] El acceso fuera de la organización no revela existencia de tarea.
- [x] Las tres acciones usan exactamente las rutas, verbos y respuestas 200/204 indicadas; no existe endpoint de purge.
- [x] La API devuelve 403 por permisos insuficientes, 404 para tarea inexistente o fuera de OrganizationId y 409 para tarea conocida en la organización no restaurable por plazo/estado.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Controllers/IdentityController.cs`

## Frontend

### [EP02-HU02.5-T10] [Creación] Crear cliente y página de papelera

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01, EP02-HU02.5-T08
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/services/taskTrashApi.ts`
- Crear: `mycroft.client/src/features/tasks/types/trashTaskDto.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useTaskTrash.ts`
- Crear: `mycroft.client/src/features/tasks/components/TaskTrashPage.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskTrashPage.css`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Implementar el cliente y la vista privada conforme al contrato de T08: listar con `GET /api/v1/TaskTrash` (200) y restaurar con `POST /api/v1/TaskTrash/{taskId}/restore` (204). Reflejar únicamente los estados HTTP definidos: 403, 404 y 409, con mensajes/recuperación adecuados; no inventar otros códigos. Mantener estados de carga/error/vacío y actualización de consultas relacionadas.
Consumir el body 200 `{ items: [{ id, title, deletedAt }] }`: usar `id` para identificar el elemento y la restauración, y renderizar `title` y `deletedAt` UTC, sin consumir ni mostrar otros campos.

**Criterios de aceptación**:
- [x] Solo se renderizan tareas devueltas por API para la sesión actual.
- [x] El listado consume `GET /api/v1/TaskTrash` y su respuesta 200 `{ items: [...] }`; cada elemento contiene únicamente `id` (UUID), `title` (string) y `deletedAt` (datetime UTC), sin `projectName` ni otros campos.
- [x] La UI renderiza el título y la fecha de eliminación de cada elemento recibido.
- [x] Restaurar consume `POST /api/v1/TaskTrash/{taskId}/restore`; la respuesta 204 actualiza la lista tras confirmación del servidor.
- [x] La UI maneja 403, 404 y 409 conforme a T08 y no interpreta otros status no definidos.
- [x] Si aparece un elemento obsoleto cuya fecha actual supera `deletedAt + 30 días`, la UI bloquea su restauración y no ofrece la acción de restaurar.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.5-papelera-restauracion-purgado/spec.md`
- `mycroft.client/src/App.tsx`

### [EP02-HU02.5-T09] [Refactorización] Integrar acciones de borrado y acceso a papelera

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T02, EP02-HU02.3-T10, EP02-HU02.5-T08
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.tsx`

**Descripción**:
Añadir acción de borrado con confirmación y un acceso a Papelera dentro de Tareas; consumir `DELETE /api/v1/TaskTrash/{taskId}` (204) y los errores 403/404 definidos en T08. Respetar permisos del servidor y no inferirlos exclusivamente en UI.

**Criterios de aceptación**:
- [x] La acción de borrar consume `DELETE /api/v1/TaskTrash/{taskId}` y refresca el grid solo tras la respuesta 204.
- [x] La UI maneja 403 y 404 según T08, sin inventar otros status HTTP.
- [x] Papelera es accesible desde la sección Tareas sin añadir una opción superior no aprobada.
- [x] Los errores de autorización y red se muestran con recuperación disponible.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.5-papelera-restauracion-purgado/spec.md`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
