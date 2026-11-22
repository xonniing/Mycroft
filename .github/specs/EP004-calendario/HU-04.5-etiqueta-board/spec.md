# Especificación Funcional

## Metadata

- **Épica**: EP004 — Calendario
- **Fuente**: Requerimiento textual del PO y aclaración de ubicación proporcionada en esta solicitud
- **Fecha**: 2026-11-22
- **Estado**: Validada por el PO (2026-11-22)

---

## HU-04.5 — Cambiar el literal de navegación «Calendario» por «Board»

### Descripción

> Como persona usuaria, quiero que la opción de navegación del calendario muestre «Board» para identificarla con el literal solicitado.

### Precondiciones

- N/A: esta HU solo modifica el texto visible de una opción de navegación existente.

### Flujo Principal

1. La persona usuaria consulta la navegación que contiene la opción del calendario.
2. El sistema muestra «Board» como literal visible de la opción que conserva el destino `/calendar`.
3. Al seleccionar esa opción, la persona usuaria continúa accediendo a la misma ruta y página del calendario.

### Flujos Alternativos

- N/A: el requerimiento solo solicita sustituir el literal visible de navegación.

### Flujos de Error

- N/A: el cambio de literal no introduce flujos de error ni modifica el manejo existente.

### Criterios de Aceptación

- [ ] CA-1: En la navegación privada, la opción cuyo literal visible actual es «Calendario» muestra «Board».
- [ ] CA-2: La opción conserva el destino `/calendar`; seleccionarla mantiene la navegación a esa ruta.
- [ ] CA-3: El alcance se limita al literal visible de la opción de navegación identificada en `mycroft.client/src/layouts/PrivateNavigation.tsx`; no se renombra el módulo, la ruta, el componente ni identificadores internos.
- [ ] CA-4: El contenido de la página del calendario, los permisos y el resto del comportamiento permanecen sin cambios.

### Mockups / Referencias Visuales

> No se proporcionó mockup. La referencia es la opción de navegación existente identificada por el PO: `{ to: '/calendar', label: 'Calendario', end: true }`.

### Dependencias

- **Depende de**: Ninguna.
- **Bloqueada por**: Ninguna.

### Notas del PO

> Requerimiento: «hay que hacer un pequeño fix; puede ir en cualquier épica y la siguiente HU debe cambiar el literal ‘Calendario’ por ‘Board’». El PO autorizó ubicarla en la siguiente HU de EP004, después de HU-04.4: HU-04.5. La inspección local confirmó que la única coincidencia exacta como literal visible es `{ to: '/calendar', label: 'Calendario', end: true }` en `mycroft.client/src/layouts/PrivateNavigation.tsx`. El alcance es únicamente ese texto de navegación; se preservan la ruta `/calendar`, el componente y los identificadores internos, el contenido de la página, los permisos y el comportamiento. No se renombra el módulo, las rutas ni los términos internos de código.
>
> El PO aprobó esta especificación el 2026-11-22.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-04.5 | El literal objetivo y el elemento de navegación están identificados; el alcance funcional está delimitado. | Ninguna detectada |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-04.5 | No se identifica información funcional faltante para especificar el cambio solicitado. | Ninguno |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | No se identifica una pregunta funcional pendiente a partir del requerimiento y las aclaraciones de alcance proporcionadas. | — |
