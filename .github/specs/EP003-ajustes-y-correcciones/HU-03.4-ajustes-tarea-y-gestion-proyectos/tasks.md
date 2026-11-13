# HU-03.4 — Ajustes de creación de tareas y gestión de proyectos

## Resumen
- Total de tareas: 11
- Capas afectadas: Domain, Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 21 (incluidos tests y artefactos de migración)
- Archivos a modificar: 17
- Estimación total: 15-18 horas (aproximadamente 2 días)

## Advertencias de contexto
- Existen `.github/context/architecture.md`, `.github/context/coding-standards.md` y `.github/context/database/DB_Module_Workspace.md`.
- No existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; usar los patrones comprobables del código actual y registrar la advertencia.
- `GET /api/v1/projects` ya es usado por todos los usuarios autenticados para seleccionar proyectos al crear tareas. Conservar su acceso y limitar las operaciones de gestión a Administrador y Project Manager.
- FE-2 deja el texto y recuperación de errores pendientes según la operación. Las tareas requieren conservar los datos ingresados y mostrar un error recuperable, sin fijar textos nuevos de negocio.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.4-T11 |
| CA-2 | EP003-HU03.4-T11 |
| CA-3 | EP003-HU03.4-T11 |
| CA-4 | EP003-HU03.4-T11 |
| CA-5 | EP003-HU03.4-T10 |
| CA-6 | EP003-HU03.4-T08, EP003-HU03.4-T09, EP003-HU03.4-T10 |
| CA-7 | EP003-HU03.4-T06, EP003-HU03.4-T07, EP003-HU03.4-T10 |
| CA-8 | EP003-HU03.4-T03, EP003-HU03.4-T04, EP003-HU03.4-T06, EP003-HU03.4-T08 |
| CA-9 | EP003-HU03.4-T03, EP003-HU03.4-T04, EP003-HU03.4-T06, EP003-HU03.4-T09 |
| CA-10 | EP003-HU03.4-T08, EP003-HU03.4-T09 |
| CA-11 | EP003-HU03.4-T02, EP003-HU03.4-T03, EP003-HU03.4-T06, EP003-HU03.4-T08, EP003-HU03.4-T09 |
| CA-12 | EP003-HU03.4-T01, EP003-HU03.4-T03, EP003-HU03.4-T09 |
| CA-13 | EP003-HU03.4-T01, EP003-HU03.4-T06, EP003-HU03.4-T08 |
| CA-14 | EP003-HU03.4-T01, EP003-HU03.4-T04, EP003-HU03.4-T05 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)

## Domain

### [EP003-HU03.4-T01] [Refactorización] Hacer opcional el cliente del proyecto

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-8, CA-9, CA-12, CA-13, CA-14  
**Estimación**: 1 hora

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Project.cs`
- Crear: `Mycroft.Server/Domain/Repositories/IProjectRepository.cs`

**Descripción**: Cambiar `Project.ClientId` a nullable sin modificar `Project.Id` ni las FK GUID existentes. Definir el contrato de persistencia de proyectos para crear, renombrar y marcar como eliminados, de modo que cada operación reciba o derive explícitamente el `OrganizationId`; no incluir cliente, presupuesto ni miembros en el contrato de gestión.

**Criterios de aceptación**:
- [ ] `Project.ClientId` admite `null`; `Project.Id`, `Task.ProjectId`, `Release.ProjectId` y `ProjectUser.ProjectId` conservan GUID.
- [ ] La interfaz de repositorio permite las operaciones requeridas sin exponer acceso a EF Core ni SQL desde Application.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

## Application

### [EP003-HU03.4-T02] [Creación] Definir contratos y validación de proyectos

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T01  
**Criterios de aceptación cubiertos**: CA-6, CA-11, CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Projects/CreateProjectRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Projects/UpdateProjectRequest.cs`
- Crear: `Mycroft.Server/Application/Validators/Projects/CreateProjectRequestValidator.cs`
- Crear: `Mycroft.Server/Application/Validators/Projects/UpdateProjectRequestValidator.cs`

**Descripción**: Definir solicitudes separadas de alta y renombrado cuyo único campo aportado por el usuario sea `Name`. Validar el nombre requerido y el máximo de 150 caracteres definido por la configuración actual de `Project`.

