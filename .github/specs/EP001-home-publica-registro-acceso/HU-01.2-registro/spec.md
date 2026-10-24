# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: RF01; `.github/context/database/DB_Module_Identity.md`; HU-00.1; HU-00.5; RNF03; aclaraciones del PO del 2026-10-23
- **Fecha**: 2026-10-23
- **Estado**: Aprobada

---

## HU-01.2 — Registro personal y corporativo

### Descripción

> Como visitante sin cuenta activa, quiero registrar mi cuenta personal o corporativa y verificar mi email, para acceder a Mycroft con una organización y un rol acordes al tipo de cuenta.

### Precondiciones

- [ ] El visitante no tiene una cuenta activa con el email que intenta registrar.
- [ ] La lista configurable inicial de dominios públicos incluye `gmail.com`, `hotmail.com`, `outlook.com`, `yahoo.com` e `icloud.com`.
- [ ] El servicio de email puede entregar el OTP de registro.
- [ ] El registro no crea ni persiste el usuario o la organización hasta verificar el OTP.

### Flujo Principal

1. El visitante abre `/register` e introduce nombre completo, email y contraseña. El formulario solicita también el nombre de organización si se trata de un dominio corporativo no registrado; para una cuenta personal permite editar el nombre propuesto para su workspace.
2. El sistema valida los campos y la contraseña: mínimo 8 caracteres y al menos una mayúscula, una minúscula, un dígito y un símbolo.
3. El sistema clasifica como personales los emails cuyos dominios están en la lista configurable de proveedores públicos; los demás dominios se consideran corporativos.
4. Si el dominio es público, el sistema prepara un registro personal y propone como nombre del workspace el valor `FullName's Workspace`, que el usuario puede editar.
5. Si el dominio corporativo ya pertenece a una organización, el sistema prepara la incorporación del usuario a esa organización con rol `Employee`.
6. Si el dominio corporativo todavía no existe, el sistema prepara una organización corporativa con el nombre proporcionado y el dominio del email. El primer usuario que complete la verificación recibe rol `Admin`.
7. El sistema envía al email un OTP de seis dígitos. El challenge de registro permite un solo uso, vence a los 15 minutos, admite hasta cinco intentos fallidos acumulados entre reenvíos y permite reenviar después de 60 segundos; el reenvío invalida el código anterior y no reinicia el contador.
8. El visitante presenta el OTP. Tras una verificación satisfactoria, el sistema crea el usuario y, si corresponde, la organización en una operación consistente.
9. Para cuentas personales, la organización se crea con `IsPersonal = true`, `DomainName = NULL` y `AccountType = Personal`; el usuario recibe rol `Admin`.
10. Para cuentas corporativas, la organización se crea o reutiliza con `IsPersonal = false` y `DomainName` del email; el usuario recibe `AccountType = Corporate` y el rol determinado en los pasos anteriores.
11. La contraseña se almacena como hash BCrypt con coste mínimo 12. El sistema no emite JWT en el registro y redirige a `/login`, donde se completa el MFA normal.

### Flujos Alternativos

**FA-1: Email de una cuenta eliminada**
1. El email corresponde a una cuenta con `IsDeleted = true`.
2. El sistema permite un nuevo registro con una identidad nueva, sujeto a verificación OTP y a las reglas de clasificación de dominio.

**FA-2: Reenvío del código**
1. El usuario solicita reenviar el OTP antes de verificarlo.
2. Si ya transcurrieron 60 segundos desde la emisión, el sistema invalida el anterior y envía un nuevo challenge conservando el contador de intentos fallidos.

**FA-3: Dominio corporativo existente**
1. El email usa un dominio corporativo ya asociado a una organización.
2. Tras verificar la dirección, el nuevo usuario queda asociado a dicha organización como `Employee`; el registro no cambia el nombre ni el administrador de la organización.

### Flujos de Error

**FE-1: Email asociado a una cuenta activa**
1. El email ya está asociado a una cuenta activa.
2. El sistema devuelve una respuesta genérica que no confirma si existe la cuenta y no crea otra cuenta ni organización.

**FE-2: OTP incorrecto, expirado, reutilizado o intentos agotados**
1. El código no es válido o excedió los límites acordados.
2. El sistema no crea ni activa usuario u organización y no emite JWT; informa que la verificación no se completó sin exponer datos de otras cuentas.

**FE-3: Fallo de entrega del OTP**
1. El servicio de email no puede entregar el OTP.
2. El sistema no confirma el registro ni persiste usuario u organización.

**FE-4: Datos inválidos**
1. Faltan campos requeridos, el email no tiene formato válido o la contraseña incumple la política.
2. El sistema rechaza el registro y señala los campos inválidos sin guardar la cuenta.

### Criterios de Aceptación

