# HU-03.10 — Ajustar ancho de páginas a proporción 20-60-20

## Resumen
- Total de tareas: 1
- Capas afectadas: Frontend
- Archivos a crear: 0
- Archivos a modificar: 1
- Estimación total: 1-2 horas

## Advertencias de contexto
- Consultados: `.github/copilot-instructions.md`, `.github/context/coding-standards.md`, `.github/context/architecture.md`, la spec de esta HU y las tareas de HU-03.7 y HU-03.9.
- No existen guías frontend específicas bajo `.github/context/`; la planificación frontend se basa en los componentes y estilos existentes.
- Se confirmó en `mycroft.client/src/App.tsx` que `/login` y `/register` utilizan vistas distintas de `PublicHomePage` y que las páginas privadas se renderizan dentro de `PrivateAppLayout`.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.10-T01 |
| CA-2 | EP003-HU03.10-T01 |
| CA-3 | EP003-HU03.10-T01 |
| CA-4 | EP003-HU03.10-T01 |
| CA-5 | EP003-HU03.10-T01 |
| CA-6 | EP003-HU03.10-T01 |

## Tabla de contenidos
- [Frontend](#frontend)

## Frontend

### [EP003-HU03.10-T01] [Refactorización] Aplicar ancho 20-60-20 en pantallas grandes

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.css`

**Descripción**:
Actualizar las reglas de ancho de los selectores `#root:has(.public-home)` y `#root:has(.private-app)` en `App.css`, que controlan el ancho real de ambos contenedores. El `#root` debe medir el 60% del viewport y quedar centrado únicamente cuando tanto el ancho supere 1366 px como la altura supere 768 px. Mantener el 100% cuando el ancho sea igual o inferior a 1366 px y el 80% cuando el ancho supere 1366 px pero la altura sea igual o inferior a 768 px. No asignar el 60% a los shells internos, pues su ancho es relativo al `#root`. Limitar el cambio al ancho: no añadir columnas laterales con contenido ni alterar rutas, permisos, datos, contratos o interacciones. Excluir `/login` y `/register`, y conservar en las vistas privadas de EP002 los colores, marca/logos, estilos y fuentes de la Home pública.

**Criterios de aceptación**:
- [ ] Si `viewport.width > 1366 px` y `viewport.height > 768 px`, `/` y las páginas privadas incluidas usan un contenedor centrado de 60% de ancho, con 20% libre a cada lado y sin contenido lateral añadido.
- [ ] Si `viewport.width <= 1366 px`, se conserva el ancho del 100%; si `viewport.width > 1366 px` y `viewport.height <= 768 px`, se conserva el ancho del 80%.
- [ ] `/login` y `/register` mantienen su ancho, apariencia y comportamiento actuales.
- [ ] Solo se modifica el ancho; rutas, permisos, datos, contratos e interacciones funcionales permanecen iguales.
- [ ] La identidad visual privada de EP002 sigue la referencia vigente de `PublicHomePage.css` y `PublicHomePage.tsx`; no se introducen cambios visuales ajenos al ancho solicitado.
- [ ] La inspección visual manual confirma 60% en 1600×900, 80% en 1600×768, 100% en 1366×900 y 100% en un viewport móvil (por ejemplo, 390×844).
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.10-ajuste-ancho-20-60-20/spec.md`
- `mycroft.client/src/App.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.css`
- `mycroft.client/src/layouts/PrivateAppLayout.tsx`
- `mycroft.client/src/App.tsx`