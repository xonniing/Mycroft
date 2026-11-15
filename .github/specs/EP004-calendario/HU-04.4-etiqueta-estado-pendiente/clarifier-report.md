# Informe de Coherencia — HU-04.4

## Resumen Ejecutivo
- Estado general: ✅ Implementada; advertencias no bloqueantes
- Bloqueantes encontrados: 0
- Advertencias encontradas: 3

## Estado de implementación — 2026-11-15
- T01 completada: las ocho superficies muestran «Pendiente» para `ToDo`, sin cambiar valores internos ni otros comportamientos.
- Vitest: 138/138 pruebas pasan en 30 archivos; build y lint frontend pasan.
- Build de la solución y backend: pasa; `git diff --check` no reporta problemas.
- Code-reviewer: aprobado, sin bloqueantes; advierte únicamente el tamaño del bundle generado por Vite.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los diez criterios de aceptación de la spec están trazados a `EP04-HU04.4-T01`.
- ✅ Spec y tarea cubren las ocho superficies: `CalendarPage`, `DashboardHomePage`, `CreateTaskModal`, `TaskDataGrid`, `TaskEditModal`, `TaskHistoryPage`, `TaskKanbanBoard` y `TasksPage`.
- ✅ T01 implementa el cambio exclusivo del literal visible asociado a `ToDo`, de «Por hacer» a «Pendiente», con pruebas para las ocho superficies, incluidas suites nuevas para Dashboard e historial.
- ✅ La cobertura de `TasksPage` ahora es explícita: `TasksPage.test.tsx` debe verificar tanto la opción «Pendiente» del filtro de estado como la celda de estado renderizada por `TaskDataGrid`.
- ✅ T01 requiere comprobar que las etiquetas de `InProgress`, `InReview`, `Done` y `Blocked` no cambien. Queda resuelta la advertencia de cobertura del informe anterior.

### Arquitectura y alcance
- ✅ Es un cambio de presentación frontend; no agrega servicios, repositorios, persistencia, endpoints ni dependencias de backend. No requiere DI ni migración.
- ✅ Los componentes y pruebas enumerados siguen la estructura feature-based existente.
- ✅ Se contrastaron los contextos locales disponibles: `.github/copilot-instructions.md`, `.github/context/architecture.md`, `.github/context/coding-standards.md` y los documentos de esquema por módulo en `.github/context/database/`. Para el contexto funcional se revisaron RF03, RF08, RF09 y RF10.

### Estado interno, contratos y comportamientos
- ✅ CA-9 conserva el identificador `ToDo` en contratos/intercambios con la API y en datos persistidos; no cambia enums/strings ni requiere migraciones. T01 mantiene `value: 'ToDo'` en los selectores y exige que las solicitudes de creación/edición sigan enviando `status: 'ToDo'`.
- ✅ La tarea distingue los literales visibles de los valores funcionales y establece que no se alteren filtros, transiciones ni permisos. Las pruebas existentes deben permanecer vigentes; las pruebas nombradas cubren el filtro/deep linking de `TasksPage`, el flujo Kanban con rollback y el rechazo de una reprogramación no autorizada en calendario.
- ✅ La tarea no introduce cambio de ruta, autorización, contrato ni interacción funcional; el alcance aprobado por el PO en la spec es global para las superficies identificadas.

## Advertencias ⚠️

### Requisitos documentales
- ⚠️ RF10 (`.github/docs/functional-requirement/RF10_Kanban.md`) todavía describe la columna como «To Do», mientras que la HU aprobada requiere que la representación Kanban de `ToDo` se muestre como «Pendiente». La aclaración global del PO y CA-7 resuelven el comportamiento de esta HU; conviene reconciliar el literal en RF10 en una actualización documental independiente. No bloquea T01.

### Contexto no disponible
- ⚠️ No están presentes `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Sí existen `.github/context/database/DB_Module_*.md`; el esquema de Workspace confirma que `Tasks.Status` mantiene los identificadores internos indicados. La ausencia de los otros archivos no bloquea esta tarea de presentación frontend.

### Build
- ⚠️ Vite informa que el chunk principal minificado supera 500 kB (720.06 kB; 211.45 kB gzip). El build termina correctamente y la HU solo cambia etiquetas; no es bloqueante.

## Bloqueantes ❌
- Ninguno.

## Preguntas ❓
- Ninguna pendiente para el alcance de HU-04.4; el PO confirmó el cambio global y exclusivamente visual.

---

**Acción requerida**: ninguna para T01; la HU está completada. Considerar la conciliación documental de RF10 por separado.