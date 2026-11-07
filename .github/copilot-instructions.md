# Copilot Instructions — Mycroft

## Regla #1: No inventes nada. Pregunta siempre.

Si algo no está claro, si falta información, si hay ambigüedad o inconsistencia en la especificación: **PREGUNTA antes de actuar.**

---

## Regla #2: Consulta SIEMPRE el contexto local del repositorio antes de actuar.

No disponemos de herramientas de servidor Model Context Protocol (MCP). **El contexto de Mycroft reside exclusivamente en la carpeta local `.github/`**.

**Antes de escribir, modificar o revisar código:**
1. Debes consultar los archivos de contexto en [.github/context/](.github/context/) y [.github/docs/](.github/docs/) para obtener los requerimientos, estándares y convenciones estructuradas más recientes.
2. Está prohibido asumir o inventar nombres de tablas, tipos de columnas, hooks o estructuras frontend sin validar estos documentos.

---

## Regla #3: Este archivo es solo una guía de alto nivel.

**Este archivo (`copilot-instructions.md`) contiene únicamente directrices operativas globales.**

- ✅ **SÍ incluir aquí**: Guías de workflow de agentes, lineamientos de comunicación e índices.
- ❌ **NO incluir aquí**: Lógicas de negocio detalladas, fragmentos de código extensos o reglas de persistencia específicas.

Toda documentación detallada técnica debe estar en su respectivo archivo de contexto dentro de [.github/context/](.github/context/):
- Convenciones de código ➔ [coding-standards.md](.github/context/coding-standards.md)
- Arquitectura general ➔ [architecture.md](.github/context/architecture.md)
- Estructura de Base de Datos ➔ carpeta [database/](.github/context/database/)

---

## Proyecto

**Mycroft** es una plataforma SaaS B2B corporativa "Enterprise-Grade" de alto rendimiento para gestión de proyectos, control de tiempos (Time Tracking) e integración asíncrona con Azure DevOps.

**Componentes actuales:**
- **Mycroft.Server**: REST API monolítica modular impulsada por .NET 10 & C# 12.
- **mycroft.client**: SPA moderna construida con React 19, TypeScript y Vite.

---

## Workflow Obligatorio (SDD Pipeline)

Antes de implementar código para cualquier HU, debes haber completado (o exigir) el pipeline de planificación:

```
spec del PO ➔ [analyzer] ➔ [decomposer] ➔ [clarifier] ➔ implementación
```

### Regla de bloqueo estricto

Si el usuario solicita la implementación de una tarea y no posees lo siguiente en la HU:
1. Un archivo de especificación `spec.md` validado en `.github/specs/EPXX-nombre/HU-XX-nombre/`
2. Un archivo de tareas `tasks.md` con la tarea atómica descompuesta en la misma carpeta.
3. El reporte `clarifier-report.md` sin ❌ bloqueantes.

**➔ NO IMPLEMENTES.** Indica qué elemento del pipeline falta y ofrece ejecutar el agente correspondiente para generarlo.

---

## Agentes Disponibles

| Agente | Archivo | Cuándo usarlo |
|---|---|---|
| **analyzer** | [.github/agents/analyzer.md](.github/agents/analyzer.md) | Al recibir o iniciar la especificación (spec) del Product Owner. |
| **decomposer** | [.github/agents/decomposer.md](.github/agents/decomposer.md) | Tras la validación de la spec para desglosarla en backlog técnico atómico. |
| **clarifier** | [.github/agents/clarifier.md](.github/agents/clarifier.md) | Siempre antes de la implementación, para resolver bloqueos de arquitectura. |
| **full-stack-implementer** | [.github/agents/full-stack-implementer.md](.github/agents/full-stack-implementer.md) | Tareas de desarrollo Backend (.NET 10) y Frontend (React 19). |
| **code-reviewer** | [.github/agents/code-reviewer.md](.github/agents/code-reviewer.md) | Después de completar una tarea de desarrollo antes del commit. |
| **unit-tester** | [.github/agents/unit-tester.md](.github/agents/unit-tester.md) | Para generar suites de testing robustas (xUnit + Moq + FluentAssertions). |

---

## Contexto Técnico Crítico

Antes de realizar modificaciones, lee obligatoriamente:

