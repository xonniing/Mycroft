# HU-00.5 — Autenticación y contrato confiable del usuario actual

## Resumen vigente (spec 2026-10-30)
- Tareas activas nuevas: 5 (T17-T21); estimación: 5-10 horas.
- Tareas históricas: T01-T16, descritas abajo y no ejecutables como están redactadas porque su flujo OTP/SMTP fue retirado.
- Capas afectadas ahora: Domain, Application, Infrastructure y Mycroft.Server/API. El JWT y la validación Bearer existentes se conservan.
- Alcance vigente: validar credenciales y devolver directamente un único access JWT de una hora; eliminar OTP y correo del flujo de autenticación. No incluye registro, provisioning ni recuperación.
- La migración para retirar la tabla de desafíos, si corresponde al esquema gestionado, se genera como artefacto y no se aplica desde esta HU.

## Advertencias de contexto
- No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; sí existe y se leyó `.github/context/database/DB_Module_Identity.md`. Se aplican los contextos disponibles y las convenciones observadas en el código.
- Existen suites xUnit y Vitest en `tests/Unit/` y `mycroft.client/src/`; T17-T21 actualizan o retiran las pruebas de autenticación existentes, sin crear proyectos de test.
- El código actual contiene autenticación con OTP, validación Bearer, `JwtTokenService`, adaptadores OTP/SMTP, `IdentityController` y cliente `identityApi`. T17-T21 los refactorizan para el login directo y retiran OTP/SMTP; se conservan `User`, `UserRole`, `AccountType`, `MycroftDbContext` y `UserConfiguration`.

## Trazabilidad de criterios de aceptación

| Criterio | Tareas activas / evidencia conservada |
|---|---|
| CA-1 | EP00-HU005-T18, EP00-HU005-T20 |
| CA-2 | EP00-HU005-T18, EP00-HU005-T20; evidencia reutilizable de T04 |
| CA-3 | EP00-HU005-T17, EP00-HU005-T18, EP00-HU005-T19, EP00-HU005-T20, EP00-HU005-T21 |
| CA-4 | EP00-HU005-T17, EP00-HU005-T18; emisor JWT existente de T09 |
| CA-5 | EP00-HU005-T17, EP00-HU005-T18; TTL ya implementado en T09 |
| CA-6 | EP00-HU005-T12, EP00-HU005-T14 y EP00-HU005-T15 históricos implementados; se conservan sin cambios |
| CA-7 | EP00-HU005-T14 y EP00-HU005-T15 históricos implementados; consumo del contrato corresponde a HU-00.3 |
| CA-8 | EP00-HU005-T18, EP00-HU005-T20 |
| CA-9 | EP00-HU005-T18, EP00-HU005-T20 |
| CA-10 | EP00-HU005-T17, EP00-HU005-T18, EP00-HU005-T19, EP00-HU005-T20, EP00-HU005-T21 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)

## Historial de tareas previas (T01-T16; referencia, no ejecutar)

El detalle histórico se conserva a continuación. El informe de coherencia confirma que T01-T16 se implementaron; T06/T07 quedaron sin ejercicio real de email. Las tareas que exigen OTP, verificación o SMTP están supersedidas por la decisión PO del 2026-10-30. T03 conserva pendiente la validación SQL Server de su artefacto; no se debe aplicar una migración desde esta HU.

| Tarea histórica | Estado observado | Tratamiento vigente |
|---|---|---|
| T01-T02 | Implementadas | Se retira el modelo/contrato OTP en T17-T18. |
| T03 | Implementada; integración SQL Server no validada | T19 elimina el modelo persistente OTP y genera migración de retirada, sin aplicarla. |
| T04-T05 | Implementadas | Se conserva BCrypt de T04; se retira la protección OTP de T05 en T19. |
| T06-T07 | Parciales según el informe; flujo OTP implementado | Se sustituyen por autenticación directa en T18-T20. |
| T08 | Implementada; SMTP real no ejercitado | Adaptador SMTP y puerto se retiran en T18-T19. |
| T09 | Implementada; validación PEM runtime pendiente según informe | Se conserva `IJwtTokenService`/`JwtTokenService`; T18 lo invoca tras credenciales válidas. |
| T10-T11 | Implementadas | Se ajustan los registros DI en T18-T19. |
| T12 | Implementada | La validación Bearer en `Program.cs` permanece fuera del Controller. |
| T13 | Implementada con login, verify y resend | T20 conserva únicamente login y responde con el token del servicio. |
| T14-T15 | Implementadas | Se conservan sin cambios; HU-00.3 consume el contrato confiable. |
| T16 | Implementada con OTP y validada con API mock | El flujo de cliente sin OTP se descompone en HU-01.3; no duplicar ese trabajo aquí. |

