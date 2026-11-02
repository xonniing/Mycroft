# Tareas — HU-01.2 Registro personal aislado

## Resumen vigente — actualización aprobada por el PO el 2026-11-01
- Estado: la creación de cuenta/workspace, validación y persistencia ya están implementadas; queda pendiente distinguir el resultado de alta creada del email activo duplicado.
- Tareas activas: 2 nuevas (T33-T34), estimación total 2-4 horas. T01-T22 y T23-T32 se conservan como historial/trazabilidad y no son ejecutables.
- Capas afectadas: Application y Mycroft.Server/API. Se crea 1 archivo y se modifican 5 archivos, incluidas las pruebas xUnit existentes.
- Hecho observado: `RegistrationController` devuelve actualmente `204 No Content` tanto para alta creada como para `RegistrationRejectedException`; ese comportamiento no distingue los resultados que ahora exige CA-5/CA-8.
- Contrato técnico validado por Clarifier el 2026-11-01: alta creada devuelve `204 No Content` sin body; email activo duplicado devuelve `409 Conflict` con `ProblemDetails` RFC 7807 (`Content-Type: application/problem+json`, `status: 409`) y extensión `code: "email_already_registered"`. No requiere una nueva decisión ni aprobación del PO.
- Decisión aprobada por el PO el 2026-11-02: tras el `204`, el cliente de HU-01.8 inicia el login existente; el endpoint de registro continúa sin emitir JWT. Ante duplicado no se inicia login.
- La interfaz y pruebas de cliente se planifican en HU-01.7 para validación/duplicados y HU-01.8 para auto-login, sesión y navegación. Las tareas visuales de HU-01.6 no se reabren.
- El backend existente reutiliza `User`, `Organization`, Fluent API e índice filtrado; no se proponen cambios de esquema ni migraciones.
- Se conservan las advertencias técnicas del clarifier sobre la discordancia documental del índice de email y la falta de una prueba específica de atomicidad del repositorio, fuera de este cambio funcional.

## Trazabilidad documental de criterios

La tabla conserva las referencias de la descomposición previa, pero T23-T32 son históricas y no ejecutables. La cobertura backend indicada corresponde a la línea base existente; el comportamiento frontend pendiente se mantiene en las HUs propietarias indicadas arriba.

| Criterio | Cobertura documental |
|---|---|
| CA-1 | Línea base existente (T24/T27); formulario y confirmación: EP001-HU-01.7-T01; composición visual: EP001-HU-01.6-T02. |
| CA-2 | Línea base existente (T24/T27); validación de formulario y contrato cliente: EP001-HU-01.7-T01/T02. |
| CA-3 | Línea base existente (T23/T26/T27); no hay cambio backend pendiente en HU-01.2. |
| CA-4 | Línea base existente (T27/T28); formulario/flujo cliente: EP001-HU-01.7-T01/T03/T04. |
| CA-5 | EP001-HU-01.2-T33, EP001-HU-01.2-T34; consumo y mensaje: EP001-HU-01.7-T02/T03/T04. |
| CA-6 | Línea base de persistencia existente (T26); distinción API: EP001-HU-01.2-T33/T34; cliente: EP001-HU-01.7-T02/T03/T04. La discordancia documental del índice permanece como advertencia. |
| CA-7 | Línea base existente (T24/T25/T27); validación local: EP001-HU-01.7-T01; toggles: EP001-HU-01.6-T03. |
| CA-8 | EP001-HU-01.2-T34 para `204`/`409`; login automático, sesión y navegación: EP001-HU-01.8-T06/T07. |
| CA-9 | Persistencia existente (T26/T27); la advertencia de prueba específica de atomicidad se conserva fuera de alcance. |
| CA-10 | EP001-HU-01.2-T34 conserva registro sin JWT; EP001-HU-01.8-T06/T07 obtiene la sesión solo mediante el endpoint de login existente. |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)

## Descomposición vigente — cambio aprobado el 2026-11-01

Las tareas siguientes son el único trabajo activo de esta HU. T34 implementa el contrato HTTP confirmado por Clarifier: `204 No Content` sin body para alta creada y `409 Conflict` con `ProblemDetails` RFC 7807 y extensión `code: "email_already_registered"` para email activo duplicado.

### Application

### [EP001-HU-01.2-T33] [Refactorización] Exponer el resultado interno de registro creado o duplicado

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; reutiliza el servicio y repositorio actuales  
**Criterios de aceptación cubiertos**: CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/RegistrationResult.cs`
- Modificar: `Mycroft.Server/Application/Services/Identity/IRegistrationService.cs`
- Modificar: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`
- Modificar: `tests/Unit/Application/Identity/RegistrationServiceTests.cs`

**Descripción**:
Cambiar el resultado interno del caso de uso para que Application represente explícitamente alta creada frente a rechazo por email asociado a una cuenta activa, reutilizando el resultado booleano que ya entrega el repositorio. Mantener el contrato interno explícito y tipado, sin acoplar Application al protocolo HTTP. La tarea no altera la creación atómica de cuenta y workspace ni devuelve JWT, datos de cuenta u otros detalles.

**Criterios de aceptación**:
- [ ] Application devuelve dos resultados distinguibles: alta persistida y duplicado de cuenta activa.
- [ ] La rama duplicada no crea User ni Organization; la rama creada conserva el flujo existente de persistencia de ambas entidades.
- [ ] El contrato interno no expone entidades persistentes, tokens ni información adicional de la cuenta.
- [ ] Las pruebas xUnit existentes de `RegistrationServiceTests` cubren ambos resultados y la ausencia de creación en duplicado.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Application/Services/Identity/IRegistrationService.cs`
- `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`
- `Mycroft.Server/Domain/Repositories/IUserRegistrationRepository.cs`

### Mycroft.Server/API

### [EP001-HU-01.2-T34] [Refactorización] Exponer respuestas HTTP distinguibles para registro

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T33  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/RegistrationController.cs`
- Modificar: `tests/Unit/API/RegistrationControllerTests.cs`

**Descripción**:
Adaptar el endpoint existente `POST /api/v1/identity/register` al resultado de Application y al contrato técnico validado por Clarifier. La alta creada devuelve `204 No Content` sin body. Un email asociado a una cuenta activa devuelve `409 Conflict` con `ProblemDetails` RFC 7807, `Content-Type: application/problem+json`, `status: 409` y miembro de extensión `code: "email_already_registered"`. El contrato no emite JWT ni expone datos adicionales de la cuenta.

