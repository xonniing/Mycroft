# Informe de Coherencia — HU-05.3 Vista mensual y selección de fecha/hora de imputación

## Resumen Ejecutivo
- Estado de revisión: **implementación completada, sin bloqueantes técnicos ni funcionales**.
- Criterios revisados: **11/11** (CA-1 a CA-11), trazados a las **8/8 tareas completadas**.
- Bloqueantes formales según las instrucciones SDD locales: **0**.
- Advertencia residual: la latencia del endpoint mensual no tiene SLA propio; no es un gate de esta HU.
- `spec.md` figura **Aprobada** y `tasks.md` registra las ocho tareas como **Completadas**. Esta actualización documenta implementación y validación.

## Estado del pipeline SDD
- ✅ `.github/copilot-instructions.md` exige una spec validada, un `tasks.md` con la tarea atómica descompuesta y un `clarifier-report.md` sin ❌ bloqueantes. Los tres artefactos existen; la spec está Aprobada, el backlog contiene ocho tareas atómicas y esta revisión no encuentra bloqueantes.
- ✅ Las instrucciones no exigen que el PO apruebe por separado `tasks.md`; el backlog ya registra la implementación completada.
- ✅ El resumen de `tasks.md` y sus ocho estados se sincronizaron con la spec aprobada y la implementación completada.
- ℹ️ Aprobar el backlog por separado puede ser una recomendación de gestión del equipo, pero no es una condición normativa en las instrucciones locales. La instrucción distinta de esperar aprobación del programador antes de ediciones masivas de código sigue aplicando al trabajo de implementación; no equivale a exigir aprobación del PO sobre las tareas.
- **Dictamen SDD**: implementación completada tras la aprobación de la spec; los estados de las tareas reflejan el cierre.

## Validaciones ✅

### Spec ↔ Tasks
La matriz de `tasks.md` relaciona los once criterios vigentes con las siguientes tareas:

| Criterio | Tasks | Evaluación |
|---|---|---|
| CA-1 | T07 | ✅ Grilla principal de mes completo y ancho completo. |
| CA-2 | T02, T07 | ✅ Cálculo por fecha local, total, color y ausencia justificada. |
| CA-3 | T02, T03, T04, T05, T07 | ✅ Mes actual limitado a hoy; celdas futuras vacías y sin lectura. |
| CA-4 | T07, T08 | ✅ T07 selecciona el día sin abrir modal; T08 abre «Imputación» por acción independiente y precarga ese día como fecha inicial. |
| CA-5 | T06 | ✅ Acciones y modales separados; sin edición ni eliminación. |
| CA-6 | T01, T06 | ✅ Campos fecha/hora independientes y wall-time existente. |
| CA-7 | T01, T02 | ✅ Cruce de medianoche, instante/zona del servidor y reglas vigentes. |
| CA-8 | T01, T06 | ✅ Errores 400/409 y presentación sin conversión del navegador. |
| CA-9 | T06 | ✅ Tipos y rango inclusivo de ausencia, 400 genérico y sin datos médicos. |
| CA-10 | T04, T05, T06, T07, T08 | ✅ Ruta, sesión, shell, permisos y navegación existentes. |
| CA-11 | T02, T03, T04, T05 | ✅ Lectura mensual agregada sin cambiar contratos vigentes. |

- ✅ No quedan ambigüedades funcionales abiertas para el PO. La aclaración final determina expresamente que pulsar una celda habilitada solo selecciona el día; después, la acción separada «Imputación» abre su modal con esa fecha como inicio. No es necesario volver a preguntar por el click.
- ✅ La política distingue el mes mostrado de la fecha seleccionada: la vista inicia en el mes actual según la fecha local del servidor, permite navegar solo hacia meses anteriores y mantiene el mes seleccionado al elegir un día. Application rechaza meses futuros, incluye el mes pasado completo y limita el actual a hoy local; las celdas restantes se muestran vacías/deshabilitadas sin consultar sus datos.
- ✅ Las reglas de HU-05.2 se conservan: repartir instantes por fecha local, sumar duraciones exactas por día y redondear hacia arriba una sola vez; una ausencia inclusiva marca `IsJustified` sin eliminar el total. La UI conserva verde `<= 8 h` y naranja `> 8 h`.
- ✅ T01/T06 mantienen los payloads y operaciones existentes. T05 conserva disponible la operación diaria y las mutaciones, añade la consulta mensual e invalida el resumen mensual al registrar imputación o ausencia; la vista mensual no dispara una consulta diaria. T04 añade una operación mensual sin cambiar el endpoint/DTO diarios, las altas ni la API de ausencias.
- ✅ Dependencias técnicas en general correctas: T02 → T03 → T04 → T05 → T07; T01 → T06 → T07; T08 depende de T01/T06/T07. La lectura mensual y los cambios de UI pueden desarrollarse en paralelo hasta su integración. T02 explicita el uso de HU-05.2 para reglas diarias.
- ✅ No se añaden entidad, esquema o migración. Application usa servicio/puerto y Infrastructure Dapper; API delega en Application. La ruta actual es Controller → servicio Application → puerto de lectura → repositorio Dapper; MediatR/CQRS en `architecture.md` es objetivo, pero no gobierna la ruta operativa actual, y las tareas no introducen handlers nuevos.

