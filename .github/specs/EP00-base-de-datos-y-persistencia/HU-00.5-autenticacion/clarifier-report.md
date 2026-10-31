# Informe de Coherencia — HU-00.5

## Revisión vigente — 2026-10-30

### Resumen ejecutivo
- Estado general: ✅ **Apta para iniciar T17**. La spec está aprobada por el PO el 2026-10-30.
- Bloqueantes funcionales, técnicos o de proceso para T17: **0**.
- El alcance nuevo aún no está implementado: las tareas activas T17-T21 están pendientes; el código conserva el flujo OTP anterior.
- No se ejecutaron builds ni tests.

### Alcance aprobado
- Login de una cuenta existente y activa mediante email + contraseña; BCrypt con coste 12.
- Solo access JWT de una hora con claims `UserId`, `OrganizationId`, `Role` y `AccountType`; Role/AccountType numéricos. Sin refresh token.
- La capa de autenticación emite el token. El Controller devuelve la respuesta emitida por el servicio/Application y no firma ni valida JWT ni contiene lógica de autorización. La autenticación Bearer entrante permanece en middleware.
- Sin OTP/MFA, email, SMTP ni proveedor de correo. Registro/provisioning y recuperación de contraseña quedan fuera.
- Tenant tomado de `Users.OrganizationId`; se conserva el contrato confiable del usuario actual para HU-00.3.

### Trazabilidad CA ↔ tareas activas
| Criterio | Cobertura activa o artefacto conservado |
|---|---|
| CA-1 | T17, T18, T20 |
| CA-2 | T17, T20; BCrypt de T04 histórico |
| CA-3 | T17-T21 |
| CA-4 | T17, T18; emisor JWT de T09 histórico |
| CA-5 | T17, T18; TTL del emisor existente de T09 |
| CA-6 | T12, T14 y T15 históricos, que se conservan |
| CA-7 | T14-T15 históricos; consumo del contrato en HU-00.3 |
| CA-8 | T17, T18, T20 |
| CA-9 | T17-T20 |
| CA-10 | T17-T21 |

### Tareas legacy y activas
- **T01-T16 (legacy):** referencia histórica; no ejecutar para el flujo OTP retirado. El código inspeccionado aún contiene los servicios, contratos, endpoints y adaptadores OTP/SMTP de esa implementación anterior; no acredita el alcance nuevo.
- **T17:** primera tarea arrancable. Depende de T04/T09 históricos, descritos como implementados; el verificador BCrypt y el emisor JWT existen en el código.
- **T18 → T17:** login directo, devuelve el token de Application y retira verify/resend.
- **T19 → T18:** retira OTP/SMTP de Infrastructure y el modelo de desafíos. Si corresponde, genera una migración de retirada como artefacto; no se aplica.
- **T20 → T18 + T19:** elimina contratos/servicios OTP de Application y actualiza pruebas/DI.
- **T21 → T19 + T20:** elimina los tipos de desafío Domain al quedar sin referencias.
- El grafo es acíclico y cubre las capas necesarias. No propone DbContext en Controllers ni inyección de implementaciones concretas.

### Código y contexto contrastados
`AuthenticationService` e `IdentityController` aún usan OTP y el contenedor registra opciones OTP/SMTP con `ValidateOnStart`; también existen el emisor JWT y la validación Bearer del host. Esto confirma trabajo pendiente de T17-T21, no una implementación parcial del contrato aprobado.

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se leyeron los contextos presentes, incluido `database/DB_Module_Identity.md`, instrucciones y documentación funcional relacionada.

### Bloqueantes, advertencias y preguntas
- **Bloqueantes para T17:** ninguno. Las dependencias entre T18-T21 son secuenciación normal.
- **Advertencia documental:** `DB_Module_Identity.md` describe `Users.Email` como índice único sin filtro, mientras la configuración/migración usan filtro `IsDeleted = 0`. No afecta al login aprobado; alinear el diccionario en su mantenimiento.
- **Preguntas al PO:** ninguna. Los parámetros de JWT son decisiones técnicas, no decisiones funcionales pendientes.

