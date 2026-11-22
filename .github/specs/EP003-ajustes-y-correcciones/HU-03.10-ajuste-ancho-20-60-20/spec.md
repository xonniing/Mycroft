# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y aclaraciones confirmadas el 2026-11-22
- **Fecha**: 2026-11-22
- **Estado**: Validada

---

## HU-03.10 — Ajustar ancho de páginas a proporción 20-60-20

### Descripción

> Como persona usuaria de Mycroft, quiero que las páginas tengan un contenedor central equivalente al 60% del viewport en pantallas grandes, para disponer de una composición centrada con márgenes laterales equilibrados.

### Precondiciones

- [ ] La Home pública y las páginas privadas incluidas en HU-03.7 están disponibles.
- [ ] Las reglas de ancho de HU-03.7 están implementadas o disponibles para conservarse fuera del nuevo breakpoint.

### Flujo Principal

1. La persona usuaria abre la Home pública (`/`) o una página privada incluida en el alcance.
2. Si el viewport mide más de 1366 px de ancho y más de 768 px de alto, la página presenta su contenedor principal centrado, con un ancho del 60% del viewport y un espacio equivalente al 20% a cada lado.
3. Si no se cumplen ambas condiciones, la página conserva las reglas de ancho establecidas en HU-03.7.

### Flujos Alternativos

**FA-1: Viewport fuera del breakpoint**
1. La persona usuaria abre una página incluida con un viewport de ancho igual o inferior a 1366 px, o de alto igual o inferior a 768 px.
2. La página conserva las reglas anteriores: 100% del viewport si el ancho es igual o inferior a 1366 px; 80% si el ancho supera 1366 px pero la altura es igual o inferior a 768 px.

**FA-2: Página de autenticación**
1. La persona usuaria abre `/login` o `/register`.
2. La página conserva su ancho, apariencia y comportamiento actuales.

### Flujos de Error

- No se definen flujos de error nuevos; esta solicitud modifica únicamente la presentación del ancho.

### Criterios de Aceptación

- [ ] CA-1: El alcance comprende la Home pública (`/`) y las páginas privadas incluidas en HU-03.7; `/login` y `/register` quedan excluidas.
- [ ] CA-2: Cuando `viewport.width > 1366 px` y `viewport.height > 768 px`, el contenedor principal de las páginas incluidas ocupa el 60% del ancho del viewport y queda centrado, dejando un espacio equivalente al 20% a cada lado. No se crean columnas laterales con contenido.
- [ ] CA-3: Cuando `viewport.width <= 1366 px` o `viewport.height <= 768 px`, se conservan las reglas de HU-03.7: 100% de ancho si `viewport.width <= 1366 px`, y 80% si `viewport.width > 1366 px` pero `viewport.height <= 768 px`.
- [ ] CA-4: `/login` y `/register` conservan su ancho, apariencia y comportamiento actuales.
- [ ] CA-5: El cambio no altera rutas, permisos, datos, contratos ni interacciones funcionales.
- [ ] CA-6: Las vistas privadas de EP002 conservan la identidad visual vigente de la Home pública según `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`; esta HU solo modifica el ancho indicado.

### Mockups / Referencias Visuales

> La proporción 20-60-20 significa un contenedor central del 60% del viewport y márgenes laterales del 20% cada uno, sin contenido adicional en columnas laterales. El cambio aplica únicamente cuando tanto el ancho como el alto del viewport superan sus respectivos umbrales.

### Dependencias

- **Relacionado con**: HU-03.7 — reglas originales de ancho; HU-03.9 — criterio de conservación de anchos.
- **Bloqueada por**: Ninguna.

### Notas del PO

> Esta HU actualiza la regla de ancho establecida en HU-03.7 y la regla de conservación de anchos de HU-03.9, exclusivamente para la Home pública y las páginas privadas incluidas en el alcance cuando el viewport supera simultáneamente 1366 px de ancho y 768 px de alto. En ese caso, el contenedor principal ocupa el 60% del viewport, con márgenes del 20% a cada lado. En el resto de viewports se mantienen las reglas anteriores. `/login` y `/register` no cambian.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.10 | El significado de 20-60-20, la condición del breakpoint y las páginas afectadas se aclararon con el solicitante el 2026-11-22. | Resueltas |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-03.10 | No se identifican gaps funcionales pendientes tras las aclaraciones. | — |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | Se confirma contenedor central del 60% con márgenes laterales del 20%; el cambio aplica solo cuando ancho > 1366 px y alto > 768 px, manteniendo el alcance de HU-03.7. | 2026-11-22 |