# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud del PO y aclaraciones del 2026-11-06; RF01; RF02; RF09; RF11; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.1 — Shell y navegación privada

### Descripción

> Como usuario autenticado, quiero navegar por las secciones privadas desde una estructura común, para acceder a las funciones de Mycroft sin perder mi sesión.

### Precondiciones

- [ ] Existe una sesión autenticada en memoria.
- [ ] Las rutas privadas están protegidas.

### Flujo Principal

1. El usuario autenticado accede a `/dashboard`.
2. La aplicación muestra el shell privado y las opciones Home, Tareas, Calendario y Control horario.
3. El usuario selecciona una opción y navega a `/dashboard` (Home), `/tasks` (Tareas), `/calendar` (Calendario) o `/time-tracking` (Control horario), respectivamente.
4. El shell indica la sección activa y conserva el acceso a la acción global de nueva tarea.
5. El usuario abre el icono de perfil para acceder a `/profile` o cerrar sesión.

### Flujos Alternativos

**FA-1: Sección provisional**
1. El usuario abre Calendario o Control horario.
2. La ruta conserva el shell privado y muestra una página «Próximamente».

**FA-2: Cierre de sesión**
1. El usuario selecciona cerrar sesión desde el menú de perfil.
2. Se elimina la sesión en memoria y la aplicación navega a `/login`.

### Flujos de Error

**FE-1: Acceso sin sesión**
1. Una persona sin sesión intenta acceder a una ruta privada.
2. La aplicación la redirige a `/login` y no muestra datos privados.

### Criterios de Aceptación

- [ ] CA-1: El shell autenticado ofrece Home, Tareas, Calendario y Control horario en ese orden.
- [ ] CA-2: Home navega a `/dashboard`; Tareas a `/tasks`; Calendario a `/calendar`; Control horario a `/time-tracking`; Perfil a `/profile`.
- [ ] CA-3: Calendario y Control horario son navegables y muestran «Próximamente» sin ocultar el shell.
- [ ] CA-4: El icono de usuario da acceso al perfil y a la acción Cerrar sesión.
- [ ] CA-5: Cerrar sesión elimina la sesión en memoria y navega a `/login`.
- [ ] CA-6: Las rutas privadas no muestran contenido a una persona no autenticada.
- [ ] CA-7: La acción rápida de creación permanece disponible en Home, Tareas, Calendario y Control horario.
- [ ] CA-8: La interfaz conserva la dirección visual existente y es utilizable en un viewport móvil de 360×640 CSS px y escritorio de 1280×720 CSS px; no presenta desbordamiento horizontal, la navegación y las acciones de perfil/cerrar sesión son accesibles sin ocultar el contenido, y la ruta activa se identifica visualmente.

### Mockups / Referencias Visuales

> No se proporcionan mockups. Usar la dirección visual existente de Mycroft.

### Dependencias

- **Depende de**: HU-01.3/HU-01.8 para sesión y navegación autenticada; base de autenticación HU-00.5 T17/T18 aceptada por el PO como prerrequisito de EP02 el 2026-11-06.
- **Relacionada con**: HU-02.2, HU-02.3 y HU-02.4, que aportan el contenido de las rutas privadas.

### Notas del PO

> El menú incluye Tareas, Calendario y Control horario. Las dos últimas son páginas «Próximamente». El icono de usuario debe ser funcional. Rutas confirmadas: `/dashboard`, `/tasks`, `/calendar`, `/time-tracking` y `/profile`. La creación rápida está disponible en todas las rutas del shell, incluidas las provisionales.
>
> Decisión PO del 2026-11-07 para CA-8: usar viewports CSS de 360×640 para móvil (referencia Android de 6–7 pulgadas) y 1280×720 para escritorio. En ambos no debe haber desbordamiento horizontal; navegación y acciones de perfil/cerrar sesión deben ser accesibles sin cubrir el contenido, y la ruta activa debe distinguirse visualmente.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.1 | Sin ambigüedades funcionales pendientes tras aclaración del PO. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 1 | HU-02.1 | No hay mockup ni breakpoint visual especificado. | 🟡 Menor |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Qué criterio visual verificable, breakpoint o referencia debe usarse para aceptar la responsividad de CA-8, dado que no hay mockup ni breakpoints aprobados? | Viewports CSS 360×640 móvil y 1280×720 escritorio; sin desbordamiento horizontal, navegación y acciones de perfil/cerrar sesión accesibles sin solapar contenido, y ruta activa identificable. | 2026-11-07 |