| Archivo | Contenido / Directriz |
|---|---|
| [architecture.md](.github/context/architecture.md) | Capas de Clean Architecture, flujos MediatR, CQRS (EF Core + Dapper para alto rendimiento) y control de concurrencia optimista en SQL Server. |
| [coding-standards.md](.github/context/coding-standards.md) | Convenciones de nombrado C#/TS, directrices C# 12 (primary constructors, file-scoped namespaces), tipados y manejo estructurado. |
| Carpeta [database/](.github/context/database/) | Diccionario de datos de SQL Server, claves foráneas, índices de alta performance y restricciones de aislamiento Multi-Tenant (`OrganizationId`). |

### Migraciones de base de datos

- Copilot puede generar archivos de migración EF Core cuando una tarea lo requiera, pero no debe aplicarlos a ninguna base de datos ni ejecutar `dotnet ef database update` o scripts equivalentes.
- GitHub Actions aplica automáticamente las migraciones a Azure SQL durante el despliegue. El desarrollador puede aplicarlas manualmente a su SQL Server local de Docker mediante una acción explícita; nunca se ejecutan automáticamente al levantar Compose.
- No agregar aplicación automática de migraciones al iniciar la API (`Database.Migrate()` o equivalente).

---

## Directrices de Código de Mycroft (Resumen)

Para obtener detalles de formato completos, lee [.github/context/coding-standards.md](.github/context/coding-standards.md).

- **C# 12 & .NET 10**: Primary Constructors (obligatorio), collection expressions `[]`, file-scoped namespaces.
- **SGBD**: Microsoft SQL Server 2022. Tipos de datos correctos (`UNIQUEIDENTIFIER`, `BIT`, `NVARCHAR`, `DATETIME2`).
- **ORM Dual**: EF Core para Commands/Writes. Dapper para Queries/Reads.
- **Nombrado**:
  - Backend: `I*` (Interfaces), `*Service` (servicios), `*Repository` (repositorios), `*Controller` (microcontroladores REST), `*Command` / `*Query` (CQRS).
  - Frontend: `*Card` / `*Board` (PascalCase en componentes), `use*` (camelCase en hooks), `*Api` o `*Service` (servicios), `*Dto` (tipos compartidos).
- **Tipado**: Tipo explícito estricto en C# (evitar el uso de `var` excepto para tipos anónimos donde no se pueda declarar). `any` prohibido en TypeScript.
- **Inyección de Dependencias (DI)**: Registro manual explícito en `DependencyInjection.cs`. Está estrictamente prohibido el assembly scanning.
- **Desacoplamiento**: El backend jamás expone entidades persistentes. Todo se comunica a través de Flat DTOs inmutables generados de la API de contratos SSoT.

---

## Flujo de Trabajo y Comunicación de Copilot

1. **Planificación previa**: Describe de forma resumida cuáles son los archivos que vas a modificar/crear y qué lógica usarás.
2. **Clarificación proactiva**: Si detectas una brecha de información antes del desarrollo, detente y pide feedback.
3. **Confirmación del cambios**: Espera la aprobación del programador antes de invocar ediciones masivas en código.

---

## Idioma

- **Código**: Inglés técnico para el código fuente (clases, variables, comentarios de APIs, DTOs).
- **Comentarios internos**: Español para agilizar la lectura dentro del equipo de desarrollo.
- **Logs y excepciones**: Inglés técnico (facilidad de auditoría y telemetría en producción).
- **Documentación general**: Español.
## Identidad visual privada EP002

- Las vistas privadas actuales y futuras de EP002, incluidos sus placeholders, siguen la identidad visual vigente de la Home pública en colores, marca/logos, estilos y fuentes. La referencia normativa es `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`.
- Conserva las rutas, permisos, datos, contratos e interacciones funcionales definidos. Esta regla visual no autoriza ampliar el alcance ni crear requisitos funcionales.
- Al crear o actualizar cualquier `.github/agents/*.md`, conserva esta directriz. Mantén también una nota equivalente en todos los RF/RNF existentes y futuros, sin crear IDs ni RF/RNF nuevos.
- La directriz aplica solo a las vistas privadas de EP002; `/`, `/login` y `/register` conservan su apariencia y comportamiento propios.
