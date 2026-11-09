# Informe de Coherencia — HU-02.5 Papelera, restauración y purgado de tareas

## Resumen ejecutivo
- Revisión estática actualizada el 2026-11-09 contra `spec.md`, `tasks.md`, código disponible y contexto del repositorio.
- Estado general: ⚠️ **0 bloqueantes** para los criterios activos. T04, T07, T08, T09 y T10 están implementadas y revisadas estáticamente; sus criterios aparecen marcados `[x]` en `tasks.md`.
- T05/T06 de HU-02.5 no tienen definición en el backlog activo ni evidencia atribuible de implementación; se mantienen **pendientes/bloqueadas por falta de definición/evidencia**, sin asignarles criterios activos ni convertir su ausencia en un bloqueo funcional global.
- Advertencias: **8**. Incluyen falta de pruebas focalizadas para UI/API/worker, resultados build/lint solo declarados en las casillas de tareas, ausencia de conexión SQL runtime, fallback genérico para estados no definidos, respuesta 400 de validación, T05/T06 ausentes, discrepancia heredada RF05 y contexto indicado por el agente que no existe en el repositorio.
- No se ejecutaron builds, lint, tests, SQL ni migraciones. Las casillas `[x]` se registran como evidencia declarativa del backlog, no como resultados reproducidos ni logs de CI.
- La revisión es del árbol de trabajo actual; no se encontró evidencia de una revisión externa/PR para los archivos nuevos o modificados.

## Trazabilidad CA → tareas
| CA | Tareas | Resultado |
|---|---|---|
| CA-1 | T01, T03, T08, T09, T10 | Borrado lógico, endpoint y acción en el grid cubiertos. |
| CA-2 | T02, T03, T08, T09 | Permisos de borrado definidos en Application y consumidos por la UI mediante el endpoint. |
| CA-3 | T02, T04, T08, T09, T10 | Listado por organización/plazo, contrato HTTP y pantalla conectados. |
| CA-4 | T01, T02, T03, T08, T10 | El servicio limita restauración al creador; la UI consume la ruta aprobada y bloquea elementos vencidos. |
| CA-5/CA-6 | T03 | Auditoría `SOFT_DELETE` y preservación append-only según la decisión aprobada. |
| CA-7/CA-8 | T07, T10 | Worker de purga y rechazo/bloqueo de restauración no recuperable. |
| CA-9/CA-10 | T02, T03, T04, T08, T10 | Aislamiento explícito por organización; Dapper y EF Core usan la clave `DefaultConnection` en código. |

## Validaciones A–K
- **A. Spec ↔ Tasks:** los diez CA están trazados a tareas activas. T04/T07/T08/T09/T10 tienen sus criterios marcados `[x]`. T05/T06 no aparecen como tareas activas: `tasks.md` declara ocho tareas con IDs T01–T04 y T07–T10.
- **B. Arquitectura backend:** Domain → Application → Infrastructure → API se respeta en el flujo revisado. `TaskTrashController` depende de `ITaskTrashService` y no accede a DbContext, repositorios ni SQL.
- **C–D. Frontend y convenciones:** página, hook, API y DTO están en `features/tasks`; la ruta de papelera se aloja en el layout privado y el enlace queda bajo Tareas. La referencia visual se cumple estáticamente: el shell usa la misma marca, tipografía y valores de color que la Home pública; no se hizo validación renderizada/captura.
- **E. Acceso a datos:** T04 usa Dapper para lectura; comandos y purga se delegan al repositorio de Infrastructure. El filtro de organización es explícito y no se aplica autorización por membresía de proyecto en el MVP.
- **F. EF Core:** no se agrega entidad ni esquema; no se requiere migración ni otro `DbContext`. No se encontró aplicación automática de migraciones en este flujo.
- **G–I. DI, validación y mapeo:** Application registra `ITaskTrashService` y el validator; Infrastructure registra manualmente repositorios, fábrica Dapper y worker. El servicio valida `TrashTaskRequest`; la respuesta plana no requiere mapper adicional.
- **J. Documentación/API:** el controller documenta rutas y respuestas con XML comments y `ProducesResponseType`. No hay prueba focalizada del controller.
- **K. Dependencias/gaps:** no se observan ciclos ni brecha de aceptación que bloquee los criterios activos. La base SQL real, restricciones y comportamiento runtime no se verificaron.

## T04: lectura Dapper
- `TaskTrashReadRepository` proyecta únicamente `Id`, `Title` y `DeletedAt`; parametriza `OrganizationId` y el límite UTC de 30 días, filtra `IsDeleted`, no filtra por proyecto y propaga `CancellationToken`.
- El repositorio usa `IDbConnectionFactory`; `SqlConnectionFactory` lee `ConnectionStrings:DefaultConnection`, igual que la configuración EF Core en `Program.cs`. El wiring y el registro manual se confirman estáticamente, no que la cadena apunte a una base operativa.
- Existe test unitario de construcción del comando, parámetros, aislamiento, ventana temporal y normalización UTC. No ejecuta SQL Server y no fue ejecutado en esta revisión.