Las casillas y descripciones que siguen documentan el alcance histórico, no son criterios pendientes de la spec vigente.

## Domain

### [EP00-HU005-T01] [Creación] Modelar el ciclo de vida del desafío OTP
**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-3, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallenge.cs`
- Crear: `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallengeStatus.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IAuthenticationChallengeRepository.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IUserAuthenticationRepository.cs`

**Descripción**: Modelar un desafío de autenticación independiente de EF Core y ASP.NET Core. El estado contiene referencia, usuario, digest del OTP, instantes UTC de emisión/caducidad, contador acumulado de fallos, estado de entrega/activación y marca terminal. Un desafío inicia como `PendingDelivery`; solo se activa tras confirmar la entrega y mientras siga siendo el desafío actual. Consumo, invalidación, expiración y quinto fallo lo hacen terminal. Un reenvío hereda el contador del desafío reemplazado. No añadir campos a `User` ni reglas de enrollment.

**Criterios de aceptación**:
- [x] El Domain admite como máximo cinco intentos fallidos acumulados entre reenvíos; el quinto fallo terminaliza el desafío y no permite verificarlo después.
- [x] Un desafío consumido, invalidado, expirado o agotado no puede volver a consumirse; las transiciones no dependen de fecha local ni infraestructura.
- [x] Los repositorios son abstracciones y Domain no referencia Application, Infrastructure, EF Core ni ASP.NET Core.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-00.5.

## Application

### [EP00-HU005-T02] [Creación] Definir contratos del flujo de autenticación
**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-6, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/IAuthenticationService.cs`
- Crear: `Mycroft.Server/Application/Services/Identity/IOtpVerificationService.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IPasswordVerifier.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IOtpCodeGenerator.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IOtpCodeProtector.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IEmailService.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IJwtTokenService.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/LoginRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/VerifyOtpRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/ResendOtpRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/OtpChallengeResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/AuthenticationResponse.cs`

**Descripción**: Definir contratos planos para credenciales, referencia opaca de desafío, verificación, reenvío y resultado de autenticación. Los endpoints nunca aceptan `UserId` ni `OrganizationId` como identidad del actor. Application depende solo de abstracciones y no expone entidades persistentes.

**Criterios de aceptación**:
- [x] Los contratos permiten iniciar login, verificar OTP y reenviar OTP sin incluir registro, provisioning o recuperación.
- [x] La respuesta previa al OTP no contiene JWT; la respuesta autenticada contempla solo access token.
- [x] `IEmailService` abstrae la entrega sin fijar un vendor ni exponer credenciales de transporte.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5; `.github/docs/functional-requirement/RF01_Identity_Access.md`; `.github/docs/functional-requirement/RF17_Email_Notification.md`.

