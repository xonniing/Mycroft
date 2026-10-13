# Informe de Coherencia — HU-00.3 Core Tracking y colaboración

**Revisión:** 2026-10-12. Se releen `spec.md`, `tasks.md`, el reporte previo, decisiones PO y contextos locales disponibles.

## Resumen Ejecutivo
- Estado general: ✅ **Planificación coherente y apta**. La integración de las tareas consumidoras de identidad queda secuenciada tras los entregables de HU-00.5 y sus gates técnicos.
- Bloqueantes: **0**.
- Advertencias: **0**.
- Riesgos residuales aceptados por PO: **1**, no bloqueante.
- Backlog: **35 tareas (T01-T35), 88 archivos nuevos y 14 existentes modificados** según el resumen de `tasks.md`.
- Cobertura: **13/13 CA** tienen referencias a tareas existentes. Referencias comprobadas contra los IDs de la HU.
- No se ejecutaron builds, tests, migraciones ni `database update`; las pruebas planificadas no se consideran evidencia de ejecución.

## Validaciones ✅

### Spec ↔ Tasks
| CA | Tareas trazadas |
|---|---|
| CA-1 | T01, T05, T11, T16, T22, T23, T28 |
| CA-2 | T01, T05, T23, T25, T28, T34 |
| CA-3 | T01, T05, T11, T16, T25, T28 |
| CA-4 | T15, T16, T22, T23, T30 |
| CA-5 | T01, T05, T16, T23, T28 |
| CA-6 | T02, T07, T12, T18, T24, T26, T28, T31, T35 |
| CA-7 | T03, T08, T13, T19, T20, T22, T24, T26, T28, T29, T31, T35 |
| CA-8 | T03, T08, T13, T19, T20, T22, T24, T26, T29 |
| CA-9 | T10, T11, T12, T13, T14, T16, T17, T18, T19, T22, T29 |
| CA-10 | T04, T06, T14, T15, T17, T22, T23, T25, T28, T30, T34 |
| CA-11 | T03, T08, T19, T20, T22, T24, T26, T31, T35 |
| CA-12 | T11, T16, T22, T23 |
| CA-13 | T22 |

- ✅ Las referencias de la matriz apuntan a tareas T01-T35 existentes. T27/T33 configuran pruebas; T32 alinea el diccionario. Planificar una prueba no satisface por sí solo el criterio que esta debe verificar.
- ✅ T25 cubre únicamente CA-2/CA-3/CA-10; T34 prueba el contexto temporal recibido, la divergencia de zona/reloj del navegador, transiciones DST, fechas inclusivas y error por día ausente. No se inventa un código HTTP para este último rechazo.
- ✅ RF03 se traza a T08, T13, T19, T20, T26 y T35; T23 es la API de Time Tracking y no pertenece a RF03. T25 cubre únicamente CA-2/CA-3/CA-10. T25/T26 incluyen JSDoc contextual, no documentación mecánica.
- ✅ RF06 se identifica como auditoría y RF07 como sincronización ADO; ninguno se atribuye a Time Tracking. RF03 corresponde a tareas de adjuntos y colaboración según su alcance.
- ✅ Las dependencias internas están ordenadas y sin ciclos identificados: Domain precede a Application/Infrastructure; T09 y T21 registran DI manual; API/UI/pruebas dependen de sus implementaciones y configuración.
- ✅ La dependencia de identidad está planificada: HU-00.5 tiene spec validada, 16 tareas y Clarifier con cero bloqueantes. T05-T08 consumen `HU-00.5/EP00-HU005-T14` (`ICurrentUser`); T23/T24 dependen explícitamente de T14 y T15 (adaptador desde el principal JWT validado); T30/T31 dependen de T14 para los contratos de servicio. Ninguna tarea acepta `UserId` del payload.

