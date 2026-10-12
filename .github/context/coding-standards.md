# Convenciones de Código — Mycroft

> **Scope**: Estas convenciones aplican a este repositorio: backend .NET 10 y frontend React. Si una tarea modifica un sistema externo, debe respetar también las convenciones de ese sistema.

## Principios generales

- Implementar solo el alcance indicado por la spec y la tarea.
- Reutilizar o extender código existente antes de crear duplicados.
- Mantener responsabilidades pequeñas y claras.
- Preferir abstracciones en los límites entre capas.
- No introducir dependencias o patrones solo por preferencia personal.
- No añadir TODOs vacíos ni comentarios que describan código obvio.
- No añadir README u otra documentación adicional salvo que la tarea lo solicite.
- No incluir secretos, tokens, credenciales ni datos sensibles en el código o repositorio.

## Arquitectura backend

La arquitectura objetivo sigue esta dirección:

```text
Domain (sin dependencias de infraestructura)
   ↓
Application (depende de Domain)
   ↓
Infrastructure (depende de Domain + Application)
   ↓
Mycroft.Server / API (depende de Application)
```

- `Domain` contiene entidades, value objects, enums y contratos de dominio.
- `Application` contiene DTOs, servicios, validadores, mappers y reglas de aplicación.
- `Infrastructure` contiene EF Core, Dapper, repositorios, DbContext e integraciones externas.
- `Mycroft.Server` contiene Controllers, middleware y configuración de la API.
- Los Controllers no acceden directamente a repositorios, `DbContext`, conexiones ni SQL.
- Las clases de Infrastructure deben ser `internal` cuando no necesiten exposición pública.
- La estructura actual de `Mycroft.Server` puede ser temporal mientras se crean las capas objetivo.
- No deben existir dependencias circulares.

## Nombrado C#

| Elemento | Convención | Ejemplo |
|---|---|---|
| Clases | PascalCase | `UserService` |
| Interfaces | Prefijo `I` + PascalCase | `IUserService` |
| Entidades | PascalCase, sin sufijo innecesario | `User` |
| DTOs | PascalCase con `Dto` | `UserDto`, `CreateUserDto` |
| Responses | PascalCase con `Response` cuando aplique | `UserResponse` |
| Enums | PascalCase singular | `UserStatus` |
| Valores de enum | PascalCase | `Active`, `Inactive` |
| Servicios de Application | Sufijo `Service` | `IUserService` |
| Repositorios | Sufijo `Repository` | `IUserRepository` |
| Integraciones | Sufijo `ApiService` | `IProductsApiService` |
| Controllers | Sufijo `Controller` | `UsersController` |
| Middleware | Sufijo `Middleware` | `ExceptionHandlingMiddleware` |
| Mappers | Sufijo `Mapper` | `UserMapper` |
| Helpers | Sufijo `Helper` | `DateHelper` |
| Métodos async | Sufijo `Async` | `GetByIdAsync` |
| Propiedades | PascalCase | `CreatedAt` |
| Parámetros y variables | camelCase | `userId` |
| Campos privados | `_camelCase` | `_logger` |
| Constantes | UPPER_SNAKE_CASE | `DEFAULT_PAGE_SIZE` |
| Genéricos | Prefijo `T` | `TResponse` |

Usa nombres en inglés para código, APIs y mensajes técnicos. Los valores de negocio en español solo se permiten cuando la spec lo requiera.

## C# y .NET idiomático

### Primary Constructors

Usa Primary Constructors cuando mejoren la claridad y no oculten una lógica de inicialización importante:

```csharp
public sealed class UserService(
    IUserRepository userRepository,
    ILogger<UserService> logger) : IUserService
{
    public Task<UserDto?> GetByIdAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        return userRepository.GetByIdAsync(userId, cancellationToken);
    }
}
```

No crees campos privados que sean simples alias de parámetros del Primary Constructor:

```csharp
// Evitar
private readonly IUserRepository _userRepository = userRepository;
```

Solo crea un campo adicional si transforma, combina o adapta una dependencia.

### Tipos explícitos y `var`

Prefiere tipos explícitos como regla general cuando mejoren la legibilidad. Permite `var` cuando el tipo sea evidente o la declaración resulte más clara:

```csharp
User? user = await repository.GetByIdAsync(userId, cancellationToken);
List<User> users = [];
var projection = new { user.Id, user.Name };
```

