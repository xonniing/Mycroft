# HU-03.7 — Ajustes de tareas y ancho de páginas

## Resumen
- Total de tareas: 11
- Capas afectadas: Domain, Application, Infrastructure, Frontend
- Archivos a crear: 6 (2 del modal de edición sin guardado y 4 artefactos de migración EF Core)
- Archivos a modificar: 17
- Estimación total: 11-22 horas (1,375-2,75 jornadas de 8 horas)

## Advertencias de contexto
- Consultados: `.github/context/architecture.md`, `.github/context/coding-standards.md`, `.github/context/database/DB_Module_Workspace.md`, `.github/context/database/DB_Module_CrossCutting.md` y `.github/copilot-instructions.md`.
- También se consultaron `.github/docs/architecture/Arquitectura_Mycroft.md`, `.github/docs/Index_Mycroft.md` y RF03, RF05, RF06 y RF08.
- No existen los contextos referenciados `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Para persistencia se usan los diccionarios existentes bajo `.github/context/database/`; para frontend se siguen los componentes y estilos ya presentes.
- La entidad y el esquema actuales de `Tasks` no contienen `CreatedAt` ni `UpdatedAt`; sí tienen `DeletedAt`. Esta descomposición incorpora ambos campos: `CreatedAt` se asigna al crear la tarea y `UpdatedAt` se agrega como columna nullable, sin valor inicial ni actualización automática. No incluye edición funcional ni guardado, que se abordarán en otra HU.
- La creación actual asigna `StartDate` desde UTC. La migración debe usar el evento `TaskCreated` cuando exista y `StartDate` como respaldo para filas históricas sin evento. La migración se genera y revisa, pero no se aplica a ninguna base de datos ni al iniciar la API.
- El formulario valida como obligatorios título, descripción, horas estimadas, proyecto y estado. El motivo es obligatorio solo cuando el estado seleccionado es `Blocked`; las tareas conservan estas reglas sin ampliarlas.
- No existe un modal de edición ni un icono de librería instalado en el frontend. La tarea de acciones crea un modal mínimo asociado a la fila, sin campos editables, guardado ni endpoint; no añade dependencias de iconos.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.7-T06 |
| CA-2 | EP003-HU03.7-T07 |
| CA-3 | EP003-HU03.7-T08 |
| CA-4 | EP003-HU03.7-T08 |
| CA-5 | EP003-HU03.7-T08 |
| CA-6 | EP003-HU03.7-T08 |
| CA-7 | EP003-HU03.7-T02, EP003-HU03.7-T04, EP003-HU03.7-T05 |
| CA-8 | EP003-HU03.7-T01, EP003-HU03.7-T02, EP003-HU03.7-T03, EP003-HU03.7-T04, EP003-HU03.7-T05, EP003-HU03.7-T10, EP003-HU03.7-T11 |
| CA-9 | EP003-HU03.7-T09 |
| CA-10 | EP003-HU03.7-T09 |
| CA-11 | EP003-HU03.7-T05, EP003-HU03.7-T06, EP003-HU03.7-T07, EP003-HU03.7-T08, EP003-HU03.7-T09 |
| CA-12 | EP003-HU03.7-T09 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP003-HU03.7-T01] [Refactorización] Añadir la fecha de creación a la entidad Task

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`

**Descripción**:
Añadir a la entidad existente una propiedad `CreatedAt` de tipo `DateTime`, manteniendo el estilo de las propiedades temporales de `Task` y sin introducir dependencias de infraestructura. La asignación del instante UTC durante la creación se realiza en Application (T02); no cambiar las reglas de borrado/restauración ni implementar aquí el campo `UpdatedAt`, que se agrega por separado en T10.

**Criterios de aceptación**:
- [ ] `Task` expone `CreatedAt` para su persistencia y lectura.
- [ ] La entidad Domain no depende de EF Core, Application ni ASP.NET Core.
- [ ] Se conservan `DeletedAt`, `IsDeleted` y las operaciones actuales de la entidad.
- [ ] Las pruebas de Domain existentes y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `spec.md`

