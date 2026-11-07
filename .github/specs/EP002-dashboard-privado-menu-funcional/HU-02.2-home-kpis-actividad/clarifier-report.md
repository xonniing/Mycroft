# Informe de Coherencia — HU-02.2 Home, KPIs y actividad

## Resumen Ejecutivo
- Revisión de `spec.md`, `tasks.md`, instrucciones y contexto local disponible. T06 se implementó y verificó el 2026-11-07.
- Estado general: ✅ Sin bloqueantes de decisión. Las rutas y contratos base HTTP ya están incorporados en T04/T05; quedan tareas de implementación y verificación, no acuerdos pendientes.
- Tareas: **10/10**; criterios de aceptación funcionales: **11/11** trazados. CA-12 se verifica aparte como criterio técnico del contrato HTTP; el CA-8 duplicado en la spec se trata como un mismo criterio.
- Estimación: **10–20 h**. Archivos previstos: **20 crear, 5 modificar**.
- Bloqueantes de decisión: **0**; advertencias: **7**; preguntas PO abiertas: **0**.

## Trazabilidad CA → tareas
| CA | Tareas / dependencia | Resultado |
|---|---|---|
| CA-1, CA-4 | EP02-HU02.2-T06 | Trazados |
| CA-2, CA-3 | T01, T02, T03, T04, T06 | Trazados |
| CA-5 | T01, T04, T05, T06, T10 | Trazado; cinco eventos como máximo y orden descendente |
| CA-6 | T01, T05, T06, T07, T09, T10; productores HU-02.3-T12, HU-02.5-T03, HU-02.6-T09, HU-02.7-T06 | Trazado; cinco tipos acordados |
| CA-7 | T01, T05, T06, T07, T09, T10; productor HU-02.7-T06 | Trazado; el evento se genera solo al crear el comentario |
| CA-8 | T01, T05, T06, T07, T08, T09, T10; los mismos productores externos | Trazado; actor y título históricos se conservan; cambio de estado incluye estados anterior/nuevo |
| CA-9 | T01, T02, T03, T04, T05, T07, T08, T09, T10 | Trazado; ámbito explícito por `OrganizationId` |
| CA-10 | T02, T03, T04, T10 | Trazado; Dapper y EF Core usan `ConnectionStrings:DefaultConnection`; excepción de réplica solo para el MVP |
| CA-11 | T05, T06 | Trazado; error recuperable/reintento separado de estado vacío |
| CA-12 (técnico) | T01, T02, T03, T04, T05, T10 | Contrato base trazado en T04/T05: rutas, autenticación, respuestas, ámbito y errores |

## Validaciones
- **Spec ↔ Tasks:** 11/11 criterios funcionales trazados; CA-12, criterio técnico, también tiene tareas explícitas. T04 expone `GET /api/v1/dashboard/stats` y `GET /api/v1/dashboard/activity`; ambas requieren autenticación, derivan `OrganizationId` de la sesión, devuelven `200` con sus DTOs y no convierten errores en respuestas vacías. La actividad devuelve como máximo cinco eventos o `[]`. T05 consume ambas rutas por separado.
- **Backend y datos:** Domain define el evento inmutable y el contrato append; Application define DTOs, puertos y servicio; Infrastructure implementa lecturas con Dapper, append EF Core, migración y DI manual; API delega en Application. No se propone acceso directo del Controller a DbContext, repositorio o SQL. El evento se guarda en la misma transacción que su mutación y en almacenamiento separado de `UserActionLogs`.
- **Frontend:** tipos, servicio, hook y página están ubicados en la feature dashboard. El servicio consume los dos endpoints y el hook mantiene carga/error/éxito/vacío y reintentos por separado; no sustituye errores por resultados vacíos.
- **Actor histórico y fechas:** la decisión PO del 2026-11-06 conserva el nombre visible del actor en cada evento, aunque la cuenta deje de existir. T07/T01/T08/T09/T10 modelan, representan, persisten y leen ese snapshot; T06 lo muestra. La fecha se almacena y transporta en UTC y T06 la convierte a la zona horaria local detectada por el navegador.
- **DI, validación y dependencias:** los registros manuales de servicio y repositorios se asignan a Application/Infrastructure DI. No se introducen DTOs de escritura que requieran validador. Los productores de eventos dependen del append compartido; no se identifican dependencias circulares ni violaciones de capas.
- **Topología:** para el MVP, Dapper y EF Core usan la misma base y `ConnectionStrings:DefaultConnection`, cada uno administrando sus conexiones; no se usa réplica ni se comparte una instancia física `SqlConnection`. La configuración y funcionamiento reales siguen sujetos a implementación/verificación.

