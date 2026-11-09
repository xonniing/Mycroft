# Informe de Coherencia — HU-02.6 Kanban y transiciones

## Resumen ejecutivo
- Estado general: ✅ **T01-T13 implementadas; sin gates de diseño pendientes**.
- Gates técnicos de diseño: **0**. Preguntas abiertas al PO: **0**.
- Gap de implementación/verificación: **1**: el código fuente configura EF Core y Dapper con `ConnectionStrings:DefaultConnection`; conexión SQL real y TTFB <300 ms no se verificaron. No es un gate de diseño.
- Aclaración aprobada por el PO para EP02-HU02.6-T05: el PATCH responde `204 No Content` sin body cuando la transición tiene éxito; queda cerrado el bloqueo contractual asociado a la respuesta exitosa.
- Aclaraciones aprobadas por el PO: T07 implementa únicamente el Kanban; el botón y la vista de historial pertenecen a T10. T11 usa `ActivityFeedAction` como único discriminador del tipo de evento, sin un campo textual de acción separado.
- Cobertura: **13 tareas**, **11 criterios de aceptación**, **26 archivos a crear y 17 a modificar**; **4 advertencias**. Estimación: **13–26 h**.
- Cobertura: **13 tareas**, **11 criterios de aceptación**, **26 archivos a crear y 17 a modificar**; **4 advertencias**. Estimación: **13–26 h**.
- `@dnd-kit/core` está instalado. Build y 107 pruebas backend pasan; build, lint y 83 pruebas frontend pasan. No se ejecutaron SQL ni migraciones y el TTFB no se midió.
- El aislamiento multi-tenant se mantiene explícito mediante `OrganizationId`; la autorización por membresía de proyecto queda fuera del MVP.

## Cambios respecto al informe anterior
- Se retira DnD como gate: la decisión aprobada especifica `@dnd-kit/core` como única biblioteca, con `PointerSensor` y `KeyboardSensor`; T06 y T07 están sincronizadas.
- La lectura del Kanban está resuelta por HU-02.3: los campos `id`, `title` y `status` cubren las tarjetas; T07 consulta cada uno de los cinco estados y recorre la paginación existente.
- El historial deja de ser un gate: T11-T13 definen contrato, lectura Dapper y endpoint, y T10 integra la vista. El motivo histórico se persiste y consulta conforme al modelo aprobado.
- La configuración fuente de Dapper y EF Core apunta a `ConnectionStrings:DefaultConnection`; no se validó conectividad SQL real ni TTFB. Se mantiene como gap operativo, no como decisión pendiente.
- T06/T07 y T10-T13 están implementadas; build y suite backend (107), build/lint y suite frontend (83) pasan. No hubo validación SQL ni medición TTFB.
- La respuesta exitosa del PATCH de T05 queda acordada como `204 No Content` sin body; no quedan bloqueantes del contrato de respuesta.
- T07 no implementa ni el botón ni la vista del historial; T10 conserva esa responsabilidad. T11 reutiliza `ActivityFeedAction` como único discriminador y no agrega un campo textual de acción.

## Trazabilidad CA → tareas
| CA | Tareas actuales | Cobertura |
|---|---|---|
| CA-1 | T06, T07 | `/tasks`, Grid inicial, alternancia de vista única y cinco columnas; DnD definido con ambos sensores |
| CA-2 | T01, T03, T07 | Matriz en Domain, Application y restricciones de UI |
| CA-3 | T01, T02, T03, T04, T05, T07 | Validación, persistencia del motivo y contrato de transición |
| CA-4 | T01, T03, T07 | `Done` terminal y comportamiento de UI |
| CA-5 | T01, T03, T04, T05, T08 | Regla de dominio, servicio, repositorio y PATCH |
| CA-6 | T04, T05, T07 | Rechazo de servidor y rollback optimista en UI |
| CA-7 | T09 | Evento append-only dentro de la transacción, con actor y estados anterior/nuevo |
| CA-8 | T02, T03, T04, T05, T07, T08 | `OrganizationId` explícito en lecturas/escrituras y sin membresía de proyecto |
| CA-9 | T05, T07 | Misma base/configuración y objetivo TTFB <300 ms; T07 reutiliza el listado por estado y su paginación |
| CA-10 | T02, T03, T04, T10, T11, T12, T13 | Motivo inmutable por transición, consulta y presentación del historial |
| CA-11 | T10, T11, T12, T13 | Vista y endpoint para los cinco tipos de evento acordados |

Los 11 CA tienen tareas asociadas. T02/T04 persisten `TaskStatusTransitions`; T09 incorpora el evento independiente del feed en la misma transacción. T11 define contrato/servicio de historial, T12 combina las fuentes, T13 expone el endpoint y T10 integra la vista. Los cambios de estado proceden exclusivamente de `TaskStatusTransitions`; los otros cuatro eventos proceden del feed de HU-02.2 y no duplican cambios de estado.

