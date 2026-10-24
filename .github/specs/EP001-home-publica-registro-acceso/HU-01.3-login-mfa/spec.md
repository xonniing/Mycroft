# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: RF01; HU-00.5; RNF03; aclaraciones del PO del 2026-10-23
- **Fecha**: 2026-10-23
- **Estado**: Aprobada

---

## HU-01.3 — Inicio de sesión integrado con MFA

### Descripción

> Como usuario registrado y activo de Mycroft, quiero iniciar sesión con mi email, contraseña y un segundo factor por email, para acceder de forma segura a mi espacio de trabajo.

### Precondiciones

- [ ] El usuario existe, está activo y tiene una contraseña BCrypt utilizable.
- [ ] El email de la cuenta fue verificado durante el registro.
- [ ] Está disponible el servicio de autenticación/MFA de HU-00.5.

### Flujo Principal

1. El usuario sin sesión abre `/login`.
2. El usuario introduce email y contraseña.
3. Si las credenciales son válidas, el sistema envía el OTP de login a la dirección de email registrada.
4. El usuario introduce el OTP válido dentro del límite de intentos y tiempo establecido por HU-00.5.
5. El sistema establece la sesión autenticada usando el access token emitido por HU-00.5.
6. El sistema navega a `/dashboard`, una ruta protegida que muestra únicamente el estado provisional de sesión hasta que RF02 implemente el dashboard operativo.

### Flujos Alternativos

**FA-1: Navegación a registro**
1. El usuario que no tiene cuenta selecciona el enlace de registro.
2. El sistema navega a `/register`.

**FA-2: Sesión existente**
1. Un usuario autenticado navega a `/login`.
2. El sistema lo redirige a `/dashboard`.

**FA-3: Reenvío del OTP**
1. El usuario no recibe el OTP de login.
2. Puede solicitar un reenvío conforme a los límites temporales y de intentos de HU-00.5.

### Flujos de Error

**FE-1: Credenciales no autorizadas**
1. El email no existe, el usuario está eliminado o la contraseña es incorrecta.
2. El sistema rechaza el acceso con `401 Unauthorized` y el mensaje genérico `Usuario no autorizado`.

**FE-2: OTP no válido**
1. El OTP es incorrecto, expiró, fue usado o agotó los intentos.
2. El sistema rechaza la autenticación con `401 Unauthorized` y el mismo mensaje genérico, sin emitir JWT.

**FE-3: Error de entrega o servicio**
1. El OTP no puede entregarse o el servicio de autenticación falla.
2. El sistema no crea una sesión ni navega al dashboard como autenticado; presenta el resultado de error sin revelar existencia/estado de la cuenta.

### Criterios de Aceptación

- [ ] CA-1: El formulario de login está disponible en `/login` y conserva la autenticación con email, contraseña y MFA de HU-00.5.
- [ ] CA-2: La interfaz de login no crea cuentas ni organizaciones; los nuevos usuarios navegan a `/register`.
- [ ] CA-3: Las reglas de OTP del login son las aprobadas en HU-00.5: seis dígitos, 15 minutos, uso único, máximo cinco intentos fallidos acumulados entre reenvíos y espera de 60 segundos para reenviar.
- [ ] CA-4: Credenciales inválidas, cuenta inexistente o eliminada y OTP incorrecto/expirado/reutilizado reciben `401 Unauthorized` con `Usuario no autorizado`, sin enumerar cuentas y sin emitir token.
- [ ] CA-5: Tras MFA válido, el cliente conserva la sesión según el comportamiento de HU-00.5 y navega a `/dashboard`.
- [ ] CA-6: `/dashboard` está protegido; hasta la entrega de RF02 presenta únicamente un estado provisional mínimo y no pretende ofrecer grid, KPIs, filtros ni acciones de tareas.
- [ ] CA-7: Un usuario autenticado que navega a `/login` o `/` se redirige a `/dashboard`.
- [ ] CA-8: El flujo no incluye recuperación de contraseña; esta queda para una HU futura, dado que RF01 la prioriza como Should-Have y HU-00.5 la excluye.

### Mockups / Referencias Visuales

> Se reutiliza el flujo de autenticación existente y se integra visualmente con la Home y el registro de EP001. No se proporcionan mockups adicionales.

### Dependencias

- **Depende de**: HU-00.5 para endpoints de login, verificación/reenvío OTP, JWT y contrato de sesión; HU-01.1 para navegación pública; HU-01.2 para la creación de cuentas verificadas.
- **Bloqueada por**: Ninguna decisión funcional pendiente.
- **Destino posterior**: RF02 implementará la Home operativa en `/dashboard`; esta HU solo necesita un estado provisional protegido.

### Notas del PO

> El login requiere MFA en cada autenticación, incluso si el email se verificó previamente durante el registro. Tras MFA correcto, el usuario va a `/dashboard`; EP001 incluye una pantalla provisional protegida mientras RF02 no exista. Recuperación de contraseña queda fuera de EP001.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.3 | MFA obligatorio, reglas de OTP, rutas y destino post-login. | ✅ Resuelta por el PO |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-01.3 | La política técnica de almacenamiento de sesión/token debe permanecer coherente con HU-00.5 y verificarse durante descomposición; esta HU no altera la estrategia ya implementada. | 🛠️ Decomposer/Clarifier |

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.