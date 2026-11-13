# HU-03.2 — Alinear el diseño de edición del perfil

## Resumen
- Total de tareas: 1
- Capas afectadas: Frontend
- Archivos a crear: 0
- Archivos a modificar: 1
- Estimación total: 1-2 horas
- Alcance: refactorización visual de la página existente; sin cambios funcionales, de contratos ni de datos.
- Advertencias de contexto: no existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Para el perfil está disponible `.github/context/database/DB_Module_Identity.md`, pero no se requiere modificar persistencia.
- Nota de referencia: no existe una guía centralizada de diseño y la captura indicada en la spec no está archivada en la HU. No son bloqueantes: la referencia normativa vigente está disponible en `PublicHomePage.css`/`PublicHomePage.tsx` y el shell privado.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP03-HU03.2-T01 |
| CA-2 | EP03-HU03.2-T01 |
| CA-3 | EP03-HU03.2-T01 |
| CA-4 | EP03-HU03.2-T01 |
| CA-5 | EP03-HU03.2-T01 |
| CA-6 | EP03-HU03.2-T01 |

## Tabla de contenidos
- [Frontend](#frontend)

## Frontend

### [EP03-HU03.2-T01] [Refactorización] Alinear los estilos de la página de perfil

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.4-T05 (comportamiento existente de la página de perfil); EP02-HU02.8-T01 (identidad vigente del shell privado).  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/profile/components/ProfilePage.css`

**Descripción**:
Refactorizar los estilos de la página existente para alinear su tipografía, colores, bordes, fondos, acciones e indicadores de foco con la referencia normativa `mycroft.client/src/features/publicHome/components/PublicHomePage.css`/`PublicHomePage.tsx` y el shell de `mycroft.client/src/layouts/PrivateAppLayout.css`. Reutilizar la paleta y tipografía sans serif ya presentes en el shell cuando corresponda, manteniendo los selectores acotados a la página de perfil. No añadir elementos de marca o contenido al cuerpo ni crear una guía o sistema de diseño nuevo.

Preservar íntegramente el contenido, los mensajes, los estados y las interacciones actuales. `FullName` continúa siendo el único campo editable, con máximo de 150 caracteres; `Email` permanece de solo lectura; guardar, cancelar, validación, confirmación, errores y reintento conservan su comportamiento. No modificar `ProfilePage.tsx`, la prueba existente, el shell compartido, las rutas públicas ni ningún contrato.

**Criterios de aceptación**:
- [ ] La página `/profile` presenta colores, estilos y fuentes coherentes con `PublicHomePage.css`/`PublicHomePage.tsx` y con el shell privado; no mantiene paleta o tipografía independiente.
- [ ] El encabezado, indicador de inicial, campos, ayudas, errores, confirmaciones, botones y sus funciones conservan el contenido y comportamiento actuales; estados y foco son legibles y visibles.
- [ ] Se mantienen `FullName` editable con máximo de 150 caracteres, `Email` de solo lectura, y las acciones y validaciones existentes. No cambian ruta, permisos, contratos HTTP, datos ni reglas funcionales.
- [ ] A 360×640 y 1280×720 CSS px no hay solapamiento ni overflow horizontal; campos, botones y foco siguen siendo visibles y utilizables.
- [ ] Los selectores modificados quedan limitados a la página de perfil; no se modifican los estilos ni el comportamiento de `/`, `/login` o `/register`.
- [ ] La prueba existente `mycroft.client/src/features/profile/components/ProfilePage.test.tsx` pasa mediante `npm run test --prefix mycroft.client -- src/features/profile/components/ProfilePage.test.tsx`. Esta prueba ya cubre email de solo lectura, longitud máxima, cancelar, guardar/confirmar, error de validación y sesión no válida; no se añade una suite ni una tarea de tests nueva.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.2-identidad-visual-edicion-perfil/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.4-perfil-propio/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/profile/components/ProfilePage.tsx`
- `mycroft.client/src/features/profile/components/ProfilePage.css`
- `mycroft.client/src/features/profile/components/ProfilePage.test.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/package.json`

## Gaps y ambigüedades
- La spec no presenta ambigüedades funcionales ni gaps bloqueantes para la tarea.
- Los contextos ausentes y la falta de una guía centralizada/captura archivada se registran como advertencias no bloqueantes; la referencia normativa verificable sí está disponible en el código existente.