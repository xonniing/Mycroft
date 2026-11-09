# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF05; RF06; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.5 — Papelera, restauración y purgado de tareas

### Descripción

> Como creador de una tarea, quiero eliminarla de forma recuperable y restaurarla desde la papelera, para corregir eliminaciones accidentales sin perder el historial.

### Precondiciones

- [ ] El usuario tiene sesión y acceso a la tarea en el workspace activo.
- [ ] La tarea no está purgada.

### Flujo Principal

1. El creador o un Manager/Admin autorizado solicita borrar una tarea.
2. El sistema marca la tarea como eliminada y registra `DeletedAt`.
3. El evento de borrado y la captura del título se guardan en la auditoría de negocio.
4. El usuario abre la papelera y consulta las tareas eliminadas que puede restaurar.
5. Dentro de los 30 días posteriores al borrado, el creador restaura una de sus propias tareas desde la papelera.
6. El sistema vuelve a habilitar la tarea sin borrar el evento histórico.
7. Un proceso nocturno purga los registros y metadatos persistidos de tareas que han superado el plazo de 30 días, sin eliminar archivos ni registros históricos de auditoría.

### Flujos Alternativos

**FA-1: Tarea no purgada**
1. El usuario abre una tarea eliminada dentro del plazo.
2. Puede restaurarla conforme a sus permisos.

### Flujos de Error

**FE-1: Usuario no autorizado**
1. Un usuario distinto del creador o sin rol Manager/Admin intenta borrar la tarea.
2. La operación se rechaza sin modificar tarea ni auditoría.

**FE-2: Tarea purgada o fuera de plazo**
1. Se solicita restaurar una tarea ya purgada o con más de 30 días en papelera.
2. El sistema rechaza la operación e informa que ya no se puede recuperar.

**FE-3: Restauración de tarea ajena**
1. Un usuario, incluido Manager/Admin, intenta restaurar una tarea que no creó.
2. El sistema rechaza la operación sin modificar la tarea ni la auditoría.

### Criterios de Aceptación

- [ ] CA-1: El borrado es lógico; registra `DeletedAt` y no elimina inmediatamente la tarea.
- [ ] CA-2: Solo el creador o un Manager/Admin puede borrar una tarea.
- [ ] CA-3: La papelera muestra las tareas eliminadas de todos los proyectos de la organización autenticada que estén disponibles para restauración dentro de 30 días.
- [ ] CA-4: Solo el creador puede restaurar sus propias tareas dentro de los 30 días; Manager/Admin no pueden restaurar tareas ajenas. El acceso respeta el aislamiento del workspace.
- [ ] CA-5: El evento `SOFT_DELETE` se registra de forma append-only con actor, organización, tarea, fecha y el `TaskSnapshot` v1 definido por RF06 y el diccionario Cross-Cutting, que conserva título, descripción y nombres originales de adjuntos.
- [ ] CA-6: La restauración no borra ni modifica el evento de eliminación ya auditado.
- [ ] CA-7: El worker de purgado se ejecuta diariamente y purga los registros y metadatos persistidos de una tarea cuando `DeletedAt` supera 30 días, sin eliminar archivos ni registros append-only de auditoría/historial.
- [ ] CA-8: Una tarea purgada no puede restaurarse.
- [ ] CA-9: Los datos de papelera y auditoría quedan aislados por organización/workspace; los ports/repositorios reciben y aplican explícitamente `OrganizationId` derivado de la sesión autenticada, sin depender de un global query filter aún no implementado ni filtrar por membresía de proyecto en el MVP.
- [ ] CA-10: La lectura de papelera usa Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; ambas tecnologías administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02.

### Mockups / Referencias Visuales

> No se proporcionan mockups.

### Dependencias

- **Depende de**: HU-02.1 para el shell; HU-02.2 para mostrar el evento; RF03 para tareas; RF06 para auditoría append-only.

### Notas del PO

> Puede borrar el creador o Manager/Admin. Solo el usuario creador restaura sus propias tareas durante los 30 días anteriores al purgado; Manager/Admin no restauran tareas ajenas. La eliminación lógica genera actividad que conserva el título. El purgado de registros de tarea se efectúa diariamente tras 30 días.
>
> Decisión del PO del 2026-11-06 para el MVP: el usuario tiene acceso a las tareas de todos los proyectos de la organización autenticada; no se aplica autorización por membresía de proyecto. Se mantienen los permisos de borrado/restauración definidos en esta HU y el aislamiento por `OrganizationId`. La gestión de acceso por proyecto de RF13 queda fuera del MVP.
>
> Decisión del PO del 2026-11-06: no se requiere generar un registro `HARD_PURGE` al purgar físicamente una tarea en el alcance actual; que el diccionario Cross-Cutting lo enumere como ejemplo no lo convierte en requisito.

