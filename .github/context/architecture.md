# Arquitectura de Mycroft

## 1. Visión General y Propósito del Sistema

**Mycroft** es una plataforma SaaS B2B "Enterprise-Grade" diseñada para la gestión integral de proyectos, incidencias y control horario. El sistema está construido bajo un modelo **Multi-Customer** (aislamiento estricto de datos por empresa cliente) y optimizado para entornos de alta concurrencia.

A diferencia de plantillas arquitectónicas genéricas o pasarelas de terceros, **Mycroft es soberano de sus propios datos**. Posee su propia base de datos relacional para garantizar la integridad de las reglas de negocio, y se sincroniza de forma asíncrona y resiliente con sistemas externos como Azure DevOps.

### Stack Tecnológico Principal

| Tecnología | Versión | Propósito |
|------------|---------|-----------|
| **Backend** | .NET 10 | Framework principal de la API |
| **Lenguaje** | C# 12 | Lenguaje de programación |
| **Frontend** | React 19 | SPA moderna y reactiva |
| **Lenguaje Frontend** | TypeScript (última estable) | Tipado estático para JavaScript |
| **Build Tool** | Vite (última estable) | Compilación y dev server |
| **Base de Datos** | SQL Server | SGBD relacional |
| **ORM Escritura** | Entity Framework Core | Persistencia con validación de dominio |
| **ORM Lectura** | Dapper | Consultas optimizadas de alto rendimiento |
| **Patrón Arquitectónico** | CQRS | Segregación Command/Query |
| **Mediador** | MediatR | Pipeline de Commands y Queries |
| **Validación** | FluentValidation | Validación declarativa en pipeline |
| **Documentación API** | Swagger / OpenAPI 3.0 | Contratos y testing |
| **Contenedores** | Docker & Docker Compose | Orquestación local y despliegue |

---

## 2. Estado Actual vs Arquitectura Objetivo

### 2.1. Estado Actual del Repositorio (Fase Inicial)

La estructura física que existe hoy refleja un proyecto en fase temprana de desarrollo:

```text
Mycroft/
├── Mycroft.Server/          → API ASP.NET Core (monolito inicial)
├── mycroft.client/          → SPA React + TypeScript
├── Mycroft.slnx             → Solución del repositorio
├── Dockerfile               → Contenedor base
└── .github/
    ├── context/             → Reglas y arquitectura de referencia
    ├── agents/              → Guías para agentes de trabajo
    └── docs/                → Especificación funcional y técnica
```

**Estado de implementación**:
- ✅ Proyecto backend `Mycroft.Server` creado
- ✅ Proyecto frontend `mycroft.client` creado
- ⏳ Capas Domain, Application, Infrastructure → **pendientes de crear**
- ⏳ Módulos verticales → **pendientes de crear**
- ⏳ CQRS con MediatR → **pendiente de implementar**
- ⏳ Multi-tenancy con Global Filters → **pendiente de implementar**

### 2.2. Arquitectura Objetivo (Clean Architecture + Vertical Slicing)

El proyecto evolucionará hacia un **monolito modular** organizado por dominios de negocio (vertical slicing) con capas limpias.

#### Estructura Objetivo de Módulos Verticales

```text
src/
├── BuildingBlocks/                    → Kernel transversal compartido
│   ├── Core/                          → EntityBase, interfaces compartidas
│   ├── Security/                      → Multi-Customer context, JWT
│   └── Exceptions/                    → Middleware RFC 7807
│
├── Modules/                           → Rodajas verticales de negocio
│   ├── Identity/                      → RF 01: Login, Organizaciones
│   │   ├── Domain/
│   │   ├── Application/
│   │   ├── Infrastructure/
│   │   └── Endpoints/
│   │
│   ├── CoreWorkspace/                 → RF 02-10: Kanban, Tareas, Proyectos
│   │   ├── Domain/
│   │   ├── Application/
│   │   ├── Infrastructure/
│   │   └── Endpoints/
│   │
│   ├── TimeTracking/                  → RF 11: Imputación de horas
│   ├── Integrations/                  → RF 07: Anti-Corruption Layer (Azure DevOps)
│   └── Communications/                → RF 16-17: Adjuntos y notificaciones
│
└── WebAPI/                            → Host de arranque
    ├── Program.cs
    └── appsettings.json
```

