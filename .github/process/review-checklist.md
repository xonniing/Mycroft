# Checklist de Revisión — Mycroft

Este checklist se aplica a cambios de backend y frontend. Cada punto debe clasificarse como:

- ✅ **Cumplido**
- ⚠️ **Advertencia**
- ❌ **Bloqueante**
- N/A **No aplica**

Los bloqueantes siguen el criterio definido por `code-reviewer`: solo problemas que impiden continuar, rompen la arquitectura o comprometen la seguridad.

## Pre-implementación

- [ ] ¿Existe `spec.md` validada para la historia de usuario?
- [ ] ¿Existe `tasks.md` con tareas descompuestas?
- [ ] ¿El `clarifier` ha validado la coherencia?
- [ ] ¿No hay bloqueantes ❌ pendientes en el informe del `clarifier`?
- [ ] ¿Las dependencias de la tarea están completadas?
- [ ] ¿La implementación está terminada antes de pasar a `code-reviewer`?
- [ ] ¿`code-reviewer` no tiene bloqueantes abiertos antes de pasar a `unit-tester`?

## Arquitectura backend — Clean Architecture objetivo

La dirección esperada es:

```text
Domain
  ↓
Application
  ↓
Infrastructure
  ↓
Mycroft.Server / API
```

- [ ] ¿`Domain` no depende de ninguna otra capa? ❌ si existe una dependencia hacia Infrastructure/API.
- [ ] ¿`Application` depende solo de `Domain`? ❌ si accede directamente a Infrastructure o SQL Server.
- [ ] ¿`Infrastructure` depende de `Domain` y `Application`?
- [ ] ¿`Mycroft.Server` depende de Application para la lógica de aplicación?
- [ ] ¿Los Controllers dependen de servicios de Application?
- [ ] ¿Los Controllers evitan inyectar repositorios o `DbContext`? ❌ si acceden directamente a SQL Server.
- [ ] ¿Las interfaces están en la capa apropiada?
- [ ] ¿Las clases de Infrastructure son `internal` cuando corresponde?
- [ ] ¿No existen dependencias circulares?
- [ ] Si solo existe temporalmente `Mycroft.Server`, ¿la desviación está documentada? ⚠️

## Arquitectura frontend

- [ ] ¿La estructura sigue el enfoque feature-based?
- [ ] ¿Los componentes específicos están en `src/features/{feature}/components/`?
- [ ] ¿Los componentes reutilizables están en `src/shared/components/`?
- [ ] ¿Los hooks específicos están en `src/features/{feature}/hooks/`?
- [ ] ¿Los hooks reutilizables están en `src/shared/hooks/`?
- [ ] ¿Los servicios API están en `src/features/{feature}/services/`?
- [ ] ¿Los tipos están en `src/features/{feature}/types/` o `src/shared/types/`?
- [ ] ¿Los componentes son funcionales y están tipados?
- [ ] ¿Los componentes evitan llamadas directas a API cuando corresponde extraerlas a services/hooks?
- [ ] ¿Se contemplan estados de carga, error, vacío y éxito cuando aplican?
- [ ] ¿No se accede a SQL Server desde componentes o páginas? ❌ si ocurre.
- [ ] ¿No hay `console.log` en código de producción?
- [ ] ¿Las librerías frontend están instaladas y justificadas por la tarea?

## SOLID y diseño

- [ ] **S**: ¿Cada clase o módulo tiene una responsabilidad clara?
- [ ] **O**: ¿El diseño permite extensión sin modificar código no relacionado?
- [ ] **L**: ¿Las implementaciones respetan sus contratos?
- [ ] **I**: ¿Las interfaces son específicas y no excesivamente genéricas?
- [ ] **D**: ¿Se depende de abstracciones y no de implementaciones concretas? ❌ si se inyectan implementaciones donde corresponde una interfaz.
- [ ] ¿Se reutiliza o extiende código existente antes de duplicarlo?
- [ ] ¿No hay lógica duplicada significativa?
- [ ] ¿Los métodos y componentes tienen un tamaño razonable?

## Persistencia y acceso a datos

