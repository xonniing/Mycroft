# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Solicitud y decisiones del PO del 2026-10-31; `.github/docs/Index_Mycroft.md`; `.github/docs/functional-requirement/RF01_Identity_Access.md`; HU-01.2; HU-01.3; `.github/context/database/DB_Module_Identity.md`; contratos, validadores, servicios, repositorios y pruebas actuales de identidad en frontend y backend.
- **Fecha**: 2026-10-31
- **Estado**: Aprobada por el PO para implementación (2026-10-31)

---

## HU-01.7 — Validación y auto-login tras el registro

### Descripción

> Como visitante que completa el registro, quiero validar mis datos y acceder automáticamente cuando mis credenciales sean aceptadas, para llegar a mi workspace sin pasar por la pantalla de login.

### Precondiciones

- [ ] La ruta pública `/register` está disponible y el visitante no tiene una sesión activa.
- [ ] Están disponibles el endpoint de registro de HU-01.2 y el login por email y contraseña de HU-01.3.
- [ ] El registro crea un usuario personal con workspace aislado; el dominio del email no determina pertenencia ni autorización.
- [ ] El login no requiere OTP/MFA, verificación por correo ni SMTP.

### Flujo Principal

1. El visitante abre `/register` e introduce nombre completo, email, contraseña y confirmación de contraseña.
2. La interfaz valida el nombre completo con un máximo de 88 caracteres, el formato sintáctico del email y la política vigente de contraseña: mínimo 8 caracteres y al menos una mayúscula, una minúscula, un dígito y un símbolo.
3. La interfaz compara la contraseña con su confirmación. La confirmación es solo de uso local y no forma parte del contrato ni del cuerpo de la petición a la API.
4. Con los datos válidos, el cliente envía al endpoint de registro únicamente nombre completo, email y contraseña.
5. Si el email no pertenece a una cuenta activa, el sistema crea la cuenta activa y su workspace personal aislado: `IsPersonal = true`, `DomainName = NULL`, `AccountType = Personal`, rol `Admin` y nombre `{FullName}'s Workspace`. El nombre completo no es un identificador único y puede repetirse.
6. La API responde `204 No Content` tanto cuando el registro se crea como cuando se rechaza por email de una cuenta activa. El cliente no puede distinguir ambos casos a partir de esa respuesta.
7. Tras cualquier respuesta `204`, el cliente intenta iniciar sesión con el email y la contraseña introducidos, mediante el endpoint existente de HU-01.3.
8. Si el login es correcto, el cliente conserva el access JWT solo en memoria y navega directamente a `/dashboard`, sin pasar por `/login`.

### Flujos Alternativos

**FA-1: El email ya pertenece a una cuenta activa y las credenciales coinciden**
1. El endpoint de registro devuelve la misma respuesta `204 No Content` que para un alta creada y no crea otra cuenta ni workspace.
2. El cliente intenta el login con las credenciales introducidas.
3. Si el login es correcto, se autentica la cuenta existente, guarda el access JWT solo en memoria y navega a `/dashboard`.

### Flujos de Error

**FE-1: Confirmación de contraseña distinta**
1. La contraseña y su confirmación no coinciden.
2. Cuando el campo de confirmación tiene contenido, la interfaz muestra junto al campo `Las contraseñas no coinciden` mientras los valores difieran.
3. La interfaz bloquea el envío hasta que ambas contraseñas coincidan; el error se limpia al corregir la confirmación.
4. La confirmación no se envía a la API.

**FE-2: Datos de registro inválidos**
1. El nombre completo supera 88 caracteres, el email no tiene formato válido o la contraseña no cumple la política vigente.
2. El registro no se completa. La API conserva su validación de email (formato y máximo de 150 caracteres), nombre y contraseña; no se crea una sesión.

**FE-3: El login posterior al `204` no autentica**
1. El email no existe como cuenta activa o la contraseña no coincide; también se rechazan cuentas eliminadas.
2. La API devuelve `401 Unauthorized` con el error genérico `Usuario no autorizado`, sin revelar cuál condición falló ni emitir JWT.
3. El cliente no establece una sesión ni navega a `/dashboard`; permanece en `/register` y muestra `Usuario no autorizado` en un mensaje de error accesible.

**FE-4: Fallo de registro o de comunicación con la API**
1. La solicitud de registro o el login posterior falla por una respuesta distinta de `204`/login exitoso o por indisponibilidad de la API.
2. No se establece sesión ni se presenta el acceso como exitoso. El flujo y el tratamiento visual conservan el comportamiento genérico existente; no se revela información de cuenta.

### Criterios de Aceptación