No uses `var` para ocultar tipos relevantes ni tipos explícitos excesivamente largos cuando `var` sea claramente más legible.

### Collection expressions

Usa collection expressions cuando sean compatibles con el tipo y mejoren la claridad:

```csharp
List<string> roles = ["Admin", "User"];
private static readonly string[] allowedStatuses = ["Active", "Inactive"];
```

### Namespaces

Usa namespaces file-scoped:

```csharp
namespace Mycroft.Application.Services;
```

### Async y CancellationToken

- Usa `async/await` para operaciones asíncronas.
- Los métodos async terminan en `Async`.
- Acepta y propaga `CancellationToken` en operaciones I/O y operaciones largas.
- No uses `.Result`, `.Wait()` ni bloqueos síncronos sobre tareas.
- No añadas `CancellationToken` a métodos puramente síncronos.

### Expresiones y formato

- Usa expression-bodied members cuando el cuerpo sea sencillo.
- Usa interpolación de strings para construir texto normal.
- Usa logging estructurado, no interpolación en logs.
- Alinea parámetros verticalmente cuando una firma o llamada no quepa con claridad.
- Mantén formato consistente con el código cercano.

## Patrón Newspaper

Orden recomendado dentro de las clases:

1. Constantes y campos estáticos.
2. Campos privados.
3. Propiedades.
4. Constructores o Primary Constructor.
5. Métodos públicos.
6. Métodos protegidos.
7. Métodos privados.

No fuerces secciones vacías. Los métodos públicos deben aparecer antes que los detalles privados.

## DTOs, mappers y helpers

### DTOs

- Usa DTOs para los contratos de Application/API.
- No expongas entidades de Domain directamente desde Controllers salvo que la tarea lo justifique explícitamente.
- Usa nombres como `CreateUserDto`, `UpdateUserDto`, `UserDto` y `UserResponse`.

### Mappers

Los mappers Entity ↔ DTO deben ser clases estáticas dedicadas en `Application/Mappers/`:

```csharp
namespace Mycroft.Application.Mappers;

public static class UserMapper
{
    public static UserDto MapToDto(this User entity)
    {
        return new UserDto
        {
            Id = entity.Id,
            Name = entity.Name
        };
    }
}
```

Reglas:

- Un mapper por entidad/contrato principal cuando sea razonable.
- Usar extension methods con nombres `MapToDto` y `MapToEntity` cuando apliquen.
- No crear métodos privados de mapeo duplicados dentro de Services.
- No crear mappers con estado, constructores o dependencias.
- No registrar mappers estáticos en DI.
- No crear mappers en Domain ni Infrastructure.

### Helpers

- Usa helpers estáticos en `Application/Helpers/` solo para lógica pura y reutilizada.
- No inyectes dependencias en helpers.
- No crees un helper para una operación usada una sola vez.
- No dupliques lógica equivalente en varios Services.
- No registres helpers estáticos en DI.

## Persistencia: SQL Server

### EF Core

Usa EF Core para:

- CRUD.
- Relaciones y navegación.
- Persistencia de entidades.
- Configuraciones Fluent API.
- Migraciones.

Reglas:

- Debe existir un único `MycroftDbContext`.
- El DbContext debe vivir en Infrastructure/Persistence.
- Las entidades deben configurarse con Fluent API cuando haya relaciones, restricciones o convenciones importantes.
- Las migraciones se generan y revisan como artefactos EF Core; únicamente el pipeline de CI las aplica. No se aplican desde desarrollo ni al iniciar la API.
- No apliques migraciones automáticamente desde `Program.cs`.
- No accedas al DbContext directamente desde Controllers.

Ejemplo de configuración:

```csharp
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Name)
            .IsRequired()
            .HasMaxLength(200);
    }
}
```

### Dapper

Usa Dapper para consultas complejas u optimizadas cuando esté justificado:

- Centraliza SQL en constantes privadas cuando mejore la claridad.
- Usa parámetros, nunca interpolación con datos de usuario.
- Extrae helpers privados si se repite boilerplate de conexión o comandos.
- Propaga `CancellationToken` mediante `CommandDefinition` cuando aplique.
- Mantén Dapper dentro de Infrastructure.
- No uses reglas de Dapper para repositorios implementados exclusivamente con EF Core.

Ejemplo:

```csharp
private const string SELECT_BY_ID_SQL = "SELECT Id, Name FROM Users WHERE Id = @Id";

public Task<User?> GetByIdAsync(
    long userId,
    CancellationToken cancellationToken = default)
{
    return QuerySingleOrDefaultAsync<User>(
        SELECT_BY_ID_SQL,
        new { Id = userId },
        cancellationToken);
}
```

### Repositorios

- Las interfaces viven en Domain o Application según el contrato arquitectónico definido.
- Las implementaciones viven en Infrastructure/Repositories/.
- Los Services dependen de interfaces.
- Los Controllers no inyectan repositorios.
- Registra los repositorios en `Infrastructure/DependencyInjection.cs`.

## Dependency Injection

- Registra servicios de Application en `Application/DependencyInjection.cs`.
- Registra DbContext, repositorios e integraciones en `Infrastructure/DependencyInjection.cs`.
- Registra Controllers y middleware desde `Mycroft.Server` cuando corresponda.
- Inyecta interfaces, no implementaciones concretas.
- No uses service locator.
- No uses assembly scanning si el proyecto exige registro manual.
- No registres mappers ni helpers estáticos.
- Registra HttpClient únicamente cuando exista una integración externa.

## Controllers y API

- Hereda de `ControllerBase`, no de `Controller`.
- Usa `[ApiController]`.
- Usa rutas `api/v1/[controller]` salvo que la spec indique otra cosa.
- Usa atributos HTTP explícitos: `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`.
- Usa `ActionResult<T>` o `IActionResult` según la variedad de respuestas.
- Devuelve códigos HTTP coherentes con el contrato.
- Delega la lógica a servicios de Application.
- No accede a SQL Server, `DbContext` o repositorios directamente.
- No inyecta `IHttpContextAccessor` en Domain o Application.
- No se exige autenticación por defecto mientras la spec no la requiera.

Ejemplo:

```csharp
[ApiController]
[Route("api/v1/[controller]")]
public sealed class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("{id:long}")]
    public async Task<ActionResult<UserDto>> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        UserDto? user = await userService.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}
```

## APIs externas

Las APIs externas son opcionales y solo se implementan cuando la spec las requiera:

- Encapsula cada integración en un ApiService dedicado.
- Usa `HttpClient` mediante DI.
- No crees `HttpClient` manualmente en Application o Controllers.
- Configura URLs y opciones desde `IConfiguration`/Options, nunca hardcodees secretos.
- Aplica la resiliencia configurada por el proyecto cuando corresponda.
- Usa timeouts razonables.
- Maneja respuestas HTTP y serialización de forma explícita.
- Usa mocks en unit tests; no llames endpoints reales.
- Documenta el contrato, endpoint y origen de la API en la spec o contexto correspondiente.

No dupliques un ApiService existente. Extiéndelo si ya cubre el sistema externo y la tarea lo permite.

## Manejo de errores y logging

- Usa middleware global con `ProblemDetails` cuando esté configurado.
- No expongas stack traces, excepciones internas, secretos ni datos sensibles.
- Usa `ILogger<T>` con logging estructurado.
- Los logs y mensajes técnicos deben estar en inglés.
- Usa placeholders nombrados, no interpolación:

```csharp
logger.LogError(
    exception,
    "Error processing user {UserId}",
    userId);
```

- Usa `catch + log + throw` solo cuando el contexto aporte información o transformación relevante.
- No tragues excepciones silenciosamente.
- En repositorios, deja propagar errores de persistencia hacia Application salvo que exista una traducción necesaria.
- Usa `ArgumentOutOfRangeException` solo para argumentos inválidos que realmente lo requieran.
- Usa excepciones específicas para errores de aplicación cuando el proyecto las defina.

## Validación

- Usa FluentValidation para DTOs de entrada cuando corresponda.
- Coloca validadores en Application/Validators/.
- Regístralos en Application DI.
- Valida entradas en el límite adecuado.
- No dupliques validaciones idénticas en Controller y Service sin motivo.
- La validación de negocio que debe proteger invariantes pertenece a Domain.

## Documentación

### Backend

- Añade XML comments en interfaces y métodos públicos importantes cuando aporten contexto contractual.
- Añade Swagger/OpenAPI annotations o metadata en Controllers cuando el contrato lo requiera.
- No escribas comentarios XML obvios o redundantes.