**Criterios de aceptación**:
- [ ] La alta creada devuelve exactamente `204 No Content` sin body.
- [ ] El email activo duplicado devuelve `409 Conflict` con `ProblemDetails` RFC 7807, `Content-Type: application/problem+json`, `status: 409` y extensión `code: "email_already_registered"`.
- [ ] La API conserva la validación HTTP 400 existente; el duplicado no crea otra cuenta/workspace ni emite JWT.
- [ ] La respuesta de duplicado se limita a identificar el tipo de resultado, sin revelar datos adicionales de la cuenta.
- [ ] Las pruebas xUnit de `RegistrationControllerTests` verifican por separado el 204 sin body de alta creada y el 409 con tipo de contenido, status y code exactos de duplicado, además de validación 400 y ausencia de token.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `Mycroft.Server/Controllers/RegistrationController.cs`
- `Mycroft.Server/Controllers/IdentityController.cs`
- `tests/Unit/API/RegistrationControllerTests.cs`

## Historial de tareas previas (T01-T22; referencia, no ejecutar)

Las tareas detalladas que siguen se conservan como historial no ejecutable y describen diseños anteriores de clasificación corporativa, OTP, correo y contratos HTTP. Cualquier referencia histórica a `204 No Content` común para alta y duplicado está supersedida por el contrato validado por Clarifier el 2026-11-01: `204` sin body para alta creada y `409` con `ProblemDetails`/`code: "email_already_registered"` para duplicado. No reactivar ni copiar los contratos históricos.

| Tarea histórica | Estado observado en el repositorio | Tratamiento vigente |
|---|---|---|
| T01-T19 | No se localizaron agregados, contratos, servicios, repositorios, migraciones, worker, hasher ni adaptadores exclusivos de registro | Sustituidas por T23-T28; no implementar sus requisitos de OTP, SMTP o clasificación. |
| T20 | La tarea histórica describía una ruta no disponible; actualmente `mycroft.client/src/App.tsx` ya conecta `/register` con `RegistrationPage` | T31/T32 quedan solo como historial. El flujo vigente se gestiona en HU-01.7-T01/T03/T04 y la composición visual en HU-01.6-T01/T02; no recrear ni sustituir el router. |
| T21 | Tarea histórica preservada; cubre concurrencia SQL Server de alta corporativa y no forma parte del alcance personal | No ejecutar; T26 cubre la persistencia personal y esta HU no requiere la prueba corporativa. |
| T22 | No se localizó servicio ni clasificador de dominios | Retirado; no clasificar dominio ni consultar Organization por dominio. |

El detalle histórico no modifica el alcance vigente ni sus criterios CA-1 a CA-10.

## Domain

### [EP001-HU-01.2-T01] [Creación] Modelar el registro pendiente y su ciclo de vida

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Identity/PendingRegistration.cs`
- Crear: `Mycroft.Server/Domain/Entities/Identity/PendingRegistrationStatus.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IPendingRegistrationRepository.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IRegistrationCompletionRepository.cs`

**Descripción**:
Modelar el payload temporal previo a `User`/`Organization`: identificador de registro, email normalizado, nombre completo, hash BCrypt de contraseña, nombre de organización cuando aplique, tipo de cuenta, digest del OTP, timestamps UTC, contador de fallos y estado terminal. No almacenar el OTP en claro ni depender de un `UserId`. Definir métodos de expiración, consumo, invalidación, reenvío y acumulación de fallos; la abstracción de finalización también consulta si existe una Organization para un dominio normalizado.

**Criterios de aceptación**:
- [ ] El agregado exige email, hash, digest y timestamps UTC válidos; no conserva contraseña ni OTP en claro.
- [ ] El challenge tiene uso único, 15 minutos de validez, máximo cinco fallos acumulados y reenvío a partir de 60 segundos.
- [ ] Un registro activo para el mismo email no se reemplaza; la segunda solicitud conserva el challenge y el identificador existentes.
- [ ] `IRegistrationCompletionRepository` incluye consulta por dominio normalizado sin exponer entidades persistentes.
- [ ] Domain no depende de EF Core, Application, ASP.NET Core ni Infrastructure.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallenge.cs`

## Application

### [EP001-HU-01.2-T02] [Creación] Definir contratos y validadores de registro

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Identity/RegisterRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/VerifyRegistrationRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/ResendRegistrationRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/RegistrationChallengeResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/ClassifyRegistrationRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/RegistrationClassificationResponse.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/ClassifyRegistrationRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/RegisterRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/VerifyRegistrationRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/ResendRegistrationRequestValidator.cs`

**Descripción**:
Definir requests y responses planos para clasificar dominio, iniciar/verificar/reenviar registro. La clasificación acepta email y responde únicamente `Personal`, `CorporateNew` o `CorporateExisting` más si requiere nombre organizativo; no devuelve nombre/ID de organización ni consulta si el email tiene una cuenta activa. Validar nombre, email y longitudes compatibles con `Users`/`Organizations`; la contraseña exige ocho caracteres, mayúscula, minúscula, dígito y símbolo. El endpoint de inicio devuelve `registrationId`; no incluir `UserId`, `OrganizationId`, Role ni access token en los requests.

**Criterios de aceptación**:
- [ ] Los contratos contienen solo los datos necesarios para cada paso.
- [ ] La respuesta de clasificación no incluye datos de usuario ni de la organización existente, solo la categoría necesaria para el formulario.
- [ ] El password validator aplica exactamente las reglas aprobadas; no añade restricciones de historial o máximos no especificados.
- [ ] Email y nombres se validan contra formatos y límites documentados por el esquema Identity.
- [ ] Validadores usan FluentValidation y no duplican reglas de ciclo de vida del Domain.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Application/Validators/Identity/LoginRequestValidator.cs`

### [EP001-HU-01.2-T03] [Creación] Definir puertos y contrato de servicio de registro

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T02  
**Criterios de aceptación cubiertos**: CA-2, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/IRegistrationService.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IPasswordHasher.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IPublicEmailDomainClassifier.cs`

**Descripción**:
Definir abstracciones para clasificar/iniciar/verificar/reenviar el registro, hashing de contraseña y clasificación de dominio. Application no debe depender de IConfiguration, EF Core, el proveedor BCrypt ni implementaciones de Infrastructure. Reutilizar los puertos existentes `IOtpCodeGenerator`, `IOtpCodeProtector` e `IEmailService`.

**Criterios de aceptación**:
- [ ] El servicio expone operaciones de clasificar, iniciar, verificar y reenviar con `CancellationToken`.
- [ ] Los puertos no exponen tipos de EF Core/ASP.NET Core ni implementaciones concretas.
- [ ] No se duplican puertos de generación/protección OTP ni envío de email existentes.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Application/Ports/Identity/IOtpCodeGenerator.cs`
- `Mycroft.Server/Application/Ports/Identity/IOtpCodeProtector.cs`
- `Mycroft.Server/Application/Ports/Identity/IEmailService.cs`

