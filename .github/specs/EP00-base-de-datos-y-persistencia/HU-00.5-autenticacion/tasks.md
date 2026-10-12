# HU-00.5 — Autenticación y contrato confiable del usuario actual

## Resumen
- Total de tareas: 16.
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server/API y Frontend; las capas backend se mantienen como carpetas del proyecto `Mycroft.Server` existente.
- Archivos previstos: 42 nuevos y 6 existentes modificados, contando rutas únicas; la migración EF Core se genera como artefacto, no se aplica.
- Estimación total: 16-32 horas (2-4 días laborables).
- Alcance: autenticación de usuarios provisionados, segundo factor por email, access token y contrato confiable del actor. Sin registro, provisioning ni recuperación de contraseña.
- Estado de la spec fuente: Validada por PO el 2026-10-12.
- Nota de implementación: no empezar las tareas JWT hasta que Clarifier cierre y registre los valores técnicos de firma/validación indicados en T09. Los requisitos de seguridad y la estrategia de estado OTP sí quedan especificados en este backlog.

## Advertencias de contexto
- No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; sí existe y se leyó `.github/context/database/DB_Module_Identity.md`. Se aplican los contextos disponibles y las convenciones observadas en el código.
- No existe proyecto ni script de pruebas automatizadas en el repositorio. Conforme a la guía Decomposer, no se agrega una tarea de pruebas; las tareas incluyen build/lint donde corresponde.
- No se encontró implementación reutilizable de autenticación, JWT, OTP, `IEmailService` o cliente de autenticación. Sí existen `User`, `UserRole`, `AccountType`, `MycroftDbContext` y `UserConfiguration`.

## Trazabilidad de criterios de aceptación

| Criterio | Tareas |
|---|---|
| CA-1 | EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T13, EP00-HU005-T16 |
| CA-2 | EP00-HU005-T04, EP00-HU005-T06 |
| CA-3 | EP00-HU005-T01, EP00-HU005-T03, EP00-HU005-T05, EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T08, EP00-HU005-T13, EP00-HU005-T16 |
| CA-4 | EP00-HU005-T09, EP00-HU005-T13 |
| CA-5 | EP00-HU005-T09, EP00-HU005-T13, EP00-HU005-T16 |
| CA-6 | EP00-HU005-T12, EP00-HU005-T14, EP00-HU005-T15, EP00-HU005-T16 |
| CA-7 | EP00-HU005-T14, EP00-HU005-T15 |
| CA-8 | EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T13, EP00-HU005-T16 |
| CA-9 | EP00-HU005-T04, EP00-HU005-T06, EP00-HU005-T13, EP00-HU005-T16 |
| CA-10 | EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T08, EP00-HU005-T13 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)

## Domain

