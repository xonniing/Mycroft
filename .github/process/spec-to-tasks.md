# Proceso: De Especificación a Tareas

## Flujo completo

```text
 ┌────────────────────────┐
 │ 1. PO / Requisitos     │
 │    Recibe necesidad    │
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 2. ANALYZER            │ → spec.md estructurado
 │    Analiza requisitos  │ → Ambigüedades y gaps
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 3. Revisión humana     │ → Resolver dudas con PO
 │    y validación        │ → Marcar spec como validada
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 4. DECOMPOSER          │ → tasks.md
 │    Descompone          │ → Tareas backend/frontend
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 5. CLARIFIER           │ → clarifier-report.md
 │    Valida coherencia   │ → ✅ / ⚠️ / ❌
 └───────────┬────────────┘
             ▼
       ¿Bloqueantes?
        │          │
       SÍ          NO
        │          │
        ▼          ▼
  Volver a la       Listo para
  revisión humana   implementar
        │                 │
        └───────┬─────────┘
                ▼
 ┌────────────────────────┐
 │ 6. FULL-STACK-         │
 │    IMPLEMENTER         │ → Código backend/frontend
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 7. CODE-REVIEWER       │ → Informe de revisión
 │    Revisa sin modificar│ → Build y lint
 └───────────┬────────────┘
             ▼
       ¿Bloqueantes?
        │          │
       SÍ          NO
        │          │
        ▼          ▼
  Corregir y       Continuar a
  revisar de nuevo unit-tester
                          │
                          ▼
 ┌────────────────────────┐
 │ 8. UNIT-TESTER         │ → Tests + informe
 │    Crea pruebas        │ → Unitarias/integración
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 9. Validación final    │ → Build, tests y lint
 └────────────────────────┘
```

## Regla de oro

**Nunca se implementa sin haber pasado por los pasos 2 a 5.**

Antes de implementar, deben existir y estar validados:

- `spec.md`.
- `tasks.md`.
- Validación humana de la spec.
- `clarifier-report.md`.
- Informe del clarifier sin bloqueantes ❌.
- Dependencias previas de la tarea completadas.

Si falta alguno de estos elementos, el agente debe detenerse, indicar qué falta y redirigir al paso correspondiente.

## Estructura de documentos

```text
.github/
  docs/
    Documento-original.ext
  specs/
    EPXX-nombre/
      HU-XX-nombre/
        spec.md
        tasks.md
        clarifier-report.md
```

El documento original puede conservarse en `.github/docs/` cuando exista. La información validada y operativa debe quedar reflejada en `spec.md`.

## Responsabilidades de los agentes

### Paso 1: Recepción de requisitos

El PO o el equipo proporciona la necesidad funcional mediante documento, reunión u otra fuente válida. Deben identificarse la historia de usuario, el valor de negocio y los criterios de aceptación esperados.

### Paso 2: Análisis — `analyzer`

- **Entrada**: requisitos del PO o documento original.
- **Salida**: `.github/specs/EPXX-nombre/HU-XX-nombre/spec.md`.
- **Responsabilidad**: estructurar requisitos, criterios de aceptación, entidades, flujos, dependencias, ambigüedades y gaps.
- **No implementa código ni crea tasks.md**.

### Paso 3: Revisión humana y PO

- Revisar ambigüedades detectadas por `analyzer`.
- Resolver preguntas funcionales y técnicas con el PO.
- Actualizar `spec.md` con las respuestas.
- Marcar la especificación como `Validada` solo cuando los criterios sean verificables.

### Paso 4: Descomposición — `decomposer`

- **Entrada**: `spec.md` validada.
- **Salida**: `.github/specs/EPXX-nombre/HU-XX-nombre/tasks.md`.
- **Responsabilidad**: dividir la HU en tareas atómicas de backend y frontend.
- **Backend**: Domain, Application, Infrastructure y Mycroft.Server.
- **Frontend**: features, shared, hooks, services, types y páginas cuando aplique.
- **No implementa código**.

### Paso 5: Clarificación — `clarifier`

- **Entrada**: `spec.md`, `tasks.md` y contexto técnico.
- **Salida**: `.github/specs/EPXX-nombre/HU-XX-nombre/clarifier-report.md`.
- **Responsabilidad**: validar trazabilidad, arquitectura, dependencias, persistencia, DI, frontend y gaps técnicos.
- Si hay bloqueantes ❌, se vuelve a revisión humana. Si cambia el alcance, se actualiza `spec.md`, se ejecuta de nuevo `decomposer` y después `clarifier`.

### Paso 6: Implementación — `full-stack-implementer`

- **Entrada**: `spec.md`, `tasks.md` y `clarifier-report.md` sin bloqueantes.
- **Responsabilidad**: implementar únicamente las tareas aprobadas.
- **Backend**: .NET 10/C# 12 y Clean Architecture objetivo.
- **Frontend**: React 19, TypeScript 6, Vite 8 y estructura feature-based.
- **Persistencia**: SQL Server, EF Core y Dapper según corresponda.

### Paso 7: Revisión — `code-reviewer`

- **Entrada**: código implementado, tarea, spec y contexto.
- **Responsabilidad**: revisar backend y frontend, ejecutar build/lint y generar informe.
- No modifica el código revisado.
- Si hay bloqueantes, se corrige la implementación y se repite la revisión.

### Paso 8: Tests — `unit-tester`

- **Entrada**: implementación revisada sin bloqueantes.
- **Responsabilidad**: crear tests y generar informe.
- **Backend**: xUnit, Moq y FluentAssertions.
- **Frontend**: Vitest y React Testing Library cuando estén configurados o puedan configurarse dentro del alcance.
- Se separan unit tests e integration tests.
- Las APIs externas se simulan; nunca se llaman endpoints reales desde unit tests.