### Frontend

- Añade JSDoc en funciones exportadas cuando aporten contexto, reglas o efectos no evidentes.
- Mantén la documentación técnica del contexto en español.
- No documentes cada función trivial por obligación mecánica.

## Frontend React y TypeScript

### Estructura

```text
mycroft.client/src/
  features/
    {feature}/
      components/
      hooks/
      services/
      types/
  shared/
    components/
    hooks/
    services/
    types/
    utils/
  layouts/
  pages/
```

- Componentes específicos en `features/{feature}/components/`.
- Componentes reutilizables en `shared/components/`.
- Hooks específicos en `features/{feature}/hooks/`.
- Hooks reutilizables en `shared/hooks/`.
- Servicios API en `features/{feature}/services/`.
- Tipos específicos en `features/{feature}/types/`.
- Tipos compartidos en `shared/types/`.
- No crees carpetas por capas si el feature-based existente resuelve el caso.

### Nombrado frontend

| Elemento | Convención | Ejemplo |
|---|---|---|
| Componentes | PascalCase | `UserProfile.tsx` |
| Hooks | `use` + camelCase | `useUserData.ts` |
| Funciones | camelCase | `fetchUserData` |
| Variables | camelCase | `isLoading` |
| Types/interfaces | PascalCase | `User`, `UserDto` |
| Servicios | camelCase | `userService.ts` |
| Tests | mismo nombre + `.test` | `UserProfile.test.tsx` |

### Componentes

- Usa componentes funcionales.
- Tipa props y valores de retorno cuando aporte claridad.
- Mantén componentes enfocados en presentación y composición.
- Extrae API calls a services/hooks cuando exista reutilización o complejidad.
- Contempla estados de carga, error, vacío y éxito.
- Usa elementos semánticos y nombres accesibles.
- No acoples lógica a clases CSS o detalles DOM innecesarios.

### Hooks

- Respeta las Rules of Hooks.
- No llames hooks condicionalmente.
- Limpia efectos y suscripciones cuando corresponda.
- Declara dependencias correctas en `useEffect`.
- Extrae lógica reutilizable solo cuando exista una responsabilidad clara.

### Services y API

- Mantén llamadas HTTP fuera de componentes cuando sea razonable.
- Usa `fetch` o la librería ya aprobada por el proyecto.
- Comprueba `response.ok` y transforma errores de forma consistente.
- Tipar respuestas y payloads.
- No hardcodear secretos, tokens ni URLs sensibles.
- No introducir React Query, React Router, Zustand, React Hook Form o Zod solo por preferencia; deben estar instalados o justificarse en la tarea.

### Estilos

No se impone Tailwind, Material UI ni otra librería de estilos mientras el proyecto siga en su estado inicial. Respeta el CSS existente y la decisión de diseño de cada tarea.

## Idioma

| Contexto | Idioma |
|---|---|
| Clases, métodos, propiedades y tipos | Inglés |
| Rutas API | Inglés y lowercase |
| Logs y mensajes técnicos | Inglés |
| XML comments | Español |
| Documentación de contexto | Español |
| Textos visibles de UI | Según la spec o decisión funcional |

## Seguridad

- No commits de secretos, tokens, passwords o connection strings reales.
- Usa configuración segura y variables de entorno para valores sensibles.
- No expongas datos personales innecesarios.
- No construyas SQL con interpolación de entradas externas.
- No desactives validaciones, antiforgery, CORS u otras protecciones sin justificación explícita.
- No registres payloads sensibles completos.
- No llames APIs externas reales desde unit tests.

## Formato y calidad de entrega

Antes de finalizar una tarea:

- `dotnet build Mycroft.slnx` debe pasar si afecta al backend.
- `npm run build --prefix mycroft.client` debe pasar si afecta al frontend.
- `npm run lint --prefix mycroft.client` debe pasar si afecta al frontend.
- Los tests se ejecutan cuando existan o cuando la tarea incluya su configuración.
- No se aplican migraciones automáticamente desde `Program.cs`.
- Las advertencias y decisiones relevantes se documentan en el informe correspondiente.

---

**Stack:** .NET 10, C# 12, ASP.NET Core, SQL Server, EF Core, Dapper, React 19, TypeScript 6 y Vite 8.

**Última actualización:** 20 de agosto de 2026.
