# Informe de Coherencia — HU-03.8

## Resumen Ejecutivo
- Estado general: ⚠️ Coherente; se autoriza la implementación con advertencias no bloqueantes.
- Bloqueantes encontrados: 0.
- Advertencias encontradas: 5.
- CA-12 y CA-13 están incorporados en la spec y en tareas separadas para persistencia, API y ambas superficies de UI. El código actual de PATCH aún no comprueba `Project.IsArchived`; T07/T09/T14 ya asignan explícitamente esa corrección y sus pruebas, por lo que es trabajo pendiente de implementación, no una omisión de planificación.
- El error HTTP 500 preexistente del historial sigue expresamente fuera de alcance.

## Validaciones ✅

### Spec ↔ Tasks y trazabilidad CA-1..CA-13
- ✅ La tabla de `tasks.md` asigna tareas a cada CA-1..CA-13. T01-T14 cubren Domain, Application, Infrastructure, API y Frontend; no se identifican tareas ajenas al alcance funcional.
- ✅ CA-1..CA-4: detalle y precarga, campos de creación, motivo condicional y validación/límite de 255 caracteres quedan cubiertos por T02/T04/T09/T10/T11.
- ✅ CA-5..CA-7: persistencia y `UpdatedAt` UTC, historial/actividad y una sola representación lógica del cambio quedan cubiertos por T01/T05/T06/T08/T12/T13.
- ✅ CA-8..CA-11: organización y actor autenticados, errores sin falso éxito, concurrencia y conservación de creación/borrado lógico se reflejan en T01-T03/T06/T09-T11.
- ✅ CA-12: T01/T03/T06/T09/T10/T11 exigen que el servidor rechace la edición archivada con `409 Conflict` y `ProblemDetails.detail` exactamente «Este proyecto está archivado y no admite modificaciones». La edición no debe alterar tarea, `UpdatedAt` ni eventos. T06 incluye prueba focalizada de estado intacto y ausencia de transiciones/actividad; T09/T11 cubren contrato y superficie de edición.
- ✅ CA-13: T01/T03/T07/T09/T14 exigen que PATCH status consulte server-side `Project.IsArchived`, rechace antes de mutar estado/campos/`UpdatedAt` o agregar transición/actividad, y responda `409 Conflict` con el mismo detalle exacto aprobado. T07 exige test de repositorio; T09 test de mapeo del controller; T14 test de UI Kanban, alerta accesible y rollback al estado previo.
- ✅ La UI de edición y el Kanban distinguen el 409 por proyecto archivado del conflicto concurrente y no presentan el cambio rechazado como exitoso.

### Edición, eventos y concurrencia
- ✅ La decisión de motivo-only está inequívoca en FA-4, CA-7 y T01/T06: cambiar el motivo mientras permanece `Blocked` es una edición ordinaria, persiste el motivo vigente y crea `TaskUpdated` con valores anterior/nuevo, sin transición.
- ✅ Si cambia el estado, T01/T06/T08/T12/T13 especifican una única transición lógica con todos los campos cambiados; no se agrega `TaskUpdated` aparte. La representación se conserva en las tablas que leen historial y actividad, sin duplicar la entrada del feed.
- ✅ El no-op se diferencia en Domain y T06: no muta ni llama a `SaveChanges`, no avanza `UpdatedAt` y no crea eventos.
- ✅ T05 especifica `UpdatedAt` e `IsDeleted` como tokens de concurrencia; T06 comprueba la marca esperada y traduce `DbUpdateConcurrencyException` a conflicto. T07 avanza `UpdatedAt` en la persistencia de una transición para que una edición cargada antes del PATCH quede obsoleta.
- ✅ T06 persiste tarea y eventos en una misma llamada a `SaveChanges`; `ActivityFeedRepository.Append` agrega al `DbContext`. Se exige que un fallo no deje una edición/evento parcial.

### Arquitectura, RF15 y migración
- ✅ Capas y contratos respetan Domain → Application → Infrastructure → API. Lecturas usan Dapper; escrituras EF Core; Controllers consumen Application y no acceden directamente a `DbContext`.
- ✅ Los repositorios/servicios se consumen por interfaces. Los repositorios existentes ya están registrados manualmente en Infrastructure DI; T03 registra el nuevo validador en Application DI. No falta tarea de DI para una implementación nueva.
- ✅ RF15 US-PRJ-03 CA 1.2 y `DB_Module_Workspace.md` requieren bloquear escrituras sobre tareas de proyectos archivados. La creación existente ya filtra `IsArchived`; T06 y T07 extienden la protección server-side a PUT y PATCH, respectivamente.
- ✅ T05 incluye configuración Fluent API, snapshot, diccionarios y migración EF Core; mantiene los eventos históricos append-only y prohíbe aplicar la migración o añadir migración automática al inicio.
- ✅ T08/T12/T13 preservan la lectura de eventos históricos sin detalle. El 500 histórico del historial no se investiga ni corrige en esta HU.

## Advertencias ⚠️

1. **Pruebas de escenarios de negocio:** están exigidas pruebas focalizadas para los rechazos archivados en repositorios, controller y ambas superficies UI. No se exigen explícitamente tests para no-op, motivo-only, transición con varios campos, concurrencia/tenant ni fallo de `SaveChanges` que verifique atomicidad. Añadir o enlazar pruebas para esos comportamientos durante la implementación; no impide iniciar el trabajo.
2. **Contexts ausentes:** no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`, aunque los cita `.github/agents/clarifier.md`. Se contrastó con todos los contextos presentes: arquitectura, estándares y los cuatro diccionarios DB, además de las instrucciones globales y patrones de código disponibles.
3. **Backfill histórico:** no hay acceso a los datos desplegados para verificar que cada tarea actualmente `Blocked` tenga un motivo recuperable. T05 prohíbe inventar motivos o reescribir eventos y condiciona la migración a verificar las fuentes y definir la conducta si faltan. Es una comprobación previa a aplicar la migración, no un bloqueo actual de implementación ni una pregunta PO con los datos aún desconocidos.
4. **Colisión entre PATCH simultáneos:** T05 habilita el token `UpdatedAt`, pero T07 no precisa cómo traducir un `DbUpdateConcurrencyException` causado por dos transiciones PATCH simultáneas ni exige ese test. Definir su mapeo a conflicto sin éxito/evento parcial al implementar; la spec solo exige explícitamente evitar sobrescrituras en la edición concurrente.
5. **Documentación de contratos:** T09 no especifica metadata OpenAPI/Swagger para las respuestas nuevas, y las tareas no piden XML comments/JSDoc cuando aporten contexto no evidente. Considerar la recomendación de `coding-standards.md` sin ampliar la funcionalidad.

## Bloqueantes ❌
- Ninguno. No se detecta una aclaración funcional pendiente del PO que impida autorizar la implementación.

## Preguntas ❓
- No quedan preguntas funcionales pendientes sobre archivado, HTTP 409, mensaje, eventos, no-op o concurrencia de edición. Si el chequeo del backfill encuentra motivos históricos irrecuperables, resolver su tratamiento antes de aplicar la migración; no inferir ni inventar datos.

---

**Acción recomendada:** autorizar la implementación de T01-T14. Mantener `IsArchived` como guardia server-side en PUT y PATCH, con tests focalizados de no mutación/eventos y del mensaje exacto en ambas superficies. Completar pruebas adicionales indicadas en advertencias, verificar datos históricos antes de aplicar la migración y mantener el 500 histórico fuera de alcance.