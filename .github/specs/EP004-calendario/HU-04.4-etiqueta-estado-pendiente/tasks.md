# HU-04.4 — Mostrar «Pendiente» para el estado ToDo

## Resumen
- Total de tareas: 1
- Capas afectadas: Frontend
- Archivos a crear: 2 (pruebas)
- Archivos a modificar: 13 (8 componentes y 5 pruebas existentes)
- Estimación total: 1-2 horas

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP04-HU04.4-T01 |
| CA-2 | EP04-HU04.4-T01 |
| CA-3 | EP04-HU04.4-T01 |
| CA-4 | EP04-HU04.4-T01 |
| CA-5 | EP04-HU04.4-T01 |
| CA-6 | EP04-HU04.4-T01 |
| CA-7 | EP04-HU04.4-T01 |
| CA-8 | EP04-HU04.4-T01 |
| CA-9 | EP04-HU04.4-T01 |
| CA-10 | EP04-HU04.4-T01 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Frontend

### [EP04-HU04.4-T01] [Refactorización] Mostrar «Pendiente» para ToDo en las ocho superficies

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/calendar/components/CalendarPage.tsx`
- Modificar: `mycroft.client/src/features/dashboard/components/DashboardHomePage.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- Modificar: `mycroft.client/src/features/calendar/components/CalendarPage.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`
- Crear: `mycroft.client/src/features/dashboard/components/DashboardHomePage.test.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskHistoryPage.test.tsx`

**Descripción**:
Cambiar únicamente el literal visible asociado a `ToDo`, de «Por hacer» a «Pendiente», en los mapas de presentación de las ocho superficies enumeradas. Mantener el valor interno `ToDo`, los demás literales y la lógica existente. Actualizar las pruebas cercanas para comprobar la presentación; las pruebas de creación y edición deben seguir verificando que se envía `ToDo`, no el texto traducido. Añadir cobertura específica para Dashboard e historial, que no tienen suites propias. La prueba existente de `TasksPage` debe cubrir tanto la opción del filtro de estado como la celda de estado que renderiza `TaskDataGrid`. Verificar también que los otros cuatro estados mantienen sus etiquetas.

**Criterios de aceptación**:
- [x] Cada una de las ocho superficies muestra «Pendiente» cuando el estado recibido es `ToDo`; las pruebas existentes se actualizan y las nuevas cubren Dashboard e historial.
- [x] Los selectores de creación y edición presentan «Pendiente» para la opción cuyo `value` sigue siendo `ToDo`; las solicitudes probadas continúan enviando `status: 'ToDo'`.
- [x] Calendario, historial, grid/listado, Dashboard y Kanban muestran el literal nuevo en sus respectivas representaciones de `ToDo`.
- [x] Los literales de `InProgress`, `InReview`, `Done` y `Blocked` no cambian; las pruebas verifican las etiquetas visibles.
- [x] No se modifican tipos/enum, contratos de API, valores persistidos, filtros, transiciones ni permisos; las pruebas existentes de estas conductas permanecen vigentes.
- [x] `npm run test --prefix mycroft.client` pasa.
- [x] `npm run build --prefix mycroft.client` pasa.
- [x] `npm run lint --prefix mycroft.client` pasa.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/context/architecture.md`
- `.github/specs/EP004-calendario/HU-04.4-etiqueta-estado-pendiente/spec.md`
- `mycroft.client/package.json`
- Los ocho componentes y las pruebas indicadas en **Archivos**.

## Advertencias
- No existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se deberá seguir la estructura y los patrones observados en el código existente y las convenciones generales disponibles.
- `.github/context/dependency-injection.md` tampoco existe; no es aplicable a esta tarea de presentación frontend.