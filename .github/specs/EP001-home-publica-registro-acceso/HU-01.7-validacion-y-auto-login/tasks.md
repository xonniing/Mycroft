# Tareas — HU-01.7 Validación y distinción de emails duplicados
# Tareas — HU-01.7 Validación y distinción de emails duplicados

## Estado y alcance del backlog

- **Estado de origen**: spec aprobada por el PO el 2026-10-31 y actualizada el 2026-11-01; tareas activas actualizadas conforme al resultado distinguible aprobado.
- **Total de tareas**: 4, todas de Frontend.
- **Capas afectadas en esta HU**: Frontend. Application/API modifican el resultado y contrato en EP001-HU-01.2-T33/T34; no duplicar esas tareas aquí.
- **Archivos nuevos**: ninguno; se reutilizan componentes, servicios, hooks y suites Vitest existentes.
- **Archivos que se modificarían al ejecutar las tareas**: 6 rutas únicas entre código y pruebas.
- **Estimación total**: 4-8 horas (0.5-1 día laborable de 8 horas).
- **Contrato HTTP confirmado por Clarifier el 2026-11-01**: alta creada devuelve `204 No Content` sin body; email activo duplicado devuelve `409 Conflict` con `ProblemDetails` RFC 7807 (`Content-Type: application/problem+json`, `status: 409`) y extensión `code: "email_already_registered"`. Secuencia de trabajo: HU-01.2-T33 → HU-01.2-T34 → HU-01.7-T02 → T03 → T04; T01 es independiente.
- **Límite funcional**: HU-01.7 valida el formulario y distingue el duplicado; HU-01.8 es propietaria del login automático tras alta creada, sesión y navegación. El endpoint de registro no emite JWT. No añadir confirmación de contraseña al DTO/API, persistencia de token, OTP/MFA, verificación/envío de email, SMTP, autenticación social, recuperación de contraseña ni consulta de disponibilidad.

## Evidencia del comportamiento backend existente

La línea base del backend conserva el contrato de request de nombre, email y contraseña; el validador aplica nombre máximo de 88, email sintáctico/máximo de 150 y política de contraseña; el servicio crea el usuario activo y su workspace personal Admin aislado con hash BCrypt; el repositorio rechaza email activo y guarda usuario/workspace juntos. Sin embargo, `RegistrationController` devuelve actualmente `204 No Content` también para el rechazo genérico, por lo que la API no distingue los resultados que ahora exige CA-6/CA-7. La actualización backend está descompuesta en HU-01.2-T33/T34. El login existente devuelve JWT solo después de validar una cuenta activa y el controller comunica `401` con `Usuario no autorizado` sin emitir token en caso de fallo.

Evidencia inspeccionada: `Mycroft.Server/Application/Contracts/Identity/RegisterRequest.cs`, `Mycroft.Server/Application/Validators/Identity/RegisterRequestValidator.cs`, `Mycroft.Server/Application/Services/Identity/RegistrationService.cs`, `Mycroft.Server/Infrastructure/Repositories/Identity/UserRegistrationRepository.cs`, `Mycroft.Server/Controllers/RegistrationController.cs`, `Mycroft.Server/Application/Services/Identity/AuthenticationService.cs`, `Mycroft.Server/Controllers/IdentityController.cs` y `Mycroft.Server/Infrastructure/Security/BcryptPasswordHasher.cs`. Las pruebas xUnit pertinentes ya existen en `tests/Unit/API/RegistrationControllerTests.cs`, `tests/Unit/Application/Identity/RegistrationServiceTests.cs` y `tests/Unit/Application/Identity/IdentityRequestValidatorTests.cs`.

## Trazabilidad de criterios

| Criterio | Tareas / cobertura |
|---|---|
| CA-1 | EP001-HU-01.7-T01 |
| CA-2 | EP001-HU-01.7-T01, EP001-HU-01.7-T02; backend existente: `RegisterRequestValidator.cs`. |
| CA-3 | EP001-HU-01.7-T01; backend existente: `RegisterRequestValidator.cs` y `BcryptPasswordHasherTests.cs` verifican validación y hash BCrypt. |
| CA-4 | EP001-HU-01.7-T01 |
| CA-5 | Sin cambio funcional de persistencia: alta/workspace existentes y `RegistrationServiceTests.cs`; distinción del resultado API: EP001-HU-01.2-T33/T34; consumo UI: EP001-HU-01.7-T02/T03/T04. |
| CA-6 | EP001-HU-01.2-T33/T34 para resultado backend; EP001-HU-01.7-T02/T03/T04 para distinguirlo en el cliente. La prueba actual del controller confirma que ambas ramas todavía devuelven 204. |
| CA-7 | EP001-HU-01.7-T02/T03/T04: error de duplicado con el copy literal y permanencia en `/register`; alta creada continúa en HU-01.8. |
| CA-8 | EP001-HU-01.7-T03/T04 conserva la validación/resultado; login y sesión tras alta se cubren en EP001-HU-01.8-T06/T07. |
| CA-9 | Sin tarea de cambio backend: comportamiento genérico existente cubierto por `AuthenticationServiceTests.cs` y `IdentityControllerTests.cs`; la UI tiene cobertura en `AuthPage.test.tsx`. |
| CA-10 | EP001-HU-01.7-T01, EP001-HU-01.7-T02, EP001-HU-01.7-T03, EP001-HU-01.7-T04 |
| CA-11 | EP001-HU-01.7-T02 |

