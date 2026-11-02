# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Solicitud del PO durante pruebas de EP001 y aclaraciones del 2026-11-02; HU-01.2; HU-01.3; HU-01.7; RF01; RNF02; HU-00.5
- **Fecha**: 2026-11-02
- **Estado**: Aprobada por el PO para implementación (2026-11-02)

---

## HU-01.8 — Feedback de carga y acceso tras el registro

### Descripción

> Como visitante que crea una cuenta o inicia sesión, quiero recibir feedback visible mientras se procesa mi solicitud y acceder directamente al dashboard después de completar el registro, para evitar envíos repetidos y continuar sin pasar por la pantalla de login.

### Precondiciones

- [ ] Las rutas públicas `/register` y `/login` están disponibles.
- [ ] El registro de HU-01.2 crea una cuenta y un workspace personal aislado y devuelve `204 No Content` sin JWT cuando el alta se crea correctamente.
- [ ] El login de HU-00.5/HU-01.3 autentica con email y contraseña y devuelve el access JWT que se mantiene solo en memoria.
- [ ] `/dashboard` está protegido y requiere una sesión autenticada.

### Flujo Principal

1. El visitante completa y envía el formulario de `/register`.
2. Mientras la petición de registro está pendiente, la interfaz muestra un indicador de carga bloqueante sobre la pantalla e impide interacciones o envíos repetidos.
3. La API confirma la creación de la cuenta y el workspace con `204 No Content`.
4. Sin navegar a `/login`, el cliente inicia automáticamente una petición de login usando el email y la contraseña ya introducidos.
5. Mientras el login automático está pendiente, se conserva el indicador de carga y se impiden envíos repetidos.
6. Si el login automático es correcto, el cliente establece la sesión en memoria, navega a `/dashboard` y muestra allí un toast con el texto `Registro completado`.
7. El usuario envía el formulario de `/login` de forma normal; mientras la petición está pendiente, la interfaz muestra el mismo tipo de indicador bloqueante y evita envíos repetidos.
8. Tras un login normal válido, el cliente establece la sesión en memoria y navega a `/dashboard`.

### Flujos Alternativos

**FA-1: Email ya registrado**
1. La API responde al registro con el resultado de duplicado definido por HU-01.2.
2. El cliente conserva el formulario en `/register`, muestra `Este correo ya está registrado.` y no inicia el login automático ni crea sesión.

### Flujos de Error

**FE-1: Datos de registro inválidos o error de API**
1. El registro es rechazado por validación o por un error distinto del alta creada y del duplicado.
2. No se inicia el login automático ni se crea una sesión.
3. Al concluir la petición con error, el indicador de carga desaparece, la interfaz presenta su error recuperable y permite corregir o volver a enviar.

**FE-2: El alta se crea, pero falla el login automático**
1. El registro se completó, pero la petición de login automático falla o no obtiene respuesta.
2. El indicador de carga termina cuando la petición de login termina o vence el timeout finito establecido para login por HU-01.3.
3. El cliente informa que la cuenta se creó pero no pudo abrirse la sesión y ofrece navegación a `/login`.
4. El cliente no vuelve a enviar el registro ni presenta el proceso como acceso completado; no conserva una sesión inválida.

**FE-3: Login normal rechazado o sin respuesta**
1. La autenticación normal falla o alcanza el timeout finito de login definido por HU-01.3.
2. El indicador de carga desaparece, el formulario se conserva y se muestra el error recuperable correspondiente.
3. No se establece sesión ni se navega a `/dashboard`; el usuario puede reintentar.

**FE-4: Registro pendiente sin respuesta**
1. La petición de registro permanece pendiente y no devuelve una respuesta.
2. El indicador de carga continúa visible y bloqueante mientras la petición siga pendiente; el cliente no añade timeout ni cancelación para el registro. Si el servidor devuelve un error, incluido un timeout de persistencia, la interfaz termina la carga y ofrece reintentar.

### Criterios de Aceptación

