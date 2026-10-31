# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/docs/functional-requirement/RF01_Identity_Access.md`; `.github/docs/proyect/Introduccion_Mycroft.md`; `.github/docs/Index_Mycroft.md`; `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.1-identidad-acceso/spec.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`; decisiones del PO del 2026-10-12, 2026-10-24 y 2026-10-30
- **Fecha**: 2026-10-30
- **Estado**: Aprobada para implementación por el PO (2026-10-30)

---

## HU-00.5 — Autenticación sin dependencia de correo y contrato confiable del usuario actual

### Descripción

> Como usuario de Mycroft con una cuenta existente y activa, quiero iniciar sesión con mi email y contraseña para obtener una sesión autenticada que identifique de forma confiable mi usuario, organización, rol y tipo de cuenta.

### Precondiciones

- [x] Existen `Users` y `Organizations` según HU-00.1; el usuario pertenece a una organización mediante `Users.OrganizationId`.
- [x] El usuario debe existir y estar activo (`IsDeleted = false`) para autenticarse, conforme a RF01.
- [x] Las cuentas se crean mediante el registro de HU-01.2 y tienen un `PasswordHash` BCrypt utilizable.
- [x] Para esta HU, el PO confirmó los claims `UserId`, `OrganizationId`, `Role` y `AccountType`.

### Flujo Principal

1. El usuario envía su email y contraseña para iniciar sesión; el flujo no ofrece registro ni recuperación de contraseña.
2. El sistema localiza una cuenta existente y activa y comprueba la contraseña contra el hash almacenado. Identity define el hash BCrypt con coste 12.
3. Si las credenciales son válidas, la capa de autenticación emite un access token JWT con TTL de una hora y los claims `UserId`, `OrganizationId`, `Role` y `AccountType`; la API devuelve el token al cliente. `Role` y `AccountType` se serializan como los valores numéricos de sus enums `TINYINT`. El Controller no firma ni valida el token ni aplica autorización.
4. En solicitudes autenticadas posteriores, el sistema valida el JWT y proporciona un contrato confiable del usuario actual. Este contrato permite obtener, como mínimo, `UserId` y `OrganizationId`; `Role` y `AccountType` provienen de los claims del JWT.
5. HU-00.3 consume la identidad desde ese contrato autenticado. Ninguna operación usa un `UserId` recibido en el payload como identidad del actor.

### Flujos Alternativos

**FA-1: Tenant de la cuenta existente**
1. Para cualquier cuenta activa ya provisionada, el tenant del usuario se obtiene de `Users.OrganizationId`.
2. El login no vuelve a resolver el tenant mediante `Organizations.DomainName`, ni crea automáticamente usuarios u organizaciones.

### Flujos de Error

**FE-1: Autenticación no autorizada**
1. Credenciales incorrectas, usuario no existente o eliminado reciben `401 Unauthorized`.
2. La respuesta usa un mensaje genérico («Usuario no autorizado») para no enumerar cuentas ni estados.

**FE-2: JWT inválido o expirado**
1. El sistema no considera autenticada una solicitud cuyo JWT no sea válido o haya expirado.
2. Los parámetros técnicos de firma y validación se definirán durante Decomposer/Clarifier con configuración segura; esta HU no prescribe algoritmo, issuer, audience, claves, rotación ni manejo de secretos.

### Criterios de Aceptación

- [ ] CA-1: El alcance de HU-00.5 cubre login/autenticación de una cuenta existente y activa, emisión y validación de JWT y un contrato confiable del usuario actual. No incluye provisioning, registro de cuentas ni recuperación de contraseña.
- [ ] CA-2: La cuenta debe existir y tener `IsDeleted = false`; la contraseña se verifica contra un `PasswordHash` BCrypt utilizable, con coste 12 según el contexto de Identity. El provisioning externo debe dejar ese hash disponible; su mecanismo concreto queda fuera de HU-00.5.
- [ ] CA-3: El login valida email y contraseña y, si son válidos, la capa de autenticación emite el access token que devuelve la API. El Controller no firma ni valida JWT ni contiene reglas de autorización. No se genera ni envía OTP, no se verifica la posesión del email y no se depende de `IEmailService`, SMTP ni otro proveedor de correo.
- [ ] CA-4: El JWT contiene exactamente los claims funcionales `UserId`, `OrganizationId`, `Role` y `AccountType`. `OrganizationId` procede de `Users.OrganizationId`; `Role` y `AccountType` se serializan como valores numéricos de los enums `TINYINT` correspondientes.
- [ ] CA-5: Se emite únicamente un access token con TTL de una hora; no se emite refresh token.
- [ ] CA-6: Las solicitudes protegidas se autentican mediante validación del JWT. El contrato confiable del usuario actual expone al menos `UserId` y `OrganizationId` derivados de identidad autenticada; `Role` y `AccountType` proceden de los claims del JWT.
- [ ] CA-7: HU-00.3 obtiene el actor desde el contrato confiable. Un `UserId` del payload nunca establece ni sustituye la identidad autenticada del actor.
- [ ] CA-8: Credenciales incorrectas, usuario no existente o eliminado reciben HTTP `401 Unauthorized` con mensaje genérico («Usuario no autorizado»), sin revelar la existencia o estado de la cuenta.
- [ ] CA-9: Esta HU no crea usuarios, organizaciones ni tenants personales, y no ofrece alta ni recuperación de contraseña. El tenant se toma de `Users.OrganizationId`, sin resolución por dominio durante login. El provisioning es externo y debe dejar `PasswordHash` BCrypt utilizable; su mecanismo concreto queda fuera de esta HU.
- [ ] CA-10: El inicio de sesión no realiza llamadas a proveedores de correo ni falla por falta de configuración SMTP.

