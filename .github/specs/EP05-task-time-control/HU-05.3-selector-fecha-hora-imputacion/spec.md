# Especificación Funcional

## Metadata

- **Épica**: EP05 — Task Time Control
- **Fuente**: Aclaración del PO en esta conversación; `.github/docs/functional-requirement/RF11_Time_Tracking.md`; HU-05.1 y HU-05.2.
- **Fecha**: 2026-11-22
- **Estado**: Aprobada

---

## HU-05.3 — Vista mensual y selección de fecha/hora de imputación

### Descripción

> Como usuario autenticado, quiero consultar el resumen de control horario en una grilla mensual y acceder por separado a los formularios de imputación y ausencia, para revisar y registrar mi actividad por día.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y puede acceder a la ruta privada existente `/time-tracking`.
- [ ] Están disponibles las funciones vigentes de registro de imputaciones y ausencias y de consulta del resumen diario, conforme a HU-05.1 y HU-05.2.
- [ ] Está disponible el contexto temporal del servidor requerido por las reglas existentes de imputación.

### Flujo Principal

1. El usuario abre Control horario y consulta como vista principal una grilla a ancho completo del mes actual, determinado por la fecha local del servidor. Puede navegar hacia meses anteriores.
2. Para cada día consultable de la grilla, se presentan la fecha, el total diario, el color y la indicación de ausencia justificada conforme a HU-05.2. Los días posteriores a hoy dentro del mes actual aparecen vacíos y deshabilitados, y no se consultan sus datos.
3. Al pulsar una celda habilitada, el día correspondiente queda seleccionado en la grilla.
4. El usuario elige la acción separada para crear una imputación de tarea o para registrar una ausencia; cada acción abre su propio modal con el formulario y las acciones vigentes correspondientes. Si seleccionó un día, ese día queda preseleccionado como fecha inicial al abrir el modal de imputación.
5. En el modal de imputación, el usuario selecciona tarea y, para Inicio y Fin por separado, selecciona primero la fecha y después la hora en campos diferenciados.
6. Al enviar la imputación, el sistema combina la fecha y hora de cada extremo en los wall-times existentes y aplica las reglas vigentes de HU-05.1.
7. En el modal de ausencia, el usuario selecciona el tipo vigente y un rango de fechas inclusivo; el sistema aplica las reglas vigentes de HU-05.2.

### Flujos Alternativos

**FA-1: Imputación que cruza medianoche**
1. El usuario selecciona una fecha y hora de Inicio y una fecha y hora de Fin que pertenecen a días locales distintos.
2. El sistema conserva los extremos seleccionados y distribuye el tiempo entre los días locales que intersecta conforme a HU-05.2.

**FA-2: Registrar una ausencia de varios días**
1. El usuario selecciona el tipo de ausencia y sus fechas de inicio y fin.
2. El sistema considera ambos extremos días completos incluidos, conforme a HU-05.2.

### Flujos de Error

**FE-1: Instante futuro, rango inválido u hora DST**
1. La imputación representa un instante futuro según la zona configurada del servidor, no cumple `EndTime > StartTime` o contiene una hora local inexistente o ambigua por DST.
2. Se conservan las validaciones de HU-05.1; la solicitud inválida se rechaza con `400 Bad Request` y la interfaz presenta el error sin reinterpretar el wall-time con la zona del navegador.

**FE-2: Solapamiento de imputaciones**
1. El intervalo se solapa con otra imputación del usuario.
2. El sistema rechaza la solicitud con `409 Conflict` y la interfaz presenta el error vigente.

**FE-3: Ausencia solapada o imputación en fecha ausente**
1. El rango de ausencia se solapa con otra ausencia, o la imputación toca una fecha local cubierta por una ausencia.
2. Se conserva el rechazo vigente de HU-05.2: `400 Bad Request` genérico para rangos de ausencia solapados y rechazo de la imputación que toca una fecha ausente.

### Criterios de Aceptación

