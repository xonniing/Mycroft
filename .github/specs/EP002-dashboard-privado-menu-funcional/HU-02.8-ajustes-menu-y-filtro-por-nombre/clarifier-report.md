# Informe de Coherencia — HU-02.8 Ajustes del menú y filtro por nombre

## Resumen Ejecutivo
- Estado general: ⚠️ Coherencia funcional y técnica suficiente para avanzar; se señalan advertencias de precisión de pruebas y contexto documental.
- Bloqueantes: **0**.
- Advertencias: **6**.
- Cobertura trazable: **10/10 criterios de aceptación (CA-1 a CA-10)**.
- La spec está marcada **Validada por el PO (2026-11-07)**. Su tabla contiene cuatro preguntas únicas, todas respondidas y fechadas el 2026-11-07; la tabla de ambigüedades las da por resueltas y la dependencia indica que no hay bloqueos funcionales pendientes.
- Auditoría documental únicamente. No se ejecutaron builds, lint ni pruebas.

## Respuestas del PO y cierre de ambigüedades
La spec tiene estado «Validada por el PO (2026-11-07)». La sección «Preguntas para el PO» contiene cuatro filas únicas, cada una con respuesta y fecha 2026-11-07:

| Pregunta | Decisión registrada | Estado |
|---|---|---|
| 1. Búsqueda sin texto / mínimo | La búsqueda por nombre espera a texto no vacío; no se busca con texto vacío. | Respondida; reflejada en CA-4 y en las tareas. |
| 2. ID de URL no resoluble | Se conserva `assigneeId`, se muestra exactamente «Persona no disponible» y se puede limpiar. | Respondida; reflejada en CA-9 y en las tareas. |
| 3. Paginación | 20 resultados por página. | Respondida; reflejada en CA-10 y en las tareas. |
| 4. Resolución de ID sin texto | Se permite la consulta puntual por ID para restaurar la selección; no inicia una búsqueda por nombre. | Respondida; reflejada en CA-9 y en las tareas. |

La tabla «Ambigüedades Detectadas» marca resueltas las aclaraciones funcionales y «Dependencias» declara que no hay bloqueos funcionales pendientes. No quedan preguntas abiertas para el PO en esta HU.

## Trazabilidad CA → tareas
| Criterio | Tareas | Resultado documental |
|---|---|---|
| CA-1 | EP02-HU02.8-T08 | Perfil propio: muestra `FullName` y usa «Usuario» durante carga o error. |
| CA-2 | EP02-HU02.8-T08 | Panel superpuesto bajo el botón, fuera del flujo del layout. |
| CA-3 | EP02-HU02.8-T08 | Conserva Perfil, Cerrar sesión y teclado/accesibilidad de HU-02.1. |
| CA-4 | EP02-HU02.8-T01, T02, T05, T06 | Búsqueda parcial case-insensitive, solo con texto no vacío; selección única por nombre, sin GUID manual. |
| CA-5 | EP02-HU02.8-T01 a T06 | Ámbito autenticado y contrato/proyección mínimos `Id` y `FullName`. |
| CA-6 | EP02-HU02.8-T07 | Mantiene y aplica el mismo `assigneeId` mediante el contrato de tareas de HU-02.3. |
| CA-7 | EP02-HU02.8-T02 a T07 | Resultados vacíos, errores/reintento y ausencia de selección nueva por error o lista vacía. |
| CA-8 | EP02-HU02.8-T07 | Limpia únicamente `assigneeId`, conserva otros filtros y permite los defaults de HU-02.3. |
| CA-9 | EP02-HU02.8-T01 a T07 | Resolución puntual por ID en el tenant, conservación del ID, etiqueta exacta y limpieza. |
| CA-10 | EP02-HU02.8-T01 a T06 | Página de 20, metadatos de total y navegación sin perder texto de búsqueda. |

No se identifica una tarea ajena al alcance. La decisión de reemplazar la entrada manual de GUID afecta la experiencia de usuario; `assigneeId` y el contrato de consulta de tareas permanecen sin cambios.