### [EP001-HU-01.2-T10] [Creación] Iniciar registro y enviar OTP

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T02, EP001-HU-01.2-T03  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-8, CA-10, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`

**Descripción**:
Implementar la operación de inicio: normalizar email/dominio, clasificarlo, hashear contraseña y crear challenge temporal usando el repositorio. Reutilizar los puertos OTP/email existentes. Para una cuenta activa también crear/usar challenge y enviar OTP para mantener respuesta y flujo uniformes; una segunda solicitud mientras haya registro pendiente devuelve el mismo `registrationId`, no genera ni envía otro código. Si falla el envío, invalidar el challenge y permitir un nuevo intento inmediato.

**Criterios de aceptación**:
- [ ] La respuesta de inicio es HTTP 202 y tiene el mismo shape para email activo y nuevo.
- [ ] Cuenta activa: se envía OTP, pero no se crea `User`/`Organization`; el rechazo genérico se resuelve en verificación.
- [ ] Registro ya pendiente: se conserva challenge/ID, contador y cooldown; no se envía otro OTP.
- [ ] Se persiste solo hash BCrypt y digest OTP; no se devuelve ni registra el código.
- [ ] Error de email no produce una respuesta de éxito y permite reintento inmediato tras invalidar el challenge no entregado.
- [ ] Tests xUnit cubren clasificación, duplicado activo, pending existente y fallo de email.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`

### [EP001-HU-01.2-T11] [Refactorización] Reenviar OTP del registro con límites

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T03, EP001-HU-01.2-T10  
**Criterios de aceptación cubiertos**: CA-3, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`

**Descripción**:
Implementar reenvío del OTP de registro con 60 segundos de cooldown, invalidación del código previo, máximo de cinco intentos acumulados y vencimiento de 15 minutos desde el envío válido más reciente. Si una nueva solicitud fue rechazada por existir registro pendiente, reenviar solo mediante el `registrationId` existente.

**Criterios de aceptación**:
- [ ] Antes del cooldown no se reemplaza ni reenvía el challenge.
- [ ] Al reenviar, el digest anterior queda inutilizable y el contador de fallos se conserva.
- [ ] El challenge renovado expira 15 minutos después del último envío válido.
- [ ] Un fallo de entrega invalida el challenge no entregado y no responde como éxito; un intento nuevo puede iniciarse inmediatamente.
- [ ] Tests xUnit cubren cooldown, expiración, límite de intentos y reenvío.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Application/Services/Identity/OtpVerificationService.cs`

### [EP001-HU-01.2-T12] [Creación] Verificar OTP y finalizar alta atómicamente

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T03, EP001-HU-01.2-T10  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-11, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`

**Descripción**:
Verificar digest en tiempo constante y completar la cuenta solo tras un challenge válido. Si ya existe un usuario activo para el email, consumir/inutilizar el pending y rechazar genéricamente con 401, sin revelar la cuenta ni crear Organization/User. Para alta personal, crear Organization exclusiva y User Admin/Personal. Para dominio corporativo, incorporar como Employee si ya existe Organization; si no, crear Organization y primer User Admin/Corporate. El repositorio realiza la escritura en una transacción; respuesta satisfactoria HTTP 200 sin JWT.

**Criterios de aceptación**:
- [ ] OTP inválido, expirado, reutilizado o agotado devuelve rechazo 401 genérico y nunca emite token.
- [ ] Un email activo recibe 401 genérico después de verificar, y no se crea otra cuenta ni organización.
- [ ] El email de usuario eliminado puede crear una identidad nueva si supera la unicidad filtrada de HU-00.1.
- [ ] Usuario y nueva Organization se persisten juntos o no se persiste ninguno.
- [ ] Primer creador concurrente de dominio nuevo queda Admin; el perdedor de la carrera relee la Organization existente y se registra como Employee.
- [ ] Usuario corporativo de dominio existente queda Employee; dueño personal queda Admin con `AccountType.Personal`.
- [ ] Usuario registrado/Organization nueva solo se crean después de consumir OTP correctamente.
- [ ] Respuesta 200 confirma alta sin access token y conduce al cliente a `/login`.
- [ ] Tests xUnit cubren ramas personal/corporativa, duplicado activo y resultado de creación concurrente a nivel de servicio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Domain/Entities/Identity/Organization.cs`
- `Mycroft.Server/Domain/Entities/Identity/User.cs`

### [EP001-HU-01.2-T22] [Creación] Resolver clasificación de dominio en Application

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T03, EP001-HU-01.2-T10, EP001-HU-01.2-T11, EP001-HU-01.2-T12  
**Criterios de aceptación cubiertos**: CA-1, CA-2  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`

**Descripción**:
Implementar la operación de clasificación definida en `IRegistrationService`: normalizar el email, determinar si el dominio es público y, para dominios corporativos, consultar al repositorio si hay Organization asociada. Devolver únicamente `Personal`, `CorporateNew` o `CorporateExisting` y si debe solicitar nombre organizativo. No consultar ni revelar si el email concreto tiene User activo; no devolver OrganizationId ni nombre de tenant. La consulta pública permite conocer si el dominio corporativo tiene tenant, conforme a la decisión PO.

**Criterios de aceptación**:
- [ ] La operación usa el clasificador y el repositorio por abstracción; no accede directamente a DbContext.
- [ ] Dominio público resulta `Personal`; dominio corporativo sin Organization, `CorporateNew`; con Organization, `CorporateExisting`.
- [ ] La respuesta no revela datos de la organización ni estado de cuenta del email.
- [ ] Tests xUnit cubren las tres categorías y email con User activo sin revelar su estado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Domain/Repositories/IRegistrationCompletionRepository.cs`
- `Mycroft.Server/Application/Services/Identity/IRegistrationService.cs`

### [EP001-HU-01.2-T13] [Configuración] Registrar servicios y validadores Application

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T02, EP001-HU-01.2-T03, EP001-HU-01.2-T10, EP001-HU-01.2-T11, EP001-HU-01.2-T12, EP001-HU-01.2-T22  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Registrar manualmente `IRegistrationService` y los validadores de requests. No registrar implementaciones de Infrastructure ni usar assembly scanning.

