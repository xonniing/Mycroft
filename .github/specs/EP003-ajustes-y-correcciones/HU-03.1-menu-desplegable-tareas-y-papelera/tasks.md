# HU-03.1 — Menú desplegable para Tareas y Papelera

## Resumen
- Total de tareas: 2
- Capas afectadas: Frontend
- Archivos a crear para implementación: 1
- Archivos a modificar para implementación: 2
- Estimación total: 2-4 horas
- Alcance: refactorización de la navegación privada existente; no requiere cambios de API, persistencia, permisos, contratos ni rutas.
- Contextos ausentes: no existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Por ser un cambio solo de navegación/frontend, no se requieren decisiones de DI o persistencia; se usan `architecture.md`, `coding-standards.md` y el código existente como referencia.
- Contexto de datos revisado: `.github/context/database/DB_Module_Workspace.md` confirma el dominio de tareas; no implica cambios de base de datos para esta HU.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP03-HU03.1-T01 |
| CA-2 | EP03-HU03.1-T01 |
| CA-3 | EP03-HU03.1-T02 |
| CA-4 | EP03-HU03.1-T01 |
| CA-5 | EP03-HU03.1-T01, EP03-HU03.1-T02 |
| CA-6 | EP03-HU03.1-T02 |
| CA-7 | EP03-HU03.1-T02 |

## Tabla de contenidos
- [Frontend](#frontend)

## Frontend

### [EP03-HU03.1-T01] [Refactorización] Convertir Tareas en un menú desplegable accesible

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T02 y EP02-HU02.1-T03 (navegación privada y patrón accesible del menú de usuario); EP02-HU02.5-T09 y EP02-HU02.5-T10 (acceso a Papelera y ruta/vista existente). Para el comportamiento del panel se reutiliza `mycroft.client/src/layouts/UserMenu.tsx`; la tarea de referencia está en `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/tasks.md` bajo el título «Mostrar el perfil propio y superponer el menú». No usar el ID corto T08 sin esa ruta: el repositorio tiene una colisión de identificadores entre paquetes HU-02.8.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.tsx`
- Crear: `mycroft.client/src/layouts/PrivateNavigation.test.tsx`

**Descripción**:
Refactorizar la entrada existente de Tareas para que sea un botón que abre un menú con exactamente los enlaces «Tareas» (`/tasks`) y «Papelera» (`/tasks/trash`), eliminando el subenlace permanente/condicional actual. Mantener sin cambios las demás opciones de navegación y las rutas existentes. Seguir el patrón de accesibilidad de `UserMenu`: panel con rol `menu`, opciones con rol `menuitem`, estado expandido anunciado, foco en la primera opción al abrir, navegación por Flecha arriba/abajo e Inicio/Fin, cierre con Escape y retorno del foco al control. Cerrar también por clic fuera, selección de opción y cambio de ruta; reflejar la ruta activa en el control y en la opción exacta correspondiente. No añadir dependencias ni modificar reglas de autorización.

**Criterios de aceptación**:
- [ ] La navegación expone un control «Tareas» y, al abrirlo, exactamente dos opciones enlazadas a `/tasks` y `/tasks/trash`; «Papelera» ya no aparece como subenlace permanente.
- [ ] El panel y sus opciones exponen semántica accesible de menú y elementos de menú, respectivamente.
- [ ] El control anuncia `aria-expanded` y activa el panel mediante clic o las teclas Enter/Espacio nativas del botón; al abrir, el foco pasa a la primera opción.
- [ ] Las pruebas cubren navegación por Flecha arriba/abajo e Inicio/Fin, cierre con Escape y retorno del foco al control, cierre por clic fuera, cierre al seleccionar y cierre al cambiar de ruta.
- [ ] Las pruebas comprueban que «Tareas» permanece activa en `/tasks` y `/tasks/:taskId/history`, y «Papelera» está activa en `/tasks/trash`, sin cambiar los destinos ni la protección existente de las rutas.
- [ ] Las demás opciones de navegación privada mantienen orden, destinos y comportamiento actuales.
- [ ] `npm run test --prefix mycroft.client -- src/layouts/PrivateNavigation.test.tsx src/layouts/UserMenu.test.tsx`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores. `UserMenu.test.tsx` es la prueba existente de referencia para interacción accesible y regresión del patrón.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.1-menu-desplegable-tareas-y-papelera/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.5-papelera-restauracion-purgado/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`
- `mycroft.client/src/layouts/PrivateNavigation.tsx`
- `mycroft.client/src/layouts/UserMenu.tsx`
- `mycroft.client/src/layouts/UserMenu.test.tsx`
- `mycroft.client/src/App.tsx`

### [EP03-HU03.1-T02] [Refactorización] Estilizar y verificar el panel desplegable en el shell privado

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP03-HU03.1-T01  
**Criterios de aceptación cubiertos**: CA-3, CA-5, CA-6, CA-7  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.css`
- Verificar sin cambios: `mycroft.client/src/layouts/PrivateAppLayout.css`, `mycroft.client/src/layouts/UserMenu.css`
- Verificar sin cambios: `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`

**Descripción**:
Estilizar el panel debajo del control Tareas como overlay fuera del flujo del layout, reutilizando el patrón visual de `UserMenu` y la identidad vigente de las vistas privadas de EP002 definida por la Home pública. Asegurar estados visuales de ruta activa, hover y foco, y que el panel se mantenga dentro del viewport móvil y de escritorio. Verificar el flujo en `/tasks` y `/tasks/trash` a 360×640 y 1280×720 CSS px, sin alterar la Home pública, `/login` ni `/register`, ni desplazar navegación, contenido o acciones del shell.

**Criterios de aceptación**:
- [ ] El panel queda superpuesto debajo del control; abrirlo no desplaza la navegación, el contenido ni las acciones existentes del shell.
- [ ] El control y la opción activa son distinguibles visualmente y los estados de foco/hover son visibles y utilizables con teclado.
- [ ] El panel conserva colores, marca/logos, estilos y fuentes de la identidad privada EP002, tomando como referencia normativa `PublicHomePage.css` y `PublicHomePage.tsx` y como patrón cercano `UserMenu.css`.
- [ ] En `/tasks` y `/tasks/trash`, a 360×640 y 1280×720 CSS px, el panel puede abrirse y usarse sin desbordamiento horizontal ni quedar fuera del viewport; navegación y acciones existentes del shell siguen utilizables.
- [ ] No cambian rutas, permisos, datos, contratos ni interacciones funcionales existentes; `/`, `/login` y `/register` conservan su apariencia y comportamiento.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.1-menu-desplegable-tareas-y-papelera/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `mycroft.client/src/layouts/PrivateNavigation.css`
- `mycroft.client/src/layouts/PrivateAppLayout.css`
- `mycroft.client/src/layouts/UserMenu.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`