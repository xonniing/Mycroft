# Informe de Coherencia — HU-01.3

## Revisión vigente — 2026-10-30

### Resumen ejecutivo
- Estado general: ✅ **Apta para iniciar tareas independientes**. La spec está aprobada por el PO el 2026-10-30.
- Bloqueantes funcionales/de proceso para T05: **0**. T04/T06/T07 esperan dependencias de implementación expresas.
- El contrato nuevo no está implementado: el cliente aún usa OTP y `App.tsx` no define `/dashboard`.
- No se ejecutaron builds ni tests.

### Decisiones aprobadas y consistencia
- Login con email + contraseña, sin OTP/MFA, SMTP, verificación de email ni recuperación.
- Un login válido recibe el único access JWT de una hora de HU-00.5. Token solo en memoria: sin `localStorage`, `sessionStorage`, cookies ni refresh token. Recargar exige login otra vez.
- Login correcto navega a `/dashboard`; la ruta protegida muestra un placeholder mínimo hasta RF02. Logout limpia la sesión.
- El Controller devuelve el JWT emitido por el servicio/Application; no firma ni valida JWT ni contiene lógica de autorización. La validación de requests autenticadas vive en middleware.

### Trazabilidad CA ↔ tareas vigentes
| Criterio | Cobertura en `tasks.md` |
|---|---|
| CA-1 | T04, T06 |
| CA-2 | T06 |
| CA-3 | T04-T06 |
| CA-4 | T04, T06 |
| CA-5 | T05-T07 |
| CA-6 | T07 |
| CA-7 | T05-T07 |
| CA-8 | T04, T06 |
| CA-9 | HU-00.5-T17/T18; cliente en T04/T06 |

Las tareas separan cliente API, estado compartido, componentes y rutas; no añaden backend ni persistencia. Los tests Vitest están asignados a los módulos afectados.

### Tareas legacy y activas
- **Legacy T01-T03:** no ejecutar en su forma OTP/MFA anterior. El código de `AuthPage`, `useAuthFlow` e `identityApi` aún contiene OTP; su retirada está pendiente.
- **Activas T04-T07:** T04 consume login directo; T05 crea sesión compartida; T06 conecta login/redirecciones; T07 protege `/dashboard` y ofrece logout.
- **T05** no tiene dependencias y puede arrancar primero dentro de esta HU.
- **T04** depende de HU-00.5-T17/T18 y T05. **T06** depende de T04/T05, HU-01.1-T01 y HU-00.5-T18. **T07** depende de T05/T06. Grafo acíclico.
- El router SPA y la ruta Home existen en código, pero no se certifica la finalización de HU-01.1-T01. La dependencia formal de T06 se mantiene hasta su aceptación en el backlog.

### Código y contexto contrastados
El cliente actual conserva etapa de OTP, verify y resend. `App.tsx` contiene `/`, `/login` y placeholder `/register`, pero no `/dashboard`. El endpoint actual de login devuelve un challenge; HU-00.5-T17/T18 debe proporcionar la respuesta directa. Esto evidencia trabajo pendiente, no cumplimiento parcial del contrato aprobado.

No existe `.github/context/frontend-architecture.md` ni `frontend-standards.md`; se aplican los contextos disponibles y la estructura feature-based existente. RF02 se consultó para limitar el contenido del placeholder.

### Bloqueantes, advertencias y preguntas
- **Bloqueantes funcionales/de proceso:** ninguno. La pregunta anterior sobre persistencia de sesión quedó resuelta por el PO el 2026-10-30.
- **Dependencias de implementación:** T04 espera T17/T18 y T05; T06 espera sus dependencias listadas; T07 espera T06. No son ambigüedades.
- **Advertencia:** el guard de SPA no sustituye autorización en backend. La pérdida de sesión tras reload es intencional; no añadir persistencia para evitarla.
- **Preguntas al PO:** ninguna. Memoria-only, reload/re-login y ausencia de cookies/refresh están aprobados.

### Gate y siguiente paso
**Gate: apta para comenzar T05** (**EP001-HU-01.3-T05**), independiente y sin bloqueos. El camino del login integrado empieza por HU-00.5-T17/T18 y T05; luego T04, T06 y T07 según dependencias. El código OTP existente no se declara como implementación del alcance nuevo.

---

## Archivo histórico previo (2026-10-23; no vigente)

## Resumen Ejecutivo
- Estado histórico (2026-10-23): spec pendiente de aprobación; el PO la aprobó el 2026-10-30 y ese gate quedó resuelto.
- Advertencias: 2.
- Revisión final: 2026-10-23. Se cotejaron las versiones actuales de `spec.md` y `tasks.md`, los informes previos, instrucciones, contextos disponibles, RF01/RF02 y HU-00.5.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ CA-1 a CA-8 están trazados a T01-T03; no se detectan tareas ajenas al alcance.
- ✅ Los recuentos son coherentes por rutas únicas declaradas: 4 archivos nuevos y 5 existentes modificados.
- ✅ T02 se integra con el router de HU-01.1 y la ruta `/register` de HU-01.2; reutiliza los endpoints de HU-00.5 sin alterar su contrato.
- ✅ Se conserva MFA obligatorio, el error 401 genérico y la exclusión de recuperación de contraseña.
- ✅ Solo tras MFA válido se navega a `/dashboard`; T03 protege la ruta, presenta el placeholder mínimo y permite logout.
- ✅ Las redirecciones de una sesión existente en `/` y `/login` completan los criterios compartidos con HU-01.1.

### Arquitectura, seguridad y coordinación
- ✅ El token se conserva solo en memoria y solo tras MFA. La estrategia está respaldada por HU-00.5-T16; no se añaden almacenamiento web persistente ni refresh token.
- ✅ Las tareas son frontend: no agregan servicios backend, acceso directo a datos, cambios EF Core ni migraciones.
- ✅ `shared/auth` y `features/auth/{components,hooks}` siguen la estructura feature-based; se reutiliza `identityApi` y no se duplica API fetch en componentes.
- ✅ Las pruebas propuestas cubren login, errores, OTP, redirecciones, guard de dashboard y logout.

## Advertencias ⚠️

1. ⚠️ **Cierre cruzado de EP001:** HU-01.3-T02/T03 depende de routing de HU-01.1 y T02 depende de HU-01.2-T20. Las dependencias están expresas y no forman un ciclo; la aceptación integrada requiere completar las tareas de esas HUs.
2. ⚠️ **Contextos separados ausentes:** no existen `.github/context/frontend-architecture.md`, `frontend-standards.md`, `database.md` ni `dependency-injection.md`. Se consultaron `architecture.md`, `coding-standards.md` y los contextos funcionales existentes.

## Bloqueantes ❌

1. Observación histórica del 2026-10-23: el gate de aprobación se resolvió con la aprobación PO del 2026-10-30; no bloquea la revisión vigente.

## Preguntas ❓

- No quedan preguntas funcionales. La estrategia de sesión en memoria y su alcance mientras vive la SPA están especificados en las tareas de HU-00.5/HU-01.3.

**Resultado histórico, supersedido:** esa evaluación correspondía al 2026-10-23. La aprobación PO del 2026-10-30 y el gate vigente constan en la sección inicial de este informe.