# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Solicitud y decisiones del PO del 2026-10-31; `.github/docs/Index_Mycroft.md`; `.github/docs/functional-requirement/RF01_Identity_Access.md`; HU-01.2; HU-01.3; `.github/context/database/DB_Module_Identity.md`; contratos, validadores, servicios, repositorios y pruebas actuales de identidad en frontend y backend.
- **Fecha**: 2026-10-31
- **Estado**: Aprobada por el PO para descomposición tras actualización funcional (2026-10-31)

---

## HU-01.7 — Validación de registro y respuesta a emails duplicados

### Descripción

> Como visitante que intenta registrarse, quiero recibir una indicación clara si mi email ya está registrado y continuar desde el formulario, para corregir mi flujo sin crear una cuenta duplicada.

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
6. Si el email pertenece a una cuenta activa, la API rechaza el duplicado sin crear otra cuenta ni workspace y permite al cliente distinguirlo de un alta creada.
7. Ante un email activo duplicado, el cliente muestra `Este correo ya está registrado.` y permanece en `/register`.
8. Tras un alta creada correctamente, el cliente continúa con el login existente definido por HU-01.8; el alta no emite JWT. El manejo de sesión, navegación y confirmación de éxito pertenece a HU-01.8.

### Flujos Alternativos

**FA-1: El email ya pertenece a una cuenta activa**
1. El endpoint de registro rechaza el duplicado con un resultado distinguible del alta creada y no crea otra cuenta ni workspace.
2. El cliente muestra `Este correo ya está registrado.` y permanece en `/register`.

### Flujos de Error

**FE-1: Confirmación de contraseña distinta**
1. La contraseña y su confirmación no coinciden.
2. Cuando el campo de confirmación tiene contenido, la interfaz muestra junto al campo `Las contraseñas no coinciden` mientras los valores difieran.
3. La interfaz bloquea el envío hasta que ambas contraseñas coincidan; el error se limpia al corregir la confirmación.
4. La confirmación no se envía a la API.

**FE-2: Datos de registro inválidos**
1. El nombre completo supera 88 caracteres, el email no tiene formato válido o la contraseña no cumple la política vigente.
2. El registro no se completa. La API conserva su validación de email (formato y máximo de 150 caracteres), nombre y contraseña; no se crea una sesión.

**FE-3: Credenciales de login no autorizadas**
1. En `/login`, el email no existe como cuenta activa o la contraseña no coincide; también se rechazan cuentas eliminadas.
2. La API devuelve `401 Unauthorized` con el error genérico `Usuario no autorizado`, sin revelar cuál condición falló ni emitir JWT.
3. El cliente no establece una sesión ni navega a `/dashboard`; conserva el formulario de login y presenta `Usuario no autorizado` en un mensaje de error accesible.

**FE-4: Fallo de registro o de comunicación con la API**
1. La solicitud de registro falla por una respuesta que no representa alta creada ni duplicado, o por indisponibilidad de la API.
2. No se establece sesión ni se presenta el acceso como exitoso. El flujo y el tratamiento visual conservan el comportamiento genérico existente; no se revela información de cuenta.

### Criterios de Aceptación

- [ ] CA-1: El formulario de registro solicita nombre completo, email, contraseña y confirmar contraseña. `FullName` admite como máximo 88 caracteres y puede repetirse entre usuarios; no es un identificador único.
- [ ] CA-2: Se conserva la validación sintáctica del email y el límite de 150 caracteres aplicado por el contrato actual. El dominio no se usa para inferir organización, pertenencia o autorización.
- [ ] CA-3: Se conserva la política de contraseña vigente: al menos 8 caracteres, una mayúscula, una minúscula, un dígito y un símbolo; el backend almacena su hash con BCrypt y coste mínimo 12.
- [ ] CA-4: La interfaz compara contraseña y confirmación en vivo cuando la confirmación tiene contenido, muestra `Las contraseñas no coinciden` junto al campo si difieren, bloquea el envío mientras no coincidan y limpia el error al corregirlo. La confirmación no se añade al contrato ni a la petición de la API.
- [ ] CA-5: Un registro creado produce una cuenta activa y un workspace personal aislado, con `IsPersonal = true`, `DomainName = NULL`, `AccountType = Personal` y rol `Admin`, asociado solo a esa cuenta.
- [ ] CA-6: Una cuenta activa con el mismo email no genera otra cuenta ni workspace; el resultado de duplicado se distingue del alta creada.
- [ ] CA-7: Ante un duplicado, el cliente muestra `Este correo ya está registrado.` y permanece en `/register` sin iniciar login; tras un alta creada continúa el flujo de login de HU-01.8.
- [ ] CA-8: El endpoint de registro no emite JWT. La sesión posterior al alta solo puede establecerse con una respuesta válida del endpoint de login existente, conforme a HU-01.8; la validación de registro/duplicado no persiste ni crea sesión por sí misma.
- [ ] CA-9: En `/login`, tanto un email inexistente/cuenta no activa como una contraseña incorrecta conservan el mismo error `Usuario no autorizado`; no se emite ni acepta token y no se crea sesión.
- [ ] CA-10: El flujo no añade OTP/MFA, verificación o envío de email, SMTP, autenticación social ni recuperación de contraseña.
- [ ] CA-11: El email no se consulta en vivo para revelar disponibilidad ni se añade un endpoint de comprobación como parte de esta HU. No se define debounce para una comprobación que no está especificada.