- [ ] ¿La base de datos utilizada es SQL Server?
- [ ] ¿Todo acceso a datos pasa por repositorios o una abstracción de Infrastructure?
- [ ] ¿EF Core se usa para CRUD, relaciones, persistencia y migraciones?
- [ ] ¿Dapper se usa para consultas complejas u optimizadas cuando está justificado?
- [ ] ¿La elección entre EF Core y Dapper está justificada por el caso de uso?
- [ ] ¿Existe un único `MycroftDbContext`?
- [ ] ¿Las configuraciones de entidades usan Fluent API cuando es necesario?
- [ ] ¿Las migraciones se generan/revisan como artefactos, CI las aplica automáticamente al entorno de despliegue y cualquier aplicación local es una acción manual explícita del desarrollador?
- [ ] ¿Los repositorios tienen interfaces y están en Infrastructure?
- [ ] ¿Las operaciones async aceptan y propagan `CancellationToken` cuando aplica?
- [ ] Si se usa Dapper, ¿las consultas SQL están centralizadas como constantes cuando mejora la claridad?
- [ ] Si se usa Dapper, ¿los helpers privados evitan duplicación de boilerplate?
- [ ] ¿No se construye SQL inseguro mediante interpolación con datos de usuario? ❌ si existe una vulnerabilidad evidente.

## Convenciones C# y .NET

- [ ] ¿Se usan Primary Constructors de C# 12 cuando mejoran la claridad?
- [ ] ¿Se evitan backing fields redundantes de Primary Constructors?
- [ ] ¿Se usan collection expressions `[]` cuando son apropiadas?
- [ ] ¿Se usan namespaces file-scoped?
- [ ] ¿Los parámetros se alinean verticalmente cuando no caben en una línea?
- [ ] ¿Se respeta el patrón Newspaper: declarations, properties, constructors, public methods, private methods?
- [ ] ¿Las clases e interfaces usan PascalCase?
- [ ] ¿Los campos privados usan `_camelCase`?
- [ ] ¿Los métodos async terminan en `Async`?
- [ ] ¿Se usa `CancellationToken` en operaciones async cuando aplica?
- [ ] ¿No hay magic numbers ni magic strings?
- [ ] ¿No hay TODOs vacíos o sin contexto?
- [ ] ¿XML comments y Swagger/OpenAPI annotations están presentes cuando se requieren? ⚠️ si faltan.
- [ ] ¿Los mappers están separados de los servicios cuando la arquitectura los requiere?

## Errores, validación y logging

- [ ] ¿Se respeta el middleware global de errores con ProblemDetails cuando existe?
- [ ] ¿No se exponen stack traces, secretos ni datos sensibles en respuestas?
- [ ] ¿Se usa `ILogger<T>` para errores relevantes?
- [ ] ¿Se aplica `catch + log + throw` solo cuando aporta valor y es coherente con el middleware?
- [ ] ¿Los DTOs de entrada tienen FluentValidation cuando corresponde?
- [ ] ¿Las validaciones están en Application y registradas en DI?
- [ ] ¿Los errores de API se representan mediante estados adecuados en frontend?
- [ ] ¿No se muestran detalles internos al usuario?
- [ ] ¿Los logs de depuración están limitados al desarrollo?
- [ ] ¿No se exige `ArgumentOutOfRangeException` indiscriminadamente?

## Inyección de dependencias

- [ ] ¿Los servicios de Application están registrados en `Application/DependencyInjection.cs`?
- [ ] ¿Los validators están registrados en Application?
- [ ] ¿El `DbContext` está registrado en Infrastructure?
- [ ] ¿Los repositorios están registrados en Infrastructure?
- [ ] ¿Los clientes HTTP están registrados en Infrastructure solo si existen APIs externas?
- [ ] ¿Se inyectan interfaces en lugar de implementaciones concretas?
- [ ] ¿No existe service locator pattern?
- [ ] ¿No se usa assembly scanning si el proyecto exige registro manual?

## APIs externas, si aplica

- [ ] N/A si la tarea no consume APIs externas.
- [ ] ¿La llamada está encapsulada en un servicio dedicado?
- [ ] ¿Application y Controllers evitan crear directamente `HttpClient`?
- [ ] ¿El cliente está registrado mediante DI?
- [ ] ¿Se utiliza la estrategia de resiliencia configurada en el proyecto cuando corresponde?
- [ ] ¿No hay URLs, tokens ni credenciales hardcodeados?
- [ ] ¿Los tests simulan `HttpMessageHandler` y no llaman endpoints reales?

## Frontend React y TypeScript

- [ ] ¿Los componentes usan PascalCase?
- [ ] ¿Los hooks usan el prefijo `use` y nombres camelCase?
- [ ] ¿Las funciones y variables usan camelCase?
- [ ] ¿Los tipos e interfaces usan PascalCase?
- [ ] ¿Los componentes evitan lógica de API innecesaria?
- [ ] ¿Los hooks respetan las reglas de React?
- [ ] ¿Los efectos se limpian cuando corresponde?
- [ ] ¿Los tipos no están duplicados?
- [ ] ¿La UI contempla carga, error, vacío y éxito cuando aplica?
- [ ] ¿Los formularios validan entradas y muestran errores comprensibles?
- [ ] ¿React Query, React Router, Zustand, React Hook Form o Zod solo se usan si están instalados y justificados?
- [ ] ¿No se añaden dependencias por preferencia personal?
- [ ] ¿Las funciones exportadas tienen JSDoc cuando aporta valor? ⚠️ si falta.