**Criterios de aceptación**:
- [ ] Los servicios y validadores de Application de registro están registrados explícitamente.
- [ ] Application no referencia implementaciones de Infrastructure.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Application/DependencyInjection.cs`

## Infrastructure

### [EP001-HU-01.2-T04] [Creación] Configurar persistencia del registro pendiente

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01  
**Criterios de aceptación cubiertos**: CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/PendingRegistrationConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`

**Descripción**:
Configurar la tabla temporal de registro mediante Fluent API y añadir su DbSet al único `MycroftDbContext`. No crear FK a Users, porque el challenge existe antes de la cuenta. Crear índice único para un registro no terminal por email normalizado y un índice de expiración para la limpieza. No almacenar OTP en claro.

**Criterios de aceptación**:
- [ ] Columnas, nulabilidad y longitudes se corresponden con el agregado y los campos Identity existentes.
- [ ] No hay FK a Users ni se modifica el esquema de Users/Organizations en esta tarea.
- [ ] El índice impide más de un registro pendiente activo por email.
- [ ] Se conserva un único `MycroftDbContext`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/AuthenticationChallengeConfiguration.cs`

### [EP001-HU-01.2-T05] [Migración] Añadir esquema de registro pendiente

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T04  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddPendingRegistrations.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddPendingRegistrations.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**:
Generar y revisar la migración EF Core para la tabla/índices temporales de registro. No aplicar la migración ni añadir auto-migración al iniciar la API.

**Criterios de aceptación**:
- [ ] `Up` crea únicamente el esquema de registro pendiente aprobado e índices necesarios.
- [ ] `Down` revierte solo los objetos añadidos por esta migración.
- [ ] El snapshot representa el modelo acumulado.
- [ ] No se ejecuta `dotnet ef database update` ni se aplica la migración a ninguna base de datos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/copilot-instructions.md`
- Migraciones existentes de Identity y AuthenticationChallenges.

### [EP001-HU-01.2-T06] [Creación] Implementar repositorio EF de challenges de registro

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T04, EP001-HU-01.2-T05  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-8, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/PendingRegistrationRepository.cs`

**Descripción**:
Implementar `IPendingRegistrationRepository` con EF Core para insertar y recuperar por ID/email normalizado, serializar reemplazos/reenvíos/verificaciones, registrar fallos e invalidar/consumir challenges. Usar el lock/transacción SQL existente como referencia de concurrencia por clave. Una solicitud concurrente para un email pendiente devuelve el registro existente y no reinicia el contador ni cooldown.

**Criterios de aceptación**:
- [ ] Todas las mutaciones verifican estado vigente dentro de una operación serializada.
- [ ] El OTP en claro nunca se persiste; solo el digest.
- [ ] Una solicitud pendiente existente no crea una segunda fila activa.
- [ ] Se usa EF Core por tratarse de escrituras/estado transaccional; no se introduce Dapper.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/AuthenticationChallengeRepository.cs`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/SqlServerAuthenticationChallengeLock.cs`

### [EP001-HU-01.2-T07] [Creación] Finalizar cuenta y organización en una transacción

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T04, EP001-HU-01.2-T05  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7, CA-8, CA-9, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/RegistrationCompletionRepository.cs`

**Descripción**:
Implementar `IRegistrationCompletionRepository` con EF Core para consultar si existe una Organization por dominio normalizado, y con transacción SQL para comprobar email activo, consumir el registro y crear User y, si el dominio corporativo es nuevo, Organization. La unicidad de `Organizations.DomainName` resuelve la carrera entre primeros registros: solo una transacción crea la Organization/Admin; el contendiente vuelve a consultar y crea Employee en ella. Respetar el índice filtrado de email para permitir alta nueva de usuario eliminado.

**Criterios de aceptación**:
- [ ] User y nueva Organization se confirman juntos o se revierten juntos.
- [ ] Email activo no genera filas nuevas y se informa a Application como rechazo no enumerativo.
- [ ] Un conflicto concurrente de dominio se resuelve releyendo la Organization existente; solo el primer creador queda Admin.
- [ ] Un usuario incorporado a dominio existente recibe `Employee`; un tenant personal usa `OrganizationId` exclusivo y `Admin`.
- [ ] La consulta de existencia por dominio no devuelve nombre ni identificador de Organization.
- [ ] El método no expone DbContext/SQL a Controllers ni persiste usuario antes de validación OTP.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/OrganizationConfiguration.cs`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs`

### [EP001-HU-01.2-T08] [Creación] Implementar hashing BCrypt para registro

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T03  
**Criterios de aceptación cubiertos**: CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Security/BcryptPasswordHasher.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar `IPasswordHasher` usando la dependencia BCrypt ya instalada por Identity; configurar coste mínimo 12. No añadir paquete si el actual ya provee la implementación.

**Criterios de aceptación**:
- [ ] La contraseña se convierte a hash BCrypt con coste al menos 12 antes de guardarla en pending.
- [ ] Nunca se almacena contraseña en claro.
- [ ] Se registra la implementación por interfaz en DI, sin assembly scanning.
- [ ] Tests xUnit verifican que el hash puede comprobarse con el verificador existente y no coincide con el texto original.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/Security/BcryptPasswordVerifier.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

### [EP001-HU-01.2-T09] [Configuración] Clasificar y normalizar dominios de email

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T03  
**Criterios de aceptación cubiertos**: CA-2, CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Security/RegistrationOptions.cs`
- Crear: `Mycroft.Server/Infrastructure/Security/PublicEmailDomainClassifier.cs`
- Modificar: `Mycroft.Server/appsettings.json`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Configurar la lista inicial `gmail.com`, `hotmail.com`, `outlook.com`, `yahoo.com`, `icloud.com` como opciones. Normalizar con trim, lowercase invariant e IDNA ASCII antes de clasificar o consultar DomainName. Un dominio de la lista es personal; cualquier otro se clasifica como corporativo. Application consume el puerto `IPublicEmailDomainClassifier`.

**Criterios de aceptación**:
- [ ] La lista aprobada es configurable y se enlaza/valida en DI.
- [ ] Comparación de dominio usa formato normalizado IDNA ASCII y no depende de mayúsculas.
- [ ] Ninguna entrada de lista configura dominios desde el payload ni permite cambiar el tenant solicitado por el cliente.
- [ ] Tests xUnit cubren los cinco dominios públicos, dominio corporativo y normalización IDN/casing/espacios.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

### [EP001-HU-01.2-T14] [Creación] Eliminar registros pendientes vencidos

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T01, EP001-HU-01.2-T06  
**Criterios de aceptación cubiertos**: CA-3, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/BackgroundServices/ExpiredRegistrationCleanupService.cs`