## Validaciones
- **Arquitectura backend:** T01 define contratos y puerto en Application; T02 implementa el servicio; T03 implementa el repositorio Dapper en Infrastructure; T04 expone el controller que delega en Application. La secuencia y dirección de dependencias son coherentes. No se crea Domain ni entidad porque no se modifica el modelo.
- **Inyección de dependencias:** T02 registra manualmente `IUserDirectoryService` en `Application/DependencyInjection.cs`; T03 registra manualmente `IUserDirectoryReadRepository` → `UserDirectoryReadRepository` en `Infrastructure/DependencyInjection.cs`. Se usan interfaces y no se propone assembly scanning.
- **Acceso a datos y seguridad:** búsqueda y resolución por ID reciben `OrganizationId` derivada de `ICurrentUser`; el cliente no la envía. Ambas consultas filtran `Users.OrganizationId` y `IsDeleted = 0`. IDs inexistentes, eliminados o ajenos no se revelan; la resolución ajena/no disponible devuelve no encontrado.
- **Contrato y paginación:** T01 define respuesta `items`, `page`, `pageSize`, `totalCount`, página 1-based y tamaño fijo 20. T02 propaga página/tamaño; T03 especifica `OFFSET/FETCH`, conteo y orden `FullName, Id`; T04 fija rutas y respuestas; T05/T06 mantienen texto y selección al navegar páginas. `Id` desempata `FullName` y hace total el orden declarado.
- **Espera de texto y restauración:** T02 devuelve página vacía sin llamar a búsqueda para texto vacío/espacios; T04 expone página vacía; T05 deshabilita la búsqueda con texto vacío y usa una ruta separada para ID; T06/T07 cubren la selección restaurada, etiqueta no disponible y limpieza.
- **Privacidad y RF12:** el response y SQL exponen exclusivamente `Id` y `FullName`; se excluyen Email, Team/Department y campos privados. RF12 conserva términos heredados (`CustomerId`, Email/Team); prevalecen para esta HU la decisión explícita del PO, `OrganizationId` vigente y el alcance documentado en spec/tasks.
- **EF Core y migraciones:** no se agregan entidades, columnas ni esquema; no corresponde migración ni Entity Configuration. No se propone otro `MycroftDbContext` ni aplicar migraciones. Dapper es apropiado para estas lecturas paginadas.
- **Rutas/API:** T04 establece `GET /api/v1/users/directory?search={texto}&page={n}` y `GET /api/v1/users/directory/{userId:guid}`, autenticación, respuestas 200/404/401 y ausencia de `OrganizationId` del cliente. El controller no accede a repositorios, DbContext, conexión ni SQL.
- **Frontend y convenciones:** tipos, servicio, hook y selector se ubican bajo `features/tasks`; hook de perfil bajo `features/profile`; menú bajo `layouts`. HTTP se delega a servicio/hook y se usa TanStack Query ya contemplado por HU-02.3. Los nombres de servicio, repositorio, controller, hook y componente respetan las convenciones revisadas.
- **Dependencias relacionadas:** HU-02.1 aporta menú/teclado; HU-02.3 aporta `assigneeId`, tareas, QueryClient y fábrica Dapper; HU-02.4 aporta lectura del perfil. Las tareas declaran estos elementos como prerequisitos sin asumir que estén implementados.
- **Pruebas descritas:** se planifican pruebas de Application, repositorio, API, cliente, selector, TasksPage y UserMenu. Los comandos de build/test/lint que aparecen en tasks son criterios futuros; no se ejecutaron durante esta auditoría.
- **Contextos ausentes:** no existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`. Se contrastó con los contextos presentes: `architecture.md`, `coding-standards.md` y `database/DB_Module_Identity.md`, según también indica tasks.

## Advertencias ⚠️
1. **Precisión de las pruebas de búsqueda/paginación:** T03 exige búsqueda case-insensitive, conteo y orden determinista, pero su lista de aserciones no nombra explícitamente variaciones de mayúsculas/minúsculas, nombres duplicados entre páginas ni consistencia de `totalCount` con los mismos filtros. Conviene incluir esos casos; además, el contexto Identity no fija la collation SQL, por lo que la implementación debe garantizar la semántica case-insensitive requerida.
2. **Prueba integrada de restauración por ID:** T05 verifica que la operación por ID usa su ruta específica y T07 cubre restauración URL/retención del ID no resuelto; T06 cubre etiqueta y limpieza. No se enuncia de forma explícita una prueba integrada que restaure un ID resoluble sin texto de búsqueda y muestre su `FullName`. Añadirla haría verificable el camino positivo, además del fallback.
3. **Paginación inválida:** se define página 1-based y el cálculo de offset, pero no se especifica el tratamiento de `page` cero, negativo o fuera de rango ni se menciona validador para esos valores. Acordar/validar el comportamiento en implementación evita respuestas inconsistentes; no bloquea el flujo aprobado.
4. **Diferencia cruzada con HU-02.3:** HU-02.3 aún describe escribir un GUID en CA-13 y en la nota del PO. HU-02.8 declara explícitamente que sustituye esa decisión para la experiencia de usuario, manteniendo el contrato `assigneeId`; la precedencia queda documentada, aunque las specs relacionadas no están uniformadas.
5. **RF12 heredado:** RF12 menciona Email/Team y `CustomerId`, mientras el esquema Identity vigente define `OrganizationId` y no incluye Team; además, el archivo RF12 termina en un fragmento SQL sin completar. La divergencia está reconocida en spec/tasks y no debe usarse para ampliar esta HU ni reemplazar sus filtros de tenant.
6. **Documentación de APIs:** T04 sí pide metadata OpenAPI y códigos de respuesta; las tareas no mencionan XML comments o JSDoc. Las convenciones los recomiendan cuando aporten contexto, no como condición de bloqueo.

## Bloqueantes ❌
Ninguno identificado. Las tareas incluyen interfaces, registros DI manuales, acceso de lectura mediante repositorio, separación por capas, aislamiento tenant, filtro de borrado lógico, proyección mínima y no requieren cambios de esquema.

## Preguntas ❓
Ninguna pendiente para el PO. Las cuatro preguntas funcionales únicas constan respondidas y cerradas en la spec validada el 2026-11-07. Las advertencias anteriores son de precisión técnica/documental y no reabren decisiones ya aprobadas.

## Acción requerida
La cobertura documental es 10/10 CA y no hay bloqueantes. Mantener la precedencia explícita de HU-02.8 sobre la entrada manual de GUID de HU-02.3, y atender las advertencias de pruebas/consistencia documental durante la implementación o revisión de la spec. Auditoría documental: no se ejecutaron builds, lint ni pruebas.