**Nota**: Esta estructura de módulos verticales es el **objetivo arquitectónico**. Actualmente solo existe `Mycroft.Server` como monolito inicial que evolucionará hacia esta organización.

---

## 3. Principios Arquitectónicos (Reglas de Oro)

### 3.1. Clean Architecture con Dependencias Unidireccionales

Cada módulo vertical respeta la regla de dependencia hacia el interior:

```text
Domain (sin dependencias externas)
   ↓
Application (depende solo de Domain)
   ↓
Infrastructure (depende de Domain + Application)
   ↓
Endpoints / Controllers (dependen de Application)
```

**Reglas estrictas**:

1. `Domain` no depende de ninguna otra capa, ni de EF Core, ASP.NET Core o librerías externas
2. `Application` depende solo de `Domain` y define interfaces que `Infrastructure` implementa
3. `Infrastructure` implementa persistencia, integraciones y acceso a datos
4. Los Controllers **nunca** acceden directamente a `DbContext`, repositorios o SQL
5. Los Controllers solo invocan servicios de `Application` o Commands/Queries via MediatR

### 3.2. Patrón CQRS (Command Query Responsibility Segregation)

**Regla 2: Prohibido usar Entity Framework para consultas puras de lectura masiva.**

Mycroft implementa segregación física entre escritura y lectura:

| Operación | Tecnología | Justificación | SLA |
|-----------|------------|---------------|-----|
| **Commands (Escritura)** | **Entity Framework Core** | Hidrata entidades de dominio, aplica validaciones y asegura transacciones atómicas | < 600ms |
| **Queries (Lectura)** | **Dapper** | Ejecuta SQL directo, proyecta a DTOs planos sin tracking | < 300ms |

**Implementación**:
- Escritura → MediatR Command + EF Core contra **nodo Master** de SQL Server
- Lectura → MediatR Query + Dapper contra **réplica de lectura** de SQL Server (cuando exista)
- Prohibido realizar mutaciones de datos en una Query
- Prohibido usar tracking de EF Core en consultas de solo lectura

### 3.3. Vertical Slicing (Aislamiento de Módulos)

**Regla 1: Un módulo no puede acceder directamente a la base de datos de otro módulo.**

- La comunicación entre módulos se realiza mediante **Domain Events (MediatR)** o interfaces en `Shared.Contracts`
- Esto permite extraer cualquier módulo a un microservicio independiente en el futuro
- Ejemplo: `TimeTracking` no debe instanciar el `DbContext` de `CoreWorkspace`

### 3.4. Multi-Tenancy (Aislamiento de Organizaciones)

**Regla 3: El Frontend no es confiable. El aislamiento se fuerza en infraestructura.**

Mycroft utiliza **Base de Datos Compartida con Esquema Compartido**:

- Todas las tablas tienen columna `OrganizationId` (GUID)
- **EF Core Global Query Filter** inyecta automáticamente `WHERE OrganizationId = @TenantId`
- El `TenantId` se extrae del **JWT** en middleware y se propaga en contexto
- Un error en React no puede permitir que "Empresa A" vea datos de "Empresa B"

**Estado**: Pendiente de implementar.

---

## 4. Persistencia y Acceso a Datos

### 4.1. SQL Server como SGBD Definitivo

- **Base de datos**: SQL Server (Microsoft SQL Server)
- **Arquitectura objetivo**: Nodo Master (escritura) + Réplica de Lectura (consultas)
- **Conexión**: Un solo `DbContext` llamado `MycroftDbContext`
- **Migraciones**: Se generan y revisan como artefactos EF Core; únicamente el pipeline de CI las aplica. No se aplican desde desarrollo ni al iniciar la API.

### 4.2. Entity Framework Core (Commands)

Usa EF Core para:
- CRUD con validación de reglas de dominio
- Relaciones y navegación entre entidades
- Configuraciones Fluent API
- Migraciones de base de datos
- Transacciones atómicas
- Persistencia de agregados complejos

**Ubicación**: `Infrastructure/Persistence/`

Ejemplo de configuración:

