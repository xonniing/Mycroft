# HU-03.9 — Ajustes tipográficos y de diseño de la Home pública

## Resumen

- Total de tareas: 5
- Capas afectadas: Frontend
- Archivos de código a crear: 0
- Archivos de código existentes a modificar: 21 (20 hojas CSS y 1 componente TSX)
- Estimación total: 5-10 horas (0,6-1,25 días laborables)
- Dependencias entre tareas: Ninguna; pueden implementarse en paralelo.
- Advertencia de contexto: No existen `.github/context/frontend-architecture.md`, `.github/context/frontend-standards.md`, `.github/context/dependency-injection.md` ni `.github/context/database.md`. Se consultaron `architecture.md`, `coding-standards.md`, `spec.md` y las convenciones presentes en el código.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP03-HU03.9-T01, EP03-HU03.9-T02, EP03-HU03.9-T03, EP03-HU03.9-T04, EP03-HU03.9-T05 |
| CA-2 | EP03-HU03.9-T01 |
| CA-3 | EP03-HU03.9-T01 |
| CA-4 | EP03-HU03.9-T01, EP03-HU03.9-T02, EP03-HU03.9-T03, EP03-HU03.9-T04, EP03-HU03.9-T05 |
| CA-5 | EP03-HU03.9-T01, EP03-HU03.9-T02, EP03-HU03.9-T03, EP03-HU03.9-T04, EP03-HU03.9-T05 |
| CA-6 | EP03-HU03.9-T01, EP03-HU03.9-T02, EP03-HU03.9-T03, EP03-HU03.9-T04, EP03-HU03.9-T05 |

## Tabla de contenidos

- [Frontend](#frontend)

## Frontend

### [EP03-HU03.9-T01] [Refactorización] Ajustar tipografía base y composición de Home pública

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/index.css`
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.css`

**Descripción**:
Incrementar en 2 px la tipografía base y los tamaños explícitos de la Home pública, incluidos sus valores responsive. Corregir la alineación del bloque de capacidades en pantallas anchas y centrar verticalmente marca, copyright y lema en el área visual del footer. Mantener sin cambios los anchos y contenedores actuales definidos en `index.css` y relacionados con HU-03.7.

**Criterios de aceptación**:
- [ ] Los tamaños tipográficos aplicables de `index.css` y `PublicHomePage.css`, incluidos los breakpoints, aumentan exactamente 2 px.
- [ ] El bloque «Una estructura para avanzar» queda alineado en pantallas anchas sin cambiar el ancho de la página, sus contenedores ni el contenido.
- [ ] Marca, copyright y lema del footer quedan centrados verticalmente en el área del footer.
- [ ] No aparecen solapamientos ni desbordamientos en viewport estrecho o móvil.
- [ ] Rutas e interacciones de `/`, `/login` y `/register` conservan su comportamiento.
- [ ] `npm run test --prefix mycroft.client -- src/features/publicHome/components/PublicHomePage.test.tsx` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

### [EP03-HU03.9-T02] [Refactorización] Aumentar tipografía de autenticación

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.css`
- Modificar: `mycroft.client/src/features/auth/components/AuthLayout.css`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.css`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.css`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`

**Descripción**:
Aumentar 2 px los tamaños tipográficos de las vistas de autenticación y del placeholder de sesión, incluyendo reglas responsive y el estilo inline de texto. Conservar diseño, ancho, validación y comportamiento de formularios y acciones.

**Criterios de aceptación**:
- [ ] Cada tamaño tipográfico explícito de los archivos indicados aumenta 2 px, incluido el `fontSize` inline.
- [ ] Los formularios y sus estados conservan funcionamiento y no presentan solapamientos ni desbordamientos en móvil.
- [ ] Se mantienen los anchos actuales de páginas y contenedores.
- [ ] No se modifican rutas, permisos ni contratos.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md`

### [EP03-HU03.9-T03] [Refactorización] Aumentar tipografía del shell privado y componentes compartidos

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.css`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.css`
- Modificar: `mycroft.client/src/layouts/UserMenu.css`
- Modificar: `mycroft.client/src/shared/components/BlockingLoadingOverlay.css`

**Descripción**:
Aumentar 2 px los tamaños tipográficos explícitos de la estructura de páginas privadas, navegación, menú de usuario y overlay compartido. Mantener el ancho del layout, navegación y acciones actuales; el enlace «Calendario» sigue visible y no se implementa su funcionalidad en esta HU.

**Criterios de aceptación**:
- [ ] Cada tamaño tipográfico explícito de los archivos indicados, incluidos los breakpoints, aumenta 2 px.
- [ ] Navegación, menú y estados de carga conservan su comportamiento y siguen siendo legibles en móvil.
- [ ] El enlace «Calendario» permanece visible; esta tarea no implementa ni deshabilita su funcionalidad.
- [ ] Se mantienen los anchos actuales de páginas y contenedores.
- [ ] No se cambian rutas, permisos ni interacciones.
- [ ] `npm run test --prefix mycroft.client -- src/layouts/PrivateNavigation.test.tsx` termina sin errores.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md`

### [EP03-HU03.9-T04] [Refactorización] Aumentar tipografía de dashboard y gestión de cuenta

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/dashboard/components/DashboardHomePage.css`
- Modificar: `mycroft.client/src/features/projects/components/ProjectManagementPage.css`
- Modificar: `mycroft.client/src/features/profile/components/ProfilePage.css`

**Descripción**:
Aumentar 2 px los tamaños tipográficos explícitos en Home privada, gestión de proyectos y perfil, incluidos los tamaños usados por tablas, controles y breakpoints. Preservar el ancho y la composición funcional existente.

**Criterios de aceptación**:
- [ ] Cada tamaño tipográfico explícito de los archivos indicados, incluidos los breakpoints, aumenta 2 px.
- [ ] Los textos y controles siguen cabiendo en sus contenedores en viewports estrechos, sin solapamientos ni desbordamientos.
- [ ] Se mantienen los anchos actuales de páginas y contenedores.
- [ ] No se modifican datos, rutas, permisos ni interacciones.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md`

### [EP03-HU03.9-T05] [Refactorización] Aumentar tipografía de las vistas de tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/AssigneeFilter.css`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskHistoryPage.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskKanbanBoard.css`
- Modificar: `mycroft.client/src/features/tasks/components/TaskTrashPage.css`

**Descripción**:
Aumentar 2 px los tamaños tipográficos explícitos en filtros, creación y edición de tareas, grid, historial, Kanban y papelera, incluyendo reglas responsive. Mantener la geometría de columnas, botones y controles funcionales.

**Criterios de aceptación**:
- [ ] Cada tamaño tipográfico explícito de los archivos indicados, incluidos los breakpoints, aumenta 2 px.
- [ ] Tablas, modales y tarjetas siguen siendo legibles y no presentan solapamientos ni desbordamientos en móvil.
- [ ] Se mantienen los anchos actuales de páginas, tablas, columnas y contenedores; solo se modifican tamaños tipográficos.
- [ ] No se alteran rutas, permisos, datos ni interacciones funcionales.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.9-ajustes-diseno-home-publica-y-navegacion-mvp/spec.md`