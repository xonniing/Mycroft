# HU-02.8 — Alinear el diseño de la experiencia privada

## Resumen
- Total de tareas: 12
- Capas afectadas: Frontend, Documentación de agentes, Requisitos funcionales (RF), Requisitos no funcionales (RNF), Verificación visual
- Archivos a crear para implementación: 0
- Archivos existentes a modificar: 37
- Estimación total: 12-24 horas (1.5-3 días de 8 horas)
- La referencia normativa es el diseño vigente de `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`; no se crea una arquitectura visual nueva.
- Rutas privadas existentes identificadas: `/dashboard`, `/tasks`, `/tasks/:taskId/history`, `/calendar`, `/time-tracking` y `/profile`.
- Las vistas futuras y placeholders quedan cubiertos por la directriz en los agentes y documentos RF/RNF; no se anticipa funcionalidad no implementada.

## Advertencias de contexto
- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Sí existen `.github/context/architecture.md`, `.github/context/coding-standards.md` y los cuatro archivos bajo `.github/context/database/`.
- No existe `.github/specs/_index.md`; no se crea ni se asume. `.github/docs/Index_Mycroft.md` es un índice distinto.
- No hay guía centralizada de diseño. Se usa exclusivamente la Home pública actual indicada por la spec como referencia visual comprobable.
- El repo no declara Playwright como dependencia del cliente. La verificación visual se plantea con el método de navegador ya usado en HU-02.1, sin agregar dependencias ni suites de tests.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04 |
| CA-2 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T05, EP02-HU02.8-T06, EP02-HU02.8-T07, EP02-HU02.8-T08, EP02-HU02.8-T09, EP02-HU02.8-T10, EP02-HU02.8-T11, EP02-HU02.8-T12 |
| CA-3 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04 |
| CA-4 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04 |
| CA-5 | EP02-HU02.8-T05, EP02-HU02.8-T06, EP02-HU02.8-T07, EP02-HU02.8-T08, EP02-HU02.8-T09, EP02-HU02.8-T10, EP02-HU02.8-T11, EP02-HU02.8-T12 |
| CA-6 | EP02-HU02.8-T04 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Verificación visual](#verificación-visual)
- [Documentación de agentes](#documentación-de-agentes)
- [Requisitos funcionales](#requisitos-funcionales-rf)
- [Requisitos no funcionales](#requisitos-no-funcionales-rnf)

## Frontend

### [EP02-HU02.8-T01] [Refactorización] Alinear el shell privado con la Home pública

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.css`
- Modificar: `mycroft.client/src/index.css`
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.css`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.css`
- Modificar: `mycroft.client/src/layouts/UserMenu.css`

**Descripción**:  
Ajustar el shell privado, navegación, marca, menú de usuario y reglas globales que interfieren con el shell para reflejar los colores, logo, estilos y fuentes de la Home pública vigente. Reutilizar la estructura y CSS existentes; limitar los cambios globales a lo necesario para el área privada. Los estilos comunes de `.private-placeholder` deben cubrir las rutas de historial, calendario, control horario y perfil, sin añadir comportamiento ni cambiar rutas, permisos, contratos HTTP, datos o reglas de negocio. No modificar la Home pública ni introducir un sistema de diseño, framework o arquitectura visual nuevos.

**Criterios de aceptación**:
- [x] El shell, la navegación, el logo y el menú privado siguen la identidad visual de `PublicHomePage.css` y `PublicHomePage.tsx` en colores, estilos y fuentes.
- [x] Los placeholders privados actuales conservan su contenido funcional y adoptan la identidad visual por medio de los estilos compartidos existentes.
- [x] No cambian rutas, permisos, contratos HTTP, datos, reglas de negocio ni interacciones existentes.
- [x] Las reglas CSS globales modificadas no alteran visual ni funcionalmente las rutas públicas `/` y `/login`.
- [x] Las reglas CSS globales modificadas no alteran visual ni funcionalmente la ruta pública `/register`.
- [x] `npm run build --prefix mycroft.client` termina sin errores.
- [x] `npm run lint --prefix mycroft.client` termina sin errores.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.tsx`
- `mycroft.client/src/layouts/PrivateNavigation.tsx`
- `mycroft.client/src/layouts/UserMenu.tsx`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`

### [EP02-HU02.8-T02] [Refactorización] Alinear visualmente el dashboard privado

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/dashboard/components/DashboardHomePage.css`

**Descripción**:  
Adaptar la presentación del dashboard, incluidos encabezado, métricas, actividad reciente y feedback de carga, error y vacío, a la referencia visual normativa. Mantener el comportamiento y contenido actual de la vista, incluidos reintentos y enlaces; no alterar consultas, datos ni estados.

**Criterios de aceptación**:
- [x] La vista `/dashboard` utiliza los colores, logo/identidad, estilos y fuentes de la Home pública sin cambiar sus datos, navegación ni interacciones.
- [x] Los estados de carga, error, vacío y contenido mantienen su comportamiento y son legibles dentro de la misma identidad visual.
- [x] La presentación no tiene solapamientos ni overflow horizontal en 360×640 y 1280×720 CSS px.
- [x] `npm run build --prefix mycroft.client` termina sin errores.
- [x] `npm run lint --prefix mycroft.client` termina sin errores.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/dashboard/components/DashboardHomePage.tsx`
- `mycroft.client/src/features/dashboard/components/DashboardHomePage.css`

### [EP02-HU02.8-T03] [Refactorización] Alinear visualmente el listado de tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.css`

**Descripción**:  
Ajustar la vista `/tasks`, filtros, tabla, paginación y estados que se estilizan en esta hoja de estilos para reflejar la Home pública. Mantener el desplazamiento del grid cuando la tabla lo necesite y no cambiar filtros, ordenación, paginación, URL, consultas ni estados funcionales.

**Criterios de aceptación**:
- [x] La vista y el grid usan la identidad visual de la Home pública sin cambios en su contenido o comportamiento.
- [x] A 360×640 CSS px los filtros y acciones caben sin solaparse y el grid conserva su desplazamiento interno sin causar overflow horizontal de la página.
- [x] A 1280×720 CSS px no hay solapamientos ni overflow horizontal.
- [x] `npm run build --prefix mycroft.client` termina sin errores.
- [x] `npm run lint --prefix mycroft.client` termina sin errores.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.css`

## Verificación visual

### [EP02-HU02.8-T04] [Refactorización] Verificar vistas privadas y regresiones públicas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Sin cambios de archivos; verificación visual de la implementación resultante.

**Descripción**:  
Comprobar visualmente las seis rutas privadas actuales y las rutas públicas `/`, `/login` y `/register` en un navegador, a 360×640 y 1280×720 CSS px. Seguir el enfoque de verificación de HU-02.1; no crear suites de tests ni agregar dependencias. La Home pública es la referencia visual normativa de las vistas privadas. Comparar cada ruta pública con su propia apariencia previa y comprobar que el cambio no altera su comportamiento funcional.

**Criterios de aceptación**:
- [x] Se revisan `/dashboard`, `/tasks`, `/tasks/{taskId}/history`, `/calendar`, `/time-tracking` y `/profile` en ambos viewports.
- [x] Se revisan `/`, `/login` y `/register` en ambos viewports; cada ruta pública conserva su propia apariencia previa y no presenta regresiones funcionales.
- [x] En todas las vistas comprobadas no hay solapamientos ni overflow horizontal; los estados y acciones existentes siguen accesibles.
- [x] Las vistas privadas comprobadas corresponden a la identidad visual normativa de `PublicHomePage.css`/`PublicHomePage.tsx`; las públicas conservan su apariencia actual.
- [x] Se registran los resultados de verificación visual al cerrar esta tarea, sin crear infraestructura o archivos de test adicionales.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/clarifier-report.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

## Documentación de agentes

### [EP02-HU02.8-T05] [Documentación] Propagar la directriz en agentes de planificación y guía global

**Capa**: Documentación de agentes  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/copilot-instructions.md`
- Modificar: `.github/agents/analyzer.md`
- Modificar: `.github/agents/decomposer.md`
- Modificar: `.github/agents/clarifier.md`

**Descripción**:  
Documentar en las instrucciones globales y en los agentes que crean, descomponen o validan especificaciones que las vistas privadas actuales y futuras de EP002 deben seguir la Home pública actual en colores, logos, estilos y fuentes. Los RF/RNF existentes deben actualizarse con la regla y todo RF/RNF futuro debe conservarla. Indicar que no se creen IDs RF/RNF ni arquitecturas visuales nuevas para cumplir esta directriz y que no se amplíe el alcance funcional de la spec.

**Criterios de aceptación**:
- [x] Los cuatro archivos contienen instrucciones explícitas y coherentes para aplicar y conservar la regla en las vistas privadas EP002 actuales y futuras.
- [x] `.github/copilot-instructions.md` exige que todo nuevo archivo `.github/agents/*.md` incluya la misma regla visual y que todo RF/RNF nuevo o actualizado la conserve.
- [x] Las instrucciones requieren mantener la regla en todos los RF/RNF existentes y futuros, sin generar requisitos numerados nuevos.
- [x] Las instrucciones señalan `PublicHomePage.css` y `PublicHomePage.tsx` como referencia normativa vigente y mantienen inalterados los requisitos funcionales ajenos a la identidad visual.
- [x] No se crea ni se presupone `.github/specs/_index.md`.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/agents/analyzer.md`
- `.github/agents/decomposer.md`
- `.github/agents/clarifier.md`
- `.github/copilot-instructions.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

### [EP02-HU02.8-T06] [Documentación] Propagar la directriz en agentes de implementación y revisión

**Capa**: Documentación de agentes  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/agents/full-stack-implementer.md`
- Modificar: `.github/agents/code-reviewer.md`
- Modificar: `.github/agents/unit-tester.md`

**Descripción**:  
Documentar que los cambios en vistas privadas de EP002, incluidas las futuras y placeholders, siguen la Home pública vigente como referencia normativa y preservan rutas, permisos y comportamiento funcional. Las instrucciones deben exigir revisar la regla en los RF/RNF existentes y futuros. No convertir la verificación visual en generación automática de tests ni introducir nuevos frameworks visuales.

**Criterios de aceptación**:
- [x] Los tres archivos nombran la referencia normativa de Home pública y exigen conservar sus colores, logos, estilos y fuentes en vistas privadas de EP002.
- [x] Implementación y revisión exigen preservar las rutas, permisos, datos, contratos y flujos funcionales existentes.
- [x] Las instrucciones de futuro mantienen la regla en RF/RNF nuevos o actualizados sin crear requisitos numerados nuevos.
- [x] Las instrucciones del agente de tests no ordenan generar tests automáticos para esta HU; la verificación visual se limita a lo exigido por CA-4 y CA-6.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/agents/full-stack-implementer.md`
- `.github/agents/code-reviewer.md`
- `.github/agents/unit-tester.md`
- `.github/copilot-instructions.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`

## Requisitos funcionales (RF)

### [EP02-HU02.8-T07] [Documentación] Incorporar la directriz en RF01-RF04

**Capa**: Documentación de requisitos funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF01_Identity_Access.md`
- Modificar: `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- Modificar: `.github/docs/functional-requirement/RF03_Task_Engine.md`
- Modificar: `.github/docs/functional-requirement/RF04_AI_Assistant_Task.md`

**Descripción**:  
Añadir en cada requisito funcional una nota normativa no numerada con la regla aprobada: cuando describa vistas privadas de EP002, usar la Home pública actual como referencia de colores, logos, estilos y fuentes, incluyendo futuras vistas y placeholders; conservar flujos funcionales definidos. Mantener los RF y sus criterios actuales, sin crear IDs ni ampliar la funcionalidad.

**Criterios de aceptación**:
- [x] Los cuatro RF incluyen explícitamente la regla visual con el alcance limitado a las vistas privadas de EP002.
- [x] La nota identifica la Home pública actual como referencia normativa y no cambia requisitos funcionales existentes.
- [x] No se agrega un nuevo RF, RNF, criterio de aceptación numerado ni solución visual arquitectónica.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/functional-requirement/RF01_Identity_Access.md`
- `.github/docs/functional-requirement/RF02_Dashboard_Home.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `.github/docs/functional-requirement/RF04_AI_Assistant_Task.md`

### [EP02-HU02.8-T08] [Documentación] Incorporar la directriz en RF05-RF08

**Capa**: Documentación de requisitos funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF05_Trash_Management.md`
- Modificar: `.github/docs/functional-requirement/RF06_Audit_Logs.md`
- Modificar: `.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md`
- Modificar: `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`

**Descripción**:  
Añadir en cada requisito funcional una nota normativa no numerada con la regla aprobada: cuando describa vistas privadas de EP002, usar la Home pública actual como referencia de colores, logos, estilos y fuentes, incluyendo futuras vistas y placeholders; conservar flujos funcionales definidos. Mantener los RF y sus criterios actuales, sin crear IDs ni ampliar la funcionalidad.

**Criterios de aceptación**:
- [x] Los cuatro RF incluyen explícitamente la regla visual con el alcance limitado a las vistas privadas de EP002.
- [x] La nota identifica la Home pública actual como referencia normativa y no cambia requisitos funcionales existentes.
- [x] No se agrega un nuevo RF, RNF, criterio de aceptación numerado ni solución visual arquitectónica.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/functional-requirement/RF05_Trash_Management.md`
- `.github/docs/functional-requirement/RF06_Audit_Logs.md`
- `.github/docs/functional-requirement/RF07_Sync_Azure_Dev_Ops.md`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`

### [EP02-HU02.8-T09] [Documentación] Incorporar la directriz en RF09-RF12

**Capa**: Documentación de requisitos funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- Modificar: `.github/docs/functional-requirement/RF10_Kanban.md`
- Modificar: `.github/docs/functional-requirement/RF11_Time_Tracking.md`
- Modificar: `.github/docs/functional-requirement/RF12_User_Directory.md`

**Descripción**:  
Añadir en cada requisito funcional una nota normativa no numerada con la regla aprobada: cuando describa vistas privadas de EP002, usar la Home pública actual como referencia de colores, logos, estilos y fuentes, incluyendo futuras vistas y placeholders; conservar flujos funcionales definidos. Mantener los RF y sus criterios actuales, sin crear IDs ni ampliar la funcionalidad.

**Criterios de aceptación**:
- [x] Los cuatro RF incluyen explícitamente la regla visual con el alcance limitado a las vistas privadas de EP002.
- [x] La nota identifica la Home pública actual como referencia normativa y no cambia requisitos funcionales existentes.
- [x] No se agrega un nuevo RF, RNF, criterio de aceptación numerado ni solución visual arquitectónica.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- `.github/docs/functional-requirement/RF10_Kanban.md`
- `.github/docs/functional-requirement/RF11_Time_Tracking.md`
- `.github/docs/functional-requirement/RF12_User_Directory.md`

### [EP02-HU02.8-T10] [Documentación] Incorporar la directriz en RF13-RF17

**Capa**: Documentación de requisitos funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF13_Project_Administration.md`
- Modificar: `.github/docs/functional-requirement/RF14_Dynamic_Releases.md`
- Modificar: `.github/docs/functional-requirement/RF15_Project_Archiving.md`
- Modificar: `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`
- Modificar: `.github/docs/functional-requirement/RF17_Email_Notification.md`

**Descripción**:  
Añadir en cada requisito funcional una nota normativa no numerada con la regla aprobada: cuando describa vistas privadas de EP002, usar la Home pública actual como referencia de colores, logos, estilos y fuentes, incluyendo futuras vistas y placeholders; conservar flujos funcionales definidos. Mantener los RF y sus criterios actuales, sin crear IDs ni ampliar la funcionalidad.

**Criterios de aceptación**:
- [x] Los cinco RF incluyen explícitamente la regla visual con el alcance limitado a las vistas privadas de EP002.
- [x] La nota identifica la Home pública actual como referencia normativa y no cambia requisitos funcionales existentes.
- [x] No se agrega un nuevo RF, RNF, criterio de aceptación numerado ni solución visual arquitectónica.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `.github/docs/functional-requirement/RF14_Dynamic_Releases.md`
- `.github/docs/functional-requirement/RF15_Project_Archiving.md`
- `.github/docs/functional-requirement/RF16_Collaboration_Thread.md`
- `.github/docs/functional-requirement/RF17_Email_Notification.md`

## Requisitos no funcionales (RNF)

### [EP02-HU02.8-T11] [Documentación] Incorporar la directriz en RNF01-RNF03

**Capa**: Documentación de requisitos no funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/non-functional-requirement/RNF01_Availability_Backups.md`
- Modificar: `.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md`
- Modificar: `.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md`

**Descripción**:  
Añadir en cada RNF una nota normativa no numerada que mantenga la identidad visual de la Home pública actual en las vistas privadas de EP002 y sus placeholders futuros. La regla visual no debe modificar los objetivos de disponibilidad, rendimiento o seguridad ni introducir un RNF nuevo.

**Criterios de aceptación**:
- [x] Los tres RNF incluyen la regla visual normativa y su alcance EP002.
- [x] La referencia identifica la Home pública actual y especifica colores, logos, estilos y fuentes.
- [x] No cambian criterios de disponibilidad, rendimiento, seguridad u otros objetivos existentes; no se crea un RNF numerado nuevo.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/non-functional-requirement/RNF01_Availability_Backups.md`
- `.github/docs/non-functional-requirement/RNF02_Performance_CQRS.md`
- `.github/docs/non-functional-requirement/RNF03_Secutiry_Auditing.md`

### [EP02-HU02.8-T12] [Documentación] Incorporar la directriz en RNF04-RNF06

**Capa**: Documentación de requisitos no funcionales  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05  
**Criterios de aceptación cubiertos**: CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/non-functional-requirement/RNF04_Docker.md`
- Modificar: `.github/docs/non-functional-requirement/RNF05_Azure_DevOps_Resilience.md`
- Modificar: `.github/docs/non-functional-requirement/RNF06_File_Management.md`

**Descripción**:  
Añadir en cada RNF una nota normativa no numerada que mantenga la identidad visual de la Home pública actual en las vistas privadas de EP002 y sus placeholders futuros. La regla visual no debe modificar los objetivos de contenedorización, resiliencia o gestión de archivos ni introducir un RNF nuevo.

**Criterios de aceptación**:
- [x] Los tres RNF incluyen la regla visual normativa y su alcance EP002.
- [x] La referencia identifica la Home pública actual y especifica colores, logos, estilos y fuentes.
- [x] No cambian criterios de contenedorización, resiliencia, gestión de archivos u otros objetivos existentes; no se crea un RNF numerado nuevo.

**Contexto a leer**:
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-identidad-visual-privada/spec.md`
- `.github/copilot-instructions.md`
- `.github/docs/non-functional-requirement/RNF04_Docker.md`
- `.github/docs/non-functional-requirement/RNF05_Azure_DevOps_Resilience.md`
- `.github/docs/non-functional-requirement/RNF06_File_Management.md`
