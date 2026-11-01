# Informe de Coherencia — HU-01.2

## Revisión Clarifier vigente — 2026-11-01

### Revalidación focalizada — contrato HTTP de duplicado activo

#### Resultado
- Estado del contrato: ✅ **Validado y suficiente para desbloquear T34 y sus consumidores**.
- Decisión técnica del Clarifier: `POST /api/v1/identity/register` responde `204 No Content` sin body cuando se crea la cuenta y el workspace; si el email pertenece a una cuenta activa, responde `409 Conflict` con `ProblemDetails` RFC 7807 (`Content-Type: application/problem+json`, `status: 409`) y el miembro de extensión JSON `code: "email_already_registered"`.
- El cliente identifica el duplicado por `status == 409` y el valor exacto de `code`; no depende del texto de `title`/`detail`, del email enviado ni de la traducción. Para esa combinación muestra el copy ya aprobado `Este correo ya está registrado.` y conserva `/register`. Respuestas 409 sin ese código y otros errores siguen siendo genéricos.
- Esta precisión del miembro `code` completa el shape de la recomendación del Decomposer. Es una decisión técnica de contrato registrada por Clarifier; **no requiere una nueva decisión ni aprobación del PO**. La aprobación funcional de revelar el duplicado, el copy y la ruta permanece sin cambios.

#### Evidencia de coherencia con el repositorio
- ✅ `RegistrationController` ya separa las excepciones de aplicación en respuestas HTTP y usa `ProblemDetails` explícitos para el rechazo de login y `ValidationProblemDetails` para errores 400. El duplicado se captura explícitamente como `RegistrationRejectedException`; mapearlo a 409 no requiere middleware ni un mecanismo global que el repo no tenga.
- ✅ No existe una convención de código de error ni un miembro de extensión ya establecido en el backend. RFC 7807 permite miembros de extensión; fijar aquí el nombre exacto `code` y su valor estable evita inventar una convención implícita y da al consumidor un contrato inequívoco.
- ✅ `204` conserva la respuesta de alta creada que ya usa el endpoint y representa correctamente el éxito sin una representación de respuesta; `409` representa el conflicto con el estado existente (cuenta activa). El cuerpo del duplicado no necesita revelar datos de cuenta ni emitir JWT.
- ✅ `registrationApi` hoy solo acepta 204 y convierte cualquier otro status en error genérico. HU-01.7-T02/T03/T04 ya asigna actualizar el consumidor, tipar los dos resultados y conectarlos a la UI; con `409` + `code` puede implementar la rama específica, y mantener genéricos los errores restantes. El contrato proporciona la información necesaria sin alterar el alcance de esas tareas.
- ✅ La revisión fue estática. **No se ejecutaron tests ni builds.**

### Resumen Ejecutivo
- Estado general: ✅ **Contrato HTTP validado; T34 y la cadena consumidora de HU-01.7 quedan desbloqueados respecto a esta decisión.**
- Bloqueantes de planificación: **0**. El contrato `204`/`409` y el código estable están definidos; no falta una decisión funcional o técnica para ejecutar las tareas.
- Estado de dependencias de ejecución: **T33 está lista para iniciar; T34 espera a T33; HU-01.7-T02 espera a T34; T03 espera a T02; T04 espera a T01, T02 y T03. T01 es independiente.** Son dependencias del backlog, no bloqueantes de planificación.
- Advertencias: **3**.
- Revisión estática integral de spec/tasks, instrucciones/contextos disponibles, RF01, código y pruebas cercanos. **No se ejecutaron builds ni tests.**

### Validaciones ✅

#### Spec ↔ Tasks y decisiones PO
- ✅ La spec distingue el resultado funcional: ante cuenta activa duplicada no se crea cuenta/workspace, la UI presenta literalmente `Este correo ya está registrado.` y conserva `/register`; ante alta creada navega a `/login`.
- ✅ CA-8/CA-10 y la nota PO del 2026-11-01 excluyen auto-login, creación de sesión/JWT por registro y navegación a `/dashboard`. RF01 ya refleja estos resultados y la divulgación explícita de duplicado aceptada por PO.
- ✅ T33/T34 son las únicas tareas activas de backend en HU-01.2. T33 modela resultados internos distinguibles; T34 traduce esos resultados al contrato HTTP y cubre las ramas con pruebas de controller.
- ✅ El contrato validado para T34 es `204 No Content` sin body para alta creada y `409 Conflict` con `ProblemDetails` RFC 7807 y extensión `code: "email_already_registered"` para duplicado. La definición de ese miembro completa la recomendación del Decomposer y es una decisión técnica del Clarifier, no una decisión del PO.
- ✅ La secuencia es acíclica y explícita: T33 → T34 → HU-01.7-T02 → T03 → T04; HU-01.7-T01 es independiente y puede avanzar en paralelo con T33/T34. T34 no puede empezar antes de T33, y los consumidores esperan a sus predecesoras según la cadena.