### [EP003-HU03.7-T10] [Refactorización] Añadir UpdatedAt a la entidad Task

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T01  
**Criterios de aceptación cubiertos**: CA-8 (aclaración del PO sobre las fechas de tareas)  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`

**Descripción**:
Añadir a `Task` una propiedad nullable `UpdatedAt` de tipo `DateTime?`, que represente la fecha de última actualización cuando exista. No inicializarla al crear la tarea ni agregar comportamiento de actualización automática: esta HU solo incorpora el dato para persistencia, y el guardado de cambios se abordará en otra HU.

**Criterios de aceptación**:
- [ ] `Task` expone `UpdatedAt` como propiedad nullable.
- [ ] Crear una tarea no asigna automáticamente un valor a `UpdatedAt`.
- [ ] No se añade lógica de actualización ni dependencia de infraestructura.
- [ ] Las pruebas de Domain existentes y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `spec.md`

## Application

### [EP003-HU03.7-T02] [Refactorización] Asignar y exponer CreatedAt en el contrato de listado

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T01  
**Criterios de aceptación cubiertos**: CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/TaskListResponse.cs`

**Descripción**:
Al crear una tarea, asignar `CreatedAt` con un instante UTC del servidor, sin aceptar la fecha desde el request. Añadir la fecha a `TaskListItemResponse` como dato plano del contrato de lectura. Mantener el endpoint y los demás campos/validaciones actuales.

**Criterios de aceptación**:
- [ ] Las tareas nuevas reciben `CreatedAt` desde el servidor en UTC.
- [ ] El request de creación no acepta ni permite controlar `CreatedAt`.
- [ ] Cada elemento del contrato de listado expone `CreatedAt` junto con los campos existentes.
- [ ] No se añade un contrato ni un endpoint para guardar ediciones.
- [ ] Las pruebas de Application existentes y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- `Mycroft.Server/Application/Contracts/Tasks/TaskListResponse.cs`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `spec.md`

## Infrastructure

### [EP003-HU03.7-T03] [Migración] Persistir CreatedAt en Tasks y actualizar el diccionario Workspace

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T01  
**Criterios de aceptación cubiertos**: CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- Crear mediante EF Core: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddTaskCreatedAt.cs`
- Crear mediante EF Core: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddTaskCreatedAt.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Modificar: `.github/context/database/DB_Module_Workspace.md`

**Descripción**:
Mapear `CreatedAt` como `datetime2` requerido, consistente con la entidad y con un default UTC para escrituras que no suministren valor. Generar y revisar una migración reversible: para filas históricas, recuperar la fecha del evento `TaskCreated` cuando esté disponible y usar `Tasks.StartDate` como respaldo; después dejar la columna no nullable. Documentar la columna en el diccionario Workspace. No ejecutar `dotnet ef database update`, scripts de aplicación ni añadir migración automática al arranque.

**Criterios de aceptación**:
- [ ] La configuración EF Core persiste `CreatedAt` como `datetime2` no nullable con generación/default UTC coherente con la asignación de T02.
- [ ] La migración conserva una fecha para cada fila preexistente: usa `ActivityFeedEvents.CreatedAt` del evento `TaskCreated` si existe y `Tasks.StartDate` si no existe.
- [ ] El `Down` revierte la columna y el snapshot coincide con el modelo resultante.
- [ ] `.github/context/database/DB_Module_Workspace.md` documenta `Tasks.CreatedAt` y su tipo/restricción.
- [ ] La migración no se aplica a ninguna base de datos y no se añade `Database.Migrate()` ni equivalente al arranque.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- `spec.md`

### [EP003-HU03.7-T11] [Migración] Persistir UpdatedAt en Tasks

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T03, EP003-HU03.7-T10  
**Criterios de aceptación cubiertos**: CA-8 (aclaración del PO sobre las fechas de tareas)  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- Crear mediante EF Core: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddTaskUpdatedAt.cs`
- Crear mediante EF Core: `Mycroft.Server/Infrastructure/Persistence/Migrations/[timestamp]_AddTaskUpdatedAt.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- Modificar: `.github/context/database/DB_Module_Workspace.md`

**Descripción**:
Mapear `UpdatedAt` como `datetime2` nullable y generar una migración reversible que agregue la columna a `Tasks` sin valor por defecto ni backfill, ya que el sistema no conserva una fecha de actualización histórica y esta HU no incorpora operaciones de edición. Documentar la columna en el diccionario Workspace. Generar y revisar la migración sin aplicarla a ninguna base de datos ni añadir migración automática al arranque.

**Criterios de aceptación**:
- [ ] EF Core persiste `Tasks.UpdatedAt` como `datetime2 NULL`, sin default ni backfill.
- [ ] La migración `Down` elimina la columna y el snapshot coincide con el modelo resultante.
- [ ] `.github/context/database/DB_Module_Workspace.md` documenta `Tasks.UpdatedAt` como nullable y explica que se establecerá cuando exista un flujo de actualización.
- [ ] No se asigna ni actualiza `UpdatedAt` desde los flujos existentes de creación o cambio de estado.
- [ ] La migración no se aplica a ninguna base de datos y no se añade `Database.Migrate()` ni equivalente al arranque.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/context/database/DB_Module_CrossCutting.md`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/TaskConfiguration.cs`
- `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`
- `spec.md`

### [EP003-HU03.7-T04] [Refactorización] Proyectar CreatedAt en la consulta Dapper de tareas

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T02, EP003-HU03.7-T03  
**Criterios de aceptación cubiertos**: CA-7, CA-8  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`

