# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF02; RF03; RF05; RF10; RF16; RF06; RNF02; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.2 — Resumen de Home y actividad reciente

### Descripción

> Como usuario autenticado, quiero ver un resumen de tareas y actividad reciente de mi workspace activo, para conocer rápidamente el estado del trabajo.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y un workspace activo; los datos consultados pertenecen a la organización de esa sesión.
- [ ] Existen tareas o se puede presentar el estado vacío.

### Flujo Principal

1. El usuario abre `/dashboard`.
2. La Home presenta los indicadores de tareas pendientes y bloqueadas.
3. La Home presenta los cinco eventos más recientes del workspace activo, ordenados del más nuevo al más antiguo.
4. Cada evento muestra actor, acción, tarea, título histórico y fecha; los cambios de estado muestran además el estado anterior y el nuevo. Cuando la tarea fue borrada, se conserva su título y el evento no necesita enlazar a una tarea inexistente.
5. El usuario selecciona una tarea enlazada para continuar en la sección correspondiente.

### Flujos Alternativos

**FA-1: Sin eventos**
1. No hay eventos registrados para el workspace.
2. La Home presenta un estado vacío, sin datos ficticios.

**FA-2: Actividad parcial**
1. Algunas fuentes de eventos no están disponibles.
2. La interfaz comunica el estado de carga/error y no representa eventos no recibidos como si hubieran ocurrido.

### Flujos de Error

**FE-1: Error al cargar resumen o actividad**
1. Falla la lectura de los indicadores o del feed.
2. Se presenta un error recuperable y una opción para volver a intentar; no se ocultan errores como resultados vacíos.

### Criterios de Aceptación

- [ ] CA-1: La Home es un resumen; el grid de tareas se presenta en la sección Tareas y no se duplica en Home.
- [ ] CA-2: «Mis tareas pendientes» cuenta tareas asignadas al usuario actual en estados `ToDo`, `InProgress` e `InReview`.
- [ ] CA-3: «Tareas bloqueadas» cuenta todas las tareas en estado `Blocked` de todos los proyectos de la organización autenticada.
- [ ] CA-4: No se incluye el KPI de días restantes de sprint/hito en EP02.
- [ ] CA-5: El feed muestra los cinco eventos más recientes de todos los proyectos de la organización autenticada, conservando el historial y ordenando por fecha descendente.
- [ ] CA-6: El feed contempla creación de tarea, cambio de estado, asignación, creación de comentario y borrado lógico.
- [ ] CA-7: El evento de comentario se genera solo al crear un comentario, no al editarlo ni borrarlo.
- [ ] CA-8: Cada fila muestra actor, acción, tarea, título histórico y fecha. Los cambios de estado muestran además el estado anterior y el nuevo. Para tareas borradas, el evento conserva el título mediante una captura histórica.
- [ ] CA-8: Cada fila muestra actor, acción, tarea, título histórico y fecha. El nombre visible del actor se conserva tal como era al ocurrir el evento, incluso si su cuenta deja de estar disponible. Los cambios de estado muestran además el estado anterior y el nuevo. Para tareas borradas, el evento conserva el título mediante una captura histórica.
- [ ] CA-9: La Home respeta el aislamiento del workspace activo; el servicio deriva `OrganizationId` de la sesión autenticada y el puerto/repositorio aplica ese ámbito explícitamente en cada lectura, sin depender de un global query filter aún no implementado.
- [ ] CA-10: Las lecturas del dashboard usan Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; Dapper y EF Core administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02. Se conserva el objetivo de TTFB menor de 300 ms bajo las condiciones generales de RNF02.
- [ ] CA-11: Los errores de carga se informan y permiten reintentar; el estado vacío solo se muestra cuando la respuesta confirma que no hay datos.
- [ ] CA-12: La API expone `GET /api/v1/dashboard/stats` para los KPIs y `GET /api/v1/dashboard/activity` para la actividad. Ambas acciones requieren autenticación y derivan `OrganizationId` de la sesión. La actividad devuelve como máximo cinco eventos y `[]` si no hay eventos. La tarea técnica definirá los contratos de request/response y errores.

### Mockups / Referencias Visuales

> No se proporcionan mockups. RF02 define la Home operativa; el PO confirma que la Home tendrá resumen y que Tareas contendrá el grid.

### Dependencias

- **Depende de**: HU-02.5 para eventos de borrado; HU-02.6 para cambios de estado; HU-02.7 para comentarios; HU-02.3 para creación y asignación.
- **Relacionado con**: RF06 para trazabilidad de negocio y RNF02 para rendimiento de lecturas; la decisión PO del 2026-11-06 exceptúa al MVP del uso de réplica, no del objetivo de TTFB.

### Notas del PO

