# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: RF01; `.github/context/database/DB_Module_Identity.md`; HU-00.1; HU-00.5; RNF03; decisiones del PO del 2026-10-23, 2026-10-24 y 2026-10-30
- **Fecha**: 2026-10-30
- **Estado**: Aprobada para implementación por el PO (2026-10-30)

---

## HU-01.2 — Registro personal aislado

### Descripción

> Como visitante sin cuenta activa, quiero crear una cuenta indicando un email válido y mis datos, para acceder a Mycroft sin depender de verificación ni envío de correos.

### Precondiciones

- [ ] El visitante no tiene una cuenta activa con el email que intenta registrar.
- [ ] La ruta `/register` está disponible públicamente.
- [ ] El registro no depende de un dominio comprado, servicio SMTP, OTP ni verificación de posesión del email.

### Flujo Principal

1. El visitante abre `/register` e introduce nombre completo, email, contraseña y confirmación de contraseña; esta última se valida solo en la interfaz y no forma parte del contrato de registro.
2. El sistema valida que `FullName` tenga como máximo 88 caracteres, que el email tenga formato válido y que la contraseña cumpla la política: mínimo 8 caracteres y al menos una mayúscula, una minúscula, un dígito y un símbolo.
3. El sistema no clasifica, agrupa ni autoriza usuarios por el dominio del email; un email válido no se considera prueba de que el visitante controla esa dirección.
4. Si el email no pertenece a una cuenta activa, el sistema crea inmediatamente una cuenta activa y un workspace personal aislado asociado exclusivamente a ella.
5. El workspace se crea con `IsPersonal = true`, `DomainName = NULL`; el usuario recibe `AccountType = Personal` y rol `Admin`. Su nombre es `FullName's Workspace`.
6. La contraseña se almacena como hash BCrypt con coste mínimo 12. No se envía ningún correo ni código de verificación.
7. Si el email pertenece a una cuenta activa, el registro se rechaza sin crear otra cuenta ni workspace y la respuesta permite al cliente distinguir este caso de un alta creada.
8. Ante un email activo duplicado, la interfaz muestra `Este correo ya está registrado.` y permanece en `/register`.
9. Tras un alta creada correctamente (`204 No Content`), el cliente continúa con el login existente de HU-00.5/HU-01.3 sin mostrar la pantalla `/login`; si el login automático tiene éxito, establece la sesión solo en memoria y navega a `/dashboard`, conforme a HU-01.8. Si falla, informa que la cuenta ya se creó y ofrece ir a `/login`. El endpoint de registro no emite JWT.

### Flujos Alternativos

**FA-1: Email de una cuenta eliminada**
1. El email corresponde a una cuenta con `IsDeleted = true`.
2. El sistema permite un nuevo registro como cuenta personal aislada, conforme a la unicidad filtrada de email.

### Flujos de Error

**FE-1: Datos inválidos**
1. Faltan campos requeridos, `FullName` supera 88 caracteres, el email no tiene formato válido o la contraseña incumple la política.
2. El sistema rechaza el registro y señala los campos inválidos sin guardar la cuenta.

**FE-2: Email asociado a una cuenta activa**
1. El email ya está asociado a una cuenta activa.
2. El sistema no crea otra cuenta ni organización y devuelve un resultado distinguible del alta creada.
3. El cliente muestra `Este correo ya está registrado.`, conserva `/register` y no crea una sesión automática.

**FE-3: Fallo de persistencia**
1. Falla la creación de la cuenta o de su workspace.
2. El sistema no presenta el registro como satisfactorio.
3. La estrategia técnica para evitar o resolver un resultado parcial queda pendiente de descomposición.

### Criterios de Aceptación

