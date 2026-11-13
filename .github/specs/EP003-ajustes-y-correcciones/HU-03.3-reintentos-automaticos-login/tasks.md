# HU-03.3 — Reintentos automáticos limitados en el login

## Resumen
- Total de tareas: 2
- Capas afectadas: Frontend
- Archivos a crear: 0
- Archivos a modificar: 4
- Estimación total: 2-4 horas (0.25-0.5 días)
- Alcance: cliente frontend; sin cambios de API, contrato, persistencia, rutas ni diseño visual.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU-03.3-T01 |
| CA-2 | EP003-HU-03.3-T01 |
| CA-3 | EP003-HU-03.3-T01 |
| CA-4 | EP003-HU-03.3-T01 |
| CA-5 | EP003-HU-03.3-T01 |
| CA-6 | EP003-HU-03.3-T01 |
| CA-7 | EP003-HU-03.3-T02 |
| CA-8 | EP003-HU-03.3-T02 |
| CA-9 | EP003-HU-03.3-T01, EP003-HU-03.3-T02 |
| CA-10 | EP003-HU-03.3-T01 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Advertencias y riesgos](#advertencias-y-riesgos)

## Frontend

### [EP003-HU-03.3-T01] [Refactorización] Añadir reintentos limitados al servicio de login

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/services/identityApi.ts`
- Modificar: `mycroft.client/src/features/auth/services/identityApi.test.ts`

**Descripción**:
Extender la llamada de login existente para ejecutar un máximo de tres intentos totales por invocación. Cada intento conserva el timeout actual de 15 segundos; esperar 1 segundo antes del segundo intento y 2 segundos antes del tercero. Reintentar exclusivamente fallos de red, timeout y respuestas HTTP 5xx. No reintentar respuestas 4xx, incluido 401, ni otros resultados no reintentables; preservar para 401 el mensaje `Usuario no autorizado` y el mensaje genérico recuperable existente al agotar fallos reintentables. Una respuesta de login válida termina el ciclo inmediatamente. Cada nueva invocación manual inicia un ciclo independiente. No cambiar endpoint, payload, contrato ni persistencia.

La política debe basarse en errores de transporte/timeout identificados por `statusCode: 0` y respuestas HTTP 500-599. Asegurar que `statusCode: 0` solo se asigne a fallos de transporte o aborto por timeout; los errores HTTP deben conservar su status real y los errores de respuesta no reintentables no deben convertirse en fallos de transporte.

**Criterios de aceptación**:
- [ ] Los tests del servicio comprueban máximo de tres intentos, timeout de 15 segundos por intento y esperas de 1 y 2 segundos con temporizadores controlados.
- [ ] Los tests comprueban que solo fallos de transporte/timeout (`statusCode: 0`) y HTTP 500-599 provocan otro intento; 4xx incluido 401 no se reintenta y conserva su mensaje existente.
- [ ] Los tests comprueban que una respuesta válida detiene el ciclo y que agotar los intentos rechaza con el error genérico recuperable existente.
- [ ] Los tests comprueban que una respuesta 2xx con JSON inválido y cualquier otro error no clasificado como transporte/timeout no se reintentan.
- [ ] Al agotar tres timeouts, el tiempo nominal total hasta el error final es 48 segundos; los errores que concluyen antes pueden acortar el ciclo.
- [ ] Una nueva invocación de `identityApi.login` comienza un ciclo nuevo; no se modifican endpoint, payload ni contrato.
- [ ] `npm run test --prefix mycroft.client -- src/features/auth/services/identityApi.test.ts` pasa.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/context/architecture.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.3-reintentos-automaticos-login/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/docs/functional-requirement/RF01_Identity_Access.md`
- `mycroft.client/src/features/auth/services/identityApi.ts`
- `mycroft.client/src/features/auth/services/identityApi.test.ts`

### [EP003-HU-03.3-T02] [Refactorización] Verificar la recuperación de la pantalla tras agotar reintentos

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU-03.3-T01  
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.test.ts`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

**Descripción**:
Extender los tests existentes para validar el resultado terminal que entrega `identityApi.login` cuando agota su ciclo: el hook finaliza el estado pendiente, no crea sesión y expone el error genérico recuperable; la página conserva las credenciales, mantiene el formulario disponible y no navega al dashboard. Verificar que un nuevo envío manual inicia otra invocación del servicio y que la sesión y navegación solo ocurren si esa invocación devuelve una respuesta válida. La inspección del código actual indica que `useAuthFlow.ts` y `AuthPage.tsx` ya respetan estas condiciones; no se prevé modificarlos salvo que los tests demuestren un incumplimiento.

**Criterios de aceptación**:
- [ ] El test del hook confirma que el error terminal deja `isPending` en `false`, no establece token y expone el error recuperable.
- [ ] El test de la página confirma que mientras la promesa del servicio representa un ciclo de reintentos pendiente, el indicador de carga permanece activo, el botón sigue deshabilitado y no hay sesión ni navegación.
- [ ] El test de la página confirma que tras el error terminal permanecen las credenciales, el botón de envío vuelve a estar habilitado, la ruta sigue en `/login` y no hay sesión activa.
- [ ] El test confirma que el envío manual posterior llama de nuevo al servicio y que solo una respuesta válida crea sesión y navega a `/dashboard`.
- [ ] Se reutilizan los archivos de tests existentes; no se crean archivos de test nuevos ni se altera la interfaz visual.
- [ ] Los tests focalizados de `useAuthFlow.test.ts` y `AuthPage.test.tsx` pasan.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/context/architecture.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.3-reintentos-automaticos-login/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.test.ts`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

## Advertencias y riesgos

- **Contextos ausentes**: no existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Existe `.github/context/database/` con documentos por módulo; no es necesario para esta tarea frontend. Se aplican los contextos disponibles y la estructura feature-based existente.
- **Estado SDD**: `spec.md` está aprobada. El informe de Clarifier confirma cero bloqueantes; atender sus advertencias de clasificación de errores y cobertura de estado pendiente durante la implementación.
- **Discrepancia técnica a resolver si se considera normativa**: RF01 §3.1 describe `useMutation` de TanStack Query y errores mediante Toast, mientras el flujo actual señalado por la HU usa `identityApi`, `useAuthFlow` y un mensaje accesible en la página. Esta descomposición sigue el flujo existente y el alcance explícito de HU-03.3; no introduce cambio de patrón ni de UI.
- **Sin ambigüedades funcionales pendientes**: número de intentos, timeout, categorías reintentables, esperas, recuperación y condiciones de sesión están definidos en la spec aprobada.