## Validación A–K
- **A. Spec ↔ Tasks:** 11/11 CA trazados. Grid y Kanban conviven en `/tasks`, con Grid inicial y una vista visible a la vez. Historial y lectura por estado están desglosados; no quedan decisiones de diseño abiertas.
- **B. Arquitectura backend:** separación Domain → Application → Infrastructure → API respetada en las tareas. El controller delega a Application; las lecturas usan Dapper y las escrituras EF Core.
- **C. Arquitectura frontend:** componentes, hook, API y tipos del historial se ubican en `src/features/tasks/`; T10 consume el endpoint mediante servicio. T07 integra Kanban en `TasksPage` y no crea una ruta Kanban independiente.
- **D. Convenciones:** nombres y ubicaciones indicados para servicios, repositorios, componentes, hooks, tipos y DTOs siguen las convenciones consultadas. No se propone inyectar implementaciones concretas.
- **E. Acceso a datos:** escritura mediante `ITaskStatusRepository`; la consulta de historial usa el puerto de Application y su repositorio Dapper. El Kanban reutiliza `GET /api/v1/tasks`: cinco consultas por estado con `status`, `page` y `pageSize`, hasta 50 elementos por llamada y páginas sucesivas. La cobertura de `id`, `title` y `status` está resuelta por HU-02.3. No se crea otro read repository. La configuración efectiva `ConnectionStrings:DefaultConnection` queda pendiente de implementación/verificación vía HU-02.3-T05, no como gate de diseño.
- **E. Acceso a datos:** escritura mediante `ITaskStatusRepository`; la consulta de historial usa el puerto de Application y su repositorio Dapper. El Kanban reutiliza `GET /api/v1/tasks`: cinco consultas por estado con `status`, `page` y `pageSize`, hasta 50 elementos por llamada y páginas sucesivas. La lectura filtra explícitamente por `OrganizationId`. La fábrica Dapper y EF Core leen la clave `ConnectionStrings:DefaultConnection`; no se validó conexión SQL real.
- **F. Entity Framework Core:** T02 incluye entidad de persistencia, configuración Fluent API, migración y snapshot; T04 comparte el único `MycroftDbContext`. No se aplican migraciones ni se agrega auto-migración.
- **G. Inyección de dependencias:** T03 registra servicio y validator en Application DI; T04 registra `ITaskStatusRepository`; T11 registra servicio de historial; T12 registra el repositorio de lectura. Los registros son manuales y por interfaz.
- **G. Inyección de dependencias:** T03 registra servicio y validator en Application DI; T04 registra `ITaskStatusRepository`; T11 registra el servicio de historial; T12 registra el repositorio Dapper. T13 expone el GET desde el controller autenticado. Los registros son manuales y por interfaz.
- **H. Validaciones:** T01/T03 validan motivo obligatorio, no vacío/espacios y máximo 255; T03 incluye validator FluentValidation y registro en DI.
- **I. Mappers:** no se requiere mapper Entity ↔ DTO en las tareas descritas; las respuestas de historial son contratos planos y la consulta Dapper proyecta resultados de lectura.
- **J. Documentación:** PATCH con `newStatus`/`comment`, respuesta 409 y GET de historial están especificados. Las tareas no mencionan expresamente XML comments/Swagger annotations ni JSDoc; queda como advertencia de documentación, no como gate.
- **K. Gaps y dependencias:** HU-02.3-T05 debe completar/verificar la conexión compartida. Dependencias de persistencia: HU-02.3-T01 → T01 → T08 → T03 → T04/T05; HU-02.3-T02 y T01 preceden T02, y T02/T03/T08 preceden T04. T09 depende de T04 y HU-02.2-T09. Historial: T11 depende de T02/T04/HU-02.2-T01; T12 depende de T11/T02/HU-02.2-T08/HU-02.3-T05; T13 depende de T05/T11/T12; T10 depende de HU-02.1-T01/T07/T11-T13. T07 depende de HU-02.3-T06/T09/T10, T05 y T06. Las dependencias mantienen el orden de capas y no introducen ciclos.
- **K. Gaps y dependencias:** todas las dependencias de implementación de HU-02.6 están satisfechas. La conexión SQL real y el TTFB no se verificaron. La ruta histórica y las consultas respetan las dependencias y no introducen ciclos.

## Gaps de implementación/verificación
1. **Verificación operativa:** aunque las fábricas usan `ConnectionStrings:DefaultConnection`, no se ejecutó una consulta contra SQL ni se midió el objetivo TTFB <300 ms. No es un gate de diseño ni bloquea el código implementado.

No quedan gaps de diseño para cobertura de lectura HU-02.3, DnD ni historial.

## Advertencias ⚠️
1. No están disponibles `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se contrastó con `architecture.md`, `coding-standards.md` y los diccionarios presentes en `.github/context/database/`.
2. No hay global query filters implementados según el contexto; verificar durante la implementación el filtro explícito por `OrganizationId` y la pertenencia de tarea/proyecto a la organización autenticada. La membresía de proyecto está explícitamente fuera del MVP.
3. Las suites existentes pasan, pero no incluyen pruebas focalizadas del repositorio Dapper/atomicidad SQL, de respuestas HTTP T13 ni del drag and drop con teclado/rollback optimista.
4. No se mencionan expresamente XML comments/Swagger annotations en métodos públicos ni JSDoc en funciones exportadas; revisar al implementar conforme a las convenciones aplicables.

## Bloqueantes y preguntas
- Gates técnicos de diseño: **0**.
- Preguntas abiertas al PO: **0**.

## Acción
La implementación de T01-T13 está completa. Se validaron builds y suites existentes; no se ejecutaron migraciones ni consultas SQL y no se midió el TTFB. Los criterios de pruebas focalizadas permanecen como riesgo de verificación, no como gates de diseño.
