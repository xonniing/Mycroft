# Informe de Coherencia — HU-03.4

## Resumen Ejecutivo
- Estado general: ✅ Implementación finalizada y revisada; quedan advertencias no bloqueantes.
- Bloqueantes encontrados: 0.
- Advertencias pendientes: 4.
- Preguntas abiertas al PO: 0.
- Estimación total: 15–18 horas; el resumen de `tasks.md` coincide con la suma de T01–T11.

## Contexto consultado

Se revisaron `.github/agents/clarifier.md`, `spec.md`, `tasks.md`, `.github/copilot-instructions.md`, `.github/context/architecture.md`, `.github/context/coding-standards.md` y los cuatro módulos existentes de `.github/context/database/`: `DB_Module_Workspace.md`, `DB_Module_Identity.md`, `DB_Module_Core_Tracking.md` y `DB_Module_CrossCutting.md`. Para validar los puntos dependientes del estado actual se consultaron RF13, `Program.cs`, `JwtTokenService`, `ProjectsController`, los registros DI, `ProjectManagementService`, `ProjectReadRepository` y los dos archivos de Home pública indicados por el PO.

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. `tasks.md` reconoce su ausencia y propone seguir patrones verificables del repositorio; para esas áreas se aplicaron los contextos disponibles y la guía del clarifier.

## Validaciones ✅

### Spec ↔ Tasks y aclaraciones del PO
- ✅ La tabla de trazabilidad relaciona CA-1 a CA-14 con T01–T11; no se aprecia funcionalidad planificada ajena al alcance.
- ✅ T11 limita los cambios de tarea al formulario de creación. T09 define gestión en pantalla independiente y T10 conserva Tareas y Papelera, insertando Gestión de proyectos en el orden requerido.
- ✅ La spec registra la decisión del PO de excluir proyectos archivados del listado y de las operaciones. T04 pide excluir archivados y eliminados de lecturas, y rechazar renombrado y borrado de archivados. El GET existente de `ProjectReadRepository` filtra `OrganizationId`, `IsDeleted = 0` e `IsArchived = 0`; T08 reutiliza la lectura para el selector.
- ✅ La spec registra que la pantalla EP003 debe aplicar la identidad visual de `PublicHomePage.css` y `PublicHomePage.tsx`; T09 incluye ambos archivos como contexto. RF13 por sí sola limita la directriz visual a EP002, por lo que la nota específica de HU-03.4 es necesaria y prevalece para esta HU.
- ✅ T02 limita los contratos de escritura a `Name`; T03 genera el GUID en servidor y obtiene `OrganizationId` de sesión. T01/T04/T05 cubren `ClientId` nullable y una migración que preserva datos y GUID existentes.
- ✅ Los flujos de error requieren mostrar un error recuperable y conservar el nombre cuando sea posible, sin fijar mensajes de negocio no aprobados.

### Arquitectura Backend, acceso a datos y EF Core
- ✅ La dirección de dependencias es coherente: interfaz de repositorio en Domain (T01), contratos, validadores y servicio en Application (T02–T03), persistencia en Infrastructure (T04–T05) y endpoints en API (T06). No se identifican ciclos ni dependencias hacia capas externas desde Domain.
- ✅ T03 contempla registro explícito de `IProjectManagementService` y validadores en `Application/DependencyInjection.cs`; T04 incluye registro de `IProjectRepository` en `Infrastructure/DependencyInjection.cs`. La inyección está planteada mediante interfaces.
- ✅ Las escrituras usan EF Core y la lectura existente permanece en Dapper; los Controllers invocan únicamente el servicio de Application y no acceden a repositorios, DbContext ni SQL.
- ✅ La organización se obtiene de la sesión y se aplica en operaciones y lecturas. El modelo Workspace exige preservar la relación compuesta de cliente/organización y las relaciones históricas.
- ✅ Se conserva un solo `MycroftDbContext`. T05 incluye migración y snapshot, preserva los valores existentes y prohíbe aplicar la migración o autoaplicarla al iniciar la API. La configuración actual declara `Project.Id` como `ValueGeneratedNever`, consistente con la generación explícita del GUID en T03.

