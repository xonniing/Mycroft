# HU-03.5 — Corregir el guardado de proyectos

## Resumen
- Total de tareas: 2
- Capas afectadas: Infrastructure, Frontend
- Archivos a crear: 0
- Archivos a modificar: 8 como máximo, sujetos al defecto confirmado (incluye pruebas y workflow)
- Estimación total: 4-5 horas

## Advertencias de contexto
- Existen `.github/context/architecture.md`, `.github/context/coding-standards.md` y `.github/context/database/DB_Module_Workspace.md`.
- No existen `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; seguir los patrones comprobables del repositorio.
- En `Development`, `Program.cs` genera una clave RSA efímera cuando no hay configuración JWT. La API permanece protegida; los tokens se invalidan al reiniciar la instancia. Producción y configuraciones JWT parciales no reciben valores por defecto.
- La base local se verificó: `Projects.ClientId` acepta `NULL` y conserva `FK_Projects_Clients_ClientId_OrganizationId`. En Azure faltaban las migraciones posteriores a `20261017101730_AddAuthenticationChallenges`; T01 actualiza el workflow para aplicarlas en el siguiente despliegue. No generar una migración duplicada ni autoaplicar migraciones al iniciar la API.
- Las pruebas actuales del repositorio de proyectos usan EF InMemory; no validan por sí solas restricciones de SQL Server.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP003-HU03.5-T01 |
| CA-2 | EP003-HU03.5-T02 |
| CA-3 | EP003-HU03.5-T01, EP003-HU03.5-T02 |
| CA-4 | EP003-HU03.5-T01, EP003-HU03.5-T02 |
| CA-5 | EP003-HU03.5-T02 |
| CA-6 | EP003-HU03.5-T01, EP003-HU03.5-T02 |

## Tabla de contenidos
- [Infrastructure](#infrastructure)
- [Frontend](#frontend)

## Infrastructure

### [EP003-HU03.5-T01] [Refactorización] Corregir la persistencia de proyectos en SQL Server

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; requiere una API local arrancada con JWT de desarrollo configurado y autenticación activa para la prueba HTTP de extremo a extremo  
**Criterios de aceptación cubiertos**: CA-1, CA-3, CA-4, CA-6  
**Estimación**: 3 horas

**Archivos**:
- Modificar: `Mycroft.Server/Program.cs` (fallback JWT efímero solo en Development cuando no hay configuración)
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/ProjectRepository.cs` (solo si la reproducción confirma un defecto en la escritura EF Core)
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Configurations/Workspace/ProjectConfiguration.cs` (solo si el modelo EF no coincide con el contrato aprobado)
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Workspace/ProjectReadRepository.cs` (solo si el proyecto persistido no aparece en la lectura Dapper)
- Modificar: `tests/Unit/Infrastructure/Workspace/ProjectRepositoryTests.cs`
- Modificar: `.github/workflows/deploy-aca.yml` (aplicar migraciones existentes después de construir la imagen y antes de desplegar la revisión)

**Descripción**:
En `Development`, permitir el arranque de la API con una clave RSA efímera si falta toda la configuración JWT, manteniendo autenticación y autorización activas. Reproducir la creación con un usuario autorizado contra SQL Server y localizar la causa concreta entre escritura EF Core y lectura Dapper; corregir únicamente el defecto confirmado. El historial de Azure confirmó un desfase de cinco migraciones; el workflow aplica las migraciones versionadas existentes usando el secreto SQL después de construir la imagen y antes de desplegar la revisión. La aplicación no autoaplica migraciones al iniciar. No crear una migración duplicada ni modificar la generación de GUID, el aislamiento por organización o las reglas de negocio de HU-03.4. Las escrituras continúan usando EF Core y las lecturas Dapper.

**Criterios de aceptación**:
- [x] Con la API y SQL Server correctamente configurados, un POST válido persiste el proyecto en la organización autenticada; el registro contiene el GUID generado por el servidor, el nombre normalizado y `ClientId = NULL`.
- [x] En `Development` sin JWT configurado, la API arranca con una clave efímera; el GET de proyectos anónimo responde `401` y el flujo de login emite tokens válidos para esa instancia.
- [x] `Projects.ClientId` acepta `NULL` y conserva la FK esperada, según la verificación local del 2026-11-14; la API no ejecuta migraciones al iniciar.
- [ ] El workflow instala EF Core CLI 10.0.11 y aplica las migraciones pendientes con `CONNECTION_STRING` antes de desplegar la revisión. La primera ejecución real del workflow debe confirmar su resultado en Azure.
- [x] Una lectura posterior devuelve el proyecto creado para la misma organización; el filtro existente excluye proyectos archivados y eliminados.
- [ ] Añadir una prueba automatizada contra SQL Server para cubrir el defecto reproducido; las pruebas InMemory no acreditan compatibilidad con SQL Server.
- [x] `dotnet build Mycroft.slnx` y `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.4-ajustes-tarea-y-gestion-proyectos/spec.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.4-ajustes-tarea-y-gestion-proyectos/tasks.md`
- `spec.md`

## Frontend

### [EP003-HU03.5-T02] [Refactorización] Verificar actualización del listado tras crear un proyecto

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP003-HU03.5-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/projects/hooks/useProjectManagement.ts` (solo si falla la invalidación de la consulta compartida)
- Modificar: `mycroft.client/src/features/projects/components/ProjectManagementPage.test.tsx`

**Descripción**:
Añadir cobertura de regresión para la respuesta satisfactoria de creación y la actualización de la consulta compartida usada por la pantalla y el selector de tareas. Reutilizar la lógica existente de TanStack Query; no introducir dependencias ni cambiar el formulario, el contrato HTTP o el mensaje genérico aprobado para errores. Corregir el hook solo si las pruebas demuestran que la consulta no se invalida/refresca correctamente.

**Criterios de aceptación**:
- [x] Tras una creación satisfactoria, la pantalla muestra el proyecto devuelto por la siguiente lectura sin recarga manual.
- [x] Tras recargar y volver a autenticar, la lista procede del servidor y conserva el proyecto; también aparece en el selector de tareas.
- [x] Ante un fallo, se conserva el nombre introducido y se mantiene el mensaje genérico actual; las pruebas existentes pasan.
- [ ] Añadir una prueba automatizada del hook/QueryClient que verifique la invalidación de la consulta compartida; la prueba actual de componente mockea el hook.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF13_Project_Administration.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.4-ajustes-tarea-y-gestion-proyectos/spec.md`
- `.github/specs/EP003-ajustes-y-correcciones/HU-03.4-ajustes-tarea-y-gestion-proyectos/tasks.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `mycroft.client/src/features/projects/hooks/useProjectManagement.ts`
- `mycroft.client/src/features/projects/components/ProjectManagementPage.tsx`
- `mycroft.client/src/features/projects/components/ProjectManagementPage.test.tsx`
- `mycroft.client/src/features/tasks/hooks/useProjects.ts`
