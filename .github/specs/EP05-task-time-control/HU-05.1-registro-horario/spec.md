# Especificación Funcional

## Metadata

- **Épica**: EP05 — Task Time Control
- **Fuente**: `.github/docs/functional-requirement/RF11_Time_Tracking.md`; `.github/docs/functional-requirement/RF03_Task_Engine.md`; `.github/docs/Index_Mycroft.md`; RNF01-RNF06 en `.github/docs/non-functional-requirement/`; decisiones de alcance del usuario del 2026-11-22; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/`.
- **Fecha**: 2026-11-22
- **Estado**: Validada por PO (2026-11-22)

---

## HU-05.1 — Registrar tiempo trabajado en tareas

### Descripción

> Como usuario autenticado, quiero registrar manualmente el inicio y fin del tiempo dedicado a una tarea, incluso en fechas pasadas, para mantener un registro preciso de mi jornada sin imputaciones futuras ni intervalos duplicados.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y el actor se obtiene de la identidad validada, nunca de un `UserId` recibido en el payload.
- [ ] La tarea seleccionada no está eliminada, su estado es `ToDo`, `InProgress`, `InReview` o `Blocked`, y pertenece a la misma organización que el usuario.
- [ ] La zona horaria local del servidor y el contexto temporal comunicado por el servidor están configurados.
- [ ] La ruta privada `/time-tracking` está disponible dentro del shell autenticado.

### Flujo Principal

1. El usuario abre Control horario y selecciona una tarea activa.
2. El usuario introduce el inicio y fin del intervalo en la hora local configurada del servidor, para hoy o una fecha pasada.
3. La interfaz impide elegir instantes futuros según la fecha/hora del servidor.
4. El sistema valida el intervalo, lo interpreta en la zona horaria configurada, lo convierte a UTC, calcula los minutos completos transcurridos y lo guarda asociado al usuario, tarea y organización.
5. La interfaz muestra el resultado o la duración devuelta por el servicio.

### Flujos Alternativos

**FA-1: Imputar una fecha pasada**
1. El usuario selecciona una fecha anterior a hoy.
2. El sistema permite introducir el intervalo si cumple las demás reglas de validación.

### Flujos de Error

**FE-1: Intervalo inválido o futuro**
1. El fin no es posterior al inicio, o uno de los instantes es posterior al instante actual.
2. El sistema rechaza la imputación; las fechas futuras se deshabilitan en la interfaz y el backend rechaza la petición con `400 Bad Request`.

**FE-2: Solapamiento**
1. El nuevo intervalo se cruza con otra imputación del mismo usuario.
2. El sistema rechaza la operación con `409 Conflict` y muestra «Conflicto de horario: Ya tienes una tarea en este rango».

**FE-3: Solicitudes concurrentes**
1. Dos solicitudes del mismo usuario intentan registrar intervalos solapados concurrentemente.
2. Como máximo se acepta una; la operación en conflicto se rechaza con `409 Conflict`.

**FE-4: Hora local ambigua o inexistente**
1. El intervalo contiene una hora local ambigua o inexistente por un cambio DST.
2. El backend rechaza la petición con `400 Bad Request`; la interfaz presenta el error sin reinterpretar la hora usando la zona del navegador.

**FE-5: Modificar o eliminar una imputación**
1. Se intenta actualizar o eliminar una imputación ya registrada.
2. El sistema rechaza la operación y conserva el registro original. RF11 no define un código HTTP para este rechazo.

### Criterios de Aceptación

- [ ] CA-1: Solo se puede crear una imputación para una tarea activa del mismo tenant que el usuario autenticado.
- [ ] CA-2: Se permiten rangos de hoy o fechas pasadas. Se exige `EndTime > StartTime`; cualquier instante futuro se rechaza en backend con `400 Bad Request` y no se ofrece como opción en el calendario de la interfaz.
- [ ] CA-3: El usuario introduce las horas en la zona local configurada del servidor; se persisten y comparan instantes UTC. El identificador de zona no se hardcodea ni se sustituye por la zona del host o del navegador.
- [ ] CA-4: La interfaz usa `TimeZoneId` y `serverNowUtc` comunicados por el servidor para calcular el límite de fechas futuras.
- [ ] CA-5: Las horas locales inexistentes o ambiguas por DST se rechazan con `400 Bad Request` y se presentan como error de validación, sin conversión alternativa en el cliente.
- [ ] CA-6: La duración es la diferencia transcurrida entre los instantes UTC, expresada en minutos completos truncando fracciones.
- [ ] CA-7: No se aceptan imputaciones que se solapen para el mismo usuario. La intersección se determina con `existing.StartTime < requested.EndTime && existing.EndTime > requested.StartTime`, filtrada por usuario autenticado y tenant. El rechazo responde `409 Conflict` con el mensaje definido en FE-2.
- [ ] CA-8: La garantía de no solapamiento también se cumple ante solicitudes concurrentes: no pueden confirmarse ambas imputaciones conflictivas.
- [ ] CA-9: Una imputación es inmutable; no se permite actualizarla ni eliminarla una vez registrada.
- [ ] CA-10: La interfaz conserva estados de carga, error y resultado, y comunica los errores de validación y conflicto devueltos por el servicio.
- [ ] CA-11: La vista conserva la ruta `/time-tracking`, la sesión y el shell privado existentes. Su identidad visual sigue la referencia vigente de Home pública indicada por RF11, sin alterar navegación, permisos ni flujos.
- [ ] CA-12: En cada una de tres ejecuciones consecutivas del benchmark, el percentil 95 de cada endpoint de lectura (`GET /api/v1/time-entries/context`, `GET /api/v1/time-entries/eligible-tasks`, `GET /api/v1/time-entries/daily`) es inferior a 300 ms, y el de cada endpoint de escritura (`POST /api/v1/time-entries`, `POST /api/v1/user-absences`) es inferior a 600 ms. Cada ejecución excluye dos minutos de calentamiento y mide durante cinco minutos con 30 usuarios concurrentes, cada uno enviando como máximo una solicitud por segundo (30 solicitudes/s agregadas), y una mezcla 80 % lecturas / 20 % escrituras válidas. El fixture contiene una organización, 50 usuarios, 100 tareas y 10.000 imputaciones históricas por usuario. El benchmark corre en un runner Linux x64 dedicado con recursos fijos y documentados, .NET 10 y SQL Server 2022; mide desde el inicio del request en la API hasta completar la respuesta HTTP, incluida la base de datos y serialización, excluyendo el arranque y la latencia de red/cliente. Se exige menos de 1 % de respuestas HTTP 5xx. El workflow conserva por ejecución el SHA, recursos, volumen semilla, p50, p95 y errores como artefacto.
- [ ] CA-13: Las consultas de lectura usan parámetros y no concatenan datos del usuario; el acceso se realiza por HTTPS conforme a RNF03.

### Mockups / Referencias Visuales

> No se proporcionó mockup funcional. La ruta existente `/time-tracking` es un placeholder privado. Para identidad visual se conserva la referencia indicada en RF11 a `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.

