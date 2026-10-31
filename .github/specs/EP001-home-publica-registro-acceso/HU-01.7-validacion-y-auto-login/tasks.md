# Tareas — HU-01.7 Validación y auto-login tras el registro

## Estado y alcance del backlog

- **Estado de origen**: derivado de una spec aprobada integralmente por el PO el 2026-10-31; las tareas quedan autorizadas para ejecución.
- **Total de tareas**: 5; cuatro de Frontend y una de Documentación.
- **Capas afectadas**: Frontend y Documentación. No se planifican cambios de Domain, Application, Infrastructure ni Mycroft.Server/API: el backend actual ya ofrece el contrato y comportamiento requeridos.
- **Archivos que este backlog propone crear**: ninguno durante la implementación; `tasks.md` es el único archivo creado en esta ejecución.
- **Archivos que se modificarían al ejecutar las tareas**: 10 rutas únicas entre código, pruebas y documentación.
- **Estimación total**: 5-10 horas (0.625-1.25 días laborables de 8 horas).
- **Límite funcional**: no añadir confirmación de contraseña al DTO/API; no añadir persistencia de token, OTP/MFA, verificación o envío de email, SMTP, autenticación social, recuperación de contraseña ni consulta de disponibilidad del email.

## Evidencia del comportamiento backend existente

No se crean tareas backend redundantes. El contrato de registro ya contiene únicamente nombre, email y contraseña; el validador aplica nombre máximo de 88, email sintáctico/máximo de 150 y política de contraseña; el servicio crea el usuario activo y su workspace personal Admin aislado con hash BCrypt; el repositorio rechaza email activo y guarda usuario/workspace juntos; el controller devuelve `204 No Content` también para el rechazo genérico. El login existente devuelve JWT solo después de validar una cuenta activa y el controller comunica `401` con `Usuario no autorizado` sin emitir token en caso de fallo.

Evidencia inspeccionada: `Mycroft.Server/Application/Contracts/Identity/RegisterRequest.cs`, `Mycroft.Server/Application/Validators/Identity/RegisterRequestValidator.cs`, `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`, `Mycroft.Server/Infrastructure/Repositories/Identity/UserRegistrationRepository.cs`, `Mycroft.Server/Controllers/RegistrationController.cs`, `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`, `Mycroft.Server/Controllers/IdentityController.cs` y `Mycroft.Server/Infrastructure/Security/BcryptPasswordHasher.cs`. Las pruebas xUnit pertinentes ya existen en `tests/Unit/API/RegistrationControllerTests.cs`, `tests/Unit/Application/Identity/RegistrationServiceTests.cs` y `tests/Unit/Application/Identity/IdentityRequestValidatorTests.cs`.

## Trazabilidad de criterios

| Criterio | Tareas / cobertura |
|---|---|
| CA-1 | EP001-HU-01.7-T01; validación backend existente en `RegisterRequestValidator.cs`. |
| CA-2 | EP001-HU-01.7-T01, EP001-HU-01.7-T02; límite y validación backend existentes en `RegisterRequestValidator.cs`, sin inferencia por dominio. |
| CA-3 | EP001-HU-01.7-T01; validador, registro del hash BCrypt y factor mínimo 12 ya implementados en backend. |
| CA-4 | EP001-HU-01.7-T01. |
| CA-5 | EP001-HU-01.7-T03; creación de cuenta/workspace personal y asociación aislada ya implementadas en backend. |
| CA-6 | EP001-HU-01.7-T02, EP001-HU-01.7-T03; `204` genérico para alta y rechazo activo ya implementado en API. |
| CA-7 | EP001-HU-01.7-T02, EP001-HU-01.7-T03. |
| CA-8 | EP001-HU-01.7-T03, EP001-HU-01.7-T04; sesión en memoria y ruta protegida ya existentes. |
| CA-9 | EP001-HU-01.7-T03, EP001-HU-01.7-T04; rechazo genérico `401` y ausencia de token ya implementados en backend/login. |
| CA-10 | EP001-HU-01.7-T03, EP001-HU-01.7-T05; exclusión de funciones no solicitadas y sincronización documental tras aprobación. |
| CA-11 | EP001-HU-01.7-T02, EP001-HU-01.7-T05; no se añade endpoint ni petición de disponibilidad. |

## Tabla de contenidos

- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft Server API](#mycroft-server-api)
- [Frontend](#frontend)
- [Documentación](#documentación)

## Domain

Sin tareas: no se requieren nuevas entidades, reglas ni contratos de dominio.

## Application

Sin tareas: los contratos y servicios existentes cumplen el alcance backend de la spec; `RegisterRequest` conserva exactamente sus tres campos actuales.

## Infrastructure

Sin tareas: la persistencia actual crea usuario y workspace personal juntos y gestiona el email activo duplicado. No se modifica esquema, configuración Fluent API ni migraciones.

## Mycroft Server API

Sin tareas: los endpoints actuales de registro y login exponen los estados y contratos requeridos. El auto-login se compone en el cliente mediante el login existente; no se agrega endpoint.

## Frontend

### [EP001-HU-01.7-T01] [Refactorización] Añadir confirmación local de contraseña al formulario

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Añadir el campo «Confirmar contraseña» al formulario existente. Comparar ambos valores mientras la confirmación tenga contenido, mostrar `Las contraseñas no coinciden` junto al campo cuando difieran y retirar el mensaje al corregirlo. Bloquear el envío mientras no coincidan, incluida la presentación del formulario por teclado. Reutilizar el límite de nombre (88), la validación sintáctica HTML del email y el patrón visible de contraseña existentes. La confirmación es estado local únicamente: el objeto enviado seguirá conteniendo `fullName`, `email` y `password`.

**Criterios de aceptación**:
- [ ] Se muestran los cuatro campos solicitados; nombre conserva `maxLength={88}`, email conserva `type="email"` y contraseña conserva la política vigente.
- [ ] Con confirmación vacía no se muestra error de discrepancia; con contenido distinto aparece el texto exacto junto al campo y su estado accesible indica invalidez.
- [ ] Al igualar los valores se limpia el error; si difieren, no se invoca el envío ni mediante Enter ni mediante el botón.
- [ ] La llamada de registro no recibe ni serializa el valor de confirmación.
- [ ] Las pruebas Vitest existentes de `RegistrationPage.test.tsx` cubren estados coincidente/distinto, bloqueo y corrección.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/types/registration.ts`

### [EP001-HU-01.7-T02] [Refactorización] Aceptar solo la respuesta contractual 204 del registro

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-2, CA-6, CA-7, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/services/registrationApi.ts`
- Modificar: `mycroft.client/src/features/auth/services/registrationApi.test.ts`

**Descripción**:
Ajustar el servicio existente para que solo `204 No Content` represente registro completado/rechazado genéricamente y habilite el siguiente paso del flujo. Respuestas distintas de 204, incluida otra respuesta 2xx, y fallos de red deben seguir el error genérico actual y no analizar datos que revelen estado de cuenta. Mantener el POST actual y su payload de tres campos; no añadir consulta en vivo ni endpoint de disponibilidad.

**Criterios de aceptación**:
- [ ] `204` se acepta sin leer ni parsear un cuerpo de respuesta.
- [ ] Respuestas distintas de `204` y fallos de red producen el error genérico existente.
- [ ] El body conserva únicamente `fullName`, `email` y `password`; no se infiere pertenencia, autorización ni disponibilidad desde el dominio/email.
- [ ] Las pruebas Vitest existentes de `registrationApi.test.ts` cubren `204`, otro 2xx, respuesta de error y fallo de red, sin exponer detalles del servidor.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] No se añade endpoint ni petición de disponibilidad y no se introducen dependencias.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/services/registrationApi.ts`
- `mycroft.client/src/features/auth/types/registration.ts`

### [EP001-HU-01.7-T03] [Refactorización] Encadenar el login existente tras cualquier 204

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.7-T02  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.test.ts`

**Descripción**:
Tras el éxito contractual de `registrationApi.register`, invocar exactamente una vez el login existente con el mismo email y contraseña. Reutilizar `useAuthFlow`/`identityApi` y el provider de sesión para aceptar el access JWT solo después de login exitoso. Mantener pendiente el flujo completo hasta finalizar ambos pasos y exponer el error de login existente: `Usuario no autorizado` para 401 y el mensaje genérico vigente ante otros fallos. No bifurcar por alta nueva frente a email activo duplicado, ya que el cliente recibe el mismo 204.

**Criterios de aceptación**:
- [ ] Después de cualquier `204`, se invoca el login existente con el mismo email/contraseña; el flujo no intenta distinguir alta nueva de rechazo genérico.
- [ ] Un fallo de registro no invoca login; un fallo de login no establece sesión ni expone existencia, estado o contraseña de una cuenta.
- [ ] Solo la respuesta de login exitosa establece el access token en el provider en memoria; no se añade almacenamiento persistente.
- [ ] Un 401 expone literalmente `Usuario no autorizado`; los errores de comunicación conservan el mensaje genérico existente.
- [ ] El estado pendiente cubre registro y login; las pruebas Vitest existentes de `useRegistrationFlow.test.ts` cubren éxito, registro fallido, login 401 y login indisponible.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] No se añade OTP/MFA, verificación/envío de email, SMTP, login social, recuperación de contraseña ni consulta de disponibilidad.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`
- `mycroft.client/src/features/auth/services/identityApi.ts`

### [EP001-HU-01.7-T04] [Refactorización] Navegar al dashboard solo tras auto-login exitoso

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.7-T01, EP001-HU-01.7-T03  
**Criterios de aceptación cubiertos**: CA-4, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Conectar el resultado del flujo compuesto con la navegación de la página: tras login exitoso, navegar a `/dashboard`; ante error de registro/login, permanecer en `/register` y mostrar el mensaje accesible correspondiente. Mantener la protección existente de `/dashboard` y no pasar por `/login`; no modificar el router ni crear una segunda guardia.

**Criterios de aceptación**:
- [ ] Solo el resultado exitoso de registro seguido de login navega a `/dashboard`.
- [ ] Un login posterior 401 deja al visitante en `/register`, sin sesión, con `Usuario no autorizado` en un mensaje accesible.
- [ ] Un error de registro/comunicación deja al visitante en `/register`, sin presentarlo como exitoso ni revelar datos de cuenta.
- [ ] El access token permanece solo en memoria; no se cambia `App.tsx`, el guard del dashboard ni la ruta `/login`.
- [ ] Las pruebas Vitest de `RegistrationPage.test.tsx` cubren navegación directa al dashboard, fallo de autenticación y ausencia de sesión.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`
- `mycroft.client/src/App.tsx`

## Documentación

### [EP001-HU-01.7-T05] [Documentación] Sincronizar los requisitos de registro tras aprobación de HU-01.7

**Capa**: Documentación  
**Tipo Azure DevOps**: Task  
**Dependencias**: Aprobación integral de la spec HU-01.7 por el PO; EP001-HU-01.7-T01, EP001-HU-01.7-T03 y EP001-HU-01.7-T04  
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF01_Identity_Access.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/tasks.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`

**Descripción**:
Solo después de la aprobación integral de HU-01.7, sincronizar las afirmaciones que aún indican que el registro termina en `/login`, no inicia sesión automáticamente o no puede producir un JWT. Actualizar RF01, el flujo/CA/notas de HU-01.2, las tareas vigentes de HU-01.2 y la nota de HU-01.3 que contradice directamente el auto-login. Registrar que el JWT solo puede emitirse por el login posterior exitoso, usando el endpoint/contrato ya existente y almacenándolo únicamente en memoria. Conservar el resto de alcance y decisiones de esas historias; no modificar sus documentos antes del gate de aprobación.

**Criterios de aceptación**:
- [ ] RF01 y HU-01.2 ya no contradicen el auto-login aprobado ni dan por hecho que el registro navega a `/login` sin autenticar.
- [ ] Las tareas vigentes de HU-01.2 no exigen el comportamiento anterior como resultado final; el historial y la trazabilidad existentes se conservan.
- [ ] La referencia contradictoria en HU-01.3 se corrige sin alterar su contrato de login independiente.
- [ ] La documentación distingue registro `204` de autenticación posterior y no afirma que el registro incluya confirmación en el DTO/API, persistencia de token ni verificación de titularidad del email.
- [ ] Las exclusiones de OTP/MFA, verificación/email/SMTP, login social, recuperación y consulta de disponibilidad permanecen explícitas.
- [ ] La tarea no se ejecuta hasta existir aprobación integral de la spec HU-01.7.

**Contexto a leer**:
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `.github/docs/functional-requirement/RF01_Identity_Access.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/tasks.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`

## Advertencias de contexto

- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`, que aparecen en la lista de prerrequisitos del agente. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md` y el contexto disponible `.github/context/database/DB_Module_Identity.md`; el frontend se contrastó con la estructura y convenciones efectivamente existentes.
- La aprobación integral de la spec se registró el 2026-10-31; este backlog implementa exclusivamente el alcance aprobado.
- El backend ya satisface las reglas relevantes; las tareas de cambio de esta descomposición son de Frontend y Documentación. No se incluye ninguna tarea para alterar DTO/API, datos, autenticación persistente o capacidades excluidas.