### [EP00-HU005-T06] [Creación] Orquestar credenciales y emisión inicial del OTP
**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02, EP00-HU005-T03, EP00-HU005-T04, EP00-HU005-T05, EP00-HU005-T08  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/LoginRequestValidator.cs`

**Descripción**: Localizar exclusivamente una cuenta existente y activa, validar `PasswordHash` mediante el verificador BCrypt y usar `Users.OrganizationId` como tenant, sin resolver dominio ni crear cuentas. Tras credenciales correctas, crear el desafío de 6 dígitos, persistir su digest antes de enviar por `IEmailService` y devolver solo la referencia del desafío. Un fallo de entrega invalida el desafío creado y produce resultado no-success, nunca JWT. Mantener genérica la respuesta de credenciales inválidas.

**Criterios de aceptación**:
- [x] Usuario inexistente, eliminado o contraseña incorrecta no se distinguen en el resultado externo y se traducen a `401 Unauthorized` con «Usuario no autorizado».
- [x] Se usa el hash BCrypt existente; no se crea ni modifica usuario, organización, tenant o contraseña.
- [x] La emisión usa OTP numérico de seis dígitos con expiración de 15 minutos y no emite token antes del segundo factor.
- [x] El tenant procede de `User.OrganizationId`; no se consulta `Organizations.DomainName`.
- [x] Ante fallo de email no se comunica éxito ni se emite JWT; el desafío fallido queda invalidado.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-00.5; RF01; RF17.

### [EP00-HU005-T07] [Creación] Verificar y reenviar OTP con límites de servidor
**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T01, EP00-HU005-T02, EP00-HU005-T03, EP00-HU005-T05, EP00-HU005-T08, EP00-HU005-T09  
**Criterios de aceptación cubiertos**: CA-3, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/OtpVerificationService.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/VerifyOtpRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/ResendOtpRequestValidator.cs`

**Descripción**: Verificar el digest con comparación de tiempo constante y delegar al repositorio las mutaciones serializadas por `UserId`. Cada error incrementa el contador acumulado entre desafíos; al quinto, el desafío se terminaliza y no se admite otro reenvío para reiniciar el límite. Expiración, uso previo, invalidación, OTP incorrecto o agotamiento no autentican y se exponen con la respuesta genérica aprobada. El servidor impone 60 segundos entre emisión y reenvío. El desafío nuevo se persiste como `PendingDelivery` heredando los fallos del anterior; SMTP se ejecuta fuera de la transacción y solo tras éxito se activa bajo lock si sigue siendo el actual. El fallo de entrega invalida el pendiente; un email tardío nunca reactiva un desafío reemplazado.

**Criterios de aceptación**:
- [x] La verificación admite un único consumo exitoso y no emite JWT en fallo, expiración, reutilización o cinco intentos agotados; el estado terminal se persiste atómicamente.
- [x] El contador de intentos fallidos se hereda entre reenvíos y no puede reiniciarse; verificaciones concurrentes no pueden consumir dos veces ni superar el límite de cinco.
- [x] El reenvío se rechaza antes de 60 segundos según reloj UTC del servidor, crea pendiente, terminaliza el previo, envía fuera de transacción y activa solo si sigue vigente y la entrega tuvo éxito.
- [x] El error de OTP incorrecto o expirado se traduce a `401 Unauthorized` con «Usuario no autorizado».
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; RF01.

### [EP00-HU005-T10] [Configuración] Registrar Application con DI explícita
**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02, EP00-HU005-T06, EP00-HU005-T07  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**: Registrar manualmente los servicios, puertos y validadores de Application de esta HU. No usar assembly scanning ni registrar implementaciones de Infrastructure en esta capa.

**Criterios de aceptación**:
- [x] Todos los servicios y validadores creados para HU-00.5 quedan registrados explícitamente.
- [x] No se introducen dependencias de Infrastructure ni escaneo de assemblies.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5.

