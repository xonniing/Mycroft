# Informe de Coherencia — HU-02.3 Grid de tareas y creación rápida

## Resumen ejecutivo
- RF13 se mantiene sin cambios; la gestión de acceso por membresía de proyecto queda fuera del MVP. Se conserva la validación explícita de `OrganizationId` y de pertenencia del proyecto a la organización.
- Auditoría documental: decisión PO del 2026-11-06 y tareas sincronizadas cotejadas con spec e instrucciones/contextos disponibles. Solo se actualiza este informe; no se ejecutan builds/tests.
- Estado general: ⚠️ Sin bloqueantes de diseño; quedan trabajos de implementación/verificación.
- El contrato HTTP está aprobado y cubierto por tareas de backend y cliente. `TasksController` y `ProjectsController` son acciones/controladores separados según T07.
- Decisión técnica aprobada el 2026-11-07 para HU-02.6: `TaskListResponse.items` incluye `id`, `title` y `status`; queda trazada en T03, T06, T07 y T09. Es contrato acordado, no gate.
- Tareas: **12/12**; criterios de aceptación: **12/12**; estimación: **12–24 h**; archivos únicos según las declaraciones de tasks: **32 crear, 12 modificar**.
- Pendientes técnicos: implementar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por EF Core y Dapper (T05); T12 depende del append del feed de HU-02.2-T09. No son decisiones abiertas ni gates.
- Bloqueantes: **0**; advertencias: **4**; preguntas PO abiertas: **0**.
- Decisión PO resuelta: el backfill histórico asigna `EstimatedHours = 1`, la columna queda obligatoria/no nullable, sin default permanente; la migración no se aplica.
- Decisión PO del 2026-11-07 para CA-13: columnas título/estado/horas estimadas/vencimiento; orden allowlist `title`, `status`, `estimatedHours`, `dueDate`; un estado por filtro; assignee se ingresa como GUID sin endpoint de directorio.

## Trazabilidad HTTP: controllers y clientes
| Contrato aprobado | Backend / tareas | Cliente / tareas | Resultado |
|---|---|---|---|
| `GET /api/v1/tasks`: filtros `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy`, `sortDirection`; `page` 1-based con default 1; `pageSize` default y máximo 50; respuesta 200 paginada. Sin filtros de estado, assignee ni proyecto aplica CA-2. Cada elemento incluye los campos Kanban y CA-13. | T03 define `TaskFilterRequest` y `TaskListResponse`; T06 implementa lectura filtrada/paginada; T07 asigna la acción a `TasksController`, enlaza los siete parámetros y declara respuesta 200. | T09 tipa la fila (`id`, `title`, `status`, `estimatedHours`, `dueDate`); T10 sincroniza URL, grid, filtro GUID y allowlist estática. | Cubierto de API a UI y reutilizable por HU-02.6; sin gate de cobertura. |
| `GET /api/v1/projects`: 200 con proyectos de la organización autenticada o `[]`. | T03 define `ProjectDto` y `IProjectReadRepository`; T06 aplica explícitamente `OrganizationId`; T07 expone la ruta en `ProjectsController`, separada de `TasksController`. | T09 implementa `useProjects` y tipa lista `id/name`, incluida vacía; T11 usa la consulta en el selector y deshabilita el envío cuando no hay proyectos. | Cubierto y trazable; sin autorización por membresía de proyecto en el MVP. |
| `POST /api/v1/tasks`: solo `title`, `description`, `estimatedHours`, `projectId`; 201, 400 por validación, 401 sin sesión, 404 por proyecto inexistente o ajeno. Actor, tenant y assignee vienen de la sesión. | T03 define request, validadores y caso de uso; T04 persiste con EF Core y verifica pertenencia organizacional; T07 expone la acción en `TasksController` y declara los códigos acordados. | T09 envía solo los cuatro campos y conserva errores 400/401/404; T11 integra formulario, errores y cierre tras confirmar 201. | Cubierto y trazable; no permite suplantar actor, assignee ni tenant. |

## Trazabilidad CA → tareas
| CA | Tareas actuales | Resultado |
|---|---|---|
| CA-9, CA-10 | T03, T04, T07, T12 | Cubiertos: actor/assignee/tenant desde sesión, pertenencia organizacional, estado inicial `ToDo` y eventos del feed. T12 depende del append común de HU-02.2-T09. |
| CA-1, CA-2, CA-3, CA-4, CA-5, CA-12 | T05, T06, T07, T09, T10 | Cubiertos en lectura, endpoint, cliente y URL; T03/T06/T07/T09 también trazan la decisión aprobada del 2026-11-07 sobre `items.id/title/status`. CA-5 conserva topología MVP decidida, con verificación efectiva de configuración pendiente en T05. |
| CA-6, CA-11 | T08, T10, T11 | Cubiertos: acción global, cuatro secciones y bloqueo de envío cuando no hay proyectos. |
| CA-7, CA-8 | T01, T02, T03, T11 | Cubiertos: campos obligatorios, horas enteras positivas sin máximo inventado y persistencia/migración; backfill `1` resuelto, sin aplicar la migración. |
| HU-02.2 CA-6, CA-8 | T12 | Trazabilidad adicional para creación/asignación, snapshot del nombre visible del actor y append transaccional. |