## Advertencias
1. Los contextos disponibles son `.github/context/architecture.md`, `.github/context/coding-standards.md` y diccionarios bajo `.github/context/database/`. No existen los archivos separados `database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`.
2. No hay global query filters implementados. Las tareas deben aplicar y probar explícitamente `OrganizationId` desde la sesión en cada puerto/repositorio de lectura, tal como especifican CA-9 y T01/T02/T08/T10.
3. RNF02 mantiene el objetivo de TTFB <300 ms. T02 y T10 lo incluyen, pero el cumplimiento requiere medición bajo las condiciones de RNF02; una compilación no lo demuestra. La excepción de no usar réplica en el MVP está decidida y no elimina el objetivo de latencia.
4. RF02 aún describe el grid en Home y el KPI de sprint/hito. La HU validada por PO los excluye y asigna el grid a Tareas; conviene alinear RF02 en una actualización documental independiente, sin bloquear esta HU.
5. La línea de transición no muestra estados anterior/nuevo si el DTO devuelve alguno nulo; el contrato permite nulabilidad, por lo que conviene acordar una regla específica para `TaskStatusChanged` o presentar un fallback.
6. El mismo error del resumen se renderiza en ambas tarjetas KPI; sería más claro mostrar un aviso único para el grupo de KPIs.
7. No hay tests focalizados para los estados de error/vacío de `DashboardHomePage`. Además, `tasks.md` solo tiene marcados los criterios de T06, aunque este informe registra T01-T10 implementadas; sincronizar esas casillas con la evidencia de implementación.

## Bloqueantes de decisión (0)
No se identifican. En particular, el contrato HTTP ya no es un gate: las rutas, autenticación, organización de sesión, respuestas exitosas y tratamiento de errores están incorporados en T04; T05 consume las dos rutas separadas.

## Trabajo de implementación pendiente
Actualización del 2026-11-07: T01–T10 están implementadas. T06 presenta solo los dos KPIs y hasta cinco eventos; mantiene los estados de carga, error/reintento y vacío, muestra snapshot de actor, transición anterior/nueva, fecha local y no enlaza los borrados. La ruta privada `/tasks/{taskId}/history` fue aprobada por el PO y registrada en HU-02.6; su pantalla funcional queda para HU-02.6-T10. Build y lint pasan; la suite frontend completa pasa (57/57). Playwright confirmó ambos viewports con respuestas API interceptadas. La configuración efectiva de `ConnectionStrings:DefaultConnection` y la medición RNF02 requieren entorno; la migración del feed se generó, pero no se aplicó. No se añadieron pruebas backend específicas.

## Preguntas PO abiertas (0)
No quedan preguntas abiertas al PO. La zona horaria local del navegador para presentar timestamps UTC y la conservación del nombre histórico del actor quedaron respondidas el 2026-11-06. La separación de rutas y contratos HTTP base también está acordada e incorporada en T04/T05.

## Decisiones cerradas
La actividad incluye creación, asignación, cambio de estado, comentario nuevo y borrado lógico; no genera eventos por editar o borrar comentarios. Se conservan el nombre visible histórico del actor, el título histórico y la fecha; solo los cambios de estado incluyen estado anterior/nuevo. El borrado no requiere enlace a una tarea inexistente. Los eventos se agregan en la misma transacción que la mutación de negocio, en una tabla append-only dedicada; `UserActionLogs` y `TaskSnapshot` v1 permanecen limitados a auditoría `SOFT_DELETE`. Las dos lecturas son independientes y autenticadas; la organización procede de la sesión. Nada de ello implica que la implementación esté completada.

**Acción requerida:** continuar con la pantalla funcional de historial en HU-02.6-T10. La ruta frontend acordada para enlaces desde Home es `/tasks/{taskId}/history`; la API sigue usando `GET /api/v1/tasks/{id}/history`.

## Revisión de código (2026-11-07)

- ✅ `dotnet build Mycroft.slnx`, `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` (43/43), `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.
- ⚠️ Se mantienen las advertencias de contrato nullable, mensaje de error duplicado y falta de tests focalizados anotadas arriba.
- La verificación no aplicó migraciones ni comprobó conexión SQL efectiva.
