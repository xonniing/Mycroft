# Especificación Funcional

## Metadata

- **Épica**: EP004 — Calendario
- **Fuente**: RF 09 — Vista de Planificación y aclaraciones del PO del 2026-11-15
- **Fecha**: 2026-11-15
- **Estado**: Validada por el PO (2026-11-15)

---

## HU-04.1 — Consultar el calendario de trabajo

### Descripción

> Como persona usuaria autenticada, quiero consultar mis tareas en vistas semanales y mensuales, para entender cuándo vencen mis entregables y cómo se distribuye mi trabajo.

### Precondiciones

- [ ] La persona usuaria tiene una sesión autenticada.
- [ ] La ruta privada `/calendar` está disponible dentro del shell autenticado.

### Flujo Principal

1. La persona usuaria abre Calendario desde la navegación privada.
2. El calendario muestra inicialmente la semana actual, de lunes a domingo, según la zona horaria local del dispositivo.
3. Sin filtros manuales, el calendario muestra tareas asignadas a la persona usuaria activa cuyas fechas de vencimiento corresponden al periodo visible.
4. La persona usuaria cambia entre las vistas semanal y mensual.
5. El calendario presenta las tareas en el día que corresponde a su `DueDate`, manteniendo los filtros activos.

### Flujos Alternativos

**FA-1: Consultar «Mi Semana»**
1. La persona usuaria selecciona el filtro rápido «Mi Semana».
2. El calendario cambia a la vista semanal de la semana actual y conserva los filtros activos, incluidos los filtros manuales.

**FA-2: Cambiar de vista temporal**
1. La persona usuaria selecciona la vista semanal o mensual.
2. El calendario actualiza el periodo visible sin cambiar la ruta ni el filtro predeterminado de asignación.

### Flujos de Error

**FE-1: Error al cargar el periodo**
1. No se pueden cargar las tareas del periodo solicitado.
2. Se muestra el calendario vacío.

### Criterios de Aceptación

- [ ] CA-1: La ruta `/calendar` conserva el shell privado y solo muestra datos a una persona autenticada, conforme a HU-02.1.
- [ ] CA-2: La vista inicial es la semana actual, de lunes a domingo, calculada en la zona horaria local del dispositivo.
- [ ] CA-3: La persona usuaria puede cambiar entre vista semanal y mensual; ambas muestran el periodo correspondiente en la zona horaria local.
- [ ] CA-4: Cada tarea con `DueDate` dentro del periodo visible aparece en el día correspondiente a esa fecha.
- [ ] CA-5: Sin filtros manuales, el calendario muestra únicamente tareas asignadas a la persona usuaria activa.
- [ ] CA-6: «Mi Semana» cambia a la vista semanal de la semana actual y conserva los filtros activos.
- [ ] CA-7: La ruta, el shell privado y la acción rápida existente de creación conservan el comportamiento definido en HU-02.1.
- [ ] CA-8: La vista es utilizable en los viewports aprobados para el shell privado (360×640 y 1280×720 CSS px) y no produce desbordamiento horizontal.
- [ ] CA-9: Cada tarjeta muestra el título y el estado de la tarea; el estado usa el mismo color que en Kanban.
- [ ] CA-10: Las tareas sin fecha de vencimiento no aparecen en el calendario.
- [ ] CA-11: Cuando no hay tareas para mostrar, el calendario se presenta vacío.
- [ ] CA-12: Dentro de los filtros activos, se muestran las tareas no eliminadas cuyo `DueDate` vigente corresponde al periodo visible, independientemente de su estado actual.
- [ ] CA-13: El tramo de navegación se determina únicamente por el `DueDate` vigente de tareas no eliminadas. Si una tarea se reprograma, se considera su fecha nueva y no queda visible en la fecha anterior; si se elimina, no se considera. No se consultan fechas previas ni el historial de `DueDate`, y no hay un límite adicional de navegación.
- [ ] CA-14: Si falla la carga, se muestra el calendario vacío.

### Mockups / Referencias Visuales

> No se proporcionó mockup para el calendario. La ruta existente muestra actualmente un placeholder «Próximamente».

### Dependencias

- **Depende de**: HU-02.1 — shell y navegación privada; HU-02.3 — gestión de tareas y fechas de vencimiento.
- **Relacionado con**: RF 03 — gestión de tareas; RF 09 — vista de planificación; `.github/context/database/DB_Module_Workspace.md` para el campo `Tasks.DueDate`.
- **Bloqueada por**: Ninguna.

### Notas del PO

> La vista incluirá semana y mes, comenzará en la semana actual, iniciada el lunes, y usará la zona horaria local del dispositivo. Sin filtros manuales, el filtro por defecto muestra las tareas asignadas a la persona usuaria activa; se conservan los filtros manuales existentes conforme a CA-5, CA-6 y RF09. Las tarjetas muestran título y estado actual con el color usado en Kanban. Dentro de los filtros activos, se muestran tareas con fecha de vencimiento vigente de cualquier estado; las tareas eliminadas y las tareas sin fecha no aparecen. El tramo de navegación se basa únicamente en el `DueDate` vigente de tareas no eliminadas: una tarea reprogramada se considera solo en su fecha nueva y una tarea eliminada deja de considerarse. No se consultan fechas previas ni el historial de `DueDate`. Si no hay tareas que mostrar o falla la carga, el calendario queda vacío. No hay un límite adicional de navegación. La autorización para reprogramar se define en HU-04.2 y no sustituye ni amplía los filtros de visibilidad de esta HU. La funcionalidad de reprogramación con drag-and-drop se documenta por separado en HU-04.2. No se incorporan vistas de sprints o releases en esta solicitud.

### Advertencias de contexto local

> No se encontraron archivos dedicados `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Sí están disponibles y se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md`, `.github/context/database/DB_Module_Workspace.md` y `.github/docs/architecture/Arquitectura_Mycroft.md`; la advertencia se refiere a la ausencia de aquellos archivos dedicados, no a la ausencia total de contexto de base de datos o frontend.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-04.1 | El tramo de navegación y la visibilidad tras reprogramar o eliminar una tarea se basan en el `DueDate` vigente de tareas no eliminadas, sin consultar fechas previas ni historial. | Resuelta por el PO el 2026-11-15 |
| — | HU-04.1 | El filtro predeterminado de asignación y la conservación de filtros manuales no definen quién puede reprogramar; esa autorización pertenece a HU-04.2. | Resuelta por el PO el 2026-11-15 |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-04.1 | El criterio temporal para navegación no debe depender de valores antiguos de `DueDate` ni de tareas eliminadas. | Resuelto por el PO el 2026-11-15 |
| — | HU-04.1 | Debía distinguirse el filtro predeterminado/manual de asignación de la autorización para reprogramar. | Resuelto por el PO el 2026-11-15 |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Qué fechas determinan el tramo de navegación y qué ocurre tras reprogramar o eliminar una tarea? | Solo el `DueDate` vigente de tareas no eliminadas; una tarea reprogramada se considera en la fecha nueva, no en la anterior, y una eliminada no se considera. No se consulta el historial de fechas. | 2026-11-15 |
| 2 | ¿Qué tareas se muestran por defecto y cómo se relaciona esto con los permisos de reprogramación? | Por defecto se muestran tareas asignadas a la persona usuaria activa y se conservan los filtros manuales existentes conforme a CA-5/CA-6/RF09. La autorización para reprogramar no es un filtro de acceso del calendario y se define en HU-04.2. | 2026-11-15 |