### [EP00-HU005-T14] [Creación] Definir contrato Application del usuario actual
**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02  
**Criterios de aceptación cubiertos**: CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/ICurrentUser.cs`

**Descripción**: Exponer mediante una abstracción independiente de ASP.NET Core el `UserId` y `OrganizationId` autenticados y los valores de `Role` y `AccountType` derivados de claims. Este contrato será el límite confiable que consumirá HU-00.3; nunca toma identidad de un DTO de request.

**Criterios de aceptación**:
- [x] El contrato requiere identidad autenticada y expone como mínimo `UserId` y `OrganizationId`.
- [x] `Role` y `AccountType` conservan sus valores numéricos y proceden de los claims verificados.
- [x] Application no referencia `HttpContext`, `ClaimsPrincipal`, ASP.NET Core ni entidades persistentes.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-00.5; spec HU-00.3.

## Infrastructure

### [EP00-HU005-T03] [Creación] Persistir desafíos OTP con consumo atómico
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T01; `HU-00.1/TASK-002`, `HU-00.1/TASK-003`  
**Criterios de aceptación cubiertos**: CA-3, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/AuthenticationChallengeConfiguration.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/AuthenticationChallengeRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/SqlServerAuthenticationChallengeLock.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddAuthenticationChallenges.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddAuthenticationChallenges.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**: Usar SQL Server y EF Core para mantener el estado compartido entre instancias. Crear tabla propia con digest, usuario, emisión/caducidad UTC, fallos, estado y `TerminalAtUtc`; nunca almacenar el OTP en claro ni añadir columnas a `Users`. Serializar por `UserId` emisión/reemplazo, activación, incremento de intento, consumo e invalidación mediante `sp_getapplock` exclusivo con `LockOwner=Transaction`, antes de leer o mutar, dentro de la execution strategy EF. Crear índice único filtrado por `UserId` para `TerminalAtUtc IS NULL`. La migración se genera y revisa, pero no se aplica.

**Criterios de aceptación**:
- [x] Un índice único filtrado permite como máximo un desafío no terminal por usuario; el lock transaccional serializa emisión/reemplazo y mutaciones entre instancias.
- [x] Reemplazar un desafío terminaliza el anterior dentro de la misma transacción; expiración, consumo, invalidación y quinto fallo también establecen `TerminalAtUtc`.
- [x] La tabla no almacena OTP en claro ni añade campos a `Users`; las fechas son UTC.
- [x] El repositorio implementa la abstracción Domain y usa EF Core para escritura/estado, sin SQL en Controllers.
- [x] La migración representa solo el esquema de desafíos OTP y el snapshot actualizado; no se aplica a ninguna base de datos.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-00.5; `.github/copilot-instructions.md`.

### [EP00-HU005-T04] [Creación] Consultar usuarios activos y verificar BCrypt
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02; `HU-00.1/TASK-002`, `HU-00.1/TASK-003`  
**Criterios de aceptación cubiertos**: CA-2, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/UserAuthenticationRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Security/BcryptPasswordVerifier.cs`
- Modificar: `Mycroft.Server/Mycroft.Server.csproj`

**Descripción**: Implementar lectura del usuario por email mediante EF Core y verificación del hash BCrypt existente con coste 12 esperado. Añadir únicamente la dependencia BCrypt necesaria, si no existe ya en el grafo. No implementar altas, provisioning ni recuperación.

**Criterios de aceptación**:
- [x] La consulta solo autentica `IsDeleted = false` y obtiene `OrganizationId`, `Role` y `AccountType` del usuario persistido.
- [x] El verificador valida hashes BCrypt utilizables y no transforma ni reemplaza contraseñas almacenadas.
- [x] Repository implementa la abstracción Domain; no expone `DbContext` fuera de Infrastructure.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; spec HU-00.5.

### [EP00-HU005-T05] [Creación] Generar y proteger OTP con material criptográfico
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02  
**Criterios de aceptación cubiertos**: CA-3  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Security/SecureOtpCodeGenerator.cs`
- Crear: `Mycroft.Server/Infrastructure/Security/HmacOtpCodeProtector.cs`
- Crear: `Mycroft.Server/Infrastructure/Security/OtpSecurityOptions.cs`

**Descripción**: Generar códigos con generador criptográficamente seguro, conservando ceros iniciales y exactamente seis dígitos. Guardar solo un digest HMAC del código con clave aleatoria gestionada por configuración secreta; comparar en tiempo constante. La clave no se incorpora a archivos versionados y la aplicación falla cerrada si falta.

**Criterios de aceptación**:
- [x] El generador produce el espacio completo `000000`-`999999` con seis caracteres numéricos.
- [x] El almacenamiento contiene digest no reversible, no el código; su verificación no usa comparación de strings de tiempo variable.
- [x] La clave HMAC se obtiene de configuración segura y no aparece en `appsettings*.json` versionados ni código.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md`.

