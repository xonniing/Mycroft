# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y política de reintentos aprobada explícitamente en esta conversación; HU-01.3 y RF01 CA 1.7
- **Fecha**: 2026-11-13
- **Estado**: Aprobada por el PO

---

## HU-03.3 — Reintentos automáticos limitados en el login

### Descripción

> Como usuario que inicia sesión, quiero que el cliente reintente automáticamente algunos fallos transitorios del login con un límite definido, para poder recuperarme de errores intermitentes sin dejar la solicitud pendiente indefinidamente.

### Precondiciones

- [ ] El usuario está en el formulario de login existente y envía sus credenciales.
- [ ] El cliente utiliza el endpoint y el contrato de login existentes; el límite vigente es de 15 segundos por intento.
- [ ] La sesión se establece únicamente después de recibir una respuesta de login válida.

### Flujo Principal

1. El usuario envía el formulario de login y el cliente inicia el primer intento, con un timeout de 15 segundos.
2. Si el primer intento devuelve una respuesta de login válida, el cliente finaliza la solicitud, establece la sesión conforme a HU-01.3 y navega a `/dashboard`; no realiza reintentos.
3. Si ocurre un fallo de red, timeout o respuesta HTTP 5xx, el cliente espera 1 segundo y realiza el segundo intento, con un timeout de 15 segundos.
4. Si el segundo intento devuelve una respuesta válida, el cliente establece la sesión y navega a `/dashboard`; no realiza más intentos.
5. Si el segundo intento termina con un fallo reintentable, el cliente espera 2 segundos y realiza el tercer y último intento, con un timeout de 15 segundos.
6. Si el tercer intento devuelve una respuesta válida, el cliente establece la sesión y navega a `/dashboard`.
7. Si los tres intentos terminan en fallos reintentables, el cliente termina el estado de carga, muestra un error genérico recuperable, conserva el formulario y permite un nuevo envío manual.

### Flujos Alternativos

**FA-1: Respuesta HTTP 4xx**
1. Cualquiera de los intentos recibe una respuesta HTTP 4xx, incluido `401 Unauthorized`.
2. El cliente no vuelve a intentar automáticamente, termina el estado de carga y conserva el comportamiento de error existente; para `401` muestra `Usuario no autorizado`.
3. El formulario permanece disponible para un nuevo envío manual.

**FA-2: Nuevo envío manual después de un error**
1. Tras un error recuperable, el usuario vuelve a enviar el formulario.
2. El cliente inicia un nuevo ciclo de hasta tres intentos con los mismos timeout y esperas aprobados.

### Flujos de Error

**FE-1: Fallos reintentables agotados**
1. Los tres intentos terminan por fallo de red, timeout o respuesta HTTP 5xx.
2. El cliente no crea sesión ni navega a `/dashboard`; finaliza la carga, muestra un error genérico recuperable y mantiene el formulario disponible.

**FE-2: Login no válido**
1. El cliente recibe una respuesta no exitosa que no es HTTP 5xx, incluidos los estados 4xx.
2. El cliente no realiza reintentos automáticos ni crea sesión; finaliza la carga y presenta el error conforme al comportamiento existente.

### Criterios de Aceptación

- [ ] CA-1: Cada ciclo de envío incluye como máximo 3 intentos totales: 1 inicial y hasta 2 reintentos.
- [ ] CA-2: Cada intento tiene un timeout de 15 segundos; un intento que excede ese plazo termina como fallo de timeout y no deja la interfaz en carga.
- [ ] CA-3: El cliente reintenta únicamente fallos de red, timeout y respuestas HTTP 5xx.
- [ ] CA-4: El cliente no reintenta automáticamente respuestas HTTP 4xx, incluido `401 Unauthorized`; para `401` mantiene el mensaje genérico existente `Usuario no autorizado`.
- [ ] CA-5: Antes del segundo intento, el cliente espera 1 segundo; antes del tercero, espera 2 segundos.
- [ ] CA-6: Si los tres intentos agotan sus respectivos timeouts, el tiempo nominal máximo hasta mostrar el error final es 48 segundos: 15 + 1 + 15 + 2 + 15. Si un intento termina antes por otra respuesta fallida, el tiempo total puede ser menor.
- [ ] CA-7: Tras agotar los intentos reintentables, el cliente termina la carga, muestra un error genérico recuperable, conserva el formulario y permite iniciar manualmente un nuevo ciclo.
- [ ] CA-8: Mientras no se reciba una respuesta de login válida, el cliente no crea sesión ni navega a `/dashboard`, incluso si quedan reintentos.
- [ ] CA-9: Una respuesta válida en cualquier intento detiene el ciclo de reintentos, establece la sesión conforme a HU-01.3 y permite navegar a `/dashboard`.
- [ ] CA-10: El alcance se limita al cliente frontend; no modifica API, contrato de login ni persistencia de sesión.

### Mockups / Referencias Visuales

> Se conserva el formulario y la presentación de errores del login existente. No se solicita un cambio visual.

### Dependencias

- **Depende de**: EP001-HU-01.3 para el flujo de login, la sesión en memoria, la navegación tras autenticación válida y el manejo recuperable del error; RF01 CA 1.7 para impedir que el login quede pendiente indefinidamente.
- **Referencia de implementación existente**: `mycroft.client/src/features/auth/services/identityApi.ts` y `identityApi.test.ts`.
- **Bloqueada por**: Ninguna; la política de reintentos fue aprobada explícitamente por el PO.

### Notas del PO

> El PO solicitó inicialmente reintentos sin timeout y confirmó que acepta reintentos automáticos limitados manteniendo el timeout vigente. La política aprobada es: 3 intentos totales (1 inicial y 2 reintentos), timeout de 15 segundos por intento, reintentos solo para fallos de red, timeout y HTTP 5xx, sin reintentar respuestas 4xx incluido 401, espera de 1 segundo antes del segundo intento y 2 segundos antes del tercero. Tras agotar los intentos se muestra un error genérico recuperable, se mantiene el formulario y se permite un nuevo envío manual. No se crea sesión ni se navega al dashboard hasta recibir una respuesta de login válida. El máximo nominal antes del error final es 48 segundos.
>
> Los cambios se limitan al cliente frontend. No se modifica la API, su contrato ni la persistencia. No se actualiza RF01 en esta fase.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.3 | El número de intentos, timeout, categorías reintentables, esperas, recuperación y resultado exitoso están definidos por la aprobación explícita del PO. | Sin ambigüedades pendientes |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-03.3 | No se identifican gaps que impidan especificar el comportamiento aprobado. | — |

## Preguntas para el PO

No quedan preguntas funcionales pendientes: la política de reintentos fue aprobada explícitamente.