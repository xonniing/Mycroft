# Informe de Coherencia — EP003-HU-03.5

## Resumen Ejecutivo
- Estado general: ⚠️ Coherente, con dos advertencias de verificación técnica.
- Bloqueantes encontrados: 0.
- Advertencias encontradas: 2.
- Preguntas funcionales abiertas: 0.

## Contexto consultado

Se revisaron `spec.md`, `tasks.md`, `.github/copilot-instructions.md`, `.github/context/architecture.md`, `.github/context/coding-standards.md`, `.github/context/database/DB_Module_Workspace.md` y `.github/context/database/DB_Module_Identity.md`, además de RF13, HU-03.4 y HU-02.3. También se contrastaron el servicio y repositorios actuales, la configuración EF de `Project`, el hook de React Query, la prueba de pantalla y el proyecto de tests.

No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. El directorio de contexto solo contiene arquitectura, estándares y los módulos de base de datos. Las tareas reconocen esta limitación y se apoyan en archivos y patrones existentes.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los seis criterios de aceptación CA-1 a CA-6 tienen cobertura en T01 o T02.
- ✅ Las dos tareas se limitan a verificar/corregir la persistencia SQL y el refresco del listado; no reimplementan la gestión completa de proyectos de HU-03.4.
- ✅ El mensaje genérico, los permisos, el aislamiento por organización, el GUID generado por servidor y los contratos vigentes se preservan.
- ✅ T02 depende de T01 para probar la actualización del listado a partir de un proyecto realmente persistido.

### Arquitectura Backend y acceso a datos
- ✅ T01 se limita a Infrastructure y a las pruebas existentes. No introduce servicios, repositorios, controladores ni contratos nuevos, por lo que no requiere tareas adicionales de DI ni validadores.
- ✅ El flujo actual coincide con la arquitectura: `ProjectManagementService` obtiene GUID y `OrganizationId` de la sesión, `ProjectRepository` escribe con EF Core y `ProjectReadRepository` consulta con Dapper.
- ✅ El controlador de proyectos invoca el servicio de Application y mantiene autorización por rol en las operaciones de gestión; las tareas no proponen acceso a `DbContext` desde el controlador.
- ✅ La consulta Dapper filtra por organización, `IsDeleted = 0` e `IsArchived = 0`.

### Entity Framework Core y base de datos
- ✅ No se propone una entidad nueva ni una migración nueva. La migración existente `20261113195157_MakeProjectClientOptional` es la referencia; las tareas prohíben duplicarla y prohíben autoaplicar migraciones al iniciar la API.
- ✅ `ProjectConfiguration` declara `ClientId` nullable y conserva la relación FK compuesta con `OrganizationId`. La FK no debe eliminarse.
- ✅ El esquema Workspace documenta `Projects.ClientId` como FK nullable y `Project.Id`/sus relaciones como GUID.
- ✅ La consulta de solo lectura al SQL Server local confirma `Projects.ClientId.is_nullable = 1` y la FK `FK_Projects_Clients_ClientId_OrganizationId`.

### Arquitectura Frontend y convenciones
- ✅ T02 se limita a la feature `projects`, al hook existente y a su prueba de componente; el componente usa el hook en lugar de llamar directamente a la API.
- ✅ El hook actual invalida la clave compartida `['projects', accessToken]` al completar con éxito la mutación, que es la consulta compartida con el selector de tareas.
- ✅ No se añaden campos, interacciones ni cambios visuales. Si se modifica la pantalla privada EP003, se conserva la identidad visual ya aprobada en HU-03.4.

## Verificaciones posteriores a la revisión