### [EP00-HU005-T08] [Creación] Enviar OTP por transporte configurable sin vendor
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02  
**Criterios de aceptación cubiertos**: CA-3, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Integrations/Email/SmtpEmailService.cs`
- Crear: `Mycroft.Server/Infrastructure/Integrations/Email/SmtpEmailOptions.cs`

**Descripción**: Implementar el puerto `IEmailService` mediante SMTP configurable, sin SDK ni vendor prescrito. Host, puerto, remitente y credenciales se obtienen de configuración del entorno/secret manager, nunca de secretos versionados. Esta entrega de OTP devuelve el resultado al flujo HTTP para que Application no emita éxito si falla; no se introduce worker/cola de notificaciones.

**Criterios de aceptación**:
- [x] El email se dirige a `Users.Email` y el transporte puede configurarse por entorno sin fijar proveedor comercial.
- [x] Los secretos de transporte no se guardan en código o configuración versionada.
- [x] Un fallo se propaga como resultado no-success; no se oculta ni se informa envío exitoso.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `.github/docs/functional-requirement/RF17_Email_Notification.md`.

### [EP00-HU005-T09] [Creación] Emitir access JWT con configuración de firma segura
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T02; cierre previo de las decisiones JWT por Clarifier  
**Criterios de aceptación cubiertos**: CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Security/JwtTokenService.cs`
- Crear: `Mycroft.Server/Infrastructure/Security/JwtOptions.cs`
- Modificar: `Mycroft.Server/Mycroft.Server.csproj`

**Descripción**: Implementar emisión después de verificación OTP con RS256 y clave RSA de 3072 bits. Issuer y audience son obligatorios y vienen de configuración por entorno. Usar `kid`, firmar con la clave activa y permitir claves públicas activas/anteriores para validar durante al menos el TTL más el margen de reloj. La clave privada procede de User Secrets local o Azure Container Apps secrets en despliegue, nunca de defaults ni `appsettings*.json` versionados. Fallar cerrado ante configuración ausente/inválida. Mantener TTL de una hora y solo access token. Los únicos claims funcionales son `UserId`, `OrganizationId`, `Role` y `AccountType`; los enums se serializan numéricamente (`byte`).

**Criterios de aceptación**:
- [x] La tarea no se inicia hasta que Clarifier determine y registre algoritmo permitido, issuer/audience, material/rotación de claves y origen seguro de configuración.
- [x] La emisión falla cerrada si la configuración requerida falta, es débil o no coincide con las decisiones aprobadas; no hay claves hardcodeadas ni secrets versionados.
- [x] El JWT se emite únicamente tras consumir correctamente un OTP, expira en una hora y no tiene refresh token.
- [x] Los cuatro claims funcionales tienen nombres exactos; `Role` y `AccountType` son valores numéricos de sus enums.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; decisiones registradas por Clarifier para FE-3.

### [EP00-HU005-T11] [Configuración] Registrar Infrastructure de forma explícita
**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T03, EP00-HU005-T04, EP00-HU005-T05, EP00-HU005-T08, EP00-HU005-T09  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**: Registrar manualmente repositorios, verificador BCrypt, generador/protector OTP, transporte de email y emisor JWT. Mantener implementaciones en Infrastructure y sin assembly scanning.

**Criterios de aceptación**:
- [x] Cada puerto de Application/Domain usado por esta HU resuelve a su implementación explícita.
- [x] DbContext existente se reutiliza; no se registra un segundo contexto ni se ejecutan migraciones al inicio.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5.

## Mycroft.Server/API

### [EP00-HU005-T12] [Configuración] Validar JWT entrantes y proteger el pipeline
**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T09, EP00-HU005-T11; decisiones JWT aprobadas por Clarifier  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Program.cs`

**Descripción**: Configurar explícitamente autenticación Bearer y autorización con validación de firma, emisor, audiencia y expiración según los valores acordados por Clarifier; rechazar tokens inválidos/expirados y evitar defaults permisivos. Registrar Application e Infrastructure explícitamente y ordenar `UseAuthentication()` antes de `UseAuthorization()`. No agregar migración automática al arranque.

**Criterios de aceptación**:
- [x] La API no autentica tokens sin firma válida, expirados o con issuer/audience distintos a la configuración aprobada.
- [x] La configuración incompleta o inválida impide arrancar/validar de forma segura; no existe fallback inseguro.
- [x] Las rutas protegidas exigen autenticación y la secuencia del middleware es correcta.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5; decisiones registradas por Clarifier para FE-3.

### [EP00-HU005-T13] [Creación] Exponer endpoints de login, verificación y reenvío
**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T10, EP00-HU005-T11, EP00-HU005-T12  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/IdentityController.cs`

