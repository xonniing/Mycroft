# HU-02.8 — Ajustes del menú de usuario y filtro por persona asignada

## Resumen
- Total de tareas: 8
- Capas afectadas: Application, Infrastructure, Mycroft.Server, Frontend
- Archivos a crear: 21
- Archivos a modificar: 6
- Estimación total: 8-16 horas (1-2 jornadas)
- Advertencia de contexto: no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; aplicar `DB_Module_Identity.md`, `architecture.md`, `coding-standards.md` y las convenciones del código vigente.
- Privacidad y aislamiento: RF12 contiene referencias heredadas a `CustomerId` y campos no incluidos en esta HU. Prevalecen los CA: usar `OrganizationId` autenticada, filtrar usuarios no eliminados y exponer exclusivamente `Id` y `FullName`.
- Paginación del directorio: página 1-based, tamaño fijo de 20; la respuesta incluye `items`, `page`, `pageSize` y `totalCount`. El texto de búsqueda y la selección se conservan al navegar resultados.
- Contrato de tareas: sustituir solo la entrada visual de GUID; `assigneeId` de URL y el contrato de consulta de tareas de HU-02.3 permanecen sin cambios.
- Dependencias funcionales: HU-02.1 para el menú accesible, HU-02.3 para tareas, filtros, `assigneeId`, paginación existente, fábrica Dapper y TanStack Query, y HU-02.4 para perfil propio. Se declaran como prerequisitos sin presumir que sus tareas estén implementadas.

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP02-HU02.8-T08 |
| CA-2 | EP02-HU02.8-T08 |
| CA-3 | EP02-HU02.8-T08 |
| CA-4 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T05, EP02-HU02.8-T06 |
| CA-5 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04, EP02-HU02.8-T05, EP02-HU02.8-T06 |
| CA-6 | EP02-HU02.8-T07 |
| CA-7 | EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04, EP02-HU02.8-T05, EP02-HU02.8-T06, EP02-HU02.8-T07 |
| CA-8 | EP02-HU02.8-T07 |
| CA-9 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04, EP02-HU02.8-T05, EP02-HU02.8-T06, EP02-HU02.8-T07 |
| CA-10 | EP02-HU02.8-T01, EP02-HU02.8-T02, EP02-HU02.8-T03, EP02-HU02.8-T04, EP02-HU02.8-T05, EP02-HU02.8-T06 |

