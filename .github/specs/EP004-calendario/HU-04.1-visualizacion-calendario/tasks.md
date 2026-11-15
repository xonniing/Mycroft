# HU-04.1 — Consultar el calendario de trabajo

## Resumen
- Total de tareas: 7
- Capas afectadas: Application, Infrastructure, Mycroft.Server/API, Frontend
- Archivos a crear: 18
- Archivos a modificar: 7
- Archivos a eliminar: 1
- Estimación total: 7-14 horas (0.9-1.75 días)

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP04-HU04.1-T03, EP04-HU04.1-T06 |
| CA-2, CA-3 | EP04-HU04.1-T05, EP04-HU04.1-T06 |
| CA-4, CA-5, CA-10, CA-12 | EP04-HU04.1-T01, EP04-HU04.1-T02, EP04-HU04.1-T07 |
| CA-6, CA-13 | EP04-HU04.1-T06 |
| CA-7 | EP04-HU04.1-T06 |
| CA-8, CA-9, CA-11, CA-14 | EP04-HU04.1-T07 |

## Tabla de contenidos
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Mycroft.Server/API](#mycroftserverapi)
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Application

### [EP04-HU04.1-T01] [Creación] Contrato y servicio de consulta del calendario

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; depende funcionalmente de HU-02.1 y HU-02.3  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-10, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Application/Contracts/Calendar/CalendarTasksRequest.cs`
- Crear: `Mycroft.Server/Application/Contracts/Calendar/CalendarTaskResponse.cs`
- Crear: `Mycroft.Server/Application/Ports/Calendar/ICalendarTaskReadRepository.cs`
- Crear: `Mycroft.Server/Application/Services/Calendar/ICalendarService.cs`
- Crear: `Mycroft.Server/Application/Services/Calendar/CalendarService.cs`
- Crear: `Mycroft.Server/Application/Validators/Calendar/CalendarTasksRequestValidator.cs`
- Crear: `tests/Unit/Application/Calendar/CalendarServiceTests.cs`
- Modificar: `Mycroft.Server/Application/DependencyInjection.cs`

**Descripción**:
Definir la consulta por rango de fechas y filtros opcionales de estado, persona asignada y proyecto, reutilizando los campos ya disponibles en `TaskFilterRequest`. El servicio aplica el usuario autenticado como asignación predeterminada únicamente cuando no hay filtros manuales, permite todos los estados salvo que exista filtro explícito, valida el rango y registra el servicio y validador en DI manual.

**Criterios de aceptación**:
- [x] El contrato representa inicio/fin del periodo y filtros opcionales existentes, sin añadir filtros nuevos.
- [x] Sin filtros manuales, la consulta solicita tareas asignadas a la persona autenticada; con filtros, conserva su semántica y no aplica el conjunto de estados activos por defecto del grid.
- [x] La consulta devuelve los campos de calendario requeridos: identificador, título, estado y `DueDate`.
- [x] El servicio valida fechas y delega la lectura a un puerto de Application; no accede a SQL ni a Infrastructure.
- [x] Las pruebas unitarias existentes del proyecto cubren validación, filtros predeterminados y filtros explícitos.
- [x] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `Mycroft.Server/Application/Contracts/Tasks/TaskFilterRequest.cs`

### [EP04-HU04.1-T02] [Creación] Consulta Dapper de tareas del calendario

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.1-T01  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-10, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Infrastructure/Repositories/Workspace/CalendarTaskReadRepository.cs`
- Crear: `tests/Unit/Infrastructure/Workspace/CalendarTaskReadRepositoryTests.cs`
- Modificar: `Mycroft.Server/Infrastructure/DependencyInjection.cs`

**Descripción**:
Implementar el puerto de lectura con Dapper y `IDbConnectionFactory`. La consulta se limita a la organización autenticada y a `DueDate` dentro del intervalo solicitado, excluye `IsDeleted = 1`, admite los filtros del contrato y no excluye estados por defecto.

**Criterios de aceptación**:
- [x] La consulta usa Dapper, `IDbConnectionFactory` y parámetros SQL, sin interpolar valores de filtros en el SQL.
- [x] Se aplica siempre `OrganizationId`, rango de vencimiento y exclusión de tareas eliminadas.
- [x] Las tareas sin `DueDate` quedan fuera del rango y se admiten todos los estados cuando no hay filtro de estado.
- [x] Los filtros de estado, asignación y proyecto se aplican según el request validado.
- [x] El repositorio se registra explícitamente en `Infrastructure/DependencyInjection.cs`, sin assembly scanning.
- [x] Las pruebas de Infrastructure verifican filtros, rango y aislamiento organizacional; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- `Mycroft.Server/Infrastructure/Persistence/IDbConnectionFactory.cs`

## Mycroft.Server/API

### [EP04-HU04.1-T03] [Creación] Endpoint autenticado de tareas del calendario

**Capa**: Mycroft.Server/API  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.1-T01, EP04-HU04.1-T02  
**Criterios de aceptación cubiertos**: CA-1, CA-4, CA-5, CA-10, CA-12, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `Mycroft.Server/Controllers/CalendarController.cs`
- Crear: `tests/Unit/API/CalendarControllerTests.cs`

**Descripción**:
Exponer `GET /api/v1/calendar/tasks` con parámetros de rango y filtros aprobados. El controller requiere autenticación e invoca exclusivamente `ICalendarService`.

**Criterios de aceptación**:
- [x] La ruta devuelve `200` con las tareas del rango y `400` ante un rango inválido.
- [x] Una sesión ausente recibe `401`; el controller no accede directamente a repositorios, DbContext ni SQL.
- [x] El contrato y los nombres de filtros son compatibles con el servicio y no alteran las rutas existentes.
- [x] Las pruebas de API verifican autorización, respuesta correcta y validación; `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `Mycroft.Server/Controllers/TasksController.cs`

## Frontend

### [EP04-HU04.1-T04] [Creación] Cliente y hook de consulta del calendario

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.1-T03  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-10, CA-12, CA-13, CA-14  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/calendar/types/calendarTask.ts`
- Crear: `mycroft.client/src/features/calendar/services/calendarApi.ts`
- Crear: `mycroft.client/src/features/calendar/hooks/useCalendarTasks.ts`
- Crear: `mycroft.client/src/features/calendar/hooks/useCalendarTasks.test.ts`

**Descripción**:
Crear el tipo de evento, cliente HTTP y hook con React Query para consultar por intervalo y filtros. El hook usa la sesión existente, cancela solicitudes obsoletas mediante `AbortSignal` y distingue la respuesta vacía de los errores sin introducir dependencias adicionales.

**Criterios de aceptación**:
- [x] El cliente envía el intervalo y filtros soportados al endpoint autenticado y tipa `status` sin `any`.
- [x] La clave de caché usa el prefijo `['calendar-tasks']` y distingue rango y filtros; cambios de periodo no reutilizan datos de otro rango.
- [x] El hook expone carga, error y datos vacíos para que la página respete el comportamiento aprobado.
- [x] Las pruebas existentes de Vitest cubren request y filtros; `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/src/features/tasks/hooks/useTasks.ts`
- `mycroft.client/package.json`

### [EP04-HU04.1-T05] [Configuración] Instalar FullCalendar y plugins

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/package.json`
- Modificar: `mycroft.client/package-lock.json`

**Descripción**:
Instalar versiones compatibles de FullCalendar para React y sus plugins de vista mensual, semanal e interacción. RF09 recomienda FullCalendar/react-big-calendar; se selecciona FullCalendar porque cubre las vistas y el movimiento de eventos requeridos.

**Criterios de aceptación**:
- [x] `@fullcalendar/react`, `@fullcalendar/daygrid`, `@fullcalendar/timegrid` y `@fullcalendar/interaction` quedan declarados y resueltos en el lockfile.
- [x] No se incorporan TanStack Query, Zustand ni otras librerías nuevas; ya están disponibles.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/docs/functional-requirement/RF09_Calendar_Planning.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `mycroft.client/package.json`

### [EP04-HU04.1-T06] [Creación] Página y navegación temporal del calendario

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.1-T04, EP04-HU04.1-T05  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-6, CA-7, CA-13  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/calendar/components/CalendarPage.tsx`
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`
- Eliminar: `mycroft.client/src/features/calendar/components/CalendarPlaceholderPage.tsx`

**Descripción**:
Reemplazar el placeholder por la página funcional bajo la misma ruta y shell autenticado. Configurar vistas semanal/mensual en hora local, inicio semanal lunes-domingo, navegación por periodos y acción «Mi Semana» que cambia a semana actual sin borrar filtros manuales. Reutilizar las dimensiones de filtro de tareas ya disponibles: estado, asignada y proyecto.

**Criterios de aceptación**:
- [x] `/calendar` sigue dentro de `PrivateAppLayout`, conserva la acción global «Nueva tarea» y no cambia permisos ni navegación.
- [x] La vista inicial es la semana local actual; los controles cambian entre semana y mes y navegan a otros periodos.
- [x] «Mi Semana» muestra la semana local actual y conserva filtros activos.
- [x] Los filtros de calendario respetan estado, asignada y proyecto de los filtros de tareas existentes.
- [x] La navegación cubre el tramo de fechas solicitado sin añadir un límite propio.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/tasks/components/TasksPage.tsx`
- `mycroft.client/src/layouts/PrivateAppLayout.tsx`

### [EP04-HU04.1-T07] [Creación] Tarjetas, estados vacíos y responsive

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.1-T06  
**Criterios de aceptación cubiertos**: CA-4, CA-8, CA-9, CA-10, CA-11, CA-12, CA-14  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/calendar/components/CalendarPage.css`
- Crear: `mycroft.client/src/features/calendar/components/CalendarPage.test.tsx`
- Modificar: `mycroft.client/src/features/calendar/components/CalendarPage.tsx`

**Descripción**:
Renderizar las tareas en el día de su vencimiento, mostrar título y estado con el color correspondiente a Kanban, y cubrir los resultados sin tareas y el error de carga con el calendario vacío. Mantener el calendario utilizable en los viewports aprobados.

**Criterios de aceptación**:
- [x] Cada tarjeta muestra título y estado actual; los colores reutilizan la semántica visual de `TaskKanbanBoard`.
- [x] Se muestran todos los estados cuando no hay filtro de estado; no se renderizan vencimientos nulos ni tareas eliminadas recibidas por accidente.
- [x] Tanto una respuesta sin tareas como un error de carga dejan la cuadrícula del calendario vacía.
- [x] No hay desbordamiento horizontal en 360×640 ni en 1280×720 CSS px.
- [x] Las pruebas de Vitest cubren fecha, tarjeta, estados vacíos/error y vista; pasan `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.1-visualizacion-calendario/spec.md`
- `mycroft.client/src/features/tasks/components/TaskKanbanBoard.tsx`
- `mycroft.client/src/features/tasks/components/TaskKanbanBoard.css`
- `mycroft.client/src/features/calendar/components/CalendarPage.tsx`

## Advertencias
- No se encontraron `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se usaron `architecture.md`, `coding-standards.md`, los diccionarios de `database/` y las convenciones del código existente.
