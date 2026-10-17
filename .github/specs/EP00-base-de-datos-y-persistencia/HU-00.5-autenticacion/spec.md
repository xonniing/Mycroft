# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/docs/functional-requirement/RF01_Identity_Access.md`; `.github/docs/proyect/Introduccion_Mycroft.md`; `.github/docs/Index_Mycroft.md`; `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/context/database/DB_Module_Identity.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.1-identidad-acceso/spec.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.2-workspace/spec.md`; `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.3-core-tracking-colaboracion/spec.md`; decisiones del PO indicadas para HU-00.5 el 2026-10-12
- **Fecha**: 2026-10-12
- **Estado**: Validada por PO

---

## HU-00.5 — Autenticación y contrato confiable del usuario actual

### Descripción

> Como usuario de Mycroft con una cuenta existente y activa, quiero iniciar sesión con mis credenciales y un segundo factor por email para obtener una sesión autenticada que identifique de forma confiable mi usuario, organización, rol y tipo de cuenta.

### Precondiciones

- [x] Existen `Users` y `Organizations` según HU-00.1; el usuario pertenece a una organización mediante `Users.OrganizationId`.
- [x] El usuario debe existir y estar activo (`IsDeleted = false`) para autenticarse, conforme a RF01.
- [x] Las cuentas ya están provisionadas fuera de esta HU y tienen un `PasswordHash` BCrypt utilizable para verificación.
- [x] Para esta HU, el PO confirmó que el segundo factor del login es obligatorio y se entrega por email.
- [x] Para esta HU, el PO confirmó los claims `UserId`, `OrganizationId`, `Role` y `AccountType`.

### Flujo Principal

1. El usuario envía su email y contraseña para iniciar sesión; el flujo no ofrece registro ni recuperación de contraseña.
2. El sistema localiza una cuenta existente y activa y comprueba la contraseña contra el hash almacenado. Identity define el hash BCrypt con coste 12.
3. Tras validar las credenciales, el sistema genera un OTP numérico de 6 dígitos y lo envía a `Users.Email` mediante `IEmailService`, con proveedor configurable y sin fijar un vendor. El código vence a los 15 minutos y solo puede usarse una vez.
4. El usuario presenta el OTP. Se permiten como máximo 5 intentos fallidos acumulados durante el flujo, también entre reenvíos; cada reenvío solo está disponible tras 60 segundos e invalida el código anterior sin reiniciar el contador.
5. Tras validar el segundo factor, el sistema emite únicamente un access token JWT con TTL de una hora y los claims `UserId`, `OrganizationId`, `Role` y `AccountType`. `Role` y `AccountType` se serializan como los valores numéricos de sus enums `TINYINT`.
6. En solicitudes autenticadas posteriores, el sistema valida el JWT y proporciona un contrato confiable del usuario actual. Este contrato permite obtener, como mínimo, `UserId` y `OrganizationId`; `Role` y `AccountType` provienen de los claims del JWT.
7. HU-00.3 consume la identidad desde ese contrato autenticado. Ninguna operación usa un `UserId` recibido en el payload como identidad del actor.

### Flujos Alternativos

**FA-1: Segundo factor por email**
1. El login requiere completar el segundo factor por email para todo usuario que autentique en esta HU.
2. El OTP se envía a `Users.Email` mediante `IEmailService`; su proveedor es configurable y se seleccionará sin fijar vendor.
3. El OTP es numérico, de 6 dígitos, válido por 15 minutos y de uso único. Se permiten como máximo 5 intentos fallidos acumulados durante el flujo; reenviar después de 60 segundos invalida el código previo y conserva el contador.

**FA-2: Tenant de la cuenta existente**
1. Para cualquier cuenta activa ya provisionada, el tenant del usuario se obtiene de `Users.OrganizationId`.
2. El login no vuelve a resolver el tenant mediante `Organizations.DomainName`, ni crea automáticamente usuarios u organizaciones.

### Flujos de Error

**FE-1: Autenticación no autorizada**
1. Credenciales incorrectas, usuario no existente o eliminado, y OTP incorrecto o expirado reciben `401 Unauthorized`.
2. La respuesta usa un mensaje genérico («Usuario no autorizado») para no enumerar cuentas ni estados.

**FE-2: Límite de intentos o reutilización del OTP**
1. El código deja de ser aceptable tras su uso único o al agotarse el máximo acumulado de 5 intentos fallidos, incluso si hubo reenvíos.
2. El sistema no autentica ni emite un JWT si el código ya fue utilizado o se agotaron sus intentos.

**FE-3: JWT inválido o expirado**
1. El sistema no considera autenticada una solicitud cuyo JWT no sea válido o haya expirado.
2. Los parámetros técnicos de firma y validación se definirán durante Decomposer/Clarifier con configuración segura; esta HU no prescribe algoritmo, issuer, audience, claves, rotación ni manejo de secretos.

**FE-4: Fallo de entrega del OTP**
1. Si falla la entrega del OTP, el sistema devuelve un resultado de error no-success y no emite un JWT.
2. Esta HU no fija un código HTTP específico, un número de reintentos ni un proveedor para este fallo.

### Criterios de Aceptación

