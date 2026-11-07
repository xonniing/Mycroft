# HU-02.1 — Shell y navegación privada

## Resumen
- Total de tareas: 4
- Capas afectadas: Frontend
- Archivos a crear: 7
- Archivos a modificar: 2
- Estimación total: 4-8 horas
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; existe `.github/context/database/` con diccionarios modulares. Usar `architecture.md`, `coding-standards.md` y el código frontend como autoridad.
- Pregunta abierta: el PO aún no ha definido un criterio visual/breakpoint verificable para CA-8; no inventar breakpoints ni mockups.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.1-T02 |
| CA-2 | EP02-HU02.1-T01, EP02-HU02.1-T02, EP02-HU02.1-T03, EP02-HU02.1-T04 |
| CA-3 | EP02-HU02.1-T04 |
| CA-4, CA-5 | EP02-HU02.1-T03 |
| CA-6 | EP02-HU02.1-T01 |
| CA-7 | EP02-HU02.1-T02; la acción y su lógica se implementan en HU-02.3 |
| CA-8 | EP02-HU02.1-T04; aceptación visual final sujeta a criterio PO |

## Tabla de contenidos
- [Frontend](#frontend)

## Frontend

### [EP02-HU02.1-T01] [Refactorización] Montar rutas privadas bajo layout autenticado

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: HU-01.3/HU-01.8 y HU-00.5 T17/T18; aceptación del PO para EP02 registrada el 2026-11-06
**Criterios de aceptación cubiertos**: CA-2, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Crear: `mycroft.client/src/layouts/PrivateAppLayout.tsx`

**Descripción**:
Reemplazar la ruta privada provisional como destino final por un layout autenticado compartido para `/dashboard`, `/tasks`, `/calendar`, `/time-tracking` y `/profile`. Conservar el comportamiento de redirección al login cuando no existe sesión. No mover ni duplicar `AuthSessionProvider`.

**Criterios de aceptación**:
- [ ] Todas las rutas privadas se renderizan dentro del layout autenticado.
- [ ] Una sesión ausente redirige a `/login` sin montar el contenido privado.
- [ ] La navegación pública y las redirecciones de `/` y `/login` siguen respetando el estado de sesión.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/shared/auth/AuthSessionContext.ts`

### [EP02-HU02.1-T02] [Creación] Implementar navegación del workspace

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/layouts/PrivateNavigation.tsx`
- Crear: `mycroft.client/src/layouts/PrivateNavigation.css`
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.tsx`

**Descripción**:
Agregar Home, Tareas, Calendario y Control horario en el orden aprobado, con ruta y estado activo accesibles. Reservar en el layout la posición de la acción global Nueva tarea, cuya implementación pertenece a HU-02.3.

**Criterios de aceptación**:
- [ ] Los destinos son `/dashboard`, `/tasks`, `/calendar` y `/time-tracking`, en ese orden.
- [ ] La ruta actual queda identificada visualmente y mediante semántica accesible.
- [ ] El layout deja disponible el punto de integración de Nueva tarea sin duplicar su estado o comportamiento.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

### [EP02-HU02.1-T03] [Refactorización] Conectar menú de usuario y cierre de sesión

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01  
**Criterios de aceptación cubiertos**: CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/layouts/UserMenu.tsx`
- Crear: `mycroft.client/src/layouts/UserMenu.css`
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.tsx`

**Descripción**:
Implementar el control de usuario con acceso a `/profile` y cierre de sesión. Reutilizar `useAuthSession().logout`; no persistir ni duplicar el token.

**Criterios de aceptación**:
- [ ] El botón de usuario tiene nombre accesible y abre/cierra su menú de forma utilizable con teclado.
- [ ] El menú ofrece navegación a `/profile` y Cerrar sesión.
- [ ] Cerrar sesión elimina la sesión en memoria y navega a `/login`.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `mycroft.client/src/shared/auth/AuthSessionContext.ts`

### [EP02-HU02.1-T04] [Creación] Añadir páginas provisionales privadas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T01, EP02-HU02.1-T02  
**Criterios de aceptación cubiertos**: CA-3, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/calendar/components/CalendarPlaceholderPage.tsx`
- Crear: `mycroft.client/src/features/timeTracking/components/TimeTrackingPlaceholderPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`

**Descripción**:
Implementar los destinos `/calendar` y `/time-tracking` como páginas privadas que muestran «Próximamente» y conservan el layout. Mantener textos de interfaz en español y dirección visual existente; no inventar breakpoints ni criterio visual no aprobado por el PO.

**Criterios de aceptación**:
- [ ] Ambas rutas muestran el estado provisional dentro del shell autenticado.
- [ ] No presentan datos funcionales simulados.
- [ ] La verificación de CA-8 usa el criterio visual que apruebe el PO; no se fijan breakpoints o mockups por inferencia.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `mycroft.client/src/App.tsx`
- Advertencia: `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen; usar el código y `coding-standards.md`.