**Descripción**:
Incluir `t.CreatedAt` en la proyección SQL parametrizada que alimenta `TaskListItemResponse`. Mantener Dapper para esta lectura, así como los filtros, el aislamiento por organización, la ordenación y la paginación existentes; no añadir acceso a datos al Controller.

**Criterios de aceptación**:
- [ ] Cada fila del listado leído por Dapper contiene la fecha persistida y se mapea al campo `CreatedAt` del contrato.
- [ ] Los filtros, permisos/aislamiento por organización, ordenación y paginación actuales no cambian.
- [ ] La consulta no modifica datos y no introduce una ruta HTTP nueva.
- [ ] Las pruebas de Infrastructure existentes y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Application/Contracts/Tasks/TaskListResponse.cs`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`
- `spec.md`

## Mycroft.Server

No se requiere una tarea independiente de Controller: `TasksController` ya expone el listado autenticado y delega en Application. El endpoint existente devolverá el contrato ampliado mediante T02 y T04; no se añade ruta, permiso ni operación de edición/guardado.

## Frontend

### [EP003-HU03.7-T05] [Refactorización] Mostrar la fecha de creación en el grid

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T04  
**Criterios de aceptación cubiertos**: CA-7, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/types/taskDto.ts`
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`

**Descripción**:
Ampliar el tipo de cada fila con `createdAt` y añadir la columna «Fecha de creación» al grid. Presentar el valor en formato exacto `dd/MM/yyyy`, sin cambiar filtros, ordenación, paginación, rutas ni otros campos. Extender la prueba existente del listado para cubrir la columna/formato con la respuesta de API.

**Criterios de aceptación**:
- [ ] El tipo TypeScript del elemento de listado incluye la fecha que devuelve el contrato de API.
- [ ] La tabla presenta «Fecha de creación» para cada tarea en formato `dd/MM/yyyy`.
- [ ] La conversión de fecha no desplaza el día mostrado por diferencias de zona horaria.
- [ ] Se conservan las interacciones y los datos actuales del grid salvo la columna solicitada.
- [ ] Las pruebas frontend existentes relevantes, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `mycroft.client/src/features/tasks/types/taskDto.ts`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`
- `.github/docs/functional-requirement/RF08_Task_Grid_Filter.md`
- `spec.md`

### [EP003-HU03.7-T06] [Refactorización] Renombrar la opción del menú a Gestión de Tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.tsx`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.test.tsx`

**Descripción**:
Cambiar únicamente la etiqueta de la opción que navega a `/tasks`, dentro del desplegable, de «Tareas» a «Gestión de Tareas». Mantener el botón superior «Tareas», las demás opciones, el orden, rutas, permisos por rol, foco/teclado y comportamiento del menú; actualizar las aserciones de accesibilidad existentes.

**Criterios de aceptación**:
- [ ] La opción del desplegable se anuncia como «Gestión de Tareas» y conserva `href="/tasks"`.
- [ ] El control superior sigue rotulado «Tareas».
- [ ] Papelera, Gestión de proyectos, visibilidad por rol, navegación y manejo de foco/teclado conservan su comportamiento.
- [ ] Las pruebas de `PrivateNavigation` y `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `mycroft.client/src/layouts/PrivateNavigation.tsx`
- `mycroft.client/src/layouts/PrivateNavigation.test.tsx`
- `spec.md`

