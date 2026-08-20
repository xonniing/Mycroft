# 🛡️ RF 01 (Feature): Gestión de Acceso y Autenticación

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo es la puerta de entrada a **Mycroft**. Se encarga de validar la identidad corporativa del usuario, resolver a qué organización (Tenant) pertenece mediante su dominio, y emitir los tokens necesarios para interactuar con la API.

| Funcionalidad | Prioridad | Justificación Negocio |
| :--- | :--- | :--- |
| **Login y Resolución de Tenant** | **Must-Have** | Crítico para el acceso y el aislamiento de datos (Multi-Customer). |
| **Validación RegEx de Dominio** | **Must-Have** | Primera capa de seguridad para evitar accesos con correos genéricos. |
| **Recuperación Contraseña OTP** | **Should-Have** | Autogestión del usuario para reducir carga de soporte. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-ID-01: Autenticación Corporativa y Resolución de Entorno
> **Como** empleado de una organización cliente,
> **Quiero** acceder de forma segura con mi identidad corporativa,
> **Para** asegurar la protección de los datos estratégicos de mi empresa.

**Criterios de Aceptación:**

* **CA 1.1: Validación de dominio corporativo (Fail-Fast).**
  * **Dado** que un usuario intenta iniciar sesión
  * **Cuando** introduce su correo electrónico
  * **Entonces** el sistema valida mediante RegEx que no sea un dominio público (ej. gmail.com, hotmail.com).
  * **Y** si es inválido, rechaza la petición inmediatamente sin consultar la base de datos.

* **CA 1.2: Acceso exitoso para usuario pre-registrado.**
  * **Dado** que un usuario introduce un email corporativo válido y su contraseña correcta
  * **Cuando** el sistema verifica que el usuario existe (pre-registro) y está activo
  * **Entonces** se genera un token JWT
  * **Y** el usuario es redirigido al Dashboard principal.

* **CA 1.3: Denegación de acceso (Usuario no autorizado).**
  * **Dado** que un usuario introduce credenciales incorrectas o no está pre-registrado
  * **Cuando** el sistema intenta validar la cuenta
  * **Entonces** la API devuelve un error `401 Unauthorized`
  * **Y** la interfaz muestra el mensaje genérico: *"Usuario no autorizado"* (previniendo enumeración de cuentas).

### US-ID-02: Recuperación de Acceso (OTP)
> **Como** empleado que ha olvidado su contraseña,
> **Quiero** recuperar mi acceso mediante un código de validación,
> **Para** poder entrar al sistema sin depender de un administrador.

**Criterios de Aceptación:**

* **CA 2.1: Generación y caducidad de OTP.**
  * **Dado** que un usuario solicita recuperar su contraseña
  * **Cuando** introduce su email corporativo válido
  * **Entonces** el sistema genera un token OTP numérico (6 dígitos)
  * **Y** lo almacena con una validez estricta de **15 minutos**.

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

Esta sección define las directrices arquitectónicas para el código generado en C# (.NET 10) y React.

### 3.1. Frontend (React 18+ / TanStack Query)
* **API Client:** La petición POST a `/api/v1/identity/login` se debe envolver en un `useMutation` de TanStack Query.
* **Manejo de UI:** * Durante el estado `isPending` de la mutación, el botón de "Iniciar Sesión" debe deshabilitarse y mostrar un spinner.
  * Los errores se deben capturar en el bloque `onError` de la mutación y mostrarse usando componentes Toast.
* **Gestión de Sesión:** El token JWT recibido debe inyectarse en el estado de `Zustand` (o Contexto) y configurarse en los **Interceptors de Axios** (`Authorization: Bearer <token>`) para futuras peticiones.

### 3.2. Backend (C# .NET 10 / API)
* **Validación Inicial (Application Layer):** Crear un `LoginCommandValidator` usando **FluentValidation** para validar el formato del email y la regla RegEx de dominio corporativo antes de procesar el handler.
* **Lógica de Dominio:** * Se debe consultar a la base de datos (vía EF Core) si el email existe y si `IsDeleted == false`.
  * La contraseña debe verificarse contra el hash almacenado (ej. usando BCrypt o el PasswordHasher de ASP.NET Core Identity).
* **Generación JWT (Security):** * El token JWT debe incluir obligatoriamente los siguientes *Claims*: `UserId`, `CustomerId` (Extraído del Tenant al que pertenece el usuario) y `Role`.
  * El tiempo de expiración (TTL) del JWT debe ser corto (ej. 1 hora), configurado en el `appsettings.json`.
* **OTP Generation:** El token de 6 dígitos debe guardarse en caché (ej. `IMemoryCache` o Redis) o en la base de datos vinculado al `UserId`, utilizando un `DateTimeOffset` para asegurar que expira exactamente a los 15 minutos.