```csharp
internal sealed class TaskConfiguration : IEntityTypeConfiguration<Task>
{
    public void Configure(EntityTypeBuilder<Task> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
```

### 4.3. Dapper (Queries)

Usa Dapper para:
- Consultas complejas de solo lectura
- Proyecciones a DTOs planos
- Filtros, ordenación y paginación optimizados
- Reportes y dashboards con agregaciones

**Reglas**:
- Centraliza SQL en constantes privadas o clases dedicadas
- Usa parámetros, nunca interpolación directa
- Proyecta directamente a DTOs/Records
- Propaga `CancellationToken` mediante `CommandDefinition`

Ejemplo:

```csharp
private const string GET_TASKS_BY_PROJECT_SQL = @"
    SELECT t.Id, t.Title, t.Status, t.AssigneeId, u.FullName AS AssigneeName
    FROM Tasks t
    LEFT JOIN Users u ON t.AssigneeId = u.Id
    WHERE t.ProjectId = @ProjectId AND t.IsDeleted = 0
    ORDER BY t.CreatedAt DESC";

public async Task<IEnumerable<TaskDto>> GetTasksByProjectAsync(
    Guid projectId,
    CancellationToken cancellationToken = default)
{
    using var connection = _connectionFactory.CreateConnection();
    var command = new CommandDefinition(
        GET_TASKS_BY_PROJECT_SQL,
        new { ProjectId = projectId },
        cancellationToken: cancellationToken);
        
    return await connection.QueryAsync<TaskDto>(command);
}
```

---

## 5. Mediador y Pipeline con MediatR

### 5.1. Patrón Mediator

Todos los casos de uso se modelan como Commands o Queries:

```csharp
// Command (escritura)
public sealed record CreateTaskCommand(
    Guid ProjectId,
    string Title,
    string Description) : IRequest<Guid>;

// Query (lectura)
public sealed record GetTasksByProjectQuery(
    Guid ProjectId) : IRequest<IEnumerable<TaskDto>>;
```

### 5.2. Pipeline Behaviors (Cross-Cutting Concerns)

MediatR intercepta cada request antes de ejecutar el handler:

**Pipeline order**:
1. `LoggingBehavior` → Registra cada operación con TraceId
2. `ValidationBehavior` → Ejecuta FluentValidation automáticamente
3. `TransactionBehavior` → Envuelve Commands en transacción de BD
4. **Handler** → Ejecuta la lógica de negocio

**Beneficios**:
- Validación automática sin código repetitivo
- Auditoría centralizada
- Manejo transaccional consistente
- Código de negocio limpio, sin preocupaciones técnicas

Ejemplo de ValidationBehavior:

```csharp
public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        
        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));
        
        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();
        
        if (failures.Any())
            throw new ValidationException(failures);
        
        return await next();
    }
}
```

---

## 6. Frontend: React 19 + TypeScript

### 6.1. Stack y Herramientas

- **React 19**: Última versión estable con Server Components y mejoras de performance
- **TypeScript**: Última versión estable para tipado estático
- **Vite**: Última versión estable para build y dev server ultra-rápido
- **TanStack Query v5**: Gestión de estado asíncrono (server state)
- **Zustand**: Estado global local (preferencias, tema, contexto de usuario)
- **Axios**: Cliente HTTP con interceptors para JWT
- **Tailwind CSS**: Estilizado atómico y responsive
- **React Hook Form**: Formularios controlados y validación
- **Zod**: Validación de schemas en frontend

### 6.2. Arquitectura Feature-Driven

El frontend se estructura en espejo de los módulos del backend:

```text
mycroft.client/src/
├── app/                               → Bootstrap, layout, routing
├── features/                          → Módulos de negocio
│   ├── auth/                          → Login, registro
│   │   ├── components/
│   │   ├── hooks/                     → useMutations, useQueries
│   │   ├── services/                  → API calls
│   │   └── types/                     → DTOs generados desde Swagger
│   │
│   ├── kanban/                        → Tablero, drag & drop
│   ├── projects/
│   ├── tasks/
│   └── time-tracking/
│
├── shared/                            → Componentes y utilidades reutilizables
│   ├── components/                    → Button, Modal, Toast, etc.
│   ├── hooks/                         → useAuth, useToast, etc.
│   ├── utils/                         → Helpers, formatters
│   └── types/                         → Tipos compartidos
│
├── core/                              → Configuración global
│   ├── api/                           → Axios config, interceptors
│   ├── auth/                          → AuthProvider, ProtectedRoute
│   └── routing/                       → Router setup
│
└── main.tsx                           → Entry point
```

