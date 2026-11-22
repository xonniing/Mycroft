# Especificación Funcional

## Metadata

- **Épica**: EP05 — Task Time Control
- **Fuente**: `.github/docs/functional-requirement/RF11_Time_Tracking.md`; `.github/docs/Index_Mycroft.md`; RNF01-RNF06 en `.github/docs/non-functional-requirement/`; decisiones de alcance del usuario del 2026-11-22; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/`.
- **Fecha**: 2026-11-22
- **Estado**: Validada por PO (2026-11-22)

---

## HU-05.2 — Registrar ausencias y consultar el cómputo diario

### Descripción

> Como usuario autenticado, quiero registrar vacaciones o bajas y consultar el total diario de horas imputadas, para tener en cuenta mis ausencias y visualizar el cómputo de mi jornada.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y el actor se obtiene de la identidad validada.
- [ ] La zona horaria configurada del servidor está disponible para determinar las fechas locales afectadas por una imputación.
- [ ] La ruta privada `/time-tracking` está disponible dentro del shell autenticado.

### Flujo Principal

1. El usuario abre la hoja de horas en la vista privada de Control horario.
2. La vista selecciona hoy por defecto; el usuario puede consultar hoy o una fecha pasada, nunca una fecha futura.
3. El usuario consulta el total diario de horas imputadas. El sistema distribuye la duración transcurrida exacta por fecha local y redondea hacia arriba una sola vez el total de cada día a minutos enteros; la UI aplica el umbral de color de RF11.
4. El usuario registra una ausencia seleccionando Vacation o SickLeave y un rango de fechas completas.
5. El sistema valida que el rango sea inclusivo y no se solape con otra ausencia del mismo usuario, y registra la ausencia sin guardar detalles médicos.
6. El sistema impide imputar trabajo en una fecha local cubierta por una ausencia.

### Flujos Alternativos

**FA-1: Registrar un rango de ausencia de varios días**
1. El usuario selecciona fechas de inicio y fin.
2. El sistema considera ambos extremos como días completos incluidos en la ausencia.

### Flujos de Error

**FE-1: Imputar una fecha ausente**
1. El intervalo de imputación toca una fecha local cubierta por una ausencia.
2. El sistema rechaza la imputación completa, incluso si el intervalo cruza medianoche.

**FE-2: Rangos de ausencia solapados**
1. El usuario registra un rango que se solapa con otra ausencia suya.
2. El sistema rechaza el nuevo rango con `400 Bad Request` genérico.

### Criterios de Aceptación

- [ ] CA-1: La hoja de horas inicia en hoy y permite consultar fechas locales pasadas, pero no futuras. Para cada fecha, suma la duración transcurrida exacta de las porciones de imputaciones que intersectan el día local y redondea hacia arriba una sola vez el total agregado al minuto entero. Usa verde cuando el total sea menor o igual a 8 horas y naranja cuando supere las 8 horas.
- [ ] CA-2: El sistema permite registrar los tipos de ausencia Vacation y SickLeave.
- [ ] CA-3: Los extremos de un rango de ausencia son días completos inclusivos; no se aceptan rangos solapados para el mismo usuario y el rechazo HTTP es `400 Bad Request` genérico.
- [ ] CA-4: No se persisten detalles médicos de la ausencia.
- [ ] CA-5: Una imputación se rechaza si cualquiera de las fechas locales tocadas por el intervalo está cubierta por una ausencia del usuario. La regla también se aplica si el intervalo cruza medianoche.
- [ ] CA-6: La UI indica que una fecha cubierta por ausencia queda justificada. La HU no calcula saldo ni cumplimiento global de jornada.
- [ ] CA-7: La interfaz conserva estados de carga, error y resultado, y refleja el rechazo de una imputación que toque una fecha ausente.
- [ ] CA-8: La vista conserva `/time-tracking`, la sesión y el shell privado. Su identidad visual sigue la referencia vigente de Home pública indicada por RF11, sin alterar navegación, permisos ni flujos.
- [ ] CA-9: Los endpoints de lectura y escritura de HU-05.2 cumplen, en cada una de tres ejecuciones consecutivas, el protocolo de carga definido en CA-12 de HU-05.1: p95 inferior a 300 ms por endpoint de lectura y a 600 ms por endpoint de escritura, con menos de 1 % de respuestas HTTP 5xx. Se usa el mismo runner Linux x64 dedicado, .NET 10, SQL Server 2022 y fixture semilla definido en HU-05.1; se conservan resultados por endpoint y ejecución como artefacto.
- [ ] CA-10: Las consultas de lectura usan parámetros y no concatenan datos del usuario; el acceso se realiza por HTTPS conforme a RNF03.

### Mockups / Referencias Visuales

> No se proporcionó mockup funcional. La ruta existente `/time-tracking` es un placeholder privado. Para identidad visual se conserva la referencia indicada en RF11 a `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.

### Dependencias

- **Depende de**: HU-02.1 para el shell y la ruta privada; HU-00.5 para la identidad autenticada. Reutiliza el modelo y persistencia de UserAbsence y la validación de imputaciones frente a ausencias ya implementados en HU-00.3.
- **Relacionado con**: RF11 — Time Tracking.
- **Traslado de alcance**: El PO asignó a EP05 la titularidad de los entregables RF11 pendientes que antes aparecían en HU-00.3/T05-T06, T09, T21, T23, T25, T30 y T34. La nota de traslado en `HU-00.3/tasks.md` conserva la trazabilidad; las demás capacidades de HU-00.3 no cambian.

