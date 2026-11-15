# HU-04.3 — Fecha de vencimiento opcional en creación y edición

## Resumen
- Total de tareas: 6
- Capas afectadas: Domain, Application, Infrastructure, Frontend
- Archivos a crear: 1
- Archivos a modificar: 15
- Archivos a eliminar: 0
- Estimación total: 6-12 horas (0.75-1.5 días)

## Trazabilidad de criterios
| Criterio | Tareas |
|---|---|
| CA-1 | EP04-HU04.3-T04, EP04-HU04.3-T05, EP04-HU04.3-T06 |
| CA-2 | EP04-HU04.3-T01, EP04-HU04.3-T02, EP04-HU04.3-T03, EP04-HU04.3-T05, EP04-HU04.3-T06 |
| CA-3 | EP04-HU04.3-T01, EP04-HU04.3-T02, EP04-HU04.3-T03, EP04-HU04.3-T04, EP04-HU04.3-T05 |
| CA-4 | EP04-HU04.3-T01, EP04-HU04.3-T02, EP04-HU04.3-T03, EP04-HU04.3-T04, EP04-HU04.3-T06 |
| CA-5 | EP04-HU04.3-T05, EP04-HU04.3-T06 |

## Tabla de contenidos
- [Domain](#domain)
- [Application](#application)
- [Infrastructure](#infrastructure)
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Domain

### [EP04-HU04.3-T01] [Refactorización] Incorporar DueDate a la actualización de dominio

**Capa**: Domain  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; depende funcionalmente de HU-02.3 y HU-03.8  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- Modificar: `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`
- Crear: `tests/Unit/Domain/Workspace/TaskDueDateUpdateTests.cs`

**Descripción**:
Extender `UpdateEditableFields` para aceptar `DateTime? dueDate`, detectar cambios efectivos de `DueDate` incluyendo el cambio a `null`, registrar el cambio y actualizar la entidad. Extender la firma del repositorio de Domain para recibir el valor nullable. La fecha nueva se recibe con hora `00:00:00` según el contrato aprobado.

**Criterios de aceptación**:
- [ ] Un vencimiento nuevo o modificado actualiza `Task.DueDate` y produce `TaskFieldChange` con valores anterior/nuevo.
- [ ] Un valor `null` elimina el vencimiento y queda registrado como cambio efectivo.
- [ ] Una fecha sin hora explícita conserva exactamente `00:00:00`; Domain no depende de Application, EF Core ni ASP.NET Core.
- [ ] Las pruebas del proyecto xUnit cubren asignación, modificación, eliminación y no-op.
- [ ] `dotnet build Mycroft.slnx` termina sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `Mycroft.Server/Domain/Entities/Workspace/Task.cs`
- `Mycroft.Server/Domain/Repositories/ITaskRepository.cs`

## Application

### [EP04-HU04.3-T02] [Refactorización] Propagar DueDate en contratos y servicio de tareas

**Capa**: Application  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T01  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/CreateTaskRequest.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/UpdateTaskRequest.cs`
- Modificar: `Mycroft.Server/Application/Contracts/Tasks/TaskForEditResponse.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/ITaskService.cs`
- Modificar: `Mycroft.Server/Application/Services/Tasks/TaskService.cs`

**Descripción**:
Agregar `DateTime? DueDate` a alta, edición y lectura para edición; pasar el valor al crear la entidad y al repositorio de actualización. Mantener `null` como válido y preservar los campos obligatorios y validaciones existentes. No cambiar las rutas HTTP.

**Criterios de aceptación**:
- [ ] Los contratos de crear, editar y cargar edición contienen `DueDate` nullable.
- [ ] `CreateTaskAsync` asigna la fecha recibida y permite crear sin vencimiento.
- [ ] `UpdateTaskAsync` pasa `DueDate`, incluido `null`, a la operación de Domain/Infrastructure.
- [ ] Los validadores existentes no hacen obligatorio el campo ni alteran otras reglas.
- [ ] Las pruebas existentes de Application cubren alta y edición con fecha y sin ella; `dotnet build Mycroft.slnx` pasa.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `Mycroft.Server/Application/Services/Tasks/TaskService.cs`
- `Mycroft.Server/Application/Validators/Tasks/CreateTaskRequestValidator.cs`
- `Mycroft.Server/Application/Validators/Tasks/UpdateTaskRequestValidator.cs`

## Infrastructure

### [EP04-HU04.3-T03] [Refactorización] Persistir y leer DueDate nullable

**Capa**: Infrastructure  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T01, EP04-HU04.3-T02  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- Modificar: `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`
- Modificar: `tests/Unit/Infrastructure/Workspace/TaskRepositoryTests.cs`

**Descripción**:
Propagar el campo en la creación y actualización EF Core y devolverlo en la consulta Dapper de detalles para editar. Mantener auditoría de campos y control de concurrencia existentes. `Tasks.DueDate` ya es `DATETIME2 NULL`, por lo que esta HU no requiere cambio de esquema ni migración.

**Criterios de aceptación**:
- [ ] EF Core persiste `DueDate` nullable en creación y edición; limpiar el campo persiste `NULL`.
- [ ] La lectura de edición devuelve el valor actual para precargar el formulario.
- [ ] Cambios de `DueDate` se incluyen en el historial/actividad por el mecanismo existente y respetan concurrencia optimista.
- [ ] El acceso de lectura continúa usando Dapper y la escritura EF Core; no se agregan SQL ni DbContext a Controllers.
- [ ] Las pruebas de Infrastructure cubren asignar, actualizar y limpiar fecha; `dotnet build Mycroft.slnx` pasa.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database/DB_Module_Workspace.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `Mycroft.Server/Infrastructure/Persistence/Repositories/Workspace/TaskRepository.cs`
- `Mycroft.Server/Infrastructure/Repositories/Workspace/TaskReadRepository.cs`

## Frontend

### [EP04-HU04.3-T04] [Refactorización] Actualizar DTOs del cliente para DueDate

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T02  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/types/taskDto.ts`

**Descripción**:
Actualizar los tipos `CreateTaskRequest`, `UpdateTaskRequest` y `TaskForEditResponse` para incluir el vencimiento nullable, manteniendo el cliente sin `any` y el contrato HTTP existente.

**Criterios de aceptación**:
- [ ] Los DTOs representan fecha ausente como `null` y una fecha elegida con el formato que incluye hora `00:00:00`.
- [ ] No se modifica la semántica de los demás campos de tarea.
- [ ] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `mycroft.client/src/features/tasks/types/taskDto.ts`
- `mycroft.client/src/features/tasks/services/tasksApi.ts`
- `mycroft.client/package.json`

### [EP04-HU04.3-T05] [Refactorización] Añadir fecha opcional al formulario de creación

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T03, EP04-HU04.3-T04  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/CreateTaskModal.test.tsx`

**Descripción**:
Agregar un campo opcional de fecha al formulario compartido de creación rápida, serializar la fecha seleccionada a `DueDate` con hora exacta `00:00:00` sin cambiar el día por conversión de zona, y permitir enviar `null` cuando quede vacío.

**Criterios de aceptación**:
- [ ] El campo es opcional; dejarlo vacío no añade error ni bloquea el envío.
- [ ] Una fecha elegida se envía en el request de creación a las `00:00:00` y no se desplaza al serializar.
- [ ] La creación sigue usando el modal compartido por la acción global «Nueva tarea» y no altera otros campos obligatorios.
- [ ] Las pruebas de Vitest verifican envío con fecha y sin fecha; build y lint frontend pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.3-tareas-grid-creacion-rapida/spec.md`
- `mycroft.client/src/features/tasks/components/CreateTaskModal.tsx`
- `mycroft.client/src/features/tasks/hooks/useCreateTask.ts`

### [EP04-HU04.3-T06] [Refactorización] Añadir edición y limpieza de vencimiento

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP04-HU04.3-T03, EP04-HU04.3-T04  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- Modificar: `mycroft.client/src/features/tasks/components/TaskEditModal.test.tsx`

**Descripción**:
Precargar `DueDate` desde el contrato de edición, permitir modificarlo o vaciarlo, incluirlo en la detección de cambios y enviar fecha nullable en el update con el timestamp de concurrencia existente.

**Criterios de aceptación**:
- [ ] El modal precarga el vencimiento y permite elegir fecha o dejar el campo vacío.
- [ ] La fecha elegida se envía a las `00:00:00`; el campo vacío se envía como `null`.
- [ ] La limpieza de fecha cuenta como cambio y respeta `ExpectedUpdatedAt`; otros campos y validaciones no cambian.
- [ ] Las pruebas de Vitest cubren cargar, cambiar y limpiar la fecha; build y lint frontend pasan.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP004-calendario/HU-04.3-fecha-vencimiento-opcional-creacion/spec.md`
- `Mycroft.Server/Application/Contracts/Tasks/UpdateTaskRequest.cs`
- `mycroft.client/src/features/tasks/components/TaskEditModal.tsx`
- `mycroft.client/src/features/tasks/hooks/useUpdateTask.ts`

## Advertencias
- No se encontraron `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se siguieron los contextos disponibles y el código existente.
- No se encontró una spec local de HU-03.8; la descomposición se apoya en `TaskEditModal`, `TaskService` y el contrato existente de actualización.