### 6.3. Gestión de Estado

**Separación estricta**:
- **TanStack Query**: Todo lo que viene del servidor (tasks, projects, users)
- **Zustand**: Estado local de UI (modales abiertos, filtros, tema oscuro)

**Optimistic Updates (Kanban)**:

```typescript
const moveTaskMutation = useMutation({
  mutationFn: (params: MoveTaskParams) => 
    tasksApi.updateTaskStatus(params),
  
  onMutate: async (params) => {
    // Cancelar refetch en curso
    await queryClient.cancelQueries({ queryKey: ['tasks'] });
    
    // Snapshot del estado anterior
    const previousTasks = queryClient.getQueryData(['tasks']);
    
    // Update optimista
    queryClient.setQueryData(['tasks'], (old) => 
      updateTaskInCache(old, params));
    
    return { previousTasks };
  },
  
  onError: (err, params, context) => {
    // Rollback en caso de error
    queryClient.setQueryData(['tasks'], context.previousTasks);
    toast.error('No se pudo mover la tarea');
  },
  
  onSettled: () => {
    queryClient.invalidateQueries({ queryKey: ['tasks'] });
  }
});
```

### 6.4. Sincronización de Contratos (OpenAPI)

**Source of Truth**: El backend (C# DTOs) define los contratos.

**Flujo de generación**:
1. Swashbuckle genera `swagger.json` desde los DTOs de C#
2. Herramienta como `openapi-typescript` u `Orval` genera tipos TS automáticamente
3. El frontend usa tipos fuertemente tipados sin `any`

**Beneficios**:
- Type-safety de extremo a extremo
- Errores de compilación si cambia un contrato
- Eliminación de "undefined is not a function"
- Documentación viva (Swagger UI)

---

## 7. Seguridad, Multi-Tenancy y Cross-Cutting Concerns

### 7.1. Autenticación y Autorización (JWT)

**Flujo de autenticación**:
1. Usuario hace login con email + password
2. Backend valida credenciales y dominio corporativo (RegEx anti-genéricos)
3. Se genera JWT con claims: `UserId`, `OrganizationId`, `Role`
4. Frontend almacena token y lo inyecta en header `Authorization: Bearer <token>`
5. Middleware extrae claims en cada request

**Roles**:
- `Admin` (3): Administrador de organización
- `Manager` (2): Gestor de equipos y proyectos
- `Employee` (1): Usuario operativo

### 7.2. Multi-Tenancy con Global Query Filters

**Estado**: Pendiente de implementar.

**Diseño**:

```csharp
public class MycroftDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Global filter para todas las entidades con OrganizationId
        modelBuilder.Entity<Task>()
            .HasQueryFilter(t => t.OrganizationId == CurrentOrganizationId);
        
        modelBuilder.Entity<Project>()
            .HasQueryFilter(p => p.OrganizationId == CurrentOrganizationId);
        
        // Aplica a todas las entidades relevantes...
    }
    
    private Guid CurrentOrganizationId => 
        _httpContextAccessor.HttpContext.User
            .FindFirst("OrganizationId")?.Value 
            ?? Guid.Empty;
}
```

**Garantías**:
- Ninguna consulta puede retornar datos de otra organización
- Se aplica automáticamente sin intervención manual
- Protege contra errores de programación

### 7.3. Manejo Global de Errores (RFC 7807)

Middleware centralizado que traduce excepciones a respuestas HTTP estándar:

| Excepción | HTTP Status | Descripción |
|-----------|-------------|-------------|
| `ValidationException` | 400 Bad Request | Errores de FluentValidation |
| `UnauthorizedException` | 401 Unauthorized | JWT inválido o expirado |
| `ForbiddenException` | 403 Forbidden | Falta de permisos para la acción |
| `NotFoundException` | 404 Not Found | Recurso no existe o no pertenece al tenant |
| `DomainException` | 409 Conflict | Violación de regla de negocio |
| `Exception` | 500 Internal Server Error | Error no controlado con TraceId |

**Respuesta estándar (RFC 7807)**:

```json
{
  "type": "https://mycroft.app/errors/validation",
  "title": "Validation Failed",
  "status": 400,
  "traceId": "00-abc123...",
  "errors": {
    "Title": ["El título es obligatorio"],
    "DueDate": ["La fecha debe ser futura"]
  }
}
```

### 7.4. Auditoría Dual (System Logs + Audit Trail)

**System Logs (Técnicos)**:
- **Propósito**: Diagnóstico técnico
- **Contenido**: Stack traces, errores 500, fallos de integración
- **Herramienta**: Serilog con TraceId
- **Visibilidad**: Solo equipo técnico

**Audit Trail (Negocio)**:
- **Propósito**: Trazabilidad de cambios
- **Contenido**: "Usuario X cambió campo Y de A a B"
- **Implementación**: Interceptor en `SaveChangesAsync` de EF Core
- **Visibilidad**: Admins de la organización

Tabla `AuditLogs`:
```sql
CREATE TABLE AuditLogs (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    UserId UNIQUEIDENTIFIER NOT NULL,
    EntityName VARCHAR(100) NOT NULL,
    EntityId UNIQUEIDENTIFIER NOT NULL,
    Action VARCHAR(20) NOT NULL,  -- Create, Update, Delete
    FieldName VARCHAR(100),
    OldValue NVARCHAR(MAX),
    NewValue NVARCHAR(MAX),
    Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

---

## 8. Integración con Azure DevOps (Anti-Corruption Layer)

### 8.1. Patrón Anti-Corruption Layer (ACL)

**Regla 5: El vocabulario de Azure DevOps no contamina el dominio de Mycroft.**

```text
Mycroft Domain
    ↓
Integrations Module (ACL)
    ↓
Azure DevOps API
```

**Responsabilidades del ACL**:
- Traduce entidades de Mycroft a Work Items de ADO
- Mapea estados del Kanban a estados de ADO
- Gestiona resiliencia ante fallos de la API externa
- Encola reintentos con Polly

### 8.2. Sincronización Asíncrona

**Flujo**:
1. Usuario crea tarea en Mycroft → se guarda exitosamente
2. Se emite `TaskCreatedEvent` (MediatR Domain Event)
3. Handler asíncrono envía tarea a Azure DevOps
4. Si ADO falla, se aplica Polly (retry + circuit breaker)
5. Se encola para reintento en background worker

**Resiliencia (RNF 05)**:
```csharp
var policy = Policy
    .Handle<HttpRequestException>()
    .WaitAndRetryAsync(3, retryAttempt => 
        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)))
    .WrapAsync(Policy
        .Handle<HttpRequestException>()
        .CircuitBreakerAsync(5, TimeSpan.FromMinutes(1)));
