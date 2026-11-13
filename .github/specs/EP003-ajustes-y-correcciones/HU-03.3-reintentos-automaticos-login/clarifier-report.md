# Informe de Coherencia — EP003-HU-03.3

## Resumen Ejecutivo
- Estado general: ⚠️ **Sin bloqueantes; apta para implementación dentro del alcance aprobado, atendiendo las advertencias técnicas.**
- Bloqueantes encontrados: **0**.
- Advertencias encontradas: **3**.
- Revisión estática de spec, tasks, instrucciones del clarifier, contextos disponibles, HU-01.3, RF01 y fuente/tests actuales de auth. No se ejecutaron tests ni build.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ CA-1 a CA-10 tienen trazabilidad explícita en T01/T02. Las dependencias son acíclicas y las tareas no amplían el alcance: solo frontend, sin cambios de API, contrato, persistencia, rutas ni diseño.
- ✅ T01 especifica máximo de 3 intentos totales, timeout de 15 segundos por intento, esperas de 1 y 2 segundos y máximo nominal de 48 segundos; exige pruebas con temporizadores controlados.
- ✅ La política de reintento está delimitada a fallos de transporte/timeout (`statusCode: 0`) y HTTP 500-599. Excluye 4xx —incluido 401, que conserva `Usuario no autorizado`—, JSON inválido y cualquier error no clasificado como transporte/timeout. T01 pide expresamente tests de estos casos.
- ✅ Una respuesta válida termina el ciclo; cada invocación manual inicia uno independiente. Tras agotar reintentos se requiere error recuperable sin sesión, conservando el formulario y permitiendo un nuevo envío.
- ✅ T02 asigna correctamente la conservación de email/contraseña a `AuthPage` y su test; el estado `isPending`, el token y el resultado del login corresponden al hook. Exige comprobar en `AuthPage.test.tsx` que, mientras la promesa del servicio representa el ciclo pendiente, siguen activos el indicador de carga y el botón deshabilitado, sin sesión ni navegación.
- ✅ `tasks.md` no indica que el informe falte: su advertencia de estado SDD afirma que el informe de Clarifier confirma cero bloqueantes. El archivo de informe también existe.

### Contraste con código y tests actuales
- ✅ Las rutas de servicio, hook, página y sus tests existen en `src/features/auth/`.
- ✅ `AuthPage` es propietaria del estado local de email y contraseña. Solo limpia la contraseña tras éxito; ante rechazo conserva ambas credenciales. Envía `auth.isPending` a `AuthLayout` y deshabilita controles mientras el hook está pendiente.
- ✅ `useAuthFlow` mantiene `isPending` hasta que termina la promesa completa de `identityApi.login`, solo crea sesión si esta resuelve y limpia el estado pendiente en `finally`. `AuthPage` navega a `/dashboard` únicamente cuando el hook confirma éxito.
- ✅ Los tests actuales ya ejercitan carga mientras la promesa de login permanece sin resolver, respuesta exitosa con sesión/navegación, recuperación del formulario, rechazo 401 y nuevo envío manual. T02 pide completar las aserciones explícitas de ruta/sesión ausentes durante el intervalo pendiente y verificar el resultado terminal tras el ciclo reintentado.
- ✅ `identityApi` conserva los status HTTP no exitosos, incluidos 4xx/5xx; mapea 401 al mensaje genérico aprobado. Una respuesta 2xx con JSON inválido se convierte en `IdentityApiError` con su status HTTP, no en status 0. Actualmente el servicio aún no implementa reintentos; T01 es la tarea que los incorpora.
- ✅ HU-01.3 vigente define login directo sin OTP/MFA; T01-T03 de su descomposición son históricas/supersedidas y las tareas activas T04-T07, junto con el código actual, corresponden al flujo evaluado. CA 1.7 de RF01 concuerda con finalizar la carga, permitir recuperación y no crear sesión/navegar ante fallo.
- ✅ No se añaden entidades, persistencia ni componentes backend, por lo que migraciones, repositorios y registros DI no aplican.

### Contextos consultados
- ✅ Leídos `.github/agents/clarifier.md`, spec y tasks de HU-03.3, `.github/context/architecture.md`, `.github/context/coding-standards.md`, los documentos disponibles de `.github/context/database/`, `.github/copilot-instructions.md`, spec/tasks de HU-01.3 y `.github/docs/functional-requirement/RF01_Identity_Access.md`.

## Advertencias ⚠️

### Clasificación de errores en el servicio
- ⚠️ El `catch` exterior actual de `identityApi.post` convierte cualquier rechazo no reconocido como `IdentityApiError` en `statusCode: 0`; hoy los tests cubren rechazo de red y aborto por timeout, pero el código no demuestra que esos sean los únicos casos normalizados así. T01 ya exige que `statusCode: 0` se reserve a transporte/timeout, que los errores HTTP conserven su status y que JSON inválido/otros errores no reintenten. Verificarlo al implementar T01; no es bloqueo de planificación.

### Diferencia con RF01
- ⚠️ RF01 §3.1 describe `useMutation` de TanStack Query y errores mediante Toast; el código y las tareas de esta HU siguen `identityApi` + `useAuthFlow` y el mensaje accesible inline. Es una discrepancia real, pero no contradice el alcance aprobado ni bloquea esta HU. No migrar patrón ni UI en T01/T02; cualquier decisión de alineación debe tratarse aparte.

### Contextos no disponibles
- ⚠️ No existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Sí existen documentos por módulo dentro de `.github/context/database/`, revisados; DB/DI no son aplicables al alcance frontend. La validación frontend queda sustentada en arquitectura/coding standards disponibles y en las convenciones observadas en el cliente.

## Bloqueantes ❌
- Ninguno. Las condiciones funcionales y técnicas relevantes están asignadas a tareas verificables, sin violaciones de arquitectura ni cambios fuera de alcance.

## Preguntas ❓
- No hay preguntas funcionales pendientes. La discrepancia TanStack/Toast de RF01 queda como advertencia separada y no requiere ampliar esta HU.

**Acción requerida:** implementar T01 y luego T02 según la dependencia; validar la clasificación estricta de transporte/timeout, HTTP 5xx, exclusión de 4xx/JSON inválido y el estado pendiente sin sesión/navegación antes de respuesta válida. Conservar el formulario, el mensaje recuperable y el patrón visual actual. No incluir cambios backend ni migrar a TanStack/Toast en esta HU.