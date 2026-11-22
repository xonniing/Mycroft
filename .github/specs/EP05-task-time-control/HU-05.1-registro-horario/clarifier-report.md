# Informe de Coherencia — HU-05.1 Registro horario

## Resumen Ejecutivo
- Estado general: ⚠️ **Lista para implementación con advertencias no bloqueantes**.
- Bloqueantes encontrados: 0.
- Advertencias encontradas: 4.
- Alcance revisado: `spec.md`, `tasks.md`, instrucciones locales del clarifier/decomposer, arquitectura y estándares, código actual de tracking, DI, rutas, tests y asignación RF11 en HU-00.3.
- El PO validó la HU el 2026-11-22. La spec registra los estados elegibles y el traslado de los entregables RF11 desde HU-00.3.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los CA-1 a CA-13 tienen referencias en la matriz de trazabilidad.
- ✅ La selección de fecha pasada/futura, DST, duración, solapamiento, inmutabilidad, autenticación, UI privada y seguridad tienen tareas asignadas.
- ✅ El backlog no propone edición/borrado de TimeEntry ni un cronómetro, en concordancia con RF11 y las decisiones registradas.
- ✅ Los estados elegibles usados en tasks coinciden con la respuesta PO del 2026-11-22: `ToDo`, `InProgress`, `InReview` y `Blocked`; se excluyen `Done` y eliminadas.

### Arquitectura Backend
- ✅ No se añaden entidades ni esquema. `TimeEntry`, `ITimeEntryRepository`, el repositorio EF, la configuración, el lock/transacción y la migración ya existen.
- ✅ La escritura usa repositorio EF; la lectura de tareas se asigna a un puerto de Application y una implementación Dapper en Infrastructure.
- ✅ Los Controllers dependen de servicios de Application; no se propone acceso directo a `DbContext`, repositorio o SQL desde API.
- ✅ Las dependencias principales siguen Application → Domain, Infrastructure → contratos de Application/Domain y API → Application.
- ✅ No se requiere nueva migración ni configuración Fluent API, porque no se modifica el modelo persistente.

### Inyección de Dependencias
- ✅ Hay tareas para el registro manual del servicio/validador en Application y de los servicios/repositorios existentes de tracking, lock, proveedor de zona horaria y `ITrackingTaskReadRepository` en Infrastructure.
- ✅ Se prohíbe assembly scanning y se usan contratos de interfaz para servicios y repositorios.

### Arquitectura Frontend
- ✅ Servicios, tipos, hooks y componentes están bajo `features/timeTracking/` siguiendo el camelCase ya establecido por el repositorio.
- ✅ La UI usa un servicio/hook para HTTP y mantiene la ruta `/time-tracking`, sesión y shell existentes.
- ✅ Las tasks incluyen estados de carga/error/resultado y preservan la directriz visual de la vista privada.
- ✅ No se añaden dependencias frontend; Vitest, React Testing Library y TanStack Query ya constan en `package.json`.

### Acceso a Datos y Pruebas
- ✅ El filtro Dapper está previsto con parámetros, `OrganizationId`, estado y exclusión de soft-delete.
- ✅ El proyecto xUnit existe; el cliente ya dispone de Vitest y script `test`.
- ✅ T07 exige una prueba de concurrencia real con dos conexiones SQL Server, no solo mocks o revisión estática.

## Advertencias ⚠️

### Verificación de RNF
- ✅ CA-12 tiene protocolo reproducible aprobado por el PO y descompuesto en EP05-HU051-T09. La ejecución y cumplimiento de umbrales permanecen pendientes.
- ⚠️ CA-13 cita HTTPS y parametrización; la parametrización aparece en T02, pero T03 no incluye un criterio de validación explícita de HTTPS. El HTTPS parece responsabilidad global del host/API.

### Contratos y pruebas
- ⚠️ T03 no fija rutas HTTP concretas para contexto temporal, tareas elegibles y creación. La spec tampoco define esos contratos; deben quedar documentados en la tarea de API antes de implementarla.
- ⚠️ T07 crea un workflow para SQL Server, pero no especifica cómo se provisiona el esquema de pruebas desde la migración existente. No se debe aplicar la migración a una base local o de Azure como parte de esta tarea.
- ⚠️ No se indica un mapper en `Application/Mappers/` para `TimeEntry` y sus responses, ni XML comments útiles/OpenAPI para los contratos públicos. Las guías locales los recomiendan cuando corresponda.

## Bloqueantes ❌

No quedan bloqueantes. Los dos bloqueantes de la revisión inicial se resolvieron el 2026-11-22:
- ✅ El PO validó la spec y se sincronizaron estados elegibles, titularidad del backlog y dependencias con la decisión de trasladar RF11 pendiente a EP05.
- ✅ T02 ahora exige el registro explícito de `ITrackingTaskReadRepository` con `TrackingTaskReadRepository` en Infrastructure DI.

## Preguntas ❓

### API
- ❓ ¿Qué rutas y formas de respuesta concretas corresponden a contexto temporal, listado de tareas elegibles y alta de imputación? La implementación puede seguir el versionado existente, pero la fuente del contrato debe quedar fijada antes de consumirla desde el cliente.
- ❓ ¿Se considera suficiente verificar que el host fuerza HTTPS conforme a la configuración común, o se exige una prueba específica de endpoint para CA-13?

## Contexto no disponible

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se contrastaron los contextos disponibles: `architecture.md`, `coding-standards.md` y los diccionarios de datos bajo `.github/context/database/`. No se ejecutaron builds, lint ni tests; este informe evalúa planificación, no implementación.

**Acción requerida**: ninguna para planificación. Las advertencias y preguntas abiertas no bloquean la implementación; documentar los contratos de endpoints al ejecutar T03.
