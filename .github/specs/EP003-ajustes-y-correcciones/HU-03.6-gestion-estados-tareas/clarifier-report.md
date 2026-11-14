# Informe de Coherencia — EP003-HU-03.6

## Resumen Ejecutivo
- Estado general: ⚠️ Coherente técnicamente, sin bloqueantes; quedan advertencias menores.
- Bloqueantes encontrados: 0.
- Advertencias encontradas: 4.
- Preguntas funcionales abiertas: 0; queda una acción de sincronización de requisitos.

## Contexto Consultado

Se revisaron `spec.md`, `tasks.md`, `.github/copilot-instructions.md`, `.github/context/architecture.md`, `.github/context/coding-standards.md`, `.github/context/database/DB_Module_CrossCutting.md`, `.github/context/database/DB_Module_Workspace.md`, RF03, RF10 y la HU-02.3 dependiente. También se contrastaron el endpoint `POST /api/v1/tasks`, el contrato y validador de creación, las entidades de tarea y actividad, los repositorios EF Core/Dapper, el formulario y el historial de tareas, sus pruebas cercanas y la referencia visual indicada para las vistas privadas de EP002.

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. El directorio `.github/context/` contiene `architecture.md`, `coding-standards.md` y `database/`; las tareas reconocen la ausencia y se apoyan en patrones existentes.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ La HU se limita a elegir el estado inicial en «Nueva tarea»; excluye estados personalizados y un nuevo punto de menú.
- ✅ CA-1 a CA-7 tienen cobertura en T01-T06 según la matriz de trazabilidad.
- ✅ `Blocked` requiere motivo, `Done` registra `ClosedAt`, y el estado inicial debe verse en el historial.
- ✅ T01 → T02 → T03 → T04 y las ramas Frontend T05/T06 tienen dependencias acíclicas.
- ✅ La HU declara que las reglas de transición posteriores no cambian y T01/T05 lo reiteran.
- ✅ HU-02.3 se actualizó el 2026-11-14: su flujo, CA-10, notas del PO y descripción del POST remiten ahora a la selección del estado inicial de HU-03.6. `ToDo` ya no se impone como valor inicial.

### Arquitectura Backend y acceso a datos
- ✅ T01 se limita a Domain; T02 a Application; T03/T04 a Infrastructure. No se propone acceso a capas exteriores desde Domain ni acceso directo a datos desde Controllers.
- ✅ La escritura de tarea/evento queda en `TaskRepository` con EF Core; la lectura del historial queda en `TaskHistoryReadRepository` con Dapper.
- ✅ La consulta del historial conserva `TaskId` y `OrganizationId`; el repositorio de escritura valida que el proyecto pertenezca a la organización autenticada.
- ✅ El controlador existente usa `ITaskService` y el endpoint autenticado `POST /api/v1/tasks`; no se agrega una ruta ni se accede a `DbContext` desde el Controller.
- ✅ No se introduce un nuevo servicio ni repositorio que requiera registro DI. La configuración manual existente no necesita cambios por esta HU.
- ✅ Se mantiene un único `MycroftDbContext`.

### Validaciones y persistencia
- ✅ T02 extiende el `CreateTaskRequestValidator` existente para validar estado y motivo; no omite FluentValidation.
- ✅ T03 incluye la migración EF Core para la nueva columna nullable de motivo en `ActivityFeedEvents`; prohíbe aplicarla desde el entorno o al iniciar la API.
- ✅ La columna `NewStatus` de `ActivityFeedEvents` ya es nullable y está mapeada como `NVARCHAR(50)`, por lo que puede alojar el estado inicial sin cambiar el contrato de la transición.
- ✅ La restricción del motivo en `Blocked` está contemplada en Domain/Application; la tabla `TaskStatusTransitions` no se reutiliza para inventar una transición previa.
- ✅ No se necesitan mappers Entity ↔ DTO nuevos.

### Arquitectura Frontend
- ✅ El selector se ubica en `src/features/tasks/components/`, y el contrato de cliente en `src/features/tasks/types/`.
- ✅ La pantalla reutiliza `useCreateTask` y el cliente API existente; no propone llamadas HTTP directas desde componentes.
- ✅ Se prevén pruebas para el modal y el historial.
- ✅ La HU-02.3 que define la pantalla incluye el formulario de creación rápida; no se propone una ruta privada nueva.

## Advertencias ⚠️

### Consistencia de documentación de persistencia
- ⚠️ El resumen de `tasks.md` dice «2 migraciones EF Core», pero T03 describe una sola migración `AddTaskCreationStatusReason` con sus dos archivos habituales (`.cs` y `.Designer.cs`). Corregir el resumen para decir «1 migración EF Core (2 archivos)».
- ⚠️ `DB_Module_CrossCutting.md` no documenta actualmente la tabla `ActivityFeedEvents`. T03 pide actualizar el esquema respecto a `Reason`, pero debería especificar que se documenta también la tabla/campos relevantes, sin duplicar ni contradecir la migración existente `AddActivityFeedEvent`.

### Alcance de archivos y pruebas
- ⚠️ T01 incluye `ITaskRepository.cs`, aunque la interfaz actual recibe el objeto `Task` y no parece requerir cambio para persistir su nuevo estado/motivo. Mantenerlo en el alcance solo si la implementación confirma un cambio de contrato.
- ⚠️ Los directorios cercanos no contienen pruebas específicas de `TaskService`, creación de tareas ni consulta de historial; T02/T04 dejan la ruta de pruebas como directorio genérico. Conviene identificar los archivos de prueba nuevos/modificados durante la descomposición final para que la cobertura sea reproducible.

### Identidad visual EP002
- ⚠️ T05 modifica el modal privado de creación rápida definido en HU-02.3. La spec menciona mantener el diseño privado vigente, pero T05 no cita explícitamente como referencia normativa `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`. Preservar esa identidad visual, además de rutas, permisos y comportamiento funcional.

## Bloqueantes Resueltos

### Spec dependiente contradictoria — Resuelto el 2026-11-14
- `HU-02.3`, CA-10 y el flujo principal indicaban originalmente que toda tarea nueva iniciaba en `ToDo`, en conflicto con la selección obligatoria definida por HU-03.6.
- **Resolución**: se actualizó `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`. El flujo, CA-10, las notas del PO y el contrato de `POST /api/v1/tasks` indican que el usuario elige uno de los cinco estados vigentes, sin selección predeterminada. Se conserva `ToDo` como opción.

## Preguntas / Acción Requerida

- No quedan preguntas funcionales ni acciones bloqueantes. Las advertencias de persistencia, alcance de archivos/pruebas e identidad visual permanecen como observaciones no bloqueantes para la implementación.

---

**Acción recomendada**: el bloqueo documental está resuelto y la HU queda técnicamente descomponible. Atender las advertencias documentales indicadas durante la implementación.