**Criterios de aceptación**:
- [ ] Ningún contrato de escritura acepta `Id`, `OrganizationId`, `ClientId`, presupuesto o miembros.
- [ ] Ambas solicitudes rechazan nombre vacío o mayor a 150 caracteres.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

### [EP003-HU03.4-T03] [Creación] Orquestar la gestión de proyectos

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T01, EP003-HU03.4-T02  
**Criterios de aceptación cubiertos**: CA-8, CA-9, CA-11, CA-12  
**Estimación**: 2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Projects/IProjectManagementService.cs`
- Crear: `Mycroft.Server/Application/Services/Projects/ProjectManagementService.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`
- Crear: `tests/Unit/Application/Tasks/ProjectManagementServiceTests.cs`

**Descripción**: Implementar la orquestación de creación, renombrado y borrado lógico usando `IProjectRepository`, el lector de proyectos existente y `ICurrentUser`. El servidor genera `Guid.NewGuid()` para cada proyecto nuevo y asigna la organización desde la sesión; el borrado cambia `IsDeleted` sin borrar relaciones ni historial. Registrar servicio y validadores en DI manual.

**Criterios de aceptación**:
- [ ] Crear proyecto persiste solo el nombre como dato proporcionado, un GUID generado por servidor, el `OrganizationId` de la sesión y `ClientId = null`.
- [ ] Renombrar y borrar requieren que el proyecto pertenezca a la organización autenticada; un ID ajeno o inexistente no modifica datos.
- [ ] Borrar marca `IsDeleted` y no elimina físicamente el proyecto ni sus relaciones.
- [ ] Tests cubren creación, aislamiento organizacional, renombrado, borrado lógico y validación.
- [ ] Servicio y validadores quedan registrados explícitamente en `Application/DependencyInjection.cs`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

## Infrastructure

### [EP003-HU03.4-T04] [Creación] Persistir gestión de proyectos con EF Core

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T01, EP003-HU03.4-T03  
**Criterios de aceptación cubiertos**: CA-8, CA-9, CA-14  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/ProjectRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectConfiguration.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Crear: `tests/Unit/Infrastructure/Workspace/ProjectRepositoryTests.cs`

**Descripción**: Implementar altas, renombrados y borrados mediante EF Core. Aplicar siempre filtro compuesto por ID y `OrganizationId`; conservar la FK compuesta de cliente/organización, configurando `ClientId` opcional. Rechazar renombrado y borrado de proyectos archivados. Mantener el repositorio Dapper existente y excluir proyectos eliminados o archivados de las lecturas.

**Criterios de aceptación**:
- [ ] Las escrituras usan EF Core y no agregan SQL directo en Controller o Application.
- [ ] La configuración permite `ClientId = null` y conserva la relación compuesta y el tipo GUID de `Project.Id`.
- [ ] Las operaciones de actualización y borrado filtran por `OrganizationId`; el borrado persiste `IsDeleted = true`.
- [ ] Tests verifican aislamiento y borrado lógico; no hay borrado físico.
- [ ] El repositorio queda registrado en `Infrastructure/DependencyInjection.cs`.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

### [EP003-HU03.4-T05] [Migración] Permitir `ClientId` nulo preservando datos

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T01, EP003-HU03.4-T04  
**Criterios de aceptación cubiertos**: CA-13, CA-14  
**Estimación**: 1 hora

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_MakeProjectClientOptional.cs`
- Crear: `Mycroft.Server/Infrastructure/Persistence/Migrations/<timestamp>_MakeProjectClientOptional.Designer.cs`
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Migrations/MycroftDbContextModelSnapshot.cs`

**Descripción**: Generar y revisar una migración EF Core que altere `Projects.ClientId` para aceptar `NULL`, manteniendo las asociaciones existentes, claves, restricciones y tipos GUID. No asignar clientes por defecto ni aplicar la migración a una base de datos.

**Criterios de aceptación**:
- [ ] La migración solo cambia la nulabilidad necesaria y no transforma los valores existentes.
- [ ] El modelo snapshot refleja `ClientId` nullable y conserva tipos GUID de PK/FK.
- [ ] La migración se genera y revisa como artefacto; no se ejecuta `database update` ni se autoaplica al iniciar la API.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

## Mycroft.Server

### [EP003-HU03.4-T06] [Creación] Exponer operaciones protegidas de proyectos

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T02, EP003-HU03.4-T03, EP003-HU03.4-T04, EP003-HU03.4-T05  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-9, CA-11, CA-13  
**Estimación**: 2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Program.cs`
- Modificar: `Mycroft.Server/Controllers/ProjectsController.cs`
- Crear: `tests/Unit/API/ProjectsControllerTests.cs`