## T07: purgado
- El repositorio mantiene una conexión SQL abierta durante `sp_getapplock`, omite el lote si no adquiere el lock, vuelve a comprobar elegibilidad/organización por tarea, elimina dependencias en el orden declarado y usa una transacción corta por tarea.
- `TaskPurgeService` está registrado como hosted service y programa ejecuciones cada 24 horas. El código no elimina archivos físicos ni filas append-only, no genera `HARD_PURGE` y no ejecuta migraciones al iniciar.
- La revisión estática concuerda con la decisión PO del 2026-11-08 sobre filas de `Attachments`, `Comments`, `TimeEntries` y `Tasks`; no valida FK, transacciones ni `sp_getapplock` contra SQL Server.

## T08: API HTTP y servicio
- El controller implementa `GET /api/v1/TaskTrash` → 200 con `items`, `DELETE /api/v1/TaskTrash/{taskId}` → 204 y `POST /api/v1/TaskTrash/{taskId}/restore` → 204; no expone endpoint de purgado.
- El servicio obtiene actor/organización de `ICurrentUser`, permite borrar al creador o Manager/Admin y restringe restauración al creador. El controller traduce permisos a 403, tarea no encontrada en organización a 404 y conflicto de restauración a 409.
- El validator rechaza `Guid.Empty` y el controller devuelve 400; queda como advertencia de contrato, no como bloqueante.

## T09/T10: frontend
- T09 llama `DELETE /api/v1/TaskTrash/{taskId}` y solo invalida el grid tras éxito; la navegación muestra Papelera dentro de Tareas y `/tasks/trash` queda bajo `PrivateAppLayout`.
- T10 consume el listado y la restauración con las rutas aprobadas. `useTaskTrash` mantiene consultas separadas por sesión e invalida papelera y tareas al recibir éxito; la página expone estados de carga, error y vacío, muestra título/fecha UTC y no ofrece restauración tras vencer 30 días.
- Se revisaron `TaskDataGrid`, `PrivateNavigation`, `App`, `TaskTrashPage`, `useTaskTrash`, `taskTrashApi`, `tasksApi` y los estilos. Los tokens del shell privado (`ink`, azul, amarillo, coral, papel, muted y línea), la fuente y el símbolo de marca coinciden con la Home pública; no se ejecutó prueba visual en navegador.

## Advertencias ⚠️
1. **Pruebas focalizadas:** hay tests unitarios fuente para Domain, Application y el comando Dapper, pero no se encontraron pruebas focalizadas para `TaskTrashController`, el worker de purga, la página/hook/APIs ni las acciones/navegación T09/T10. No se ejecutó ningún test.
2. **Build/lint reportados:** los criterios de build de backend y build/lint frontend de T04/T07/T08/T09/T10 están marcados `[x]` en `tasks.md`; no hay salida de comando o CI asociada en el artefacto. Se registran como reportados, no verificados independientemente.
3. **SQL runtime:** el código comparte la clave `DefaultConnection`, pero no se abrió conexión ni se comprobó que EF Core y Dapper lleguen a la misma base, ni se validaron transacciones, FK o locks en SQL Server.
4. **Fallback de mensajes:** para errores HTTP no especificados, las APIs y vistas usan un mensaje genérico y una recuperación general; no asignan semántica nueva a esos estados. El fallback queda fuera del contrato funcional aprobado y no se trata como incumplimiento.
5. **400 para `Guid.Empty`:** DELETE/restore traducen el fallo de validación a 400, status que no aparece entre 403/404/409 definidos para errores de negocio. Confirmar si se acepta el comportamiento estándar de validación.
6. **T05/T06 ausentes:** el backlog activo enumera ocho tareas y no tiene secciones ni criterios para EP02-HU02.5-T05/T06. La única mención a T05 es la dependencia externa HU-02.3-T05 de T04; no demuestra que exista HU-02.5-T05. No se atribuye implementación ni revisión a esos IDs. Si siguen siendo necesarias, hace falta definición y trazabilidad; si se retiraron, documentar esa decisión.
7. **RF05 heredado:** RF05 todavía menciona borrar adjuntos del servidor, mientras la decisión específica de HU-02.5 excluye archivos físicos y T07 elimina metadatos. Para esta HU prevalece la decisión PO específica; queda la divergencia documental.
8. **Contexto no disponible:** no existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md` citados por la guía. Se consultaron `architecture.md`, `coding-standards.md` y los diccionarios de Workspace, Core Tracking y Cross-Cutting disponibles.

## Bloqueantes ❌
**Ninguno (0) para los criterios activos de la HU.** No se detectaron violaciones de capas, falta de DI para los servicios/repositorios implementados, acceso a DbContext desde el controller ni migración omitida por cambio de esquema. T05/T06 permanecen pendientes/bloqueadas por falta de definición/evidencia, pero no tienen criterios asignados en el backlog activo y no se consideran bloqueo global sin confirmar que sigan en alcance.

## Preguntas ❓
- ¿T05/T06 fueron retiradas intencionalmente del backlog activo o aún deben definirse y trazarse?
- ¿Se acepta 400 para `Guid.Empty` en DELETE/restore?

**Acción requerida:** mantener las excepciones PO del 2026-11-08; no borrar archivos físicos ni registros append-only. Antes de declarar la HU validada en ejecución, aportar evidencia de tests focalizados, build/lint y conexión SQL runtime. Este informe no ejecutó esas verificaciones ni modificó `spec.md`, `tasks.md` o código.
