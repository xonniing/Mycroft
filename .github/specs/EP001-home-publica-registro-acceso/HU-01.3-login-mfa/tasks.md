# Tareas — HU-01.3 Login directo y sesión protegida

## Resumen
- Tareas históricas: T01-T03 conservadas como referencia; no se encontraron implementadas las partes de sesión compartida/dashboard.
- Tareas activas: 4 (T04-T07); T04/T06 incorporan la respuesta recuperable a peticiones sin respuesta aprobada el 2026-11-01; estimación: 4-8 horas (0.5-1 día laborable).
- Capas afectadas: Frontend. HU-00.5 implementa el endpoint de login directo en T17-T18.
- No se añade OTP/MFA, SMTP, recuperación de contraseña ni persistencia del access token.
- La spec está aprobada para implementación por el PO (2026-10-30); la sesión es solo en memoria y se pierde al recargar.

## Trazabilidad de criterios

| Criterio | Tareas vigentes |
|---|---|
| CA-1 | EP001-HU-01.3-T04, EP001-HU-01.3-T06 |
| CA-2 | EP001-HU-01.3-T06 |
| CA-3 | EP001-HU-01.3-T04, EP001-HU-01.3-T05, EP001-HU-01.3-T06 |
| CA-4 | EP001-HU-01.3-T04, EP001-HU-01.3-T06 |
| CA-5 | EP001-HU-01.3-T05, EP001-HU-01.3-T06, EP001-HU-01.3-T07 |
| CA-6 | EP001-HU-01.3-T07 |
| CA-7 | EP001-HU-01.3-T07 |
| CA-8 | EP001-HU-01.3-T04, EP001-HU-01.3-T06 |
| CA-9 | EP00-HU005-T17, EP00-HU005-T18; interfaz consumidora en EP001-HU-01.3-T04 y EP001-HU-01.3-T06 |
| CA-10 | EP001-HU-01.3-T04, EP001-HU-01.3-T06 |