**Descripción**: Añadir endpoints REST para crear, renombrar y eliminar proyectos, invocando exclusivamente `IProjectManagementService`. Configurar autorización para los valores numéricos existentes del claim JWT `Role` (`2` Manager y `3` Admin); mantener `GET /api/v1/projects` disponible para los usuarios autenticados que necesitan el selector de tareas. Devolver respuestas HTTP coherentes con los patrones actuales de validación y not-found.

**Criterios de aceptación**:
- [ ] Solo Manager/Admin pueden invocar endpoints de gestión; empleados u otros roles reciben 403. El GET existente conserva el acceso autenticado requerido por creación de tareas.
- [ ] El Controller no accede a repositorios, `DbContext` ni SQL.
- [ ] Las solicitudes de creación/renombrado solo contienen nombre; la API no acepta `OrganizationId`, cliente, presupuesto o miembros como datos controlados por usuario.
- [ ] Tests verifican rutas, autorización, códigos de validación/not-found y que el identificador de proyecto permanece GUID.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`

## Frontend

### [EP003-HU03.4-T07] [Refactorización] Exponer rol de sesión para autorización visual

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-7  
**Estimación**: 1 hora

**Archivos**:
- Modificar: `mycroft.client/src/shared/auth/AuthSessionContext.ts`
- Modificar: `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`
- Modificar: `mycroft.client/src/shared/auth/AuthSessionProvider.test.tsx`

**Descripción**: Derivar del JWT el rol numérico `Role` y exponerlo en el contexto de sesión para controlar visibilidad del menú y acceso a ruta. Un token malformado o con rol desconocido no concede acceso. Este dato del cliente es solo presentación; la autorización efectiva permanece en la API.

**Criterios de aceptación**:
- [ ] El contexto distingue Admin (`3`) y Manager (`2`) de otros roles, sin guardar estado de rol independiente del token.
- [ ] Logout limpia el rol junto con el token; token inválido/desconocido no habilita gestión.
- [ ] Tests cubren roles autorizados, no autorizados y cierre de sesión.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`
- `mycroft.client/src/shared/auth/AuthSessionContext.ts`
- `Mycroft.Server/Infrastructure/Security/JwtTokenService.cs`

### [EP003-HU03.4-T08] [Creación] Añadir cliente API y hooks de proyectos

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T06  
**Criterios de aceptación cubiertos**: CA-6, CA-8, CA-9, CA-10, CA-11  
**Estimación**: 2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/projects/services/projectsApi.ts`
- Crear: `mycroft.client/src/features/projects/services/projectsApi.test.ts`
- Crear: `mycroft.client/src/features/projects/types/projectDto.ts`
- Crear: `mycroft.client/src/features/projects/hooks/useProjectManagement.ts`
- Modificar: `mycroft.client/src/features/tasks/hooks/useProjects.ts`
- Modificar: `mycroft.client/src/features/tasks/types/taskDto.ts`

**Descripción**: Centralizar lectura y mutaciones de proyectos en un servicio de la feature `projects`, con tipos GUID serializados como string y solicitudes de escritura limitadas a `name`. Reutilizar la consulta de proyectos existente para el selector de tareas; invalidar/actualizar la misma clave de TanStack Query tras crear, renombrar o eliminar, de modo que al abrir luego el modal se cargue la lista vigente.

**Criterios de aceptación**:
- [ ] El servicio implementa lectura y alta/renombrado/borrado lógico mediante los endpoints acordados con backend y adjunta el token.
- [ ] Los contratos del cliente no envían `id`, `organizationId`, cliente, presupuesto ni miembros en alta/renombrado; `ProjectDto.id` y `projectId` siguen siendo string GUID.
- [ ] La mutación invalida o actualiza la consulta compartida usada por `useProjects`; no acopla el ciclo de vida del modal al de la pantalla de gestión.
- [ ] Tests del servicio verifican métodos, payload de nombre únicamente, GUID y errores HTTP.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/src/features/tasks/hooks/useProjects.ts`