> Decisión del PO del 2026-11-06: se conserva todo el historial y solo se muestran los cinco eventos más recientes. Los cinco tipos son creación, cambio de estado, asignación, comentario nuevo y borrado. Cada evento presenta actor, acción, tarea, título histórico y fecha; los cambios de estado presentan también el estado anterior y el nuevo. El evento de borrado conserva el título y no necesita enlazar a una tarea inexistente. Los KPIs son únicamente de tareas: pendientes equivale a estados activos asignados al usuario; bloqueadas cuenta el workspace completo. La Home no muestra el grid ni el KPI de sprint/hito.
>
> Decisión del PO del 2026-11-06 para el MVP: el usuario tiene acceso a todos los proyectos y tareas de la organización autenticada. El feed y los KPIs incluyen todos sus proyectos; no se aplica autorización por membresía de proyecto. Se conserva el aislamiento por `OrganizationId`; la gestión de acceso por proyecto de RF13 queda fuera del MVP.
>
> Decisión del PO del 2026-11-06 para el MVP: las lecturas Dapper y escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.
> Decisión técnica aceptada: la actividad compartida se almacena en una tabla append-only dedicada al feed, separada de `UserActionLogs`. Cada evento se guarda en la misma transacción SQL que el cambio de negocio que lo origina. La consulta del feed usa Dapper contra la tabla dedicada. Se mantienen los campos funcionales de CA-8, sin fijar aquí nombre físico, columnas, esquema ni migración; esa concreción corresponde a las tareas técnicas. `UserActionLogs` y `TaskSnapshot` v1 siguen limitados a la auditoría de borrado y no se amplían para otros eventos.
> Decisión técnica aceptada: las lecturas se separan en `GET /api/v1/dashboard/stats` para KPIs y `GET /api/v1/dashboard/activity` para los cinco eventos más recientes. El feed devuelve como máximo cinco eventos y una lista vacía (`[]`) cuando no hay eventos. Ambas acciones requieren autenticación y derivan `OrganizationId` de la sesión. La tarea técnica definirá los DTOs, las respuestas HTTP y los errores; esta especificación no fija esos contratos.
> Decisión del PO del 2026-11-06: cada evento conserva el nombre visible del actor tal como era al ocurrir el evento, para mostrarlo aunque la cuenta deje de estar disponible. El nombre se captura en el evento; los detalles de persistencia se definen en las tareas.
>
> Decisión técnica aceptada: la actividad compartida se almacena en una tabla append-only dedicada al feed, separada de `UserActionLogs`. Cada evento se guarda en la misma transacción SQL que el cambio de negocio que lo origina. La consulta del feed usa Dapper contra la tabla dedicada. Se mantienen los campos funcionales de CA-8, sin fijar aquí nombre físico, columnas, esquema ni migración; esa concreción corresponde a las tareas técnicas. `UserActionLogs` y `TaskSnapshot` v1 siguen limitados a la auditoría de borrado y no se amplían para otros eventos.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.2 | Tipos de eventos, contenido visible, alcance, cantidad y retención confirmados por el PO el 2026-11-06. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 3 | HU-02.2 | RF02 todavía prescribe grid y KPI de sprint/hito en Home, en contradicción con el alcance aprobado para EP02. Esta HU conserva la decisión específica aprobada; RF02 no se modifica en esta fase. | 🟡 Desalineación documental |
| 4 | HU-02.2 | Los contratos HTTP de request/response y errores para las acciones de KPIs y actividad siguen pendientes de definición en las tareas técnicas. | 🟡 Pendiente técnico |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Qué zona horaria debe usar la interfaz para presentar la fecha de cada evento? | Los timestamps se almacenan y transportan en UTC; la interfaz los presenta convertidos a la zona horaria local detectada por el navegador. | 2026-11-06 |
| 2 | Si la cuenta del actor deja de estar disponible, ¿debe conservarse su nombre visible en los eventos históricos? | Sí. Cada evento conserva el nombre visible del actor tal como era al ocurrir, para mostrarlo aunque la cuenta deje de estar disponible. | 2026-11-06 |

### Decisiones técnicas pendientes

- Aplicar `OrganizationId` como ámbito explícito en el puerto/repositorio de lectura, derivado de la sesión autenticada; no asumir que ya existe un global query filter.
- Definir los contratos HTTP de request/response y errores para `GET /api/v1/dashboard/stats` y `GET /api/v1/dashboard/activity` en las tareas técnicas; las rutas y su separación ya están decididas.
- Asignar los registros manuales de DI del servicio de aplicación y del repositorio de lectura a sus respectivas capas.
- La decisión PO del 2026-11-06 cierra el gate de réplica para el MVP. Sigue pendiente configurar y verificar que Dapper y EF Core usen efectivamente `ConnectionStrings:DefaultConnection`; no se presupone que esa configuración o implementación ya exista.