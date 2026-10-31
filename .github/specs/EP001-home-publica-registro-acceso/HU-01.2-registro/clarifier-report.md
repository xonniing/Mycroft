# Informe de Coherencia — HU-01.2

## Revisión vigente — 2026-10-30

### Resumen ejecutivo
- Estado general: ✅ **Apta para iniciar implementación**. La spec está aprobada por el PO el 2026-10-30.
- Bloqueantes funcionales, técnicos o de proceso para T23-T31: **0**. T32 depende de HU-01.3-T06.
- La implementación de registro no está hecha: `/register` continúa como placeholder y no se encontró el endpoint/servicio nuevos.
- No se ejecutaron builds ni tests.

### Decisiones aprobadas y consistencia
- `FullName` admite como máximo 88 caracteres. El sufijo `'s Workspace` ocupa 12; 88 + 12 = 100, dentro de `Organizations.Name NVARCHAR(100)`. No se cambia el esquema ni se trunca el nombre.
- Cada alta crea usuario activo y workspace personal exclusivo: `IsPersonal=true`, `DomainName=NULL`, `AccountType=Personal`, rol `Admin`.
- El email solo se valida sintácticamente; no se verifica titularidad ni se clasifica por dominio. Sin OTP, correo, SMTP, JWT ni login automático; el alta correcta navega a `/login`.
- Email activo duplicado se rechaza genéricamente; una cuenta eliminada permite reutilizar el email conforme al índice filtrado actual.
- EF Core/`MycroftDbContext` persiste `Organization` y `User` juntos; la colisión concurrente debe dar rechazo no enumerativo.

### Trazabilidad CA ↔ tareas activas
| Criterio | Tareas |
|---|---|
| CA-1 | T24, T27, T28, T31 |
| CA-2 | T24, T27-T30 |
| CA-3 | T23, T26, T27 |
| CA-4 | T27-T31 |
| CA-5 | T26-T28, T30, T31 |
| CA-6 | T26 |
| CA-7 | T24, T25, T27, T31 |
| CA-8 | T28-T32 |
| CA-9 | T23, T26-T28 |
| CA-10 | T27-T31 |

### Tareas legacy y activas
- **Legacy T01-T22:** conservar como referencia, no ejecutar. Corresponden a registro pendiente, clasificación corporativa, OTP/email y concurrencia corporativa, retirados del alcance actual.
- **Activas T23-T32:** reutilizan `User`, `Organization`, configuraciones y el índice filtrado existentes; no requieren entidad ni migración nuevas.
- **Grafo:** T23 no tiene dependencias; T24 → T23; T25 → T24; T26 → T23 + T25; T27 → T24-T26; T28 → T27; T29 → T28; T30 → T29; T31 → T30; T32 → T31 + HU-01.3-T06.
- **Primer T-number arrancable:** **EP001-HU-01.2-T23**. Puede avanzar sin un gate funcional, técnico o de proceso.
- T32 queda pendiente de HU-01.3-T06, sin bloquear T23-T31. El router SPA existe en código, pero no se certifica aquí la finalización de HU-01.1-T01.
- DI está asignada explícitamente: T25 registra el hasher en Infrastructure; T26 el repositorio; T27 el servicio y validador en Application. T28 exige `[AllowAnonymous]` y no acceso a DbContext. La validación queda en T24 y la UI consume service/hook tipados.

### Código y contexto contrastados
`UserConfiguration` admite `FullName` hasta 150; `OrganizationConfiguration` admite `Name` hasta 100. El límite de 88 resuelve el valor derivado. La configuración/migración del email usa filtro `IsDeleted = 0`. `App.tsx` aún muestra el placeholder de registro; no se encontró el nuevo controller, servicio ni repositorio.

**Inconsistencia documental no bloqueante:** `DB_Module_Identity.md` describe el índice de email como único sin filtro, en discrepancia con la configuración/migración y CA-6. Las tareas reflejan el comportamiento de código/migración vigente; alinear el diccionario en su mantenimiento.

No existen contextos independientes `database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`. Se consultaron arquitectura, estándares, instrucciones, diccionario Identity, specs/tasks relacionadas y código asociado.

### Bloqueantes, advertencias y preguntas
- **Bloqueantes:** ninguno para T23-T31. T32 tiene la dependencia documentada de T06.
- **Advertencias:** durante T26/T27, verificar atomicidad EF y manejo genérico de colisiones concurrentes según la tarea. T28 no debe presentar `201` o un status de duplicado como decisión del PO; la spec no fija esos códigos.
- **Preguntas al PO:** ninguna. El límite 88 y el workspace personal aislado están aprobados.

### Gate y siguiente paso
**Gate: apta para implementación.** Iniciar **EP001-HU-01.2-T23**. Puede ejecutarse en paralelo con HU-00.5-T17 y HU-01.3-T05 si se asignan responsables. No se considera implementado el alta por existir entidades y configuración de persistencia reutilizables.

---

## Archivo histórico previo (2026-10-23; no vigente)

## Resumen Ejecutivo
- Estado histórico (2026-10-23): spec pendiente de aprobación; el PO la aprobó el 2026-10-30 y ese gate quedó resuelto.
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

1. Observación histórica del 2026-10-23: el gate de aprobación se resolvió con la aprobación PO del 2026-10-30; no bloquea la revisión vigente.

## Preguntas ❓

- No quedan decisiones funcionales pendientes sobre la clasificación indicada por PO. Las advertencias de contrato del cooldown, limpieza y selección de pruebas son detalles técnicos de las tareas.

**Resultado histórico, supersedido:** esa evaluación correspondía al 2026-10-23. La aprobación PO del 2026-10-30 y el gate vigente constan en la sección inicial de este informe.