### Autenticación, autorización y Frontend
- ✅ T06 conserva el GET para usuarios autenticados y limita la gestión a Admin/Manager; el GET no debe quedar bajo la política de rol de gestión.
- ✅ El JWT actual emite el claim literal `Role` con valor numérico; T07 deriva el rol del token solo para presentación y mantiene la autorización efectiva en servidor.
- ✅ T07–T10 respetan la estructura feature-based: servicio, tipos y hook en `features/projects/`, página en `components/`, y ruta/navegación en los puntos existentes. Las llamadas HTTP quedan en el servicio; se reutiliza TanStack Query y se contempla actualizar la consulta compartida del selector.
- ✅ T09 incluye estados de carga, vacío y error, preservación de la entrada en fallos, confirmación de borrado y separación del ciclo de vida del modal de tareas.

### Estimación
- ✅ La suma de T01–T11 es 15–18 horas y coincide con el resumen actual de `tasks.md`.

## Estado tras implementación

- ✅ T01–T11 implementadas: `ClientId` nullable; contratos, validación, servicio, repositorio, endpoints y registro DI; migración generada; rol de sesión; API y hooks frontend; pantalla de gestión; ruta y menú; ajustes del modal de tareas.
- ✅ La navegación muestra «Tareas», «Gestión de proyectos» y «Papelera» en ese orden. La pantalla limita el acceso visual a Manager/Admin y los endpoints de gestión aplican autorización de servidor. El GET continúa disponible a usuarios autenticados.
- ✅ Se excluyen proyectos archivados y eliminados del lector existente; las pruebas de repositorio verifican que archivados no se renombren ni se borren. La pantalla EP003 usa la identidad visual de Home pública. Se conserva el comportamiento de `/`, `/login` y `/register`.
- ✅ La revisión de código encontró 0 bloqueantes y 3 advertencias técnicas; este informe añade además la advertencia de documentación API del clarifier original.
- ✅ Verificaciones reportadas: `dotnet build Mycroft.slnx`; 121 tests backend; 112 tests frontend; `npm run build --prefix mycroft.client`; `npm run lint --prefix mycroft.client`; `git diff --check`.
- ✅ La migración `20261113195157_MakeProjectClientOptional` se generó y revisó, pero no se aplicó a ninguna base de datos.
- ℹ️ En `tasks.md` están marcados los criterios de aceptación de T10. Los checkboxes de T01–T09 y T11 todavía no están sincronizados con este estado de implementación.

## Advertencias ⚠️

### Reversión de la migración
- ⚠️ `MakeProjectClientOptional.Down` restaura `ClientId` como no nullable asignando `Guid.Empty` a valores nulos. La reversión puede fallar por la FK compuesta o sustituir la asociación por un cliente artificial. Definir una precondición de rollback que no fabrique asociaciones.

### Pruebas de autorización HTTP
- ⚠️ `ProjectsControllerTests` verifica los atributos de autorización por reflexión, pero no ejercita el pipeline JWT ni respuestas 401/403. Añadir pruebas de integración para Admin, Manager, Employee, anónimo y GET autenticado.

### Contextos ausentes
- ⚠️ Siguen faltando los cuatro archivos de contexto indicados arriba. La ausencia está documentada en `tasks.md`; basar la implementación en los contextos presentes y patrones comprobables, sin asumir reglas no documentadas.

### Documentación API
- ⚠️ T06 no menciona metadata Swagger/XML comments y las tareas frontend no mencionan JSDoc en funciones exportadas cuando aporte contexto. Son convenciones recomendadas, no bloqueantes.

## Bloqueantes ❌

- Ninguno. La revisión de código no encontró bloqueantes; las advertencias pendientes no impiden el funcionamiento previsto ni cambian los criterios aprobados.

## Preguntas ❓

- Ninguna. El PO ya resolvió la exclusión de archivados y la aplicación de la identidad visual pública a esta pantalla EP003.

---

**Acción requerida**: implementación finalizada, sin bloqueantes. Antes de cerrar la revisión, conviene definir la reversión segura de la migración y añadir cobertura de autorización mediante el pipeline HTTP. Las reglas de archivados, identidad visual y mapeo del claim `Role` quedaron implementadas; no se aplicó la migración.