## Tabla de contenidos
- [Frontend](#frontend)

## Historial de tareas previas (T01-T03; referencia, no ejecutar)

La descomposición anterior describe MFA y está supersedida por la spec del 2026-10-30. El código vigente tiene `AuthPage`, `useAuthFlow` e `identityApi` con OTP; no existen `AuthSessionProvider` ni `SessionDashboardPlaceholder`, y `App.tsx` aún no define `/dashboard`.

| Tarea histórica | Estado observado | Tratamiento vigente |
|---|---|---|
| T01 | No implementada: falta provider compartido; el token permanece en `useAuthFlow` | Reemplazada por T05. |
| T02 | Parcial/obsoleta: login y `/register` existen, pero login usa OTP y no navega a `/dashboard` | Reemplazada por T04, T06 y T07. |
| T03 | No implementada: no existe dashboard protegido ni logout de sesión compartida | Reemplazada por T05 y T07. |

El detalle histórico que sigue se conserva para trazabilidad, pero no es el contrato funcional vigente.

## Frontend

### [EP001-HU-01.3-T01] [Refactorización] Compartir sesión autenticada en memoria

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.1-T01  
**Criterios de aceptación cubiertos**: CA-5, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- Modificar: `mycroft.client/src/main.tsx`

**Descripción**:
Mover el access token de estado local de `useAuthFlow` a un provider de sesión compartido por rutas. Mantenerlo solo en memoria, conforme a HU-00.5; no introducir localStorage, cookies o una estrategia de refresh token. Exponer login, logout y estado autenticado mediante hook/contexto tipado.

**Criterios de aceptación**:
- [ ] El token se conserva al navegar de `/login` a `/dashboard` mientras viva la SPA.
- [ ] El token no se escribe en localStorage/sessionStorage ni se expone en UI.
- [ ] Logout limpia token y estado de challenge.
- [ ] Vitest verifica persistencia de sesión entre rutas y limpieza al salir.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.5-autenticacion/spec.md`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- `mycroft.client/src/main.tsx`

### [EP001-HU-01.3-T02] [Refactorización] Conectar login MFA con las rutas SPA

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.3-T01, EP001-HU-01.1-T01, EP001-HU-01.2-T20  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`

**Descripción**:
Mapear `/login` a la UI existente de credenciales/OTP, añadir enlace a `/register` y navegar a `/dashboard` únicamente tras verify OTP satisfactorio. Si ya existe sesión, `/login` redirige a `/dashboard`. Conservar endpoints actuales, mensaje genérico 401, los límites OTP de HU-00.5 y ausencia de recuperación de contraseña. No duplicar servicios de API.

**Criterios de aceptación**:
- [ ] `/login` conserva el flujo login -> OTP -> autenticado y los errores genéricos existentes.
- [ ] Login ofrece navegación a `/register` sin iniciar llamadas adicionales.
- [ ] Solo un verify 200 guarda token en el provider y navega a `/dashboard`.
- [ ] Usuario autenticado que entra a `/login` o `/` se redirige a `/dashboard`.
- [ ] No se añade recuperación de contraseña ni se cambia el contrato API de HU-00.5.
- [ ] Vitest cubre login, 401 genérico, OTP, reenvío, redirección de sesión y ausencia de token persistido.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP00-base-de-datos-y-persistencia/HU-00.5-autenticacion/spec.md`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/services/identityApi.ts`

### [EP001-HU-01.3-T03] [Creación] Proteger /dashboard con placeholder y logout

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.3-T01, EP001-HU-01.3-T02, EP001-HU-01.1-T01  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.css`
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Añadir guard de ruta y página provisional para `/dashboard`. Sin sesión, redirige a `/login`; con sesión, muestra confirmación mínima de acceso y acción cerrar sesión. No crear grid, KPIs, filtros, navegación operativa ni datos ficticios de RF02.

**Criterios de aceptación**:
- [ ] `/dashboard` no renderiza contenido privado sin sesión válida en memoria.
- [ ] Sesión válida muestra estado mínimo y botón/icono de logout con nombre accesible.
- [ ] Logout limpia sesión y navega a `/login`.
- [ ] La landing y `/login` redirigen a `/dashboard` cuando hay sesión.
- [ ] Vitest cubre guard, estado autenticado y logout.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`

---

**Advertencia de contexto**: no existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se aplican las convenciones disponibles y la estructura feature-based indicada por las instrucciones.

## Descomposición vigente — tareas activas

### [EP001-HU-01.3-T04] [Refactorización] Consumir respuesta de login directo

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T17, EP00-HU005-T18, EP001-HU-01.3-T05<br>
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-8, CA-9<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/types/auth.ts`
- Modificar: `mycroft.client/src/features/auth/services/identityApi.ts`
- Modificar: `mycroft.client/src/features/auth/services/identityApi.test.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.test.ts`

**Descripción**:
Cambiar el cliente y el hook para que una petición de credenciales devuelva directamente el access token. Eliminar challengeId, verificación/reenvío OTP, contador, pantallas y tipos asociados. El hook entrega el token a la sesión compartida, no lo persiste en storage web. La petición debe tener un límite de espera finito para que una respuesta que no llega termine como error genérico recuperable; el valor concreto es una decisión técnica de implementación, no una nueva regla funcional.

**Criterios de aceptación**:
- [ ] Login envía únicamente email y contraseña al endpoint acordado de HU-00.5 y recibe `AuthenticationResponse`.
- [ ] Un `401` presenta «Usuario no autorizado» sin distinguir cuenta inexistente, eliminada o contraseña errónea.
- [ ] No quedan paths, DTOs, etapas ni requests OTP/MFA/SMTP en el cliente de identidad.
- [ ] Una petición `fetch` que no obtiene respuesta dentro del plazo finito elegido termina con un error genérico recuperable; el timeout aborta/cancela la petición cuando corresponda y no añade dependencias.
- [ ] Tests Vitest de `identityApi.test.ts` cubren la petición sin respuesta y su conversión al error genérico; las pruebas del hook confirman que termina `isPending` y no crea sesión/token.
- [ ] Vitest cubre token directo y rechazo 401 genérico.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.3; spec HU-00.5; `mycroft.client/src/features/auth/services/identityApi.ts`; `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`.

### [EP001-HU-01.3-T05] [Creación] Proveer estado compartido de sesión

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: Ninguna<br>
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-7<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`
- Crear: `mycroft.client/src/shared/auth/AuthSessionProvider.test.tsx`
- Modificar: `mycroft.client/src/main.tsx`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`

**Descripción**:
Proveer un estado de sesión compartido entre rutas SPA con establecimiento de sesión y logout. Mantener el único access token solo en memoria: no usar `localStorage`, `sessionStorage`, cookies ni refresh token. Al recargar la SPA, perder la sesión y exigir un nuevo login, conforme a la decisión aprobada por el PO.

**Criterios de aceptación**:
- [ ] El access token solo existe en el estado de sesión en memoria; no se persiste en `localStorage`, `sessionStorage` ni cookies y no hay refresh token.
- [ ] Al recargar la SPA no se restaura la sesión y el usuario debe iniciar sesión otra vez.
- [ ] Logout limpia token y estado autenticado.
- [ ] Vitest verifica continuidad entre rutas mientras vive la SPA, pérdida de sesión al recargar y limpieza tras logout.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.3; spec HU-00.5; `mycroft.client/src/main.tsx`; `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`.

### [EP001-HU-01.3-T06] [Refactorización] Conectar /login y redirecciones de sesión

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP001-HU-01.3-T04, EP001-HU-01.3-T05, EP001-HU-01.1-T01, EP00-HU005-T18<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-7, CA-8, CA-9<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

**Descripción**:
Mantener `/login` con solo email y contraseña, enlace a `/register` y navegación a `/dashboard` tras login correcto. Una sesión existente que entra a `/login` o `/` va a `/dashboard`; después de una recarga, exigir login porque la sesión en memoria no se restaura. Si una petición falla o excede el límite finito de espera, mostrar el error genérico recuperable, conservar el formulario y permitir reintentar sin sesión ni navegación al dashboard. No añadir recuperación, MFA ni lógica JWT en frontend.

**Criterios de aceptación**:
- [ ] El formulario solo muestra email y contraseña, estados de carga y error genérico.
- [ ] Login satisfactorio establece sesión y navega a `/dashboard`.
- [ ] Login conserva el enlace a `/register` sin crear cuentas desde la pantalla de acceso.
- [ ] Tras timeout/fallo de red, `/login` conserva email y contraseña, muestra un error accesible y recuperable, habilita un nuevo intento y no establece sesión ni navega a `/dashboard`.
- [ ] Una sesión existente redirige desde `/login` y `/` a `/dashboard`.
- [ ] Después de recargar la SPA, la sesión no se restaura y `/dashboard` requiere login.
- [ ] No aparecen recuperación de contraseña, OTP, MFA ni verificación de email.
- [ ] Vitest cubre login, 401 genérico, timeout/error recuperable, reintento, ausencia de sesión/navegación ante fallo, navegación exitosa y redirección de sesión.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.3; spec HU-01.1; `mycroft.client/src/App.tsx`; `mycroft.client/src/features/auth/components/AuthPage.tsx`.

### [EP001-HU-01.3-T07] [Creación] Proteger dashboard provisional y ofrecer logout

**Capa**: Frontend<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP001-HU-01.3-T05, EP001-HU-01.3-T06<br>
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7<br>
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.css`
- Crear: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Añadir `/dashboard` protegido por el estado de sesión en memoria. Sin sesión (incluida la sesión perdida al recargar) redirige a `/login`; con sesión presenta solo confirmación provisional mínima y una acción accesible de logout. No construir dashboard operativo ni datos ficticios.

**Criterios de aceptación**:
- [ ] Sin sesión no se renderiza contenido privado de dashboard.
- [ ] Con sesión se muestra únicamente estado provisional mínimo, sin grid, KPIs, filtros ni acciones de tareas.
- [ ] Logout limpia el token de memoria y redirige a `/login`.
- [ ] La raíz y `/login` mantienen redirección a `/dashboard` para sesiones activas.
- [ ] Vitest cubre guard, placeholder y logout.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**: `.github/context/coding-standards.md`; spec HU-01.3; `.github/docs/functional-requirement/RF02_Dashboard_Home.md`; `mycroft.client/src/App.tsx`; `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`.