- [ ] CA-1: El formulario solicita nombre completo, email, contraseña y confirmación de contraseña; esta se compara solo en UI y no se envía a la API. `FullName` admite como máximo 88 caracteres para que `FullName's Workspace` quepa en `Organizations.Name` (`NVARCHAR(100)`). No se cambia el esquema.
- [ ] CA-2: Se valida el formato sintáctico del email, pero no se verifica la existencia del buzón ni la titularidad de la dirección. El sistema sí distingue un email activo duplicado después del envío del formulario, conforme a CA-5.
- [ ] CA-3: Cada alta crea una organización personal aislada con `IsPersonal = true`, `DomainName = NULL`, `AccountType = Personal` y rol `Admin`, sin clasificar o agrupar por dominio.
- [ ] CA-4: El usuario se crea activo inmediatamente tras validar los datos; no requiere OTP, confirmación por correo, enlace, envío de correo ni servicio SMTP.
- [ ] CA-5: Una cuenta activa con el mismo email no crea otra cuenta ni organización; el cliente puede distinguir el duplicado y muestra `Este correo ya está registrado.` permaneciendo en `/register`.
- [ ] CA-6: Un email perteneciente a un usuario con `IsDeleted = true` puede registrarse de nuevo como identidad nueva, conforme al índice filtrado de HU-00.1.
- [ ] CA-7: La contraseña exige al menos ocho caracteres, una mayúscula, una minúscula, un dígito y un símbolo; se almacena con BCrypt con coste mínimo 12.
- [ ] CA-8: Tras un alta creada, el endpoint devuelve `204 No Content` sin JWT y el cliente inicia el login existente según HU-01.8; ante login correcto navega a `/dashboard` con sesión en memoria, y ante fallo ofrece `/login`. Ante un email activo duplicado, permanece en `/register` y muestra el mensaje de CA-5 sin iniciar login.
- [ ] CA-9: El registro solo se comunica como satisfactorio si se han creado la cuenta activa y su workspace personal; la estrategia de consistencia ante fallos es técnica y queda pendiente de descomposición.
- [ ] CA-10: El endpoint de registro no emite JWT ni confirma que el usuario controla la dirección de email. Tras `204`, el cliente puede invocar el endpoint de login existente según HU-01.8; cualquier access JWT procede exclusivamente de una respuesta válida de login.

### Mockups / Referencias Visuales

> No se proporcionan mockups. El flujo debe conservar la dirección visual actual de la interfaz de acceso y la Home pública de HU-01.1.

### Dependencias

- **Depende de**: HU-00.1 para `Users`, `Organizations`, roles, tipos de cuenta y restricciones de identidad; HU-00.5 para autenticar cuentas existentes.
- **Habilita**: HU-01.3 para autenticar las cuentas creadas.
- **Bloqueada por**: Ninguna decisión funcional pendiente. La definición técnica de los contratos y la consistencia de persistencia queda para Decomposer/Clarifier.

### Notas del PO

> Decisiones del PO del 2026-10-24: no se dispone de dominio propio ni de un proveedor de correo; el registro valida únicamente el formato del email y crea la cuenta de inmediato, sin demostrar posesión de la dirección ni enviar mensajes. Cada cuenta recibe su propio workspace personal, aislado de otros usuarios incluso cuando compartan dominio. El registro permite volver a usar un email eliminado. El rechazo de una cuenta activa duplicada ahora se informa explícitamente en la interfaz, conforme a la actualización aprobada por el PO el 2026-11-01.
>
> Aprobación explícita del PO del 2026-10-30 para implementación: `FullName` admite como máximo 88 caracteres, de modo que el nombre generado `FullName's Workspace` no supera los 100 caracteres de `Organizations.Name`. No se modifica el esquema.
>
> Decisión anterior del PO del 2026-10-31, supersedida por HU-01.8 aprobada el 2026-11-02: tras `204`, el cliente ya no termina necesariamente en `/login`; continúa mediante el endpoint de login existente y, si autentica, establece sesión en memoria y navega al dashboard. La confirmación de contraseña sigue siendo validación local y no se añade al request/API.

> Actualización aprobada por el PO el 2026-11-01: un email asociado a una cuenta activa debe producir el mensaje `Este correo ya está registrado.` y mantener al visitante en `/register`; el alta exitosa conserva la navegación a `/login`. El contrato de respuesta debe permitir distinguir esos resultados. El status HTTP y el shape concreto quedan para Decomposer/Clarifier.

> Validación técnica de Clarifier del 2026-11-01: el alta creada responde `204 No Content`; un email activo duplicado responde `409 Conflict` con `ProblemDetails` RFC 7807 y la extensión estable `code: "email_already_registered"`. Esta decisión técnica permite distinguir ambos resultados y no requiere una decisión adicional del PO.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.2 | Si el registro sin verificación podía asignar usuarios por dominio a organizaciones corporativas. | ✅ Resuelta por el PO: workspace personal aislado para cada alta. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-01.2 | El email es un identificador no verificado; el usuario puede no controlar el buzón. No se permite usarlo para altas o acceso a organizaciones ajenas. | 🟡 Riesgo aceptado para el MVP |
| 2 | HU-01.2 | El contrato debe distinguir alta exitosa de email activo duplicado para sostener los resultados aprobados. | ✅ Resuelto por validación técnica de Clarifier el 2026-11-01: `204` para alta y `409` con código estable para duplicado. |
| 3 | HU-01.2 | HU-00.1 permite reutilizar el email de una cuenta eliminada mediante unicidad filtrada, mientras `DB_Module_Identity.md` describe un índice de email único sin filtro. Alinear la implementación/documentación técnica con la regla funcional validada en HU-00.1. | 🛠️ Decomposer/Clarifier |

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.