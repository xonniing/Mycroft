# HU-04.5 — Cambiar el literal de navegación «Calendario» por «Board»

## Resumen
- Total de tareas: 1
- Capas afectadas: Frontend
- Archivos a crear: 0
- Archivos a modificar: 3
- Estimación total: 1-2 horas

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP04-HU04.5-T01 |
| CA-2 | EP04-HU04.5-T01 |
| CA-3 | EP04-HU04.5-T01 |
| CA-4 | EP04-HU04.5-T01 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Frontend

### [EP04-HU04.5-T01] [Refactorización] Cambiar el literal de navegación del calendario a «Board»

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Estado**: Completada  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.tsx`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`

**Descripción**:
Cambiar únicamente el `label` del elemento de navegación cuyo destino es `/calendar`, de «Calendario» a «Board». Extender la suite existente para comprobar que la opción muestra «Board», que «Calendario» deja de aparecer como literal de esa opción y que seleccionarla conserva la navegación a `/calendar`. No cambiar rutas, nombres de componentes o identificadores internos, permisos, contenido de la página ni ninguna otra conducta.

**Criterios de aceptación**:
- [x] La navegación privada muestra «Board» en la opción cuyo `href` es `/calendar`, y no muestra «Calendario» como nombre de esa opción.
- [x] Las pruebas de navegación y del shell autenticado verifican que «Board» mantiene la ruta `/calendar` y que el encabezado de la página conserva «Calendario».
- [x] El cambio queda limitado al literal visible de navegación; se conservan `/calendar`, permisos, contenido del calendario y demás opciones y comportamiento.
- [x] `npm run test --prefix mycroft.client` pasa.
- [x] `npm run build --prefix mycroft.client` pasa.
- [x] `npm run lint --prefix mycroft.client` pasa.

**Contexto a leer**:
- `.github/copilot-instructions.md`
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.5-etiqueta-board/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/layouts/PrivateNavigation.tsx`
- `mycroft.client/src/layouts/PrivateNavigation.test.tsx`
- `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`

## Advertencias
- No existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; seguir la estructura y los patrones observados en la navegación y su suite existente, además de las convenciones generales disponibles.
- `.github/context/dependency-injection.md` tampoco existe y no es aplicable a este cambio de presentación frontend.