## Seguridad y calidad

- [ ] ¿No hay secretos, tokens o credenciales hardcodeados? ❌ si se exponen.
- [ ] ¿No se exponen datos sensibles en logs o respuestas?
- [ ] ¿Las entradas externas se validan?
- [ ] ¿No se desactivan validaciones o protecciones sin justificación?
- [ ] ¿No hay vulnerabilidades evidentes de inyección SQL? ❌ si existe una vulnerabilidad.
- [ ] ¿No se llaman APIs externas reales desde tests?
- [ ] ¿No se usa una base de datos real compartida en unit tests?
- [ ] ¿Los tests son deterministas y aislados?
- [ ] ¿No existen sleeps ni temporizadores largos en tests?

## Tests

- [ ] ¿Se respetaron los prerrequisitos de `unit-tester`?
- [ ] ¿Se cubre el caso feliz principal cuando es relevante?
- [ ] ¿Se cubre una entrada inválida o caso límite cuando aplica?
- [ ] ¿Se cubren errores de dependencias cuando aplica?
- [ ] ¿Se prueba `CancellationToken` en métodos async relevantes?
- [ ] ¿Se cubren estados de carga, error y éxito en componentes React?
- [ ] ¿Los unit tests están separados de los integration tests?
- [ ] ¿Las consultas Dapper complejas, migraciones y persistencia EF Core tienen integration tests cuando el riesgo lo justifica?
- [ ] Si no existen tests o scripts configurados, ¿se registra como N/A o advertencia y no como bloqueante?

## Validaciones de entrega

Ejecuta todas las comprobaciones disponibles:

```powershell
dotnet build Mycroft.slnx
dotnet test
npm run build --prefix mycroft.client
npm run lint --prefix mycroft.client
npm run test --prefix mycroft.client
```

- [ ] Backend build: ✅ / ⚠️ / ❌ / N/A
- [ ] Backend tests: ✅ / ⚠️ / ❌ / N/A
- [ ] Frontend build: ✅ / ⚠️ / ❌ / N/A
- [ ] Frontend lint: ✅ / ⚠️ / ❌ / N/A
- [ ] Frontend tests: ✅ / ⚠️ / ❌ / N/A
- [ ] Los errores de build bloquean la aprobación.
- [ ] Los fallos de tests existentes o nuevos se reportan con causa y ubicación.
- [ ] No se afirma que una validación se ejecutó si no fue posible ejecutarla.

## Criterios de aceptación

- [ ] ¿Se cumplen todos los criterios de aceptación de la tarea?
- [ ] ¿Cada criterio tiene evidencia en el código o en las validaciones?
- [ ] ¿No se ha implementado nada fuera del scope?
- [ ] ¿Los archivos modificados coinciden con la tarea?
- [ ] ¿La funcionalidad está cubierta por tests cuando el riesgo lo justifica?

## Clasificación de bloqueantes

Marca como ❌ **bloqueante** únicamente:

1. El código no compila o no supera el build requerido.
2. Se incumplen criterios de aceptación.
3. Existe una violación grave de arquitectura o una dependencia circular.
4. Hay acceso directo a SQL Server desde Controllers, componentes React o páginas.
5. Se inyectan implementaciones concretas cuando se requiere una interfaz.
6. Existe una vulnerabilidad de seguridad evidente.

El resto de incumplimientos se clasifica como ⚠️ **advertencia** o 💡 **sugerencia**, según su impacto.

## Resultado de revisión

```markdown
## Resultado
- Estado: ✅ Aprobado / ⚠️ Aprobado con observaciones / ❌ Rechazado
- Bloqueantes: N
- Advertencias: N
- Sugerencias: N
- Puntos N/A: N

## Evidencias
- Backend build: ✅ / ❌ / N/A
- Backend tests: ✅ / ❌ / N/A
- Frontend build: ✅ / ❌ / N/A
- Frontend lint: ✅ / ❌ / N/A
- Frontend tests: ✅ / ❌ / N/A

## Acciones requeridas
- ❌ ...
- ⚠️ ...
- 💡 ...
```

**Regla final:** no aprobar una implementación con bloqueantes ❌ abiertos. Las advertencias y sugerencias deben quedar documentadas, pero no impiden aprobar por sí solas.

---

**Stack del proyecto:** .NET 10, C# 12, ASP.NET Core, SQL Server, EF Core, Dapper, React 19, TypeScript 6 y Vite 8.
