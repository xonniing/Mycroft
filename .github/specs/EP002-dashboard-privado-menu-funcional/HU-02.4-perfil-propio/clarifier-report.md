# Informe de Coherencia — HU-02.4 Perfil propio

## Resumen ejecutivo
- Auditoría documental de la spec y tasks actuales, contrastadas con los contextos disponibles. Solo se actualiza este informe; no se ejecutan builds ni pruebas.
- Estado de diseño: ✅ listo para implementación; el contrato HTTP está aprobado y especificado en T04/T05.
- Tareas: **7/7**; criterios de aceptación: **11/11** con tareas asociadas; estimación: **7–14 h**; archivos declarados: 14 crear, 4 modificar.
- Bloqueantes de diseño: **0**; advertencias: **3**; preguntas PO abiertas: **0**.
- Pendiente técnico de implementación/configuración: completar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` mediante la fábrica de conexiones de HU-02.3-T05. Es una dependencia técnica de T07, no una decisión abierta ni un bloqueo de diseño.

## Trazabilidad CA → tareas
| CA | Tareas según encabezados T01-T07 | Resultado |
|---|---|---|
| CA-1 | T02, T04, T07 | Cubierto: sesión autenticada, identidad y `OrganizationId` explícitos; sin filtro global requerido. |
| CA-2 | T01, T02, T04, T05, T06 | Cubierto: solo `FullName` editable. |
| CA-3 | T01, T02, T04, T05, T06 | Cubierto: obligatorio, máximo 150 caracteres y validación. |
| CA-4 | T02, T03, T04, T05, T06, T07 | Cubierto: usuario derivado de la sesión, no seleccionable por el cliente. |
| CA-5 | T02, T03, T04, T05, T06, T07 | Cubierto: nombre/email del servidor; Dapper en lectura, EF Core en escritura, misma base/configuración acordada y objetivo TTFB <300 ms. La configuración efectiva depende de HU-02.3-T05. |
| CA-6 | T03, T04, T05, T06, T07 | Cubierto: confirmación y errores recuperables/reintento. |
| CA-7 | T02, T04, T05, T06, T07 | Cubierto: `GET /api/v1/profile`, `200 OK`, `FullName` y `Email` del servidor. |
| CA-8 | T02, T03, T04, T05, T06 | Cubierto: `PATCH /api/v1/profile`, request solo `{ "fullName": "..." }` y `200 OK` con perfil actualizado. |
| CA-9 | T01, T02, T04, T05, T06 | Cubierto: `400 Bad Request` para nombre vacío, inválido o mayor de 150 caracteres. |
| CA-10 | T04, T05 | Cubierto: ambos endpoints responden `401 Unauthorized` sin sesión. |
| CA-11 | T02, T03, T04, T05, T06, T07 | Cubierto: no se admite `userId` en ruta/body; identidad y `OrganizationId` proceden de la sesión. |

## Validación A–K
- **A, Spec ↔ Tasks:** los 11 CA tienen tareas. Los contratos GET/PATCH, payloads, respuestas 200/400/401 y campo único editable están aprobados y reflejados en T04/T05.
- **B, Arquitectura backend:** Domain contiene regla/contrato; Application define contratos, servicio y validación; Infrastructure implementa persistencia/lectura; el Controller delega a Application.
- **C–D, Frontend y convenciones:** T05 ubica tipos, servicio y página en `features/profile`; define llamadas mediante `profileApi`, email de solo lectura y nombres convencionales.
- **E, Acceso a datos:** lectura Dapper parametrizada con `UserId` y `OrganizationId`; escritura EF Core. No se depende de un filtro global ni se consulta `PasswordHash`. La topología/configuración está decidida; HU-02.3-T05 implementa la fábrica que usa `ConnectionStrings:DefaultConnection` y T07 depende de ella.
- **F, Entity Framework:** se modifica `User.FullName` existente; no se crea esquema ni se requiere migración. Se conserva un solo `MycroftDbContext`.
- **G–H, DI y validación:** T06 registra servicio y validator manualmente en Application DI; T03 y T07 registran sus repositorios/interfaces en Infrastructure DI. Se incluye FluentValidation.
- **I, Mappers:** la lectura Dapper proyecta directamente al response, sin entidad ni mapper innecesario.
- **J, Documentación API:** T04 declara respuestas OpenAPI para 200, 400 (PATCH) y 401; no quedan dudas sobre acciones, rutas o contrato.
- **K, Gaps/dependencias:** no se identifican ciclos. La integración depende del shell de HU-02.1 y de la identidad de sesión (`ICurrentUser`).

## Advertencias ⚠️
1. No existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; se consultaron el diccionario `DB_Module_Identity.md`, los contextos disponibles y las referencias concretas de tasks.
2. RF12 describe teléfono y fecha de nacimiento para el perfil propio, mientras que el alcance aprobado de esta HU limita EP02 a `FullName` editable y `Email` de lectura. Prevalece la decisión del PO; queda una diferencia documental de alcance.
3. La aplicación no debe asumir global query filters: verificar en implementación el aislamiento explícito por `OrganizationId` y cubrir perfil ajeno, datos sensibles, límite de `FullName` y errores.
## Bloqueantes ❌
Ninguno. Los contratos HTTP y las decisiones funcionales/técnicas necesarias están aprobados y descompuestos en tareas.

## Preguntas PO ❓
Ninguna pendiente.

## Pendiente técnico y secuencia
T01 dominio → T02 contratos → T06 servicio/validator; T03 escritura EF Core; T07 lectura Dapper depende de HU-02.3-T05 para obtener conexiones desde `ConnectionStrings:DefaultConnection`. Completar y verificar esa configuración/fábrica durante la implementación; no reabrir la decisión de usar la misma base SQL en el MVP ni la excepción de no usar réplica. T04 expone el contrato aprobado y T05 integra la página con la API y el shell de HU-02.1. No se requiere migración para modificar el campo existente.
