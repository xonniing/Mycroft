# Informe de Coherencia — HU-01.7

## Revisión Clarifier — 2026-10-31

### Resumen Ejecutivo
- Estado general: ⚠️ **Coherente para ejecutar las cuatro tareas frontend**; la implementación actual todavía conserva el auto-login antiguo.
- Bloqueantes: **0**.
- Advertencias: **2**.
- Se revisaron íntegramente `spec.md`, `tasks.md`, las instrucciones del agente y los contextos/documentos disponibles. Se verificó código y tests existentes por lectura estática; no se ejecutaron tests, build ni lint.

### Validaciones ✅

#### Spec ↔ Tasks
- ✅ CA-1 a CA-11 están trazados en la matriz vigente. T01 cubre validación local de confirmación; T02 el contrato genérico `204`; T03 el hook sin sesión; T04 la navegación posterior.
- ✅ HU-01.2 y HU-01.7 exigen `204 No Content` tanto para alta como para email activo duplicado y el mismo destino `/login` tras cualquier `204`. La confirmación permanece local, bloquea el envío si difiere y no forma parte del payload.
- ✅ El backlog actual contiene solo T01-T04; no hay una tarea activa que prescriba login automático, token, sesión o `/dashboard` tras el registro. Las notas de decisión identifican explícitamente el auto-login anterior como revocado.
- ✅ Las rutas reales coinciden: UI `/register` y `/login`; registro `POST /api/v1/identity/register`; login `POST /api/v1/identity/login`. T01-T04 apuntan a componentes, hook, servicio y pruebas existentes bajo `src/features/auth/`.

#### Contrato backend y ausencia de cambios requeridos
- ✅ No se planifican cambios backend, y esa afirmación es veraz para los requisitos actuales: el contrato `RegisterRequest` contiene solo `FullName`, `Email` y `Password`; la confirmación no se serializa.
- ✅ `RegistrationController` responde `204` tanto después de creación como al capturar `RegistrationRejectedException`; `RegistrationControllerTests` cubre ambas respuestas como `NoContentResult`.
- ✅ `RegistrationService` crea usuario activo y workspace personal aislado con hash BCrypt; `UserRegistrationRepository` usa el mismo `MycroftDbContext` para ambas entidades. Los tests de Application/API existentes cubren la creación, rechazo de duplicado y respuesta común.
- ✅ `AuthenticationService` rechaza con la misma excepción si no encuentra usuario activo o falla la verificación de contraseña; `IdentityController` convierte el rechazo en `401` y `ProblemDetails.Title = "Usuario no autorizado"`, sin token. `UserAuthenticationRepository` filtra `IsDeleted`; existe prueba UI de error genérico y tests de Controller/servicio para rechazo y ausencia de token con contraseña inválida.
- ✅ No hacen falta nuevos servicios/repositorios, registros DI, DTOs, validadores backend, tablas ni migraciones para estas tareas frontend.

#### Scripts y cobertura existente
- ✅ `mycroft.client/package.json` declara `test` (Vitest), `build` y `lint`; existen las suites indicadas por T01-T04, incluidas `registrationApi.test.ts`, `useRegistrationFlow.test.ts`, `RegistrationPage.test.tsx` y `AuthPage.test.tsx`. También existen las pruebas xUnit citadas en `tasks.md`.
- ✅ La suite backend existente cubre `204` en alta/rechazo y el mensaje genérico 401; la suite frontend actual contiene expectativas de auto-login antiguas que T02-T04 deben reemplazar.

### Advertencias ⚠️

