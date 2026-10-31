# 🛡️ RF 01 (Feature): Gestión de Acceso y Autenticación

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo es la puerta de entrada a **Mycroft**. Valida el formato del email y las credenciales de acceso, crea una cuenta personal con su propio workspace aislado y emite los tokens necesarios para interactuar con la API. El email no se usa para inferir la pertenencia a una organización ni acredita la titularidad del buzón.

En el MVP, todo registro crea un workspace personal aislado (`IsPersonal = true`) vinculado exclusivamente a la cuenta, sin importar el dominio del email. El acceso corporativo y la recuperación de contraseña por correo no están disponibles.

| Funcionalidad | Prioridad | Justificación Negocio |
| :--- | :--- | :--- |
| **Login con email y contraseña** | **Must-Have (MVP)** | Acceso a una cuenta activa con aislamiento por workspace. |
| **Registro personal aislado** | **Must-Have (MVP)** | Cada cuenta nueva obtiene su propio workspace; no se agrupa por dominio. |
| **Resolución corporativa por dominio** | **Fuera del MVP** | Requiere un mecanismo validado de asociación y autorización organizativa. |
| **Recuperación de contraseña por correo** | **Diferido** | No se envían emails ni códigos de verificación en el alcance actual. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-ID-01: Autenticación y Resolución de Entorno
> **Como** usuario con una cuenta personal de Mycroft,
> **Quiero** acceder de forma segura con mi email y contraseña,
> **Para** gestionar mis proyectos y tareas de forma aislada.

**Criterios de Aceptación:**

* **CA 1.1: Email como identificador, no como prueba de pertenencia.**
  * **Dado** que un usuario inicia sesión o se registra
  * **Cuando** introduce su correo electrónico
  * **Entonces** el sistema valida su formato sintáctico y no utiliza el dominio para asignar una organización ni autorizar acceso corporativo.

* **CA 1.2: Registro personal aislado.**
  * **Dado** que un visitante introduce un email sintácticamente válido y una contraseña conforme a la política vigente
  * **Cuando** el email no existe aún en BD
  * **Entonces** el sistema crea la cuenta y una `Organization` personal aislada con `IsPersonal = true`, `DomainName = null` y `Name = "{FullName}'s Workspace"`.
  * **Y** crea el `User` con `AccountType = Personal` y `Role = Admin`, vinculado exclusivamente a esa organización.
  * **Y** no solicita ni envía código de verificación y no prueba la titularidad del buzón.

* **CA 1.3: Acceso exitoso para usuario pre-registrado.**
  * **Dado** que un usuario introduce su email y contraseña correcta
  * **Cuando** el sistema verifica que el usuario existe y está activo (`IsDeleted == false`)
  * **Entonces** se genera un token JWT
  * **Y** el usuario es redirigido al Dashboard principal.

* **CA 1.4: Denegación de acceso (Usuario no autorizado).**
  * **Dado** que un usuario introduce credenciales incorrectas o no está registrado
  * **Cuando** el sistema intenta validar la cuenta
  * **Entonces** la API devuelve un error `401 Unauthorized`
  * **Y** la interfaz muestra el mensaje genérico: *"Usuario no autorizado"* (previniendo enumeración de cuentas).

* **CA 1.5: No se requiere verificación por correo para completar el registro o iniciar sesión.**
  * **Dado** que el email tiene formato válido y las credenciales cumplen las reglas aplicables
  * **Cuando** se completa el registro o se autentica una cuenta activa
  * **Entonces** no se envían emails, OTP ni enlaces de activación como parte del flujo.

* **CA 1.6: Auto-login después de una respuesta de registro `204`.**
  * **Dado** que el registro devuelve `204 No Content`, tanto tras crear una cuenta como ante el rechazo genérico por email activo
  * **Cuando** el cliente envía las mismas credenciales al login existente
  * **Entonces** solo si el login autentica correctamente se conserva el access JWT en memoria y se navega a `/dashboard`
  * **Y** si el login falla, no se crea una sesión, se permanece en `/register` y se muestra el error genérico; el endpoint de registro no emite JWT ni revela si creó una cuenta.

### US-ID-02: Recuperación de Contraseña (Diferida)

La recuperación de contraseña mediante email no está disponible en el MVP. Esta historia queda diferida hasta que se apruebe un canal de correo y su configuración. No se generan OTP ni enlaces de recuperación en el alcance actual.

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

Esta sección define las directrices arquitectónicas para el código generado en C# (.NET 10) y React.

### 3.1. Frontend (React 19 / TanStack Query)
* **API Client:** La petición POST a `/api/v1/identity/login` se debe envolver en un `useMutation` de TanStack Query.
* **Manejo de UI:** * Durante el estado `isPending` de la mutación, el botón de "Iniciar Sesión" debe deshabilitarse y mostrar un spinner.
  * Los errores se deben capturar en el bloque `onError` de la mutación y mostrarse usando componentes Toast.
* **Gestión de Sesión:** El token JWT recibido debe inyectarse en el estado de `Zustand` (o Contexto) y configurarse en los **Interceptors de Axios** (`Authorization: Bearer <token>`) para futuras peticiones.

### 3.2. Backend (C# .NET 10 / API)
* **Validación (Application Layer):** Validar formato sintáctico del email y política de contraseña para registro; validar email y contraseña para login.
* **Lógica de Dominio:** Consultar si el email existe y si la cuenta está activa (`IsDeleted == false`); verificar la contraseña contra el hash almacenado usando BCrypt.
* **Alta personal aislada:** Crear la organización personal (`IsPersonal = true`, `DomainName = null`) y el usuario `AccountType = Personal` en una única operación consistente. No consultar ni asignar organización por dominio y no agrupar cuentas.
* **Generación JWT (Security):** Emitir el token después de un login exitoso, incluyendo los claims requeridos por el contrato de autenticación. El endpoint de registro no emite JWT; tras cualquier `204` de registro, el cliente intenta el login existente y solo inicia sesión si este autentica correctamente.
* **Verificación y comunicación:** El MVP no envía emails, OTP ni enlaces de activación/recuperación.