### Gate y siguiente paso
**Gate: apta para implementación.** Iniciar **EP00-HU005-T17** y continuar T18 → T19 → T20 → T21. T19 puede generar el artefacto de migración, pero esta HU y el workflow de producción no lo aplican.

---

## Archivo histórico anterior del alcance OTP (no vigente; no acredita T17-T21)

## Resumen Ejecutivo
- Estado histórico del alcance OTP previo: T01-T16 se revisaron antes del cambio PO del 2026-10-30. Esta observación no acredita el contrato vigente ni las tareas T17-T21.
- Bloqueantes arquitectónicos: 0.
- T06/T07: parciales únicamente por falta de ejercicio HTTP con API y SMTP reales; la implementación aplica los resultados esperados en código.
- T03: implementación y artefactos de persistencia presentes; no validada contra SQL Server.
- T13: implementada con las rutas acordadas por el usuario: `POST /api/v1/identity/login`, `POST /api/v1/identity/otp/verify` y `POST /api/v1/identity/otp/resend`. Credenciales/OTP rechazados reciben `401` genérico («Usuario no autorizado»). La decisión está cerrada, no es una pregunta pendiente.
- T15 y T16: code review sin hallazgos. T16 además pasa build/lint y smoke de navegador con API mock.
- No hay tests automatizados. No se usaron la aplicación ni un servidor SMTP reales; no se comprobó configuración/secrets locales ni se aplicaron migraciones.

## Alcance de la revisión

