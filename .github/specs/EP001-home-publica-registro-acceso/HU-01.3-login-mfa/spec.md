# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: RF01; RF17 (capacidad futura diferida); HU-00.5; RNF03; decisiones del PO del 2026-10-23, 2026-10-24 y 2026-10-30
- **Fecha**: 2026-10-30
- **Estado**: Aprobada para implementación por el PO (2026-10-30)

---

## HU-01.3 — Login con email y contraseña, sin OTP/MFA

### Descripción

> Como usuario registrado y activo de Mycroft, quiero iniciar sesión con mi email y contraseña, para acceder a mi espacio de trabajo sin depender del envío de correos.

### Precondiciones

- [ ] El usuario existe, está activo y tiene una contraseña BCrypt utilizable.
- [ ] La cuenta se creó mediante HU-01.2 y está activa.
- [ ] Está disponible el servicio de autenticación con email y contraseña de HU-00.5.
- [ ] Si se recarga la SPA, no se restaura una sesión previa y el usuario debe iniciar sesión otra vez.

### Flujo Principal

1. El usuario sin sesión abre `/login`.
2. El usuario introduce email y contraseña.
3. Si las credenciales son válidas, la API devuelve al cliente el único access JWT de HU-00.5, con TTL de una hora, y el cliente conserva la sesión autenticada solo en memoria; no usa `localStorage`, cookies ni refresh token.
4. El sistema navega a `/dashboard`, una ruta protegida que muestra únicamente el estado provisional de sesión hasta que RF02 implemente el dashboard operativo.

### Flujos Alternativos

**FA-1: Navegación a registro**
1. El usuario que no tiene cuenta selecciona el enlace de registro.
2. El sistema navega a `/register`.

**FA-2: Sesión existente**
1. Un usuario autenticado navega a `/login`.
2. El sistema lo redirige a `/dashboard`.

**FA-3: Recarga de la SPA**
1. El usuario recarga la página.
2. La sesión en memoria se pierde y el usuario debe iniciar sesión otra vez; el cliente no restaura el token desde almacenamiento persistente.

### Flujos de Error

**FE-1: Credenciales no autorizadas**
1. El email no existe, el usuario está eliminado o la contraseña es incorrecta.
2. El sistema rechaza el acceso con `401 Unauthorized` y el mensaje genérico `Usuario no autorizado`.

**FE-2: Error de autenticación o sesión**
1. Las credenciales no son válidas o falla la autenticación.
2. El sistema no crea una sesión ni navega al dashboard como autenticado; presenta un error genérico sin revelar existencia/estado de la cuenta.
3. Si la petición no obtiene respuesta, la interfaz no permanece indefinidamente en estado de carga; termina el estado pendiente, presenta un error genérico recuperable y permite reintentar.

### Criterios de Aceptación

- [ ] CA-1: El formulario de login está disponible en `/login` y solicita únicamente email y contraseña; el flujo no incluye OTP, MFA ni dependencia de SMTP.
- [ ] CA-2: La interfaz de login no crea cuentas ni organizaciones; los nuevos usuarios navegan a `/register`.
- [ ] CA-3: Las credenciales válidas completan la autenticación y el cliente recibe el único access JWT de HU-00.5, con TTL de una hora, sin refresh token, OTP/MFA, envío de correo ni verificación de email.
- [ ] CA-4: Credenciales inválidas, cuenta inexistente o eliminada reciben `401 Unauthorized` con `Usuario no autorizado`, sin enumerar cuentas ni emitir token.
- [ ] CA-5: Tras credenciales válidas, el cliente conserva el access JWT solo en memoria y navega a `/dashboard`. No usa `localStorage`, cookies ni refresh token; al recargar, la sesión se pierde y se requiere login otra vez.
- [ ] CA-6: `/dashboard` está protegido; hasta la entrega de RF02 presenta únicamente un estado provisional mínimo y no pretende ofrecer grid, KPIs, filtros ni acciones de tareas.
- [ ] CA-7: Un usuario autenticado que navega a `/login` o `/` se redirige a `/dashboard`.
- [ ] CA-8: El flujo no incluye recuperación de contraseña; esta queda diferida fuera del MVP y no se envían enlaces ni códigos por correo.
- [ ] CA-9: El controller no firma ni valida JWT y no contiene reglas de autorización; esta delimitación no altera el contrato de autenticación de HU-00.5.
- [ ] CA-10: Ante una petición de login fallida o sin respuesta, el cliente termina el estado de carga, conserva el formulario, presenta un error genérico recuperable y no crea sesión ni navega a `/dashboard`.

### Mockups / Referencias Visuales

> Se reutiliza el flujo de autenticación existente y se integra visualmente con la Home y el registro de EP001. No se proporcionan mockups adicionales.

### Dependencias

- **Depende de**: HU-00.5 para login, JWT y contrato de sesión; HU-01.1 para navegación pública; HU-01.2 para la creación de cuentas.
- **Bloqueada por**: Ninguna decisión funcional pendiente.
- **Destino posterior**: RF02 implementará la Home operativa en `/dashboard`; esta HU solo necesita un estado provisional protegido.

### Notas del PO

> Decisión del PO del 2026-10-24: se retiran el OTP/MFA y la verificación de titularidad del email. El login usa email y contraseña; no hay dependencia SMTP. Tras autenticación válida, el usuario va a `/dashboard`; EP001 incluye una pantalla provisional protegida mientras RF02 no exista. La regla del 2026-10-31 que enviaba a `/login` tras registro y prohibía invocar este login quedó supersedida por HU-01.8, aprobada el 2026-11-02: tras el `204` de registro, el cliente puede invocar este endpoint y, si autentica, navegar al dashboard. El contrato de este endpoint, su timeout, los errores de login y la recuperación de contraseña no cambian. RF17 se conserva como capacidad futura diferida, fuera de este flujo.
>
> Aprobación explícita del PO para implementación y confirmación del 2026-10-30: el login devuelve al cliente un único access JWT con TTL de una hora. El Controller no firma ni valida tokens ni contiene reglas de autorización. El cliente guarda el token solo en memoria; al recargar, requiere login otra vez y no utiliza `localStorage`, cookies ni refresh token.

> Actualización del PO del 2026-11-01: el login no debe quedar indefinidamente en estado de carga si la petición no obtiene respuesta; debe terminar con un error recuperable, sin crear sesión ni navegar al dashboard.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.3 | Uso de MFA por correo en el login. | ✅ Resuelta por el PO el 2026-10-24: se elimina; el login usa email y contraseña. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.