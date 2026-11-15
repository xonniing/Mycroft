# Informe de Coherencia — HU-04.2

## Resumen Ejecutivo
- Estado general: ⚠️ Sin bloqueantes
- Bloqueantes encontrados: 0
- Advertencias encontradas: 2

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los 12 criterios tienen tareas asociadas, incluida T07 para refrescar el calendario después de editar desde el modal.
- ✅ Las dependencias siguen HU-04.1 y HU-04.3; Domain → Application → Infrastructure → API → Frontend.

### Arquitectura Backend
- ✅ Acceso a datos mediante interfaces; lecturas Dapper y escrituras EF Core.
- ✅ Se incluyen validator, registros manuales de Application DI y se reutiliza `TaskRepository` existente.
- ✅ El acceso tenant-scoped, proyecto archivado y concurrencia están considerados.

### Arquitectura Frontend
- ✅ Hook, servicio y tipos están en `features/calendar/`; el modal reutilizado permanece en `features/tasks/`.
- ✅ La mutación contempla optimistic update, rollback y React Query.

### Entity Framework y datos
- ✅ No se agrega entidad ni columna: `DueDate` y `UpdatedAt` ya existen; no se necesita migración.

### Aclaraciones del PO
- ✅ El calendario se refresca tras editar desde el modal, conservando el periodo y filtros activos.
- ✅ Se sigue RF09: la persona asignada o una persona con rol Manager puede cambiar `DueDate`; la validación es server-side para el `PATCH` y cualquier ruta de edición que cambie el campo.
- ✅ La visibilidad predeterminada y los filtros manuales de HU-04.1 se conservan; el permiso de reprogramación no es un filtro del calendario.

## Advertencias ⚠️
- ⚠️ No están disponibles los contextos dedicados de DI, base de datos y arquitectura/estándares frontend, ni una spec local de HU-03.8. Se usaron los contextos disponibles, RF15 y el código de edición existente.
- ⚠️ T02 calcula `CanReschedule`, pero no indica explícitamente que la lectura devuelva `AssigneeId` o el contexto equivalente necesario para comparar con la persona autenticada. Añadirlo al contrato de lectura sin exponerlo como dato visible.

## Bloqueantes ❌
- Ninguno.

## Preguntas ❓
- Ninguna pendiente para el alcance validado.

---

**Acción requerida**: ninguna para los criterios funcionales. Durante la implementación, asegurar que el contexto de autorización expone la asignación necesaria y que la mutación invalida `['calendar-tasks']` al guardar correctamente.