```

### 8.3. Control de Concurrencia Optimista

**Problema**: Mycroft y ADO pueden modificar la misma tarea simultáneamente.

**Solución**: RowVersion / Timestamp

```csharp
public class Task
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    
    [Timestamp]  // SQL Server ROWVERSION
    public byte[] RowVersion { get; set; }
}
```

**Flujo de resolución**:
1. Frontend descarga tarea con `RowVersion`
2. Usuario modifica y envía `RowVersion` original
3. Backend valida si `RowVersion` coincide con BD
4. Si no coincide → `409 Conflict` → Frontend muestra merge UI
5. Si coincide → persiste cambios y genera nuevo `RowVersion`

---

## 9. Modelado de Dominio (DDD)

### 9.1. Agregados Principales

| Agregado | Responsabilidad |
|----------|----------------|
| **Organization** | Raíz de multi-tenancy. Valida dominios corporativos. |
| **User** | Identidad corporativa con roles. |
| **Project** | Contenedor lógico de tareas. Gestiona presupuesto de horas. |
| **Task** | Unidad atómica de trabajo con máquina de estados. |
| **TimeEntry** | Imputación inmutable de horas trabajadas. |
| **Release** | Versión de software con tareas asignadas. |

### 9.2. Smart Enums (Máquina de Estados)

Ejemplo: `TaskStatus`

```csharp
public sealed class TaskStatus : SmartEnum<TaskStatus>
{
    public static readonly TaskStatus ToDo = new(1, "ToDo");
    public static readonly TaskStatus InProgress = new(2, "InProgress");
    public static readonly TaskStatus InReview = new(3, "InReview");
    public static readonly TaskStatus Done = new(4, "Done");
    public static readonly TaskStatus Blocked = new(5, "Blocked");
    