### Arquitectura y decisiones aprobadas
- ✅ Domain no depende de Infrastructure; Application usa contratos; Infrastructure implementa repositorios/adaptadores; Controllers dependen de Application. No se plantea acceso directo a DbContext, conexiones o SQL desde Controllers. Se conserva un único `MycroftDbContext`.
- ✅ T09/T21 registran servicios, validadores, repositorios y adaptadores manualmente, mediante interfaces. EF Core se asigna a escrituras y Dapper a la lectura del hilo.
- ✅ T10-T14 contemplan configuraciones Fluent API; T22 genera/revisa migración, snapshot y script. Solo CI aplica migraciones; no se prevé `database update` local ni auto-migración al iniciar la API.
- ✅ La estructura frontend usa `features/{feature}` con servicios, hooks, tipos y componentes separados. T33 añade Vitest y React Testing Library conforme a las guías locales, sin dependencias de producción.
- ✅ T09 limita FluentValidation a campos requeridos/forma, sin duplicar reglas de Domain. T23-T24 contemplan metadata OpenAPI y comentarios XML útiles con soporte existente, sin añadir Swagger. T25-T26 acotan JSDoc a casos donde explica reglas o efectos.
- ✅ T05 define `TimeContextDto` con `TimeZoneId` configurado y `serverNowUtc` del reloj UTC servidor; T23 lo expone en modo read-only; T25 consume ambos para marcar fechas futuras sin confiar en reloj/zona del navegador. El servidor sigue siendo autoridad.
- ✅ La resolución de wall-times usa `TimeZoneInfo` explícito configurado por entorno, rechaza horas DST inexistentes/ambiguas con 400, persiste/compara UTC y trunca fracciones de minuto. T34 cubre la diferencia de zona/reloj.
- ✅ Ausencias: días completos inclusivos, CLR `DateOnly`/SQL `DATE`, `Vacation = 1` y `SickLeave = 2`; se rechazan solapamientos y cualquier imputación que toque fechas locales ausentes, incluido cruce de medianoche.
- ✅ Adjuntos: una carga por petición, varias peticiones permitidas, máximo inclusivo 10,485,760 bytes por archivo sin límite agregado de negocio; se valida contenido real. `Attachments` conserva XOR, FKs reales y consistencia tenant. Todas las FK son `NO ACTION`; no se persiste `StoragePath` ni campos/tabla descartados.
- ✅ Comments: el hilo proyecta `FullName`, no `AvatarUrl`; autoría y autorización se mantienen. El borrado elimina bytes/metadatos/comentario por pasos explícitos, sin comunicar éxito parcial.
- ✅ `TimeEntries` referencia Task sin `ProjectId`; el proyecto se deriva mediante `Tasks.ProjectId`.

## Dependencia de integración de identidad (no bloqueante de planificación)
- ✅ La HU de autenticación ya está identificada y descompuesta como `HU-00.5`; T14 define el contrato `ICurrentUser` en Application y T15 adapta el principal JWT validado. No queda una dependencia de diseño sin resolver para planificar HU-00.3.
- La ejecución de T05-T08 queda secuenciada tras el entregable T14. La integración de endpoints de T23/T24 queda secuenciada tras T14 y T15; las pruebas T30/T31 usan los contratos de servicio disponibles tras T14 y no sustituyen la autenticación con JWT/Claims simulados.
- La integración completa respeta además los gates técnicos del Clarifier de HU-00.5: cerrar la configuración JWT antes de T09/T12 y concretar la atomicidad del estado/consumo OTP antes de T03/T07. Son gates acotados a esas tareas de HU-00.5, no bloqueantes de la coherencia ni de la planificación de HU-00.3.
- En todos los casos, el actor proviene exclusivamente de `ICurrentUser` y, para los endpoints, del adaptador sobre el principal validado; nunca de `UserId` recibido en payload.

## Advertencia ⚠️
No quedan advertencias de coherencia en la revisión actual. La referencia obsoleta de T23 bajo RF03 ya no aparece en `tasks.md`; la tabla vigente limita RF03 a las tareas de adjuntos y colaboración correspondientes.

Los contextos separados `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md` no existen. No se elevan a advertencia: las directrices relevantes están disponibles en `architecture.md`, `coding-standards.md` y los diccionarios modulares de base de datos; las tareas frontend indican condicionalmente leer esos archivos si existen.

## Riesgo residual aceptado por PO
- **Objeto huérfano si falla también la compensación de carga (T08).** Se requiere compensación inmediata y logging cuando falle la persistencia SQL; una compensación fallida no puede comunicarse como éxito. La reconciliación posterior de objetos huérfanos queda fuera de esta HU como riesgo residual aceptado por PO. No es un bloqueo ni se propone ampliar el alcance.

## Validación pendiente
- CA-4 requiere prueba concurrente reproducible en SQL Server (T15/T30); CA-5 requiere resultados verificables (T28). Las suites T27-T35 y los criterios de build/lint siguen pendientes de ejecución.
- No se ejecutaron builds, tests, migraciones ni `database update`; este informe evalúa coherencia de planificación, no implementación.

**Acción requerida:** mantener la secuencia de ejecución de los consumidores de identidad tras los entregables HU-00.5 y sus gates técnicos aplicables; no iniciar la integración de endpoints antes de T14/T15.

**Único archivo modificado:** `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/clarifier-report.md`.
