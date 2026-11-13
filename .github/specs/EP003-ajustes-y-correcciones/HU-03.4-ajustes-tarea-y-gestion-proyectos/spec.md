# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y captura del formulario «Nueva tarea» compartida en esta conversación; HU-02.3; RF13
- **Fecha**: 2026-11-13
- **Estado**: Validada por el PO (2026-11-13)

---

## HU-03.4 — Ajustes de creación de tareas y gestión de proyectos

### Descripción

> Como usuario autenticado, quiero identificar los campos obligatorios al crear una tarea y gestionar proyectos desde la navegación privada, para crear tareas con proyectos disponibles y administrar esos proyectos.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y puede acceder al shell privado.
- [ ] El formulario de creación de tarea existente está disponible.
- [ ] El usuario tiene rol Administrador o Project Manager para acceder a la gestión de proyectos.
- [ ] Los proyectos pertenecen a la organización autenticada; se conserva el aislamiento por `OrganizationId`.

### Flujo Principal

1. El usuario abre el formulario «Nueva tarea».
2. El formulario identifica claramente el campo Proyecto como obligatorio y no permite crear la tarea si falta un proyecto.
3. Mientras los datos requeridos estén incompletos o sean inválidos, la acción de creación permanece deshabilitada; al habilitarse, usa fondo verde pastel `#DFF1E4` y texto oscuro `#24553A`.
4. La acción «Cancelar» usa fondo coral pastel `#FBE5E1` y texto oscuro `#713B32`; al activarla, cierra el formulario sin crear una tarea.
5. El usuario abre el menú desplegable «Tareas», que presenta «Tareas», «Gestión de proyectos» y «Papelera», en ese orden.
6. El usuario selecciona «Gestión de proyectos» y navega a una pantalla independiente.
7. El usuario puede consultar proyectos de su organización y acceder a las acciones para crear, editar o eliminar un proyecto usando únicamente su nombre como dato de negocio editable.

### Flujos Alternativos

**FA-1: No hay proyectos disponibles**
1. El usuario abre «Nueva tarea» y no hay proyectos disponibles para su organización.
2. El formulario informa que no hay proyectos para seleccionar y mantiene deshabilitada la creación, conforme a HU-02.3.
3. El usuario cancela el formulario y accede por separado a «Gestión de proyectos» para crear un proyecto.

**FA-2: Proyecto con trabajo asociado**
1. El usuario solicita eliminar un proyecto que tiene tareas o imputaciones asociadas.
2. El proyecto y su historial se preservan conforme a la regla de borrado lógico documentada por RF13 y el contexto de base de datos.

### Flujos de Error

**FE-1: Datos obligatorios incompletos**
1. Falta un campo requerido para la tarea, incluido Proyecto.
2. La interfaz impide guardar e identifica el dato que falta.

**FE-2: No se puede guardar la tarea o el proyecto**
1. La operación de alta, edición o eliminación falla.
2. La interfaz informa el fallo y conserva los datos introducidos cuando sea posible; el mensaje y la recuperación específica quedan pendientes de definir según la operación.

### Criterios de Aceptación

- [ ] CA-1: En el formulario de creación de tarea, «Cancelar» se presenta con un color rojo pastel y cancela el formulario sin crear una tarea.
- [ ] CA-2: En el formulario de creación de tarea, la acción «Crear tarea» permanece deshabilitada mientras falte o sea inválido cualquier dato requerido; cuando se habilita, usa fondo verde pastel `#DFF1E4` y texto `#24553A`. Deshabilitada, conserva el estilo deshabilitado vigente.
- [ ] CA-3: «Cancelar» usa fondo coral pastel `#FBE5E1` y texto `#713B32`, conserva contraste legible y cancela sin crear una tarea.
- [ ] CA-4: El campo Proyecto se identifica de forma visible y accesible como obligatorio para todas las tareas. La creación no se ejecuta sin seleccionar un proyecto existente, conforme a HU-02.3; no existe una propiedad de obligatoriedad configurable por proyecto.
- [ ] CA-5: El menú «Tareas» presenta las opciones «Tareas», «Gestión de proyectos» y «Papelera», en ese orden. Las rutas y comportamiento actuales de Tareas y Papelera se conservan.
- [ ] CA-6: «Gestión de proyectos» abre una pantalla independiente, no un modal, que permite consultar, crear, editar y eliminar proyectos; el único dato de negocio capturado o editable es el nombre.
- [ ] CA-7: Solo usuarios con rol Administrador o Project Manager pueden acceder a la pantalla y ejecutar operaciones de gestión.
- [ ] CA-8: La lectura y las operaciones de gestión se limitan a proyectos de la organización autenticada; no exponen ni modifican proyectos de otra organización.
- [ ] CA-9: La eliminación es lógica, conserva el historial asociado y no realiza un borrado físico de proyectos con tareas o imputaciones, conforme a RF13 y al contexto de base de datos.
- [ ] CA-10: La pantalla de gestión es independiente del formulario «Nueva tarea»; crear un proyecto no cierra ni reabre automáticamente ese formulario. Para usar el proyecto en una tarea, el usuario abre el formulario y carga la lista vigente.
- [ ] CA-11: El contrato de negocio para crear/editar proyecto acepta únicamente el nombre como dato proporcionado por el usuario; no solicita cliente, presupuesto ni miembros del proyecto.
- [ ] CA-12: El formulario de gestión solo solicita el nombre y no pide ni muestra `Project.Id`; el servidor genera internamente un único GUID para el nuevo proyecto.
- [ ] CA-13: `ProjectUser.ProjectId`, `Task.ProjectId` y `Release.ProjectId` conservan su tipo GUID. Los contratos actuales siguen serializando `ProjectDto.Id` y `projectId` como GUID; no se requiere una migración de tipo para este criterio.
- [ ] CA-14: `Project.ClientId` es nullable. La creación por nombre no exige ni solicita un cliente; los valores `ClientId` existentes se preservan al aplicar la migración.