#### Código y arquitectura
- ✅ El código actual confirma la brecha que las tareas activas corrigen: `RegistrationController` responde `204` tanto al crear como al capturar `RegistrationRejectedException`; `registrationApi` acepta solo `204` y convierte un `409` en error genérico. T34 y HU-01.7-T02/T03/T04 cubren esos cambios; el contrato ya validado permite distinguir las ramas sin reabrir el copy o la ruta aprobados.
- ✅ El shape se apoya en un patrón existente del Controller: respuestas explícitas `ProblemDetails`/`ValidationProblemDetails`. No hay middleware global de errores ni código estable previo; el miembro RFC 7807 `code` queda especificado literalmente para que backend y consumidor coincidan.
- ✅ La implementación actual de `useRegistrationFlow` no llama a `identityApi.login` ni modifica la sesión; `RegistrationPage` navega a `/login` cuando el API devuelve éxito. Mantener esto al añadir la rama duplicada: únicamente el alta creada debe navegar y ninguna rama debe crear sesión.
- ✅ T33/T34 modifican un servicio/contrato ya registrado y un Controller existente. No introducen interfaz/servicio/repositorio nuevo, acceso directo a DbContext, DTO de entrada, cambio de esquema ni necesidad de DI, FluentValidation o migración.
- ✅ El request actual sigue siendo nombre, email y contraseña; la confirmación es local. La escritura de usuario/workspace queda en la persistencia existente y no es reabierta por estas tareas.

### Advertencias ⚠️
1. **Historial de backlog supersedido:** T23-T32 conservan instrucciones antiguas de `204` común y frases del estado previo, incluida la afirmación de que no hay tareas activas. Ese texto está dentro del bloque histórico/no ejecutable; el backlog vigente sí contiene T33/T34. Leer el historial subordinado al resumen actual y no reactivar ni copiar sus reglas.
2. **Contexto documental:** faltan `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md`. Se leyeron los archivos de arquitectura/estándares y todos los diccionarios existentes bajo `.github/context/database/`. El diccionario Identity aún describe email único sin filtro mientras HU-00.1 y el baseline usan unicidad filtrada para cuentas eliminadas; no se modifica esa regla en T33/T34.
3. **Pruebas de contrato pendientes de ejecución:** T34 y HU-01.7-T02 deben comprobar el status, el `ProblemDetails` y el `code` exacto, además de conservar el fallback genérico para otras respuestas. Esta revisión no ejecutó tests ni builds.

### Bloqueantes ❌
- Ninguno de planificación. El contrato HTTP ya no está pendiente de decisión. Las tareas downstream siguen sujetas a la cadena T33 → T34 → HU-01.7-T02 → T03 → T04; esto describe cuándo pueden ejecutarse, no una deficiencia del plan.

### Preguntas ❓
- No quedan preguntas abiertas sobre el contrato HTTP de alta creada/duplicado ni sobre el dato que interpretará el cliente. No requiere nueva decisión del PO.

**Acción requerida:** iniciar T33; al completarla, ejecutar T34 y después HU-01.7-T02 → T03 → T04. HU-01.7-T01 puede avanzar independientemente. Esta revisión solo modifica el presente informe: no se modificaron spec, tasks ni código, y no se ejecutaron builds/tests.

## Revisión anterior supersedida — 2026-10-31

### Resumen Ejecutivo
- Estado general: ⚠️ **Sin bloqueantes para HU-01.2; quedan advertencias documentales y de cobertura.**
- Bloqueantes: **0**.
- Advertencias: **4**.
- Se revisaron íntegramente la spec, tasks, informe previo, instrucciones del repositorio y contextos disponibles, además de las referencias HU-00.1, HU-00.5, HU-01.6 y HU-01.7. Revisión documental; no se ejecutaron builds ni tests.