**Descripción**:
Crear un `BackgroundService` que cada 15 minutos abra un scope DI y solicite al repositorio eliminar payloads cuyo OTP ya venció. La eliminación debe ocurrir en la primera pasada posterior al vencimiento (demora máxima aproximada de 15 minutos). Limpiar hash/datos personales pendientes; no aplicar migraciones al arrancar. Errores de una pasada se registran y no terminan el host.

**Criterios de aceptación**:
- [ ] La limpieza corre en intervalos configurables con default de 15 minutos.
- [ ] Se eliminan solo registros con `ExpiresAtUtc <= utcNow`; challenge vigente no se elimina.
- [ ] El worker usa el repositorio por interfaz y scope apropiado; no accede directamente a DbContext.
- [ ] Fallo de limpieza se registra sin interrumpir el API.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

### [EP001-HU-01.2-T15] [Configuración] Registrar Infrastructure de registro

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T06, EP001-HU-01.2-T07, EP001-HU-01.2-T08, EP001-HU-01.2-T09, EP001-HU-01.2-T14  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-10, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Registrar manualmente los repositorios por sus interfaces, hasher, clasificador, opciones y hosted cleanup service. No usar assembly scanning ni registrar implementaciones concretas en Application.

**Criterios de aceptación**:
- [ ] Todo nuevo servicio/repositorio de Infrastructure queda registrado explícitamente.
- [ ] `IRegistrationCompletionRepository` e `IPendingRegistrationRepository` se resuelven desde interfaces.
- [ ] El worker se registra como hosted service y usa scopes para repositorios scoped.
- [ ] No se añade `Database.Migrate()` ni aplicación automática de migraciones.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

## Mycroft.Server/API

### [EP001-HU-01.2-T16] [Refactorización] Exponer endpoints de registro en IdentityController

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T02, EP001-HU-01.2-T03, EP001-HU-01.2-T10, EP001-HU-01.2-T11, EP001-HU-01.2-T12, EP001-HU-01.2-T13, EP001-HU-01.2-T15, EP001-HU-01.2-T22  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-8, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/IdentityController.cs`

**Descripción**:
Añadir endpoints anónimos `POST /api/v1/identity/register/classification`, `/register`, `/register/verify` y `/register/resend`, invocando solo `IRegistrationService`. La ruta de clasificación devuelve únicamente la categoría de dominio y si requiere nombre organizativo; no devuelve datos del tenant ni estado de la cuenta de email. Inicio devuelve 202 con `RegistrationChallengeResponse` tanto para cuenta activa como nueva y reutiliza el ID si ya hay un pending; verificación satisfactoria devuelve 200 sin token; rechazo de OTP o email activo devuelve 401 genérico. No fijar un status concreto para fallo SMTP si la spec no lo prescribe; nunca devolver éxito.

**Criterios de aceptación**:
- [ ] Las cuatro rutas y responses se documentan con `ProducesResponseType`.
- [ ] Classification no revela nombres/IDs de organizaciones ni existencia de cuenta asociada al email.
- [ ] Los endpoints no reciben `UserId`/`OrganizationId` y no acceden a repositorios/DbContext/SQL.
- [ ] Email activo/pending no se revela en el inicio: misma respuesta 202 y no se envía un segundo OTP a pending existente.
- [ ] Verify/resend inválidos devuelven 401 genérico; verify exitoso devuelve 200 sin JWT.
- [ ] Tests xUnit de Controller verifican routing/status/response genéricos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `Mycroft.Server/Controllers/IdentityController.cs`

## Frontend

### [EP001-HU-01.2-T17] [Creación] Añadir cliente HTTP y tipos de registro

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T02, EP001-HU-01.2-T16  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-8, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/types/registration.ts`
- Crear: `mycroft.client/src/features/auth/services/registrationApi.ts`

**Descripción**:
Crear cliente sobre `fetch` siguiendo `identityApi` para clasificar dominio e iniciar, verificar y reenviar registro. Modelar requests/responses con tipos estrictos, manejar la clasificación, 202, 200, 401 y errores de transporte sin revelar si el email ya existe. No almacenar access token ni añadir librerías de API.

**Criterios de aceptación**:
- [ ] Requests usan las rutas `/api/v1/identity/register/classification`, `/register`, `/register/verify`, `/register/resend`.
- [ ] Tipos no usan `any` y el componente no llama `fetch` directamente.
- [ ] 401 se presenta con mensaje genérico de verificación, sin confirmar existencia de cuenta.
- [ ] Vitest verifica paths, payloads y tratamiento de 202/200/401/error de red.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `mycroft.client/src/features/auth/services/identityApi.ts`
- `mycroft.client/src/features/auth/types/auth.ts`

