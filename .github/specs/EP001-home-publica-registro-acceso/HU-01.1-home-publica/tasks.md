# Tareas — HU-01.1 Home pública de Mycroft

## Resumen
- Total de tareas: 3.
- Capas afectadas: Frontend, Mycroft.Server y configuración de desarrollo.
- Archivos a crear: 3.
- Archivos a modificar: 6.
- Archivos a eliminar: 3.
- Estimación total: 3-6 horas (0.375-0.75 días laborables).
- Validación PO: spec aprobada el 2026-10-23; dirección visual Azure/pastel confirmada y registrada en `spec.md` el 2026-10-24.
- Conteo: se modifican 6 archivos preexistentes, se crean 3 y se eliminan 3; `PublicHomePage.tsx` se crea en T01 y se amplía en T02.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP001-HU-01.1-T01, EP001-HU-01.1-T02 |
| CA-2 | EP001-HU-01.1-T02 |
| CA-3 | EP001-HU-01.1-T02 |
| CA-4 | EP001-HU-01.1-T02 |
| CA-5 | EP001-HU-01.1-T02 |
| CA-6 | EP001-HU-01.1-T01 |
| CA-7 | EP001-HU-01.1-T01 |
| CA-8 | EP001-HU-01.1-T03 |
| CA-9 | EP001-HU-01.1-T02 |
| CA-10 | EP001-HU-01.1-T02 |
| FE-1 | EP001-HU-01.1-T02 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Configuración de desarrollo](#configuración-de-desarrollo)

## Frontend

### [EP001-HU-01.1-T01] [Configuración] Añadir routing SPA para la Home pública

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/package.json`
- Modificar: `mycroft.client/package-lock.json`
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/App.css`
- Crear: `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

**Descripción**:
Instalar React Router, que no está actualmente en `package.json`, y sustituir el render directo de `AuthPage` por rutas SPA. Mapear `/` a `PublicHomePage`; ajustar el contenedor global para que la Home use el viewport completo sin alterar el layout de autenticación. Dejar el punto de extensión para que HU-01.2 añada `/register` y HU-01.3 añada `/login` y `/dashboard`. El backend ya sirve `wwwroot` y tiene `MapFallbackToFile("/index.html")`; no duplicar esa configuración.

**Criterios de aceptación**:
- [ ] React Router queda instalado y el lockfile actualizado.
- [ ] La ruta `/` renderiza la página pública sin requerir sesión.
- [ ] Las rutas futuras se pueden añadir sin reemplazar el router ni duplicar `BrowserRouter`.
- [ ] La navegación directa/recarga de `/` sirve la SPA con la configuración de fallback existente.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/App.tsx`
- `Mycroft.Server/Program.cs`

### [EP001-HU-01.1-T02] [Creación] Construir la página pública de Mycroft

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.1-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, FE-1  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- Crear: `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- Crear: `mycroft.client/src/features/publicHome/components/PublicHomePage.test.tsx`

**Descripción**:
Crear la landing pública en español con una presentación breve del producto, capacidades disponibles y sección de seguridad. Añadir CTA a `/register` y `/login`, usando una composición abierta, moderna y amigable con azul Azure y neutros, y tipografía sans serif de sistema con jerarquía clara, sin replicar la interfaz de Notion. Mantener la misma marca M en header y footer; centrar las acciones del hero, el bloque de capacidades y el contenido de seguridad; eliminar el pie «UN MISMO HILO DE TRABAJO», el rótulo/sello/CTA de la sección de seguridad y el acento amarillo del logo. El footer muestra el copyright con año vigente; mantener pendientes los enlaces legales hasta disponer de destinos aprobados. No presentar como disponibles flujos que todavía no estén implementados. La Home debe ocupar al menos el alto completo del viewport y permitir scroll vertical si el contenido excede ese alto, sin descontar una cantidad fija del viewport. Solo en la Home pública de `/`, los enlaces de registro e inicio de sesión abren la ruta en una pestaña nueva y conservan la Home en la pestaña original; los enlaces de intercambio entre formularios de acceso no forman parte de este cambio. Mantener el layout usable en móvil y escritorio.

**Criterios de aceptación**:
- [ ] Se presenta el producto y un resumen breve de capacidades/seguridad en español.
- [ ] En `/`, las acciones de registro e inicio de sesión abren respectivamente `/register` y `/login` en una pestaña nueva (`target="_blank"` con `rel="noopener noreferrer"`); la pestaña original conserva la Home.
- [ ] Si el registro aún no está disponible, `/register` lo indica claramente y no simula un alta satisfactoria; si el servicio de login falla, se informa del error sin simular autenticación.
- [ ] No se añaden enlaces legales/contacto ni afirmaciones de funcionalidades no disponibles.
- [ ] La composición funciona en móvil y escritorio sin desbordamiento horizontal y sigue la dirección visual Azure/neutra/pastel aprobada por el PO, con tipografía sans serif de sistema inspirada en la legibilidad de Notion.
- [ ] Header y footer muestran la misma marca M; el contenido restante de seguridad queda centrado, sin rótulo, icono ni CTA.
- [ ] Las acciones del hero y el bloque de capacidades están centrados; no se muestra el texto «UN MISMO HILO DE TRABAJO» ni el punto amarillo del logo.
- [ ] El footer muestra el copyright con el año vigente; no se añaden enlaces legales sin destinos aprobados.
- [ ] La Home tiene una altura mínima de `100svh` sin restar una altura arbitraria; cuando el contenido supera el viewport, la página permite desplazamiento vertical.
- [ ] Vitest verifica contenido, destinos, apertura en nueva pestaña y los atributos seguros de los CTA de la Home; activar un CTA no reemplaza la ruta de la pestaña original.
- [ ] Vitest verifica el estado de registro no disponible y el regreso a la Home.
- [ ] Vitest verifica un error genérico de login al no estar disponible el servicio.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.
- [ ] La verificación en navegador confirma el alto completo y el scroll vertical en viewports móvil y escritorio.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

## Configuración de desarrollo

### [EP001-HU-01.1-T03] [Configuración] Abrir la Home pública desde los perfiles de desarrollo

**Capa**: Mycroft.Server / Frontend (configuración de desarrollo)  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.1-T01, EP001-HU-01.1-T02  
**Criterios de aceptación cubiertos**: CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Properties/launchSettings.json`
- Modificar: `mycroft.client/vite.config.ts`
- Eliminar: `Mycroft.Server/Controllers/WeatherForecastController.cs`
- Eliminar: `Mycroft.Server/WeatherForecast.cs`
- Eliminar: `Mycroft.Server/Mycroft.Server.http`

**Descripción**:
Configurar los perfiles `http` y `https` para abrir el navegador en `/` al iniciar en desarrollo. Retirar el endpoint y modelo WeatherForecast de plantilla, la petición de ejemplo del archivo `.http` y el proxy obsoleto `^/weatherforecast` de Vite. Conservar intacto el proxy `^/api`. El backend ya configura `UseDefaultFiles`, `UseStaticFiles` y `MapFallbackToFile("/index.html").AllowAnonymous()`; no duplicar ni modificar ese fallback salvo que la validación revele que no sirve la SPA. No crear pruebas de integración nuevas: el inicio del perfil y la resolución de la Home requieren comprobación HTTP/manual.

**Criterios de aceptación**:
- [ ] Los perfiles `http` y `https` habilitan la apertura del navegador y establecen `/` como URL inicial.
- [ ] Se eliminan el controlador y modelo WeatherForecast de plantilla y la petición de ejemplo contenida en `Mycroft.Server.http`.
- [ ] Vite ya no configura el proxy `^/weatherforecast` y conserva el proxy `^/api` sin cambios.
- [ ] Se conserva el fallback SPA existente; al iniciar con cada perfil de desarrollo, la solicitud HTTP a `/` sirve `index.html` y el navegador muestra la Home pública de T01/T02. Una recarga directa en `/` continúa mostrando la Home.
- [ ] `dotnet build Mycroft.slnx` y `dotnet test Mycroft.slnx` terminan sin errores; `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client` terminan sin errores.
- [ ] La comprobación del perfil de inicio y del renderizado de la Home queda documentada como verificación manual HTTP/navegador; no se atribuye a una prueba de integración inexistente.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `Mycroft.Server/Properties/launchSettings.json`
- `Mycroft.Server/Program.cs`
- `Mycroft.Server/Controllers/WeatherForecastController.cs`
- `Mycroft.Server/WeatherForecast.cs`
- `Mycroft.Server/Mycroft.Server.http`
- `mycroft.client/vite.config.ts`

---

**Advertencia de contexto**: no existen `.github/context/frontend-architecture.md`, `.github/context/frontend-standards.md`, `.github/context/dependency-injection.md` ni un archivo individual `.github/context/database.md`; sí existen documentos de base de datos bajo `.github/context/database/`. Los contextos frontend ausentes se suplen con las convenciones disponibles y la estructura feature-based de las instrucciones; DI y base de datos no aplican a esta tarea.