### [EP00-HU005-T01] [Creación] Modelar el ciclo de vida del desafío OTP
**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-3, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Domain/Entities/Identity/AuthenticationChallenge.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IAuthenticationChallengeRepository.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IUserAuthenticationRepository.cs`

**Descripción**: Modelar un desafío de autenticación independiente de EF Core y ASP.NET Core. El estado contiene referencia, usuario, digest del OTP, instantes UTC de emisión/caducidad, contador de fallos y marcas de consumo e invalidación. Centralizar las transiciones que impiden aceptar desafíos expirados, consumidos, invalidados o con cinco fallos. No añadir campos a `User` ni reglas de enrollment.

**Criterios de aceptación**:
- [ ] El Domain admite como máximo cinco intentos fallidos por desafío y no permite verificarlo después del quinto.
- [ ] Un desafío consumido o invalidado no puede volver a consumirse; las transiciones no dependen de fecha local ni infraestructura.
- [ ] Los repositorios son abstracciones y Domain no referencia Application, Infrastructure, EF Core ni ASP.NET Core.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] Los contratos permiten iniciar login, verificar OTP y reenviar OTP sin incluir registro, provisioning o recuperación.
- [ ] La respuesta previa al OTP no contiene JWT; la respuesta autenticada contempla solo access token.
- [ ] `IEmailService` abstrae la entrega sin fijar un vendor ni exponer credenciales de transporte.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] Usuario inexistente, eliminado o contraseña incorrecta no se distinguen en el resultado externo y se traducen a `401 Unauthorized` con «Usuario no autorizado».
- [ ] Se usa el hash BCrypt existente; no se crea ni modifica usuario, organización, tenant o contraseña.
- [ ] La emisión usa OTP numérico de seis dígitos con expiración de 15 minutos y no emite token antes del segundo factor.
- [ ] El tenant procede de `User.OrganizationId`; no se consulta `Organizations.DomainName`.
- [ ] Ante fallo de email no se comunica éxito ni se emite JWT; el desafío fallido queda invalidado.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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

**Descripción**: Verificar el digest con comparación de tiempo constante y consumir el desafío atómicamente en el repositorio. Cada error incrementa el contador; al quinto, se bloquea el desafío. Expiración, uso previo, invalidación, OTP incorrecto o agotamiento no autentican y se exponen con la respuesta genérica aprobada. El servidor, no el cliente, impone 60 segundos entre emisión y reenvío. Cada reenvío invalida primero el desafío anterior y crea otro; si falla la entrega, invalida el nuevo.

**Criterios de aceptación**:
- [ ] La verificación admite un único consumo exitoso y no emite JWT en fallo, expiración, reutilización o cinco intentos agotados.
- [ ] El contador es por código; no puede reiniciarse reenviando ni verificarse concurrentemente dos veces con éxito.
- [ ] El reenvío se rechaza antes de 60 segundos según reloj UTC del servidor y reemplaza/invalida el desafío anterior.
- [ ] El error de OTP incorrecto o expirado se traduce a `401 Unauthorized` con «Usuario no autorizado».
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] Todos los servicios y validadores creados para HU-00.5 quedan registrados explícitamente.
- [ ] No se introducen dependencias de Infrastructure ni escaneo de assemblies.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] El contrato requiere identidad autenticada y expone como mínimo `UserId` y `OrganizationId`.
- [ ] `Role` y `AccountType` conservan sus valores numéricos y proceden de los claims verificados.
- [ ] Application no referencia `HttpContext`, `ClaimsPrincipal`, ASP.NET Core ni entidades persistentes.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/AuthenticationChallengeRepository.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddAuthenticationChallenges.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_AddAuthenticationChallenges.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/MycroftDbContext.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**: Usar SQL Server y EF Core para mantener el estado compartido entre instancias. Crear tabla propia de desafíos con digest, usuario, emisión/caducidad UTC, fallos y marcas de consumo/invalidez; nunca almacenar el OTP en claro ni añadir columnas a `Users`. Asegurar por transacción/control de concurrencia que consume, suma intento e invalida de forma atómica. Generar y revisar la migración, sin aplicarla ni ejecutar `database update`.

**Criterios de aceptación**:
- [ ] Una sola emisión vigente por usuario; reenviar invalida el estado previo y los cambios de intento/consumo resisten concurrencia.
- [ ] La tabla no almacena OTP en claro ni añade campos a `Users`; las fechas son UTC.
- [ ] El repositorio implementa la abstracción Domain y usa EF Core para escritura/estado, sin SQL en Controllers.
- [ ] La migración representa solo el esquema de desafíos OTP y el snapshot actualizado; no se aplica a ninguna base de datos.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] La consulta solo autentica `IsDeleted = false` y obtiene `OrganizationId`, `Role` y `AccountType` del usuario persistido.
- [ ] El verificador valida hashes BCrypt utilizables y no transforma ni reemplaza contraseñas almacenadas.
- [ ] Repository implementa la abstracción Domain; no expone `DbContext` fuera de Infrastructure.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] El generador produce el espacio completo `000000`-`999999` con seis caracteres numéricos.
- [ ] El almacenamiento contiene digest no reversible, no el código; su verificación no usa comparación de strings de tiempo variable.
- [ ] La clave HMAC se obtiene de configuración segura y no aparece en `appsettings*.json` versionados ni código.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] El email se dirige a `Users.Email` y el transporte puede configurarse por entorno sin fijar proveedor comercial.
- [ ] Los secretos de transporte no se guardan en código o configuración versionada.
- [ ] Un fallo se propaga como resultado no-success; no se oculta ni se informa envío exitoso.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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

**Descripción**: Implementar emisión después de verificación OTP usando los valores aprobados por Clarifier para algoritmo, issuer, audience, claves, rotación y fuente de secretos. Configurar fail-fast ante valores ausentes/inválidos; claves privadas solo desde secret manager del entorno (User Secrets en desarrollo local), nunca defaults de desarrollo ni secretos en appsettings versionados. Mantener TTL de una hora y solo access token. Los únicos claims funcionales son `UserId`, `OrganizationId`, `Role` y `AccountType`; los dos enums se serializan numéricamente (`byte`).

**Criterios de aceptación**:
- [ ] La tarea no se inicia hasta que Clarifier determine y registre algoritmo permitido, issuer/audience, material/rotación de claves y origen seguro de configuración.
- [ ] La emisión falla cerrada si la configuración requerida falta, es débil o no coincide con las decisiones aprobadas; no hay claves hardcodeadas ni secrets versionados.
- [ ] El JWT se emite únicamente tras consumir correctamente un OTP, expira en una hora y no tiene refresh token.
- [ ] Los cuatro claims funcionales tienen nombres exactos; `Role` y `AccountType` son valores numéricos de sus enums.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] Cada puerto de Application/Domain usado por esta HU resuelve a su implementación explícita.
- [ ] DbContext existente se reutiliza; no se registra un segundo contexto ni se ejecutan migraciones al inicio.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] La API no autentica tokens sin firma válida, expirados o con issuer/audience distintos a la configuración aprobada.
- [ ] La configuración incompleta o inválida impide arrancar/validar de forma segura; no existe fallback inseguro.
- [ ] Las rutas protegidas exigen autenticación y la secuencia del middleware es correcta.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-00.5; decisiones registradas por Clarifier para FE-3.

### [EP00-HU005-T13] [Creación] Exponer endpoints de login, verificación y reenvío
**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP00-HU005-T06, EP00-HU005-T07, EP00-HU005-T10, EP00-HU005-T11, EP00-HU005-T12  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-5, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/IdentityController.cs`