### Mockups / Referencias Visuales

> No se proporcionan mockups. RF01 especifica el mensaje genérico «Usuario no autorizado» para credenciales incorrectas o usuario no registrado.

### Dependencias

- Depende de: HU-00.1 para `Users`, `Organizations`, `PasswordHash`, `IsDeleted`, `Role`, `AccountType` y la relación de cada usuario con su `Organization`; HU-01.2 para el registro de cuentas personales.
- Habilita a: HU-00.3, que requiere el principal autenticado y el contrato confiable del usuario actual. HU-00.3 nunca acepta `UserId` desde el payload.
- Bloqueada por: definición técnica en Decomposer/Clarifier de la firma y validación JWT con configuración segura. No quedan decisiones funcionales del PO pendientes.

### Notas del PO

> Decisiones del PO para HU-00.5, confirmadas el 2026-10-24:
>
> - Esta HU autentica solo cuentas activas ya provisionadas; provisioning/registro queda fuera. El provisioning externo debe dejar `PasswordHash` BCrypt utilizable y su mecanismo concreto no forma parte de esta HU.
> - El PO retiró el segundo factor por email y todo envío/verificación por correo: Mycroft no requiere dominio propio, SMTP ni proveedor de correo para autenticación.
> - El email solo se valida sintácticamente. No se considera prueba de titularidad; las cuentas creadas por HU-01.2 son workspaces personales aislados y no se resuelven organizaciones por dominio.
> - El JWT incluye `UserId`, `OrganizationId`, `Role` y `AccountType`.
> - `Role` y `AccountType` se serializan como valores numéricos de sus enums `TINYINT`. Se emite solo access token, con TTL de una hora y sin refresh token.
> - El contrato consumido por HU-00.3 debe entregar como mínimo `UserId` y `OrganizationId` desde identidad confiable. `Role` y `AccountType` proceden de los claims JWT conforme a RF01.
> - El tenant de la cuenta existente procede de `Users.OrganizationId`; el login no resuelve de nuevo el tenant por dominio. HU-00.3 depende de esta HU para disponer del actor autenticado y no acepta `UserId` de payload.
>
> La firma y validación JWT (issuer/audience, algoritmo, claves, rotación y manejo de secretos) corresponden a Decomposer/Clarifier y deben usar configuración segura. No son preguntas funcionales pendientes para el PO.
>
> Aprobación explícita del PO para implementación y confirmación del 2026-10-30: el Controller no firma ni valida JWT y no contiene reglas de autorización. La capa de autenticación emite y valida el JWT según los criterios de aceptación; la API devuelve el token al cliente.
>
> El registro que crea las cuentas activas pertenece a HU-01.2; esta HU solo autentica esas cuentas existentes. La recuperación de contraseña permanece fuera del MVP. RF17 conserva su alcance como capacidad de correo futura diferida y no introduce correo, OTP ni dependencia SMTP en esta HU.
>
> `.github/specs/_index.md` no existe. Se usa `.github/docs/Index_Mycroft.md` como índice funcional y se conserva la estructura de HU-00.1, HU-00.2 y HU-00.3; no se crea ni modifica ningún índice.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-00.5 | Parámetros técnicos de firma/validación JWT (issuer/audience, algoritmo, claves, rotación y secretos) por definir con configuración segura. | 🛠️ Pendiente de Decomposer/Clarifier; no requiere decisión funcional del PO |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-00.5 | Definir técnicamente firma/validación JWT y gestión segura de configuración (issuer/audience, algoritmo, claves, rotación y secretos). | 🛠️ Para Decomposer/Clarifier |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|

No quedan preguntas funcionales pendientes para el PO. Los puntos técnicos abiertos están clasificados para Decomposer/Clarifier en Ambigüedades y Gaps Detectados.