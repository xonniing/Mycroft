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

---

## Auditoría de implementación (2026-10-17)

**Branch:** `feature/master_add_entities_V5`. Esta sección complementa la revisión de coherencia del 2026-10-12; no sustituye evidencia de CI ni de SQL Server.

### Estado por tarea

| Estado | Tareas | Evidencia o gap principal |
|---|---|---|
| Completa por revisión estática | T01-T04 | Entidades Domain para imputación, comentarios, adjuntos y ausencias. |
| Pendiente | T05-T06 | Orquestación de imputaciones/ausencias y zona horaria; no se encontraron los servicios correspondientes. |
| Completa por revisión estática | T07-T08 | Servicios de Comments y Attachments, validación de autoría/carga y persistencia de adjuntos están presentes. |
| Parcial | T09 | Application registra Comments/Attachments, pero faltan los servicios y registros de TimeEntry/UserAbsence. |
| Completa por revisión estática | T10-T14 | Claves candidatas y configuraciones EF Core para las cuatro tablas de Core Tracking. |
| Parcial | T15-T16 | Lock/transacción y repositorio existen; faltan prueba SQL Server reproducible y la traducción completa del conflicto a HTTP 409. |
| Completa por revisión estática | T18 | Repositorios EF de comandos y query Dapper del hilo, con proyección `FullName` y fábrica SQL compartida. |
| Completa por revisión estática | T17, T19 | Repositorio de ausencias y repositorio de metadatos de adjuntos. La concurrencia de ausencias sigue pendiente de prueba SQL. |
| Completa por revisión estática | T20 | Storage en volumen persistente, opciones e inspector de firmas Magic Number presentes; falta prueba específica de integración. |
| Parcial | T21 | Hay registros explícitos para Comments, Attachments, Dashboard y Tasks; faltan los bindings de Core Tracking para TimeEntry/UserAbsence. |
| Completa como artefacto | T22 | Migración, Designer, snapshot y script generados y revisados estáticamente; no aplicados ni verificados en SQL Server/CI. |
| Pendiente | T23-T24 | APIs y flujos HTTP de tracking, comentarios y adjuntos; dependen de Application y, para el actor autenticado, de HU-00.5. |
| Pendiente | T25-T26 | Interfaces frontend de imputaciones/ausencias y colaboración/adjuntos. |
| Pendiente | T27-T31 | Proyecto/workflow de pruebas, pruebas Domain, integridad SQL, concurrencia y borrado reintentable. |
| Completa por revisión documental | T32 | El diccionario ya declara CLR `DateOnly` y SQL `DATE`. |
| Pendiente | T33-T35 | Configuración Vitest y pruebas de los flujos frontend. |

**Balance actualizado (2026-11-07):** 17 completas por revisión estática/documental, 4 parciales y 15 pendientes. Este balance no equivale al cierre de HU-00.3: CA-4 y CA-5 requieren evidencia reproducible que todavía no existe.

### Bloqueos y validación

- ❌ HU-00.3 no está implementada de extremo a extremo: faltan los flujos de Application/API, carga y almacenamiento real de archivos, UI y suites de pruebas exigidas para sus criterios funcionales.
- ⚠️ Las tareas consumidoras de identidad no pueden sustituir `ICurrentUser` ni el principal JWT con un `UserId` del payload o claims simulados. T05-T08 y T23-T24 deben seguir la dependencia declarada de HU-00.5/T14-T15; T09/T12 de HU-00.5 requieren resolver antes sus decisiones de seguridad JWT.
- ✅ `dotnet build Mycroft.slnx`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasaron localmente en la revisión, con advisories NuGet reportados.
- ⚠️ No hay proyecto de tests ni script frontend de tests en el branch auditado; no se ejecutaron pruebas. La migración se revisó estáticamente; no se aplicó ni se consultó SQL Server o CI.
- ⚠️ La revisión reportó `System.Security.Cryptography.Pkcs` 9.0.11 y `source-map-js` con advisories de seguridad. Deben revisarse a nivel de rama antes de aprobarla; no son hallazgos funcionales específicos de HU-00.3.
- ⚠️ No están disponibles `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; se usaron los contextos existentes.

**Conclusión de auditoría:** ❌ HU-00.3 no se puede cerrar todavía. Se puede avanzar en tareas sin dependencia de autenticación, pero completar los consumidores de identidad requiere hacer primero HU-00.5/T14-T15 y resolver sus gates técnicos. La integración funcional de esta HU debe reanudarse después de esos entregables; no se recomienda cambiar la spec para fingir independencia.

---

## Aclaración de planificación — Aplicación manual local de migraciones (2026-10-18)

**Decisión PO:** GitHub Actions conserva la aplicación automática de migraciones a Azure SQL durante el despliegue. El desarrollador puede aplicar migraciones manualmente a SQL Server local de Docker cuando lo necesite. No se permite auto-migración al iniciar la API ni al levantar Compose; Copilot no ejecuta ni aplica migraciones.

### Coherencia validada

- ✅ CA-13 distingue la aplicación automática de CI en Azure de la acción manual local del desarrollador.
- ✅ T36 asigna la documentación del flujo local y fija `localhost,1433` como destino, sin reutilizar la connection string de Azure ni exponer credenciales.
- ✅ T22 continúa generando y revisando la migración; no la aplica. El workflow de despliegue existente conserva su destino Azure.
- ✅ Las guías de agente/proceso y las tareas vigentes de migración se alinean con la excepción local manual.
- ✅ La API y Compose no aplican migraciones automáticamente.

**Bloqueantes de planificación para este cambio:** 0. T36 queda pendiente de implementación. No se ejecutaron builds, tests, comandos EF ni migraciones; la base local no se inició ni modificó.

---

## Actualización de implementación (2026-11-07)

- ✅ Implementados los comandos EF y la query Dapper de Comments de T18, con filtro explícito por `OrganizationId`, proyección `FullName` y reutilización de la fábrica `IDbConnectionFactory` compartida con `EP02-HU02.3-T05`.
- ✅ Implementados el contrato append y persistencia EF del feed requeridos para producir eventos al crear comentarios; comentario y evento se guardan en el mismo `MycroftDbContext`/`SaveChanges`.
- ✅ Implementados servicio de Comments, validación de autoría, manejo de adjuntos con storage persistente y limpieza idempotente previa al borrado SQL. Las rutas HTTP y el mapeo de propiedad a `403` siguen pendientes de T23-T24.
- ✅ Generada la migración `AddActivityFeedEvent` y actualizado el snapshot. No se aplicó a ninguna base de datos.
- ⚠️ No fue posible verificar una conexión SQL efectiva: `ConnectionStrings:DefaultConnection` y `CONNECTION_STRING` no están configuradas en este entorno. El código usa la clave compartida y no introduce una cadena alternativa.
- ✅ `dotnet build Mycroft.slnx` pasó; `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` pasó (43/43). No existen pruebas específicas de Comments/feed/adjuntos, por lo que su comportamiento de integración y SQL permanece sin verificar.
- ⚠️ La tabla de estado por tarea de esta auditoría sustituye el estado anterior fechado 2026-10-17 para T07-T09, T18 y T20-T21; las casillas individuales de `tasks.md` aún requieren reconciliación con esta evidencia.