### [EP003-HU03.7-T07] [Refactorización] Marcar los campos obligatorios de creación

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-2, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`

**Descripción**:
Mostrar un asterisco junto a las etiquetas de título, descripción, horas estimadas, proyecto y estado, que son obligatorios según el validador actual. Mostrar también la marca de motivo solo mientras el estado sea `Blocked`, cuando ya es obligatorio. Reutilizar el estilo existente `quick-create-form__required`; no cambiar validaciones, atributos de obligatoriedad, campos opcionales ni payload.

**Criterios de aceptación**:
- [ ] Las cinco etiquetas de campos obligatorios muestran `*`.
- [ ] «Motivo del bloqueo» muestra `*` solo cuando el estado seleccionado es `Blocked`.
- [ ] No se marca ningún campo opcional ni se modifica la validación/payload del formulario.
- [ ] Las pruebas del modal verifican la visibilidad de las marcas, incluida la condición de `Blocked`.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF03_Task_Engine.md`
- `Mycroft.Server/Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.css`
- `spec.md`

### [EP003-HU03.7-T08] [Refactorización] Añadir editar, eliminar e historial a las acciones del grid

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.7-T05  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5, CA-6, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskDataGrid.css`
- Crear: `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- Crear: `mycroft.client/src/features/tasks/components/TaskEditModal.css`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`

**Descripción**:
Completar la columna «Acciones» con un botón minimalista de lápiz y tooltip «Editar», el botón «Eliminar» ya conectado al borrado lógico vigente y un control que abra `/tasks/{taskId}/history` para la fila. Crear el modal mínimo asociado a la tarea seleccionada y abrirlo desde Editar; esta HU solo contempla abrir/cerrar el modal, por lo que no incluir campos editables, petición de actualización ni guardado. Reutilizar la navegación de historial existente y no cambiar su autorización ni el comportamiento de papelera. No introducir una dependencia de iconos.

**Criterios de aceptación**:
- [ ] Cada fila muestra los controles Editar (icono de lápiz con tooltip «Editar»), Eliminar e Historial.
- [ ] Historial navega al identificador de tarea de la fila seleccionada y conserva la ruta, permisos y vista existentes.
- [ ] Editar abre y permite cerrar el modal asociado a esa tarea; no modifica ni persiste datos y no realiza llamadas API.
- [ ] Eliminar conserva el borrado lógico, confirmación, errores, permisos y actualización de lista existentes.
- [ ] Las pruebas frontend relevantes verifican los destinos/acciones por fila y que Editar no envía cambios.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF05_Trash_Management.md`
- `.github/docs/functional-requirement/RF06_Audit_Logs.md`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.tsx`
- `mycroft.client/src/features/tasks/components/TaskDataGrid.css`
- `mycroft.client/src/features/tasks/components/TaskHistoryPage.tsx`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`
- `spec.md`

### [EP003-HU03.7-T09] [Refactorización] Aplicar ancho responsive a Home pública y páginas privadas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-9, CA-10, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- Modificar: `mycroft.client/src/layouts/PrivateAppLayout.css`

**Descripción**:
Ajustar el contenedor de Home pública (`/`) y el shell privado común para usar el 100% del viewport cuando mida 1366 px o menos, incluidos dispositivos móviles, y el 80% por encima de 1366 px. Las páginas privadas actuales y placeholders heredan el mismo ancho. No modificar `AuthLayout` ni estilos de autenticación: `/login` y `/register` deben conservar apariencia, dimensiones y comportamiento. La adaptación del ancho no cambia rutas, permisos, datos ni interacciones. Mantener para vistas privadas de EP002 la identidad visual de Home pública definida por `PublicHomePage.css` y `PublicHomePage.tsx`, sin restilizar fuera del ancho pedido.

**Criterios de aceptación**:
- [ ] `/` y las rutas privadas usan el 100% del viewport con ancho de 1366 px o inferior, y el 80% por encima de 1366 px.
- [ ] `/login` y `/register` conservan su layout, ancho, apariencia y comportamiento actuales.
- [ ] Los estilos, marca/logos, colores y fuentes de las vistas privadas de EP002 siguen la referencia vigente de Home pública; solo se ajusta el ancho solicitado.
- [ ] No cambian rutas, permisos, datos ni interacciones funcionales.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores; se comprueba el breakpoint en 1366 px, por encima de 1366 px y en un viewport móvil.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.css`
- `mycroft.client/src/layouts/PrivateAppLayout.tsx`
- `mycroft.client/src/features/auth/components/AuthLayout.css`
- `mycroft.client/src/App.tsx`
- `spec.md`