**Descripción**: Exponer el inicio de sesión en la ruta documentada por RF01 (`api/v1/identity/login`), verificación OTP en `api/v1/identity/otp/verify` y reenvío en `api/v1/identity/otp/resend`. Usar solo servicios Application. Login y operaciones MFA son anónimas; no exponer repositorios/DbContext/SQL. Traducir credenciales y OTP inválidos/expirados a `401` genérico. No fijar status HTTP específico para fallos del proveedor de email; devolver no-success.

**Criterios de aceptación**:
- [x] El flujo HTTP tiene pasos independientes para credenciales, OTP y reenvío; nunca entrega token durante login inicial.
- [x] Respuestas de credenciales o OTP rechazados usan `401 Unauthorized` y «Usuario no autorizado» sin enumerar cuentas.
- [x] El fallo de entrega de email no produce respuesta success ni JWT; no se inventa status específico para ese fallo.
- [x] No existen endpoints de registro, provisioning, tenant personal ni recuperación de contraseña.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; RF01.

### [EP00-HU005-T15] [Creación] Adaptar principal JWT al contrato confiable
**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T12, EP00-HU005-T14  
**Criterios de aceptación cubiertos**: CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Services/Identity/HttpCurrentUser.cs`
- Modificar: `Mycroft.Server/Program.cs`

**Descripción**: Implementar `ICurrentUser` usando únicamente el principal autenticado que ya validó JwtBearer. Extraer y validar GUID de `UserId`/`OrganizationId` y valores byte de `Role`/`AccountType`; tratar claims ausentes o malformados como identidad no válida. Registrar la implementación manualmente. HU-00.3 consumirá este contrato en su propia implementación; esta tarea no modifica HU-00.3.

**Criterios de aceptación**:
- [x] Los cuatro valores derivan del principal JWT autenticado, nunca de request/body/query.
- [x] No se confía en `UserId` enviado por un cliente ni se permite sustituir el actor con payload.
- [x] La implementación web permanece fuera de Domain/Application; `ICurrentUser` se registra sin escaneo.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; spec HU-00.3.

## Frontend

### [EP00-HU005-T16] [Creación] Implementar el flujo cliente de credenciales y OTP
**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T13  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-5, CA-6, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/services/identityApi.ts`
- Crear: `mycroft.client/src/features/auth/types/auth.ts`
- Crear: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- Crear: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/App.css`
- Modificar: `mycroft.client/vite.config.ts` (proxy local de `/api` hacia ASP.NET Core)

**Descripción**: Construir un único flujo de login existente: formulario email/contraseña, entrada de OTP de seis dígitos, estado de envío/error y reenvío con cuenta regresiva de 60 segundos. Consumir el contrato de T13, mostrar el mensaje genérico de autorización y no añadir pantallas/acciones de registro, provisioning o recuperación. Mantener el access token solo en el estado de sesión en memoria; no persistirlo en almacenamiento web ni implementar refresh token.

**Criterios de aceptación**:
- [x] La UI solo ofrece credenciales, verificación OTP y reenvío; el control de 60 segundos en cliente complementa, pero no sustituye, el enforcement del servidor.
- [x] El token solo se recibe tras OTP válido y se conserva como único access token en memoria; no hay refresh token ni almacenamiento persistente de credenciales/token.
- [x] Credenciales/OTP rechazados muestran «Usuario no autorizado»; fallo de entrega muestra error no-success sin autenticación.
- [x] No se introduce `any` ni una nueva dependencia frontend; la UI contempla carga, error y éxito.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `.github/docs/functional-requirement/RF01_Identity_Access.md`.

## Descomposición vigente — tareas activas

### [EP00-HU005-T17] [Refactorización] Añadir autenticación directa en Application

**Capa**: Application<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: T04 y T09 históricos implementados<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-8, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Identity/IAuthenticationService.cs`
- Modificar: `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`
- Modificar: `tests/Unit/Application/Identity/AuthenticationServiceTests.cs`