## Validación A–K
- **A:** cobertura 12/12. RF08 se integra en `/tasks`; no se duplica grid en Home. La decisión aprobada el 2026-11-07 sobre `TaskListResponse.items` (`id`, `title`, `status`) está incorporada en T03/T06/T07/T09 para que HU-02.6 reutilice la lectura; es trabajo acordado, no un gate. T12 cubre creación/asignación inicial, captura el nombre visible del actor al ocurrir cada evento y no depende de una consulta posterior de usuario; usa HU-02.2-T09 para el append común. La semántica y atomicidad ya están decididas.
- **B:** Domain→Application→Infrastructure→API respetado; Controller delega.
- **C–D:** `features/tasks/{types,services,hooks,components}`; UI usa TanStack Table/Query/Zustand instalados una vez en T08; nombres conformes.
- **E:** Dapper parametrizado para grid/proyectos; EF Core para alta; filtros AND, máximo 50, sort permitido y OrganizationId explícito. La misma base/configuración `ConnectionStrings:DefaultConnection`, con conexiones separadas y sin réplica MVP, está decidida; T05 implementa y verifica su uso efectivo. T06 limita tareas y proyectos a la organización autenticada, sin autorización por membresía de proyecto.
- **F:** T01 modifica Task; T02 incluye Configuration, migración y snapshot en el único DbContext. El backfill histórico de `1` está aprobado y no hay default permanente; se genera/revisa el artefacto, sin aplicar migraciones ni auto-migrar.
- **G:** T03 Application DI para servicio/validadores; T04 `ITaskRepository → TaskRepository`; T05 fábrica; T06 `ITaskReadRepository`/`IProjectReadRepository`. Registros manuales, sin scanning.
- **H–I:** T03 incluye validators; no inventa máximo de horas. Lecturas Dapper proyectan DTO; conversión de request en Application.
- **J:** T07 especifica rutas, acciones y contratos de `TasksController` y `ProjectsController`; no queda gap HTTP. Las tareas no mencionan XML/Swagger metadata ni JSDoc.
- **K:** dependencias ordenadas y sin ciclo detectado. T12 implementa los eventos de creación/asignación sobre el feed ya decidido y depende de HU-02.2-T09 para ejecutarse; no queda bloqueada por una decisión de diseño. T05 implementa y verifica la fábrica acordada.

## Bloqueantes ❌
Ninguno. La spec y las tareas T03/T06/T07/T09/T11 cubren el contrato HTTP aprobado en backend y cliente.

## Advertencias ⚠️
1. No están disponibles los contextos separados `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se contrastó con `architecture.md`, `coding-standards.md` y los diccionarios disponibles en `.github/context/database/`.
2. La spec conserva en Gaps/Decisiones técnicas pendientes una nota de DI de repositorios de lectura; las tasks actuales ya especifican registros manuales en T05 y T06. Es una desalineación documental, no una tarea de DI faltante ni un gate.
3. Las tareas deben verificar durante implementación que lecturas y escrituras apliquen explícitamente el `OrganizationId` de sesión, pues los global query filters aún no están implementados. T04/T06 ya lo expresan como requisito; no falta una decisión de arquitectura.
4. Las tareas no mencionan expresamente XML comments/Swagger metadata para endpoints ni JSDoc para funciones exportadas; mejora documental, no bloqueante.

## Preguntas para el PO
No quedan preguntas abiertas. El contrato HTTP y las reglas de MVP indicadas en la spec están aprobados.

## Secuencia EP002
HU-02.1 provee shell/acción global; T08 instala una vez las dependencias compartidas y T05 implementa/verifica la fábrica Dapper. HU-02.6 T07 reutiliza `GET /api/v1/tasks`; la cobertura de `id`, `title` y `status` está confirmada por la decisión del 2026-11-07 y las tareas T03/T06/T07/T09, sin gate pendiente. T12 depende de HU-02.2-T09 para producir creación/asignación en la transacción correspondiente; esto es secuenciación de implementación, no decisión abierta.

**Actualización de implementación (2026-11-07):** T05 ya implementa Dapper, `IDbConnectionFactory`/`SqlConnectionFactory` y el registro manual en Infrastructure DI; la misma fábrica la reutiliza HU-00.3-T18. No se pudo comprobar una conexión efectiva porque `DefaultConnection` no está configurada en este entorno. T12 sigue pendiente de implementar la creación/asignación con el append transaccional de HU-02.2-T09, que ya está disponible. No hay confirmación pendiente del Clarifier para RF08/RF02 en las tareas actuales.

## Estado de implementación actualizado (2026-11-07)

- ✅ T01-T10 están implementadas en el backend y cliente: dominio/persistencia/lecturas/API, dependencias frontend, servicio y grid de tareas. Build frontend y lint pasan; build backend y 43/43 pruebas backend también pasan.
- ❌ T11 sigue pendiente: no están los componentes de acción global/modal ni su integración en `PrivateAppLayout`; por ello, «Nueva tarea» aún no aparece en las cuatro secciones y HU-02.1 CA-7 no puede cerrarse.
- ⏳ T12 sigue pendiente: la creación/asignación debe emitir el evento del feed en la misma transacción; depende del append compartido de HU-02.2-T09.
- ⚠️ Las casillas de aceptación de T01-T10 en `tasks.md` no están sincronizadas con este estado de implementación y requieren actualización documental.
