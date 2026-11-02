# Informe de Coherencia — HU-01.8 Feedback de carga y acceso tras el registro

## Resumen Ejecutivo
- Estado general: ✅ **Apto para implementación, sin bloqueantes**.
- Estado de aprobación: spec aprobada por el PO el 2026-11-02.
- Bloqueantes reales: **0**.
- Advertencias: **1**, técnica general y no bloqueante.
- Estado del backlog: T01-T03 son sincronización documental completada; T04-T07 están habilitadas para implementación según sus dependencias. No existe una tarea de Clarifier en el backlog; este informe es el artefacto del gate SDD, no una tarea de implementación.
- Verificación: inspección estática de documentos, rutas, contratos, código y tests cercanos. No se ejecutaron builds ni tests, conforme a la solicitud.

## Alcance consultado

- HU vigente: [spec.md](spec.md), [tasks.md](tasks.md) y el informe anterior de esta carpeta, leído solo para reemplazarlo; sus conclusiones no se tomaron como reglas vigentes.
- Instrucciones: [copilot-instructions.md](../../../copilot-instructions.md) y [clarifier.md](../../../agents/clarifier.md).
- Contexto disponible: [architecture.md](../../../context/architecture.md), [coding-standards.md](../../../context/coding-standards.md) y los cuatro diccionarios bajo `../../../context/database/` (Identity, Workspace, Core Tracking y Cross-Cutting).
- Contextos indicados por el agente que no existen como archivos: `../../../context/database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md`. No bloquean este cambio frontend sin modificaciones de backend/datos; se contrastaron las convenciones disponibles y la estructura real.
- Referencias citadas por T01-T03: HU-01.2 (spec/tasks), HU-01.3 (spec), HU-01.5/HU-01.6 (spec/tasks), RF01, índice `Index_Mycroft.md`, README y `RegistrationController`. También se revisaron las pruebas y superficies frontend nombradas por T04-T07.
- El índice `.github/specs/_index.md` no existe; la referencia disponible es `.github/docs/Index_Mycroft.md`.

## Validaciones ✅

### Spec ↔ Tasks

La cobertura funcional y técnica de CA-1..CA-11 está trazada. Las tareas separan la sincronización documental ya completada de los cambios frontend pendientes; no añaden trabajo backend, persistencia, entidades, migraciones o DI que esta HU no necesita.

| Criterio | Cobertura y resultado |
|---|---|
| CA-1 | T04/T05/T07: overlay compartido, conectado a login y al flujo de registro/login automático. |
| CA-2 | T04-T07: bloqueo visual de interacción y guardias síncronas contra envíos repetidos. |
| CA-3 | T04-T07: estado ocupado continuo y limpieza al terminar las ramas de éxito/error; T07 incluye pruebas de integración del overlay. |
| CA-4 | T06: solo `created` encadena exactamente una petición al endpoint de login existente con las credenciales enviadas. |
| CA-5 | T06/T07: token obtenido exclusivamente del login y sesión en `AuthSessionProvider`, solo en memoria; navegación autenticada al dashboard. |
| CA-6 | T07: texto exacto `Registro completado`, transportado por estado de navegación React Router y mostrado en dashboard. |
| CA-7 | T01/T06/T07 y contrato existente: duplicado `409` con código estable, mensaje literal, permanencia en `/register` y sin login/sesión. |
| CA-8 | T06/T07: fallo de login automático diferenciado, sin repetir registro ni crear sesión inválida, con enlace a `/login`. |
| CA-9 | T05: login normal conserva error genérico, formulario y ausencia de sesión/navegación tras rechazo o timeout. |
| CA-10 | T04/T06/T07: registro sin respuesta mantiene carga y bloqueo, sin timeout ni cancelación cliente; errores devueltos por API terminan la carga y permiten reintentar. |
| CA-11 | T06 más línea base backend: el registro creado permanece en `204 No Content` sin JWT; solo login emite el token. No se requiere cambio backend. |

### Contratos, rutas, código y tests cercanos

