# Informe de Coherencia — HU-02.5 Papelera, restauración y purgado

## Resumen ejecutivo
- Revisión documental: 2026-11-06. Se leyeron completos el spec, las tareas actuales y los contextos disponibles; solo se actualiza este informe, sin ejecutar builds ni tests.
- Estado: ✅ Sin bloqueantes de diseño. Rutas/API, permisos, feed transaccional, lock del worker, política de archivos, topología y excepción de SLA están decididos; queda implementación/verificación.
- Tareas actuales: **8/8** (T01–T04, T07–T10); criterios: **10/10**; estimación: **8–16 h**; archivos declarados en el resumen de tasks: **16 crear, 6 modificar**.
- Se conserva el acceso de toda la organización autenticada, sin autorización por membresía de proyecto, y los permisos de borrado/restauración de esta HU.
- Bloqueantes/gates: **0**; advertencias: **3**; preguntas PO abiertas: **0**.
- `HARD_PURGE` no es requisito por decisión PO. `SOFT_DELETE` y `TaskSnapshot` v1 permanecen. `attachmentNames` se conserva como campo contractual del snapshot; no implica funcionalidad de archivos. CA-7 cubre la purga de registros/metadatos de tarea, sin operación de almacenamiento de archivos.

## Trazabilidad CA → tareas
| CA | Tareas activas | Resultado |
|---|---|---|
| CA-1 | T01, T03, T08, T09 | Cubierto |
| CA-2 | T02, T03, T08, T09 | Cubierto |
| CA-3 | T02, T04, T08, T09, T10 | Cubierto; lectura Dapper sobre la base/configuración acordada; HU-02.3-T05 implementa la fábrica y HU-02.5-T04 verifica su uso |
| CA-4 | T01, T02, T03, T08, T09, T10 | Cubierto |
| CA-5, CA-6 | T03 | `SOFT_DELETE`/snapshot v1 y evento del feed separados; T03 captura en el evento el nombre visible histórico del actor al producirse, sin consulta posterior; restauración no altera auditoría |
| CA-7 | T07 | Purgado diario con `sp_getapplock`, omisión sin lock y transacción corta por tarea |
| CA-8 | T01, T02, T07, T08, T10 | Cubierto |
| CA-9 | T02, T03, T04, T08, T10 | Cubierto; ámbito explícito por `OrganizationId` |
| CA-10 | T04 | Cubierto en los criterios de T04; misma base/configuración acordada, sin SLA TTFB <300 ms ni timeout de aplicación para forzarlo |

Las ocho tareas activas cubren los diez CA. Los campos `IsDeleted`/`DeletedAt` y la auditoría usada ya existen; no se desprende una migración de esquema.

## Validación A–K
- **A. Spec ↔ Tasks:** cobertura CA-1…CA-10 completa. T03 registra `SOFT_DELETE` con `TaskSnapshot` v1; T07 cumple CA-7 sin hacer `HARD_PURGE` requisito.
- **B. Arquitectura backend:** separación Domain/Application/Infrastructure/API respetada; el controller delega a Application.
- **C–D. Frontend y convenciones:** página, hook, API y tipos están en `features/tasks`; los nombres y ubicaciones siguen las convenciones disponibles.
- **E. Acceso a datos:** borrado/restauración con EF Core (T03); lectura de papelera con Dapper (T04). Los paths reciben y aplican `OrganizationId` explícito. La misma base SQL y `ConnectionStrings:DefaultConnection` están decididas; HU-02.3-T05 implementa la fábrica y HU-02.5-T04 la consume y verifica su uso efectivo. La excepción PO de SLA y timeout de aplicación permanece aplicable y no crea un gate de topología.
- **F. EF Core:** `IsDeleted`, `DeletedAt`, `UserActionLog` y sus configuraciones ya existen. No se propone otro `DbContext` ni auto-migración.
- **G. DI:** T02 registra servicio/validator en Application; T03 el repositorio de comandos; T04 el repositorio de lectura; T07 el worker, todos con registros manuales en la capa correspondiente.
- **H–I. Validación y mapeo:** T02 incluye FluentValidation; no se requiere mapper privado para el contrato plano descrito.
- **J. Contratos/documentación:** T08 fija las rutas, verbos y respuestas HTTP de listar, borrar y restaurar, incluidos 403/404/409; no hay gate HTTP pendiente.
- **K. Dependencias/gaps:** la secuencia de cambios de `Task.cs` pasa por HU-02.3-T01 y HU-02.6-T01; no se observa ciclo. T03 captura el nombre visible histórico del actor cuando ocurre el borrado y lo entrega al append común; el feed no resuelve el nombre después desde la cuenta. El evento sigue separado de `SOFT_DELETE`/`TaskSnapshot` v1.

## Advertencias ⚠️
1. No existen los contextos referenciados `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se consultaron `architecture.md`, `coding-standards.md` y los diccionarios modulares Workspace, Identity y Cross-Cutting disponibles.
2. No hay global query filters implementados; se debe verificar el filtrado explícito por `OrganizationId` en cada lectura y comando, además de mantener distintas las reglas de borrado y restauración.
3. Las tareas no detallan pruebas específicas de permisos, ventana de 30 días, inmutabilidad append-only ni recuperación del worker ante fallos.

## Bloqueantes ❌ y gates técnicos
No quedan bloqueantes ni gates de diseño. T08 contiene el contrato HTTP aprobado; T03 especifica el append dedicado y en la misma transacción; T07 define `sp_getapplock`, la omisión si no se obtiene, revalidación por lote y purga reintentable/idempotente. Quedan tareas de implementación y verificación, no decisiones abiertas.

## Decisiones PO
No quedan preguntas PO abiertas. La decisión del 2026-11-06 excluye `HARD_PURGE` como requisito de esta HU. Se mantienen `SOFT_DELETE`, el snapshot v1 y la auditoría histórica; el diseño aprobado del feed no cambia esa decisión.

Para la consulta de papelera, la decisión PO del 2026-11-06 excluye el SLA TTFB <300 ms de RNF02 y no exige un timeout a nivel de aplicación para forzar ese umbral; se usa el timeout ya configurado de DB/conexión. Dapper se mantiene. La selección de la base/configuración común está resuelta; HU-02.3-T05 aún debe implementar la fábrica y HU-02.5-T04 consumirla/verificar `ConnectionStrings:DefaultConnection`, sin que ello reabra la decisión de topología.

**Acción requerida:** ejecutar las tareas pendientes, incluida la implementación/verificación de `ConnectionStrings:DefaultConnection` mediante HU-02.3-T05 y HU-02.5-T04. Esto es trabajo planificado, no un gate de topología. No se identifica tarea, advertencia ni blocker de almacenamiento de archivos dentro del MVP; RNF02 global no se modifica y la excepción específica de SLA de esta HU se mantiene.