**Descripción**: Exponer el inicio de sesión en la ruta documentada por RF01 (`api/v1/identity/login`) y operaciones para verificar/re-enviar OTP con rutas versionadas de Identity. Usar solo servicios Application. Login y operaciones MFA son anónimas; no exponer repositorios/DbContext/SQL. Traducir credenciales y OTP inválidos/expirados a `401` genérico. No fijar status HTTP específico para fallos del proveedor de email; devolver no-success.

**Criterios de aceptación**:
- [ ] El flujo HTTP tiene pasos independientes para credenciales, OTP y reenvío; nunca entrega token durante login inicial.
- [ ] Respuestas de credenciales o OTP rechazados usan `401 Unauthorized` y «Usuario no autorizado» sin enumerar cuentas.
- [ ] El fallo de entrega de email no produce respuesta success ni JWT; no se inventa status específico para ese fallo.
- [ ] No existen endpoints de registro, provisioning, tenant personal ni recuperación de contraseña.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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
- [ ] Los cuatro valores derivan del principal JWT autenticado, nunca de request/body/query.
- [ ] No se confía en `UserId` enviado por un cliente ni se permite sustituir el actor con payload.
- [ ] La implementación web permanece fuera de Domain/Application; `ICurrentUser` se registra sin escaneo.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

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

**Descripción**: Construir un único flujo de login existente: formulario email/contraseña, entrada de OTP de seis dígitos, estado de envío/error y reenvío con cuenta regresiva de 60 segundos. Consumir el contrato de T13, mostrar el mensaje genérico de autorización y no añadir pantallas/acciones de registro, provisioning o recuperación. Mantener el access token solo en el estado de sesión en memoria; no persistirlo en almacenamiento web ni implementar refresh token.

**Criterios de aceptación**:
- [ ] La UI solo ofrece credenciales, verificación OTP y reenvío; el control de 60 segundos en cliente complementa, pero no sustituye, el enforcement del servidor.
- [ ] El token solo se recibe tras OTP válido y se conserva como único access token en memoria; no hay refresh token ni almacenamiento persistente de credenciales/token.
- [ ] Credenciales/OTP rechazados muestran «Usuario no autorizado»; fallo de entrega muestra error no-success sin autenticación.
- [ ] No se introduce `any` ni una nueva dependencia frontend; la UI contempla carga, error y éxito.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-00.5; `.github/docs/functional-requirement/RF01_Identity_Access.md`.