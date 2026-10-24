# Tareas — HU-01.3 Inicio de sesión integrado con MFA

## Resumen
- Total de tareas: 3.
- Capas afectadas: Frontend.
- Archivos a crear: 4.
- Archivos a modificar: 5.
- Estimación total: 3-6 horas (0.4-0.75 días laborables).
- Validación PO: aprobada en sesión el 2026-10-23; no se modificó `spec.md`.
- Backend: se reutilizan endpoints y servicios existentes de HU-00.5; no se proponen cambios de API/persistencia.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP001-HU-01.3-T02 |
| CA-2 | EP001-HU-01.3-T02 |
| CA-3 | EP001-HU-01.3-T02 |
| CA-4 | EP001-HU-01.3-T02 |
| CA-5 | EP001-HU-01.3-T01, EP001-HU-01.3-T02 |
| CA-6 | EP001-HU-01.3-T03 |
| CA-7 | EP001-HU-01.3-T02, EP001-HU-01.3-T03 |
| CA-8 | EP001-HU-01.3-T02 |

## Tabla de contenidos
- [Frontend](#frontend)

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