# Especificación Funcional

## Metadata

- **Épica**: EP004 — Calendario
- **Fuente**: Propuesta funcional del PO y aclaración de alcance en conversación
- **Fecha**: 2026-11-15
- **Estado**: Validada por el PO (2026-11-15)

---

## HU-04.4 — Mostrar «Pendiente» para el estado ToDo

### Descripción

> Como persona usuaria, quiero que el estado interno `ToDo` se muestre como «Pendiente» en toda la aplicación, para usar el literal solicitado por el PO al consultar tareas.

### Precondiciones

- N/A: esta HU solo modifica presentación y no introduce precondiciones funcionales.

### Flujo Principal

1. La persona usuaria accede a una superficie de la aplicación que muestra el estado de una tarea.
2. Si el estado interno de la tarea es `ToDo`, la aplicación muestra el literal «Pendiente».
3. La persona usuaria continúa utilizando la superficie con el resto de estados y comportamientos sin cambios.

### Flujos Alternativos

- N/A: no se definen flujos alternativos para el cambio de literal solicitado.

### Flujos de Error

- N/A: el cambio de presentación no introduce nuevos errores ni modifica el manejo de errores existente.

### Criterios de Aceptación

- [ ] CA-1: En `CalendarPage.tsx`, las tareas cuyo estado interno es `ToDo` muestran «Pendiente».
- [ ] CA-2: En `DashboardHomePage.tsx`, las tareas cuyo estado interno es `ToDo` muestran «Pendiente».
- [ ] CA-3: En `CreateTaskModal.tsx`, la opción o etiqueta que representa el estado interno `ToDo` muestra «Pendiente».
- [ ] CA-4: En `TaskDataGrid.tsx`, las tareas cuyo estado interno es `ToDo` muestran «Pendiente».
- [ ] CA-5: En `TaskEditModal.tsx`, la opción o etiqueta que representa el estado interno `ToDo` muestra «Pendiente».
- [ ] CA-6: En `TaskHistoryPage.tsx`, las entradas que representan el estado `ToDo` muestran «Pendiente».
- [ ] CA-7: En `TaskKanbanBoard.tsx`, la columna, tarjeta o etiqueta que representa `ToDo` muestra «Pendiente».
- [ ] CA-8: En `TasksPage.tsx`, las tareas cuyo estado interno es `ToDo` muestran «Pendiente».
- [ ] CA-9: El identificador `ToDo` se conserva en los contratos e intercambios con la API y en los datos persistidos; no se cambia el enum/string, ni se requieren cambios o migraciones de datos.
- [ ] CA-10: Los literales de los demás estados y los comportamientos existentes, incluidas transiciones, filtros y permisos, permanecen sin cambios.

### Mockups / Referencias Visuales

> No se proporcionó mockup. El cambio solicitado es únicamente el literal visible del estado `ToDo`.

### Dependencias

- **Depende de**: Ninguna.
- **Bloqueada por**: Ninguna.

### Notas del PO

> Solicitud: «hay que hacer una HU en la epica 4 muy sencilla, hay que cambiar el literal de los estados Por Hacer a Pendiente». El PO aclaró que aplica en toda la aplicación. La evidencia local identifica `ToDo` mostrado como «Por hacer» en las ocho superficies enumeradas en los criterios de aceptación. Esta HU cambia solo el literal visible: no altera el enum/string de API, los datos persistidos, las transiciones, los filtros ni los permisos.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-04.4 | El PO aclaró que el cambio de literal aplica en toda la aplicación; la evidencia local delimita las superficies afectadas. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-04.4 | No se identifican datos funcionales faltantes para el cambio de presentación con el alcance aclarado. | Ninguno |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | No quedan preguntas funcionales pendientes; el PO confirmó el alcance global. | 2026-11-15 |