### Dependencias

- **Depende de**: HU-02.1 para el shell y la ruta privada; HU-00.5 para la identidad autenticada y el actor confiable. Reutiliza el modelo y las reglas de persistencia de TimeEntries implementados en HU-00.3.
- **Relacionado con**: RF11 — Time Tracking; RF03 — Task Engine, por la tarea activa asociada.
- **Traslado de alcance**: El PO asignó a EP05 la titularidad de los entregables RF11 pendientes que antes aparecían en HU-00.3/T05-T06, T09, T21, T23, T25, T30 y T34. La nota de traslado en `HU-00.3/tasks.md` conserva la trazabilidad; las demás capacidades de HU-00.3 no cambian.

### Notas del PO

> El alcance confirmado para EP05 es continuar el RF11 pendiente de HU-00.3; no se solicita un cronómetro de inicio/pausa/detención. Se conservan las reglas ya aprobadas de RF11 y HU-00.3: registro manual por rangos, horas UTC persistidas, prevención de futuro, solapamiento incluso concurrente, inmutabilidad, validación DST y actor autenticado.
>
> Aclaración PO del 2026-11-22: una tarea imputable no está eliminada y su estado es `ToDo`, `InProgress`, `InReview` o `Blocked`; se excluyen `Done` y las tareas eliminadas. El selector inicia con hoy, permite fechas pasadas y bloquea fechas futuras según el contexto temporal del servidor.
>
> Aclaración PO del 2026-11-22: CA-12 se mide mediante un workflow de rendimiento separado de las pruebas normales, con el protocolo reproducible descrito en el criterio. El umbral p95 se aplica individualmente a cada endpoint y las tres ejecuciones deben cumplirlo.
>
> RNF aplicables: RNF02 para latencia y segregación lectura/escritura; RNF03 para consultas parametrizadas, transporte HTTPS y registro de errores técnicos en el marco común del sistema. RNF01 establece disponibilidad, backup y despliegue a nivel de plataforma, sin criterios funcionales específicos añadidos a esta HU. RNF04 (Docker), RNF05 (Azure DevOps) y RNF06 (archivos) no aplican a este alcance de RF11.
>
> RF06 corresponde a auditoría y RF07 a sincronización Azure DevOps; no se incorporan como requisitos de Time Tracking.