> Decisión del PO del 2026-11-06 para el MVP: el almacenamiento y manejo de adjuntos queda fuera de alcance porque el PO no alojará archivos en ningún servidor. Esta HU no incluye carga, lectura, previsualización, descarga ni almacenamiento de archivos; el worker purga los registros/metadatos vencidos de la tarea sin eliminar archivos, y se conservan los registros históricos append-only de auditoría. El contrato `TaskSnapshot` v1 de auditoría definido por RF06 se mantiene sin cambios, incluidos sus campos y la lista `attachmentNames`; no se rediseña ni se define un proveedor o mecanismo alternativo.

> Aclaración del PO del 2026-11-06 para la consulta de papelera en el MVP: no se le aplica el objetivo de TTFB <300 ms de RNF02. No se configura un timeout de consulta a nivel de aplicación para forzar ese umbral; puede operar el timeout ya configurado para la base de datos/conexión. Dapper se mantiene como tecnología de lectura.
>
> Decisión del PO del 2026-11-06 para el MVP: la lectura Dapper de papelera y las escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa ni se autoriza réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.

> Decisión del PO del 2026-11-08 para el purgado físico: al purgar una tarea vencida se eliminan sus filas dependientes de `TimeEntries`, `Comments` y metadatos de `Attachments`, además de la tarea, respetando las FK `NO ACTION`. Esta operación es una excepción específica de purga a la inmutabilidad de `TimeEntries`; no autoriza su edición ni eliminación por otros flujos. No se eliminan archivos físicos ni registros append-only de auditoría/feed/transiciones.

> Decisión del PO del 2026-11-08 para el contrato de listado de papelera: `GET /api/v1/TaskTrash` responde `200` con `{ "items": [{ "id": UUID, "title": string, "deletedAt": datetime UTC }] }`. La respuesta incluye exclusivamente tareas aún recuperables dentro del plazo de 30 días; no incluye `projectName` ni otros campos. Según T10, si un elemento vencido apareciera de forma obsoleta, no debe ofrecerse su restauración.

> Decisiones técnicas aceptadas: con la ruta base `[Route("api/v1/[controller]")]`, el contrato HTTP es `GET /api/v1/TaskTrash` (200) para listar, `DELETE /api/v1/TaskTrash/{taskId}` (204) para borrado lógico y `POST /api/v1/TaskTrash/{taskId}/restore` (204) para restaurar. Se responde 403 por permisos insuficientes, 404 cuando la tarea no existe o no pertenece a la organización, y 409 cuando una tarea conocida no pueda restaurarse por su estado o plazo. No se expone endpoint de purgado físico.
>
> El worker coordina cada invocación/lote con un `sp_getapplock` exclusivo; si no obtiene el lock, omite esa ejecución. Cada lote vuelve a comprobar la elegibilidad y cada tarea se purga en una transacción corta, de forma reintentable e idempotente ante fallos. Los archivos quedan fuera del MVP y no se eliminan filas append-only de auditoría ni del feed.
>
> El borrado lógico, su registro de auditoría `SOFT_DELETE` (incluido `TaskSnapshot` v1 sin cambios) y el evento correspondiente del feed se guardan en la misma transacción SQL. El evento del feed va al almacenamiento append-only dedicado, separado de `UserActionLogs`, y conserva los campos funcionales de CA-8. No se amplía `UserActionLogs` ni `TaskSnapshot` para otros eventos.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.5 | Permisos de borrado y ventana de restauración confirmados por el PO. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 1 | HU-02.5 | No está explicitado el binding DI del repositorio de papelera en Infrastructure. | 🟡 Pendiente técnico |
| 2 | HU-02.5 | La lectura de papelera mantiene Dapper y queda exceptuada en el MVP del objetivo TTFB <300 ms de RNF02; no requiere un timeout de consulta a nivel de aplicación para forzarlo y puede operar el timeout ya configurado para la base de datos/conexión. La decisión PO del 2026-11-06 cierra el gate de réplica y determina el uso común de `ConnectionStrings:DefaultConnection`; sigue pendiente configurar y verificar su uso efectivo por Dapper y EF Core. | 🟡 Pendiente técnico |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿El purgado físico debe generar un registro `HARD_PURGE` además del evento de borrado lógico? El diccionario lo enumera como tipo posible, pero RF06 no define ese comportamiento. | No se requiere para el alcance actual de la HU. | 2026-11-06 |

### Decisiones técnicas pendientes

- Definir el binding manual del repositorio en Infrastructure.
