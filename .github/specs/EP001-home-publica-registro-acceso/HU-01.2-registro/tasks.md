# Tareas — HU-01.2 Registro personal y corporativo

## Resumen
- Total de tareas: 22.
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server/API y Frontend.
- Archivos a crear: 34.
- Archivos a modificar: 8.
- Estimación total: 22-44 horas (2.75-5.5 días laborables).
- Validación PO: aprobada en sesión el 2026-10-23; las decisiones adicionales de registro se transcriben en estas tareas sin modificar `spec.md`.
- Persistencia: EF Core para registro pendiente, finalización atómica y migración; no usar Dapper para este flujo transaccional.
- Tests: existe xUnit en `tests/Unit` y Vitest en el cliente; los criterios de las tareas incluyen pruebas relevantes sin crear un proyecto de tests nuevo.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | T02, T17, T19, T22 |
| CA-2 | T02, T09, T10, T16, T17, T18, T19, T22 |
| CA-3 | T01, T06, T10, T11, T12, T14 |
| CA-4 | T01, T04, T05, T06, T10, T12 |
| CA-5 | T07, T10, T12 |
| CA-6 | T07, T10, T12 |
| CA-7 | T07, T10, T12 |
| CA-8 | T10, T12, T16, T17 |
| CA-9 | T07, T12 |
| CA-10 | T02, T08, T10, T17, T19 |
| CA-11 | T12, T16, T18, T19, T20 |
| CA-12 | T06, T10, T11, T12, T14, T16, T18 |
| CA-13 | T07, T12 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)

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

**Dependencias externas existentes**: HU-00.1 (modelo/esquema Identity) y HU-00.5 (OTP generator/protector, email, BCrypt verifier y login/MFA).  
**Advertencia de contexto**: no existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; se aplican los contextos existentes. No aplicar migraciones; CI aplica a Azure y el desarrollador puede hacerlo manualmente a SQL Server local.

### [EP001-HU-01.2-T21] [Creación] Probar concurrencia de alta corporativa en SQL Server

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