### Mockups / Referencias Visuales

> Se conserva la interfaz minimalista existente de registro y acceso de EP001. El login mantiene el copy genérico `Usuario no autorizado` cuando las credenciales no son válidas. No se modifica la composición visual acordada en HU-01.6.

### Dependencias

- **Depende de**: RF01 para identidad y acceso; HU-01.2 para registro personal aislado y validaciones; HU-01.3 para login, respuesta genérica, access JWT en memoria y ruta protegida `/dashboard`.
- **Bloqueada por**: Ninguna. Aprobación integral del PO registrada el 2026-10-31.

### Notas del PO

> Decisiones confirmadas por el PO el 2026-10-31:
>
> 1. El login verifica email y contraseña como una sola operación de autenticación. Si el email no existe o la contraseña no coincide, conserva el error genérico `Usuario no autorizado` para evitar enumeración.
> 2. Decisión del PO del 2026-11-01: ante un email activo duplicado, el registro muestra `Este correo ya está registrado.` y permanece en `/register`; el PO acepta revelar que existe una cuenta activa. Decisión sobre destino tras alta creada supersedida el 2026-11-02 por HU-01.8: el cliente invoca el login existente y, si autentica, navega a `/dashboard`.
> 3. Se permiten nombres completos repetidos. `FullName` no es identificador único.
> 4. Se añade confirmar contraseña y se compara igualdad solo en la interfaz; no se incluye en la API.
> 5. Decisiones históricas: el 2026-10-31 se había aprobado que alta y duplicado compartieran `204`; la actualización del PO del 2026-11-01 estableció `204` para alta y `409` con `code: "email_already_registered"` para duplicado. La regla posterior al alta fue supersedida por HU-01.8 el 2026-11-02; la rama duplicada sigue mostrando `Este correo ya está registrado.` y permanece en `/register` sin iniciar login.
> 6. La confirmación se valida en vivo al tener contenido; si no coincide se muestra `Las contraseñas no coinciden` junto al campo, se bloquea el envío y el mensaje se limpia al corregir. Los errores de credenciales en `/login` conservan `Usuario no autorizado`.
>
> El contrato anterior devolvía `204 No Content` tanto tras crear una cuenta como ante un email activo duplicado. Clarifier validó técnicamente el 2026-11-01 `204 No Content` para alta creada y `409 Conflict` con `ProblemDetails` RFC 7807 y extensión `code: "email_already_registered"` para duplicado.
>
> El duplicado continúa sin iniciar login. La creación exitosa delega en HU-01.8 el login automático y el resultado posterior; el login conserva el contrato de HU-01.3.
>
> Se mantienen el workspace personal aislado, las validaciones actuales de email, nombre y contraseña, y la ausencia de OTP/MFA/SMTP, login social y recuperación de contraseña. El flujo no demuestra la titularidad del email.

---

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-01.7 | El contrato anterior no distinguía el duplicado; el PO aprobó hacerlo explícito. | ✅ Resuelta funcionalmente por el PO y técnicamente por Clarifier el 2026-11-01. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-01.7 | No quedan gaps funcionales o técnicos bloqueantes para descomponer esta actualización. | ✅ Resuelto |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | No quedan preguntas funcionales pendientes para descomponer esta actualización. | Confirmado por el PO el 2026-11-01 | 2026-11-01 |