### Advertencias de contexto local

> La auditoría documental de HU-00.3 del 2026-11-07 registra T23 (API), T25 (UI) y las pruebas relacionadas de Time Tracking como pendientes. HU-00.3 ya cubre este mismo alcance; este borrador no modifica ni sustituye sus tareas.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-05.1 | RF11 exige una tarea «activa», pero no define qué estados concretos califican como activos. | ✅ Resuelta por el PO el 2026-11-22: `ToDo`, `InProgress`, `InReview` y `Blocked`; excluye `Done` y eliminadas. |
| 2 | HU-05.1 | No se define el código HTTP para el rechazo de actualización o eliminación de imputaciones inmutables. | ❓ Pendiente |
| 3 | HU-05.1 | No se determina si EP05 reasigna/sustituye las tareas pendientes de HU-00.3 o si estas permanecen como titularidad del backlog anterior. | ✅ Resuelta por el PO el 2026-11-22: los entregables RF11 pendientes pasan a EP05. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-05.1 | La vista de historial diario y su paginación no pertenecen a esta historia de registro; el total y la lista diaria se descomponen en HU-05.2. | Fuera del alcance de HU-05.1; cubierto por HU-05.2. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿EP05 debe reasignar las tareas RF11 pendientes de HU-00.3 o conservarlas allí y limitarse a especificar lo que falta? | Trasladar a EP05 la titularidad de los entregables RF11 pendientes; la nota de HU-00.3 conserva la trazabilidad. | 2026-11-22 |
| 2 | ¿Se requiere un cronómetro activo de inicio/pausa/detención? | No; el alcance confirmado se limita a continuar RF11, que define registro manual por rangos. | 2026-11-22 |
| 3 | ¿Cómo se distribuye una imputación que cruza medianoche entre los totales diarios? | Se conserva literalmente el umbral de RF11 (≤8 h verde, >8 h naranja); la distribución por días queda pendiente de aclaración. | 2026-11-22 |
| 4 | ¿Qué estados de tarea permiten imputar y qué código HTTP corresponde a la inmutabilidad? | `ToDo`, `InProgress`, `InReview` y `Blocked`; excluye `Done` y eliminadas. No se expone operación de actualización/eliminación, por lo que RF11 no determina código HTTP para esas operaciones. | 2026-11-22 |