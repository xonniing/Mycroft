# Informe de Coherencia — HU-02.1 Shell y navegación privada

## Resumen ejecutivo
- Auditoría documental: 2026-11-06; revisión de spec/tasks, instrucciones/agentes, contextos disponibles, RF/RNF y dependencias upstream. Se actualizó spec/tasks para registrar la aceptación PO de autenticación; no hubo cambios de código ni builds/tests.
- Estado: ✅ T01-T04 implementadas. CA-8 se verificó el 2026-11-07 en 360×640 y 1280×720 CSS px.
- Tareas: **4/4**; CA: **8/8**; estimación: **4–8 h**; archivos declarados: 7 crear, 2 modificar.
- Bloqueantes: **0**; advertencias: **2**; preguntas abiertas: **0**.

## Trazabilidad CA → tareas
| CA | Tareas actuales | Resultado |
|---|---|---|
| CA-1 | EP02-HU02.1-T02 | Trazado |
| CA-2 | T01, T02, T03, T04 | Trazado |
| CA-3 | T04 | Trazado |
| CA-4, CA-5 | T03 | Trazado |
| CA-6 | T01 | Trazado |
| CA-7 | T02; acción real en HU-02.3-T11 | Trazado con dependencia |
| CA-8 | T04 | Verificado en viewports CSS 360×640 y 1280×720; sin overflow horizontal ni solapamiento del menú |

Todos los CA tienen tarea y no se detectan tareas huérfanas. La cobertura nominal no elimina los gates indicados.

## Validación A–K
- **A. Spec ↔ Tasks:** cobertura 8/8; CA-7 reserva el punto de entrada y delega la creación real a HU-02.3.
- **B. Arquitectura backend:** solo afecta frontend; no aplican capas ni repositorios backend.
- **C–D. Frontend y convenciones:** rutas/layout en `src/layouts`, páginas privadas en `src/features`; PascalCase y textos españoles conformes. El toast de registro se trasladó al layout y conserva su consumo/cierre.
- **E–I. Datos, EF, DI, validación y mappers:** no hay acceso a BD, entidades, migraciones, servicios backend ni DTO de entrada.
- **J. Documentación:** no se exige JSDoc; no es una brecha contractual de esta HU.
- **K. Dependencias/gaps:** T01→T02/T03→T04 es acíclica. HU-02.2–02.7 consumen el shell. La acción funcional «Nueva tarea» sigue delegada a HU-02.3-T11; este trabajo dejó su punto de integración sin duplicar comportamiento.

## Bloqueantes ❌
No quedan bloqueantes de PO. CA-8 tiene criterio verificable aprobado y T04 lo demostró en ambos viewports.

## Advertencias ⚠️
1. No existen `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`; existen `architecture.md`, `coding-standards.md` y cuatro diccionarios en `context/database/`. `Arquitectura_Mycroft.md` está desactualizado (CustomerId/estructura antigua).
2. La acción funcional «Nueva tarea» depende de HU-02.3-T11 y no se implementa en HU-02.1.

## Pregunta abierta
No quedan preguntas abiertas.

## Secuencia y dependencias
T01 habilita layout/rutas; T02 reserva Nueva tarea; T03 implementa perfil/logout; T04 agrega placeholders. HU-02.3-T11 aporta la acción y depende de T02. HU-02.4 consume `/profile`; HU-02.2, 02.5, 02.6 y 02.7 requieren el shell.

## Verificación de implementación (2026-11-07)
- `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client`: pasan.
- Suite completa frontend: 57/57 pasan. Las 9 pruebas focalizadas del shell cubren guardia de sesión, Home, rutas provisionales, perfil, logout, teclado y toast de registro.
- Playwright con endpoints API interceptados: en 360×640, `scrollWidth` coincide con `clientWidth` (345 px por scrollbar del navegador), las cuatro rutas están visibles y el menú abierto expande el header; en 1280×720, `scrollWidth` y `clientWidth` son 1280 px. La ruta activa presenta `aria-current="page"`.
- `dotnet`/API y SQL no participaron en la verificación visual; se usaron respuestas API controladas.

**Acción:** integrar la acción «Nueva tarea» de HU-02.3-T11 en el punto reservado del shell.

## Revisión de código (2026-11-07)

- ✅ T01-T04 están implementadas; build y lint frontend pasan, y las suites registradas en esta sesión pasan (57/57 frontend y 43/43 backend).
- ⚠️ CA-7 está trazado, pero no satisfecho de extremo a extremo mientras HU-02.3-T11 no integre la acción «Nueva tarea» en las cuatro secciones. Esto no invalida el punto de integración reservado por T02, pero impide cerrar la aceptación completa de HU-02.1.
- No se modificaron las tareas ni sus criterios en esta revisión.
