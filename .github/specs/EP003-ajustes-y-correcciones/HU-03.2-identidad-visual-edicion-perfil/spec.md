# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO en conversación y captura adjunta; HU-02.4 y HU-02.8
- **Fecha**: 2026-11-13
- **Estado**: Validada por el PO (2026-11-13)

---

## HU-03.2 — Alinear el diseño de edición del perfil

### Descripción

> Como usuario autenticado, quiero que la página de edición de mi perfil use la identidad visual del resto de la experiencia privada, para mantener una presentación coherente al gestionar mis datos.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y puede acceder a `/profile`.
- [ ] El perfil propio carga conforme al comportamiento definido por HU-02.4.
- [ ] La Home pública vigente está disponible como referencia visual normativa para las vistas privadas de EP002.

### Flujo Principal

1. El usuario abre `/profile` desde el menú de usuario o navega a la ruta existente.
2. La interfaz muestra el contenido actual del perfil con los colores, marca, estilos y fuentes de la identidad visual privada vigente.
3. El usuario consulta o edita el nombre completo y conserva las acciones actuales para guardar o cancelar.
4. La interfaz muestra los estados existentes de carga, error, guardado y validación con la misma identidad visual.

### Flujos Alternativos

**FA-1: Cancelar cambios**
1. El usuario modifica el nombre y selecciona «Cancelar».
2. La interfaz restablece el nombre guardado y conserva el comportamiento actual de la página.

**FA-2: Carga o guardado con error**
1. La lectura o persistencia del perfil falla.
2. La interfaz conserva el mensaje, la acción de reintento o el flujo de sesión existente, con presentación coherente con la identidad visual privada.

### Flujos de Error

- No se definen flujos de error nuevos. Se conservan los errores y validaciones establecidos en HU-02.4: nombre vacío o mayor de 150 caracteres, fallo recuperable de lectura/guardado y sesión no válida.

### Criterios de Aceptación

- [ ] CA-1: La ruta `/profile` presenta colores, marca, estilos y fuentes alineados con la referencia normativa de las vistas privadas de EP002: `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.
- [ ] CA-2: El encabezado, indicador de inicial, campos, ayudas, errores, confirmaciones y botones existentes conservan su contenido y función; su presentación visual sigue la misma identidad que el shell privado y no mantiene una paleta o tipografía independiente.
- [ ] CA-3: Se conserva el comportamiento funcional de HU-02.4: solo `FullName` es editable, `Email` es de solo lectura, se respeta el máximo de 150 caracteres y las acciones de guardar/cancelar, validación y confirmación/error siguen funcionando igual.
- [ ] CA-4: Los estados actuales de carga, fallo de lectura, error de validación, error de guardado y guardado correcto siguen disponibles y legibles, con estilos consistentes y sin cambiar sus mensajes ni comportamiento.
- [ ] CA-5: La página es utilizable en viewports CSS de 360×640 y 1280×720, sin solapamientos ni overflow horizontal; campos, botones y sus indicadores de foco siguen siendo visibles y utilizables.
- [ ] CA-6: No cambian `/profile`, los permisos, los contratos HTTP, los datos ni las reglas funcionales existentes; las rutas públicas `/`, `/login` y `/register` conservan su apariencia y comportamiento.

### Mockups / Referencias Visuales

> La captura adjunta en esta conversación representa el estado actual de `/profile`: presenta una tipografía serif en el título e inicial, colores verdes/coral y bordes de formulario distintos a la identidad del shell privado. El resultado solicitado es alinear esos estilos con la referencia normativa de vistas privadas EP002: `PublicHomePage.css` y `PublicHomePage.tsx`. La captura no está archivada en la carpeta de la HU.
>
> Referencias funcionales y de implementación: `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.4-perfil-propio/spec.md`, `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`, `mycroft.client/src/features/profile/components/ProfilePage.tsx`, `ProfilePage.css` y `mycroft.client/src/layouts/PrivateAppLayout.css`.

### Dependencias

- **Depende de**: HU-02.4 para el contenido, contrato y comportamiento de consulta/edición del perfil; HU-02.8 para la identidad visual normativa de las vistas privadas de EP002.
- **Bloqueada por**: Ninguna.

### Notas del PO

> El alcance solicitado es visual: alinear fuentes, colores y estilos de la edición del perfil con la experiencia privada existente. No cambiar las funciones del perfil ni ampliar los datos editables. La referencia normativa para una vista privada de EP002 es la Home pública vigente (`PublicHomePage.css` y `PublicHomePage.tsx`); esta directriz no aplica a `/`, `/login` ni `/register`.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.2 | La referencia visual se determina mediante la directriz vigente de identidad privada EP002 y la captura adjunta muestra el estado actual. | Sin ambigüedades funcionales identificadas |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-03.2 | No se identifican gaps funcionales; el cambio solicitado se limita a estilos de la página de perfil existente. | — |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Aprueba esta especificación para que el decomposer genere las tareas de implementación? | Aprobada. | 2026-11-13 |