### [EP001-HU-01.2-T18] [Creación] Orquestar pasos del formulario de registro

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T17  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-8, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`

**Descripción**:
Crear hook para manejar los estados del registro: datos, clasificación del servidor, challengeId, código OTP, pending/loading/error y transición a login. Consultar clasificación cuando el email sea válido y antes de mostrar los campos condicionales; cancelar/ignorar respuestas de clasificación obsoletas al cambiar el email y bloquear el envío si no hay resultado vigente. Una respuesta 202 conduce a la etapa OTP; 401 es genérico; un verify exitoso navega a `/login`.

**Criterios de aceptación**:
- [ ] El hook usa `registrationApi`, evita duplicar lógica de requests y no guarda datos sensibles en storage persistente.
- [ ] La clasificación viene del servidor y distingue personal, corporativo nuevo y corporativo existente; no se deriva de una lista cliente.
- [ ] Cambiar el email invalida la clasificación anterior y evita que una respuesta tardía altere los campos del email actual.
- [ ] La consulta no muestra ni usa estado de cuenta activa para cambiar mensajes.
- [ ] Reenvío respeta el cooldown informado por el flujo y conserva el mismo registrationId cuando la API indica pending existente.
- [ ] El alta no se considera completa hasta el verify 200 y nunca obtiene token en ese paso.
- [ ] Vitest cubre estados de envío, error, OTP, reenvío y éxito.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- `mycroft.client/src/features/auth/services/identityApi.ts`

### [EP001-HU-01.2-T19] [Creación] Construir la página de registro personal/corporativo

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T18, EP001-HU-01.1-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Crear: `mycroft.client/src/features/auth/components/RegistrationPage.css`
- Crear: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Construir formulario accesible y responsive con nombre completo, email y password. Tras la clasificación vigente del servidor, mostrar nombre comercial solo para dominio corporativo nuevo, workspace editable para dominio personal y ningún campo organizativo para dominio corporativo existente. Presentar etapa OTP de seis dígitos, expiración, cooldown/reenvío, errores genéricos y enlace a login. Mantener dirección visual de AuthPage y no añadir librerías de formularios no instaladas.

**Criterios de aceptación**:
- [ ] Datos requeridos y campos condicionales corresponden al flujo personal/corporativo.
- [ ] La validación de contraseña refleja las reglas acordadas antes de enviar; API permanece autoridad final.
- [ ] La etapa OTP explica expiración/reenvío y no revela si email tenía cuenta activa.
- [ ] Verify exitoso lleva a `/login`; no se inicia sesión automáticamente.
- [ ] Vitest cubre campos condicionales, validación, respuesta genérica y pasos OTP.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

### [EP001-HU-01.2-T20] [Refactorización] Conectar la ruta /register

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T19, EP001-HU-01.1-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Añadir `/register` al router existente y mantener `/` como Home pública. No crear otro BrowserRouter ni modificar las rutas `/login` y `/dashboard` que incorpora HU-01.3.

**Criterios de aceptación**:
- [ ] Navegación CTA y carga directa de `/register` renderizan `RegistrationPage`.
- [ ] El router raíz de HU-01.1 se reutiliza.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `mycroft.client/src/App.tsx`

---

**Dependencias existentes**: HU-00.1 (modelo/esquema Identity) y HU-00.5 para la autenticación posterior y el verificador BCrypt reutilizado. El registro no depende de OTP, correo, SMTP ni MFA.
**Advertencia de contexto**: no existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; se aplican los contextos existentes. El alta reutiliza el esquema vigente y no requiere migración.

## Referencia histórica T23-T32 — no ejecutar

El clarifier verificó que el contrato, validador, hasher BCrypt, servicio, repositorio, controller, registros DI, persistencia y pruebas de controller ya existen. No crear ni modificar esos artefactos desde este backlog. Las descripciones y checkboxes de este bloque se conservan solo como historial; no son tareas activas. No hay tareas activas en HU-01.2 ni tareas activas que dependan de T28.

### [EP001-HU-01.2-T23] [Histórica, completada; no ejecutar] Definir el contrato de persistencia del alta personal

**Estado**: Contrato existente según la línea base verificada por clarifier. No crear ni reabrir.

**Capa**: Domain<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: Ninguna; reutiliza las entidades existentes `User` y `Organization`. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-6, CA-9<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Repositories/IUserRegistrationRepository.cs`

**Descripción**:
Definir un contrato para intentar crear juntos un `Organization` y un `User`, indicando si el email ya tiene una cuenta activa sin devolver detalles de la cuenta. No añadir entidades, estados pendientes ni reglas basadas en dominios.

**Criterios de aceptación**:
- [ ] El contrato admite crear una organización personal y el usuario que se asociará a ella.
- [ ] El resultado distingue únicamente creación correcta de rechazo no enumerativo por email activo.
- [ ] Domain no añade dependencias externas ni altera `User`/`Organization`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-01.2; `Mycroft.Server/Domain/Entities/Identity/User.cs`; `Mycroft.Server/Domain/Entities/Identity/Organization.cs`.

### [EP001-HU-01.2-T24] [Histórica, completada; no ejecutar] Definir contrato y validación de registro

**Estado**: Request, servicio, puerto y validador existentes. No crear ni reabrir.

**Capa**: Application<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: EP001-HU-01.2-T23. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-7<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Identity/RegisterRequest.cs`
- Crear: `Mycroft.Server/Application/Services/Identity/IRegistrationService.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IPasswordHasher.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/RegisterRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Services/Identity/RegistrationRejectedException.cs`

**Descripción**:
Definir request de nombre completo, email y contraseña y validar campos requeridos, formato sintáctico del email y política de contraseña aprobada. Limitar `FullName` a 88 caracteres para que `<FullName>'s Workspace` no supere `Organizations.Name NVARCHAR(100)`; no modificar esquema ni generar migración. No verificar titularidad, clasificar dominios ni introducir reglas no presentes en la spec.

**Criterios de aceptación**:
- [ ] Email y nombre se validan sintácticamente; `FullName` admite como máximo 88 caracteres y permite derivar el nombre del workspace dentro del límite existente de 100.
- [ ] Se reutiliza el esquema vigente de `Users` y `Organizations`; esta regla no requiere migración.
- [ ] La contraseña exige al menos ocho caracteres, mayúscula, minúscula, dígito y símbolo.
- [ ] Application depende del puerto de hash y del repositorio Domain, no de BCrypt, EF Core ni ASP.NET Core.
- [ ] Las pruebas existentes de validadores cubren entradas válidas, email inválido y política de contraseña.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-01.2; `Mycroft.Server/Application/Validators/Identity/LoginRequestValidator.cs`.

### [EP001-HU-01.2-T25] [Histórica, completada; no ejecutar] Implementar hashing BCrypt de contraseñas nuevas

**Estado**: Hasher BCrypt, registro DI y pruebas existentes. No crear ni reabrir.

**Capa**: Infrastructure<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: EP001-HU-01.2-T24. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-7<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Security/BcryptPasswordHasher.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Crear: `tests/Unit/Infrastructure/Security/BcryptPasswordHasherTests.cs`

**Descripción**:
Implementar `IPasswordHasher` usando la dependencia BCrypt existente, con coste mínimo 12, y registrar explícitamente la implementación. No modificar el verificador usado por login ni almacenar la contraseña en claro.

**Criterios de aceptación**:
- [ ] Un hash generado puede verificarse con el verificador BCrypt existente y no coincide con la contraseña original.
- [ ] El coste configurado es al menos 12.
- [ ] Infrastructure registra la interfaz sin assembly scanning ni dependencia desde Application hacia BCrypt.
- [ ] Las pruebas existentes xUnit cubren el hash generado.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-01.2; `Mycroft.Server/Infrastructure/Security/BcryptPasswordVerifier.cs`; `Mycroft.Server/Infrastructure/DependencyInjection.cs`.

### [EP001-HU-01.2-T26] [Histórica, completada; no ejecutar] Persistir usuario y workspace personal en una operación atómica

