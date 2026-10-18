# Proceso: De Tarea a Código

## Flujo completo

```text
 ┌────────────────────────┐
 │ 1. Seleccionar tarea   │
 │    de tasks.md         │
 └───────────┬────────────┘
             ▼
 ┌────────────────────────┐
 │ 2. Verificar           │ → spec validada
 │    prerrequisitos      │ → clarifier sin bloqueantes
 └───────────┬────────────┘ → dependencias completas
             ▼
       ¿Prerrequisitos OK?
        │             │
       NO             SÍ
        │             │
        ▼             ▼
  Detener y       ┌────────────────────────┐
  redirigir al    │ 3. IMPLEMENTER         │
  agente previo   │    Backend o frontend  │
                  └───────────┬────────────┘
                              ▼
                  ┌────────────────────────┐
                  │ 4. Validación por tarea│
                  │    Build y lint        │
                  └───────────┬────────────┘
                              ▼
                  ┌────────────────────────┐
                  │ 5. CODE-REVIEWER       │
                  │    Revisa sin modificar│
                  └───────────┬────────────┘
                              ▼
                        ¿Bloqueantes?
                         │          │
                        SÍ          NO
                         │          │
                         ▼          ▼
                  Corregir en   ┌────────────────────────┐
                  implementación│ 6. UNIT-TESTER         │
                  y revisar otra│    Tests + informe     │
                  vez            └───────────┬────────────┘
                                             ▼
                                  ┌────────────────────────┐
                                  │ 7. Validación final    │
                                  │    Tests, build y lint │
                                  └───────────┬────────────┘
                                              ▼
                                  ┌────────────────────────┐
                                  │ 8. Actualizar tasks.md │
                                  │    y cerrar la tarea  │
                                  └────────────────────────┘
```

## Regla principal

Se implementa una sola tarea cada vez. No se comienza a codificar hasta comprobar todos los prerrequisitos y no se marca una tarea como completada mientras existan bloqueantes abiertos.

## Prerrequisitos obligatorios

Antes de implementar, verifica que:

- La tarea existe en `tasks.md`.
- `spec.md` está validada.
- Existe `clarifier-report.md`.
- El informe del clarifier no contiene bloqueantes ❌.
- Las dependencias previas de la tarea están completadas.
- El contexto técnico indicado en la tarea está disponible o ha sido revisado.
- No existen dudas funcionales o técnicas pendientes.

Si falta cualquiera de estos elementos:

1. Detén la implementación.
2. Indica exactamente qué requisito falta.
3. Redirige al agente o paso correspondiente:
   - `analyzer` para estructurar requisitos.
   - Revisión humana para resolver dudas.
   - `decomposer` para generar o actualizar tareas.
   - `clarifier` para validar coherencia.

## Paso 1: Seleccionar la tarea

1. Lee la tarea completa en `tasks.md`.
2. Identifica sus criterios de aceptación.
3. Comprueba la capa y el tipo de tarea.
4. Lee los archivos explícitos indicados en la tarea.
5. Comprueba las tareas de las que depende.
6. Busca implementaciones existentes antes de crear archivos nuevos.

No amplíes el alcance sin actualizar primero `spec.md` y `tasks.md` mediante el flujo correspondiente.

## Paso 2: Verificar contexto

Lee los archivos de contexto indicados por la tarea y, cuando existan:

- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/context/database.md`
- `.github/context/dependency-injection.md`
- `.github/context/frontend-architecture.md`
- `.github/context/frontend-standards.md`
- `.github/copilot-instructions.md`

Si la tarea requiere información que no está documentada, pregunta antes de implementar. No inventes contratos, endpoints, reglas de negocio, esquemas de SQL Server ni dependencias frontend.

## Paso 3: Implementar — `full-stack-implementer`

El implementer debe:

- Implementar únicamente la tarea seleccionada.
- Mantener cambios dentro del scope indicado.
- Extender código existente antes de duplicarlo.
- Inyectar interfaces en lugar de implementaciones concretas.
- Registrar en DI todo lo que cree cuando corresponda.
- Respetar la arquitectura y los criterios de aceptación.
- Preguntar si existe una ambigüedad no resuelta.

### Backend

Orden de capas:

```text
Domain → Application → Infrastructure → Mycroft.Server
```

Reglas principales:

- Domain no depende de otras capas.
- Application depende de Domain.
- Infrastructure depende de Domain y Application.
- Controllers usan servicios de Application.
- No se accede directamente a `DbContext`, conexiones o SQL desde Controllers.
- EF Core se usa para CRUD, relaciones, persistencia y migraciones.
- Dapper se usa para consultas complejas u optimizadas.
- Existe un único `MycroftDbContext`.
- Las entidades usan Fluent API cuando corresponde.
- Las migraciones se generan y revisan como artefactos EF Core; CI las aplica automáticamente al entorno de despliegue y el desarrollador puede aplicarlas manualmente a SQL Server local cuando la spec lo permita.
- No se aplican migraciones automáticamente desde `Program.cs`.
- Los repositorios exponen interfaces y se registran mediante DI.

Cuando una tarea modifique persistencia, incluye cuando sea aplicable:

- Configuración Fluent API.
- Generación y revisión de migración EF Core; identifica explícitamente la aplicación automática por CI al entorno de despliegue y, si está aprobada, la aplicación manual a SQL Server local.
- Registro del DbContext o repositorio en DI.
- Tests de integración si el riesgo lo justifica.

### Frontend

Orden recomendado:

```text
Types → Services → Hooks → Components → Pages
```

Reglas principales:

- Components específicos en `src/features/{feature}/components/`.
- Hooks específicos en `src/features/{feature}/hooks/`.
- Services API en `src/features/{feature}/services/`.
- Types en `src/features/{feature}/types/` o `src/shared/types/`.
- Componentes reutilizables en `src/shared/components/`.
- Componentes funcionales y tipados.
- Estados de carga, error, vacío y éxito cuando apliquen.
- No se accede a SQL Server desde React.
- No se hacen llamadas API directas desde componentes cuando corresponda un service/hook.
- No se añaden librerías por preferencia; deben estar instaladas o formar parte explícita de la tarea.

## Paso 4: Validación por tarea

Después de implementar cada tarea, ejecuta las comprobaciones correspondientes:

### Tarea backend

```powershell
dotnet build Mycroft.slnx
```

### Tarea frontend

```powershell
npm run build --prefix mycroft.client
npm run lint --prefix mycroft.client
```

Si la tarea afecta a ambos lados, ejecuta todas las comprobaciones aplicables. No continúes con la siguiente fase si el build falla.

## Paso 5: Code review — `code-reviewer`

El `code-reviewer`:

- Lee la tarea, spec, contexto y cambios realizados.
- Revisa backend y frontend.
- Ejecuta build y lint obligatorios.
- Genera un informe con archivos y líneas cuando sea posible.
- No modifica el código revisado.

Si encuentra bloqueantes:

1. Devuelve la tarea a implementación.
2. Corrige solo el scope de la tarea.
3. Ejecuta de nuevo las validaciones.
4. Repite el `code-reviewer`.

## Paso 6: Tests — `unit-tester`

El `unit-tester` se ejecuta únicamente después de un code review sin bloqueantes.

Debe:

- Crear tests y generar informe.
- Mantener unit tests separados de integration tests.
- Usar xUnit, Moq y FluentAssertions en backend.
- Usar Vitest y React Testing Library en frontend cuando estén configurados o se configuren dentro del alcance.
- Simular APIs externas con `HttpMessageHandler`.
- No llamar endpoints reales desde unit tests.
- No usar una base de datos real compartida en unit tests.
- Crear integration tests para EF Core, migraciones o Dapper cuando el riesgo lo justifique.

Casos mínimos cuando sean aplicables:

- Caso feliz.
- Entrada inválida o caso límite.
- Error de dependencia.
- `CancellationToken` en operaciones async.
- Estados de carga, error y éxito para componentes React.

## Paso 7: Validación final

Ejecuta todas las validaciones disponibles según el alcance:

```powershell
dotnet build Mycroft.slnx
dotnet test
npm run build --prefix mycroft.client
npm run lint --prefix mycroft.client
npm run test --prefix mycroft.client
```

Si no existen proyectos de tests o scripts configurados:

- Marca la comprobación como N/A o advertencia.
- No la marques como bloqueante por sí sola.
- Documenta el riesgo cuando la superficie modificada lo justifique.

## Paso 8: Actualizar `tasks.md`

Después de una implementación validada:

- Marca la tarea como completada.
- Añade evidencia de build, review y tests.
- Mantén intactos los criterios de aceptación originales.
- No marques la tarea como completada si hay bloqueantes.
- No cambies el alcance de la tarea durante la implementación.

Ejemplo de evidencia:

```markdown
### Estado de implementación
- Estado: ✅ Completada
- Build backend: ✅
- Build frontend: N/A
- Lint frontend: N/A
- Code review: ✅ Sin bloqueantes
- Tests: ✅ 8 passed
```

## DevOps y backlog

La actualización de `tasks.md` es obligatoria. La integración con Azure DevOps o cualquier agente `devops-integrator` es opcional y futura:

- No bloquea la implementación si no está disponible.
- No inventes una integración ni credenciales.
- Si existe posteriormente un agente DevOps, puede sincronizar el estado después de la validación final.

## Bloqueantes del proceso

Solo bloquean el avance:

1. Prerrequisitos incompletos.
2. Código que no compila.
3. Criterios de aceptación incumplidos.
4. Violación grave de arquitectura.
5. Vulnerabilidad de seguridad evidente.
6. Code review con bloqueantes abiertos.
7. Tests nuevos fallando.

El resto se registra como advertencia o sugerencia y no detiene automáticamente el flujo.

## Checklist por tarea

```markdown
- [ ] Tarea leída y entendida
- [ ] spec.md validada
- [ ] clarifier-report.md sin bloqueantes
- [ ] Dependencias completadas
- [ ] Contexto técnico leído
- [ ] Dudas funcionales y técnicas resueltas
- [ ] Código implementado dentro del scope
- [ ] DI actualizado cuando corresponde
- [ ] Persistencia revisada según EF Core/Dapper
- [ ] Migración creada si aplica
- [ ] Build ejecutado y correcto
- [ ] Lint ejecutado si aplica
- [ ] Code review realizado sin bloqueantes
- [ ] Tests creados o comprobación marcada como N/A
- [ ] Tests ejecutados y correctos si existen
- [ ] Evidencias añadidas a tasks.md
- [ ] Tarea marcada como completada
```

## Regla final

Una tarea solo está completada cuando el código implementado, sus validaciones, el code review y los tests aplicables han terminado sin bloqueantes. Si aparece una duda funcional o técnica que no pueda resolverse con la spec y el contexto, detén el proceso y pregunta antes de continuar.

---

**Stack del proyecto:** .NET 10, C# 12, ASP.NET Core, SQL Server, EF Core, Dapper, React 19, TypeScript 6 y Vite 8.

**Última actualización:** 20 de agosto de 2026.