**Descripción**:
Añadir una operación directa `AuthenticateAsync` que valida el request, busca una cuenta activa, verifica BCrypt y, solo ante credenciales válidas, invoca `IJwtTokenService.CreateAccessToken` con los datos persistidos del usuario. Mantener temporalmente el método OTP existente para que el cambio de API y la retirada de dependencias se completen en tareas siguientes sin dejar el proyecto en estado no compilable.

**Criterios de aceptación**:
- [ ] `AuthenticateAsync` devuelve `AuthenticationResponse` con un único access token de una hora y los cuatro claims funcionales; no emite refresh token.
- [ ] La firma/emisión del JWT se delega a `IJwtTokenService`; la validación de tokens entrantes permanece en el middleware Bearer, fuera de Application y del Controller.
- [ ] Credenciales incorrectas, usuario inexistente o eliminado se rechazan sin emisión y con resultado genérico.
- [ ] La nueva operación no depende de email, SMTP ni generación/verificación OTP.
- [ ] Las pruebas existentes de Application cubren emisión con credenciales válidas y rechazo genérico sin emisión.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `Mycroft.Server/Application/Ports/Identity/IJwtTokenService.cs`; `Mycroft.Server/Infrastructure/Security/JwtTokenService.cs`.

### [EP00-HU005-T18] [Refactorización] Exponer login directo en IdentityController

**Capa**: Mycroft.Server/API<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T17<br>
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-8, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Controllers/IdentityController.cs`
- Modificar: `tests/Unit/API/IdentityControllerTests.cs`

**Descripción**:
Hacer que `POST /api/v1/identity/login` invoque `AuthenticateAsync` y devuelva la respuesta emitida por Application. Retirar verify/resend. Mantener el Controller como adaptador HTTP: no firma/valida JWT, no accede a Infrastructure y no incorpora reglas de autorización. La autenticación Bearer entrante permanece en middleware.

**Criterios de aceptación**:
- [ ] Login válido responde con el access token ya emitido por Application; no existe una segunda llamada de verificación OTP.
- [ ] Verify/resend dejan de estar expuestos y las respuestas de credenciales inválidas siguen siendo `401` genérico.
- [ ] El Controller solo invoca servicios de Application y devuelve su respuesta; no firma/valida JWT ni decide autorización. La emisión queda en el servicio de tokens y la validación entrante en middleware.
- [ ] Las pruebas API cubren respuesta token válida, `401` genérico y ausencia de endpoints OTP.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5; `Mycroft.Server/Controllers/IdentityController.cs`; `Mycroft.Server/Program.cs`.

### [EP00-HU005-T19] [Refactorización] Retirar OTP y SMTP de Infrastructure

**Capa**: Infrastructure<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T18<br>
**Criterios de aceptación cubiertos**: CA-3, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Identity/AuthenticationChallengeConfiguration.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/AuthenticationChallengeRepository.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Identity/SqlServerAuthenticationChallengeLock.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Security/SecureOtpCodeGenerator.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Security/HmacOtpCodeProtector.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Security/OtpSecurityOptions.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Integrations/Email/SmtpEmailService.cs`
- Eliminar: `Mycroft.Server/Infrastructure/Integrations/Email/SmtpEmailOptions.cs`
- Crear, si la tabla existe en el modelo migrado: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_DropAuthenticationChallenges.cs` y su `.Designer.cs`
- Modificar o retirar las pruebas OTP: `tests/Unit/Infrastructure/Security/OtpSecurityTests.cs`

**Descripción**:
Eliminar registros, adaptadores, configuración y persistencia exclusivos de OTP/email. Conservar `JwtOptions`, `JwtTokenService`, `IJwtTokenService`, BCrypt y la validación JWT de solicitudes entrantes. Mantener la migración histórica `AddAuthenticationChallenges`; si el snapshot contiene la tabla, generar una migración EF Core posterior que la retire. La migración es un artefacto revisable: no ejecutar `dotnet ef database update` ni equivalente.

**Criterios de aceptación**:
- [ ] Infrastructure ya no registra ni requiere opciones, claves HMAC, SMTP, servicios OTP, repositorio o locks de desafíos.
- [ ] `JwtTokenService` y la configuración de validación JWT continúan registrados y operativos sin configuración OTP/SMTP.
- [ ] El DbContext y snapshot dejan de modelar desafíos; no se borra ni reescribe la migración histórica.
- [ ] Si se necesita retirar la tabla, la nueva migración solo modifica ese esquema y no se aplica a ninguna base de datos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5; `Mycroft.Server/Infrastructure/DependencyInjection.cs`; `Mycroft.Server/Infrastructure/Security/JwtTokenService.cs`; `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`.

### [EP00-HU005-T20] [Refactorización] Retirar los contratos y servicios OTP de Application

**Capa**: Application<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T18, EP00-HU005-T19<br>
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-8, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Identity/IAuthenticationService.cs`
- Modificar: `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`
- Eliminar: `Mycroft.Server/Application/Services/Identity/IOtpVerificationService.cs`
- Eliminar: `Mycroft.Server/Application/Services/Identity/OtpVerificationService.cs`
- Eliminar: `Mycroft.Server/Application/Contracts/Identity/VerifyOtpRequest.cs`
- Eliminar: `Mycroft.Server/Application/Contracts/Identity/ResendOtpRequest.cs`
- Eliminar: `Mycroft.Server/Application/Contracts/Identity/OtpChallengeResponse.cs`
- Eliminar: `Mycroft.Server/Application/Ports/Identity/IOtpCodeGenerator.cs`
- Eliminar: `Mycroft.Server/Application/Ports/Identity/IOtpCodeProtector.cs`
- Eliminar: `Mycroft.Server/Application/Ports/Identity/IEmailService.cs`
- Eliminar: `Mycroft.Server/Application/Validators/Identity/VerifyOtpRequestValidator.cs`
- Eliminar: `Mycroft.Server/Application/Validators/Identity/ResendOtpRequestValidator.cs`
- Modificar: `tests/Unit/Application/Identity/AuthenticationServiceTests.cs`
- Eliminar o reemplazar: `tests/Unit/Application/Identity/OtpVerificationServiceTests.cs`
- Modificar: `tests/Unit/Application/Identity/IdentityRequestValidatorTests.cs`