- `App.tsx` conecta `/register`, `/login` y `/dashboard`; el dashboard requiere sesión. El flujo actual todavía navega a `/login` tras alta y no presenta el toast, lo cual es precisamente el cambio asignado a T06/T07, no un bloqueo de planificación.
- `RegistrationController` distingue alta `204` y duplicado `409 application/problem+json` con `code: "email_already_registered"`; `RegistrationControllerTests` verifica ambas respuestas y la ruta. `IdentityController` expone el login existente. La línea base coincide con CA-11 y las ramas de CA-4/CA-7.
- `registrationApi` no configura timeout, señal de cancelación ni temporizador. `identityApi` conserva timeout de 15 s; es aplicable al login normal y automático, conforme a la spec. `AuthSessionProvider` mantiene el token en estado React en memoria.
- La línea base de tests no cubre todavía los cambios nuevos. Sin embargo, T04-T07 exigen la cobertura pendiente: integración del overlay en ambas operaciones, secuencia y guardia síncrona, errores/recuperación, duplicado, sesión, navegación y toast.
- Para CA-10, T06 exige un test con la promesa de registro todavía pendiente y sin timeout/cancelación; T07 exige verificar desde la página que overlay y bloqueo continúan hasta resolver esa petición. La implementación debe dejar explícito que la petición no se aborta por reloj; solo una respuesta de error de API termina ese estado.
- T07 define el toast mediante `state` de navegación React Router, consumo único en dashboard y cierre accesible. No fija `auto-dismiss` ni duración arbitraria, conforme a la aclaración vigente.

### Arquitectura y dependencias

- Las ubicaciones propuestas respetan la estructura existente: overlay compartido en `src/shared/components/`, páginas/hooks en `src/features/auth/{components,hooks}/`, servicios en `src/features/auth/services/` y pruebas junto al código. Los componentes consumen hooks/servicios; no hacen llamadas directas a API.
- No se proponen servicios/repositorios, entidades, DTO backend, migraciones ni cambios de acceso a datos. Las comprobaciones de capas, DI, FluentValidation y EF Core no aplican a este alcance.
- Dependencias acíclicas: T01/T02/T03 → T04 → T05 y T06 → T07; T05 y T06 pueden avanzar en paralelo tras T04. No hay dependencia de una tarea sobre el propio informe de Clarifier.
- Los contratos y reglas documentales vigentes de HU-01.2, HU-01.3, HU-01.5, HU-01.6, HU-01.7, RF01 y README concuerdan con la aprobación del 2026-11-02. En particular, el checklist actual de HU-01.6-T02 califica el resultado anterior del registro como línea base supersedida y remite el resultado actual a HU-01.8; ya no prescribe literalmente `/login` ni ausencia de auto-login.
- CA-11 vigente no contiene p95 ni objetivo de latencia. El PO eliminó el SLA de esta HU; RNF02 mantiene sus umbrales generales para los casos que describe, sin introducir un objetivo específico de registro aquí.

## Advertencias ⚠️

1. **Guía técnica general de RF01**: la sección frontend todavía recomienda TanStack Query `useMutation` y mostrar errores con componentes Toast, mientras `mycroft.client/package.json` no declara TanStack Query ni una librería Toast. T05 reutiliza el servicio/hook existente y T07 define un toast accesible mediante el estado de navegación, sin dependencia nueva. Es una recomendación técnica general, no un criterio funcional ni un bloqueo para esta HU; mantener el alcance específico aprobado.

## Bloqueantes ❌

**Ninguno.** No se detectan criterios sin cobertura, contratos incompatibles, dependencias cíclicas, cambios backend sin DI/migración, ni contradicciones funcionales activas que impidan empezar.

## Preguntas ❓

No quedan preguntas funcionales pendientes para el PO. La mecánica técnica del toast está suficientemente delimitada por T07: estado de navegación, consumo único y cierre accesible, sin duración predeterminada.

---

**Acción requerida:** ninguna para desbloquear. T04 está habilitada porque T01-T03 están completadas; T05 y T06 pueden ejecutarse en paralelo después de T04, y T07 después de T04 y T06. La única advertencia restante es la guía técnica general de RF01 descrita arriba. El implementer deberá ejecutar y hacer pasar los tests, build y lint indicados en las tareas como validación normal antes de darla por terminada; no se ejecutaron en esta revisión.