1. **Código cliente aún no actualizado.** `useRegistrationFlow.ts` actualmente llama a `identityApi.login` y guarda el access token después del registro; `RegistrationPage.tsx` navega a `/dashboard`. Las pruebas de hook/página también esperan ese comportamiento. T03/T04 asignan directamente la corrección y actualización de las pruebas, así que no es una omisión de descomposición, pero HU-01.7 no puede considerarse implementada hasta completar esas tareas.
2. **Contextos requeridos ausentes y cobertura de cuenta eliminada.** No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md`, los cuatro módulos disponibles de `.github/context/database/`, RF01 y las specs dependientes. Además, el repositorio de autenticación filtra explícitamente cuentas eliminadas, pero no se encontró un test específico de `IsDeleted=true`; las pruebas existentes cubren usuario no encontrado y contraseña incorrecta. Añadir ese caso a una suite existente sería una mejora de cobertura, no requiere cambio de producción ni bloquea estas tareas.

### Bloqueantes ❌
- Ninguno. La afirmación de que el backend no requiere cambios se valida contra el código actual; las modificaciones necesarias están limitadas al cliente y sus pruebas.

### Preguntas ❓
- Ninguna. El contrato común, destino `/login`, ausencia de sesión/JWT y mensaje genérico de login están resueltos en la spec vigente.

**Acción requerida:** ejecutar T01-T04; actualizar las expectativas antiguas de auto-login y comprobar que la confirmación sigue ausente del request. No se modificaron código, spec ni tasks durante esta revisión.

## Informe anterior supersedido — conservar solo como historial

## Resumen Ejecutivo
- **Estado general**: ✅ Coherencia técnica suficiente; aprobación integral del PO registrada el 2026-10-31.
- **Criterios trazados**: 11/11 (CA-1 a CA-11).
- **Bloqueantes técnicos**: 0.
- **Bloqueantes de proceso**: 0 (aprobación integral registrada).
- **Advertencias**: 4.
- **Preguntas funcionales/técnicas abiertas**: 0.

La spec y las tareas fueron aprobadas integralmente por el PO el 2026-10-31. No se detectaron bloqueantes técnicos ni preguntas abiertas en la revisión de planificación.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ La matriz de `tasks.md` asigna los once criterios: CA-1 → T01; CA-2 → T01/T02; CA-3 → T01; CA-4 → T01/T04; CA-5 → T03; CA-6 → T02/T03; CA-7 → T02/T03; CA-8 → T03/T04; CA-9 → T03/T04; CA-10 → T03/T05; CA-11 → T02/T05.
- ✅ T01-T04 especifican `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`. `package.json` confirma que `test` ejecuta `vitest run`, `build` ejecuta `tsc -b && vite build` y `lint` ejecuta `oxlint`. Estos comandos están declarados como criterios; no se ejecutaron en esta revisión de planificación.
- ✅ T01-T04 cubren formulario/confirmación local, contrato `204`, login posterior, sesión en memoria, errores y navegación. T05 difiere la sincronización documental hasta la aprobación integral.
- ✅ Las exclusiones de CA-10/CA-11 se reflejan en las tareas; no se propone una función de disponibilidad de email ni otra funcionalidad fuera de alcance.
- ✅ T04 limita la navegación a `/dashboard` al login exitoso y conserva `/register` ante fallos. Ya no prescribe limpieza de campos ni una estrategia de historial `push`/`replace`; esto coincide con lo que define la spec.
- ✅ Las dependencias T02 → T03 → T04 y las dependencias de T05 no forman ciclos.

### Arquitectura, datos y backend
- ✅ El backlog no propone cambios backend ni nuevos servicios, repositorios, entidades, DTOs o tablas; no requiere tareas nuevas de DI, migración, Fluent API ni validación de DTO.
- ✅ Según la evidencia documentada en `tasks.md`, los comportamientos backend requeridos ya existen: payload de tres campos, validaciones, alta personal aislada, respuesta `204` genérica y login con error `401` genérico.
- ✅ No se propone acceso directo a DbContext desde controllers, violación de capas, nuevo mapper ni cambio de persistencia. No se requieren EF Core, Dapper ni cambios de esquema para las tareas de esta HU.

### Arquitectura frontend y documentación
- ✅ Las rutas previstas respetan la estructura feature-based existente (`features/auth/components`, `hooks`, `services` y `types`); la sesión sigue en el provider compartido y en memoria. No se propone fetch directo desde componentes ni modificación del router/guardia.
- ✅ La confirmación permanece en el cliente y no se añade al contrato. Se conservan las exclusiones de persistencia de token, OTP/MFA, verificación/email/SMTP, login social, recuperación y disponibilidad.
- ✅ T05 condiciona la sincronización de RF01, HU-01.2 y HU-01.3 a la aprobación integral de HU-01.7, registrada el 2026-10-31.
- ✅ No se proponen cambios de API que requieran XML comments o Swagger annotations.

## Advertencias ⚠️

1. ⚠️ No están disponibles cuatro archivos requeridos por la guía del clarifier: `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md`. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md` y los cuatro módulos existentes de `.github/context/database/`; la revisión queda limitada por esos archivos ausentes.
2. ⚠️ Las tareas no especifican JSDoc para funciones exportadas del frontend; es una mejora documental no bloqueante según la guía del clarifier.
3. ⚠️ La matriz asigna CA-5 a T03 aunque esa tarea implementa el flujo cliente. `tasks.md` atribuye la creación de cuenta/workspace al comportamiento backend existente y documenta pruebas de backend existentes; conviene conservar explícita esa distinción entre cobertura por baseline y cambio de esta HU.
4. ⚠️ Las tareas no incorporan TanStack Query, React Hook Form ni Zod. No aparecen en las dependencias actuales de `mycroft.client` y las tareas reutilizan los patrones existentes; no se identifica una necesidad funcional que justifique introducirlas en esta HU.

## Bloqueantes ❌

- **Bloqueantes técnicos: 0.** No se detectan cambios de backend, persistencia o arquitectura que requieran resolver una violación técnica antes de planificar la implementación.
- Ningún bloqueante de proceso. La aprobación integral del PO quedó registrada en `spec.md` el 2026-10-31.

## Preguntas ❓

- No quedan preguntas funcionales o técnicas pendientes en la spec. La revisión de T04 no deja pendiente una decisión `push`/`replace`: la tarea no prescribe ninguna estrategia de historial y se limita a la navegación directa exigida por la spec.

---

**Acción requerida**: implementar las tareas aprobadas y conservar las cuatro advertencias no bloqueantes como contexto.