**Estado**: Repositorio y persistencia existentes. La advertencia del clarifier sobre cobertura específica de atomicidad se conserva fuera de alcance; no abre una tarea de implementación en esta HU.

**Capa**: Infrastructure<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: EP001-HU-01.2-T23, EP001-HU-01.2-T25. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-6, CA-9<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/UserRegistrationRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Consultar y reutilizar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Consultar y reutilizar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs`
- Consultar y reutilizar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/OrganizationConfiguration.cs`

**Descripción**:
Implementar el contrato con EF Core, comprobando cuenta activa y guardando `Organization` y `User` mediante el mismo `MycroftDbContext`/`SaveChangesAsync`, que hace atómica la escritura relacional. Reutilizar la unicidad filtrada actual de email (`IsDeleted = 0`) para permitir volver a registrar una cuenta eliminada y manejar la carrera de duplicados sin filtrar detalles. No cambiar el esquema ni añadir migración.

**Criterios de aceptación**:
- [ ] La creación persiste ambas entidades juntas o ninguna; un rechazo no deja organización huérfana.
- [ ] El repositorio no crea cuenta para email activo; una colisión concurrente del índice devuelve el mismo resultado no enumerativo.
- [ ] La cuenta eliminada no bloquea el email conforme al índice filtrado ya configurado.
- [ ] Se reutiliza EF Core para la escritura; no se añade Dapper, tabla pendiente ni migración innecesaria.
- [ ] El repositorio queda registrado por interfaz, sin acceso desde Controllers a DbContext/SQL.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-01.2; `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`; `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs`.

### [EP001-HU-01.2-T27] [Histórica, completada; no ejecutar] Orquestar alta inmediata de workspace personal

**Estado**: Servicio y registro DI existentes, con cobertura xUnit existente. No crear ni reabrir.

**Capa**: Application<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: EP001-HU-01.2-T24, EP001-HU-01.2-T25, EP001-HU-01.2-T26. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`
- Crear: `tests/Unit/Application/Identity/RegistrationServiceTests.cs`

**Descripción**:
Validar el request, generar el hash BCrypt y construir una `Organization` exclusiva con nombre `<FullName>'s Workspace`, `DomainName = null`, `IsPersonal = true`; construir `User` activo con `AccountType.Personal`, rol `Admin` y el `OrganizationId` recién creado. El límite de 88 caracteres de `FullName` mantiene el nombre derivado dentro de `Organizations.Name NVARCHAR(100)`. Reutilizar el esquema vigente, sin migración. Invocar el repositorio atómico. El servicio de registro no inicia sesión ni emite token; tras cualquier `204`, el cliente navega a `/login` sin invocar login ni crear sesión. No consultar dominio o invocar servicios de email.

**Criterios de aceptación**:
- [ ] El flujo crea el workspace y la cuenta activa en el mismo intento; solo comunica éxito tras persistencia completa.
- [ ] Se rechaza `FullName` de más de 88 caracteres; un nombre de 88 caracteres produce un workspace de como máximo 100, sin truncamiento ni migración.
- [ ] Una cuenta activa rechazada genera un error genérico que no confirma si existe; email de cuenta eliminada puede reutilizarse.
- [ ] El servicio no emite JWT, no verifica email y no depende de OTP, SMTP o `IEmailService`.
- [ ] Los servicios y validadores quedan registrados explícitamente en Application DI.
- [ ] Pruebas xUnit cubren creación personal, atributos/rol/hash, duplicado activo y fallo de persistencia.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-01.2; `Mycroft.Server/Application/DependencyInjection.cs`; `Mycroft.Server/Domain/Entities/Identity/User.cs`; `Mycroft.Server/Domain/Entities/Identity/Organization.cs`.

### [EP001-HU-01.2-T28] [Histórica, completada; no ejecutar] Exponer endpoint anónimo de registro

**Estado**: Controller y pruebas de ambas ramas existentes. La descripción de `204 No Content` común que sigue documenta el contrato histórico y está supersedida por el contrato validado por Clarifier el 2026-11-01; esta tarea sigue completada y no ejecutable.

**Capa**: Mycroft.Server/API<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias históricas**: EP001-HU-01.2-T27. No ejecutable.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-8, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/RegistrationController.cs`
- Crear: `tests/Unit/API/RegistrationControllerTests.cs`

**Descripción**:
Descripción histórica: el endpoint existente `POST /api/v1/identity/register` es anónimo y delega en `IRegistrationService`. En la línea base revisada, el controller devolvía el mismo `204 No Content` tras persistir el alta y ante `RegistrationRejectedException` por email activo. Esa respuesta común fue supersedida por el contrato validado por Clarifier; el cambio activo pertenece a T33/T34.

**Criterios de aceptación**:
- [ ] El endpoint solo recibe nombre completo, email y contraseña y no acepta UserId/OrganizationId.
- [ ] El endpoint lleva `[AllowAnonymous]`, ya que `Program.cs` configura una política de autorización por defecto.
- [x] El alta creada y el rechazo genérico por email activo producen ambos `204 No Content`; el resultado no permite distinguirlos.
- [x] Las pruebas existentes de Controller verifican `NoContentResult` para ambas ramas.
- [x] El endpoint no devuelve JWT ni confirma titularidad del email.
- [ ] El Controller no contiene lógica de persistencia ni accede a repositorios, DbContext o SQL.
- [ ] No hay endpoints de OTP, confirmación o correo en el flujo de registro.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-01.2; `Mycroft.Server/Controllers/IdentityController.cs`.

### [EP001-HU-01.2-T29] [Histórica, completada; no ejecutar] Crear cliente HTTP tipado de registro

**Estado**: Cliente y prueba existentes. La actualización del consumidor al contrato HTTP validado pertenece a EP001-HU-01.7-T02; no duplicar en HU-01.2. La expectativa histórica de solo `204` está supersedida.

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: Ninguna ejecutable. T28 es solo dependencia histórica completada.<br>
**Criterios de aceptación cubiertos**: CA-2, CA-4, CA-5, CA-6, CA-8, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/types/registration.ts`
- Crear: `mycroft.client/src/features/auth/services/registrationApi.ts`
- Crear: `mycroft.client/src/features/auth/services/registrationApi.test.ts`

**Descripción**:
Implementar el cliente `fetch` para el endpoint de registro con tipos estrictos. Aceptar únicamente `204 No Content` como respuesta contractual de registro y convertir otras respuestas o fallos de transporte en un error genérico, sin analizar información que revele estado de cuenta. Mantener el payload de nombre, email y contraseña; no almacenar credenciales/token ni inferir información de cuentas.

