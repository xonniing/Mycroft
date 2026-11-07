# Informe de Coherencia — HU-02.1 Shell y navegación privada

## Resumen ejecutivo
- Auditoría documental: 2026-11-06; revisión de spec/tasks, instrucciones/agentes, contextos disponibles, RF/RNF y dependencias upstream. Se actualizó spec/tasks para registrar la aceptación PO de autenticación; no hubo cambios de código ni builds/tests.
- Estado: ⚠️ Pendiente del criterio PO de responsividad CA-8; base de autenticación aceptada como prerrequisito EP02.
- Tareas: **4/4**; CA: **8/8**; estimación: **4–8 h**; archivos declarados: 7 crear, 2 modificar.
- Bloqueantes: **1** (decisión PO CA-8); advertencias: **2**; preguntas: **1**.

## Trazabilidad CA → tareas
| CA | Tareas actuales | Resultado |
|---|---|---|
| CA-1 | EP02-HU02.1-T02 | Trazado |
| CA-2 | T01, T02, T03, T04 | Trazado |
| CA-3 | T04 | Trazado |
| CA-4, CA-5 | T03 | Trazado |
| CA-6 | T01 | Trazado |
| CA-7 | T02; acción real en HU-02.3-T11 | Trazado con dependencia |
| CA-8 | T04 | Trazado; aceptación responsive pendiente |

Todos los CA tienen tarea y no se detectan tareas huérfanas. La cobertura nominal no elimina los gates indicados.

## Validación A–K
- **A. Spec ↔ Tasks:** cobertura 8/8; CA-7 reserva el punto de entrada y delega la creación real a HU-02.3.
- **B. Arquitectura backend:** solo afecta frontend; no aplican capas ni repositorios backend.
- **C–D. Frontend y convenciones:** rutas/layout en `src/layouts`, placeholders en `src/features/{calendar,timeTracking}`; PascalCase y textos españoles conformes.
- **E–I. Datos, EF, DI, validación y mappers:** no hay acceso a BD, entidades, migraciones, servicios backend ni DTO de entrada.
- **J. Documentación:** no se exige JSDoc; no es una brecha contractual de esta HU.
- **K. Dependencias/gaps:** T01→T02/T03→T04 es acíclica. HU-02.2–02.7 consumen el shell. El PO acepta la base HU-01.3/HU-00.5 T17/T18 como prerequisito para EP02; esta aceptación no cambia el estado de ejecución de esas tareas upstream.

## Bloqueantes ❌
1. **CA-8, PO:** móvil/escritorio no tiene mockup, viewport ni condición verificable. T04 deja la aceptación condicionada a definición futura; el PO debe aprobar un criterio responsive.

## Advertencias ⚠️
1. No existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; existen `architecture.md`, `coding-standards.md` y cuatro diccionarios en `context/database/`. `Arquitectura_Mycroft.md` está desactualizado (CustomerId/estructura antigua).
2. Build/lint no prueban rutas privadas, teclado/logout ni viewports; faltan checks focalizados para CA-6/8.

## Pregunta abierta
1. **PO:** ¿qué viewport y criterio visual verificable acepta CA-8?

## Secuencia y dependencias
T01 habilita layout/rutas; T02 reserva Nueva tarea; T03 implementa perfil/logout; T04 agrega placeholders. HU-02.3-T11 aporta la acción y depende de T02. HU-02.4 consume `/profile`; HU-02.2, 02.5, 02.6 y 02.7 requieren el shell.

**Acción:** acordar un criterio responsive verificable para CA-8 antes de cerrar HU-02.1.