- [ ] CA-1: Al enviar los formularios de registro o login, se muestra un indicador bloqueante sobre la pantalla mientras la petición correspondiente está pendiente.
- [ ] CA-2: Mientras se muestra el indicador, no se puede volver a enviar el formulario ni disparar otra operación de registro/login desde la pantalla.
- [ ] CA-3: Al resolverse una petición de registro o login con éxito o error, el indicador asociado termina; las ramas de error recuperables permiten corregir o reintentar según corresponda.
- [ ] CA-4: Un registro creado continúa automáticamente con una petición al endpoint de login existente, usando las credenciales ya introducidas; el cliente no navega a `/login` antes de ese intento.
- [ ] CA-5: Un login automático correcto establece la sesión únicamente en memoria y navega a `/dashboard`; no se persiste el token en `localStorage`, `sessionStorage` ni cookies y no se usa refresh token.
- [ ] CA-6: Tras un registro y login automático correctos, se muestra en `/dashboard` un toast con el texto exacto `Registro completado`.
- [ ] CA-7: La ruta de duplicado conserva el resultado de HU-01.2/HU-01.7: muestra `Este correo ya está registrado.`, mantiene `/register` y no inicia login ni crea sesión.
- [ ] CA-8: Si el alta se creó y el login automático falla, se informa que la cuenta ya existe pero no se pudo iniciar sesión, y se ofrece navegar a `/login`; no se reintenta el alta ni se crea una sesión inválida.
- [ ] CA-9: Si el login normal falla, se conserva el formulario y el mensaje genérico vigente; no se crea sesión ni se navega al dashboard.
- [ ] CA-10: Una petición de registro que no recibe respuesta mantiene el indicador activo y bloquea interacciones hasta que la API responda; el cliente no establece timeout ni cancela la petición. Si la API devuelve un error, incluido un timeout de persistencia, la interfaz termina la carga y permite reintentar.
- [ ] CA-11: El endpoint de registro conserva `204 No Content` para un alta creada y no emite JWT. La sesión se establece exclusivamente mediante la respuesta del login existente.

### Mockups / Referencias Visuales

> No se proporcionan mockups. El indicador es un estado bloqueante de la pantalla de acceso existente. El toast se muestra después de la navegación a `/dashboard`.

### Dependencias

- **Depende de**: HU-01.2 para el contrato y resultado del registro; HU-00.5 para la emisión del access JWT en login; HU-01.3 para login, sesión en memoria, timeout del login normal y ruta protegida `/dashboard`; HU-01.7 para validación de registro y respuesta a emails duplicados.
- **Bloqueada por**: Ninguna; aprobación del PO registrada el 2026-11-02.
- **Afecta**: La regla de navegación posterior al alta de HU-01.2, HU-01.3, HU-01.5, HU-01.6, HU-01.7 y RF01 se sustituye por el flujo de esta HU. Se mantiene la prohibición de emitir JWT desde el endpoint de registro; el auto-login usa el endpoint existente de login.

### Notas del PO

> Aclaraciones confirmadas el 2026-11-02:
>
> - El indicador de carga es un overlay bloqueante de pantalla, tanto en registro como en login.
> - El registro válido debe continuar con una llamada automática al endpoint de login existente; no se navega a la pantalla de login si esa autenticación tiene éxito.
> - El mensaje `Registro completado` se muestra como toast en el dashboard después de navegar.
> - Si se crea la cuenta pero falla la llamada automática de login, se informa del fallo y se ofrece navegar a `/login`.
> - No se fija un SLA de latencia para el registro. El cliente no añade timeout ni cancelación a la petición de registro y mantiene el indicador hasta recibir una respuesta de la API. Si la API devuelve un error de persistencia, la interfaz finaliza la carga y permite reintentar.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| 1 | HU-01.8 | Mecanismo de transporte y cierre del toast al cambiar a `/dashboard`. | 🛠️ Decisión técnica documentada en HU-01.8-T07; no altera el texto ni el momento funcional aprobado. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| — | HU-01.8 | Las referencias anteriores de las HUs relacionadas se sincronizan con la aprobación de esta HU antes de implementar. | ✅ Resuelto por las tareas documentales de HU-01.8. |

## Preguntas para el PO

No quedan preguntas funcionales pendientes. Las aclaraciones técnicas están asignadas a Decomposer/Clarifier.