Se contrastaron `spec.md`, `tasks.md`, este informe, `.github/copilot-instructions.md`, los contextos disponibles (`architecture.md`, `coding-standards.md` y los módulos existentes bajo `context/database/`), código backend/frontend de identidad y RF01/RF17. No existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`.

La revisión de implementación es estática salvo los resultados de build/lint y smoke mock de T16 indicados aquí. No se arrancó la API ni se conectó a SQL Server o SMTP.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ CA-1 a CA-10 tienen trazabilidad con tareas. El alcance sigue limitado a cuentas existentes y activas; no incluye registro, provisioning ni recuperación.
- ✅ Los parámetros técnicos JWT y el estado OTP quedan concretados en tareas y código. No quedan preguntas funcionales del PO.
- ✅ T13 implementa las tres rutas acordadas. Login y MFA son anónimos, usan servicios de Application y no acceden directamente a repositorios, `DbContext` ni SQL.

### Arquitectura y backend
- ✅ T10 registra explícitamente `IAuthenticationService` y `IOtpVerificationService`, los tres validators de login/verificación/reenvío y `TimeProvider.System` en Application DI.
- ✅ T11 registra el lock de desafíos como scoped; repositorio y lock comparten el lifetime apropiado. Se reutiliza un único `MycroftDbContext` y no se aplican migraciones al iniciar.
- ✅ T12 configura JwtBearer con firma RSA-SHA256, issuer, audience, expiración y algoritmo permitido; habilita fallback authorization y ejecuta `UseAuthentication()` antes de `UseAuthorization()`.
- ✅ T15 registra `HttpCurrentUser` scoped y obtiene los cuatro claims del principal autenticado, validando GUID y enums numéricos. No toma la identidad del request.
- ✅ Los servicios Application consumen interfaces; las implementaciones de repositorio e integraciones permanecen en Infrastructure. Los Controllers solo invocan servicios Application.
- ✅ T13 aplica el mismo `401` genérico a credenciales y OTP rechazados, sin enumerar cuentas. No declara endpoints fuera del alcance.

### Frontend
- ✅ T16 incluye servicio API, hook y UI de credenciales/OTP/reenvío bajo `features/auth`, además del proxy local `/api`.
- ✅ El token se mantiene en estado en memoria, sin persistencia en almacenamiento web; el cliente muestra el mensaje genérico de `401`.
- ✅ El smoke de navegador con API mock confirma login → OTP → éxito, `401` genérico, token no persistido y viewport 390×844 sin overflow.
- ✅ `npm run build` y `npm run lint` pasan. No se añadió dependencia frontend ni uso de `any`.

## Estado por tarea

| Tarea | Estado | Evidencia / límite |
|---|---|---|
| T01–T02 | Implementadas | Modelo Domain y contratos Application presentes; sin tests automatizados. |
| T03 | Implementada; validación pendiente | Repositorio, lock, configuración y migración están en el código. No se validó contra SQL Server ni se aplicó la migración. |
| T04–T05 | Implementadas | Consulta de cuentas activas, BCrypt y generación/protección OTP presentes; sin prueba con entorno real. |
| T06–T07 | Parciales | Servicios, validadores, límites OTP y traducción HTTP están implementados. Falta probar el flujo contra API y SMTP reales; no es una brecha arquitectónica. |
| T08 | Implementada; integración no ejercitada | Adaptador SMTP configurable presente; no se usó servidor SMTP real. |
| T09 | Implementada; corrección de rotación revisada estáticamente | La validación ahora acepta claves públicas anteriores sin exportar material privado y rechaza claves anteriores que contengan material privado. `dotnet build` pasa; no se pudo ejecutar una prueba PEM en runtime en este entorno. |
| T10–T12 | Implementadas | DI explícita, registros scoped, validación Bearer y fallback authorization presentes. No se ejercitó el host real. |
| T13 | Implementada | Controller con login, verify y resend en las rutas acordadas, acceso anónimo y 401 genérico. |
| T14–T15 | Implementadas | Contrato `ICurrentUser`, adaptador HTTP y registro scoped presentes. Code review de T15 sin hallazgos; sin prueba runtime automatizada. |
| T16 | Implementada y validada en cliente mock | Build/lint y smoke de navegador indicados arriba; no acredita integración con API ni transporte real. Code review sin hallazgos. |

## Advertencias ⚠️

- ⚠️ No hay tests automatizados. El smoke mock de T16 verifica el comportamiento del cliente, no el contrato integrado con la API.
- ⚠️ Falta ejercicio end-to-end con API y SMTP reales para cerrar T06/T07; SMTP real tampoco se usó para T08.
- ⚠️ T03 no tiene validación contra SQL Server/CI. La migración sigue siendo un artefacto sin aplicar, de acuerdo con las reglas del repositorio.
- ⚠️ No se comprobó la configuración local de `Authentication:Jwt`, `Authentication:Otp`, `Authentication:Email`, `DefaultConnection` ni los secrets. El defecto de validación de `PreviousPublicKeys` encontrado en code review está corregido estáticamente y el build pasa; la aceptación/rechazo de claves anterior/privada no se ejercitó en runtime porque Windows PowerShell 5.1 no expone las APIs PEM usadas por .NET y `pwsh` no está instalado. Validar la rotación efectiva en un entorno configurado.
- ⚠️ Los advisories GHSA-846f-f764-76mx (High) y GHSA-2fmv-rv2c-59x7 (Moderate) de `System.Security.Cryptography.Pkcs` quedan remediados mediante el override directo a 9.0.21 en `Mycroft.Server.csproj`. El advisory independiente de `source-map-js` 1.2.1 sigue pendiente de remediación.
- ⚠️ Los contextos `database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md` no existen; se usaron los documentos locales disponibles.

## Bloqueantes ❌

- No se identifican bloqueantes arquitectónicos: no hay acceso de Controller a `DbContext`/SQL, dependencias de capas invertidas, inyección de implementaciones concretas ni omisión de registros DI para servicios/repositorios de la HU.
- La dependencia T16 → T13 está resuelta; las rutas de verificación y reenvío son una decisión acordada, no un gate abierto.
- Las verificaciones de SQL Server, SMTP, configuración y tests son pendientes de evidencia/integración, no defectos arquitectónicos. Los advisories son un gate de seguridad de rama, no un bloqueo de arquitectura de esta HU.

## Preguntas ❓

- Ninguna. Los paths de T13 ya fueron decididos: `/api/v1/identity/login`, `/api/v1/identity/otp/verify` y `/api/v1/identity/otp/resend`.

## Conclusión y estado completo de HU

Este cierre corresponde al diseño OTP anterior y queda supersedido por la revisión vigente de 2026-10-30. No afirma que la autenticación directa aprobada ni las tareas T17-T21 estén implementadas.