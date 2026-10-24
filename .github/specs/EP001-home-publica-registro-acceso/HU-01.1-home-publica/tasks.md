# Tareas — HU-01.1 Home pública de Mycroft

## Resumen
- Total de tareas: 2.
- Capas afectadas: Frontend.
- Archivos a crear: 3.
- Archivos a modificar: 4.
- Estimación total: 2-4 horas (0.25-0.5 días laborables).
- Validación PO: spec aprobada el 2026-10-23; dirección visual Azure/pastel confirmada y registrada en `spec.md` el 2026-10-24.
- Conteo: se modifican 4 archivos preexistentes y se crean 3; `PublicHomePage.tsx` se crea en T01 y se amplía en T02.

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
| FE-1 | EP001-HU-01.1-T02 |

## Tabla de contenidos
- [Frontend](#frontend)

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
Crear la landing pública en español con una presentación breve del producto, capacidades disponibles y sección de seguridad. Añadir CTA a `/register` y `/login`, usando una composición abierta, moderna y amigable con azul Azure y neutros, y tipografía sans serif de sistema con jerarquía clara, sin replicar la interfaz de Notion. Mantener la misma marca M en header y footer; centrar las acciones del hero, el bloque de capacidades y el contenido de seguridad; eliminar el pie «UN MISMO HILO DE TRABAJO», el rótulo/sello/CTA de la sección de seguridad y el acento amarillo del logo. El footer muestra el copyright con año vigente; mantener pendientes los enlaces legales hasta disponer de destinos aprobados. No presentar como disponibles flujos que todavía no estén implementados. Mantener el layout usable en móvil y escritorio.

**Criterios de aceptación**:
- [ ] Se presenta el producto y un resumen breve de capacidades/seguridad en español.
- [ ] Los CTA navegan a `/register` y `/login` sin llamadas API desde el componente.
- [ ] Si el registro aún no está disponible, `/register` lo indica claramente y no simula un alta satisfactoria; si el servicio de login falla, se informa del error sin simular autenticación.
- [ ] No se añaden enlaces legales/contacto ni afirmaciones de funcionalidades no disponibles.
- [ ] La composición funciona en móvil y escritorio sin desbordamiento horizontal y sigue la dirección visual Azure/neutra/pastel aprobada por el PO, con tipografía sans serif de sistema inspirada en la legibilidad de Notion.
- [ ] Header y footer muestran la misma marca M; el contenido restante de seguridad queda centrado, sin rótulo, icono ni CTA.
- [ ] Las acciones del hero y el bloque de capacidades están centrados; no se muestra el texto «UN MISMO HILO DE TRABAJO» ni el punto amarillo del logo.
- [ ] El footer muestra el copyright con el año vigente; no se añaden enlaces legales sin destinos aprobados.
- [ ] Vitest verifica contenido y destinos de los CTA.
- [ ] Vitest verifica el estado de registro no disponible y el regreso a la Home.
- [ ] Vitest verifica un error genérico de login al no estar disponible el servicio.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

---

**Advertencia de contexto**: no existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se aplican las convenciones disponibles y la estructura feature-based definida en las instrucciones.