- ✅ `Mycroft.Server/Program.cs` genera una clave RSA efímera solo en `Development` cuando no existe configuración JWT. No cambia la validación JWT ni la autorización de los endpoints; una configuración parcial continúa fallando y producción no recibe valores por defecto.
- ✅ Se reconstruyó el servicio `mycroft-api`; permanece arriba y escucha en `http://localhost:8080`.
- ✅ `GET /api/v1/projects` sin token devuelve `401`, confirmando que no se deshabilitó la autenticación.
- ✅ Se creó una cuenta local de prueba y se reprodujo el flujo completo: registro `204`, login `200`, creación `POST /api/v1/projects` `201`, y lectura posterior `GET /api/v1/projects` `200`.
- ✅ SQL Server confirma que la fila creada conserva el GUID, el nombre y el `OrganizationId` del usuario, con `ClientId = NULL`; se mantiene la FK compuesta esperada.
- ✅ El proyecto apareció en el listado de gestión tras la creación y en el selector del modal de nueva tarea. Tras recargar, la SPA requiere volver a iniciar sesión porque el token se guarda en memoria; tras login, el proyecto siguió presente.
- ✅ `dotnet build Mycroft.Server/Mycroft.Server.csproj --no-restore` pasó.
- ✅ `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj --no-restore`: 121 de 121 pruebas pasaron.
- ✅ Pruebas frontend de `ProjectManagementPage` y `projectsApi`: 9 de 9 pasaron; `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasaron.
- ℹ️ La cuenta de prueba y el proyecto «Proyecto verificación HU-03.5» permanecen en la base local para inspección.
- ✅ Se comprobó que Azure tenía aplicadas migraciones solo hasta `20261017101730_AddAuthenticationChallenges`, mientras el repositorio contiene cinco migraciones posteriores.
- ✅ `.github/workflows/deploy-aca.yml` ahora instala EF Core CLI 10.0.11 y ejecuta `database update` usando el secreto `MYCROFT_CONNECTION_STRING` antes de actualizar la Container App. El DbContext design-time factory consume `CONNECTION_STRING` y no necesita iniciar la API ni configurar JWT.
- ℹ️ Este entorno no ejecutó la acción de GitHub ni aplicó migraciones a Azure. La primera ejecución del workflow debe confirmar el paso y el nuevo historial en la base.

## Advertencias ⚠️

### Pruebas SQL Server
- ⚠️ La persistencia se comprobó manualmente contra SQL Server, pero `tests/Unit/Mycroft.Server.UnitTests.csproj` solo referencia EF Core InMemory y no hay un harness de integración SQL Server en los tests encontrados. La prueba actual `ProjectRepositoryTests` no reproduce automáticamente la configuración real de la FK/nulabilidad.
- **Recomendación**: concretar si la verificación será una prueba de integración SQL Server con infraestructura existente/añadida, o una prueba HTTP manual documentada contra la base local. No afirmar compatibilidad con SQL Server basándose solo en InMemory.

### Refresco de TanStack Query
- ⚠️ La prueba actual de `ProjectManagementPage` sustituye `useProjectManagement` por un mock. El flujo manual confirmó la invalidación real y la actualización del listado, pero todavía no hay una prueba automatizada del hook que verifique la clave compartida.
- **Recomendación**: ejercitar el hook con un `QueryClient` real y API mockeada, o aclarar que T02 solo valida la presentación mientras una prueba específica cubre la invalidación.

## Bloqueantes ❌

- Ninguno. No se proponen violaciones de capas, acceso a datos desde Controllers, inyección de implementaciones concretas, nuevos servicios/repositorios sin registro DI, cambios de entidad sin migración, ni una segunda instancia de `MycroftDbContext`.

## Preguntas ❓

- Ninguna funcional abierta. El PO confirmó HU-03.5, el alcance limitado a persistencia/disponibilidad posterior, el mensaje genérico y la decisión de mantener autenticación activa en local.
- La causa del fallo sigue siendo una incógnita técnica; se debe identificar durante T01, no asumirla en la spec.

---

**Acción recomendada**: la causa local del mensaje fue la API detenida por falta de configuración JWT y quedó corregida con una clave efímera exclusiva de `Development`; la creación se verificó de extremo a extremo. Para cerrar toda la cobertura de T01/T02 quedan las pruebas automatizadas de SQL Server e invalidación del hook. Las advertencias no bloquean la funcionalidad verificada.