## Tabla de contenidos
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server](#mycroftserver)
- [Frontend](#frontend)
- [Nota de precisión](#nota-de-precisión)

## Application

### [EP02-HU02.8-T01] [Creación] Definir contrato paginado y puerto de lectura del directorio

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Identity/UserDirectorySearchRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/UserDirectoryItemResponse.cs`
- Crear: `Mycroft.Server/Application/Contracts/Identity/UserDirectorySearchResponse.cs`
- Crear: `Mycroft.Server/Application/Ports/Identity/IUserDirectoryReadRepository.cs`

**Descripción**:
Definir request de búsqueda con `Search` y página 1-based, respuesta paginada con `Items`, `Page`, `PageSize` y `TotalCount`, e item plano `Id`/`FullName`. El tamaño de página del directorio es fijo en 20 y no lo controla el cliente. El puerto ofrece búsqueda y resolución por ID con `OrganizationId` explícita; no exponer entidades ni aceptar organización desde request.

**Criterios de aceptación**:
- [ ] Request, response e interfaz pertenecen a Application y no dependen de ASP.NET Core ni Infrastructure.
- [ ] El response informa `PageSize = 20` y metadatos suficientes para navegar páginas disponibles; cada item contiene exclusivamente `Id` y `FullName`.
- [ ] El puerto recibe `OrganizationId` tanto para búsqueda como para resolución por ID y representa usuario ausente/no perteneciente como no encontrado.
- [ ] No se incorporan Email, Team/Department, teléfono, fecha de nacimiento, credenciales ni entidad persistente al contrato.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/docs/functional-requirement/RF12_User_Directory.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`

### [EP02-HU02.8-T02] [Creación] Orquestar búsqueda y resolución dentro de la organización autenticada

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T01  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-7, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Services/Identity/IUserDirectoryService.cs`
- Crear: `Mycroft.Server/Application/Services/Identity/UserDirectoryService.cs`
- Crear: `tests/Unit/Application/Identity/UserDirectoryServiceTests.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Implementar el servicio que obtiene `OrganizationId` únicamente de `ICurrentUser` y propaga página/tamaño fijo 20 al puerto. Para `Search` vacío o compuesto solo por espacios, devolver una página vacía sin invocar el repositorio. La resolución puntual de un `assigneeId` usa el mismo ámbito autenticado. Registrar el servicio manualmente en Application DI.

**Criterios de aceptación**:
- [ ] Las pruebas verifican propagación de organización autenticada, número de página y tamaño 20 para búsqueda y organización para resolución por ID.
- [ ] Una entrada vacía o de espacios no invoca el repositorio de búsqueda y devuelve cero resultados; la búsqueda se recorta antes de delegar cuando contiene texto.
- [ ] Las pruebas verifican respuesta vacía, paginación y resultado no encontrado para un ID ajeno/no disponible.
- [ ] El servicio devuelve solo los contratos T01 y está registrado manualmente, sin assembly scanning.
- [ ] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `Mycroft.Server/Application/Services/Identity/ICurrentUser.cs`
- `Mycroft.Server/Application/DependencyInjection.cs`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`

## Infrastructure

### [EP02-HU02.8-T03] [Creación] Implementar consultas Dapper paginadas y aislamiento del directorio

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T01, EP02-HU02.3-T05 (reutilizar `IDbConnectionFactory`)  
**Criterios de aceptación cubiertos**: CA-5, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Identity/UserDirectoryReadRepository.cs`
- Crear: `tests/Unit/Infrastructure/Identity/UserDirectoryReadRepositoryTests.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- Modificar: `Mycroft.Server/Mycroft.Server.csproj` (exponer internals a `Mycroft.Server.UnitTests` para probar la implementación sin hacerla pública)

**Descripción**:
Implementar búsqueda Dapper paginada y resolución por ID usando `IDbConnectionFactory`. La consulta de búsqueda usa coincidencia parcial case-insensitive en `FullName`, orden determinista por `FullName` e `Id`, `OFFSET/FETCH` de 20 elementos y total de coincidencias. Ambas consultas filtran explícitamente por `Users.OrganizationId = @OrganizationId` y `IsDeleted = 0`, y proyectan exclusivamente `Id, FullName`. No añadir columnas, índices ni migraciones.

**Criterios de aceptación**:
- [ ] El total y los items se obtienen con consultas parametrizadas; la página 1-based tiene offset correcto y nunca devuelve más de 20 items.
- [ ] La búsqueda es parcial e insensible a mayúsculas/minúsculas; el orden es estable entre páginas.
- [ ] Búsqueda y resolución por ID aplican explícitamente organización autenticada y `IsDeleted = 0`; la resolución ajena/inactiva no devuelve fila.
- [ ] El SQL proyecta solo `Id`/`FullName`, sin `SELECT *`, Email, Team/Department ni datos sensibles.
- [ ] Las pruebas del repositorio verifican el tenant, el borrado lógico, la proyección mínima, parámetros de búsqueda, offset/tamaño y resolución por ID dentro/fuera de la organización.
- [ ] Se propaga `CancellationToken` con `CommandDefinition`, se reutiliza `IDbConnectionFactory`/`ConnectionStrings:DefaultConnection` y DI registra manualmente el repositorio.
- [ ] No se usa EF Core ni se crea esquema/migración para estas lecturas; `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`

## Mycroft.Server

### [EP02-HU02.8-T04] [Creación] Exponer búsqueda paginada y resolución del directorio privado

**Capa**: Mycroft.Server  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T02, EP02-HU02.8-T03  
**Criterios de aceptación cubiertos**: CA-5, CA-7, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/UserDirectoryController.cs`
- Crear: `tests/Unit/API/UserDirectoryControllerTests.cs`

**Descripción**:
Exponer `GET /api/v1/users/directory?search={texto}&page={n}` y `GET /api/v1/users/directory/{userId:guid}` con autenticación y delegación exclusiva a Application. La búsqueda responde con el contrato paginado de T01 y tamaño 20; búsqueda vacía devuelve una página vacía. La resolución por ID devuelve `404` para persona inexistente, eliminada o ajena. Ninguna acción recibe `OrganizationId` del cliente.

**Criterios de aceptación**:
- [ ] Las rutas exactas y sus respuestas OpenAPI están declaradas: búsqueda `200` (incluida página vacía), resolución `200`/`404` y ambas `401` sin sesión.
- [ ] La búsqueda enlaza `search` y `page`, responde `items`, `page`, `pageSize=20`, `totalCount` y no ofrece configuración de tamaño por cliente.
- [ ] Las pruebas verifican delegación de página, respuesta 20/total, resultado vacío y `404` de resolución; se verifica `[Authorize]` y que no hay parámetro `OrganizationId`.
- [ ] El controller no accede a repositorios, `DbContext`, conexiones ni SQL.
- [ ] `dotnet test tests/Unit/Mycroft.Server.UnitTests.csproj` y `dotnet build Mycroft.slnx` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Identity.md`
- `.github/docs/functional-requirement/RF12_User_Directory.md`
- `Mycroft.Server/Controllers/TasksController.cs`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`

## Frontend

### [EP02-HU02.8-T05] [Creación] Crear cliente y hooks paginados del directorio

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T04, EP02-HU02.3-T08 (QueryClient y TanStack Query)  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-7, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/types/userDirectoryDto.ts`
- Crear: `mycroft.client/src/features/tasks/services/userDirectoryApi.ts`
- Crear: `mycroft.client/src/features/tasks/hooks/useUserDirectory.ts`
- Crear: `mycroft.client/src/features/tasks/services/userDirectoryApi.test.ts`

**Descripción**:
Tipar respuesta de búsqueda paginada (`items`, `page`, `pageSize`, `totalCount`) e items únicamente con `id`/`fullName`. Implementar cliente autenticado para búsqueda y resolución por ID, y hooks con query keys que incluyan sesión, término normalizado y página. El hook de búsqueda se deshabilita con token ausente o término vacío/espacios; soporta cancelación y reintento. No agregar librerías.

**Criterios de aceptación**:
- [ ] Las pruebas verifican rutas, query codificada, página, token, cancelación y respuesta con metadatos; no se envía organización ni tamaño de página seleccionable.
- [ ] La búsqueda no se ejecuta con término vacío o solo espacios; el hook se activa al haber texto no vacío y separa caché por término y página.
- [ ] La operación por ID usa su ruta específica, sin simular una búsqueda vacía, y conserva el tipo mínimo `id`/`fullName`.
- [ ] El hook expone estados de carga, error, vacío y éxito y permite reintentar; TypeScript no usa `any`.
- [ ] `npm run test --prefix mycroft.client -- src/features/tasks/services/userDirectoryApi.test.ts`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF12_User_Directory.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/src/features/tasks/hooks/useTasks.ts`
- `mycroft.client/package.json`

### [EP02-HU02.8-T06] [Creación] Crear selector accesible con páginas y selección persistente

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05, EP02-HU02.3-T10  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-7, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/AssigneeFilter.tsx`
- Crear: `mycroft.client/src/features/tasks/components/AssigneeFilter.css`
- Crear: `mycroft.client/src/features/tasks/components/AssigneeFilter.test.tsx`

**Descripción**:
Crear el selector de una persona por coincidencia parcial de `FullName`, sin distinguir mayúsculas/minúsculas ni mostrar/solicitar GUID. Mantener el término de búsqueda y la selección al navegar páginas, con controles anterior/siguiente habilitados según `page`/`totalCount`. Mostrar carga, vacío, error/reintento y la etiqueta exacta «Persona no disponible» para una selección cuyo ID no se resuelve; permitir limpiarla.

**Criterios de aceptación**:
- [ ] Las pruebas verifican que vacío/espacios no disparan búsqueda, que texto y selección persisten al cambiar de página y que una selección nueva requiere una persona de resultados.
- [ ] Las pruebas verifican navegación en páginas de 20, estados sin coincidencias/error/reintento y que cambiar página no cambia ni elimina la selección existente.
- [ ] Una selección no resuelta muestra exactamente «Persona no disponible» y su acción de limpiar conserva operable el selector.
- [ ] El componente solo presenta `id`/`fullName`, es accesible por teclado y no aplica un filtro nuevo por error o por resultados vacíos.
- [ ] `npm run test --prefix mycroft.client -- src/features/tasks/components/AssigneeFilter.test.tsx`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`
- `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- `mycroft.client/src/features/tasks/hooks/useTasks.ts`

### [EP02-HU02.8-T07] [Refactorización] Conectar selector con URL y filtro existente de tareas

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.8-T05, EP02-HU02.8-T06, EP02-HU02.3-T09 y EP02-HU02.3-T10  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/tasks/components/TasksPage.test.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TasksPage.tsx`

**Descripción**:
Reemplazar el input GUID de `TasksPage` por `AssigneeFilter`. Mantener el ID elegido en `assigneeId` de la URL y pasarlo sin transformación al hook/contrato de tareas; al restaurar la URL, conservar el ID aunque no se resuelva y conectar su estado de etiqueta no disponible. Limpiar solo `assigneeId`, conservar los otros filtros y reiniciar la página de tareas; sin filtros explícitos, dejar actuar los defaults de HU-02.3. No modificar `tasksApi` ni el contrato backend de tareas.

**Criterios de aceptación**:
- [ ] Las pruebas verifican restauración desde URL, consulta de tareas con el mismo `assigneeId`, retención del ID no resuelto y texto «Persona no disponible».
- [ ] Limpiar la selección elimina solo `assigneeId`, conserva estado/proyecto/orden, vuelve a la página 1 y permite que HU-02.3 aplique defaults si ya no quedan filtros explícitos.
- [ ] Cambiar texto o página del directorio conserva la selección y no altera la página de tareas ni los demás parámetros de URL.
- [ ] No se modifica el tipo, nombre ni semántica del parámetro `assigneeId` en el contrato de tareas.
- [ ] `npm run test --prefix mycroft.client -- src/features/tasks/components/TasksPage.test.tsx`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`
- `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- `mycroft.client/src/features/tasks/hooks/useTasks.ts`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`

### [EP02-HU02.8-T08] [Refactorización] Mostrar el perfil propio y superponer el menú

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP02-HU02.1-T03, EP02-HU02.3-T08, EP02-HU02.4-T04 y EP02-HU02.4-T05 (prerequisitos; no asumir endpoints/cliente de perfil aún no implementados)  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/profile/hooks/useOwnProfile.ts`
- Crear: `mycroft.client/src/layouts/UserMenu.test.tsx`
- Modificar: `mycroft.client/src/layouts/UserMenu.tsx`
- Modificar: `mycroft.client/src/layouts/UserMenu.css`

**Descripción**:
Consumir mediante el cliente de perfil establecido por HU-02.4 `GET /api/v1/profile` y mostrar `FullName`; durante carga o error mostrar «Usuario», sin leer el JWT. Posicionar el panel superpuesto bajo el botón, fuera del flujo del layout. Conservar Perfil, Cerrar sesión, logout y comportamiento accesible por teclado de HU-02.1.

**Criterios de aceptación**:
- [ ] Las pruebas verifican fallback durante carga/error, `FullName` recibido, apertura/cierre y acciones del menú.
- [ ] Se comprueba que el panel está fuera del flujo (overlay) y no desplaza botón, navegación o contenido; se conserva teclado y accesibilidad de HU-02.1.
- [ ] No se duplica el cliente de perfil de HU-02.4 ni se obtiene el nombre del token.
- [ ] `npm run test --prefix mycroft.client -- src/layouts/UserMenu.test.tsx`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.1-shell-navegacion-privada/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.4-perfil-propio/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/spec.md`
- `mycroft.client/src/layouts/UserMenu.tsx`
- `mycroft.client/src/layouts/UserMenu.css`

## Nota de precisión
- Las aclaraciones del PO sobre no buscar sin texto, etiqueta no disponible y páginas de 20 resultados sustituyen las preguntas históricas sobre esos puntos; no se mantienen como preguntas abiertas.
- La búsqueda paginada por nombre no se ejecuta con una cadena vacía o de espacios. La consulta puntual por ID sí se ejecuta cuando la URL ya contiene `assigneeId`, para restaurar el nombre o mostrar «Persona no disponible»; no equivale a una búsqueda sin texto.