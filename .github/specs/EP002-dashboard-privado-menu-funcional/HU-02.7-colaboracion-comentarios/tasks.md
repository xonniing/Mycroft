# HU-02.7 — Hilo de colaboración en tareas

## Resumen
- Total de tareas: 9
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 15
- Archivos a modificar: 4
- Estimación total: 9-18 horas, sin contar decisiones externas
- Decisión funcional PO (2026-11-06): solo la creación de comentario produce actividad; edición y borrado no. El evento debe satisfacer los campos visibles aprobados en HU-02.2. `CommentThread` se integra en la vista separada del historial aprobada en HU-02.6; no se crea otra pantalla/panel.
- Feed: T06 registra la creación de comentario en la misma transacción EF Core mediante el append común de HU-02.2-T09; no se generan eventos al editar o borrar.
- Los comentarios se presentan y editan como texto simple, sin interpretar Markdown ni formato enriquecido; el contenido no vacío admite hasta 255 caracteres y, si se persiste, usa `NVARCHAR(255)`.
- El alcance MVP queda limitado a comentarios y su actividad; el manejo de adjuntos queda fuera por decisión del PO.
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar DB CoreTracking/CrossCutting y arquitectura/coding standards. No hay global filters tenant.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.7-T05, EP02-HU02.7-T07, EP02-HU02.7-T08 |
| CA-2 | EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T07, EP02-HU02.7-T08 |
| CA-3 | EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T07 |
| CA-4 | EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T05, EP02-HU02.7-T07 |
| CA-5 | EP02-HU02.7-T06 |
| CA-6 | EP02-HU02.7-T01, EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T05, EP02-HU02.7-T07 |
| CA-7 | EP02-HU02.7-T05, EP02-HU02.7-T07 |
| CA-8 | EP02-HU02.7-T09 |
| CA-9 | EP02-HU02.7-T02, EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T07, EP02-HU02.7-T08 |
| HU-02.2 CA-6, CA-7, CA-8 | EP02-HU02.7-T06 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.7-T01] [Refactorización] Exigir OrganizationId en consulta de comentarios

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Repositories/ICommentRepository.cs`

**Descripción**:
Cambiar `GetByTaskIdAsync` para requerir TaskId y OrganizationId; esta consulta del repositorio EF se usa solo para carga/validación de comandos, no para el listado de la API. El listado cronológico usa exclusivamente `ICommentReadRepository` con Dapper. No existen global query filters ni se debe depender de ellos.

**Criterios de aceptación**:
- [ ] La firma exige OrganizationId y CancellationToken y el repositorio aplica ambos al cargar comentarios para comandos.
- [ ] La lectura de listado de API no usa este método EF ni duplica el query de Dapper.
- [ ] Domain no depende de Application/Infrastructure.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `Mycroft.Server/Domain/Repositories/ICommentRepository.cs`

## Application

### [EP02-HU02.7-T02] [Refactorización] Definir contratos y validadores de comentarios

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: Modelo Domain Comment existente
**Criterios de aceptación cubiertos**: CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Comments/CreateCommentRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Comments/UpdateCommentRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Comments/CommentResponse.cs`
- Crear: `Mycroft.Server/Application/Ports/Comments/ICommentReadRepository.cs`
- Crear: `Mycroft.Server/Application/Validators/Comments/CommentRequestValidator.cs`

**Descripción**:
Definir DTOs/validadores y el contrato para listar, crear, editar y borrar comentarios. Reutilizar autoría inmutable y reglas existentes de `Comment`; validar el contenido de creación y edición como texto simple, con un máximo de 255 caracteres conforme a CA-9. El contenido no se interpreta como Markdown ni como formato enriquecido. Servicio y DI se implementan en T03.

**Criterios de aceptación**:
- [ ] DTOs son planos y no exponen entidades persistentes.
- [ ] El usuario/organización se obtiene de sesión y no de request.
- [ ] Los contratos cubren lectura cronológica, alta, edición y borrado.
- [ ] El validator de API rechaza para creación y edición contenido vacío, compuesto solo por espacios o de más de 255 caracteres, y expone el error de validación conforme al contrato HTTP acordado.
- [ ] El validator de API trata el contenido como texto simple, sin interpretar Markdown ni formato enriquecido.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`
- `Mycroft.Server/Domain/Entities/CoreTracking/Comment.cs`

### [EP02-HU02.7-T03] [Creación] Implementar servicio de comentarios y Application DI

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T01, EP02-HU02.7-T02
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-6, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Comments/ICommentService.cs`
- Crear: `Mycroft.Server/Application/Services/Comments/CommentService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Orquestar lectura, creación, edición y borrado usando puertos; resolver actor/organización desde `ICurrentUser` y aplicar autoría. Validar en los flujos de creación y edición el contenido como texto simple de hasta 255 caracteres. Registrar servicio/validadores manualmente en Application DI. T06 registra el evento de comentario nuevo en la misma transacción EF Core, usando el append común de HU-02.2; editar/borrar no genera actividad.

**Criterios de aceptación**:
- [ ] Ningún identificador de usuario/organización se confía al request.
- [ ] Solo el autor edita/elimina; el servicio trata el contenido como texto simple, sin interpretar Markdown ni formato enriquecido.
- [ ] Los flujos de creación y edición aplican la validación de CA-9: rechazan contenido vacío, compuesto solo por espacios o de más de 255 caracteres, y hacen llegar el error de validación a la API conforme al contrato HTTP acordado.
- [ ] Application DI registra servicio y validator explícitamente, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Application/DependencyInjection.cs`
- `Mycroft.Server/Domain/Entities/CoreTracking/Comment.cs`
- HU-02.7 `spec.md`