- [ ] CA-1: El formulario de registro solicita nombre completo, email, contraseña y confirmar contraseña. `FullName` admite como máximo 88 caracteres y puede repetirse entre usuarios; no es un identificador único.
- [ ] CA-2: Se conserva la validación sintáctica del email y el límite de 150 caracteres aplicado por el contrato actual. El dominio no se usa para inferir organización, pertenencia o autorización.
- [ ] CA-3: Se conserva la política de contraseña vigente: al menos 8 caracteres, una mayúscula, una minúscula, un dígito y un símbolo; el backend almacena su hash con BCrypt y coste mínimo 12.
- [ ] CA-4: La interfaz compara contraseña y confirmación en vivo cuando la confirmación tiene contenido, muestra `Las contraseñas no coinciden` junto al campo si difieren, bloquea el envío mientras no coincidan y limpia el error al corregirlo. La confirmación no se añade al contrato ni a la petición de la API.
- [ ] CA-5: Un registro creado produce una cuenta activa y un workspace personal aislado, con `IsPersonal = true`, `DomainName = NULL`, `AccountType = Personal` y rol `Admin`, asociado solo a esa cuenta.
- [ ] CA-6: Una cuenta activa con el mismo email no genera otra cuenta ni workspace. El rechazo conserva una respuesta genérica e indistinguible: la API devuelve `204 No Content`, igual que en el alta creada.
- [ ] CA-7: Después de cualquier `204` del registro, el cliente intenta el login existente con el email y contraseña introducidos; no puede bifurcar el flujo según si la cuenta fue creada o ya existía.
- [ ] CA-8: Si el login posterior es exitoso, se acepta el access JWT en memoria y se navega directamente a `/dashboard`, sin paso por `/login` ni persistencia en `localStorage`, cookies o refresh token.
- [ ] CA-9: Si el login posterior devuelve `401`, tanto email inexistente/cuenta no activa como contraseña incorrecta conservan el mismo error `Usuario no autorizado`; el cliente permanece en `/register`, no emite/acepta token, no crea sesión y no navega al dashboard.
- [ ] CA-10: El flujo no añade OTP/MFA, verificación o envío de email, SMTP, autenticación social ni recuperación de contraseña.
- [ ] CA-11: El email no se consulta en vivo para revelar disponibilidad ni se añade un endpoint de comprobación como parte de esta HU. No se define debounce para una comprobación que no está especificada.

### Mockups / Referencias Visuales

> Se conserva la interfaz minimalista existente de registro y acceso de EP001. Para los casos nuevos, el copy confirmado es `Las contraseñas no coinciden` junto al campo de confirmación y `Usuario no autorizado` si el login posterior devuelve 401. No se modifica la composición visual acordada en HU-01.6.

### Dependencias

- **Depende de**: RF01 para identidad y acceso; HU-01.2 para registro personal aislado y validaciones; HU-01.3 para login, respuesta genérica, access JWT en memoria y ruta protegida `/dashboard`.
- **Bloqueada por**: Ninguna. Aprobación integral del PO registrada el 2026-10-31.

### Notas del PO

> Decisiones confirmadas por el PO el 2026-10-31:
>
> 1. El login verifica email y contraseña como una sola operación de autenticación. Si el email no existe o la contraseña no coincide, conserva el error genérico `Usuario no autorizado` para evitar enumeración.
> 2. El registro conserva una respuesta genérica e indistinguible para el email de una cuenta activa duplicada.
> 3. Se permiten nombres completos repetidos. `FullName` no es identificador único.
> 4. Se añade confirmar contraseña y se compara igualdad solo en la interfaz; no se incluye en la API.
> 5. Si el registro responde `204` y el login posterior con email y contraseña tiene éxito, el cliente establece el access JWT solo en memoria y navega a `/dashboard`, sin paso por `/login`. Si no se autentica, no crea sesión, conserva el flujo sin sesión y presenta un error genérico.
> 6. La confirmación se valida en vivo al tener contenido; si no coincide se muestra `Las contraseñas no coinciden` junto al campo, se bloquea el envío y el mensaje se limpia al corregir. Si el login posterior devuelve 401, se permanece en `/register` y se presenta `Usuario no autorizado`.
>
> La API actual devuelve `204 No Content` tanto tras crear una cuenta como cuando `RegistrationRejectedException` indica email activo duplicado. Por decisión aprobada por el PO al aceptar el auto-login, el cliente intenta el login existente después de cualquier `204`. Si el email pertenece a una cuenta activa y la contraseña coincide, se autentica esa cuenta; si la contraseña no coincide, el login devuelve el error genérico y no crea sesión.
>
> **Cambio aprobado respecto a requisitos previos:** esta decisión sustituye explícitamente la regla de RF01 que indica que el registro no inicia sesión automáticamente y la regla de HU-01.2 CA-8 que indica que, tras el alta, el cliente navega a `/login`. También reemplaza la declaración de HU-01.2 CA-10 de que el registro no emite JWT: ahora puede emitirse únicamente como resultado de un login posterior exitoso. Esta modificación funcional fue aprobada por el PO el 2026-10-31 y no debe interpretarse como una resolución técnica silenciosa. El resto del alcance de RF01 y HU-01.2/HU-01.3 se conserva.
>
> Se mantienen el workspace personal aislado, las validaciones actuales de email, nombre y contraseña, y la ausencia de OTP/MFA/SMTP, login social y recuperación de contraseña. El flujo no demuestra la titularidad del email.

---

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-01.7 | La regla previa decía que el registro no autenticaba y navegaba a `/login`; la nueva decisión autoriza el login posterior y auto-login exitoso. | ✅ Resuelta explícitamente por el PO el 2026-10-31; reemplazo registrado en Notas del PO. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-01.7 | El copy, el momento de validación y la permanencia en `/register` ante fallo del login posterior se confirmaron por el PO el 2026-10-31. | ✅ Resuelto |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | No quedan preguntas funcionales pendientes; el PO aprobó integralmente esta especificación. | Aprobada el 2026-10-31 | 2026-10-31 |