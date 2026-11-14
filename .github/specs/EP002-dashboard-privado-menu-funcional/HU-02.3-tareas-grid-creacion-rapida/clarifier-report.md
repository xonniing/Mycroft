# Informe de Coherencia — HU-02.3 Grid de tareas y creación rápida

## Resumen ejecutivo
- Revisión documental de `spec.md`, `tasks.md`, instrucciones del clarifier, instrucciones del repositorio y contextos/referencias disponibles. Se actualiza exclusivamente este informe.
- Estado general: ⚠️ Sin bloqueantes de diseño; quedan advertencias técnicas/documentales y ejecución pendiente de las tareas.
- Tareas descompuestas: **12**. Criterios de aceptación HU-02.3: **13/13 cubiertos**; también se traza HU-02.2 CA-6/CA-8 para los eventos de actividad.
- T11 integra la acción persistente y el modal en las cuatro rutas privadas aprobadas. Su nota visual referencia la Home pública y preserva rutas, permisos, contratos e interacciones; no amplía el alcance ni cambia la apariencia/comportamiento de `/`, `/login` o `/register`.
- T12 depende de T04 y del append común HU-02.2-T09. Las tareas especifican registros manuales de DI, repositorios por interfaz y el mismo `MycroftDbContext`/commit EF Core para mutación y eventos.
- Se conserva fuera del MVP la autorización por membresía de proyecto. El aislamiento explícito por `OrganizationId` y la configuración efectiva `ConnectionStrings:DefaultConnection` siguen siendo criterios de implementación/verificación en T04-T06.
- Bloqueantes: **0**; advertencias: **6**; preguntas para el PO: **0**.
- Revisión documental únicamente: **no se ejecutaron builds ni tests**.
- **Actualización posterior (2026-11-14)**: HU-03.6 supersede la decisión original de crear siempre en `ToDo`. La spec vigente de HU-02.3 ahora requiere que el usuario seleccione uno de los cinco estados, sin selección predeterminada. La trazabilidad CA-10 de este informe refleja la decisión vigente al momento de la revisión original, no la regla actualizada.

## Trazabilidad HTTP: controllers y clientes
| Contrato aprobado | Backend / tareas | Cliente / tareas | Resultado |
|---|---|---|---|
| `GET /api/v1/tasks`: filtros `status`, `assigneeId`, `projectId`, `page`, `pageSize`, `sortBy`, `sortDirection`; `page` 1-based con default 1; `pageSize` default y máximo 50; respuesta 200 paginada. Sin filtros de estado, assignee ni proyecto aplica CA-2. Cada elemento incluye los campos Kanban y CA-13. | T03 define `TaskFilterRequest` y `TaskListResponse`; T06 implementa lectura filtrada/paginada; T07 asigna la acción a `TasksController`, enlaza los siete parámetros y declara respuesta 200. | T09 tipa la fila (`id`, `title`, `status`, `estimatedHours`, `dueDate`); T10 sincroniza URL, grid, filtro GUID y allowlist estática. | Cubierto de API a UI y reutilizable por HU-02.6; sin gate de cobertura. |
| `GET /api/v1/projects`: 200 con proyectos de la organización autenticada o `[]`. | T03 define `ProjectDto` y `IProjectReadRepository`; T06 aplica explícitamente `OrganizationId`; T07 expone la ruta en `ProjectsController`, separada de `TasksController`. | T09 implementa `useProjects` y tipa lista `id/name`, incluida vacía; T11 usa la consulta en el selector y deshabilita el envío cuando no hay proyectos. | Cubierto y trazable; sin autorización por membresía de proyecto en el MVP. |
| `POST /api/v1/tasks`: solo `title`, `description`, `estimatedHours`, `projectId`; 201, 400 por validación, 401 sin sesión, 404 por proyecto inexistente o ajeno. Actor, tenant y assignee vienen de la sesión. | T03 define request, validadores y caso de uso; T04 persiste con EF Core y verifica pertenencia organizacional; T07 expone la acción en `TasksController` y declara los códigos acordados. | T09 envía solo los cuatro campos y conserva errores 400/401/404; T11 integra formulario, errores y cierre tras confirmar 201. | Cubierto y trazable; no permite suplantar actor, assignee ni tenant. |

## Trazabilidad CA → tareas
| CA | Tareas actuales | Resultado |
|---|---|---|
| CA-1, CA-2, CA-3, CA-4, CA-5, CA-12 | T03, T05, T06, T07, T09, T10 | Cubiertos en contratos, consultas, API, cliente y URL. La decisión aprobada para `items.id/title/status` está incluida en T03/T06/T07/T09. T05 debe implementar y verificar la configuración efectiva de conexión. |
| CA-6, CA-11 | T08, T10, T11 | Cubiertos: acción global en Home, Tareas, Calendario y Control horario; selector vacío deshabilita el envío. |
| CA-7, CA-8 | T01, T02, T03, T11 | Cubiertos: campos obligatorios, horas enteras positivas sin máximo, validación cliente/servidor y persistencia. T02 incluye backfill histórico `1`, columna no nullable y ausencia de default permanente; no aplica la migración. |
| CA-9, CA-10 | T03, T04, T07, T12 | En la revisión original: actor/assignee/tenant desde sesión, validación de pertenencia organizacional, estado inicial `ToDo` y eventos de creación/asignación. La regla de estado inicial fue supersedida por HU-03.6 el 2026-11-14; T12 declara atomicidad con la mutación. |
| CA-13 | T03, T06, T07, T09, T10 | Cubiertos: columnas, allowlist de orden, estado único y filtro assignee GUID, incluyendo contrato servidor y cliente. |
| HU-02.2 CA-6, CA-8 | T12 | Trazabilidad adicional para creación/asignación, snapshot del nombre visible del actor y append transaccional. |


