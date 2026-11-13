# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO en conversación y referencia visual adjunta; navegación privada y menú de usuario existentes
- **Fecha**: 2026-11-13
- **Estado**: Validada por el PO (2026-11-13)

---

## HU-03.1 — Menú desplegable para Tareas y Papelera

### Descripción

> Como usuario autenticado, quiero abrir desde la navegación principal un menú desplegable de Tareas con las opciones Tareas y Papelera, para acceder a ambas secciones desde un control compacto y consistente con el menú de usuario.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y visualiza el shell privado.
- [ ] Las rutas `/tasks` y `/tasks/trash` están disponibles conforme a HU-02.3 y HU-02.5.

### Flujo Principal

1. El usuario está en una sección del shell privado.
2. El usuario activa el control «Tareas» en la navegación principal.
3. La aplicación muestra un panel superpuesto bajo el control, con las opciones «Tareas» y «Papelera».
4. El usuario selecciona «Tareas» y navega a `/tasks`, o selecciona «Papelera» y navega a `/tasks/trash`.
5. La aplicación cierra el panel e identifica visualmente la opción correspondiente a la ruta actual.

### Flujos Alternativos

**FA-1: Cerrar el menú sin navegar**
1. El usuario abre el menú y hace clic fuera del panel, o cambia de ruta por otro medio.
2. La aplicación cierra el panel y mantiene la ruta actual si no hubo navegación.

**FA-2: Navegación por teclado**
1. El usuario enfoca el control «Tareas» y lo activa con Enter o Espacio.
2. El foco entra en las opciones del menú y puede moverse con Flecha arriba/abajo; Inicio y Fin llevan a la primera y última opción.
3. El usuario pulsa Escape para cerrar el menú y devolver el foco al control «Tareas».

### Flujos de Error

- No se identifican flujos de error nuevos: la HU solo reorganiza la navegación hacia rutas existentes. La autenticación, protección de rutas y permisos de la Papelera conservan el comportamiento definido en las HUs correspondientes.

### Criterios de Aceptación

- [ ] CA-1: La navegación privada presenta «Tareas» como un control desplegable con exactamente dos opciones: «Tareas» y «Papelera».
- [ ] CA-2: «Tareas» navega a `/tasks` y «Papelera» a `/tasks/trash`; las rutas, permisos, datos, contratos e interacciones funcionales existentes no cambian.
- [ ] CA-3: El panel aparece debajo del control «Tareas», superpuesto y fuera del flujo del layout; abrirlo no desplaza la navegación, el contenido ni las acciones existentes del shell.
- [ ] CA-4: El control y el panel siguen el patrón de interacción accesible de `UserMenu`: activación por clic/Enter/Espacio, estado expandido anunciado, foco en las opciones al abrir, navegación con Flecha arriba/abajo e Inicio/Fin, cierre con Escape y retorno del foco al control.
- [ ] CA-5: El panel se cierra al hacer clic fuera, seleccionar una opción o cambiar de ruta. El control permanece activo en `/tasks`, `/tasks/trash` y `/tasks/:taskId/history`; dentro del panel, «Tareas» está activa en `/tasks` y `/tasks/:taskId/history`, y «Papelera» está activa en `/tasks/trash`.
- [ ] CA-6: La presentación visual sigue el patrón de panel del menú de usuario y la identidad vigente de las vistas privadas de EP002: colores, marca/logos, estilos y fuentes de `PublicHomePage.css` y `PublicHomePage.tsx`. La referencia adjunta identifica el estado actual y el cambio solicitado; no autoriza cambios funcionales adicionales.
- [ ] CA-7: En los viewports CSS de 360×640 y 1280×720 el desplegable se puede abrir y usar sin desbordamiento horizontal ni quedar fuera del viewport; el shell conserva navegación y acciones utilizables.

### Mockups / Referencias Visuales

> La captura proporcionada por el PO en esta conversación muestra el estado actual: «Papelera» aparece como enlace secundario bajo «Tareas». El resultado solicitado es un único control desplegable «Tareas», con un panel superpuesto del estilo del menú de usuario y las opciones «Tareas» y «Papelera». La captura no está archivada en la carpeta de la HU; la descripción y el código existente preservan la referencia. Referencias de implementación existentes: `mycroft.client/src/layouts/UserMenu.tsx`, `UserMenu.css`, `PrivateNavigation.tsx` y `PrivateNavigation.css`. La referencia normativa de identidad visual privada EP002 es `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.

### Dependencias

- **Depende de**: HU-02.1 para el shell privado, sus rutas y comportamiento accesible de navegación; HU-02.5 para la ruta y los permisos existentes de Papelera; HU-02.8 para el patrón de panel superpuesto del menú de usuario.
- **Bloqueada por**: Ninguna.

### Notas del PO

> El elemento «Tareas» de la navegación superior debe ser un desplegable, no debe mostrar «Papelera» permanentemente como subenlace bajo el elemento. Las opciones del menú son «Tareas» y «Papelera» y deben verse más como el menú del usuario. Mantener las rutas y el comportamiento funcional existentes.
>
> Esta HU modifica la navegación privada existente de EP002. Por tanto, conserva su identidad visual vigente según `PublicHomePage.css` y `PublicHomePage.tsx`, sin alterar `/`, `/login` ni `/register`.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.1 | Las dos opciones, sus rutas y el patrón visual de referencia quedan determinados por la solicitud y el contexto local existente. | Sin ambigüedades funcionales identificadas |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-03.1 | No se identifican gaps funcionales para la navegación solicitada. | — |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Aprueba esta especificación para que el decomposer genere las tareas de implementación? | Aprobada. | 2026-11-13 |