### Mockups / Referencias Visuales

> La captura adjunta muestra el formulario actual «Nueva tarea» con Proyecto sin opciones disponibles y las acciones «Cancelar» y «Crear tarea». Se fijan colores pastel accesibles para las acciones: Cancelar `#FBE5E1` con texto `#713B32`; Crear tarea habilitada `#DFF1E4` con texto `#24553A`. La captura no define el diseño de la vista de gestión de proyectos.

### Dependencias

- **Depende de**: HU-02.1 para el shell y la navegación privada; HU-02.3 para el formulario, el carácter obligatorio del proyecto y el contrato actual de `projectId`; HU-00.2 para el esquema de Workspace vigente; RF13 para la administración de proyectos y la preservación del historial.
- **Bloqueada por**: Ninguna decisión funcional pendiente.

### Notas del PO

> Aclaraciones del PO del 2026-11-13: el ajuste de tarea se limita al formulario «Nueva tarea», sin edición de tareas existentes; Proyecto es obligatorio globalmente; «Gestión de proyectos» es una pantalla independiente accesible desde el menú «Tareas», ubicada entre «Tareas» y «Papelera»; solo Administrador y Project Manager gestionan proyectos; el único dato de negocio de los proyectos es su nombre; la eliminación es lógica; la pantalla no vuelve automáticamente al formulario de tarea; el agente elige los colores pastel. El `Project.Id` conserva el GUID actual, generado internamente por el servidor y no mostrado en pantalla; no se agrega un identificador entero ni se cambian las FK/contratos actuales.
>
> HU-02.3 ya establece que toda tarea nueva requiere un proyecto existente y que no se habilita el envío cuando la organización no tiene proyectos. Esta HU propone hacer visible esa obligatoriedad sin cambiar la regla funcional existente.
>
> RF13 se actualizó para reflejar este alcance: solo nombre como dato de negocio, GUID interno no visible, gestión por Administrador/Project Manager y borrado lógico. El PO confirma que `ClientId` debe ser nullable: la creación no requiere cliente y la migración preserva los valores existentes.

> Aclaraciones del PO del 2026-11-13: Gestión de proyectos excluye proyectos archivados, de forma consistente con `GET /api/v1/projects`; esta pantalla EP003 sí debe aplicar la identidad visual vigente de la Home pública (`PublicHomePage.css` y `PublicHomePage.tsx`).

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.4 | La obligatoriedad de `ClientId` se resolvió por confirmación del PO: pasa a nullable, preservando los valores existentes. | Resuelta el 2026-11-13 |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-03.4 | Actualmente existe `GET /api/v1/projects`, pero no se encontraron operaciones de alta, edición o eliminación ni una vista frontend de gestión. | 🔴 Requiere tareas de implementación frontend y backend. |
| 2 | HU-03.4 | La columna y configuración actuales de `Project.ClientId` son obligatorias; deben migrarse a nullable preservando las asociaciones existentes. | 🟡 Cambio técnico requerido; decisión funcional resuelta. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿Cómo se resuelve `ClientId` si se crean proyectos solo con nombre? | Se hace nullable, preservando los valores existentes. | 2026-11-13 |
| 2 | ¿Gestión de proyectos incluye proyectos archivados? | No; se excluyen del listado y de las operaciones de gestión. | 2026-11-13 |
| 3 | ¿Se aplica a esta vista EP003 la identidad de Home pública indicada por RF13? | Sí; aplicar `PublicHomePage.css` y `PublicHomePage.tsx`. | 2026-11-13 |