### Paso 9: Validación final

Ejecutar todas las comprobaciones disponibles según el alcance de la HU:

```powershell
dotnet build Mycroft.slnx
dotnet test
npm run build --prefix mycroft.client
npm run lint --prefix mycroft.client
npm run test --prefix mycroft.client
```

Si no existen tests o un script de tests, se marca como N/A o advertencia, nunca como bloqueante por sí solo.

## Alcance técnico de Mycroft

El proceso soporta explícitamente:

### Backend

- .NET 10.
- C# 12.
- ASP.NET Core.
- Clean Architecture objetivo: Domain, Application, Infrastructure y Mycroft.Server.
- SQL Server.
- EF Core para CRUD, relaciones, persistencia y migraciones.
- Dapper para consultas complejas u optimizadas.
- FluentValidation para DTOs de entrada cuando corresponda.
- ProblemDetails y middleware global de errores cuando estén configurados.
- DI manual por capas.

### Frontend

- React 19.
- TypeScript 6.
- Vite 8.
- Estructura feature-based.
- Componentes funcionales y tipados.
- Hooks, services y types separados según la funcionalidad.
- Estados de carga, error, vacío y éxito cuando apliquen.

### APIs externas

Las APIs externas son opcionales y solo se incorporan cuando la spec las requiera explícitamente. En ese caso:

- Se documenta el contrato, endpoint y origen.
- Las llamadas se encapsulan en servicios dedicados.
- `HttpClient` se registra mediante DI.
- Se aplica resiliencia cuando corresponda.
- Los tests usan mocks y nunca endpoints reales en unit tests.

## Reglas para cambios de base de datos

Cuando una spec cree o modifique entidades, el `decomposer` debe incluir, cuando sea aplicable:

1. Tarea de entidad o modelo de dominio.
2. Tarea de configuración Fluent API.
3. Tarea de repositorio.
4. Tarea de registro DI.
5. Tarea para generar y revisar la migración EF Core; especifica si CI la aplica automáticamente al entorno de despliegue y si el desarrollador puede aplicarla manualmente a SQL Server local. Nunca planifiques auto-migración al iniciar la API.
6. Criterio de validación con build.

La tecnología debe quedar indicada en `tasks.md`:

- EF Core para CRUD, relaciones, persistencia y migraciones.
- Dapper para consultas complejas u optimizadas.

No se aplican migraciones automáticamente al iniciar la API.

## Reglas para cambios frontend

Cuando una HU afecte al frontend, `tasks.md` debe contemplar cuando corresponda:

- Componentes en `features/{feature}/components` o `shared/components`.
- Hooks en `features/{feature}/hooks` o `shared/hooks`.
- Servicios API en `features/{feature}/services`.
- Types en `features/{feature}/types` o `shared/types`.
- Estados de carga, error, vacío y éxito.
- Build y lint frontend.
- Tests frontend si están configurados.

Las dependencias como React Query, React Router, Zustand, React Hook Form o Zod solo se añaden si la tarea las justifica y están instaladas o incluye explícitamente su configuración.

## Bloqueantes del flujo

El flujo se detiene únicamente ante estos casos:

1. Falta `spec.md`, `tasks.md` o `clarifier-report.md` cuando corresponde.
2. El informe del clarifier contiene bloqueantes abiertos.
3. La spec o las tasks no cubren los criterios de aceptación.
4. Existe una violación grave de arquitectura.
5. Falta una dependencia necesaria para implementar.
6. El código no compila durante la revisión.
7. Existe una vulnerabilidad de seguridad evidente.

El resto se documenta como advertencia o sugerencia y no detiene automáticamente el flujo.

## Resolución de bloqueantes

Cuando el `clarifier` encuentre bloqueantes:

1. Volver a la revisión humana.
2. Resolver la duda o defecto con el PO/equipo.
3. Actualizar `spec.md` o `tasks.md` según corresponda.
4. Ejecutar de nuevo `decomposer` si cambia el alcance.
5. Ejecutar de nuevo `clarifier`.
6. Continuar a implementación solo cuando no existan bloqueantes.

Cuando `code-reviewer` encuentre bloqueantes:

1. Devolver la tarea a implementación.
2. Corregir el código en el mismo alcance.
3. Ejecutar de nuevo build y lint.
4. Repetir `code-reviewer`.
5. Pasar a `unit-tester` solo cuando no existan bloqueantes.

## Estados recomendados

Cada HU puede reflejar su estado mediante una marca en `spec.md` o en el sistema de gestión:

- `Borrador`: requisitos recibidos, aún no validados.
- `Analizada`: `analyzer` completado.
- `Validada`: revisión humana completada.
- `Descompuesta`: `tasks.md` generado.
- `Clarificada`: `clarifier-report.md` sin bloqueantes.
- `En implementación`: trabajo aprobado en curso.
- `En revisión`: `code-reviewer` ejecutándose.
- `En testing`: `unit-tester` ejecutándose.
- `Completada`: validaciones finales correctas.
- `Bloqueada`: existe un bloqueo pendiente.

## Regla final

No se debe avanzar al siguiente paso si el anterior tiene bloqueantes abiertos. Todas las decisiones funcionales deben resolverse en revisión humana; los agentes técnicos deben aplicar la spec validada, mantener la trazabilidad y reportar cualquier desviación.

---

**Stack del proyecto:** .NET 10, C# 12, ASP.NET Core, SQL Server, EF Core, Dapper, React 19, TypeScript 6 y Vite 8.

**Última actualización:** 20 de agosto de 2026.