## Infrastructure

### [EP02-HU02.7-T04] [Creación] Implementar repositorio EF Core de comentarios

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T01, EP02-HU02.7-T03  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-6, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/CommentRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Reutilizar: `Mycroft.Server/Domain/Repositories/ICommentRepository.cs`
- Reutilizar: `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/CommentConfiguration.cs`

**Descripción**:
Implementar exclusivamente los comandos EF Core de alta/edición/borrado y la interfaz Domain. En cada operación cargar tarea/comentario por claves tenant-scoped, incluyendo OrganizationId explícito; `GetByTaskIdAsync` solo sirve a validación/carga de comandos y el listado API se implementa en T05 con Dapper. No asumir global filters.

**Criterios de aceptación**:
- [ ] Comandos usan EF Core y comprueban TaskId/CommentId + OrganizationId + autoría.
- [ ] Si se persiste contenido de comentario, el tipo acordado para `Content` es `NVARCHAR(255)` en la estructura existente; esta tarea no introduce una entidad nueva ni presupone una migración no definida.
- [ ] `GetByTaskIdAsync` requiere y aplica OrganizationId solo para comandos; el endpoint de lectura usa el read repo Dapper.
- [ ] Infrastructure DI registra explícitamente `ICommentRepository` → `CommentRepository`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `Mycroft.Server/Domain/Repositories/ICommentRepository.cs`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/CoreTracking/CommentConfiguration.cs`

### [EP02-HU02.7-T05] [Creación] Leer comentarios y autor con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T02, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/CoreTracking/CommentReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el puerto de consulta con Dapper, DTO plano y JOIN a Users para `FullName`. El query recibe y filtra explícitamente TaskId y OrganizationId; no depende de global query filters. Reutilizar la fábrica de HU-02.3-T05 con `ConnectionStrings:DefaultConnection`, la misma base SQL que EF Core; cada tecnología administra su conexión normalmente, sin compartir una instancia física `SqlConnection`, usar réplica ni definir otra cadena de lectura. Registrar el repositorio manualmente en Infrastructure DI.

**Criterios de aceptación**:
- [ ] SQL parametrizado, orden cronológico ascendente y `CancellationToken` propagado.
- [ ] No se devuelven AvatarUrl, PasswordHash ni campos no aprobados.
- [ ] Infrastructure DI registra `ICommentReadRepository` → `CommentReadRepository` explícitamente.
- [ ] Se conserva el objetivo RNF02 de TTFB <300 ms para la lectura sobre la misma base SQL, bajo las condiciones generales de medición de RNF02.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_Identity.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

### [EP02-HU02.7-T06] [Refactorización] Registrar actividad al crear comentario

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T04, EP02-HU02.2-T09 (append EF Core del feed)
**Criterios de aceptación cubiertos**: CA-5; HU-02.2 CA-6, CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/CoreTracking/CommentRepository.cs`

**Descripción**:
Registrar un evento del feed solo al crear un comentario, con actor, snapshot del nombre visible actual del actor capturado al producirse, acción, tarea, título histórico y fecha según HU-02.2 CA-8. No depender de una consulta posterior de usuario para recuperar el nombre. Usar el almacenamiento append-only dedicado y agregar el evento en la misma transacción/commit EF Core que el comentario mediante HU-02.2-T09. Editar o borrar comentarios nunca genera actividad; no ampliar `UserActionLogs` ni `TaskSnapshot` v1. El Controller no escribe actividad.

**Criterios de aceptación**:
- [ ] Crear comentario genera el evento funcional requerido por HU-02.7 CA-5 y HU-02.2 CA-6/CA-7/CA-8, con actor, su nombre visible actual capturado como snapshot al producirse, acción, tarea, título histórico y fecha; no depende de una consulta posterior de usuario y editar/borrar no genera eventos.
- [ ] Evento y creación del comentario se confirman en el mismo commit/transacción EF Core; un fallo de la creación no deja evento.
- [ ] Editar o borrar comentarios no agrega, actualiza ni elimina eventos.
- [ ] La tarea depende explícitamente del append común EP02-HU02.2-T09.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- HU-02.2 `spec.md`
- HU-02.7 `spec.md`

