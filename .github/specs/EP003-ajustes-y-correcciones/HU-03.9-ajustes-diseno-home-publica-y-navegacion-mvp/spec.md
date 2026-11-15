# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y captura visual compartida el 2026-11-15
- **Fecha**: 2026-11-15
- **Estado**: Validada por el PO (2026-11-15)

---

## HU-03.9 — Ajustes tipográficos y de diseño de la Home pública

### Descripción

> Como persona usuaria de Mycroft, quiero que aumente la tipografía general y que se corrija la alineación visual de la Home pública, para consultar la plataforma con mayor claridad sin cambiar los anchos actuales.

### Precondiciones

- [ ] La Home pública está disponible.
- [ ] La navegación privada está disponible.
- [ ] La web de Mycroft está disponible.

### Flujo Principal

1. La persona usuaria abre Mycroft en cualquiera de las páginas incluidas.
2. Toda la tipografía de Mycroft aumenta 2 px respecto a su tamaño actual.
3. En la Home pública, el bloque «Una estructura para avanzar» queda alineado correctamente en pantallas anchas, sin cambiar el ancho actual de la página o sus contenedores.
4. El contenido del footer se presenta centrado verticalmente en el espacio del footer, no pegado a su parte superior.

### Flujos Alternativos

**FA-1: Viewport estrecho o móvil**
1. La persona usuaria abre la web en un viewport estrecho o móvil.
2. La tipografía aumenta también en móvil y la composición conserva legibilidad, sin solapamientos ni desbordamientos.

### Flujos de Error

- No se definen flujos de error funcionales nuevos; esta solicitud describe cambios de presentación y navegación.

### Criterios de Aceptación

- [ ] CA-1: Toda la tipografía de Mycroft aumenta 2 px respecto a su tamaño actual, incluidas las páginas públicas, login, registro y vistas privadas.
- [ ] CA-2: En la Home pública, el bloque «Una estructura para avanzar» queda alineado correctamente en pantallas anchas y conserva su contenido.
- [ ] CA-3: Los elementos del footer (marca, copyright y lema) quedan centrados verticalmente en el espacio del footer, en lugar de quedar cerca de su borde superior.
- [ ] CA-4: El aumento tipográfico y los ajustes visuales no provocan solapamientos ni desbordamientos en viewports estrechos o móviles.
- [ ] CA-5: Se conservan las reglas de ancho y contenedores establecidas en HU-03.7; esta HU no cambia el ancho de la web ni de sus páginas.
- [ ] CA-6: Los cambios no alteran rutas, permisos ni interacciones funcionales existentes.

### Mockups / Referencias Visuales

> Captura adjunta por el PO el 2026-11-15. El círculo rojo identifica el bloque «Una estructura para avanzar» de la Home pública; la flecha señala el espacio inferior al contenido del footer.

### Dependencias

- **Relacionado con**: HU-03.7 — ajustes de ancho de páginas.
- **Bloqueada por**: Ninguna para tipografía y presentación. La decisión sobre el menú Calendario se pospone fuera de esta HU.

### Notas del PO

> Toda la tipografía de Mycroft debe aumentar 2 px. El ancho actual de la web y de sus contenedores debe permanecer igual. En la Home pública, el bloque señalado debe quedar alineado correctamente; el contenido del footer debe quedar en el centro y no tan arriba. El menú Calendario permanece visible; su implementación se traslada a otra épica.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.9 | La permanencia del menú Calendario se aclaró: sigue visible y la implementación de la funcionalidad se traslada a otra épica. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-03.9 | La captura señala el estado actual, pero no proporciona un viewport de referencia ni medidas exactas de alineación. | 🟡 Menor |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | El menú Calendario permanece visible; su implementación se abordará en otra épica. | 2026-11-15 |