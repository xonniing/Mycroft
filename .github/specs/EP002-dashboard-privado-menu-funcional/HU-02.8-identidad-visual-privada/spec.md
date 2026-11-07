# Especificación — HU-02.8 Identidad visual de las vistas privadas

## Metadata

- **Épica**: EP002 — Dashboard privado y menú funcional
- **Fuente**: Solicitud y aclaraciones del PO en conversación, 2026-11-07
- **Fecha**: 2026-11-07
- **Estado**: Validada por el PO (2026-11-07)

---

## HU-02.8 — Alinear el diseño de la experiencia privada

### Descripción

> Como usuario autenticado de Mycroft, quiero que todas las vistas privadas de EP002 utilicen el diseño actual de la Home pública, para que la experiencia del producto se perciba como una sola plataforma.

### Actor principal

Usuario autenticado.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada.
- [ ] La sesión permite acceder a las secciones privadas disponibles para su cuenta.
- [ ] La Home pública actual está disponible como referencia visual normativa.

### Flujo Principal

1. El usuario inicia sesión y accede al área privada.
2. Navega entre todas las vistas pertenecientes a EP002.
3. Las vistas privadas presentan los colores, logos, estilos y fuentes del diseño existente en la Home pública.
4. El usuario conserva los flujos, contenidos, estados e interacciones funcionales propios de cada sección.

### Flujos Alternativos

**FA-1: Vista privada aún provisional**
1. El usuario abre una ruta privada cuya funcionalidad todavía está planificada.
2. El placeholder conserva el diseño visual de la Home pública, sin anticipar funcionalidad no implementada.

**FA-2: Estado de carga, vacío o error**
1. Una sección presenta un estado de carga, vacío o error.
2. El estado mantiene el diseño común y permite utilizar las acciones ya definidas para esa sección.

### Flujos de Error

**FE-1: La sesión no es válida**
1. El usuario intenta acceder a una ruta privada sin sesión válida.
2. Se conserva el comportamiento de autenticación existente y se presenta el acceso correspondiente.

### Criterios de Aceptación

- [ ] CA-1: Todas las vistas privadas de EP002 utilizan como referencia visual el diseño actual de la Home pública, incluidos colores, logos, estilos y fuentes.
- [ ] CA-2: La identidad visual se aplica al shell, a todas las vistas privadas existentes y a las vistas de EP002 que se implementen en el futuro, incluidos los placeholders.
- [ ] CA-3: La unificación visual no cambia rutas, permisos, contratos HTTP, datos, reglas de negocio ni flujos funcionales definidos por las HU existentes.
- [ ] CA-4: La presentación es utilizable en los viewports estándar de 360×640 y 1280×720 CSS px, sin solapamientos ni overflow horizontal.
- [ ] CA-5: La directriz de usar el diseño de la Home pública queda documentada en todos los archivos de agentes existentes y futuros bajo `.github/agents/`, y en todos los RF y RNF existentes y futuros.
- [ ] CA-6: Los cambios se verifican en todas las vistas privadas de EP002 incluidas en alcance, sin regresiones en las rutas públicas de login y Home.

### Mockups / Referencias Visuales

- Referencia normativa: `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.
- Referencia secundaria: `mycroft.client/src/features/auth/components/AuthLayout.css`.
- Vistas privadas actuales: `mycroft.client/src/layouts/` y `mycroft.client/src/features/`.

La referencia normativa indicada por el PO es el diseño que ya existe en la Home pública: colores, logos, estilos y fuentes. El login es una referencia secundaria; si difiere, prevalece la Home pública.

### Dependencias

- Depende de: validación formal PO de esta spec.
- Se relaciona con: HU-02.1 a HU-02.7, cuyas vistas y tareas definen las superficies privadas actuales y planificadas.
- Referencias: pantalla pública de EP001.

### Notas del PO

> Aclaraciones del PO (2026-11-07): la referencia es el diseño actual de la Home pública (colores, logos, estilos y fuentes); el alcance cubre todas las vistas privadas de EP02; la regla debe quedar en todos los agentes y todos los RF/RNF; para la comprobación responsive se usa el estándar existente del proyecto.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-02.8 | La Home pública es la referencia normativa visual; el login queda como referencia secundaria. | ✅ Resuelta por el PO (2026-11-07) |
| 2 | HU-02.8 | El alcance incluye todas las vistas privadas actuales y futuras de EP002, incluidos placeholders. | ✅ Resuelta por el PO (2026-11-07) |
| 3 | HU-02.8 | La regla debe incluirse en todos los agentes y todos los RF/RNF. | ✅ Resuelta por el PO (2026-11-07) |
| 4 | HU-02.8 | “El estándar” responsive se concreta con los viewports 360×640 y 1280×720 CSS px ya usados en la validación de HU-02.1. | ✅ Concretada con la evidencia existente (2026-11-07) |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-02.8 | No existe todavía una guía centralizada de diseño; la Home pública vigente se utilizará como referencia comprobable y el alcance documental cubre los archivos señalados por el PO. | 🟡 Menor |

## Preguntas para el PO

No quedan preguntas funcionales pendientes. El PO confirmó la validación de la spec el 2026-11-07.