**Descripción**:
Una vez que API usa `AuthenticateAsync` y la infraestructura OTP se ha retirado, eliminar la ruta legacy de login OTP, verificación/reenvío, contratos, puertos, validadores, registros y pruebas correspondientes. Mantener `AuthenticateAsync` como operación de login, BCrypt, el servicio JWT y los validadores que sigan vigentes.

**Criterios de aceptación**:
- [ ] Application ya no contiene ni registra flujos, contratos, puertos o validadores OTP/email.
- [ ] Login directo conserva validación BCrypt y la emisión token en el servicio de Application mediante `IJwtTokenService`.
- [ ] No hay dependencias de SMTP ni OTP para iniciar la API.
- [ ] Las pruebas de Application cubren login válido y credenciales inválidas; no quedan pruebas del flujo OTP.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`; `Mycroft.Server/Application/DependencyInjection.cs`.

### [EP00-HU005-T21] [Refactorización] Eliminar el desafío OTP de Domain

**Capa**: Domain<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T19, EP00-HU005-T20<br>
**Criterios de aceptación cubiertos**: CA-3, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Eliminar: `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallenge.cs`
- Eliminar: `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallengeStatus.cs`
- Eliminar: `Mycroft.Server/Domain/Repositories/IAuthenticationChallengeRepository.cs`
- Eliminar o reemplazar por pruebas de la autenticación vigente: `tests/Unit/Domain/Identity/AuthenticationChallengeTests.cs`

**Descripción**:
Retirar el agregado, los estados y el repositorio de desafíos cuando Application e Infrastructure ya no tengan referencias. Mantener sin cambios `User`, `Organization`, roles, tipos de cuenta y el contrato confiable del actor.

**Criterios de aceptación**:
- [ ] Domain ya no contiene ni referencia desafíos, códigos o estados OTP.
- [ ] No se modifica la identidad persistida ni la relación User/Organization.
- [ ] Las pruebas de Domain no dependen de tipos OTP.
- [ ] `dotnet test Mycroft.slnx` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `Mycroft.Server/Domain/Entities/Identity/User.cs`; `Mycroft.Server/Domain/Repositories/IUserAuthenticationRepository.cs`.