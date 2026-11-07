# HU-02.4 — Consulta y edición del nombre propio

## Resumen
- Total de tareas: 7
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 14
- Archivos a modificar: 4
- Estimación total: 7-14 horas
- Pendiente técnico: configurar y verificar que la lectura Dapper y las escrituras EF Core usan `ConnectionStrings:DefaultConnection`; no se presupone que la configuración ya exista.
- Contrato HTTP aprobado: `GET /api/v1/profile` devuelve `200 OwnProfileResponse`; `PATCH /api/v1/profile` recibe `{ fullName }` y devuelve `200 OwnProfileResponse`, `400` por validación o `401` sin sesión.
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar `DB_Module_Identity.md`, arquitectura/coding standards y código.
- Alcance: solo `FullName` editable (obligatorio, máximo 150); Email de lectura. No añadir teléfono ni fecha de nacimiento.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.4-T02, EP02-HU02.4-T04, EP02-HU02.4-T07 |
| CA-2, CA-3 | EP02-HU02.4-T01, EP02-HU02.4-T02, EP02-HU02.4-T06, EP02-HU02.4-T05 |
| CA-4 | EP02-HU02.4-T02, EP02-HU02.4-T03, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06, EP02-HU02.4-T07 |
| CA-5 | EP02-HU02.4-T02, EP02-HU02.4-T03, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06, EP02-HU02.4-T07 |
| CA-6 | EP02-HU02.4-T03, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06, EP02-HU02.4-T07 |
| CA-7 | EP02-HU02.4-T02, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06, EP02-HU02.4-T07 |
| CA-8 | EP02-HU02.4-T02, EP02-HU02.4-T03, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06 |
| CA-9 | EP02-HU02.4-T01, EP02-HU02.4-T02, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06 |
| CA-10 | EP02-HU02.4-T04, EP02-HU02.4-T05 |
| CA-11 | EP02-HU02.4-T02, EP02-HU02.4-T03, EP02-HU02.4-T04, EP02-HU02.4-T05, EP02-HU02.4-T06, EP02-HU02.4-T07 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP02-HU02.4-T01] [Refactorización] Permitir cambiar FullName con regla de dominio

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Identity/User.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IOwnProfileRepository.cs`

**Descripción**:
Añadir una operación de dominio para cambiar el nombre completo, conservando inmutables el Id, Email, OrganizationId, AccountType y demás campos fuera del alcance.

**Criterios de aceptación**:
- [ ] El nombre no puede ser nulo/vacío y no supera 150 caracteres.
- [ ] La operación no permite cambiar el perfil por asignación arbitraria del request.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `Mycroft.Server/Domain/Entities/Identity/User.cs`

## Application

### [EP02-HU02.4-T02] [Creación] Definir consulta y cambio del perfil propio

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-7, CA-8, CA-9, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Identity/OwnProfileResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/UpdateOwnProfileRequest.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IOwnProfileReadRepository.cs`

**Descripción**:
Definir DTOs planos de perfil propio con FullName/Email y request para actualizar solo FullName, además del puerto de lectura. La validación y servicio se implementan en T06.

**Criterios de aceptación**:
- [ ] El request no recibe UserId ni OrganizationId.
- [ ] El correo solo se devuelve y no se modifica.
- [ ] Contratos no exponen la entidad User directamente.
- [ ] El puerto de lectura pertenece a Application y no expone entidad User.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/docs/functional-requirement/RF12_User_Directory.md`

### [EP02-HU02.4-T06] [Creación] Implementar servicio de perfil y registrar Application DI

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T02  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/IOwnProfileService.cs`
- Crear: `Mycroft.Server/Application/Services/Identity/OwnProfileService.cs`
- Crear: `Mycroft.Server/Application/Validators/Identity/UpdateOwnProfileRequestValidator.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Orquestar lectura/escritura mediante puertos, resolver el usuario actual con `ICurrentUser` y registrar servicio/validator manualmente en Application DI.

**Criterios de aceptación**:
- [ ] El usuario no se recibe como identificador arbitrario del cliente.
- [ ] `IOwnProfileService` y el validator están registrados explícitamente, sin assembly scanning.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Application/DependencyInjection.cs`
- `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`

## Infrastructure

### [EP02-HU02.4-T03] [Creación] Persistir perfil propio con EF Core

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T01, EP02-HU02.4-T06  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/OwnProfileRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Actualizar únicamente FullName mediante EF Core. La consulta de perfil usa el repositorio Dapper independiente de T07; toda escritura se limita al UserId y OrganizationId derivados de la sesión, sin depender de un global query filter.

**Criterios de aceptación**:
- [ ] La escritura usa EF Core y ejecuta la regla de dominio.
- [ ] El repositorio valida explícitamente UserId y OrganizationId de sesión; el request no puede seleccionar otra persona ni organización.
- [ ] Infrastructure DI registra `IOwnProfileRepository` → `OwnProfileRepository` explícitamente.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `Mycroft.Server/Infrastructure/Repositories/Identity/UserAuthenticationRepository.cs`