### [EP003-HU03.4-T09] [Creación] Crear pantalla independiente de gestión de proyectos

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T08  
**Criterios de aceptación cubiertos**: CA-6, CA-8, CA-9, CA-10, CA-11, CA-12  
**Estimación**: 2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/projects/components/ProjectManagementPage.tsx`
- Crear: `mycroft.client/src/features/projects/components/ProjectManagementPage.css`
- Crear: `mycroft.client/src/features/projects/components/ProjectManagementPage.test.tsx`

**Descripción**: Construir una página privada separada del modal «Nueva tarea», con listado y flujos de alta, renombrado y confirmación de borrado. Cada formulario captura solo el nombre; no presenta ni solicita el GUID. Mantener estado de formulario ante fallos y mostrar estados de carga, vacío y error.

**Criterios de aceptación**:
- [ ] La pantalla permite consultar, crear, renombrar y eliminar proyectos usando únicamente el nombre como dato editable.
- [ ] La confirmación de eliminación precede al borrado lógico; la interfaz no sugiere que las tareas o el historial asociados se eliminan.
- [ ] Los fallos muestran un mensaje recuperable sin perder el nombre ingresado.
- [ ] Crear un proyecto no abre, cierra ni reinicia el modal de tarea; se usa desde una apertura posterior del modal.
- [ ] Tests verifican estados de carga/vacío/error, alta, renombrado y confirmación/cancelación de borrado.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`

### [EP003-HU03.4-T10] [Refactorización] Integrar gestión en menú y rutas privadas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.4-T07, EP003-HU03.4-T09  
**Criterios de aceptación cubiertos**: CA-5, CA-6, CA-7  
**Estimación**: 1 hora

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.tsx`
- Modificar: `mycroft.client/src/layouts/PrivateNavigation.test.tsx`

**Descripción**: Registrar la ruta independiente de gestión y agregar «Gestión de proyectos» al menú desplegable Tareas entre «Tareas» y «Papelera». Mostrar la opción y permitir la ruta solo a Admin/Manager; conservar las rutas y comportamiento actuales de Tareas y Papelera.

**Criterios de aceptación**:
- [x] El orden visible es Tareas, Gestión de proyectos, Papelera.
- [x] Admin/Manager pueden abrir la ruta de gestión; otros roles no ven el acceso y son redirigidos si navegan directamente.
- [x] La navegación actual a Tareas, historial y Papelera no cambia.
- [x] Tests cubren el orden, la visibilidad por rol y la protección de ruta.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/layouts/PrivateNavigation.tsx`

### [EP003-HU03.4-T11] [Refactorización] Aclarar obligatoriedad y estilos del modal

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.css`
- Crear: `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`

**Descripción**: Limitar el cambio al formulario «Nueva tarea». Identificar Proyecto como requerido de forma visible y accesible; deshabilitar Crear tarea mientras falte o sea inválido cualquier campo obligatorio, además de conservar las condiciones actuales de carga/ausencia de proyectos y envío pendiente. Aplicar los colores aprobados a las acciones habilitadas; conservar el estilo deshabilitado vigente y el comportamiento de cancelar sin crear.

**Criterios de aceptación**:
- [ ] Proyecto tiene indicación accesible de obligatoriedad y no permite enviar sin seleccionar un proyecto existente.
- [ ] Crear tarea se habilita solo con título, descripción, horas y proyecto válidos; sin proyectos, durante carga/error o durante envío sigue deshabilitada.
- [ ] Crear habilitada usa fondo `#DFF1E4` y texto `#24553A`; deshabilitada conserva su estilo actual.
- [ ] Cancelar usa fondo `#FBE5E1` y texto `#713B32`, cierra el modal y no ejecuta la mutación.
- [ ] Tests verifican estados habilitado/deshabilitado, requisito de proyecto y cancelación sin creación.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`