**Criterios de aceptación**:
- [ ] El request envía únicamente nombre completo, email y contraseña a `/api/v1/identity/register`.
- [ ] Solo `204 No Content` habilita el siguiente paso; respuestas distintas y fallos de red usan el mismo error genérico.
- [ ] No hay llamadas de clasificación, OTP, confirmación por correo ni envío de email.
- [ ] Las pruebas Vitest cubren path, payload, éxito, error de validación y rechazo genérico.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.2; `mycroft.client/src/features/auth/services/identityApi.ts`; `mycroft.client/src/features/auth/types/auth.ts`.

### [EP001-HU-01.2-T30] [Histórica, trasladada; no ejecutar] Completar el flujo tras el `204` sin autenticar

**Estado**: El cambio pendiente de flujo sin login corresponde a EP001-HU-01.7-T03. No ejecutar desde HU-01.2.

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: Ninguna ejecutable. La tarea vigente está en EP001-HU-01.7-T03.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-6, CA-7, CA-8, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- Crear: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.test.ts`

**Descripción**:
Encapsular estado de envío, carga, errores y éxito mediante `registrationApi`. Tratar cualquier `204` como fin satisfactorio del flujo de registro, sin invocar `identityApi.login`, consultar el provider de sesión ni aceptar/guardar un access JWT. El cliente no distingue entre alta creada y rechazo genérico de email activo; ambos reciben la misma respuesta contractual.

**Criterios de aceptación**:
- [ ] El hook ofrece estados de carga, error y éxito únicamente para el registro; cualquier `204` completa el envío sin un paso de autenticación posterior.
- [ ] No contempla clasificación de dominio, estado OTP, challenge, reenvío ni verificación de email.
- [ ] Después de cualquier `204`, `identityApi.login` no se invoca y no se establece ni conserva sesión/token; un fallo de registro conserva el error genérico actual.
- [ ] Vitest cubre `204`, fallo de registro, ausencia de invocación a login y ausencia de sesión/token.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.2; `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`; `mycroft.client/src/features/auth/services/registrationApi.ts`.

### [EP001-HU-01.2-T31] [Histórica, trasladada; no ejecutar] Mantener confirmación local y formulario de alta personal

**Estado**: La validación local corresponde a EP001-HU-01.7-T01; la presentación/toggles corresponden a EP001-HU-01.6-T02/T03. No ejecutar desde HU-01.2.

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: Ninguna ejecutable. Consultar EP001-HU-01.7-T01 y EP001-HU-01.6-T02/T03.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-7, CA-8, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Conservar el formulario existente con nombre completo, email, contraseña y confirmación local; comparar ambos valores, bloquear el envío si difieren y no añadir la confirmación al request. Preservar estados de carga/error y el enlace a login. La navegación tras el `204` se cubre en T32.

**Criterios de aceptación**:
- [ ] Se solicitan nombre, email, contraseña y confirmación; `FullName` admite como máximo 88 caracteres y se muestra la política aprobada.
- [ ] La confirmación se compara solo en UI, muestra el error cuando difiere y bloquea el envío hasta coincidir.
- [ ] El request contiene únicamente `fullName`, `email` y `password`; no se añaden confirmación, token ni datos de sesión.
- [ ] Vitest cubre discrepancia, corrección, bloqueo del envío y payload sin confirmación.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.2; `mycroft.client/src/features/auth/components/AuthPage.tsx`; `mycroft.client/src/App.tsx`.

### [EP001-HU-01.2-T32] [Histórica, trasladada; no ejecutar] Completar el alta en la ruta pública con destino `/login`

**Estado**: El flujo tras `204` corresponde a EP001-HU-01.7-T04; el enrutamiento/composición visual auth corresponde a EP001-HU-01.6-T01/T02. No ejecutar desde HU-01.2.

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: Ninguna ejecutable. Consultar EP001-HU-01.7-T04 y EP001-HU-01.6-T01/T02.<br>
**Criterios de aceptación cubiertos**: CA-1, CA-8<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Reutilizar la ruta `/register` ya conectada en `App.tsx`. Tras cualquier `204`, navegar a `/login` sin invocar login, establecer sesión, aceptar JWT ni navegar a `/dashboard`. La respuesta y el destino visibles son iguales para alta nueva y rechazo genérico por email activo; un error distinto de `204` mantiene el formulario y el mensaje genérico existente.

**Criterios de aceptación**:
- [ ] La ruta directa y el CTA de la Home siguen mostrando `RegistrationPage`; no se modifica ni duplica el router existente.
- [ ] Cualquier `204` conduce a `/login`; las pruebas verifican que no se llama a login, no hay sesión/token y no se alcanza `/dashboard`.
- [ ] Alta nueva y rechazo de email activo usan el mismo `204` y producen el mismo resultado visible; no se modifica el contrato API.
- [ ] Un fallo distinto de `204` no navega ni comunica éxito y conserva el error genérico.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.2; spec HU-01.3; `mycroft.client/src/App.tsx`.

### [EP001-HU-01.2-T21] [Histórica, no ejecutar] Probar concurrencia de alta corporativa en SQL Server

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T05, EP001-HU-01.2-T07  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `tests/Unit/Infrastructure/Identity/RegistrationCompletionSqlServerTests.cs`

**Descripción**:
Añadir una prueba de integración opt-in al proyecto xUnit existente, configurada con trait `Category=SqlServer` y connection string local suministrada por `MYCROFT_TEST_CONNECTION_STRING`. Ejecutar dos registros verificados concurrentes para el mismo dominio corporativo y comprobar que se crea una única Organization, un único Admin y el otro usuario queda Employee. Requiere SQL Server local con la migración ya aplicada manualmente por el desarrollador; la prueba no ejecuta `database update`, no crea ni elimina la base y no añade dependencias de testcontainers.

**Criterios de aceptación**:
- [ ] La prueba usa la configuración SQL Server local y se ejecuta de forma explícita con filtro `Category=SqlServer`.
- [ ] Dos primeros registros concurrentes del mismo dominio dejan una Organization, exactamente un Admin y el otro usuario como Employee.
- [ ] Sin `MYCROFT_TEST_CONNECTION_STRING`, la prueba opt-in informa claramente el requisito y no se ejecuta dentro de la suite unitaria estándar.
- [ ] La prueba no aplica migraciones ni modifica bases de datos automáticamente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `tests/Unit/Mycroft.Server.UnitTests.csproj`
- `.github/copilot-instructions.md`