## Tabla de contenidos

- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft Server API](#mycroft-server-api)
- [Frontend](#frontend)

## Domain

Sin tareas: no se requieren nuevas entidades, reglas ni contratos de dominio.

## Application

Sin tareas: los contratos y servicios existentes cumplen el alcance backend de la spec; `RegisterRequest` conserva exactamente sus tres campos actuales.

## Infrastructure

Sin tareas: la persistencia actual crea usuario y workspace personal juntos y gestiona el email activo duplicado. No se modifica esquema, configuración Fluent API ni migraciones.

## Mycroft Server API

Sin tareas activas en esta HU: la implementación del contrato de registro pertenece a EP001-HU-01.2-T33/T34. La línea base actual aún devuelve 204 para ambas ramas; T34 debe distinguirlas según el contrato confirmado. El registro no emite JWT ni agrega endpoint de autenticación.

**Línea base backend verificada, sin cambios de producción**:
- Línea base actual: `RegistrationController` convierte tanto el alta como `RegistrationRejectedException` en `204 No Content`; T34 actualizará el duplicado a la respuesta contractual `409`.
- `RegistrationService` crea usuario activo y workspace personal aislado mediante el repositorio; el contrato de request conserva solo nombre, email y contraseña.
- `AuthenticationService` emite JWT solo después de recuperar una cuenta activa y validar la contraseña; `IdentityController` responde `401 Usuario no autorizado` para el rechazo.
- Las pruebas xUnit existentes cubren creación/duplicado de registro, respuesta `204`, usuario inexistente, contraseña incorrecta y `401` genérico.

## Frontend

### [EP001-HU-01.7-T01] [Refactorización] Mantener la validación local de confirmación de contraseña

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Conservar y cubrir la confirmación ya presente en el formulario. Comparar ambos valores mientras la confirmación tenga contenido, mostrar `Las contraseñas no coinciden` junto al campo cuando difieran y retirar el mensaje al corregirlo. Bloquear el envío mientras no coincidan, también al enviar con Enter. Reutilizar el límite de nombre (88), el máximo de email (150), su validación sintáctica y la política de contraseña existentes. La confirmación permanece en estado local y el request contiene solo `fullName`, `email` y `password`.

**Criterios de aceptación**:
- [ ] Se muestran los cuatro campos; nombre conserva `maxLength={88}`, email `type="email"` y máximo 150, y contraseña la política vigente.
- [ ] Con confirmación vacía no se muestra error de discrepancia; con contenido distinto aparece el texto exacto junto al campo y su estado accesible indica invalidez.
- [ ] Al igualar los valores se limpia el error; si difieren, no se invoca el envío ni mediante Enter ni mediante el botón.
- [ ] La llamada de registro recibe solo `fullName`, `email` y `password`; nunca recibe ni serializa la confirmación.
- [ ] Las pruebas Vitest existentes de `RegistrationPage.test.tsx` cubren campos, discrepancia, bloqueo, corrección y payload sin confirmación.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/types/registration.ts`

### [EP001-HU-01.7-T02] [Refactorización] Consumir el resultado distinguible del registro

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.2-T34 (contrato HTTP confirmado por Clarifier)  
**Criterios de aceptación cubiertos**: CA-2, CA-6, CA-7, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/services/registrationApi.test.ts`
- Modificar: `mycroft.client/src/features/auth/services/registrationApi.ts`

**Descripción**:
Actualizar el servicio y sus pruebas para interpretar el contrato técnico confirmado en EP001-HU-01.2-T34. El cliente considera alta creada únicamente un `204 No Content` sin body. Reconoce el duplicado solo cuando recibe `409 Conflict` con `ProblemDetails` RFC 7807 y `code: "email_already_registered"`; no depende de `title`, `detail`, del email enviado ni de la traducción. Conserva el request con nombre, email y contraseña. Un 409 sin ese code y otros errores siguen el tratamiento genérico.

**Criterios de aceptación**:
- [ ] Solo `204 No Content` sin body produce el resultado tipado de alta creada.
- [ ] Solo `409 Conflict` con `ProblemDetails` y `code: "email_already_registered"` produce el resultado tipado de duplicado; el cliente no depende de `title`, `detail`, del email enviado ni de la traducción.
- [ ] Un 409 sin ese code, validaciones, otros errores HTTP y fallos de red conservan el error genérico existente.
- [ ] El body conserva únicamente `fullName`, `email` y `password`; no se infiere pertenencia, autorización ni disponibilidad desde el dominio/email.
- [ ] Las pruebas Vitest de `registrationApi.test.ts` cubren 204 de alta, 409 con code exacto de duplicado, 409 sin ese code y otra respuesta exitosa no contractual, validación, error HTTP genérico y fallo de red.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] No se añade endpoint ni petición de disponibilidad y no se introducen dependencias.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/services/registrationApi.ts`
- `mycroft.client/src/features/auth/types/registration.ts`

### [EP001-HU-01.7-T03] [Refactorización] Completar el hook de registro sin crear sesión

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.7-T02  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.test.ts`

**Descripción**:
Refactorizar `useRegistrationFlow` para conservar resultados diferentes de alta creada y email activo duplicado. Exponer el resultado `created` para que HU-01.8 continúe con su flujo de login; el duplicado expone un estado recuperable sin iniciar login. Mantener el estado de carga y los errores genéricos para fallos no relacionados con el duplicado.

**Criterios de aceptación**:
- [ ] El hook distingue alta creada y duplicado usando el resultado tipado de `registrationApi`; no determina la rama por el email.
- [ ] El duplicado no invoca `identityApi.login` y no modifica sesión; el resultado `created` queda disponible para el flujo propietario de HU-01.8.
- [ ] Los errores de registro conservan el mensaje genérico y nunca se convierten en éxito.
- [ ] Las pruebas Vitest existentes de `useRegistrationFlow.test.ts` cubren los resultados de alta y duplicado por separado, error genérico, ausencia de login y ausencia de sesión/token en ambas ramas.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] No se añade OTP/MFA, verificación/envío de email, SMTP, login social, recuperación de contraseña ni consulta de disponibilidad.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- `mycroft.client/src/features/auth/hooks/useRegistrationFlow.test.ts`
- `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`

