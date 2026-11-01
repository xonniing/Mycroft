# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Solicitud y decisiones del PO del 2026-10-31; `.github/docs/Index_Mycroft.md`; `.github/docs/functional-requirement/RF01_Identity_Access.md`; HU-01.2; HU-01.3; `.github/context/database/DB_Module_Identity.md`; contratos, validadores, servicios, repositorios y pruebas actuales de identidad en frontend y backend.
- **Fecha**: 2026-10-31
- **Estado**: Aprobada por el PO para descomposición tras actualización funcional (2026-10-31)

---

## HU-01.7 — Validación y rechazo genérico de emails duplicados

### Descripción

> Como visitante que intenta registrarse, quiero que el email activo duplicado no cree otra cuenta y que el registro no inicie sesión automáticamente, para continuar por el flujo normal de acceso sin revelar la existencia de cuentas.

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
7. Tras cualquier respuesta `204`, el cliente navega a `/login` sin intentar iniciar sesión, crear una sesión ni navegar a `/dashboard`.

### Flujos Alternativos

**FA-1: El email ya pertenece a una cuenta activa**
1. El endpoint de registro devuelve la misma respuesta `204 No Content` que para un alta creada y no crea otra cuenta ni workspace.
2. El cliente navega a `/login`, igual que después de un alta creada, sin revelar si el email ya estaba asociado a una cuenta.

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
1. La solicitud de registro falla por una respuesta distinta de `204` o por indisponibilidad de la API.
2. No se establece sesión ni se presenta el acceso como exitoso. El flujo y el tratamiento visual conservan el comportamiento genérico existente; no se revela información de cuenta.

### Criterios de Aceptación

- [ ] CA-1: El formulario de registro solicita nombre completo, email, contraseña y confirmar contraseña. `FullName` admite como máximo 88 caracteres y puede repetirse entre usuarios; no es un identificador único.
- [ ] CA-2: Se conserva la validación sintáctica del email y el límite de 150 caracteres aplicado por el contrato actual. El dominio no se usa para inferir organización, pertenencia o autorización.
- [ ] CA-3: Se conserva la política de contraseña vigente: al menos 8 caracteres, una mayúscula, una minúscula, un dígito y un símbolo; el backend almacena su hash con BCrypt y coste mínimo 12.
- [ ] CA-4: La interfaz compara contraseña y confirmación en vivo cuando la confirmación tiene contenido, muestra `Las contraseñas no coinciden` junto al campo si difieren, bloquea el envío mientras no coincidan y limpia el error al corregirlo. La confirmación no se añade al contrato ni a la petición de la API.
- [ ] CA-5: Un registro creado produce una cuenta activa y un workspace personal aislado, con `IsPersonal = true`, `DomainName = NULL`, `AccountType = Personal` y rol `Admin`, asociado solo a esa cuenta.
- [ ] CA-6: Una cuenta activa con el mismo email no genera otra cuenta ni workspace. El rechazo conserva una respuesta genérica e indistinguible: la API devuelve `204 No Content`, igual que en el alta creada.
- [ ] CA-7: Después de cualquier `204` del registro, el cliente navega a `/login` sin intentar autenticar automáticamente; el resultado visible no depende de si se creó una cuenta o se rechazó un email activo duplicado.
- [ ] CA-8: El registro no inicia sesión, no acepta ni conserva un access JWT y no navega a `/dashboard`; el acceso requiere que el usuario complete `/login` explícitamente.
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
> 2. El registro conserva una respuesta genérica e indistinguible para el email de una cuenta activa duplicada.
> 3. Se permiten nombres completos repetidos. `FullName` no es identificador único.
> 4. Se añade confirmar contraseña y se compara igualdad solo en la interfaz; no se incluye en la API.
> 5. Se revoca la decisión previa de auto-login aprobada el 2026-10-31: tras cualquier `204` de registro, tanto alta creada como rechazo genérico por email activo, el cliente navega a `/login` sin crear sesión. La UI no distingue ambos resultados.
> 6. La confirmación se valida en vivo al tener contenido; si no coincide se muestra `Las contraseñas no coinciden` junto al campo, se bloquea el envío y el mensaje se limpia al corregir. Los errores de credenciales en `/login` conservan `Usuario no autorizado`.
>
> La API actual devuelve `204 No Content` tanto tras crear una cuenta como cuando `RegistrationRejectedException` indica email activo duplicado. El cliente conserva el mismo resultado visible para ambos casos y navega a `/login`; no intenta login automáticamente.
>
> **Cambio aprobado respecto a la versión anterior de HU-01.7:** se revoca el auto-login aprobado previamente. La decisión actual restaura el comportamiento de ir a `/login` sin sesión automática y debe sincronizarse con RF01 y HU-01.2. El login manual conserva el contrato de HU-01.3.
>
> Se mantienen el workspace personal aislado, las validaciones actuales de email, nombre y contraseña, y la ausencia de OTP/MFA/SMTP, login social y recuperación de contraseña. El flujo no demuestra la titularidad del email.

---

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| 1 | HU-01.7 | El registro no puede distinguir entre alta nueva y rechazo genérico por email activo duplicado. | ✅ Resuelta por el PO: tras cualquier `204`, se navega a `/login` sin auto-login ni diferencia visible. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| — | HU-01.7 | El resultado común para alta nueva y email duplicado se confirmó: navegar a `/login` sin auto-login. | ✅ Resuelto |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | No quedan preguntas funcionales pendientes para descomponer esta actualización. | Confirmado por el PO el 2026-10-31 | 2026-10-31 |