- [ ] CA-1: El formulario de registro solicita nombre completo, email y contraseña. Para una organización corporativa nueva solicita nombre comercial; para una cuenta personal permite editar un nombre inicial `FullName's Workspace`.
- [ ] CA-2: La clasificación usa una lista configurable con `gmail.com`, `hotmail.com`, `outlook.com`, `yahoo.com` e `icloud.com` como dominios públicos iniciales. Un dominio de esa lista crea un tenant personal; un dominio fuera de la lista usa el flujo corporativo.
- [ ] CA-3: El email debe verificarse antes de persistir el usuario o la organización. La verificación usa OTP numérico de seis dígitos, válido 15 minutos, un solo uso, máximo cinco intentos fallidos acumulados entre reenvíos y cooldown de 60 segundos para reenvío.
- [ ] CA-4: El challenge de verificación previa al registro funciona antes de existir `Users.Id`; no se reutiliza sin cambios el challenge de MFA de HU-00.5, cuya relación requiere un usuario persistido.
- [ ] CA-5: Un registro personal crea una organización exclusiva del usuario con `IsPersonal = true`, `DomainName = NULL`, `Name` editable y `AccountType = Personal`; el usuario recibe rol `Admin`.
- [ ] CA-6: El primer usuario verificado de un dominio corporativo nuevo crea la organización con nombre proporcionado, `IsPersonal = false`, dominio del email, `AccountType = Corporate` y rol `Admin`.
- [ ] CA-7: Un usuario verificado de un dominio corporativo existente se incorpora a la organización existente con rol `Employee`; no puede alterar sus datos organizativos mediante el registro.
- [ ] CA-8: Una cuenta activa con el mismo email produce una respuesta genérica que no confirma la existencia de la cuenta.
- [ ] CA-9: Un email perteneciente a un usuario con `IsDeleted = true` puede registrarse de nuevo como una identidad nueva, conforme al índice filtrado de HU-00.1.
- [ ] CA-10: La contraseña exige al menos ocho caracteres, una mayúscula, una minúscula, un dígito y un símbolo; se almacena con BCrypt con coste mínimo 12.
- [ ] CA-11: El registro no emite JWT. Tras verificar y crear correctamente la cuenta, navega a `/login`; el login aplica el MFA de HU-00.5.
- [ ] CA-12: Los fallos de verificación o entrega no crean usuario u organización y nunca se presentan como registro exitoso.
- [ ] CA-13: La creación de organización y usuario, cuando ambos sean nuevos, conserva la integridad: no quedan altas parciales si falla la persistencia.

### Mockups / Referencias Visuales

> No se proporcionan mockups. El flujo debe conservar la dirección visual actual de la interfaz de acceso y la Home pública de HU-01.1.

### Dependencias

- **Depende de**: HU-00.1 para `Users`, `Organizations`, roles, tipos de cuenta y restricciones de identidad; HU-00.5 para el login/MFA posterior y el servicio de email existente.
- **Habilita**: HU-01.3 para autenticar cuentas creadas.
- **Bloqueada por**: Decomposer/Clarifier debe definir el mecanismo del challenge OTP previo al alta, su almacenamiento temporal seguro, expiración/limpieza y la consistencia ante registros concurrentes del mismo dominio.

### Notas del PO

> Decisiones acordadas el 2026-10-23: registro abierto para personas y empresas; dominios públicos iniciales Gmail, Hotmail, Outlook, Yahoo e iCloud mediante lista configurable; primer usuario de organización corporativa nueva es Admin; usuarios posteriores del mismo dominio se incorporan como Employee; propietario personal es Admin; el OTP se verifica antes de persistir la cuenta; se aplican las mismas reglas de OTP de HU-00.5; cuenta creada tras la verificación redirige a login y debe completar MFA; cuenta activa duplicada recibe respuesta genérica; email de cuenta eliminada puede registrarse como cuenta nueva. Los campos de alta incluyen nombre completo, email, contraseña, nombre de organización corporativa nueva y nombre editable de workspace personal.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.2 | Clasificación de dominios, roles, campos, OTP, duplicados, usuarios eliminados y redirección post-registro. | ✅ Resuelta por el PO |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-01.2 | El challenge de MFA actual tiene FK obligatoria a `Users`; el OTP de registro debe existir antes de crear `User`. Definir diseño técnico separado y no almacenar OTP en claro. | 🛠️ Decomposer/Clarifier |
| 2 | HU-01.2 | Definir normalización de dominios (mayúsculas/minúsculas, IDN) y comportamiento concurrente de dos primeros registros del mismo dominio; el resultado debe producir una sola organización y roles coherentes. | 🛠️ Decomposer/Clarifier |
| 3 | HU-01.2 | Alinear RF01 y el diccionario Identity: RF01 actualmente clasifica cualquier dominio no encontrado como personal, mientras esta decisión distingue lista pública de dominios corporativos nuevos. | 🟡 Documentación canónica por armonizar |
| 4 | HU-01.2 | El esquema actual no tiene indicador de email verificado; al verificarse antes de persistir, Clarifier debe confirmar si basta el control del flujo o si se necesita una representación persistente adicional. | 🛠️ Decomposer/Clarifier |

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.