- [ ] CA-1: El alcance de HU-00.5 cubre login/autenticación de una cuenta existente y activa, emisión y validación de JWT y un contrato confiable del usuario actual. No incluye provisioning, registro de cuentas ni recuperación de contraseña.
- [ ] CA-2: La cuenta debe existir y tener `IsDeleted = false`; la contraseña se verifica contra un `PasswordHash` BCrypt utilizable, con coste 12 según el contexto de Identity. El provisioning externo debe dejar ese hash disponible; su mecanismo concreto queda fuera de HU-00.5.
- [ ] CA-3: El login exige un OTP numérico de 6 dígitos enviado a `Users.Email` mediante `IEmailService`, con proveedor configurable y sin vendor prescrito. Verificarlo acredita la posesión de esa dirección y no requiere enrollment adicional ni nuevas columnas/flujo de enrollment. El código vence a los 15 minutos y es de uso único; se permiten como máximo 5 intentos fallidos acumulados durante el flujo. El reenvío solo está disponible después de 60 segundos, invalida el código anterior y conserva el contador. No se emite un JWT antes de la verificación exitosa.
- [ ] CA-4: El JWT contiene exactamente los claims funcionales `UserId`, `OrganizationId`, `Role` y `AccountType`. `OrganizationId` procede de `Users.OrganizationId`; `Role` y `AccountType` se serializan como valores numéricos de los enums `TINYINT` correspondientes.
- [ ] CA-5: Se emite únicamente un access token con TTL de una hora; no se emite refresh token.
- [ ] CA-6: Las solicitudes protegidas se autentican mediante validación del JWT. El contrato confiable del usuario actual expone al menos `UserId` y `OrganizationId` derivados de identidad autenticada; `Role` y `AccountType` proceden de los claims del JWT.
- [ ] CA-7: HU-00.3 obtiene el actor desde el contrato confiable. Un `UserId` del payload nunca establece ni sustituye la identidad autenticada del actor.
- [ ] CA-8: Credenciales incorrectas, usuario no existente o eliminado, y OTP incorrecto o expirado reciben HTTP `401 Unauthorized` con mensaje genérico («Usuario no autorizado»), sin revelar la existencia o estado de la cuenta.
- [ ] CA-9: Esta HU no crea usuarios, organizaciones ni tenants personales, y no ofrece alta ni recuperación de contraseña. El tenant se toma de `Users.OrganizationId`, sin resolución por dominio durante login. El provisioning es externo y debe dejar `PasswordHash` BCrypt utilizable; su mecanismo concreto queda fuera de esta HU.
- [ ] CA-10: Un fallo al entregar el OTP produce un resultado de error no-success y nunca autentica al usuario ni emite un JWT. No se fija aquí un HTTP concreto, cantidad de reintentos o proveedor.

### Mockups / Referencias Visuales

> No se proporcionan mockups. RF01 especifica el mensaje genérico «Usuario no autorizado» para credenciales incorrectas o usuario no registrado.

### Dependencias

- Depende de: HU-00.1 para `Users`, `Organizations`, `PasswordHash`, `IsDeleted`, `Role`, `AccountType` y la relación de cada usuario con su `Organization`.
- Habilita a: HU-00.3, que requiere el principal autenticado y el contrato confiable del usuario actual. HU-00.3 nunca acepta `UserId` desde el payload.
- Bloqueada por: definición técnica en Decomposer/Clarifier de la firma y validación JWT con configuración segura, y del mecanismo técnico de emisión/validación del OTP y su estado. No quedan decisiones funcionales del PO pendientes.

### Notas del PO

> Decisiones explícitas del PO para HU-00.5:
>
> - Esta HU autentica solo cuentas activas ya provisionadas; provisioning/registro queda fuera. El provisioning externo debe dejar `PasswordHash` BCrypt utilizable y su mecanismo concreto no forma parte de esta HU.
> - El segundo factor es obligatorio y usa OTP numérico de 6 dígitos, válido 15 minutos y de uso único. El usuario aclaró el 2026-10-17 que el máximo de 5 intentos fallidos se acumula entre reenvíos; reenviar solo se permite tras 60 segundos, invalida el código anterior y no reinicia el contador.
> - El OTP se envía a `Users.Email` mediante `IEmailService` y un proveedor configurable, sin seleccionar vendor concreto, conforme a RF17. Verificarlo acredita la posesión de esa dirección; no requiere enrollment adicional ni nuevas columnas/flujo de enrollment. Un fallo de entrega debe producir un resultado no-success; no se prescriben HTTP específico ni cantidad de reintentos.
> - El JWT incluye `UserId`, `OrganizationId`, `Role` y `AccountType`.
> - `Role` y `AccountType` se serializan como valores numéricos de sus enums `TINYINT`. Se emite solo access token, con TTL de una hora y sin refresh token.
> - El contrato consumido por HU-00.3 debe entregar como mínimo `UserId` y `OrganizationId` desde identidad confiable. `Role` y `AccountType` proceden de los claims JWT conforme a RF01.
> - El tenant de la cuenta existente procede de `Users.OrganizationId`; el login no resuelve de nuevo el tenant por dominio. HU-00.3 depende de esta HU para disponer del actor autenticado y no acepta `UserId` de payload.
>
> La firma y validación JWT (issuer/audience, algoritmo, claves, rotación y manejo de secretos), junto con la validación técnica del OTP, corresponden a Decomposer/Clarifier y deben usar configuración segura. No son preguntas funcionales pendientes para el PO.
>
> Deben armonizarse RF01 y la introducción del proyecto tras aprobación formal: sus descripciones no expresan de forma coherente la obligatoriedad del 2FA, y RF01 presenta tres claims en un criterio de aceptación de registro pero cuatro en sus directrices técnicas. Para esta HU prevalecen las decisiones PO anteriores. No se modifican esos documentos como parte de esta tarea.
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
| 2 | HU-00.5 | Definir el mecanismo técnico para mantener y validar estado del OTP, uso único, máximo de intentos e invalidación al reenviar, respetando los parámetros aprobados. | ✅ Resuelta: estado terminal, lock transaccional y contador acumulado entre reenvíos aprobados el 2026-10-17. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|

No quedan preguntas funcionales pendientes para el PO. Los puntos técnicos abiertos están clasificados para Decomposer/Clarifier en Ambigüedades y Gaps Detectados.