### Validaciones ✅

#### Spec ↔ Tasks
- ✅ CA-1 a CA-10 tienen cada uno una fila de trazabilidad en la tabla de `tasks.md`.
- ✅ `tasks.md` declara **0 tareas activas**. T01-T22 están bajo “Historial de tareas previas (referencia, no ejecutar)” y T23-T32 bajo “Referencia histórica T23-T32 — no ejecutar”; sus estados individuales también identifican los artefactos como existentes o trasladados.
- ✅ T28 fija `204 No Content` para alta creada y rechazo genérico por email activo; no propone status alternativo para esos resultados. Mantiene las pruebas de ambas ramas como `NoContentResult`.
- ✅ Las tareas vigentes en las HUs propietarias no contradicen la spec: HU-01.7-T01/T02/T03/T04 cubre validación local, contrato `204` y destino `/login` sin sesión; HU-01.6-T01/T02/T03 cubre presentación y visibilidad de campos sin alterar la lógica API.

#### Trazabilidad documental CA-1..CA-10
La cobertura de baseline indicada por `tasks.md` describe comportamiento existente y no reabre esas tareas:

| Criterio | Baseline y HUs propietarias documentadas |
|---|---|
| CA-1 | T24/T27; HU-01.7-T01 para confirmación local; HU-01.6-T02 para composición del formulario. |
| CA-2 | T24/T27; HU-01.7-T01/T02 para validación y contrato cliente sin inferir disponibilidad/dominio. |
| CA-3 | T23/T26/T27 para usuario/workspace personal y BCrypt; no requiere cambio en HU-01.7 ni HU-01.6. |
| CA-4 | T27/T28; HU-01.7-T01/T03/T04 para el flujo cliente sin OTP/email y sin sesión. |
| CA-5 | T26 para persistencia/rechazo genérico; HU-01.7-T02 para la respuesta común `204`. |
| CA-6 | T26; HU-00.1 CA-3/CA-5 y TASK-003/TASK-004 especifican unicidad filtrada por `IsDeleted = 0`. |
| CA-7 | T24/T25/T27; HU-01.7-T01 para confirmación local; HU-01.6-T03 para visibilidad independiente sin alterar el payload. |
| CA-8 | T28; HU-01.7-T02/T03/T04 cubre cualquier `204`, ausencia de login/sesión y navegación a `/login`. |
| CA-9 | T26/T27 para persistencia conjunta; la brecha de prueba de atomicidad queda advertida abajo. |
| CA-10 | T27/T28; HU-01.7-T03/T04 confirma ausencia de auto-login, sesión y JWT después del registro. |

- ✅ HU-01.7 limita su trabajo frontend pendiente y afirma que el backend existente ya responde `204` para alta y duplicado. Sus tareas no cambian ese contrato.
- ✅ HU-01.6 limita su alcance a presentación; T01/T02 están marcadas completadas y T03 cubre los toggles locales. No reabre los criterios funcionales de HU-01.2.
- ✅ La spec HU-00.1 y sus tareas completadas confirman que el email de una cuenta eliminada puede reutilizarse mediante el índice filtrado; CA-6 conserva referencia documental al baseline.

#### Arquitectura y contextos
- ✅ No hay tareas ejecutables que introduzcan servicios, repositorios, capas, persistencia, DTOs o cambios de esquema; no se requiere una nueva tarea de DI, validación o migración en este ajuste.
- ✅ Se consultaron las instrucciones del repositorio y del Clarifier, `architecture.md`, `coding-standards.md`, los cuatro diccionarios de `.github/context/database/`, RF01, HU-00.1, HU-00.5, HU-01.6 y HU-01.7.

### Advertencias ⚠️