### Notas del PO

> El alcance confirmado para EP05 es continuar el RF11 pendiente de HU-00.3; no se solicita un cronómetro de inicio/pausa/detención. Se conserva la codificación de color diaria de RF11: verde para totales ≤8 horas y naranja para totales >8 horas. Una imputación se divide por los días locales que intersecta. Para el resumen de cada día se suman primero las duraciones transcurridas exactas de todas sus porciones y se redondea hacia arriba una sola vez al minuto entero. Esto no cambia `DurationMinutes` persistido en TimeEntry, que continúa truncando fracciones conforme a RF11.
>
> Aclaración PO del 2026-11-22: la vista inicia en hoy, permite consultar fechas pasadas y bloquea fechas futuras. La HU muestra total diario, estado de color y justificación de ausencia; no calcula saldo, meta ni cumplimiento global de jornada. El solapamiento de rangos de ausencia se rechaza con `400 Bad Request` genérico.
>
> Aclaración PO del 2026-11-22: CA-9 comparte el protocolo reproducible de rendimiento definido en CA-12 de HU-05.1; se evalúan individualmente los endpoints de ambas HUs.
>
> RNF aplicables: RNF02 para latencia y segregación lectura/escritura; RNF03 para consultas parametrizadas, transporte HTTPS y registro de errores técnicos en el marco común del sistema. RNF01 establece disponibilidad, backup y despliegue a nivel de plataforma, sin criterios funcionales específicos añadidos a esta HU. RNF04 (Docker), RNF05 (Azure DevOps) y RNF06 (archivos) no aplican a este alcance de RF11.
>
> RF06 corresponde a auditoría y RF07 a sincronización Azure DevOps; no se incorporan como requisitos de Time Tracking.

### Advertencias de contexto local

> La auditoría documental de HU-00.3 del 2026-11-07 registra T23 (API), T25 (UI) y pruebas relacionadas de Time Tracking como pendientes a esa fecha. La decisión PO del 2026-11-22 trasladó esos entregables RF11 a EP05; `HU-00.3/tasks.md` conserva la trazabilidad del traslado.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-05.2 | No se define cómo repartir entre fechas locales la duración de una imputación que cruza medianoche. | ✅ Resuelta por el PO el 2026-11-22: dividir por fecha local y sumar duración exacta antes del redondeo diario. |
| 2 | HU-05.2 | El objetivo de «saber si se ha cumplido la jornada» no queda determinado por el color literal (≤8 h verde, >8 h naranja); no se especifica una jornada objetivo ni la interpretación del color verde. | ✅ Resuelta por el PO el 2026-11-22: esta HU muestra total y color, sin calcular cumplimiento global. |
| 3 | HU-05.2 | No se define el periodo ni la fórmula del «cómputo global» en que una ausencia queda justificada. | ✅ Resuelta por el PO el 2026-11-22: fuera de alcance; la UI solo marca el día ausente como justificado. |
| 4 | HU-05.2 | No se define el código HTTP para el rechazo de rangos de ausencia solapados. | ✅ Resuelta por el PO el 2026-11-22: `400 Bad Request` genérico. |
| 5 | HU-05.2 | No se determina si EP05 reasigna/sustituye las tareas pendientes de HU-00.3 o si estas permanecen como titularidad del backlog anterior. | ✅ Resuelta por el PO el 2026-11-22: trasladar a EP05 el alcance RF11 pendiente. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | — | No quedan gaps bloqueantes. La distribución diaria, el redondeo, el alcance visual y la titularidad de RF11 se aclararon con el PO. | Resuelto el 2026-11-22 |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿EP05 debe continuar el RF11 pendiente de HU-00.3? | Trasladar a EP05 la titularidad de los entregables RF11 pendientes; la nota de HU-00.3 conserva la trazabilidad. | 2026-11-22 |
| 2 | ¿Debe incluirse un cronómetro activo? | No; no se añade comportamiento no descrito por RF11. | 2026-11-22 |
| 3 | ¿Cómo se distribuye una imputación que cruza medianoche entre totales diarios? | Dividir por fechas locales; sumar primero la duración transcurrida exacta de todas las porciones del día y redondear hacia arriba una sola vez al minuto entero. `TimeEntry.DurationMinutes` sigue truncando fracciones según RF11. | 2026-11-22 |
| 4 | ¿Qué objetivo diario o periodo define «cumplir la jornada» y el «cómputo global»? | No se calcula cumplimiento ni saldo global en esta HU; solo se presenta el total diario, su color y si el día está justificado por ausencia. | 2026-11-22 |
| 5 | ¿Qué código HTTP debe usarse cuando se rechaza un rango de ausencia solapado? | `400 Bad Request` genérico. | 2026-11-22 |
| 6 | ¿EP05 reasigna tareas existentes o HU-00.3 conserva la titularidad de sus tareas pendientes? | EP05 asume la titularidad de los entregables RF11 pendientes; HU-00.3 conserva la nota histórica de traslado. | 2026-11-22 |