    private TaskStatus(int value, string name) : base(value, name) { }
    
    public bool CanTransitionTo(TaskStatus target)
    {
        return this switch
        {
            var s when s == ToDo => target == InProgress,
            var s when s == InProgress => target == InReview || target == Blocked,
            var s when s == InReview => target == Done || target == InProgress,
            var s when s == Blocked => target == InProgress,
            _ => false
        };
    }
}
```

**Regla de negocio**: Para marcar como `Blocked`, se requiere comentario obligatorio explicando el motivo.

### 9.3. Borrado Lógico (Soft Delete)

Todas las entidades principales tienen:
```csharp
public bool IsDeleted { get; set; }
public DateTime? DeletedAt { get; set; }
```

**Reglas**:
- No se ejecuta `DELETE` físico de registros
- EF Core Global Filter oculta registros con `IsDeleted = true`
- Admins pueden ver papelera y restaurar elementos
- Purga física programada tras 30-90 días (configurable)

---

## 10. Despliegue y Contenedores

### 10.1. Docker Compose

Orquestación local para desarrollo:

```yaml
version: '3.8'

services:
  mycroft-db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: Y
      SA_PASSWORD: YourStrong@Passw0rd
    ports:
      - "1433:1433"
    volumes:
      - sqlserver-data:/var/opt/mssql

  mycroft-api:
    build:
      context: .
      dockerfile: Dockerfile.api
    ports:
      - "5000:80"
    environment:
      ConnectionStrings__Default: "Server=mycroft-db;Database=Mycroft;..."
    depends_on:
      - mycroft-db

  mycroft-ui:
    build:
      context: ./mycroft.client
      dockerfile: Dockerfile
    ports:
      - "3000:80"
    depends_on:
      - mycroft-api

volumes:
  sqlserver-data:
```

### 10.2. Dockerfile Multi-Stage (Backend)

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Mycroft.Server/Mycroft.Server.csproj", "Mycroft.Server/"]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Mycroft.Server.dll"]
```

---

## 11. Requisitos Funcionales y No Funcionales (Resumen)

### Funcionales (RF)

| ID | Módulo | Descripción |
|----|--------|-------------|
| RF 01 | Identity | Login corporativo, validación de dominio, JWT |
| RF 02 | Dashboard | KPIs, tareas pendientes, actividad reciente |
| RF 03 | Tasks | CRUD de tareas con metadata y adjuntos |
| RF 04 | IA Assistant | Integración con Grok para análisis de tareas |
| RF 05 | Trash | Borrado lógico y papelera de recuperación |
| RF 06 | Audit | Historial de cambios (quién, qué, cuándo) |
| RF 07 | Azure DevOps | Sincronización bidireccional asíncrona |
| RF 08 | Grid | Filtros complejos, ordenación, exportación |
| RF 09 | Calendar | Planificación temporal de tareas |
| RF 10 | Kanban | Drag & Drop con Optimistic Updates |
| RF 11 | Time Tracking | Imputación de horas con anti-solapamiento |
| RF 12 | User Directory | Búsqueda de colaboradores (GDPR) |
| RF 13 | Projects | Admin de proyectos, presupuestos, equipos |
| RF 14 | Releases | Autocreación de versiones de software |
| RF 15 | Archiving | Proyectos en modo solo lectura |
| RF 16 | Collaboration | Hilos de comentarios en tareas |
| RF 17 | Notifications | Emails asíncronos de cambios |

### No Funcionales (RNF)