1. **Diccionario Identity desalineado con el baseline validado.** `.github/context/database/DB_Module_Identity.md` describe `Users.Email` como único y la regla de negocio como unicidad estricta, sin filtro. HU-00.1 CA-3/CA-5 y TASK-003/TASK-004 especifican el índice único filtrado por `IsDeleted = 0`, que sustenta CA-6. **Corrección precisa:** alinear el diccionario con el filtro validado en HU-00.1 o resolver formalmente la divergencia antes de cambiar el comportamiento. Fuera del alcance de esta revisión.
2. **Atomicidad sin prueba específica del repositorio.** T26 documenta guardar `Organization` y `User` mediante el mismo contexto/operación, pero la advertencia previa indica que no hay una prueba del repositorio que demuestre ausencia de organización huérfana ante fallo. **Corrección precisa:** cuando se vuelva a planificar cobertura de esta garantía, añadir una prueba del repositorio que compruebe rollback/no persistencia parcial; no abre una tarea activa en HU-01.2.
3. **Detalle histórico con requisitos retirados.** T01-T22 conservan texto de OTP, SMTP y clasificación corporativa incompatible con la spec actual. Está marcado como historial no ejecutable y no hay tareas activas que lo reactiven. **Recomendación:** conservar ese rótulo en futuras ediciones o mover el detalle a un archivo histórico para reducir el riesgo de ejecución accidental.
4. **Contextos nombrados por la guía que no existen como archivos.** No están `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; sí se consultaron los documentos disponibles, incluidos los cuatro módulos de base de datos. No bloquea esta revisión porque no hay tareas ejecutables que requieran esos contextos.

### Bloqueantes ❌
- Ninguno. No hay tareas activas en HU-01.2 y T28 está alineada con el status exigido por la spec.

### Preguntas ❓
- Ninguna. La política funcional, el status común `204` y el destino del cliente después de cualquier `204` están definidos y aprobados en la documentación vigente.

**Resultado:** HU-01.2 queda sin bloqueantes; las advertencias restantes son de alineación documental, cobertura de atomicidad y preservación clara del historial. No se ejecutaron builds ni tests, conforme a la solicitud.

---

## Revisión anterior supersedida — conservar solo como historial

## Revisión Clarifier — 2026-10-31

### Resumen Ejecutivo
- Estado general: ❌ **Bloqueada para ejecución sin aclarar T28**: contradice el status HTTP fijado en la spec.
- Bloqueantes: **1**.
- Advertencias: **5**.
- Se revisaron íntegramente `spec.md`, `tasks.md`, las instrucciones del agente y los contextos/documentos disponibles. Se inspeccionó código y tests de forma estática; no se ejecutaron builds ni tests.

### Validaciones ✅

#### Spec ↔ Tasks
- ✅ CA-1 a CA-10 están trazados a las tareas activas T23-T32. Las tareas vigentes especifican workspace personal aislado, validación, hash BCrypt, duplicado no enumerativo, ausencia de sesión/JWT y navegación tras `204`.
- ✅ La confirmación de contraseña se compara en UI y no se incluye en `RegisterRequest`; T31 pide payload solo con `fullName`, `email` y `password`.
- ✅ T30 y T32 trazan cualquier `204` al mismo fin de flujo y destino `/login`, sin llamada a login, sesión, token ni `/dashboard`.
- ✅ Las tareas antiguas T01-T22 se declaran expresamente como referencia histórica, supersedidas y no ejecutables; la descomposición vigente se identifica como T23-T32.

#### Arquitectura y persistencia
- ✅ T23 define `IUserRegistrationRepository` en Domain; T24/T27 mantienen validación y servicio en Application; T25/T26 implementan hash y persistencia en Infrastructure; T28 delega desde API al servicio.
- ✅ DI se especifica explícitamente: T25/T26 en Infrastructure y T27 en Application. No se propone acceso a `DbContext` desde Controller ni inyección de implementaciones concretas en API.
- ✅ No se añaden entidades ni cambia el esquema: reutilizar el único `MycroftDbContext`, las configuraciones actuales y EF Core para la escritura es coherente; no hace falta migración ni Dapper.
- ✅ La ruta cliente `/register` ya existe en `mycroft.client/src/App.tsx`. El endpoint real es `POST /api/v1/identity/register` en `Mycroft.Server/Controllers/RegistrationController.cs`; coincide con el cliente tipado.

#### Evidencia de código y pruebas
- ✅ `RegisterRequest` tiene únicamente nombre, email y contraseña; el validador aplica máximo 88 para nombre, máximo 150 y formato para email, y la política acordada de contraseña.
- ✅ El servicio crea cuenta activa y workspace personal `Admin`, `AccountType.Personal`, `IsPersonal=true`, `DomainName=null`, con hash BCrypt de coste mínimo 12. El repositorio persiste las dos entidades mediante el mismo `MycroftDbContext`/`SaveChangesAsync` y trata el email activo sin detalles.
- ✅ El controller devuelve `204 No Content` para creación y para `RegistrationRejectedException`. Los tests existentes de `RegistrationControllerTests` cubren ambos resultados y el acceso anónimo.
- ✅ Los scripts `test`, `build` y `lint` existen en `mycroft.client/package.json`; Vitest y xUnit ya están configurados. Existen suites de registro de API/Application y de `registrationApi`, hook y página frontend.
- ✅ El código cliente actual todavía hace login y navega a `/dashboard` tras el alta. Las tareas T30-T32 identifican precisamente ese trabajo pendiente; los tests frontend actuales también contienen expectativas antiguas de auto-login y deberán cambiar con esas tareas.

### Bloqueantes ❌

1. **EP001-HU-01.2-T28 — contrato HTTP contradictorio.** La descripción afirma que la spec no fija códigos HTTP para alta ni errores y que el status no es una decisión del PO. La spec vigente exige explícitamente `204 No Content` tanto para alta creada como para email activo duplicado; T29-T32 también dependen de ese contrato.
	- **Corrección precisa:** actualizar la descripción y criterios de T28 para fijar `204` común en éxito y duplicado no enumerativo, y exigir pruebas de Controller para ambas ramas que verifiquen el mismo `NoContentResult`. El `400` de validación puede conservarse según el contrato vigente.

### Advertencias ⚠️

1. **Acciones de backlog desfasadas respecto al árbol actual.** T23-T28 dicen crear interfaces, contrato, hasher, repositorio, servicio y controller que ya existen en `Mycroft.Server/Domain/Repositories/IUserRegistrationRepository.cs`, `Mycroft.Server/Application/Contracts/Identity/RegisterRequest.cs`, `Mycroft.Server/Infrastructure/Security/BcryptPasswordHasher.cs`, `Mycroft.Server/Infrastructure/Repositories/Identity/UserRegistrationRepository.cs`, `Mycroft.Server/Application/Services/Identity/RegistrationService.cs` y `Mycroft.Server/Controllers/RegistrationController.cs`; sus registros DI y tests también existen. No duplicar ni sobrescribir estos archivos: ajustar las tareas a verificar/modificar lo ya implementado y reservar el trabajo restante a la alineación del contrato y tests pendientes.
2. **Contexto Identity discordante.** `.github/context/database/DB_Module_Identity.md` describe email como índice único sin filtro y unicidad estricta; la configuración y snapshot EF actuales usan `[IsDeleted] = 0`, permitiendo reutilización por cuenta eliminada, como exigen HU-00.1/spec. **Corrección precisa:** alinear el diccionario y la regla de unicidad documentada con el filtro real (o resolver explícitamente la divergencia antes de cambiarlo).
3. **Atomicidad sin test específico de repositorio.** T26 exige guardar ambas entidades juntas, pero las pruebas actuales de `RegistrationServiceTests` usan un repositorio mock; no se encontró prueba del `UserRegistrationRepository` que demuestre rollback/ausencia de organización huérfana ante fallo de persistencia. Añadir una prueba apropiada o dejar en la tarea cómo se verificará esta garantía.
4. **Contextos requeridos ausentes.** No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md`, los cuatro módulos bajo `.github/context/database/`, RF01 y los documentos relacionados disponibles; no se atribuyen reglas no presentes a los archivos ausentes.
5. **Tareas históricas con requisitos ya revocados.** T01-T22 conservan texto detallado de OTP, correo y clasificación corporativa. Su encabezado y resumen dicen “referencia/no ejecutar” y T23-T32 delimitan el alcance actual, por lo que no se consideran tareas activas contradictorias. Para evitar reactivación accidental, conviene trasladar el detalle a un archivo de archivo histórico o reducirlo a una referencia.

### Preguntas ❓
- Ninguna funcional pendiente identificada. La resolución necesaria es editorial/técnica en T28 y la sincronización del backlog/contexto con el código existente.

**Acción requerida:** resolver el bloqueante T28 antes de iniciar la ejecución del backlog. No se modificaron código, spec ni tasks durante esta revisión.

## Informe anterior supersedido — 2026-10-30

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