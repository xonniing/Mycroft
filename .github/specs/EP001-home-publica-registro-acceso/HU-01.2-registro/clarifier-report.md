# Informe de Coherencia — HU-01.2

## Resumen Ejecutivo
- Estado general: ❌ **No lista formalmente para implementación: la spec sigue en revisión.**
- Bloqueantes: 1 (gate de proceso SDD).
- Advertencias: 7.
- Revisión final: 2026-10-23. Se cotejaron las versiones actuales de `spec.md` y `tasks.md`, los informes previos, las instrucciones, los contextos disponibles, RF01, el esquema Identity y HU-00.5.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ CA-1 a CA-13 tienen tareas asociadas y no se detectan tareas ajenas al objetivo de registro.
- ✅ La decisión PO está concretada en T02/T16/T18/T22: endpoint anónimo de clasificación que devuelve solo `Personal`, `CorporateNew` o `CorporateExisting` y si debe solicitar nombre organizativo.
- ✅ T18 consulta al servidor y descarta resultados obsoletos al cambiar email; el cliente bloquea el envío si la clasificación vigente no corresponde al email actual.
- ✅ La clasificación no devuelve nombre/ID de Organization ni consulta/revela si existe User para el email. La existencia de Organization por dominio corporativo sí queda observable, según la decisión PO indicada para esta revisión.
- ✅ T10 vuelve a clasificar al iniciar y T12 vuelve a resolver Organization/rol al verificar, dentro de la finalización transaccional; la carrera deja un Admin y convierte al contendiente en Employee.
- ✅ Los flujos de inicio, verificación, reenvío y clasificación están coordinados entre DTOs Application, rutas API y cliente frontend.
- ✅ Los recuentos son coherentes por rutas únicas declaradas: 34 archivos nuevos y 8 existentes modificados en 22 tareas.

### Arquitectura, acceso a datos y persistencia
- ✅ Domain no depende de Application/Infrastructure; Application consume `IRegistrationService`, puertos y repositorios abstractos, no implementaciones de Infrastructure.
- ✅ Repositorios se implementan en Infrastructure y Controllers invocan solo `IRegistrationService`; no se propone acceso directo desde API a DbContext/SQL.
- ✅ Requests tienen validadores FluentValidation; las tareas registran explícitamente servicios/validadores en Application DI y repositorios/servicios/worker en Infrastructure DI, sin assembly scanning.
- ✅ La tabla de registro pendiente no necesita FK a `Users`; se incluyen configuración EF, un único `MycroftDbContext` y migración.
- ✅ La migración se genera/revisa pero no se aplica ni se añade auto-migración. La prueba SQL Server es explícita, usa `MYCROFT_TEST_CONNECTION_STRING`, requiere preparación local manual y no crea/elimina bases ni aplica migraciones.
- ✅ El flujo especifica EF Core para estado/escrituras transaccionales; no se introduce Dapper en este caso de uso.

## Advertencias ⚠️

1. ⚠️ **Decisión PO no reflejada íntegramente en `spec.md`:** la spec describe la clasificación de cuentas, pero no formaliza la ruta pública, el response de tres categorías, el booleano de nombre organizativo, la frontera de privacidad ni la invalidación de respuestas obsoletas. Las tareas y la decisión proporcionada para esta revisión sí concretan el comportamiento; armonizar la spec antes de tratarla como fuente canónica. No se modifica aquí.
2. ⚠️ **Deriva con RF01:** RF01 aún clasifica como personal cualquier dominio sin Organization; esta HU limita Personal a la lista configurable de proveedores públicos y trata los demás como corporativos. La decisión PO específica guía esta HU, pero el documento canónico sigue discordante.
3. ⚠️ **Exposición aceptada:** el endpoint anónimo revela si un dominio corporativo tiene Organization. No revela nombre/ID del tenant ni existencia de User para el email. La exposición de dominio es intencional por decisión PO; conviene conservarla explícita como contrato y considerar controles operativos de abuso al implementar.
4. ⚠️ **Contrato del cooldown:** T18 requiere que el flujo informe el cooldown, pero `RegistrationChallengeResponse` y las respuestas HTTP no enumeran el campo o instante que API entrega para que el cliente lo represente. Concretarlo conjuntamente en los contratos API/Frontend.
5. ⚠️ **Limpieza de pendientes:** T14 define el worker, pero T01/T06 no nombran explícitamente el método de eliminación en `IPendingRegistrationRepository` ni una prueba del worker. Incluir el contrato y prueba al ejecutar T14.
6. ⚠️ **Opt-in SQL Server:** T21 define trait `Category=SqlServer` y variable de entorno, pero no especifica cómo la suite estándar excluye esa categoría; los traits xUnit por sí solos no suelen excluir tests de una ejecución general. Asegurar skip condicional o filtro estándar y documentar la invocación opt-in; mantener prohibido aplicar migraciones automáticamente.
7. ⚠️ **Contextos separados ausentes:** no existen `database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`. Se consultaron `architecture.md`, `coding-standards.md` y los cuatro documentos de `.github/context/database/`.

## Bloqueantes ❌

1. ❌ **Estado de validación de la spec:** `spec.md` conserva `Estado: En revisión`, aunque `tasks.md` indica aprobación PO. La regla SDD exige una spec validada antes de implementar. El estado debe confirmarse/sincronizarse por su responsable; esta pasada no modifica la spec.

## Preguntas ❓

- No quedan decisiones funcionales pendientes sobre la clasificación indicada por PO. Las advertencias de contrato del cooldown, limpieza y selección de pruebas son detalles técnicos de las tareas.

**Resultado:** la descomposición cubre la decisión PO, Clean Architecture, concurrencia, coordinación API/Frontend y restricciones de migración. No está formalmente lista hasta cerrar el estado de validación de la spec; las advertencias técnicas deben quedar resueltas durante la ejecución de sus tareas.