## Mycroft.Server

### [EP02-HU02.7-T07] [Creación] Exponer API de hilo de comentarios

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T03, EP02-HU02.7-T04, EP02-HU02.7-T05, EP02-HU02.7-T06  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/CommentsController.cs`

**Descripción**:
Crear `CommentsController` con `[Route("api/v1/[controller]")]` y delegación a Application. No inventar rutas de acción, verbos ni contratos de lectura/creación/edición/borrado; quedan bloqueados hasta acuerdo. Validar que solo el autor pueda editar/borrar; la escritura de actividad se excluye del Controller y queda en T06.

**Criterios de aceptación**:
- [ ] Las acciones y contratos HTTP/OpenAPI quedan bloqueados hasta acordarlos; no se acepta integración API mientras sigan pendientes.
- [ ] La API devuelve comentarios en orden cronológico e incluye FullName de autor sin datos privados adicionales conforme al contrato aprobado.
- [ ] Otro usuario recibe `403 Forbidden` al editar/borrar.
- [ ] Controller no inserta actividad ni accede directamente a repositorios, DbContext o SQL.
- [ ] La producción del evento al crear (y no al editar/borrar) se implementa en T06 según contrato aprobado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Core_Tracking.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`

## Frontend

### [EP02-HU02.7-T08] [Creación] Crear cliente y componentes de colaboración

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.7-T07  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/types/commentDto.ts`
- Crear: `mycroft.client/src/features/tasks/services/commentsApi.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useTaskComments.ts`
- Crear: `mycroft.client/src/features/tasks/components/CommentThread.tsx`
- Crear: `mycroft.client/src/features/tasks/components/CommentThread.css`

**Descripción**:
Implementar el cliente, hook y componente reusable para leer/publicar y editar/borrar comentarios propios. No inventar rutas HTTP; en UI rechazar contenido vacío, solo espacios o de más de 255 caracteres e informar la validación según CA-9. Presentar y editar el contenido como texto simple, sin interpretar Markdown ni formato enriquecido. El montaje en la vista de historial se realiza en T09, sin crear una ruta propia para comentarios.

**Criterios de aceptación**:
- [ ] Comentarios se muestran cronológicamente con autor y fecha.
- [ ] Acciones de edición/borrado aparecen solo en comentarios propios; servidor sigue siendo autoridad.
- [ ] Creación refleja estados de carga/error; el cliente no genera ni confirma por sí mismo la actividad, que se registra en T06 y se consume en Home.
- [ ] La UI rechaza e informa contenido vacío, compuesto solo por espacios o de más de 255 caracteres al crear o guardar una edición, sin enviar la solicitud.
- [ ] El contenido se presenta y edita como texto simple, sin interpretar Markdown ni formato enriquecido.
- [ ] El flujo completo sigue sujeto a las rutas HTTP aún no acordadas.
- [ ] El componente recibe TaskId como prop y usa la sesión actual.
- [ ] No se añade ni supone una ruta de detalle.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`

### [EP02-HU02.7-T09] [Creación] Integrar CommentThread en la vista del historial del ticket
**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.3-T10, EP02-HU02.7-T08, EP02-HU02.6-T10 (disponer de `TaskHistoryPage`); contrato HTTP de comentarios pendiente en HU-02.7
**Criterios de aceptación cubiertos**: CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`

**Descripción**:
Integrar `CommentThread` en `TaskHistoryPage`, la misma vista separada del historial aprobada en HU-02.6 CA-11/T10. La vista y su contrato de historial están definidos en HU-02.6 T10-T13; la secuencia depende de disponer de `TaskHistoryPage`. La vista usa el `TaskId` del ticket desde el que se abrió y lo entrega al hilo; no crear otra pantalla/panel ni fijar o inventar una URL. El único gate de T09 es el contrato HTTP de comentarios, todavía pendiente en HU-02.7; no presuponer rutas, verbos ni contratos HTTP de comentarios no definidos.

**Criterios de aceptación**:
- [ ] `CommentThread` se muestra dentro de `TaskHistoryPage`, en la misma vista separada del historial del ticket aprobada en HU-02.6 CA-11/T10; no se crea otra pantalla/panel de comentarios.
- [ ] El `TaskId` procede del ticket que abrió la vista del historial y se pasa al hilo; se conserva el tenant de la sesión.
- [ ] No se fija ni inventa una URL para el historial o para comentarios.
- [ ] La vista y el contrato de historial están definidos en HU-02.6 T10-T13; la secuencia requiere disponer de `TaskHistoryPage`. El flujo de comentarios permanece sujeto al contrato HTTP de comentarios pendiente en HU-02.7; no se presuponen endpoints ni DTOs de comentarios.
- [ ] Build y lint de frontend pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.6-kanban-estados/tasks.md` (T10-T13)
- HU-02.7 `spec.md`
