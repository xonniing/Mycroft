# Informe de Coherencia — HU-04.3

## Resumen Ejecutivo
- Estado general: ⚠️ Con advertencias
- Bloqueantes encontrados: 0
- Advertencias encontradas: 2

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los cinco criterios están trazados a seis tareas.
- ✅ Se cubren creación opcional, edición, limpieza de `DueDate` y la hora `00:00:00`.

### Arquitectura Backend
- ✅ Domain, Application e Infrastructure siguen sus responsabilidades; controller no accede a datos.
- ✅ Se reutilizan `ITaskRepository`, `ITaskService`, validadores y DI existentes; no hay servicio/repositorio nuevo que requiera binding.
- ✅ Dapper se conserva para lecturas y EF Core para escrituras.

### Arquitectura Frontend
- ✅ Tipos, modal de creación, modal de edición y pruebas se mantienen dentro de `features/tasks/`.
- ✅ La llamada HTTP se conserva en `tasksApi`; no se proponen llamadas API directas desde componentes.

### Entity Framework y datos
- ✅ `Tasks.DueDate` ya es nullable y está mapeado; no hace falta migración ni nueva configuración de entidad.

## Advertencias ⚠️

### Contexto y referencias
- ⚠️ No están disponibles `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se usaron los contextos disponibles y el código actual.
- ⚠️ La spec de HU-03.8 no está presente en `.github/specs`; la edición se verificó contra `TaskEditModal`, `TaskService` y el contrato existente. Conviene adjuntar esa referencia al backlog si se necesita validar reglas adicionales de edición.

### Documentación y convenciones
- ⚠️ El nombre de la HU dice “al crear tareas”, aunque CA-1 y sus tareas incluyen también todos los formularios de edición. No bloquea la implementación, pero puede renombrarse para reflejar el alcance completo.

## Bloqueantes ❌
- Ninguno.

## Preguntas ❓
- Ninguna funcional pendiente según la spec validada.

---

**Acción requerida**: ninguna para los puntos funcionales; considerar resolver advertencias antes de implementación conjunta con HU-04.2.