## Validación A–K
- **A:** CA-1…CA-13 tienen tareas asociadas. RF08 se integra en `/tasks`, sin duplicar el grid en Home. T11 cubre CA-6/7/8/11 y T12 CA-9/10, además de HU-02.2 CA-6/8.
- **B, E:** separación de capas y acceso de datos coherentes: Controllers delegan a Application; lecturas Dapper parametrizadas por repositorios de lectura; creación EF Core por `ITaskRepository`. T04/T06 exigen `OrganizationId` explícito, sin membresía de proyecto en el MVP.
- **C–D:** componentes, hooks, servicios y tipos quedan bajo `features/tasks/`; nombres PascalCase/camelCase conformes. T08 configura una vez TanStack Table, TanStack Query y Zustand.
- **F:** T01 modifica Task y T02 incluye Entity Configuration, migración y snapshot del único `MycroftDbContext`. Backfill histórico `1`, sin default permanente ni aplicación de migración.
- **G–H:** T03 incluye validadores y registro explícito de servicio/validadores en Application DI. T04 registra `ITaskRepository`; T05 registra la fábrica; T06 registra `ITaskReadRepository` e `IProjectReadRepository`; T09 de HU-02.2 registra el append `IActivityFeedRepository`. No se propone assembly scanning ni inyección de implementaciones concretas.
- **T11 / identidad y alcance:** referencia explícitamente `PublicHomePage.css` y `PublicHomePage.tsx`; la tarea exige aplicar colores, marca/logos, estilos y fuentes de la Home pública a la UI privada EP002. La salvaguarda conserva rutas, permisos, contratos e interacciones aprobados, y excluye cambios visuales/funcionales en `/`, `/login` y `/register`. RF02/RF03 contienen una nota visual equivalente que remite a esos mismos archivos y declara que no altera sus flujos.
- **T11 / integración funcional:** depende de HU-02.1-T02 (punto de integración en layout), T08 (store) y T09/T07 (selector y API). La acción aparece en las cuatro rutas aprobadas; no envía actor, assignee ni tenant y cubre los estados de creación aprobados.
- **T12 / atomicidad:** T12 modifica el repositorio de escritura ya registrado en T04 y depende del append de HU-02.2-T09. T09 especifica `MycroftDbContext` y la misma transacción/commit EF Core que la mutación; el append es inmutable y tiene registro manual de DI. La cadena de dependencias es coherente y no exige registrar una segunda implementación de escritura.
- **I–J:** no se propone mapeo Entity↔DTO que requiera mapper dedicado. Las tareas no especifican XML comments/metadata Swagger ni JSDoc; se registran como advertencia documental, no como bloqueo.
- **K:** no se detecta ciclo de dependencias ni violación de capas. T05 deja como criterio de implementación verificar el uso de `ConnectionStrings:DefaultConnection` por EF Core/Dapper.

## Bloqueantes ❌
Ninguno. Tareas nuevas de repositorio/servicio y fábrica tienen registro de DI asignado a su capa; el acceso a datos se mantiene mediante interfaces/repositorios. T12 referencia un append que comparte DbContext y transacción con la mutación. La cobertura de CA-1…CA-13 está trazada.

## Advertencias ⚠️
1. No existen los contextos separados `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. La revisión usó `architecture.md`, `coding-standards.md` y los diccionarios disponibles de Identity, Workspace y Cross-Cutting.
2. `spec.md` conserva como pendiente técnico la verificación de `ConnectionStrings:DefaultConnection` y también dice que faltan bindings DI de lectura. T05 explicita la configuración/verificación y T06 registra manualmente ambos repositorios, por lo que la segunda nota está desactualizada; no falta una tarea de DI. La comprobación de conexión queda para implementar T05.
3. T12 requiere el snapshot del nombre visible del actor, pero no identifica el mecanismo de lectura. `ICurrentUser` expone IDs/rol/tipo de cuenta, no `FullName`; el diccionario Identity sí identifica `Users.FullName`. Conviene hacer explícito que el productor lo captura al crear los eventos y que el valor persistido no depende de una consulta posterior.
4. T11 contempla errores 400/401/404 de creación y los describe como recuperables, pero no detalla el estado/reintento ante fallo de lectura de proyectos (`GET /api/v1/projects`). La spec FE-2 pide informar fallos de lectura y permitir reintentar; el hook/API de T09 tipa errores, pero la conducta concreta del modal no queda verificable en T11.
5. T11 califica el modal como accesible, pero no define comprobaciones concretas de teclado/foco ni cómo la acción y el modal se ajustan a los viewports de CA-8 de HU-02.1 (360×640 y 1280×720). Debe verificarse al implementar la integración del layout.
6. No se mencionan expresamente XML comments/metadata Swagger para los endpoints ni JSDoc en funciones exportadas. Es una mejora documental conforme a coding standards, no bloqueante.

## Preguntas para el PO
No quedan preguntas abiertas. El contrato HTTP y las reglas de MVP indicadas en la spec están aprobados.

## Secuencia EP002
HU-02.1-T02 reserva el punto de integración de la acción global en el shell; T11 lo consume sin cambiar las rutas privadas ni el control de sesión. T08 instala una vez el estado/proveedor compartido y T09/T07 aportan hooks y endpoints. HU-02.6 puede reutilizar `GET /api/v1/tasks` con los campos y filtros ya aprobados. T12 consume HU-02.2-T09 para persistir creación/asignación en el commit EF Core de la tarea.

Este informe evalúa coherencia documental de la spec y tasks. No determina el estado de implementación ni registra resultados de build o tests; no se ejecutaron esas comprobaciones en esta revisión.