### API, seguridad y datos
- ✅ T04 exige que el endpoint mensual sea autenticado, delegue en Application y no reciba actor ni tenant del cliente; mes inválido/futuro se mapea a `400` antes de leer.
- ✅ T02 preserva las reglas de cálculo diario de HU-05.2 y obtiene actor/organización desde `ICurrentUser`; la zona y fecha local se derivan de `ITimeZoneProvider` y el reloj UTC del servidor.
- ✅ T03 especifica SQL parametrizado con aislamiento simultáneo por `UserId` y `OrganizationId` en las lecturas de imputaciones y ausencias, sin datos de otros tenants.
- ✅ CA-11 se implementa con `GET /api/v1/time-entries/monthly?year=YYYY&month=MM`, con respuesta limitada a fecha local, minutos y marca de ausencia (`LocalDate`, `TotalMinutes`, `IsJustified`). No devuelve entradas, tareas ni detalles médicos; el endpoint y DTO diarios permanecen intactos.
- ✅ T01 conserva `YYYY-MM-DDTHH:mm` como wall-time para `startTime`/`endTime`; las reglas de servidor, futuro, DST, persistencia UTC, solapamiento y ausencia de HU-05.1/HU-05.2 permanecen autoritativas.

### Frontend, modales y DI
- ✅ T05 mantiene tipos, servicio, hook y tests bajo `features/timeTracking/`; especifica token de sesión, `AbortSignal`, errores HTTP, clave por actor/mes e invalidación tras ambas mutaciones.
- ✅ T06 exige acciones y diálogos accesibles e independientes para imputación y ausencia, con tests de apertura, cierre, envío y error. T08 impide que la selección de celda o la acción «Imputación» active el modal de ausencia.
- ✅ T02 incluye registro manual del servicio mensual en `Application/DependencyInjection.cs`; T03 reutiliza el registro existente del repositorio de lectura en `Infrastructure/DependencyInjection.cs`, sin duplicarlo. El servicio depende de interfaz y no se propone assembly scanning.
- ✅ T02 exige extraer/reorganizar el algoritmo diario como rutina pura compartida; no duplicar límites locales, intersecciones, distribución ni redondeo. La proyección mensual del puerto es interna y mínima (intervalos y rangos inclusivos), separada del DTO de presentación y sin datos de tarea o médicos; se preservan los resultados diarios.
- ✅ El tenant se deriva de `ICurrentUser` en Application y las lecturas de imputaciones y ausencias se filtran por `UserId` y `OrganizationId` autenticados en Infrastructure; la API no acepta esos identificadores desde el cliente.
- ✅ La cobertura ejecutada incluye cálculo diario/mensual, límites de mes, reparto, redondeo y DST; T05 prueba mes inicial desde `serverNowUtc`/`TimeZoneId`, carga mensual, cancelación e invalidación tras ambas mutaciones. T07/T08 prueban por separado selección de celda y apertura de «Imputación»; T06/T08 conservan el modal de ausencia independiente.
- ✅ Se conserva en la spec la nota de identidad visual privada EP002, con referencia a `PublicHomePage.css` y `PublicHomePage.tsx`, sin ampliarla a nuevas reglas funcionales.

## Advertencias ⚠️
1. ⚠️ **SLA condicional del endpoint mensual**: los criterios de rendimiento de HU-05.1/HU-05.2 no incluyen el endpoint nuevo. Esto no bloquea la HU ni introduce un gate nuevo; cualquier SLA adicional requiere decisión del PO/equipo.

## Bloqueantes ❌
No se identifican bloqueantes técnicos, funcionales ni de planificación SDD. La spec figura **Aprobada** y `tasks.md` contiene las ocho tareas atómicas; las instrucciones locales no establecen la aprobación independiente del backlog como requisito.

La implementación se realizó tras la aprobación expresa del programador y de la spec; las tareas y este informe reflejan el cierre.

## Preguntas ❓
- **Sin preguntas funcionales pendientes para el PO.** En particular, el click solo selecciona la celda; la acción independiente «Imputación» abre el modal con la fecha seleccionada como inicio.
- El SLA del endpoint mensual es una advertencia condicional, no una pregunta bloqueante ni un requisito asumido.

## Cambios Necesarios
- **Para el pipeline SDD**: no se requiere ningún cambio adicional; la spec aprobada, las ocho tareas descompuestas y este informe sin bloqueantes satisfacen la regla local.
- No se requieren cambios adicionales para el pipeline SDD; `tasks.md` registra las ocho tareas como completadas.
- El SLA del endpoint mensual solo requiere acción si el equipo decide incorporarlo como gate de rendimiento; esa decisión no bloquea el estado actual.

**Verificación de implementación**: frontend, 33 archivos y 161 tests aprobados; build y lint aprobados. Backend: 199 tests aprobados y build de solución aprobado. Dos pruebas de integración SQL Server fueron omitidas porque no se configuró `MYCROFT_TEST_SQLSERVER_CONNECTION_STRING`; el fixture SQL compila y ubica filas de otros usuarios/tenants dentro del rango mensual. El test de hook confirma una única petición mensual y ninguna consulta diaria. `git diff --check` y diagnósticos del editor sin errores. El build frontend reporta un aviso no bloqueante por chunk minificado de aproximadamente 736 kB.

## Contexto no disponible

No se encontraron `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se usaron `architecture.md`, `coding-standards.md` y `.github/context/database/DB_Module_Core_Tracking.md`, junto con las instrucciones del repo y los artefactos funcionales indicados.