| ID | Categoría | Objetivo |
|----|-----------|----------|
| RNF 01 | Disponibilidad | Uptime 99.9%, backups diarios, zero downtime deploy |
| RNF 02 | Rendimiento | CQRS: < 300ms lectura, < 600ms escritura |
| RNF 03 | Seguridad | BCrypt, JWT, SQL parametrizado, RFC 7807 |
| RNF 04 | Docker | Contenedores multi-stage, docker-compose |
| RNF 05 | Resiliencia | Polly para Azure DevOps, circuit breaker |
| RNF 06 | Files | Límite 10MB, PDF/JPG/PNG, viewer lightbox |

---

## 12. Convenciones de Nombrado

### Backend (C#)

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| Entidades | PascalCase | `Task`, `Project` |
| Interfaces | `I` + PascalCase | `ITaskRepository` |
| DTOs | PascalCase + `Dto` | `TaskDto`, `CreateTaskDto` |
| Commands | PascalCase + `Command` | `CreateTaskCommand` |
| Queries | PascalCase + `Query` | `GetTasksByProjectQuery` |
| Handlers | PascalCase + `Handler` | `CreateTaskCommandHandler` |
| Servicios | `I` + PascalCase + `Service` | `ITaskService` |
| Repositorios | `I` + PascalCase + `Repository` | `ITaskRepository` |
| Controllers | PascalCase + `Controller` | `TasksController` |
| Validators | PascalCase + `Validator` | `CreateTaskCommandValidator` |

### Frontend (TypeScript)

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| Componentes | PascalCase | `TaskCard`, `KanbanBoard` |
| Hooks | `use` + camelCase | `useTasksQuery`, `useAuth` |
| Services | camelCase | `tasksApi`, `authService` |
| Types/Interfaces | PascalCase | `TaskDto`, `User` |
| Constantes | UPPER_SNAKE_CASE | `API_BASE_URL` |

---

## 13. Roadmap de Implementación

### Fase 1: Fundación (MVP)
- ✅ Crear proyectos base (`Mycroft.Server`, `mycroft.client`)
- ⏳ Implementar capas Domain, Application, Infrastructure
- ⏳ Configurar EF Core + Dapper
- ⏳ Implementar MediatR + Pipeline Behaviors
- ⏳ Login básico con JWT
- ⏳ Multi-tenancy con Global Filters

### Fase 2: Core Features
- ⏳ CRUD de Proyectos y Tareas
- ⏳ Kanban con Drag & Drop
- ⏳ Time Tracking
- ⏳ Integración básica con Azure DevOps

### Fase 3: Avanzado
- ⏳ Auditoría completa
- ⏳ Notificaciones por email
- ⏳ IA con Grok
- ⏳ Reportes y exportación

### Fase 4: Producción
- ⏳ Réplicas de lectura SQL Server
- ⏳ CI/CD automatizado
- ⏳ Monitoreo y alertas
- ⏳ Backup y disaster recovery

---

## 14. Referencias y Documentación Relacionada

- [Convenciones de Código](coding-standards.md)
- [Índice de Requisitos](../docs/Index_Mycroft.md)
- [Arquitectura Detallada](../docs/architecture/Arquitectura_Mycroft.md)
- [Base de Datos - Módulo Identity](database/DB_Module_Identity.md)
- [Base de Datos - Módulo Workspace](database/DB_Module_Workspace.md)
- [Base de Datos - Módulo Time Tracking](database/DB_Module_Core_Tracking.md)

---

## Resumen Ejecutivo

Mycroft es una plataforma SaaS B2B multi-tenant que implementa:

✅ **Clean Architecture** con capas Domain, Application, Infrastructure y Endpoints  
✅ **CQRS** con EF Core (escritura) y Dapper (lectura)  
✅ **MediatR** para Commands/Queries con Pipeline Behaviors  
✅ **Vertical Slicing** por módulos de negocio independientes  
✅ **Multi-tenancy** con Global Query Filters en EF Core  
✅ **React 19 + TypeScript** con TanStack Query y Optimistic Updates  
✅ **SQL Server** como SGBD con arquitectura Master/Replica  
✅ **Docker** para entornos reproducibles  
✅ **Azure DevOps** integración asíncrona con ACL  

**Estado actual**: Fase inicial. Estructura de proyectos base creada. Arquitectura objetivo definida y documentada.

**Próximos pasos**: Implementar capas Domain/Application/Infrastructure y primer módulo vertical (Identity).