- [ ] CA-1: La grilla mensual es la vista principal, ocupa el ancho completo disponible y muestra todos los días del mes seleccionado. Al abrir la vista, el mes seleccionado es el actual, determinado según la fecha local del servidor; se permite navegar hacia meses anteriores y se sustituye el resumen aislado de un día.
- [ ] CA-2: Para cada día consultable se muestran la fecha, el total diario, el color y la indicación de ausencia justificada, conforme a HU-05.2. Las imputaciones se distribuyen por fecha local; se suman las duraciones transcurridas exactas del día y se redondea hacia arriba una sola vez al minuto entero. El indicador es verde para totales menores o iguales a 8 horas y naranja para totales superiores a 8 horas.
- [ ] CA-3: Los días posteriores a hoy dentro del mes actual se muestran vacíos y deshabilitados; no se consultan sus datos.
- [ ] CA-4: Al pulsar una celda habilitada, el día queda seleccionado en la grilla. Al abrir el modal con la acción separada de imputación, ese día queda preseleccionado como fecha inicial; el clic en la celda no abre el modal.
- [ ] CA-5: Hay acciones distintas para crear una imputación de tarea y registrar una ausencia. Cada acción abre su propio modal y conserva el formulario y las acciones vigentes de la operación correspondiente; esta HU no añade edición ni eliminación.
- [ ] CA-6: En el modal de imputación, Inicio y Fin tienen campos separados para fecha y hora. Cada par se combina en el wall-time local existente `YYYY-MM-DDTHH:mm` que se envía como `startTime` o `endTime`, sin reinterpretarlo mediante la zona horaria del navegador.
- [ ] CA-7: La separación de fecha y hora permite conservar intervalos válidos que cruzan medianoche. Se mantienen `EndTime > StartTime`, las fechas de hoy o pasadas, el límite de instantes futuros calculado con `TimeZoneId` y `serverNowUtc`, la interpretación del servidor y la persistencia/comparación UTC de HU-05.1.
- [ ] CA-8: Se conservan los rechazos de HU-05.1: `400 Bad Request` para rango inválido, instante futuro u horas locales DST ambiguas o inexistentes, y `409 Conflict` para solapamientos. La interfaz presenta los errores del servicio sin reinterpretar las horas.
- [ ] CA-9: El modal de ausencia conserva los tipos `Vacation` y `SickLeave`, los rangos de días completos inclusivos, el rechazo vigente de rangos solapados con `400 Bad Request` genérico y la ausencia de detalles médicos.
- [ ] CA-10: La vista conserva la sesión, el shell privado, la ruta `/time-tracking`, la navegación y los permisos existentes.
- [ ] CA-11: La API puede ofrecer una lectura agregada mensual para evitar consultas diarias en abanico. El contrato exacto y los detalles técnicos de esa lectura quedan para la descomposición; esta HU no los prescribe.

### Mockups / Referencias Visuales

> No se proporcionó mockup. El PO fija el mes inicial, la navegación hacia meses anteriores, el estado vacío y deshabilitado de días posteriores a hoy en el mes actual, y la preselección de fecha inicial al pulsar una celda. No se especifica la composición visual detallada.

### Dependencias

- **Depende de**: HU-05.1 — Registrar tiempo trabajado en tareas, para las reglas y acciones vigentes de imputación; HU-05.2 — Registrar ausencias y consultar el cómputo diario, para el resumen, los colores y las reglas de ausencia.
- **Relacionado con**: RF11 — Time Tracking.

### Notas del PO

> Aclaraciones PO de esta conversación: la grilla abre en el mes actual según la fecha local del servidor y permite navegar hacia meses anteriores. Los días posteriores a hoy dentro del mes actual aparecen vacíos y deshabilitados, sin consultar sus datos. Pulsar una celda habilitada solo la selecciona; la acción separada de imputación abre su modal con ese día preseleccionado como fecha inicial. La grilla ocupa el ancho completo como vista principal. Deben existir acciones separadas para crear imputación de tarea y registrar ausencia; cada una abre un modal con el formulario y las acciones vigentes. En la imputación, la fecha y la hora de Inicio y Fin se seleccionan en campos separados y luego se combinan.
>
> Se conservan las reglas aprobadas en HU-05.1 y HU-05.2: resumen por fecha local, color verde para totales ≤8 horas y naranja para >8 horas, distribución de intervalos que cruzan medianoche, wall-times existentes, límites de futuro, zona horaria configurada, rechazos DST y errores `400`/`409`; las ausencias mantienen los tipos actuales y fechas inclusivas.
>
> El PO autoriza una lectura agregada mensual en la API para evitar el fan-out de consultas diarias. El contrato exacto y los detalles técnicos quedan para la descomposición; esta especificación no define el endpoint ni su forma de solicitud o respuesta.
>
> Se conserva la directriz de identidad visual privada EP002: las vistas privadas de EP002, actuales y futuras, incluidos placeholders, siguen la referencia vigente de Home pública en colores, marca/logos, estilos y fuentes (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`). La directriz mantiene su alcance actual y no altera rutas, permisos ni flujos funcionales; esta nota no crea RF/RNF numerados nuevos.

## Ambigüedades Detectadas

No quedan ambigüedades funcionales abiertas tras las respuestas del PO. El contrato exacto y los detalles técnicos de la lectura agregada mensual quedan pendientes de la descomposición técnica.

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-05.3 | Aunque el PO autoriza una lectura agregada mensual para evitar consultas diarias en abanico, quedan por definir su contrato y detalles técnicos. | 🟡 Lo definirá el decomposer; esta especificación no prescribe una solución concreta |

## Preguntas Pendientes para la Descomposición Técnica

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Cuál será el contrato y cuáles serán los detalles técnicos de la lectura agregada mensual? | Pendiente de descomposición. El PO autorizó la lectura agregada mensual para evitar el fan-out de consultas diarias. | — |