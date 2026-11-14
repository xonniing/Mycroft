# Informe de Coherencia — HU-03.7

## Resumen Ejecutivo
- Estado general: ⚠️
- Bloqueantes encontrados: 0
- Advertencias encontradas: 2
- Se releen completos `spec.md`, `tasks.md` y este informe. El flujo principal, CA-9 y T09 coinciden en la regla responsive; no hay bloqueantes. Permanecen la ausencia de contextos especializados y una precisión pendiente en los criterios de T03.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ La tabla de trazabilidad cubre CA-1 a CA-12; no se identifican tareas fuera del alcance aprobado.
- ✅ CA-1 a CA-6 se asignan a T06-T08. T08 conserva el borrado lógico y la navegación/permisos del historial; el modal solo abre y cierra, sin edición, petición ni guardado.
- ✅ CA-7 y CA-8 se cubren de entidad a tabla: T01-T05 agregan y proyectan `CreatedAt`; T03 prevé backfill histórico y T05 especifica `dd/MM/yyyy` sin desplazamiento de día por zona horaria.
- ✅ CA-9, CA-10 y CA-12 se asignan a T09; CA-11 se refleja en las tareas de navegación, grid y estilos mediante la conservación de rutas, permisos, datos e interacciones.
- ✅ El paso 5 del Flujo Principal, CA-9 y la descripción/criterios de T09 coinciden: Home pública (`/`) y shell privado al 100% del viewport hasta 1366 px inclusive, también en móvil, y al 80% por encima. El título de T09 («Aplicar ancho responsive a Home pública y páginas privadas») es general, pero no contradice ni cambia esos valores.
- ✅ El alcance excluye `/login` y `/register`: lo precisan el Flujo Principal y CA-9, la descripción de T09 prohíbe modificar `AuthLayout`/estilos de autenticación y CA-10/T09 AC-2 exigen conservarlos.
- ✅ T09 exige comprobar expresamente 1366 px, un ancho superior y un viewport móvil; también pide build y lint frontend.
- ✅ T09 conserva `/login` y `/register`: no modifica `AuthLayout` ni sus estilos. En `App.tsx`, `/` usa Home pública, las rutas de autenticación se declaran aparte y las rutas privadas heredan `PrivateAppLayout`.
- ✅ T09 limita sus archivos a `PublicHomePage.css` y `PrivateAppLayout.css`; no modifica contratos ni lógica funcional. Indica preservar rutas, permisos, datos e interacciones.
- ✅ La identidad privada EP002 permanece explícita en CA-12 y T09: los estilos, marca/logos, colores y fuentes mantienen como referencia `PublicHomePage.css` y `PublicHomePage.tsx`; el ancho es el único ajuste visual solicitado. Los placeholders privados heredan el shell.
- ✅ La spec no enumera los campos obligatorios, pero T07 concreta título, descripción, horas estimadas, proyecto y estado; el validador actual confirma esos cinco y hace obligatorio el motivo solo cuando el estado es `Blocked`. La tarea conserva esas reglas sin cambiar validaciones ni payload.

### Arquitectura Backend y acceso a datos
- ✅ T01/T10 modifican Domain sin dependencias externas. T02 amplía el servicio y contrato existentes; T03/T11 actualizan configuración EF y migraciones; T04 mantiene la lectura Dapper en `Infrastructure/Repositories/`.
- ✅ Las rutas de entidad, servicio, contrato, configuración, repositorio, snapshot, contexto y pruebas citadas corresponden a la estructura existente. `TaskReadRepository` usa `ITaskReadRepository` y `TaskService` depende de interfaces.
- ✅ No se crean servicios, repositorios ni endpoints nuevos, por lo que no se requiere una tarea adicional de DI. Los servicios/repositorios existentes están registrados mediante interfaces en `Application/DependencyInjection.cs` e `Infrastructure/DependencyInjection.cs`.
- ✅ No se propone acceso directo a `DbContext` desde Controllers; el endpoint existente delega en Application.
- ✅ Se conserva escritura EF Core y lectura Dapper parametrizada. T04 no altera filtros, aislamiento por organización, orden ni paginación.

### Entity Framework Core y fechas
- ✅ Se mantiene un único `MycroftDbContext`; la configuración de `Task` y el snapshot están en sus ubicaciones actuales de Infrastructure.
- ✅ T03 y T11 incluyen migraciones y actualización de configuración Fluent API/snapshot para `CreatedAt` y `UpdatedAt`.
- ✅ T03 define backfill de `CreatedAt` desde `TaskCreated`, con `Tasks.StartDate` como respaldo. La migración existente filtra eventos por `OrganizationId` y elige uno de forma determinista (`CreatedAt`, `Id`); el contexto Workspace/Cross-Cutting documenta las tablas y columnas relacionadas.
- ✅ T10/T11 definen `UpdatedAt` nullable, sin default ni backfill y sin asignación al crear o cambiar estado; no incorporan edición funcional.
- ✅ T03/T11 prohíben aplicar migraciones a bases de datos o añadir migración automática al arranque, conforme a las instrucciones locales.

### Arquitectura Frontend, convenciones y documentación
- ✅ Los componentes, tipos, estilos y pruebas están ubicados en features/layouts existentes y siguen las convenciones de nombres. T08 reutiliza el borrado y la ruta existente `/tasks/:taskId/history`, sin llamadas API nuevas.
- ✅ T06 cambia solo la etiqueta del elemento del menú a «Gestión de Tareas» y conserva el botón superior «Tareas»; T07 reutiliza el estilo existente para campos obligatorios.
- ✅ No se agregan DTOs de entrada ni mappers Entity↔DTO que requieran validadores o mappers nuevos. T02 amplía un contrato de lectura.
- ✅ No se modifican métodos públicos de Controller ni se añaden endpoints; no se identifica necesidad adicional de anotaciones Swagger/XML o JSDoc para el alcance descrito.
- ✅ RF03, RF05, RF06 y RF08, citados por la HU, contienen la nota de identidad visual privada EP002. No se crean IDs RF/RNF nuevos.

## Advertencias ⚠️

1. ⚠️ **Contextos requeridos ausentes:** no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se consultaron los archivos disponibles: `architecture.md`, `coding-standards.md`, los cuatro diccionarios de `.github/context/database/`, `.github/copilot-instructions.md`, `.github/agents/clarifier.md` y los RF aplicables. La falta de esos cuatro archivos limita la consulta de sus directrices especializadas; no se atribuye contenido supuesto a esas fuentes.
2. ⚠️ **Trazabilidad del backfill en T03:** la tarea requiere usar el evento `TaskCreated` o `Tasks.StartDate` como respaldo, pero sus criterios no exigen explícitamente correlación por `OrganizationId` ni desempate determinista si hay más de un evento. La migración existente ya aplica ambas salvaguardas (`OrganizationId` y orden por `CreatedAt`, `Id`); se recomienda conservarlas como condición verificable de T03 para que el requisito no dependa solo del artefacto actual.

## Bloqueantes ❌

- Ninguno.

## Preguntas ❓

- No quedan preguntas funcionales pendientes declaradas por la spec. `UpdatedAt` permanece nulo mientras esta HU no incorpore un flujo de actualización; cualquier asignación futura corresponde a otra HU.

---

**Acción requerida:** no hay bloqueantes para la implementación. Mantener documentada la ausencia de contextos y explicitar en T03 las condiciones de correlación/desempate del backfill.