### [EP001-HU-01.7-T04] [Refactorización] Mostrar el duplicado y delegar el alta creada

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.7-T01, EP001-HU-01.7-T02, EP001-HU-01.7-T03  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-6, CA-7, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Conectar los resultados de `useRegistrationFlow` con la UI: email activo duplicado permanece en `/register` y muestra literalmente `Este correo ya está registrado.`; el resultado `created` se entrega al flujo de HU-01.8, propietario del login automático, sesión y navegación. Los errores ajenos al duplicado conservan el tratamiento genérico existente; no duplicar lógica de autenticación ni cambiar el router.

**Criterios de aceptación**:
- [ ] Alta creada delega el siguiente paso en HU-01.8; esta tarea no prescribe una ruta incompatible ni emite JWT desde registro.
- [ ] El duplicado muestra exactamente `Este correo ya está registrado.`, permanece en `/register` y permite corregir/reintentar el formulario.
- [ ] El duplicado no crea sesión/token ni navega a `/dashboard`; el alta creada no crea sesión/token desde el endpoint de registro.
- [ ] Un error de registro mantiene `/register`, muestra el mensaje accesible existente y no comunica éxito.
- [ ] Las pruebas Vitest de `RegistrationPage.test.tsx` cubren discrepancia local, request sin confirmación, delegación del resultado `created` a HU-01.8, copy literal y permanencia en `/register` ante duplicado, y error genérico. Esta tarea no fija destino para el alta ni ejecuta su login automático.
- [ ] `npm run test --prefix mycroft.client` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- `mycroft.client/src/App.tsx`

## Advertencias de contexto

- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`, que aparecen en la lista de prerrequisitos del agente. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md` y el contexto disponible `.github/context/database/DB_Module_Identity.md`; el frontend se contrastó con la estructura y convenciones efectivamente existentes.
- La aprobación del 2026-11-01 sustituye la UI genérica anterior para email activo duplicado: se revela que existe una cuenta activa con el mensaje aprobado. La aprobación de HU-01.8 del 2026-11-02 añade login automático solo tras alta creada; el duplicado no inicia login.
- No se identificó un test específico de login con `IsDeleted = true`; el repositorio consulta solo usuarios no eliminados y la aplicación usa el mismo rechazo para cuenta no activa y contraseña incorrecta. Es una brecha de cobertura no bloqueante; no requiere cambio de producción backend.
- El backend actual todavía devuelve 204 para creación y duplicado; HU-01.2-T33/T34 implementa el contrato ya validado por Clarifier. La dependencia T02 → T03 → T04 se mantiene después de T34. No modificar la persistencia ni las capacidades excluidas.