### [EP02-HU02.4-T07] [Creación] Leer perfil propio con Dapper

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T02, EP02-HU02.3-T05  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-6, CA-7, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/OwnProfileReadRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el puerto de lectura mediante Dapper y proyectar directamente a `OwnProfileResponse`. Reutilizar la fábrica de HU-02.3-T05, que obtiene `ConnectionStrings:DefaultConnection`, la misma base SQL usada por EF Core; cada tecnología administra su conexión normalmente, sin compartir una instancia física `SqlConnection`, usar réplica ni definir otra cadena de lectura. No leer FullName/Email del JWT. El puerto/repo recibe y aplica explícitamente OrganizationId, sin global query filters.

**Criterios de aceptación**:
- [ ] Consulta parametrizada por el UserId y OrganizationId autenticados; no selecciona PasswordHash ni depende de global query filters.
- [ ] Proyección directa a DTO, sin mapper/entidad innecesarios.
- [ ] Infrastructure DI registra explícitamente `IOwnProfileReadRepository` → `OwnProfileReadRepository`.
- [ ] Se conserva el objetivo RNF02 de TTFB <300 ms para la lectura sobre la misma base SQL, bajo las condiciones generales de medición de RNF02.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

## Mycroft.Server

### [EP02-HU02.4-T04] [Creación] Exponer API de perfil propio

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T03, EP02-HU02.4-T06, EP02-HU02.4-T07  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/OwnProfileController.cs`

**Descripción**:
Crear `OwnProfileController` con `[ControllerName("Profile")]` y `[Route("api/v1/[controller]")]`, para que el token `[controller]` resuelva a `/api/v1/profile`. Exponer `GET /api/v1/profile` con `200 OK` y `OwnProfileResponse` (`FullName`, `Email`), y `PATCH /api/v1/profile` que recibe únicamente `{ "fullName": "..." }` y devuelve `200 OK` con el `OwnProfileResponse` actualizado. El PATCH devuelve `400 Bad Request` por nombre vacío o de más de 150 caracteres; ambos endpoints devuelven `401 Unauthorized` sin sesión. Derivar el usuario y `OrganizationId` de la sesión, no aceptar `userId` en ruta ni body, delegar al servicio de Application y declarar las respuestas OpenAPI de cada acción.

**Criterios de aceptación**:
- [ ] `[ControllerName("Profile")]` junto con `[Route("api/v1/[controller]")]` resuelve la ruta base a `/api/v1/profile`.
- [ ] `GET /api/v1/profile` requiere sesión y devuelve `200 OK` con `OwnProfileResponse` que contiene `FullName` y `Email`.
- [ ] `PATCH /api/v1/profile` requiere sesión, recibe solo `{ "fullName": "..." }` y devuelve `200 OK` con el `OwnProfileResponse` actualizado; nombre vacío o de más de 150 caracteres devuelve `400 Bad Request`.
- [ ] Ambos endpoints devuelven `401 Unauthorized` sin sesión; `userId` no se acepta en ruta ni body y el usuario/`OrganizationId` se derivan de la sesión.
- [ ] OpenAPI declara `200` con `OwnProfileResponse`, `400` por validación para PATCH y `401` para ambos endpoints.
- [ ] La API responde sin exponer hashes/credenciales.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.4-perfil-propio/spec.md`
- `Mycroft.Server/Controllers/IdentityController.cs`

### [EP02-HU02.4-T05] [Creación] Crear página editable de perfil

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01, EP02-HU02.1-T03, EP02-HU02.4-T04  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/profile/types/profileDto.ts`
- Crear: `mycroft.client/src/features/profile/services/profileApi.ts`
- Crear: `mycroft.client/src/features/profile/components/ProfilePage.tsx`
- Crear: `mycroft.client/src/features/profile/components/ProfilePage.css`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Implementar `profileApi` con `GET /api/v1/profile` y `PATCH /api/v1/profile`; el PATCH envía únicamente `{ "fullName": "..." }`. Implementar el formulario para `/profile`, confirmación, carga y errores recuperables. Mostrar Email solo de lectura y permitir actualizar FullName entre 1 y 150 caracteres. Manejar los resultados definidos: `200` para lectura/actualización, `400` como error de validación del nombre en PATCH y `401` como falta de sesión, sin definir otros estados HTTP.

**Criterios de aceptación**:
- [ ] `profileApi` implementa GET y PATCH autenticados en `/api/v1/profile`; el PATCH envía solo `{ "fullName": "..." }` y ninguno de los requests incluye `userId` u `OrganizationId`.
- [ ] GET `200` y PATCH `200` procesan `OwnProfileResponse` con `FullName` y `Email`; Email es de solo lectura.
- [ ] PATCH `400` se muestra como error de validación del nombre y `401` como falta de sesión; no se asigna manejo contractual a otros estados HTTP.
- [ ] FullName es editable entre 1 y 150 caracteres y los fallos recuperables permiten reintentar.
- [ ] La sesión no persiste el token en almacenamiento web.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.4-perfil-propio/spec.md`
- `mycroft.client/src/App.tsx`
